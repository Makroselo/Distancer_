using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distancer_
{
    public partial class Form1 : Form
    {
        // DWM Dark Mode
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        // Global Hotkeys & Clipboard
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(
            IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(
            IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern uint GetClipboardSequenceNumber();

        // SendInput (Hardware-level Mouse Click)
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        private const uint INPUT_MOUSE = 0;
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        private const int WM_HOTKEY = 0x0312;

        private const int HOTKEY_F6 = 0;
        private const int HOTKEY_F7 = 1;
        private const int HOTKEY_F8 = 2;

        private const uint MOD_NOREPEAT = 0x4000;
        private const uint VK_F6 = 0x75;
        private const uint VK_F7 = 0x76;
        private const uint VK_F8 = 0x77;

        // Kalıcı Ayarlar (Registry Yolu)
        private const string RegistryKeyPath = @"Software\Distancer_";

        // F7/F8 Distancer State
        private bool isDistancerActive = true;
        private bool f7Registered = false;
        private bool f8Registered = false;
        private bool triggeredByHotkey = false;

        // F6 AutoClicker State
        private bool isF6Enabled = false; // false = Disabled, true = Standby (Activated durumu kaydedilmez)
        private bool f6Registered = false;
        private volatile bool isAutoClicking = false;
        private CancellationTokenSource clickerCts;

        // Status Timers
        private System.Windows.Forms.Timer f7StatusTimer;
        private System.Windows.Forms.Timer f8StatusTimer;

        private const int STATUS_TIMEOUT = 15000;

        // Coordinate Format
        // Example: x98.43, y110.38
        private static readonly Regex CoordinatePattern = new Regex(
            @"^\s*x\s*[+-]?\d+(?:\.\d+)?\s*,\s*y\s*[+-]?\d+(?:\.\d+)?\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        public Form1()
        {
            InitializeComponent();

            // Kayıtlı buton durumlarını geri yükle
            LoadSavedStates();

            // Initialize timers
            f7StatusTimer = new System.Windows.Forms.Timer();
            f8StatusTimer = new System.Windows.Forms.Timer();

            f7StatusTimer.Interval = STATUS_TIMEOUT;
            f8StatusTimer.Interval = STATUS_TIMEOUT;

            f7StatusTimer.Tick += (s, e) =>
            {
                f7StatusTimer.Stop();

                if (isDistancerActive)
                    SetWaitingStatus(lblF7Status);
            };

            f8StatusTimer.Tick += (s, e) =>
            {
                f8StatusTimer.Stop();

                if (isDistancerActive)
                    SetWaitingStatus(lblF8Status);
            };

            UpdateDistancerStatus();
            UpdateAutoClickerStatus();
        }

        // Son durumları Registry'den oku
        private void LoadSavedStates()
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
                if (key != null)
                {
                    object distancerVal = key.GetValue("DistancerActive");
                    if (distancerVal is int d)
                        isDistancerActive = (d == 1);

                    object f6Val = key.GetValue("F6Standby");
                    if (f6Val is int f)
                        isF6Enabled = (f == 1);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        // Güncel durumları Registry'ye kaydet
        private void SaveStates()
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath);
                if (key != null)
                {
                    key.SetValue("DistancerActive", isDistancerActive ? 1 : 0, RegistryValueKind.DWord);
                    key.SetValue("F6Standby", isF6Enabled ? 1 : 0, RegistryValueKind.DWord);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        // Dark title bar
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            int useDarkMode = 1;

            DwmSetWindowAttribute(
                Handle,
                DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref useDarkMode,
                sizeof(int));
        }

        // Register hotkeys after form is displayed
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (isDistancerActive && !RegisterDistancerHotkeys())
            {
                isDistancerActive = false;
                SaveStates();
                UpdateDistancerStatus();

                MessageBox.Show(
                    "Could not register F7/F8.\nAnother application may be using these keys.",
                    "Hotkey Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (isF6Enabled && !RegisterF6Hotkey())
            {
                isF6Enabled = false;
                SaveStates();
                UpdateAutoClickerStatus();
            }

            _ = AutoUpdater.CheckForUpdatesAsync(this);
        }

        // Register F7 and F8
        private bool RegisterDistancerHotkeys()
        {
            if (!f7Registered)
            {
                f7Registered = RegisterHotKey(
                    Handle, HOTKEY_F7, MOD_NOREPEAT, VK_F7);

                if (!f7Registered)
                    return false;
            }

            if (!f8Registered)
            {
                f8Registered = RegisterHotKey(
                    Handle, HOTKEY_F8, MOD_NOREPEAT, VK_F8);

                if (!f8Registered)
                {
                    UnregisterDistancerHotkeys();
                    return false;
                }
            }

            return true;
        }

        // Register F6
        private bool RegisterF6Hotkey()
        {
            if (!f6Registered)
            {
                f6Registered = RegisterHotKey(
                    Handle, HOTKEY_F6, MOD_NOREPEAT, VK_F6);
            }

            return f6Registered;
        }

        // Receive global hotkey messages
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();

                if (id == HOTKEY_F6 && isF6Enabled)
                {
                    ToggleAutoClicker();
                    return;
                }

                if (isDistancerActive)
                {
                    if (id == HOTKEY_F7)
                    {
                        CaptureClipboard(
                            txtF7, lblF7Status, f7StatusTimer);
                        return;
                    }

                    if (id == HOTKEY_F8)
                    {
                        CaptureClipboard(
                            txtF8, lblF8Status, f8StatusTimer);
                        return;
                    }
                }
            }

            base.WndProc(ref m);
        }

        // Toggle F6 AutoClicker (20 CPS)
        private void ToggleAutoClicker()
        {
            if (isAutoClicking)
            {
                StopAutoClicker();
            }
            else
            {
                StartAutoClicker();
            }

            UpdateAutoClickerStatus();
        }

        private void StartAutoClicker()
        {
            if (isAutoClicking)
                return;

            isAutoClicking = true;
            clickerCts = new CancellationTokenSource();
            CancellationToken token = clickerCts.Token;

            // 20 clicks per second (50 ms cycle) with a brief hold so games register each click
            const double targetIntervalMs = 1000.0 / 20.0;
            const double holdDurationMs = 12.0;

            Task.Run(() =>
            {
                INPUT[] downInput = new INPUT[1];
                downInput[0].type = INPUT_MOUSE;
                downInput[0].mi.dwFlags = MOUSEEVENTF_LEFTDOWN;

                INPUT[] upInput = new INPUT[1];
                upInput[0].type = INPUT_MOUSE;
                upInput[0].mi.dwFlags = MOUSEEVENTF_LEFTUP;

                int inputSize = Marshal.SizeOf(typeof(INPUT));
                Stopwatch sw = Stopwatch.StartNew();
                double nextClickTime = 0;

                while (!token.IsCancellationRequested && isF6Enabled)
                {
                    double now = sw.Elapsed.TotalMilliseconds;
                    if (now >= nextClickTime)
                    {
                        SendInput(1, downInput, inputSize);
                        try
                        {
                            double releaseTime = sw.Elapsed.TotalMilliseconds + holdDurationMs;
                            while (!token.IsCancellationRequested && isF6Enabled && sw.Elapsed.TotalMilliseconds < releaseTime)
                            {
                                Thread.Sleep(1);
                            }
                        }
                        finally
                        {
                            // Always release the mouse button if it was pressed
                            SendInput(1, upInput, inputSize);
                        }

                        now = sw.Elapsed.TotalMilliseconds;
                        nextClickTime += targetIntervalMs;

                        if (nextClickTime < now)
                            nextClickTime = now + targetIntervalMs;
                    }
                    else
                    {
                        double remaining = nextClickTime - now;
                        if (remaining > 2.0)
                            Thread.Sleep(1);
                        else
                            Thread.SpinWait(50);
                    }
                }
            }, token);
        }

        private void StopAutoClicker()
        {
            isAutoClicking = false;
            if (clickerCts != null)
            {
                clickerCts.Cancel();
                clickerCts.Dispose();
                clickerCts = null;
            }
        }

        // Üstteki Buton (rButton2): F6 Disabled / Standby geçişi
        private void rButton2_Click(object sender, EventArgs e)
        {
            if (isF6Enabled)
            {
                StopAutoClicker();
                UnregisterF6Hotkey();
                isF6Enabled = false;
            }
            else
            {
                if (!RegisterF6Hotkey())
                {
                    MessageBox.Show(
                        "Could not register F6.\nAnother application may be using this key.",
                        "Hotkey Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                isF6Enabled = true;
            }

            SaveStates();
            UpdateAutoClickerStatus();
        }

        // Alttaki Buton (rButton1): F7/F8 Active / Inactive geçişi
        private void rButton1_Click(object sender, EventArgs e)
        {
            if (isDistancerActive)
            {
                UnregisterDistancerHotkeys();
                isDistancerActive = false;
            }
            else
            {
                if (!RegisterDistancerHotkeys())
                {
                    MessageBox.Show(
                        "Could not register F7/F8.\nAnother application may be using these keys.",
                        "Hotkey Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                isDistancerActive = true;
            }

            SaveStates();
            UpdateDistancerStatus();
        }

        // Üstteki Buton (rButton2) Görünüm Güncelleme
        private void UpdateAutoClickerStatus()
        {
            Color activeTitleColor = Color.FromArgb(235, 235, 240);
            Color dimmedTitleColor = Color.Gray;

            if (!isF6Enabled)
            {
                // Disabled Modu
                rButton2.Activated = false;
                rButton2.Text = "● Disabled";
                rButton2.ForeColor = Color.Gray;
                rButton2.BorderColor = Color.Gray;

                label1.ForeColor = dimmedTitleColor;
            }
            else if (isAutoClicking)
            {
                // Standby iken F6'ya basılmış ve makro çalışıyor
                rButton2.Activated = true;
                rButton2.Text = "● Active";
                rButton2.ForeColor = Color.White;
                rButton2.BorderColor = Color.LightGreen;

                label1.ForeColor = activeTitleColor;
            }
            else
            {
                // Standby Modu (F6 bekleniyor)
                rButton2.Activated = false;
                rButton2.Text = "● Standby";
                rButton2.ForeColor = Color.White;
                rButton2.BorderColor = Color.Goldenrod;

                label1.ForeColor = activeTitleColor;
            }
        }

        // Alttaki Buton (rButton1) Görünüm Güncelleme
        private void UpdateDistancerStatus()
        {
            Color activeTitleColor = Color.FromArgb(235, 235, 240);
            Color activeTextColor = Color.FromArgb(220, 220, 230);
            Color dimmedColor = Color.Gray;

            rButton1.Activated = isDistancerActive;

            if (isDistancerActive)
            {
                rButton1.Text = "● Active";
                rButton1.ForeColor = Color.White;
                rButton1.BorderColor = Color.LightGreen;

                lblF7Title.ForeColor = activeTitleColor;
                lblF8Title.ForeColor = activeTitleColor;
                lblDistanceTitle.ForeColor = activeTitleColor;

                txtF7.ForeColor = activeTextColor;
                txtF8.ForeColor = activeTextColor;
                txtDistance.ForeColor = activeTextColor;

                if (lblF7Status.Text == "Disabled")
                    SetWaitingStatus(lblF7Status);

                if (lblF8Status.Text == "Disabled")
                    SetWaitingStatus(lblF8Status);
            }
            else
            {
                f7StatusTimer?.Stop();
                f8StatusTimer?.Stop();

                rButton1.Text = "● Inactive";
                rButton1.ForeColor = dimmedColor;
                rButton1.BorderColor = dimmedColor;

                lblF7Title.ForeColor = dimmedColor;
                lblF8Title.ForeColor = dimmedColor;
                lblDistanceTitle.ForeColor = dimmedColor;

                txtF7.ForeColor = dimmedColor;
                txtF8.ForeColor = dimmedColor;
                txtDistance.ForeColor = dimmedColor;

                lblF7Status.Text = "Disabled";
                lblF8Status.Text = "Disabled";

                lblF7Status.ForeColor = dimmedColor;
                lblF8Status.ForeColor = dimmedColor;
            }
        }

        // Set Waiting status
        private void SetWaitingStatus(Label label)
        {
            label.Text = "Waiting";
            label.ForeColor = Color.Gray;
        }

        // Set status and start its 15-second timer
        private void SetStatus(
            Label label,
            System.Windows.Forms.Timer timer,
            string text,
            Color color)
        {
            timer.Stop();

            label.Text = text;
            label.ForeColor = color;

            if (isDistancerActive && text != "Waiting")
                timer.Start();
        }

        private readonly struct ClipboardBackup
        {
            public readonly bool HasBackup;
            public readonly string? Text;
            public readonly Image? Image;
            public readonly System.Collections.Specialized.StringCollection? FileDropList;

            public ClipboardBackup(
                bool hasBackup,
                string? text,
                Image? image,
                System.Collections.Specialized.StringCollection? fileDropList)
            {
                HasBackup = hasBackup;
                Text = text;
                Image = image;
                FileDropList = fileDropList;
            }
        }

        private static ClipboardBackup CaptureClipboardBackup()
        {
            try
            {
                if (Clipboard.ContainsText())
                    return new ClipboardBackup(true, Clipboard.GetText(), null, null);

                if (Clipboard.ContainsImage())
                    return new ClipboardBackup(true, null, Clipboard.GetImage(), null);

                if (Clipboard.ContainsFileDropList())
                    return new ClipboardBackup(true, null, null, Clipboard.GetFileDropList());

                return new ClipboardBackup(true, null, null, null);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return new ClipboardBackup(false, null, null, null);
            }
        }

        private static void RestoreClipboardBackup(ClipboardBackup backup)
        {
            if (!backup.HasBackup)
                return;

            try
            {
                if (backup.Text != null)
                {
                    Clipboard.SetText(backup.Text);
                }
                else if (backup.Image != null)
                {
                    Clipboard.SetImage(backup.Image);
                    backup.Image.Dispose();
                }
                else if (backup.FileDropList != null && backup.FileDropList.Count > 0)
                {
                    Clipboard.SetFileDropList(backup.FileDropList);
                }
                else
                {
                    Clipboard.Clear();
                }
            }
            catch (Exception ex)
            {
                backup.Image?.Dispose();
                Debug.WriteLine(ex);
            }
        }

        // Clipboard capture and validation
        private void CaptureClipboard(
            TextBox outputBox,
            Label statusLabel,
            System.Windows.Forms.Timer statusTimer)
        {
            if (!isDistancerActive)
                return;

            uint initialSequence = GetClipboardSequenceNumber();
            ClipboardBackup backup = CaptureClipboardBackup();

            try
            {
                uint previousSequence = GetClipboardSequenceNumber();

                // Select and copy source text
                SendKeys.SendWait("^a");
                SendKeys.SendWait("^c");

                // Wait for clipboard update (maximum 500 ms)
                bool clipboardUpdated = false;

                for (int i = 0; i < 20; i++)
                {
                    if (GetClipboardSequenceNumber() != previousSequence)
                    {
                        clipboardUpdated = true;
                        break;
                    }

                    Thread.Sleep(25);
                }

                if (!clipboardUpdated)
                {
                    SetStatus(
                        statusLabel,
                        statusTimer,
                        "No Copy",
                        Color.Orange);

                    return;
                }

                // Read clipboard
                string candidate = Clipboard.ContainsText()
                    ? Clipboard.GetText()
                    : string.Empty;

                // Validate format
                if (!CoordinatePattern.IsMatch(candidate))
                {
                    SetStatus(
                        statusLabel,
                        statusTimer,
                        "Invalid Format",
                        Color.OrangeRed);

                    return;
                }

                // Valid text: cut source selection
                SendKeys.SendWait("^x");

                triggeredByHotkey = true;
                try
                {
                    outputBox.Text = candidate.Trim();
                }
                finally
                {
                    triggeredByHotkey = false;
                }

                SetStatus(
                    statusLabel,
                    statusTimer,
                    "Captured",
                    Color.LightGreen);
            }
            catch (Exception ex)
            {
                triggeredByHotkey = false;

                SetStatus(
                    statusLabel,
                    statusTimer,
                    "Error",
                    Color.Red);

                Debug.WriteLine(ex);
            }
            finally
            {
                if (GetClipboardSequenceNumber() != initialSequence)
                {
                    RestoreClipboardBackup(backup);
                }
                else
                {
                    backup.Image?.Dispose();
                }
            }
        }

        // Unregister hotkeys
        private void UnregisterF6Hotkey()
        {
            if (f6Registered)
            {
                UnregisterHotKey(Handle, HOTKEY_F6);
                f6Registered = false;
            }
        }

        private void UnregisterDistancerHotkeys()
        {
            if (f7Registered)
            {
                UnregisterHotKey(Handle, HOTKEY_F7);
                f7Registered = false;
            }

            if (f8Registered)
            {
                UnregisterHotKey(Handle, HOTKEY_F8);
                f8Registered = false;
            }
        }

        // Cleanup
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SaveStates();
            StopAutoClicker();
            UnregisterF6Hotkey();
            UnregisterDistancerHotkeys();

            f7StatusTimer?.Stop();
            f8StatusTimer?.Stop();

            f7StatusTimer?.Dispose();
            f8StatusTimer?.Dispose();

            base.OnFormClosed(e);
        }

        // Mesafeyi hesaplar, panoya kopyalar ve aktif pencereye Ctrl+V yapar
        private void CalculateDistance()
        {
            string startInput = txtF7.Text.Trim();
            string targetInput = txtF8.Text.Trim();

            var startCoord = ParseCoords(startInput);
            var targetCoord = ParseCoords(targetInput);

            if (startCoord == null || targetCoord == null)
            {
                return;
            }

            double dx = targetCoord.Value.x - startCoord.Value.x;
            double dy = targetCoord.Value.y - startCoord.Value.y;
            double dist = Math.Sqrt((dx * dx) + (dy * dy));

            double formattedDist = (dist % 1 == 0) ? dist : Math.Round(dist, 2);
            double finalMeters = Math.Round(formattedDist * 100);

            string resultText = $"{finalMeters}m";
            txtDistance.Text = resultText;

            Clipboard.SetText(resultText);

            if (triggeredByHotkey)
            {
                Thread.Sleep(30);
                SendKeys.SendWait("^v");
                Thread.Sleep(50);
            }
        }

        // Metin içerisinden X ve Y koordinatlarını ayıklayan yardımcı metot
        private (double x, double y)? ParseCoords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string pattern = @"x\s*([+-]?\d+(?:\.\d+)?).*?y\s*([+-]?\d+(?:\.\d+)?)";
            Match match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                bool isXValid = double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double x);
                bool isYValid = double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double y);

                if (isXValid && isYValid)
                {
                    return (x, y);
                }
            }

            return null;
        }

        private void TxtChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtF7.Text) && !string.IsNullOrWhiteSpace(txtF8.Text))
            {
                CalculateDistance();
            }
        }
    }
}