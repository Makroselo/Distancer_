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

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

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

        // Kalıcı Ayarlar
        private readonly AppSettings settings;
        private readonly bool launchedWithGame;
        private bool allowShowDisplay = true;
        private bool startupInitialized = false;

        // Tray & Wardogs Watcher
        private readonly NotifyIcon trayIcon;
        private readonly ContextMenuStrip trayMenu;
        private readonly ToolStripMenuItem trayShowItem;
        private readonly ToolStripMenuItem trayF6Item;
        private readonly ToolStripMenuItem trayF7F8Item;
        private readonly ToolStripMenuItem trayCloseItem;
        private System.Windows.Forms.Timer? wardogsWatchTimer;
        private bool wardogsSeenRunning = false;

        // F7/F8 Distancer State
        private bool isDistancerActive = true;
        private bool f7Registered = false;
        private bool f8Registered = false;
        private bool triggeredByHotkey = false;

        // F6 AutoClicker State
        private bool isF6Enabled = false; // false = Disabled, true = Standby (Activated durumu kaydedilmez)
        private bool f6Registered = false;
        private volatile bool isAutoClicking = false;
        private CancellationTokenSource? clickerCts;

        // Status Timers
        private System.Windows.Forms.Timer f7StatusTimer;
        private System.Windows.Forms.Timer f8StatusTimer;

        private HelpForm? activeHelpForm;
        private SettingsForm? activeSettingsForm;
        private DateTime lastHelpClosedByActivateUtc = DateTime.MinValue;
        private DateTime lastSettingsClosedByActivateUtc = DateTime.MinValue;
        private readonly ToolTip mainToolTip = new ToolTip();
        private System.Windows.Forms.Timer? wardogsUiTimer;

        private const int STATUS_TIMEOUT = 15000;

        // Coordinate Format
        // Example: x98.43, y110.38
        private static readonly Regex CoordinatePattern = new Regex(
            @"^\s*x\s*[+-]?\d+(?:\.\d+)?\s*,\s*y\s*[+-]?\d+(?:\.\d+)?\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled
        );
        private static readonly Regex CoordRegex = new Regex(
            @"x\s*([+-]?\d+(?:\.\d+)?).*?y\s*([+-]?\d+(?:\.\d+)?)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        public Form1(bool launchedWithGame = false, bool forceShow = false)
        {
            this.launchedWithGame = launchedWithGame;
            InitializeComponent();

            settings = AppSettings.Load();
            isDistancerActive = settings.DistancerActive;
            isF6Enabled = settings.F6Standby;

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

            // Initialize Tray Icon & Context Menu (no separators, checkmarks for active features)
            trayShowItem = new ToolStripMenuItem { Padding = new Padding(4, 5, 16, 5) };
            trayShowItem.Click += (s, e) => ShowFromTray();

            trayF6Item = new ToolStripMenuItem { Padding = new Padding(4, 5, 16, 5) };
            trayF6Item.Click += (s, e) => rButton2_Click(s, e);

            trayF7F8Item = new ToolStripMenuItem { Padding = new Padding(4, 5, 16, 5) };
            trayF7F8Item.Click += (s, e) => rButton1_Click(s, e);

            trayCloseItem = new ToolStripMenuItem { Padding = new Padding(4, 5, 16, 5) };
            trayCloseItem.Click += (s, e) => Close();

            trayMenu = new ContextMenuStrip
            {
                ShowImageMargin = false,
                ShowCheckMargin = true,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(4, 6, 4, 6)
            };
            trayMenu.HandleCreated += (s, e) =>
            {
                int round = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(trayMenu.Handle, 33, ref round, sizeof(int));
            };
            trayMenu.Items.AddRange(new ToolStripItem[]
            {
                trayShowItem,
                trayF6Item,
                trayF7F8Item,
                trayCloseItem
            });

            trayIcon = new NotifyIcon
            {
                Icon = Icon,
                Text = "Distancer+",
                ContextMenuStrip = trayMenu,
                Visible = true
            };
            trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    ShowFromTray();
            };

            if (settings.HideWhenStart && !forceShow)
            {
                allowShowDisplay = false;
            }

            ApplyThemeAndLanguage();

            // Ensure window handle exists for global hotkeys even when started hidden in tray
            _ = Handle;
            InitializeStartupTasks();
        }

        private void SaveStates()
        {
            settings.DistancerActive = isDistancerActive;
            settings.F6Standby = isF6Enabled;
            settings.Save();
        }

        // Theme title bar
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateTitleBarTheme();
        }

        private void UpdateTitleBarTheme()
        {
            if (!IsHandleCreated)
                return;

            int useDarkMode = settings.DarkTheme ? 1 : 0;
            DwmSetWindowAttribute(
                Handle,
                DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref useDarkMode,
                sizeof(int));
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!allowShowDisplay)
            {
                base.SetVisibleCore(false);
                return;
            }

            base.SetVisibleCore(value);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (WindowState == FormWindowState.Minimized && settings.MinimizeToTray && Visible)
            {
                BeginInvoke((Action)HideToTray);
            }
        }

        private void HideToTray()
        {
            CloseChildPopups(fromMainActivate: false);
            allowShowDisplay = false;
            Hide();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            CloseChildPopups(fromMainActivate: true);
        }

        private void CloseChildPopups(bool fromMainActivate)
        {
            if (activeHelpForm != null && !activeHelpForm.IsDisposed)
            {
                if (fromMainActivate)
                    lastHelpClosedByActivateUtc = DateTime.UtcNow;
                activeHelpForm.Close();
            }

            if (activeSettingsForm != null && !activeSettingsForm.IsDisposed)
            {
                if (fromMainActivate)
                    lastSettingsClosedByActivateUtc = DateTime.UtcNow;
                activeSettingsForm.Close();
            }
        }

        private static void CenterPopupOverOwner(Form popup, Form owner)
        {
            popup.StartPosition = FormStartPosition.Manual;
            int x = owner.Left + (owner.Width - popup.Width) / 2;
            int y = owner.Top + (owner.Height - popup.Height) / 2;
            Rectangle workArea = Screen.FromControl(owner).WorkingArea;
            x = Math.Max(workArea.Left, Math.Min(x, workArea.Right - popup.Width));
            y = Math.Max(workArea.Top, Math.Min(y, workArea.Bottom - popup.Height));
            popup.Location = new Point(x, y);
        }

        private void ShowFromTray()
        {
            allowShowDisplay = true;
            if (!Visible)
                Show();

            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;

            SetForegroundWindow(Handle);
            Activate();
            UpdateSteamButtonVisibility();
        }

        private void InitializeStartupTasks()
        {
            if (startupInitialized)
                return;

            startupInitialized = true;

            if (isDistancerActive && !RegisterDistancerHotkeys())
            {
                isDistancerActive = false;
                SaveStates();
                UpdateDistancerStatus();

                IWin32Window? dialogOwner = Visible ? this : null;
                MessageBox.Show(
                    dialogOwner,
                    Strings.HotkeyF7F8Error(settings.Language),
                    Strings.HotkeyErrorTitle(settings.Language),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            if (isF6Enabled && !RegisterF6Hotkey())
            {
                isF6Enabled = false;
                SaveStates();
                UpdateAutoClickerStatus();
            }

            if (launchedWithGame)
            {
                wardogsSeenRunning = SteamHelper.IsWardogsRunning();
                UpdateSteamButtonVisibility(wardogsSeenRunning);
                wardogsWatchTimer = new System.Windows.Forms.Timer { Interval = 2500 };
                wardogsWatchTimer.Tick += (s, e) =>
                {
                    bool running = SteamHelper.IsWardogsRunning();
                    if (Visible)
                        UpdateSteamButtonVisibility(running);

                    if (running)
                    {
                        wardogsSeenRunning = true;
                    }
                    else if (wardogsSeenRunning)
                    {
                        wardogsWatchTimer?.Stop();
                        Close();
                    }
                };
                wardogsWatchTimer.Start();
            }
            else
            {
                UpdateSteamButtonVisibility();
                wardogsUiTimer = new System.Windows.Forms.Timer { Interval = 3000 };
                wardogsUiTimer.Tick += (s, e) =>
                {
                    if (Visible)
                        UpdateSteamButtonVisibility();
                };
                wardogsUiTimer.Start();
            }

            InstallHelper.EnsureStartMenuShortcut(Application.ExecutablePath);

            if (!launchedWithGame && Visible && !settings.InstallPromptShown && !InstallHelper.IsInstalledInPrograms())
            {
                settings.InstallPromptShown = true;
                settings.Save();

                DialogResult moveChoice = MessageBox.Show(
                    this,
                    Strings.MovePromptMessage(settings.Language, InstallHelper.TargetDirectory),
                    Strings.MovePromptTitle(settings.Language),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (moveChoice == DialogResult.Yes)
                {
                    using var quickSetup = new QuickSetupForm(settings, ApplyThemeAndLanguage);
                    quickSetup.ShowDialog(this);
                    if (IsDisposed)
                        return;
                }
            }

            if (!launchedWithGame && Visible &&
                SteamHelper.HasMismatchedWardogsLaunchPath(Application.ExecutablePath, out string? configuredSteamExe))
            {
                DialogResult updateChoice = MessageBox.Show(
                    this,
                    Strings.SteamPathMismatchMessage(settings.Language, configuredSteamExe ?? string.Empty),
                    Strings.SteamPathMismatchTitle(settings.Language),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (updateChoice == DialogResult.Yes)
                {
                    Clipboard.SetText(SteamHelper.BuildLaunchCommand(Application.ExecutablePath));
                    SteamHelper.TryOpenWardogsLaunchOptions();
                }
            }

#if !DEBUG
            if (!Debugger.IsAttached)
                _ = AutoUpdater.CheckForUpdatesAsync(this, settings.Language, settings.AutoUpdate, launchedWithGame);
#endif
        }

        private void btnHelp_Click(object? sender, EventArgs e)
        {
            if (DateTime.UtcNow - lastHelpClosedByActivateUtc < TimeSpan.FromMilliseconds(250))
            {
                lastHelpClosedByActivateUtc = DateTime.MinValue;
                return;
            }

            if (activeHelpForm != null && !activeHelpForm.IsDisposed)
            {
                activeHelpForm.Close();
                return;
            }

            CloseChildPopups(fromMainActivate: false);

            var help = new HelpForm(settings);
            help.FormClosed += (_, _) =>
            {
                if (ReferenceEquals(activeHelpForm, help))
                    activeHelpForm = null;
            };
            activeHelpForm = help;
            CenterPopupOverOwner(help, this);
            help.Show(this);
        }

        private void btnSteam_Click(object? sender, EventArgs e)
        {
            SteamHelper.OpenWardogsInLibrary();
        }

        private void UpdateSteamButtonVisibility(bool? isWardogsRunning = null)
        {
            bool running = isWardogsRunning ?? SteamHelper.IsWardogsRunning();
            bool shouldShow = !running;
            if (btnSteam.Visible != shouldShow)
                btnSteam.Visible = shouldShow;
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            if (DateTime.UtcNow - lastSettingsClosedByActivateUtc < TimeSpan.FromMilliseconds(250))
            {
                lastSettingsClosedByActivateUtc = DateTime.MinValue;
                return;
            }

            if (activeSettingsForm != null && !activeSettingsForm.IsDisposed)
            {
                activeSettingsForm.Close();
                return;
            }

            CloseChildPopups(fromMainActivate: false);

            var settingsForm = new SettingsForm(settings, ApplyThemeAndLanguage);
            settingsForm.FormClosed += (_, _) =>
            {
                if (ReferenceEquals(activeSettingsForm, settingsForm))
                    activeSettingsForm = null;
            };
            activeSettingsForm = settingsForm;
            CenterPopupOverOwner(settingsForm, this);
            settingsForm.Show(this);
        }

        private void ApplyThemeAndLanguage()
        {
            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;

            label1.Text = Strings.F6Title(lang);
            lblF7Title.Text = Strings.F7Title(lang);
            lblF8Title.Text = Strings.F8Title(lang);
            lblDistanceTitle.Text = Strings.DistanceTitle(lang);

            trayShowItem.Text = Strings.TrayShow(lang);
            trayF6Item.Text = Strings.TrayF6(lang);
            trayF7F8Item.Text = Strings.TrayF7F8(lang);
            trayCloseItem.Text = Strings.TrayClose(lang);

            Color formBg = dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(243, 244, 248);
            Color formFg = dark ? Color.White : Color.FromArgb(28, 28, 34);
            Color boxBg = dark ? Color.FromArgb(38, 38, 38) : Color.White;
            Color btnBg = dark ? Color.FromArgb(43, 43, 43) : Color.FromArgb(230, 232, 238);
            Color btnBorder = dark ? Color.FromArgb(72, 72, 72) : Color.FromArgb(175, 180, 190);

            BackColor = formBg;
            ForeColor = formFg;

            txtF7.BackColor = boxBg;
            txtF8.BackColor = boxBg;
            txtDistance.BackColor = boxBg;

            btnHelp.DarkMode = dark;
            btnHelp.BackColor = btnBg;
            btnHelp.ForeColor = formFg;
            btnHelp.FlatAppearance.BorderColor = btnBorder;

            btnSettings.DarkMode = dark;
            btnSettings.BackColor = btnBg;
            btnSettings.ForeColor = formFg;
            btnSettings.FlatAppearance.BorderColor = btnBorder;
            btnSettings.Text = string.Empty;
            btnSettings.ImageAlign = ContentAlignment.MiddleCenter;
            Image? oldGear = btnSettings.Image;
            btnSettings.Image = CreateGearIcon(formFg, Math.Max(16, (int)Math.Round(btnSettings.Height * 0.55)));
            oldGear?.Dispose();

            btnSteam.DarkMode = dark;
            btnSteam.BackColor = btnBg;
            btnSteam.ForeColor = formFg;
            btnSteam.FlatAppearance.BorderColor = btnBorder;
            btnSteam.Text = string.Empty;
            btnSteam.ImageAlign = ContentAlignment.MiddleCenter;
            Image? oldSteam = btnSteam.Image;
            btnSteam.Image = CreateSteamIcon(formFg, Math.Max(16, (int)Math.Round(btnSteam.Height * 0.56)));
            oldSteam?.Dispose();
            mainToolTip.SetToolTip(btnSteam, Strings.OpenInSteamTooltip(lang));

            rButton1.DarkMode = dark;
            rButton1.BackColor = btnBg;
            rButton2.DarkMode = dark;
            rButton2.BackColor = btnBg;

            trayMenu.Renderer = new TrayMenuRenderer(dark);
            trayMenu.BackColor = dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(248, 249, 252);
            trayMenu.ForeColor = formFg;

            UpdateTitleBarTheme();
            UpdateDistancerStatus();
            UpdateAutoClickerStatus();

            if (isDistancerActive)
            {
                if (!f7StatusTimer.Enabled)
                    SetWaitingStatus(lblF7Status);
                if (!f8StatusTimer.Enabled)
                    SetWaitingStatus(lblF8Status);
            }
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

        // Receive global hotkey and single-instance messages
        protected override void WndProc(ref Message m)
        {
            if (Program.WM_SHOW_EXISTING != 0 && m.Msg == Program.WM_SHOW_EXISTING)
            {
                ShowFromTray();
                return;
            }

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

            Task.Factory.StartNew(() =>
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
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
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
                    IWin32Window? dialogOwner = Visible ? this : null;
                    MessageBox.Show(
                        dialogOwner,
                        Strings.HotkeyF6Error(settings.Language),
                        Strings.HotkeyErrorTitle(settings.Language),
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
                    IWin32Window? dialogOwner = Visible ? this : null;
                    MessageBox.Show(
                        dialogOwner,
                        Strings.HotkeyF7F8Error(settings.Language),
                        Strings.HotkeyErrorTitle(settings.Language),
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
            bool dark = settings.DarkTheme;
            AppLanguage lang = settings.Language;

            Color activeTitleColor = dark ? Color.FromArgb(235, 235, 240) : Color.FromArgb(28, 28, 34);
            Color activeTextColor = dark ? Color.White : Color.FromArgb(28, 28, 34);
            Color dimmedColor = dark ? Color.Gray : Color.FromArgb(125, 128, 138);
            Color greenBorder = dark ? Color.LightGreen : Color.FromArgb(46, 160, 67);
            Color standbyBorder = dark ? Color.Goldenrod : Color.FromArgb(196, 138, 12);

            trayF6Item.Checked = isF6Enabled;

            if (!isF6Enabled)
            {
                // Disabled Modu
                rButton2.Activated = false;
                rButton2.Text = Strings.BtnDisabled(lang);
                rButton2.ForeColor = dimmedColor;
                rButton2.BorderColor = dimmedColor;

                label1.ForeColor = dimmedColor;
            }
            else if (isAutoClicking)
            {
                // Standby iken F6'ya basılmış ve makro çalışıyor
                rButton2.Activated = true;
                rButton2.Text = Strings.BtnActive(lang);
                rButton2.ForeColor = activeTextColor;
                rButton2.BorderColor = greenBorder;

                label1.ForeColor = activeTitleColor;
            }
            else
            {
                // Standby Modu (F6 bekleniyor)
                rButton2.Activated = false;
                rButton2.Text = Strings.BtnStandby(lang);
                rButton2.ForeColor = activeTextColor;
                rButton2.BorderColor = standbyBorder;

                label1.ForeColor = activeTitleColor;
            }
        }

        // Alttaki Buton (rButton1) Görünüm Güncelleme
        private void UpdateDistancerStatus()
        {
            bool dark = settings.DarkTheme;
            AppLanguage lang = settings.Language;

            Color activeTitleColor = dark ? Color.FromArgb(235, 235, 240) : Color.FromArgb(28, 28, 34);
            Color activeTextColor = dark ? Color.FromArgb(220, 220, 230) : Color.FromArgb(30, 30, 36);
            Color btnActiveFg = dark ? Color.White : Color.FromArgb(28, 28, 34);
            Color dimmedColor = dark ? Color.Gray : Color.FromArgb(125, 128, 138);
            Color greenBorder = dark ? Color.LightGreen : Color.FromArgb(46, 160, 67);

            trayF7F8Item.Checked = isDistancerActive;
            rButton1.Activated = isDistancerActive;

            if (isDistancerActive)
            {
                rButton1.Text = Strings.BtnActive(lang);
                rButton1.ForeColor = btnActiveFg;
                rButton1.BorderColor = greenBorder;

                lblF7Title.ForeColor = activeTitleColor;
                lblF8Title.ForeColor = activeTitleColor;
                lblDistanceTitle.ForeColor = activeTitleColor;

                txtF7.ForeColor = activeTextColor;
                txtF8.ForeColor = activeTextColor;
                txtDistance.ForeColor = activeTextColor;

                if (!f7StatusTimer.Enabled)
                    SetWaitingStatus(lblF7Status);

                if (!f8StatusTimer.Enabled)
                    SetWaitingStatus(lblF8Status);
            }
            else
            {
                f7StatusTimer?.Stop();
                f8StatusTimer?.Stop();

                rButton1.Text = Strings.BtnInactive(lang);
                rButton1.ForeColor = dimmedColor;
                rButton1.BorderColor = dimmedColor;

                lblF7Title.ForeColor = dimmedColor;
                lblF8Title.ForeColor = dimmedColor;
                lblDistanceTitle.ForeColor = dimmedColor;

                txtF7.ForeColor = dimmedColor;
                txtF8.ForeColor = dimmedColor;
                txtDistance.ForeColor = dimmedColor;

                lblF7Status.Text = Strings.StatusDisabled(lang);
                lblF8Status.Text = Strings.StatusDisabled(lang);

                lblF7Status.ForeColor = dimmedColor;
                lblF8Status.ForeColor = dimmedColor;
            }
        }

        // Set Waiting status
        private void SetWaitingStatus(Label label)
        {
            label.Text = Strings.StatusWaiting(settings.Language);
            label.ForeColor = settings.DarkTheme ? Color.Gray : Color.FromArgb(125, 128, 138);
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

            if (isDistancerActive && text != Strings.StatusWaiting(settings.Language))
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
                        Strings.StatusNoCopy(settings.Language),
                        settings.DarkTheme ? Color.Orange : Color.FromArgb(196, 108, 0));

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
                        Strings.StatusInvalid(settings.Language),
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
                    Strings.StatusCaptured(settings.Language),
                    settings.DarkTheme ? Color.LightGreen : Color.FromArgb(30, 145, 60));
            }
            catch (Exception ex)
            {
                triggeredByHotkey = false;

                SetStatus(
                    statusLabel,
                    statusTimer,
                    Strings.StatusError(settings.Language),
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

            wardogsWatchTimer?.Stop();
            wardogsWatchTimer?.Dispose();

            f7StatusTimer?.Stop();
            f8StatusTimer?.Stop();

            f7StatusTimer?.Dispose();
            f8StatusTimer?.Dispose();
            wardogsUiTimer?.Stop();
            wardogsUiTimer?.Dispose();
            mainToolTip.Dispose();

            trayIcon.Visible = false;
            trayIcon.Dispose();
            trayMenu.Dispose();

            btnSettings.Image?.Dispose();
            btnSettings.Image = null;
            btnSteam.Image?.Dispose();
            btnSteam.Image = null;

            base.OnFormClosed(e);
        }

        private static Bitmap CreateGearIcon(Color color, int size)
        {
            var bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            float cx = size / 2f;
            float cy = size / 2f;
            float stroke = Math.Max(1.35f, size / 13f);
            float outerR = size * 0.43f;
            float innerR = size * 0.30f;
            float holeR = size * 0.14f;
            const int teeth = 8;

            var points = new System.Collections.Generic.List<PointF>(teeth * 4);
            double step = Math.PI * 2.0 / teeth;

            for (int i = 0; i < teeth; i++)
            {
                double baseAngle = i * step - Math.PI / 2.0;
                double a1 = baseAngle - step * 0.24;
                double a2 = baseAngle - step * 0.14;
                double a3 = baseAngle + step * 0.14;
                double a4 = baseAngle + step * 0.24;

                points.Add(new PointF(cx + (float)(innerR * Math.Cos(a1)), cy + (float)(innerR * Math.Sin(a1))));
                points.Add(new PointF(cx + (float)(outerR * Math.Cos(a2)), cy + (float)(outerR * Math.Sin(a2))));
                points.Add(new PointF(cx + (float)(outerR * Math.Cos(a3)), cy + (float)(outerR * Math.Sin(a3))));
                points.Add(new PointF(cx + (float)(innerR * Math.Cos(a4)), cy + (float)(innerR * Math.Sin(a4))));
            }

            using var pen = new Pen(color, stroke)
            {
                LineJoin = System.Drawing.Drawing2D.LineJoin.Round
            };
            g.DrawPolygon(pen, points.ToArray());
            g.DrawEllipse(pen, cx - holeR, cy - holeR, holeR * 2f, holeR * 2f);

            return bmp;
        }

        private static Bitmap CreateSteamIcon(Color color, int size)
        {
            var bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            float s = size / 18f;
            float stroke = Math.Max(1.35f, size / 13f);

            using var pen = new Pen(color, stroke)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round,
                LineJoin = System.Drawing.Drawing2D.LineJoin.Round
            };
            using var brush = new SolidBrush(color);

            // Outer badge circle
            g.DrawEllipse(pen, 1.8f * s, 1.8f * s, 14.4f * s, 14.4f * s);
            // Upper-right crank circle + inner dot
            g.DrawEllipse(pen, 9.2f * s, 4.4f * s, 4.2f * s, 4.2f * s);
            g.FillEllipse(brush, 10.6f * s, 5.8f * s, 1.4f * s, 1.4f * s);
            // Lower-left pivot circle
            g.DrawEllipse(pen, 5.2f * s, 9.8f * s, 3.6f * s, 3.6f * s);
            // Connecting crank arm & entry shaft from left rim
            g.DrawLine(pen, 1.9f * s, 9.5f * s, 5.4f * s, 11.2f * s);
            g.DrawLine(pen, 7.9f * s, 10.2f * s, 9.7f * s, 7.6f * s);

            return bmp;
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

            Match match = CoordRegex.Match(text);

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

    internal sealed class TrayMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly bool darkTheme;

        public TrayMenuRenderer(bool darkTheme) : base(new TrayColorTable(darkTheme))
        {
            this.darkTheme = darkTheme;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Selected)
                e.TextColor = Color.White;

            base.OnRenderItemText(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Color checkColor = (darkTheme || e.Item.Selected) ? Color.White : Color.FromArgb(28, 28, 34);
            Rectangle r = e.ImageRectangle;
            float cx = r.Left + r.Width / 2f;
            float cy = r.Top + r.Height / 2f;

            var prevMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(checkColor, 1.7f)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round,
                LineJoin = System.Drawing.Drawing2D.LineJoin.Round
            };
            e.Graphics.DrawLines(pen, new[]
            {
                new PointF(cx - 4.5f, cy + 0.2f),
                new PointF(cx - 1.2f, cy + 3.6f),
                new PointF(cx + 4.8f, cy - 3.2f)
            });
            e.Graphics.SmoothingMode = prevMode;
        }

        private sealed class TrayColorTable : ProfessionalColorTable
        {
            private readonly bool dark;

            public TrayColorTable(bool dark)
            {
                this.dark = dark;
            }

            public override Color ToolStripDropDownBackground =>
                dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(248, 249, 252);

            public override Color MenuBorder =>
                dark ? Color.FromArgb(62, 62, 62) : Color.FromArgb(200, 204, 214);

            public override Color MenuItemSelected =>
                dark ? Color.FromArgb(0, 120, 215) : Color.FromArgb(0, 120, 215);

            public override Color MenuItemBorder => Color.Transparent;

            public override Color CheckBackground => Color.Transparent;
            public override Color CheckSelectedBackground => Color.Transparent;
            public override Color CheckPressedBackground => Color.Transparent;

            public override Color ImageMarginGradientBegin => ToolStripDropDownBackground;
            public override Color ImageMarginGradientMiddle => ToolStripDropDownBackground;
            public override Color ImageMarginGradientEnd => ToolStripDropDownBackground;
        }
    }
}