using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
            int withGameIndex = Array.FindIndex(
                args,
                a => string.Equals(a, "--with-game", StringComparison.OrdinalIgnoreCase));
            bool launchedWithGame = withGameIndex >= 0;
            bool forceShow = Array.Exists(
                args,
                a => string.Equals(a, "--show", StringComparison.OrdinalIgnoreCase));

            using var singleInstanceMutex = new Mutex(true, MutexName, out bool createdNew);
            if (!createdNew)
            {
                if (launchedWithGame)
                {
                    using Process? gameProc = LaunchForwardedGame(args, withGameIndex);
                    if (gameProc != null)
                    {
                        gameProc.WaitForExit();
                        return;
                    }
                }

                AllowSetForegroundWindow(ASFW_ANY);
                if (WM_SHOW_EXISTING != 0)
                {
                    PostMessage(HWND_BROADCAST, WM_SHOW_EXISTING, IntPtr.Zero, IntPtr.Zero);
                }
                return;
            }

            if (launchedWithGame)
            {
                using Process? _ = LaunchForwardedGame(args, withGameIndex);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(launchedWithGame, forceShow));
        }

        private static Process? LaunchForwardedGame(string[] args, int withGameIndex)
        {
            if (withGameIndex < 0 || withGameIndex + 1 >= args.Length)
                return null;

            string gameExe = args[withGameIndex + 1];
            if (string.IsNullOrWhiteSpace(gameExe))
                return null;

            string gameArgs = string.Join(" ", Enumerable.Range(withGameIndex + 2, args.Length - (withGameIndex + 2))
                .Select(i => QuoteArgIfNeeded(args[i])));

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = gameExe,
                    Arguments = gameArgs,
                    WorkingDirectory = Path.GetDirectoryName(gameExe) ?? string.Empty,
                    UseShellExecute = true
                };
                return Process.Start(psi);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return null;
            }
        }

        private static string QuoteArgIfNeeded(string arg)
        {
            if (string.IsNullOrEmpty(arg))
                return "\"\"";
            if (arg.IndexOfAny(new[] { ' ', '\t', '"' }) < 0)
                return arg;
            return "\"" + arg.Replace("\"", "\\\"") + "\"";
        }
    }
}
