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
        /// Checks GitHub Releases in the background and either updates silently or prompts the user if a newer version exists.
        /// </summary>
        public static async Task CheckForUpdatesAsync(
            Form owner,
            AppLanguage language = AppLanguage.En,
            bool silentAutoUpdate = false,
            bool launchedWithGame = false)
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

                if (!silentAutoUpdate)
                {
                    DialogResult choice = DialogResult.No;
                    owner.Invoke((Action)(() =>
                    {
                        if (!owner.IsDisposed)
                        {
                            IWin32Window? dialogOwner = owner.Visible ? owner : null;
                            choice = MessageBox.Show(
                                dialogOwner,
                                Strings.UpdateAvailableMessage(language, latest.Version.ToString(3), currentVersion.ToString(3)),
                                Strings.UpdateAvailableTitle(language),
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information);
                        }
                    }));

                    if (choice != DialogResult.Yes)
                        return;
                }

                await DownloadAndApplyUpdateAsync(owner, latest.DownloadUrl, language, silentAutoUpdate, launchedWithGame).ConfigureAwait(false);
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

        private static async Task DownloadAndApplyUpdateAsync(
            Form owner,
            string downloadUrl,
            AppLanguage language,
            bool silent,
            bool launchedWithGame)
        {
            string tempExePath = Path.Combine(Path.GetTempPath(), $"Distancer_update_{Guid.NewGuid():N}.exe");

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
                    if (!silent)
                        ShowErrorOnUi(owner, Strings.UpdateInvalidExe(language), language);
                    return;
                }

                string escapedTemp = tempExePath.Replace("'", "''");
                string escapedCurrent = Application.ExecutablePath.Replace("'", "''");
                int currentPid = Process.GetCurrentProcess().Id;

                bool wasVisible = false;
                if (!owner.IsDisposed && owner.IsHandleCreated)
                    owner.Invoke((Action)(() => wasVisible = !owner.IsDisposed && owner.Visible));

                var restartArgs = new System.Collections.Generic.List<string>();
                if (wasVisible)
                    restartArgs.Add("'--show'");
                if (launchedWithGame)
                    restartArgs.Add("'--with-game'");

                string restartArgsClause = restartArgs.Count > 0
                    ? " -ArgumentList " + string.Join(",", restartArgs)
                    : string.Empty;

                string psScript =
                    $"Wait-Process -Id {currentPid} -ErrorAction SilentlyContinue; " +
                    "Start-Sleep -Milliseconds 300; " +
                    "for ($i = 0; $i -lt 10; $i++) { " +
                    "  try { " +
                    $"    Move-Item -LiteralPath '{escapedTemp}' -Destination '{escapedCurrent}' -Force -ErrorAction Stop; " +
                    "    break " +
                    "  } catch { Start-Sleep -Milliseconds 400 } " +
                    "} " +
                    $"if (Test-Path -LiteralPath '{escapedCurrent}') {{ Start-Process -FilePath '{escapedCurrent}'{restartArgsClause} }}";

                string encodedCommand = Convert.ToBase64String(Encoding.Unicode.GetBytes(psScript));

                var startInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -WindowStyle Hidden -EncodedCommand {encodedCommand}",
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
                if (!silent)
                    ShowErrorOnUi(owner, Strings.UpdateDownloadFailed(language, ex.Message), language);
                else
                    Debug.WriteLine($"Silent AutoUpdater failed: {ex}");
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

        private static void ShowErrorOnUi(Form owner, string message, AppLanguage language)
        {
            if (owner.IsDisposed || !owner.IsHandleCreated)
                return;

            owner.Invoke((Action)(() =>
            {
                if (!owner.IsDisposed)
                {
                    IWin32Window? dialogOwner = owner.Visible ? owner : null;
                    MessageBox.Show(dialogOwner, message, Strings.UpdateErrorTitle(language), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
