using System;
using System.Windows.Forms;

namespace Distancer_
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            bool launchedWithGame = Array.Exists(
                args,
                a => string.Equals(a, "--with-game", StringComparison.OrdinalIgnoreCase));

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(launchedWithGame));
        }
    }
}
