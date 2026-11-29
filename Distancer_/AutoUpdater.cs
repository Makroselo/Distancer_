using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distancer_
{
    internal static class AutoUpdater
    {
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/Makroselo/Distancer_/releases/latest";
        private const string UserAgent = "Distancer_-Updater";

        /// <summary>
        /// Checks GitHub Releases in the background and prompts the user to update if a newer version exists.
        /// </summary>
        public static async Task CheckForUpdatesAsync(Form owner)
        {
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                ReleaseInfo? latest = await Task.Run(FetchLatestRelease).ConfigureAwait(false);
                if (latest == null)
                    return;

                Version currentVersion = NormalizeVersion(Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0, 0));
                if (NormalizeVersion(latest.Version) <= currentVersion)
                    return;

                if (owner.IsDisposed || !owner.IsHandleCreated)
                    return;

                DialogResult choice = DialogResult.No;
                owner.Invoke((Action)(() =>
                {
                    if (!owner.IsDisposed)
                    {
                        choice = MessageBox.Show(
                            owner,
                            $"Yeni sürüm mevcut: v{latest.Version.ToString(3)}\n" +
                            $"Mevcut sürüm: v{currentVersion.ToString(3)}\n\n" +
                            "Şimdi indirip güncellemek ister misiniz?",
                            "Distancer_ Güncelleme",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);
                    }
                }));

                if (choice != DialogResult.Yes)
                    return;

                await DownloadAndApplyUpdateAsync(owner, latest.DownloadUrl).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AutoUpdater check failed: {ex}");
            }
        }

        private static ReleaseInfo? FetchLatestRelease()
        {
            var request = (HttpWebRequest)WebRequest.Create(LatestReleaseApiUrl);
            request.Method = "GET";
            request.UserAgent = UserAgent;
            request.Accept = "application/vnd.github+json";
            request.Timeout = 5000;
            request.ReadWriteTimeout = 5000;

            using var response = (HttpWebResponse)request.GetResponse();
            if (response.StatusCode != HttpStatusCode.OK)
                return null;

            using Stream stream = response.GetResponseStream();
            if (stream == null)
                return null;

            using var reader = new StreamReader(stream, Encoding.UTF8);
            string json = reader.ReadToEnd();

            Match tagMatch = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
            if (!tagMatch.Success)
                return null;

            string rawTag = tagMatch.Groups[1].Value.Trim().TrimStart('v', 'V');
            if (!Version.TryParse(rawTag, out Version? parsedVersion))
                return null;

            Match exeMatch = Regex.Match(
                json,
                "\"browser_download_url\"\\s*:\\s*\"(https://[^\"]+/Distancer(?:\\+|%2B|_)\\.exe)\"",
                RegexOptions.IgnoreCase);

            if (!exeMatch.Success)
            {
                exeMatch = Regex.Match(
                    json,
                    "\"browser_download_url\"\\s*:\\s*\"(https://[^\"]+\\.exe)\"",
                    RegexOptions.IgnoreCase);
            }

            if (!exeMatch.Success)
                return null;

            return new ReleaseInfo(parsedVersion, exeMatch.Groups[1].Value);
        }

        private static async Task DownloadAndApplyUpdateAsync(Form owner, string downloadUrl)
        {
            string tempExePath = Path.Combine(Path.GetTempPath(), $"Distancer_update_{Guid.NewGuid():N}.exe");
            string batchPath = Path.Combine(Path.GetTempPath(), $"Distancer_updater_{Guid.NewGuid():N}.bat");

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add(HttpRequestHeader.UserAgent, UserAgent);
                    await client.DownloadFileTaskAsync(new Uri(downloadUrl), tempExePath).ConfigureAwait(false);
                }

                if (!IsValidExecutable(tempExePath))
                {
                    TryDeleteFile(tempExePath);
                    ShowErrorOnUi(owner, "İndirilen güncelleme dosyası geçerli bir çalıştırılabilir dosya değil.");
                    return;
                }

                string currentExePath = Application.ExecutablePath;
                int currentPid = Process.GetCurrentProcess().Id;

                string script =
                    "@echo off\r\n" +
                    ":waitloop\r\n" +
                    $"tasklist /FI \"PID eq {currentPid}\" 2>NUL | find \"{currentPid}\" >NUL\r\n" +
                    "if not errorlevel 1 (\r\n" +
                    "    timeout /t 1 /nobreak >NUL\r\n" +
                    "    goto waitloop\r\n" +
                    ")\r\n" +
                    $"move /y \"{tempExePath}\" \"{currentExePath}\" >NUL\r\n" +
                    "if errorlevel 1 (\r\n" +
                    "    timeout /t 1 /nobreak >NUL\r\n" +
                    $"    move /y \"{tempExePath}\" \"{currentExePath}\" >NUL\r\n" +
                    ")\r\n" +
                    $"start \"\" \"{currentExePath}\"\r\n" +
                    "del \"%~f0\" >NUL 2>&1\r\n";

                File.WriteAllText(batchPath, script, Encoding.Default);

                var startInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c \"{batchPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Process.Start(startInfo);

                if (!owner.IsDisposed && owner.IsHandleCreated)
                    owner.Invoke((Action)Application.Exit);
                else
                    Application.Exit();
            }
            catch (Exception ex)
            {
                TryDeleteFile(tempExePath);
                TryDeleteFile(batchPath);
                ShowErrorOnUi(owner, $"Güncelleme indirilirken hata oluştu:\n{ex.Message}");
            }
        }

        private static bool IsValidExecutable(string path)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length < 10_000)
                return false;

            using FileStream fs = File.OpenRead(path);
            return fs.ReadByte() == 0x4D && fs.ReadByte() == 0x5A;
        }

        private static void ShowErrorOnUi(Form owner, string message)
        {
            if (owner.IsDisposed || !owner.IsHandleCreated)
                return;

            owner.Invoke((Action)(() =>
            {
                if (!owner.IsDisposed)
                {
                    MessageBox.Show(owner, message, "Distancer_ Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }));
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // Best-effort cleanup
            }
        }

        private static Version NormalizeVersion(Version v)
        {
            return new Version(
                v.Major,
                v.Minor,
                Math.Max(0, v.Build),
                Math.Max(0, v.Revision));
        }

        private sealed class ReleaseInfo
        {
            public Version Version { get; }
            public string DownloadUrl { get; }

            public ReleaseInfo(Version version, string downloadUrl)
            {
                Version = version;
                DownloadUrl = downloadUrl;
            }
        }
    }
}
