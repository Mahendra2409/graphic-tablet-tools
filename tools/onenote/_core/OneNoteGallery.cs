using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Automation;

public static class OneNoteGallery
{
    public sealed class GalleryEntry
    {
        public readonly AutomationElement Element;
        public readonly string Name;
        public readonly bool IsEnabled;
        public readonly SelectionItemPattern Selection;
        public readonly bool IsSelected;
        public readonly string FixedKind;
        public readonly int Slot;

        internal GalleryEntry(AutomationElement element, string name, bool isEnabled,
            SelectionItemPattern selection, bool isSelected, string fixedKind, int slot)
        {
            Element = element;
            Name = name;
            IsEnabled = isEnabled;
            Selection = selection;
            IsSelected = isSelected;
            FixedKind = fixedKind;
            Slot = slot;
        }
    }

    public sealed class GallerySnapshot
    {
        public readonly List<GalleryEntry> Entries = new List<GalleryEntry>(12);
        public GalleryEntry Eraser { get; internal set; }
        public int ActiveSlot { get; internal set; }

        public GalleryEntry FindSlot(int slot)
        {
            if (slot <= 0) return null;
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].FixedKind == null && Entries[i].Slot == slot) return Entries[i];
            }
            return null;
        }

        public GalleryEntry FindFixed(string kind)
        {
            if (String.IsNullOrEmpty(kind)) return null;
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].FixedKind == kind) return Entries[i];
            }
            return null;
        }
    }

    // OneNote provides the editable pens and the fixed tools in the same ordered list.
    // Only the built-in tools are identified by name. Every other entry occupies a slot.
    public static string FixedTool(string name)
    {
        if (String.IsNullOrEmpty(name)) return null;
        if (name.StartsWith("Text Pen:", StringComparison.OrdinalIgnoreCase)
            || name.Equals("Text Pen", StringComparison.OrdinalIgnoreCase)) return "Text Pen";
        if (name.StartsWith("Laser Pointer", StringComparison.OrdinalIgnoreCase)) return "Laser Pointer";
        if (name.IndexOf("Eraser", StringComparison.OrdinalIgnoreCase) >= 0) return "Eraser";
        return null;
    }

    internal static int SlotNumber(string fixedKind, ref int count)
    {
        return fixedKind == null ? ++count : 0;
    }

    // Read the Pens gallery once with UIA caching to avoid dozens of COM round-trips.
    public static GallerySnapshot ReadGallery(AutomationElement container)
    {
        if (container == null) return null;
        try
        {
            var gallery = container.FindFirst(TreeScope.Descendants, new AndCondition(
                new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIToolboxPanViewer"),
                new PropertyCondition(AutomationElement.NameProperty, "Pens")));
            if (gallery == null) return null;

            var cache = new CacheRequest();
            cache.TreeScope = TreeScope.Element;
            cache.AutomationElementMode = AutomationElementMode.Full;
            cache.Add(AutomationElement.NameProperty);
            cache.Add(AutomationElement.IsEnabledProperty);
            cache.Add(SelectionItemPattern.Pattern);
            cache.Add(SelectionItemPattern.IsSelectedProperty);

            AutomationElementCollection items;
            using (cache.Activate())
            {
                items = gallery.FindAll(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ClassNameProperty, "NetUIToolboxButtonAnchor"));
            }
            if (items == null || items.Count == 0) return null;

            var snapshot = new GallerySnapshot();
            int slotCounter = 0;
            foreach (AutomationElement item in items)
            {
                string name = String.Empty;
                bool enabled = false;
                SelectionItemPattern sel = null;
                bool selected = false;

                try
                {
                    name = item.Cached.Name ?? String.Empty;
                    enabled = item.Cached.IsEnabled;
                    object patObj;
                    if (item.TryGetCachedPattern(SelectionItemPattern.Pattern, out patObj))
                    {
                        sel = patObj as SelectionItemPattern;
                        if (sel != null) selected = sel.Cached.IsSelected;
                    }
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        name = item.Current.Name ?? String.Empty;
                        enabled = item.Current.IsEnabled;
                        sel = OneNoteRibbon.Pattern<SelectionItemPattern>(item, SelectionItemPattern.Pattern);
                        if (sel != null) selected = sel.Current.IsSelected;
                    }
                    catch (ElementNotAvailableException) { continue; }
                    catch (COMException) { continue; }
                }
                catch (ElementNotAvailableException) { continue; }
                catch (COMException) { continue; }

                string fixedKind = FixedTool(name);
                int slot = SlotNumber(fixedKind, ref slotCounter);
                var entry = new GalleryEntry(item, name, enabled, sel, selected, fixedKind, slot);
                snapshot.Entries.Add(entry);
                if (fixedKind == "Eraser" && snapshot.Eraser == null) snapshot.Eraser = entry;
                if (slot > 0 && selected && snapshot.ActiveSlot == 0) snapshot.ActiveSlot = slot;
            }
            return snapshot.Entries.Count > 0 ? snapshot : null;
        }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }
    }
}
