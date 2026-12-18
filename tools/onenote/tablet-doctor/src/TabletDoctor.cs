using System;
using System.Windows.Forms;

internal static class TabletDoctor
{
    [STAThread]
    static int Main(string[] args)
    {
        string root = DoctorCatalog.Root;
        bool reportOnly = false;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--report") reportOnly = true;
            else if (args[i] == "--root" && i + 1 < args.Length) root = args[++i];
            else
            {
                Console.Error.WriteLine("Usage: Tablet Doctor.exe [--report] [--root <install folder>]");
                return 2;
            }
        }
        if (reportOnly)
        {
            Report report = Diagnostics.Run(root);
            Console.Write(report.ToString());
            return report.Count(Status.Review) == 0 ? 0 : 1;
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var form = new DoctorForm(root)) Application.Run(form);
        return 0;
    }
}
