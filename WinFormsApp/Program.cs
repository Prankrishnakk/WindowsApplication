using WinFormsApp.Forms;
using WinFormsApp.Utils;

namespace WinFormsApp
{
    internal static class Program
    {
      
        [STAThread]
        static void Main()
        {
            GlobalExceptionHandler.Register();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}