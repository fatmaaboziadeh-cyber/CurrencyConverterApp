using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;

namespace CurrencyConverterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            culture.DateTimeFormat.Calendar = new GregorianCalendar();
            culture.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd";
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (HomeForm mainForm = new HomeForm())
                {
                    Application.Run(mainForm);

                    if (!mainForm.IsLoggedOut)
                        break;
                }
            }
        }
    }
}