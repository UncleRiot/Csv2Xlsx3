using System;
using System.Windows.Forms;

namespace Csv2Xlsx3
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            LanguageManager.Initialize();

            if (args != null && args.Length > 0)
            {
                MainForm.ProcessCsvFileSilent(args[0]);
                return;
            }

            // Security review reminder: advisory only, never expires the application.
            // if (DateTime.Today >= new DateTime(2027, 12, 31))
            // {
            //     ModernTheme.ShowMessage(
            //         LanguageManager.T("Message.SecurityReview"),
            //         LanguageManager.T("Message.SecurityReviewCaption"),
            //         MessageBoxIcon.Warning);
            // }

            Application.Run(new MainForm(args));
        }
    }
}