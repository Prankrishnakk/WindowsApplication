using System;
using System.Windows.Forms;

namespace WinFormsApp.Utils
{
    public static class GlobalExceptionHandler
    {
        public static void Register()
        {
          
            Application.ThreadException += (sender, e) =>
            {
                ShowError(e.Exception);
            };


            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    ShowError(ex);
                }
            };
        }

        private static void ShowError(Exception ex)
        {
           

            MessageBox.Show(
                $"An unexpected error occurred:\n{ex.Message}",
                "Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
