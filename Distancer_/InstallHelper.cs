using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Distancer_
{
    internal static class InstallHelper
    {
        public static string TargetDirectory =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs",
                "Distancer+");

        public static string TargetExePath =>
            Path.Combine(TargetDirectory, "Distancer+.exe");

        public static bool IsInstalledInPrograms(string? exePath = null)
        {
            try
            {
                string current = Path.GetFullPath(exePath ?? Application.ExecutablePath);
                string target = Path.GetFullPath(TargetExePath);
                return string.Equals(current, target, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool MoveToProgramsAndRestart(bool showOnRestart = true)
        {
            try
            {
                string currentExe = Path.GetFullPath(Application.ExecutablePath);
                string targetExe = Path.GetFullPath(TargetExePath);

                if (string.Equals(currentExe, targetExe, StringComparison.OrdinalIgnoreCase))
                    return false;

                Directory.CreateDirectory(TargetDirectory);
                File.Copy(currentExe, targetExe, overwrite: true);

                string escapedCurrent = currentExe.Replace("'", "''");
                string escapedTarget = targetExe.Replace("'", "''");
                int currentPid = Process.GetCurrentProcess().Id;
                string restartArgsClause = showOnRestart ? " -ArgumentList '--show'" : string.Empty;

                string psScript =
                    $"Wait-Process -Id {currentPid} -ErrorAction SilentlyContinue; " +
                    "Start-Sleep -Milliseconds 250; " +
                    $"Remove-Item -LiteralPath '{escapedCurrent}' -Force -ErrorAction SilentlyContinue; " +
                    $"if (Test-Path -LiteralPath '{escapedTarget}') {{ Start-Process -FilePath '{escapedTarget}'{restartArgsClause} }}";

                string encodedCommand = Convert.ToBase64String(Encoding.Unicode.GetBytes(psScript));

                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -WindowStyle Hidden -EncodedCommand {encodedCommand}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                });

                Application.Exit();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MoveToProgramsAndRestart failed: {ex}");
                return false;
            }
        }

        public static void OpenCurrentLocation()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                if (File.Exists(exePath))
                {
                    Process.Start("explorer.exe", $"/select,\"{exePath}\"");
                }
                else
                {
                    string? dir = Path.GetDirectoryName(exePath);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        Process.Start("explorer.exe", $"\"{dir}\"");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }
}
