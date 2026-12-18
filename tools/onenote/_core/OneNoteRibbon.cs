using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;

public static class OneNoteRibbon
{
    public delegate bool SurfaceVisitor(AutomationElement bar, bool temporary);
    internal enum Target { Pens, DrawCommand, View }

    public sealed class CommandEntry
    {
        public readonly AutomationElement Element;
        public readonly bool IsEnabled;
        public readonly SelectionItemPattern Selection;
        public readonly bool IsSelected;
        public readonly TogglePattern Toggle;
        public readonly ToggleState ToggleState;
        public readonly InvokePattern Invoke;
        internal readonly ExpandCollapsePattern Menu;

        internal CommandEntry(AutomationElement element, bool isEnabled,
            SelectionItemPattern selection, bool isSelected,
            TogglePattern toggle, ToggleState toggleState, InvokePattern invoke, ExpandCollapsePattern menu)
        {
            Element = element;
            IsEnabled = isEnabled;
            Selection = selection;
            IsSelected = isSelected;
            Toggle = toggle;
            ToggleState = toggleState;
            Invoke = invoke;
            Menu = menu;
        }
    }

    static AutomationElement Find(AutomationElement parent, TreeScope scope, AutomationProperty prop, string value)
    {
        if (parent == null) return null;
        try { return parent.FindFirst(scope, new PropertyCondition(prop, value)); }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }
    }

    internal static string NarrowTabId(string id)
    {
        if (id == "TabInk") return "TabDrawNarrow";
        if (id == "TabView") return "TabViewNarrow";
        return null;
    }

    static AutomationElement FindTab(AutomationElement root, string id)
    {
        if (root == null) return null;
        try { return root.FindFirst(TreeScope.Descendants, BuildCommandCondition(id)); }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }
    }

    static string FallbackNameForCommandId(string id)
    {
        if (id == "LassoSelect") return "Lasso Select";
        if (id == "SelectAndTypeMode") return "Select Objects or Type Text";
        if (id == "PanningHand") return "Panning Hand";
        if (id == "PenInsertSpace") return "Insert Space";
        return null;
    }

    static Condition BuildCommandCondition(string id)
    {
        Condition idCond = new PropertyCondition(AutomationElement.AutomationIdProperty, id);
        string narrow = NarrowTabId(id);
        if (narrow != null)
            return new OrCondition(idCond, new PropertyCondition(AutomationElement.AutomationIdProperty, narrow));
        string fallbackName = FallbackNameForCommandId(id);
        if (fallbackName == null) return idCond;

        Condition nameFallback = new AndCondition(
            new PropertyCondition(AutomationElement.NameProperty, fallbackName),
            new OrCondition(
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIRibbonButton"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIToolboxButtonAnchor"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUISplitButton"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIMenuItem"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIGalleryButton")));
        return new OrCondition(idCond, nameFallback);
    }

    internal static string OverflowName(Target target)
    {
        if (target == Target.DrawCommand) return "More Commands, Draw";
        if (target == Target.View) return "More Commands, View";
        return null;
    }

    internal static string MenuLabel(string id)
    {
        if (id == "SelectAndTypeMode") return "Select";
        if (id == "ZoomCurrent100") return "100%";
        return FallbackNameForCommandId(id);
    }

    // Search for a command and its tab's overflow anchor in the same UIA walk.
    // Only search for ID-less labels such as "Select" inside that exact menu.
    static AutomationElement FindCommand(AutomationElement container, string id, IntPtr frame,
        out ExpandCollapsePattern anchor)
    {
        anchor = null;
        Condition command = BuildCommandCondition(id);
        string label = MenuLabel(id);
        if (label == null) return container.FindFirst(TreeScope.Descendants, command);
        bool zoom = id == "ZoomCurrent100";
        Condition overflow = new AndCondition(
            new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIOverflowAnchor"),
            new PropertyCondition(AutomationElement.NameProperty, OverflowName(zoom ? Target.View : Target.DrawCommand)));
        var hit = container.FindFirst(TreeScope.Descendants, new OrCondition(command, overflow));
        if (hit == null || hit.Cached.ClassName != "NetUIOverflowAnchor") return hit;

        var menu = Pattern<ExpandCollapsePattern>(hit, ExpandCollapsePattern.Pattern);
        if (menu == null) return container.FindFirst(TreeScope.Descendants, command);
        var state = menu.Current.ExpandCollapseState;
        // The inspection API has no frame and must never open a menu.
        if (state == ExpandCollapseState.Collapsed && frame != IntPtr.Zero)
        {
            if (OneNoteWindow.ActiveFrame() != frame) return null;
            menu.Expand();
        }
        else if (state != ExpandCollapseState.Expanded)
            return container.FindFirst(TreeScope.Descendants, command);

        anchor = menu;
        Condition item = new AndCondition(
            new PropertyCondition(AutomationElement.ClassNameProperty, zoom ? "NetUITWBtnMenuItem" : "NetUITWBtnCheckMenuItem"),
            new PropertyCondition(AutomationElement.NameProperty, label));
        // Slow Office builds can expose the menu before its children. Retry
        // lookup only, never the action, and keep the normal case sleep-free.
        for (int attempt = 0; attempt < 5; attempt++)
        {
            var match = hit.FindFirst(TreeScope.Descendants, item);
            if (match != null) return match;
            if (frame == IntPtr.Zero || attempt == 4 || OneNoteWindow.ActiveFrame() != frame) break;
            Thread.Sleep(12);
        }
        // A customized ribbon can put a regular button after the overflow.
        if (frame != IntPtr.Zero && state == ExpandCollapseState.Collapsed) SafeCollapse(menu);
        anchor = null;
        return container.FindFirst(TreeScope.Descendants, command);
    }

    // Cache the command button and all patterns together.
    public static CommandEntry LocateCommandCached(AutomationElement container, string id)
    {
        return LocateCommandCached(container, id, IntPtr.Zero);
    }

    internal static CommandEntry LocateCommandCached(AutomationElement container, string id, IntPtr frame)
    {
        if (container == null || String.IsNullOrEmpty(id)) return null;
        ExpandCollapsePattern menu = null;
        try
        {
            var cache = new CacheRequest();
            cache.TreeScope = TreeScope.Element;
            cache.AutomationElementMode = AutomationElementMode.Full;
            cache.Add(AutomationElement.ClassNameProperty);
            cache.Add(AutomationElement.IsEnabledProperty);
            cache.Add(SelectionItemPattern.Pattern);
            cache.Add(SelectionItemPattern.IsSelectedProperty);
            cache.Add(TogglePattern.Pattern);
            cache.Add(TogglePattern.ToggleStateProperty);
            cache.Add(InvokePattern.Pattern);

            AutomationElement found;
            using (cache.Activate())
            {
                found = FindCommand(container, id, frame, out menu);
            }
            if (found == null) return null;

            bool enabled = false;
            SelectionItemPattern sel = null;
            bool isSelected = false;
            TogglePattern toggle = null;
            ToggleState toggleState = ToggleState.Indeterminate;
            InvokePattern invoke = null;

            try
            {
                enabled = found.Cached.IsEnabled;
                object patObj;
                if (found.TryGetCachedPattern(SelectionItemPattern.Pattern, out patObj))
                {
                    sel = patObj as SelectionItemPattern;
                    if (sel != null) isSelected = sel.Cached.IsSelected;
                }
                if (found.TryGetCachedPattern(TogglePattern.Pattern, out patObj))
                {
                    toggle = patObj as TogglePattern;
                    if (toggle != null) toggleState = toggle.Cached.ToggleState;
                }
                if (found.TryGetCachedPattern(InvokePattern.Pattern, out patObj))
                {
                    invoke = patObj as InvokePattern;
                }
            }
            catch (InvalidOperationException)
            {
                enabled = found.Current.IsEnabled;
                sel = Pattern<SelectionItemPattern>(found, SelectionItemPattern.Pattern);
                if (sel != null) isSelected = sel.Current.IsSelected;
                toggle = Pattern<TogglePattern>(found, TogglePattern.Pattern);
                if (toggle != null) toggleState = toggle.Current.ToggleState;
                invoke = Pattern<InvokePattern>(found, InvokePattern.Pattern);
            }

            var entry = new CommandEntry(found, enabled, sel, isSelected, toggle, toggleState, invoke, menu);
            menu = null; // The caller now owns cleanup after activation.
            return entry;
        }
        catch (ElementNotAvailableException) { return null; }
        catch (InvalidOperationException) { return null; }
        catch (COMException) { return null; }
        finally { if (frame != IntPtr.Zero) SafeCollapse(menu); }
    }

    public static AutomationElement LocateCommand(AutomationElement container, string id)
    {
        var hit = LocateCommandCached(container, id);
        return hit != null ? hit.Element : null;
    }

    internal static T Pattern<T>(AutomationElement e, AutomationPattern pattern) where T : class
    {
        if (e == null) return null;
        try
        {
            object result;
            return e.TryGetCurrentPattern(pattern, out result) ? result as T : null;
        }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }
    }

    // Native Win32 HWND lookup avoids top-level UIA FindAll calls.
    static IntPtr FindMainRibbonHwnd(IntPtr frame)
    {
        if (frame == IntPtr.Zero) return IntPtr.Zero;
        IntPtr topDockBar = IntPtr.Zero;
        IntPtr fallbackRibbon = IntPtr.Zero;
        IntPtr dock = IntPtr.Zero;
        while ((dock = OneNoteWindow.FindWindowEx(frame, dock, "MsoCommandBarDock", null)) != IntPtr.Zero)
        {
            bool isTopDock = String.Equals(OneNoteWindow.NativeText(dock), "MsoDockTop", StringComparison.OrdinalIgnoreCase);
            IntPtr bar = IntPtr.Zero;
            while ((bar = OneNoteWindow.FindWindowEx(dock, bar, "MsoCommandBar", null)) != IntPtr.Zero)
            {
                bool vis = OneNoteWindow.IsWindowVisible(bar);
                string title = OneNoteWindow.NativeText(bar);
                if (String.Equals(title, "Ribbon", StringComparison.OrdinalIgnoreCase))
                {
                    if (vis) return bar;
                    if (fallbackRibbon == IntPtr.Zero) fallbackRibbon = bar;
                }
                if (isTopDock && vis && topDockBar == IntPtr.Zero) topDockBar = bar;
            }
        }
        return topDockBar != IntPtr.Zero ? topDockBar : fallbackRibbon;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static AutomationElement FindMainRibbon(AutomationElement frame)
    {
        if (frame == null) return null;
        try
        {
            IntPtr hwnd = new IntPtr(frame.Current.NativeWindowHandle);
            if (hwnd != IntPtr.Zero)
            {
                IntPtr fast = FindMainRibbonHwnd(hwnd);
                if (fast != IntPtr.Zero)
                {
                    var fastEl = OneNoteWindow.SafeFromHandle(fast);
                    if (fastEl != null) return fastEl;
                }
            }
        }
        catch (ElementNotAvailableException) { }
        catch (COMException) { }

        AutomationElementCollection docks;
        try
        {
            docks = frame.FindAll(TreeScope.Children,
                new PropertyCondition(AutomationElement.ClassNameProperty, "MsoCommandBarDock"));
        }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }

        var candidateBars = new List<AutomationElement>();
        foreach (AutomationElement dock in docks)
        {
            AutomationElementCollection bars;
            try
            {
                bars = dock.FindAll(TreeScope.Children,
                    new PropertyCondition(AutomationElement.ClassNameProperty, "MsoCommandBar"));
            }
            catch (ElementNotAvailableException) { continue; }
            catch (COMException) { continue; }

            foreach (AutomationElement bar in bars)
            {
                try
                {
                    if (String.Equals(bar.Current.Name, "Ribbon", StringComparison.OrdinalIgnoreCase))
                        return bar;
                }
                catch (ElementNotAvailableException) { continue; }
                catch (COMException) { continue; }
                candidateBars.Add(bar);
            }
        }

        foreach (AutomationElement bar in candidateBars)
        {
            if (FindTab(bar, "TabInk") != null) return bar;
            if (Find(bar, TreeScope.Descendants, AutomationElement.ClassNameProperty, "NetUIRibbonTab") != null)
                return bar;
        }
        return candidateBars.Count > 0 ? candidateBars[0] : null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static string SelectedTabId(AutomationElement ribbon)
    {
        if (ribbon == null) return null;
        try
        {
            var cache = new CacheRequest();
            cache.TreeScope = TreeScope.Element;
            cache.AutomationElementMode = AutomationElementMode.Full;
            cache.Add(AutomationElement.AutomationIdProperty);
            cache.Add(SelectionItemPattern.Pattern);
            cache.Add(SelectionItemPattern.IsSelectedProperty);

            AutomationElementCollection tabs;
            using (cache.Activate())
            {
                tabs = ribbon.FindAll(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIRibbonTab"));
            }
            foreach (AutomationElement t in tabs)
            {
                object patObj;
                if (t.TryGetCachedPattern(SelectionItemPattern.Pattern, out patObj))
                {
                    var s = patObj as SelectionItemPattern;
                    if (s != null && s.Cached.IsSelected) return t.Cached.AutomationId;
                }
            }
        }
        catch (ElementNotAvailableException) { }
        catch (InvalidOperationException) { }
        catch (COMException) { }
        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static ExpandCollapsePattern FindRibbonExpander(AutomationElement ribbon)
    {
        if (ribbon == null) return null;
        Rect barRect = Rect.Empty;
        try { barRect = ribbon.Current.BoundingRectangle; }
        catch (ElementNotAvailableException) { }
        catch (COMException) { }

        AutomationElementCollection anchors;
        try
        {
            var cache = new CacheRequest();
            cache.TreeScope = TreeScope.Element;
            cache.AutomationElementMode = AutomationElementMode.Full;
            cache.Add(AutomationElement.AutomationIdProperty);
            cache.Add(AutomationElement.NameProperty);
            cache.Add(AutomationElement.BoundingRectangleProperty);
            cache.Add(ExpandCollapsePattern.Pattern);
            cache.Add(ExpandCollapsePattern.ExpandCollapseStateProperty);

            using (cache.Activate())
            {
                anchors = ribbon.FindAll(TreeScope.Descendants, new AndCondition(
                    new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIAnchor"),
                    new PropertyCondition(AutomationElement.IsExpandCollapsePatternAvailableProperty, true)));
            }
        }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }

        ExpandCollapsePattern fallback = null;
        foreach (AutomationElement handle in anchors)
        {
            try
            {
                object patObj;
                if (!handle.TryGetCachedPattern(ExpandCollapsePattern.Pattern, out patObj)) continue;
                var pattern = patObj as ExpandCollapsePattern;
                if (pattern == null || pattern.Cached.ExpandCollapseState != ExpandCollapseState.Collapsed) continue;
                string id = handle.Cached.AutomationId ?? String.Empty;
                string name = handle.Cached.Name ?? String.Empty;
                if (name.IndexOf("Display Options", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                Rect rect = handle.Cached.BoundingRectangle;

                if (String.IsNullOrEmpty(id) && !barRect.IsEmpty && barRect.Width > 0 && rect.Width >= barRect.Width / 3)
                    return pattern;

                if (id.IndexOf("Ribbon", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("Ribbon", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("Expand", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (String.IsNullOrEmpty(id) && String.IsNullOrEmpty(name) && rect.Width >= 24))
                {
                    if (fallback == null) fallback = pattern;
                }
            }
            catch (ElementNotAvailableException) { }
            catch (InvalidOperationException) { }
            catch (COMException) { }
        }
        return fallback;
    }

    static void AddUniqueGroup(List<AutomationElement> seen, List<ExpandCollapsePattern> target,
        AutomationElement el, ExpandCollapsePattern ec)
    {
        for (int i = 0; i < seen.Count; i++)
        {
            try { if (Automation.Compare(seen[i], el)) return; }
            catch (ElementNotAvailableException) { }
            catch (COMException) { }
        }
        seen.Add(el);
        target.Add(ec);
    }

    // A Pens shortcut on the Quick Access Toolbar can be present on every tab.
    // It must not stop a command from navigating to Draw.
    internal static bool IsPensGroup(string name, string id, Target target)
    {
        if (target == Target.View || (target == Target.DrawCommand && id == "InkToolbox")) return false;
        return name.Equals("Pens", StringComparison.OrdinalIgnoreCase) ||
            id.Equals("GroupInkPens", StringComparison.OrdinalIgnoreCase) ||
            id.Equals("GroupPens", StringComparison.OrdinalIgnoreCase);
    }

    // Check collapsed groups and the tab-specific overflow in one cached walk.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static List<ExpandCollapsePattern> FindCollapsedGroups(IntPtr frame, AutomationElement ribbon, Target target)
    {
        var ordered = new List<ExpandCollapsePattern>();
        var toolsGroups = new List<ExpandCollapsePattern>();
        var pensGroups = new List<ExpandCollapsePattern>();
        var seen = new List<AutomationElement>();

        var roots = new List<AutomationElement>();
        foreach (var popup in OneNoteWindow.FindOwnedPopups(frame)) roots.Add(popup);
        if (ribbon != null) roots.Add(ribbon);

        var expandCache = new CacheRequest();
        expandCache.TreeScope = TreeScope.Element;
        expandCache.AutomationElementMode = AutomationElementMode.Full;
        expandCache.Add(AutomationElement.NameProperty);
        expandCache.Add(AutomationElement.ClassNameProperty);
        expandCache.Add(AutomationElement.AutomationIdProperty);
        expandCache.Add(ExpandCollapsePattern.Pattern);
        expandCache.Add(ExpandCollapsePattern.ExpandCollapseStateProperty);

        Condition expandCond = new AndCondition(
            new PropertyCondition(AutomationElement.IsExpandCollapsePatternAvailableProperty, true),
            new OrCondition(
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIOverflowAnchor"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIAnchor"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIRibbonButton"),
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUISplitButton")));

        foreach (var root in roots)
        {
            try
            {
                AutomationElementCollection candidates;
                using (expandCache.Activate())
                {
                    candidates = root.FindAll(TreeScope.Descendants, expandCond);
                }
                foreach (AutomationElement el in candidates)
                {
                    try
                    {
                        object patObj;
                        if (!el.TryGetCachedPattern(ExpandCollapsePattern.Pattern, out patObj)) continue;
                        var ec = patObj as ExpandCollapsePattern;
                        if (ec == null || ec.Cached.ExpandCollapseState != ExpandCollapseState.Collapsed) continue;
                        string name = (el.Cached.Name ?? String.Empty).Trim();
                        string id = el.Cached.AutomationId ?? String.Empty;
                        if (el.Cached.ClassName == "NetUIOverflowAnchor")
                        {
                            if (name == OverflowName(target)) AddUniqueGroup(seen, ordered, el, ec);
                            continue;
                        }
                        if (target == Target.View) continue;
                        if (name.Equals("Tools", StringComparison.OrdinalIgnoreCase) ||
                            name.Equals("Drawing Tools", StringComparison.OrdinalIgnoreCase) ||
                            id.Equals("GroupInkTools", StringComparison.OrdinalIgnoreCase) ||
                            id.Equals("GroupTools", StringComparison.OrdinalIgnoreCase) ||
                            id.Equals("TabInkTools", StringComparison.OrdinalIgnoreCase))
                        {
                            AddUniqueGroup(seen, toolsGroups, el, ec);
                        }
                        else if (IsPensGroup(name, id, target))
                        {
                            AddUniqueGroup(seen, pensGroups, el, ec);
                        }
                    }
                    catch (ElementNotAvailableException) { }
                    catch (InvalidOperationException) { }
                    catch (COMException) { }
                }

                // Only inspect NetUIChunk wrappers if direct anchor matching found nothing in this root.
                if (target != Target.View && ordered.Count == 0 && toolsGroups.Count == 0 && pensGroups.Count == 0)
                {
                    var chunkCache = new CacheRequest();
                    chunkCache.TreeScope = TreeScope.Element | TreeScope.Children;
                    chunkCache.AutomationElementMode = AutomationElementMode.Full;
                    chunkCache.Add(AutomationElement.NameProperty);
                    chunkCache.Add(AutomationElement.ClassNameProperty);
                    chunkCache.Add(ExpandCollapsePattern.Pattern);
                    chunkCache.Add(ExpandCollapsePattern.ExpandCollapseStateProperty);

                    AutomationElementCollection chunks;
                    using (chunkCache.Activate())
                    {
                        chunks = root.FindAll(TreeScope.Descendants,
                            new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIChunk"));
                    }
                    foreach (AutomationElement chunk in chunks)
                    {
                        try
                        {
                            string cname = (chunk.Cached.Name ?? String.Empty).Trim();
                            bool isTools = cname.Equals("Tools", StringComparison.OrdinalIgnoreCase) ||
                                cname.Equals("Drawing Tools", StringComparison.OrdinalIgnoreCase);
                            bool isPens = cname.Equals("Pens", StringComparison.OrdinalIgnoreCase);
                            if (!isTools && !isPens) continue;
                            foreach (AutomationElement child in chunk.CachedChildren)
                            {
                                object patObj;
                                if (!child.TryGetCachedPattern(ExpandCollapsePattern.Pattern, out patObj)) continue;
                                var ec = patObj as ExpandCollapsePattern;
                                if (ec != null && ec.Cached.ExpandCollapseState == ExpandCollapseState.Collapsed)
                                {
                                    AddUniqueGroup(seen, isTools ? toolsGroups : pensGroups, child, ec);
                                    break;
                                }
                            }
                        }
                        catch (ElementNotAvailableException) { }
                        catch (InvalidOperationException) { }
                        catch (COMException) { }
                    }
                }
            }
            catch (ElementNotAvailableException) { }
            catch (COMException) { }
        }

        if (target == Target.DrawCommand)
        {
            ordered.AddRange(toolsGroups);
            ordered.AddRange(pensGroups);
        }
        else
        {
            ordered.AddRange(pensGroups);
            ordered.AddRange(toolsGroups);
        }
        return ordered;
    }

    static bool TryVisitAll(IntPtr frame, AutomationElement ribbon, bool temporary, SurfaceVisitor visitor)
    {
        foreach (var popup in OneNoteWindow.FindOwnedPopups(frame))
            if (visitor(popup, true)) return true;
        if (ribbon != null && visitor(ribbon, temporary)) return true;
        return false;
    }

    static bool TryVisitNewPopupsFirst(IntPtr frame, Dictionary<IntPtr, bool> previousPopups, SurfaceVisitor visitor)
    {
        var hwnds = OneNoteWindow.FindOwnedPopupHwnds(frame);
        // Check newly opened dropdown popups first (usually tiny 4-item menus).
        for (int i = 0; i < hwnds.Count; i++)
        {
            if (previousPopups.ContainsKey(hwnds[i])) continue;
            var el = OneNoteWindow.SafeFromHandle(hwnds[i]);
            if (el != null && visitor(el, true)) return true;
        }
        for (int i = 0; i < hwnds.Count; i++)
        {
            if (!previousPopups.ContainsKey(hwnds[i])) continue;
            var el = OneNoteWindow.SafeFromHandle(hwnds[i]);
            if (el != null && visitor(el, true)) return true;
        }
        return false;
    }

    internal static void SafeCollapse(ExpandCollapsePattern pattern)
    {
        if (pattern == null) return;
        try
        {
            if (pattern.Current.ExpandCollapseState == ExpandCollapseState.Expanded)
                pattern.Collapse();
        }
        catch (ElementNotAvailableException) { }
        catch (InvalidOperationException) { }
        catch (COMException) { }
    }

    // An overflow action may dismiss the entire docked ribbon. Reacquire the
    // previous tab by ID instead of selecting a detached UIA element.
    static void RestoreTab(IntPtr frame, AutomationElement ribbon, string id)
    {
        if (String.IsNullOrEmpty(id) || OneNoteWindow.ActiveFrame() != frame) return;
        ExpandCollapsePattern reopened = null;
        try
        {
            var tab = FindTab(ribbon, id);
            if (tab == null)
            {
                var expander = FindRibbonExpander(ribbon);
                if (expander == null || OneNoteWindow.ActiveFrame() != frame) return;
                expander.Expand();
                reopened = expander;
                for (int n = 0; n < 8 && OneNoteWindow.ActiveFrame() == frame; n++)
                {
                    tab = FindTab(ribbon, id);
                    if (tab != null) break;
                    Thread.Sleep(15);
                }
            }
            var selection = Pattern<SelectionItemPattern>(tab, SelectionItemPattern.Pattern);
            if (selection != null && !selection.Current.IsSelected && OneNoteWindow.ActiveFrame() == frame)
                selection.Select();
        }
        catch (ElementNotAvailableException) { }
        catch (InvalidOperationException) { }
        catch (COMException) { }
        finally { SafeCollapse(reopened); }
    }

    public static bool WithDrawSurface(IntPtr frame, bool restoreTab, SurfaceVisitor visitor)
    {
        bool ribbonChanged;
        AutomationElement savedPage;
        return WithDrawSurface(frame, restoreTab, false, visitor, out ribbonChanged, out savedPage);
    }

    public static bool WithDrawSurface(IntPtr frame, bool restoreTab, SurfaceVisitor visitor,
        out bool ribbonChanged, out AutomationElement savedPage)
    {
        return WithDrawSurface(frame, restoreTab, false, visitor, out ribbonChanged, out savedPage);
    }

    // Ensures Draw tools/pens are accessible across Normal (any tab), Show-Tabs-Only,
    // Full Page View (floating toolbar or auto-hide ribbon), and Dock to Desktop.
    public static bool WithDrawSurface(IntPtr frame, bool restoreTab, bool preferToolsGroup,
        SurfaceVisitor visitor, out bool ribbonChanged, out AutomationElement savedPage)
    {
        return WithRibbonSurface(frame, restoreTab, preferToolsGroup ? Target.DrawCommand : Target.Pens,
            visitor, out ribbonChanged, out savedPage);
    }

    // When another tab is active, its commands and groups cannot satisfy this
    // request. Leave already-open flyouts and the Quick Access pen gallery alone.
    static AutomationElement InactiveCommandTab(AutomationElement tab)
    {
        var selection = Pattern<SelectionItemPattern>(tab, SelectionItemPattern.Pattern);
        try { return selection != null && !selection.Current.IsSelected ? tab : null; }
        catch (ElementNotAvailableException) { return null; }
        catch (InvalidOperationException) { return null; }
        catch (COMException) { return null; }
    }

    internal static bool WithRibbonSurface(IntPtr frame, bool restoreTab, Target target,
        SurfaceVisitor visitor, out bool ribbonChanged, out AutomationElement savedPage)
    {
        string tabId = target == Target.View ? "TabView" : "TabInk";
        ribbonChanged = false;
        savedPage = null;
        if (frame == IntPtr.Zero || OneNoteWindow.ActiveFrame() != frame) return false;

        // Fast path 1: F11 floating ink toolbar (direct visible MsoCommandBar child of frame).
        IntPtr floatingHwnd = IntPtr.Zero;
        while ((floatingHwnd = OneNoteWindow.FindWindowEx(frame, floatingHwnd, "MsoCommandBar", null)) != IntPtr.Zero)
        {
            if (!OneNoteWindow.IsWindowVisible(floatingHwnd)) continue;
            var bar = OneNoteWindow.SafeFromHandle(floatingHwnd);
            if (bar != null && visitor(bar, false)) return true;
        }

        // Fast path 2: Main ribbon via Win32 HWND (avoids top-level UIA tree walks).
        IntPtr ribbonHwnd = FindMainRibbonHwnd(frame);
        AutomationElement ribbon = ribbonHwnd != IntPtr.Zero ? OneNoteWindow.SafeFromHandle(ribbonHwnd) : null;
        AutomationElement tabEl = null;
        ExpandCollapsePattern expander = null;
        if (target != Target.Pens && ribbon != null && !OneNoteWindow.HasOpenDropdown(frame))
        {
            var tab = FindTab(ribbon, tabId);
            if (tab == null) expander = FindRibbonExpander(ribbon);
            else tabEl = InactiveCommandTab(tab);
        }
        var readyGroups = new List<ExpandCollapsePattern>();
        if (tabEl == null)
        {
            if (expander == null && ribbon != null && visitor(ribbon, false)) return true;
            foreach (var popup in OneNoteWindow.FindOwnedPopups(frame))
                if (visitor(popup, true)) { ribbonChanged = true; return true; }
            if (expander == null) readyGroups = FindCollapsedGroups(frame, ribbon, target);
        }

        if (expander == null && tabEl == null && readyGroups.Count == 0)
        {
            tabEl = FindTab(ribbon, tabId);
            if (tabEl == null) expander = FindRibbonExpander(ribbon);
            if (tabEl == null && expander == null)
            {
                var alt = FindMainRibbon(OneNoteWindow.SafeFromHandle(frame));
                if (alt != null && alt != ribbon)
                {
                    ribbon = alt;
                    if (visitor(ribbon, false)) return true;
                    readyGroups = FindCollapsedGroups(frame, ribbon, target);
                    if (readyGroups.Count == 0) tabEl = FindTab(ribbon, tabId);
                }
            }
        }

        // Slow path: about to expand/switch the ribbon or a collapsed group. Lazily capture page focus.
        savedPage = OneNoteWindow.SavePageFocus(frame);
        ribbonChanged = true;

        ExpandCollapsePattern expandedRibbon = null;
        ExpandCollapsePattern expandedTab = null;
        string previousTab = null;

        try
        {
            // Step A: Auto-hidden ribbon (F11 without floating bar, or Dock to Desktop auto-hide).
            if (readyGroups.Count == 0 && tabEl == null && ribbon != null)
            {
                if (expander == null) expander = FindRibbonExpander(ribbon);
                if (expander != null && OneNoteWindow.ActiveFrame() == frame)
                {
                    expander.Expand();
                    expandedRibbon = expander;
                    for (int i = 0; i < 8 && OneNoteWindow.ActiveFrame() == frame; i++)
                    {
                        if (target != Target.Pens && !OneNoteWindow.HasOpenDropdown(frame))
                            tabEl = InactiveCommandTab(FindTab(ribbon, tabId));
                        if (tabEl != null) break;
                        if (TryVisitAll(frame, ribbon, true, visitor)) return true;
                        readyGroups = FindCollapsedGroups(frame, ribbon, target);
                        if (readyGroups.Count > 0) break;

                        foreach (var p in OneNoteWindow.FindOwnedPopups(frame))
                        {
                            tabEl = FindTab(p, tabId);
                            if (tabEl != null) break;
                        }
                        if (tabEl == null) tabEl = FindTab(ribbon, tabId);
                        if (tabEl != null) break;
                        Thread.Sleep(15);
                    }
                }
            }

            // Step B: Switch tabs only when the target group isn't already accessible.
            // Re-selecting an already-open Draw tab in Docked/Show-Tabs-Only mode can collapse it!
            if (readyGroups.Count == 0 && tabEl != null && OneNoteWindow.ActiveFrame() == frame)
            {
                var tabExpand = Pattern<ExpandCollapsePattern>(tabEl, ExpandCollapsePattern.Pattern);
                var tabSelect = Pattern<SelectionItemPattern>(tabEl, SelectionItemPattern.Pattern);
                if (tabExpand != null && tabExpand.Current.ExpandCollapseState == ExpandCollapseState.Collapsed)
                {
                    tabExpand.Expand();
                    expandedTab = tabExpand;
                }
                else if (tabSelect != null)
                {
                    bool wasSelected = false;
                    try { wasSelected = tabSelect.Current.IsSelected; }
                    catch (ElementNotAvailableException) { }
                    catch (COMException) { }

                    if (restoreTab && !wasSelected && (expandedRibbon == null || target == Target.View))
                        previousTab = SelectedTabId(ribbon);
                    if (OneNoteWindow.ActiveFrame() != frame) return false;
                    tabSelect.Select();
                }
                else
                {
                    var inv = Pattern<InvokePattern>(tabEl, InvokePattern.Pattern);
                    if (inv != null) inv.Invoke();
                }

                for (int i = 0; i < 8 && OneNoteWindow.ActiveFrame() == frame; i++)
                {
                    if (TryVisitAll(frame, ribbon, true, visitor)) return true;
                    readyGroups = FindCollapsedGroups(frame, ribbon, target);
                    if (readyGroups.Count > 0) break;
                    Thread.Sleep(15);
                }
            }

            // Step C: Narrow windows use dropdowns or an inline More Commands menu.
            if (OneNoteWindow.ActiveFrame() == frame)
            {
                if (readyGroups.Count == 0)
                    readyGroups = FindCollapsedGroups(frame, ribbon, target);

                for (int g = 0; g < readyGroups.Count && OneNoteWindow.ActiveFrame() == frame; g++)
                {
                    var groupExpand = readyGroups[g];
                    bool opened = false;
                    try
                    {
                        if (groupExpand.Current.ExpandCollapseState != ExpandCollapseState.Collapsed) continue;
                        var beforePopups = new Dictionary<IntPtr, bool>();
                        foreach (IntPtr h in OneNoteWindow.FindOwnedPopupHwnds(frame)) beforePopups[h] = true;

                        if (OneNoteWindow.ActiveFrame() != frame) return false;
                        groupExpand.Expand();
                        opened = true;
                        for (int i = 0; i < 8 && OneNoteWindow.ActiveFrame() == frame; i++)
                        {
                            if (TryVisitNewPopupsFirst(frame, beforePopups, visitor)) return true;
                            // An empty popup HWND can precede the actual items under the ribbon anchor.
                            if (ribbon != null && visitor(ribbon, true)) return true;
                            Thread.Sleep(15);
                        }
                    }
                    catch (ElementNotAvailableException) { }
                    catch (InvalidOperationException) { }
                    catch (COMException) { }
                    finally
                    {
                        if (opened) SafeCollapse(groupExpand);
                    }
                }
            }
            return false;
        }
        finally
        {
            SafeCollapse(expandedTab);
            RestoreTab(frame, ribbon, previousTab);
            SafeCollapse(expandedRibbon);
        }
    }
}
