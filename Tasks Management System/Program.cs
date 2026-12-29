using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using To_Do_List_Project.Screens;

namespace To_Do_List_Project
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        static void Main()
        {
            SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmProgramLifeCycleManager());
        }
    }
}
