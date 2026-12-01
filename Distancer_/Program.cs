using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Distancer_
{
    internal static class Program
    {
        private const string MutexName = @"Local\DistancerPlus_SingleInstance_Mutex";
        internal static readonly int WM_SHOW_EXISTING = RegisterWindowMessage("DistancerPlus_ShowExistingInstance");

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int dwProcessId);

        private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xffff);
        private const int ASFW_ANY = -1;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            using var singleInstanceMutex = new Mutex(true, MutexName, out bool createdNew);
            if (!createdNew)
            {
                AllowSetForegroundWindow(ASFW_ANY);
                if (WM_SHOW_EXISTING != 0)
                {
                    PostMessage(HWND_BROADCAST, WM_SHOW_EXISTING, IntPtr.Zero, IntPtr.Zero);
                }
                return;
            }

            bool launchedWithGame = Array.Exists(
                args,
                a => string.Equals(a, "--with-game", StringComparison.OrdinalIgnoreCase));

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(launchedWithGame));
        }
    }
}
