using System;
using System.Windows.Forms;
using Windforms_Toko_Roti.Views;

namespace Windforms_Toko_Roti
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Masuk());
        }
    }
}