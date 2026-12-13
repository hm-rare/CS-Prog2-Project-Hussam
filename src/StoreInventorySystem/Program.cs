using System;
using System.Threading;
using System.Windows.Forms;
using StoreInventorySystem.Forms;

namespace StoreInventorySystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Last line of defence: any exception not caught inside the form
            Application.ThreadException += OnUnhandledException;

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("The application has to close because of an error:\n\n" + ex.Message,
                    "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void OnUnhandledException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("An unexpected error occurred:\n\n" + e.Exception.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
