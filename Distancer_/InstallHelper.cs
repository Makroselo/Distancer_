using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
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

        public static string StartMenuShortcutPath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
                "Programs",
                "Distancer+.lnk");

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
                CreateStartMenuShortcut(targetExe);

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

        public static void EnsureStartMenuShortcut(string? exePath = null)
        {
            string targetExe = Path.GetFullPath(exePath ?? Application.ExecutablePath);
            if (!File.Exists(StartMenuShortcutPath))
            {
                CreateStartMenuShortcut(targetExe);
                return;
            }

            try
            {
                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null)
                    return;

                object? shell = Activator.CreateInstance(shellType);
                if (shell == null)
                    return;

                object? shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { StartMenuShortcutPath });

                if (shortcut == null)
                    return;

                Type shortcutType = shortcut.GetType();
                string? existingTarget = shortcutType.InvokeMember(
                    "TargetPath",
                    BindingFlags.GetProperty,
                    null,
                    shortcut,
                    null) as string;

                if (!string.Equals(existingTarget, targetExe, StringComparison.OrdinalIgnoreCase))
                {
                    WriteShortcutProperties(shortcut, shortcutType, targetExe);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"EnsureStartMenuShortcut failed: {ex}");
            }
        }

        public static void CreateStartMenuShortcut(string? exePath = null)
        {
            try
            {
                string targetExe = Path.GetFullPath(exePath ?? Application.ExecutablePath);
                string? startMenuDir = Path.GetDirectoryName(StartMenuShortcutPath);
                if (!string.IsNullOrEmpty(startMenuDir))
                    Directory.CreateDirectory(startMenuDir);

                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null)
                    return;

                object? shell = Activator.CreateInstance(shellType);
                if (shell == null)
                    return;

                object? shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { StartMenuShortcutPath });

                if (shortcut == null)
                    return;

                WriteShortcutProperties(shortcut, shortcut.GetType(), targetExe);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CreateStartMenuShortcut failed: {ex}");
            }
        }

        private static void WriteShortcutProperties(object shortcut, Type shortcutType, string targetExe)
        {
            string workDir = Path.GetDirectoryName(targetExe) ?? TargetDirectory;
            shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetExe });
            shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workDir });
            shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { $"{targetExe},0" });
            shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "Distancer+" });
            shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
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
