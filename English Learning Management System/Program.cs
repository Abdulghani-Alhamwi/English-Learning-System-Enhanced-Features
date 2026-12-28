using English_Learning_Management_System.Screens;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace English_Learning_Management_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();


        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();//This will always show application forms at 100 scal = 96 DPI

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLFFirstLoad());
        }
    }
}
