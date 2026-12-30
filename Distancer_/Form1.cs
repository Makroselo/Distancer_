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
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_COLOR_DEFAULT = unchecked((int)0xFFFFFFFF);
        private readonly Random glitchRng = new Random();
        private bool appliedVoidTheme = false;

        private readonly struct ThemePalette
        {
            public readonly Color FormBg;
            public readonly Color FormFg;
            public readonly Color Dimmed;
            public readonly Color BoxBg;
            public readonly Color BtnBg;
            public readonly Color BtnBorder;
            public readonly Color AccentGreen;
            public readonly Color AccentBlue;
            public readonly Color AccentOrange;
            public readonly Color AccentRed;
            public readonly Color DwmCaption;
            public readonly Color DwmBorder;
            public readonly bool UseDarkTitleBar;
            public readonly bool UseDefaultDwm;

            public ThemePalette(
                Color formBg, Color formFg, Color dimmed, Color boxBg,
                Color btnBg, Color btnBorder,
                Color accentGreen, Color accentBlue, Color accentOrange, Color accentRed,
                Color dwmCaption, Color dwmBorder, bool useDarkTitleBar, bool useDefaultDwm)
            {
                FormBg = formBg;
                FormFg = formFg;
                Dimmed = dimmed;
                BoxBg = boxBg;
                BtnBg = btnBg;
                BtnBorder = btnBorder;
                AccentGreen = accentGreen;
                AccentBlue = accentBlue;
                AccentOrange = accentOrange;
                AccentRed = accentRed;
                DwmCaption = dwmCaption;
                DwmBorder = dwmBorder;
                UseDarkTitleBar = useDarkTitleBar;
                UseDefaultDwm = useDefaultDwm;
            }
        }

        private bool paletteInitialized = false;
        private ThemePalette currentPalette;
        private ThemePalette animStartPalette;
        private ThemePalette animTargetPalette;
        private System.Windows.Forms.Timer? themeAnimTimer;
        private long themeAnimStartTicks;
        private int themeAnimDurationMs = 280;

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
        private volatile int currentAutoClickerCps = 20;
        private bool cpsOverdrive = false;
        private bool cpsPsstMode = false;
        private System.Windows.Forms.Timer? cpsPulseTimer;
        private double cpsPulsePhase = 0;
        private int cpsGlitchTick = 0;
        private System.Windows.Forms.Timer? cpsShakeTimer;
        private int cpsShakeStep = 0;
        private int baseMoreCpsLeft;
        private int baseCpsValueLeft;
        private int baseRButton2Left;
        private int baseRButton2Top;
        private int lobbyGlitchTick = 0;
        private int voidCorruptTick = 0;
        private bool hasCorruptedUi = false;
        private Elegant.RButton? flashedBorderBtn = null;
        private int flashedBorderTicksLeft = 0;
        private int lastHelpCorruptCps = -1;
        private AppLanguage lastHelpCorruptLang = AppLanguage.En;
        private readonly System.Text.StringBuilder glitchSb = new System.Text.StringBuilder(1024);
        private static readonly char[] HelpZalgoUp =
        {
            '\u030d','\u0304','\u0305','\u0306','\u0307','\u0308','\u030a','\u0303','\u0302','\u030c'
        };
        private static readonly char[] HelpZalgoDown =
        {
            '\u0316','\u0317','\u0318','\u0319','\u0323','\u0324','\u0325','\u0326','\u0329','\u032d'
        };
        private ZalgoVoidButtonForm? voidButtonForm;
        private JumpscareOverlayControl? jumpscareOverlay;
        private System.Windows.Forms.Timer? jumpscareTimer;
        private int jumpscareStep = 0;
        private Point jumpscareBaseLocation;
        private CancellationTokenSource? clickerCts;

        // Status Timers
        private System.Windows.Forms.Timer f7StatusTimer;
        private System.Windows.Forms.Timer f8StatusTimer;

        private enum AppTab { Main, Settings, Help }
        private AppTab currentTab = AppTab.Main;
        private bool isSteamButtonShown = true;
        private bool isSteamConfigShown = true;
        private static readonly string[] CpsGlitchFrames =
        {
            "A#t0C!i¢k3r [VOID]",
            "Aut0Cl1ck3r [ERR]",
            "A_tøC!ickεr [???]",
            "AutoClicker [OVERDRIVE]"
        };
        private static readonly string[] StandbyGlitchFrames =
        {
            "ST@NDBY",
            "S7AND_BY",
            "STAN?BY"
        };
        private readonly int expandedClientHeight;
        private readonly int compactClientHeight;
        private readonly int expandedBottomBarY;
        private readonly int compactBottomBarY;
#if DEBUG
        private int debugPreviewState = 3; // 1: !Programs & !Steam, 2: !Programs & Steam, 3: Programs & Steam, 4: Programs & !Steam
#endif
        private bool steamCopied = false;
        private System.Windows.Forms.Timer? steamPollTimer;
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

            expandedClientHeight = ClientSize.Height;
            expandedBottomBarY = btnOpenFolder.Top;
            compactBottomBarY = pnlMain.Top + rButton1.Top;
            int bottomMargin = Math.Max(8, expandedClientHeight - btnOpenFolder.Bottom);
            compactClientHeight = compactBottomBarY + btnOpenFolder.Height + bottomMargin;
            btnOpenFolder.BringToFront();
            btnSteam.BringToFront();
            btnRecommendedSetup.BringToFront();
            baseMoreCpsLeft = btnMoreCps.Left;
            baseCpsValueLeft = lblCpsValue.Left;
            baseRButton2Left = rButton2.Left;
            baseRButton2Top = rButton2.Top;

#if !DEBUG
            if (settings.HideWhenStart && !forceShow)
            {
                allowShowDisplay = false;
            }
            else
#endif
            if (forceShow)
            {
                Shown += (_, _) => SteamHelper.BringFormToFront(this);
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

        private bool IsVoidActive() => currentAutoClickerCps > 80 && cpsPsstMode;

        private static int ToColorRef(Color c) => c.R | (c.G << 8) | (c.B << 16);

        private static Color LerpColor(Color a, Color b, double t)
        {
            int r = (int)Math.Round(a.R + (b.R - a.R) * t);
            int g = (int)Math.Round(a.G + (b.G - a.G) * t);
            int bl = (int)Math.Round(a.B + (b.B - a.B) * t);
            return Color.FromArgb(
                Math.Max(0, Math.Min(255, r)),
                Math.Max(0, Math.Min(255, g)),
                Math.Max(0, Math.Min(255, bl)));
        }

        private static ThemePalette GetTargetPalette(bool dark, bool isVoid)
        {
            if (dark)
            {
                return isVoid
                    ? new ThemePalette(
                        formBg: Color.FromArgb(20, 14, 18),
                        formFg: Color.White,
                        dimmed: Color.FromArgb(135, 118, 122),
                        boxBg: Color.FromArgb(30, 22, 26),
                        btnBg: Color.FromArgb(36, 26, 30),
                        btnBorder: Color.FromArgb(78, 46, 52),
                        accentGreen: Color.LightGreen,
                        accentBlue: Color.FromArgb(56, 189, 248),
                        accentOrange: Color.FromArgb(251, 146, 60),
                        accentRed: Color.FromArgb(239, 68, 68),
                        dwmCaption: Color.FromArgb(34, 13, 16),
                        dwmBorder: Color.FromArgb(160, 38, 38),
                        useDarkTitleBar: true,
                        useDefaultDwm: false)
                    : new ThemePalette(
                        formBg: Color.FromArgb(28, 28, 28),
                        formFg: Color.White,
                        dimmed: Color.Gray,
                        boxBg: Color.FromArgb(38, 38, 38),
                        btnBg: Color.FromArgb(43, 43, 43),
                        btnBorder: Color.FromArgb(72, 72, 72),
                        accentGreen: Color.LightGreen,
                        accentBlue: Color.FromArgb(56, 189, 248),
                        accentOrange: Color.FromArgb(251, 146, 60),
                        accentRed: Color.FromArgb(239, 68, 68),
                        dwmCaption: Color.FromArgb(32, 32, 32),
                        dwmBorder: Color.FromArgb(60, 60, 60),
                        useDarkTitleBar: true,
                        useDefaultDwm: true);
            }

            // Soft, eye-friendly muted light theme (no harsh pure white)
            return isVoid
                ? new ThemePalette(
                    formBg: Color.FromArgb(198, 182, 186),
                    formFg: Color.FromArgb(32, 28, 32),
                    dimmed: Color.FromArgb(100, 86, 92),
                    boxBg: Color.FromArgb(210, 196, 200),
                    btnBg: Color.FromArgb(186, 170, 175),
                    btnBorder: Color.FromArgb(152, 120, 126),
                    accentGreen: Color.FromArgb(34, 139, 58),
                    accentBlue: Color.FromArgb(14, 116, 196),
                    accentOrange: Color.FromArgb(212, 92, 14),
                    accentRed: Color.FromArgb(205, 42, 42),
                    dwmCaption: Color.FromArgb(54, 18, 22),
                    dwmBorder: Color.FromArgb(165, 36, 36),
                    useDarkTitleBar: true,
                    useDefaultDwm: false)
                : new ThemePalette(
                    formBg: Color.FromArgb(218, 221, 227),
                    formFg: Color.FromArgb(32, 35, 42),
                    dimmed: Color.FromArgb(95, 100, 112),
                    boxBg: Color.FromArgb(228, 231, 236),
                    btnBg: Color.FromArgb(204, 208, 216),
                    btnBorder: Color.FromArgb(156, 162, 174),
                    accentGreen: Color.FromArgb(34, 139, 58),
                    accentBlue: Color.FromArgb(14, 116, 196),
                    accentOrange: Color.FromArgb(212, 92, 14),
                    accentRed: Color.FromArgb(205, 42, 42),
                    dwmCaption: Color.FromArgb(218, 221, 227),
                    dwmBorder: Color.FromArgb(168, 174, 186),
                    useDarkTitleBar: false,
                    useDefaultDwm: false);
        }

        private static ThemePalette LerpPalette(ThemePalette a, ThemePalette b, double t)
        {
            return new ThemePalette(
                formBg: LerpColor(a.FormBg, b.FormBg, t),
                formFg: LerpColor(a.FormFg, b.FormFg, t),
                dimmed: LerpColor(a.Dimmed, b.Dimmed, t),
                boxBg: LerpColor(a.BoxBg, b.BoxBg, t),
                btnBg: LerpColor(a.BtnBg, b.BtnBg, t),
                btnBorder: LerpColor(a.BtnBorder, b.BtnBorder, t),
                accentGreen: LerpColor(a.AccentGreen, b.AccentGreen, t),
                accentBlue: LerpColor(a.AccentBlue, b.AccentBlue, t),
                accentOrange: LerpColor(a.AccentOrange, b.AccentOrange, t),
                accentRed: LerpColor(a.AccentRed, b.AccentRed, t),
                dwmCaption: LerpColor(a.DwmCaption, b.DwmCaption, t),
                dwmBorder: LerpColor(a.DwmBorder, b.DwmBorder, t),
                useDarkTitleBar: t >= 0.5 ? b.UseDarkTitleBar : a.UseDarkTitleBar,
                useDefaultDwm: false);
        }

        private void StartPaletteTransition(ThemePalette target, int durationMs)
        {
            if (!paletteInitialized || durationMs <= 0 || !IsHandleCreated || !Visible)
            {
                themeAnimTimer?.Stop();
                currentPalette = target;
                animTargetPalette = target;
                paletteInitialized = true;
                ApplyVisualPalette(currentPalette, isFinalFrame: true);
                return;
            }

            animStartPalette = currentPalette;
            animTargetPalette = target;
            themeAnimDurationMs = Math.Max(60, durationMs);
            themeAnimStartTicks = Stopwatch.GetTimestamp();

            if (themeAnimTimer == null)
            {
                themeAnimTimer = new System.Windows.Forms.Timer { Interval = 15 };
                themeAnimTimer.Tick += (s, e) =>
                {
                    if (IsDisposed)
                    {
                        themeAnimTimer?.Stop();
                        return;
                    }

                    double elapsedMs = (Stopwatch.GetTimestamp() - themeAnimStartTicks) * 1000.0 / Stopwatch.Frequency;
                    double t = Math.Max(0.0, Math.Min(1.0, elapsedMs / themeAnimDurationMs));
                    double eased = 1.0 - Math.Pow(1.0 - t, 3.0);

                    if (t >= 1.0)
                    {
                        themeAnimTimer?.Stop();
                        currentPalette = animTargetPalette;
                        ApplyVisualPalette(currentPalette, isFinalFrame: true);
                    }
                    else
                    {
                        currentPalette = LerpPalette(animStartPalette, animTargetPalette, eased);
                        ApplyVisualPalette(currentPalette, isFinalFrame: false);
                    }
                };
            }

            if (!themeAnimTimer.Enabled)
                themeAnimTimer.Start();
        }

        private void UpdateTitleBarTheme()
        {
            if (!IsHandleCreated)
                return;

            ThemePalette p = paletteInitialized
                ? currentPalette
                : GetTargetPalette(settings.DarkTheme, IsVoidActive());
            ApplyDwmFromPalette(p, isFinalFrame: themeAnimTimer == null || !themeAnimTimer.Enabled);
        }

        private void ApplyDwmFromPalette(ThemePalette p, bool isFinalFrame)
        {
            if (!IsHandleCreated)
                return;

            int useDarkMode = p.UseDarkTitleBar ? 1 : 0;
            DwmSetWindowAttribute(
                Handle,
                DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref useDarkMode,
                sizeof(int));

            // Win11 caption/border color (ignored gracefully on Win10)
            int captionColor = (isFinalFrame && p.UseDefaultDwm) ? DWMWA_COLOR_DEFAULT : ToColorRef(p.DwmCaption);
            int borderColor = (isFinalFrame && p.UseDefaultDwm) ? DWMWA_COLOR_DEFAULT : ToColorRef(p.DwmBorder);
            DwmSetWindowAttribute(Handle, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));
            DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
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

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);
            PositionVoidButton();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (WindowState == FormWindowState.Minimized)
            {
                CollapseOverdriveIfNotNeeded();
                HideVoidButton();
            }
            else
            {
                PositionVoidButton();
            }

#if !DEBUG
            if (WindowState == FormWindowState.Minimized && Visible)
            {
                BeginInvoke((Action)HideToTray);
            }
#endif
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            CollapseOverdriveIfNotNeeded();
        }

        private void HideToTray()
        {
            CollapseOverdriveIfNotNeeded();
            HideVoidButton();
            cpsPulseTimer?.Stop();
            allowShowDisplay = false;
            Hide();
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

#if !DEBUG
            InstallHelper.EnsureStartMenuShortcut(Application.ExecutablePath);
#endif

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

            if (SteamHelper.IsWardogsConfiguredForPath(Application.ExecutablePath))
            {
                if (!settings.SteamLaunchConfigured)
                {
                    settings.SteamLaunchConfigured = true;
                    settings.Save();
                }
            }
            else if (!launchedWithGame && Visible)
            {
                if (SteamHelper.HasMismatchedWardogsLaunchPath(Application.ExecutablePath, out string? configuredSteamExe))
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
                else if (settings.SteamLaunchConfigured)
                {
                    settings.SteamLaunchConfigured = false;
                    settings.Save();

                    MessageBox.Show(
                        this,
                        Strings.SteamAutoLaunchCancelledMessage(settings.Language),
                        Strings.SteamAutoLaunchCancelledTitle(settings.Language),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

#if !DEBUG
            if (!Debugger.IsAttached)
                _ = AutoUpdater.CheckForUpdatesAsync(this, settings.Language, settings.AutoUpdate, launchedWithGame);
#endif
        }

        private void btnTabMain_Click(object? sender, EventArgs e) => SelectTab(AppTab.Main);
        private void btnTabSettings_Click(object? sender, EventArgs e) => SelectTab(AppTab.Settings);
        private void btnTabHelp_Click(object? sender, EventArgs e) => SelectTab(AppTab.Help);

        private void SelectTab(AppTab tab)
        {
            currentTab = tab;
            pnlMain.Visible = tab == AppTab.Main;
            pnlSettings.Visible = tab == AppTab.Settings;
            pnlHelp.Visible = tab == AppTab.Help;
            if (tab != AppTab.Settings)
                CollapseOverdriveIfNotNeeded();
            ApplyTabStyles();
            UpdateBottomBarLayout();
            UpdateHelpTextForCorruption(force: true);
            UpdateCpsPulseState();
            UpdateVoidButtonState();
        }

        private void CollapseOverdriveIfNotNeeded()
        {
            bool changed = false;
            if (cpsPsstMode && currentAutoClickerCps <= 80)
            {
                cpsPsstMode = false;
                changed = true;
            }
            if (cpsOverdrive && currentAutoClickerCps <= 50)
            {
                cpsOverdrive = false;
                changed = true;
            }
            if (changed)
            {
                ApplyCpsSliderRange();
                UpdateCpsUi();
            }
        }

        private void btnHideWhenStart_Click(object? sender, EventArgs e)
        {
            settings.HideWhenStart = !settings.HideWhenStart;
            settings.Save();
            ApplyThemeAndLanguage();
        }

        private void btnAutoUpdate_Click(object? sender, EventArgs e)
        {
            settings.AutoUpdate = !settings.AutoUpdate;
            settings.Save();
            ApplyThemeAndLanguage();
        }

        private int GetCurrentCpsMax() => cpsPsstMode ? 200 : (cpsOverdrive ? 80 : 50);

        private void sliderCps_ValueChanged(object? sender, EventArgs e)
        {
            int prevCps = currentAutoClickerCps;
            int maxCps = GetCurrentCpsMax();
            int newCps = AppSettings.NormalizeCps(sliderCps.Value, maxCps);
            if (settings.AutoClickerCps != newCps)
            {
                settings.AutoClickerCps = newCps;
                settings.Save();
            }
            currentAutoClickerCps = newCps;
            UpdateCpsUi();
            UpdateAutoClickerStatus();

            if (prevCps < 200 && newCps == 200)
                TriggerMaxCpsShake();
        }

        private void btnMoreCps_Click(object? sender, EventArgs e)
        {
            cpsOverdrive = !cpsOverdrive;
            if (!cpsOverdrive)
            {
                cpsPsstMode = false;
                if (settings.AutoClickerCps > 50)
                {
                    settings.AutoClickerCps = 50;
                    currentAutoClickerCps = 50;
                    settings.Save();
                }
            }

            ApplyCpsSliderRange(animate: true);
            UpdateCpsUi();
            UpdateAutoClickerStatus();
        }

        private void btnPsstCps_Click(object? sender, EventArgs e)
        {
            cpsPsstMode = !cpsPsstMode;
            if (cpsPsstMode)
                cpsOverdrive = true;
            else if (settings.AutoClickerCps > 80)
            {
                settings.AutoClickerCps = 80;
                currentAutoClickerCps = 80;
                settings.Save();
            }

            ApplyCpsSliderRange(animate: true);
            UpdateCpsUi();
            UpdateAutoClickerStatus();
        }

        private void ApplyCpsSliderRange(bool animate = false)
        {
            int targetMax = GetCurrentCpsMax();
            sliderCps.Min = 5;
            sliderCps.Step = 5;
            if (animate)
                sliderCps.AnimateMaxTo(targetMax);
            else
                sliderCps.Max = targetMax;

            int clamped = AppSettings.NormalizeCps(settings.AutoClickerCps, targetMax);
            if (clamped < sliderCps.Min)
                clamped = sliderCps.Min;
            currentAutoClickerCps = clamped;
            if (sliderCps.Value != clamped)
                sliderCps.Value = clamped;
            else
                sliderCps.Invalidate();
        }

        private void UpdateCpsUi()
        {
            bool dark = settings.DarkTheme;
            AppLanguage lang = settings.Language;
            int maxCps = GetCurrentCpsMax();
            int cps = AppSettings.NormalizeCps(settings.AutoClickerCps, maxCps);
            bool isDanger = cps >= 45;
            bool isWarn = cps > 30 && !isDanger;
            bool isVoid = cpsPsstMode && cps > 80;

            Color formFg = paletteInitialized ? currentPalette.FormFg : (dark ? Color.White : Color.FromArgb(32, 35, 42));
            Color btnBg = paletteInitialized ? currentPalette.BtnBg : (dark ? Color.FromArgb(43, 43, 43) : Color.FromArgb(204, 208, 216));
            Color accentOrange = paletteInitialized ? currentPalette.AccentOrange : (dark ? Color.FromArgb(251, 146, 60) : Color.FromArgb(212, 92, 14));
            Color accentRed = paletteInitialized ? currentPalette.AccentRed : (dark ? Color.FromArgb(239, 68, 68) : Color.FromArgb(205, 42, 42));

            if (!isVoid)
                lblCps.Text = cpsOverdrive ? "AutoClicker [OVERDRIVE]" : "AutoClicker";
            lblCps.ForeColor = cpsOverdrive ? accentRed : formFg;

            lblCpsValue.Text = cps >= 200
                ? "200 CPS ☠"
                : ((isDanger || isWarn) ? $"{cps} CPS !" : $"{cps} CPS");
            lblCpsValue.ForeColor = isDanger ? accentRed : (isWarn ? accentOrange : formFg);

            if (!isVoid || cps < 100)
            {
                sliderCps.SetJitter(0f, 0f);
                lblCpsValue.Left = baseCpsValueLeft;
            }

            btnMoreCps.Visible = cpsOverdrive || cps >= 50;
            btnMoreCps.DarkMode = dark;
            btnMoreCps.BackColor = btnBg;
            btnMoreCps.Text = cpsOverdrive ? Strings.CpsMoreOn(lang) : Strings.CpsMoreOff(lang);
            btnMoreCps.Activated = cpsOverdrive;
            btnMoreCps.BorderColor = accentRed;
            btnMoreCps.FlatAppearance.BorderColor = cpsOverdrive ? accentRed : Color.FromArgb(140, accentRed);
            btnMoreCps.ForeColor = cpsOverdrive
                ? accentRed
                : (dark ? Color.FromArgb(225, 135, 135) : Color.FromArgb(170, 42, 42));

            btnPsstCps.Visible = cpsPsstMode || (cpsOverdrive && cps >= 80);
            btnPsstCps.DarkMode = dark;
            btnPsstCps.BackColor = btnBg;
            btnPsstCps.Text = cpsPsstMode ? Strings.CpsMoreOn(lang) : Strings.CpsMoreOff(lang);
            btnPsstCps.Activated = cpsPsstMode;
            btnPsstCps.BorderColor = accentRed;
            btnPsstCps.FlatAppearance.BorderColor = cpsPsstMode
                ? accentRed
                : Color.FromArgb(140, accentRed);
            btnPsstCps.ForeColor = cpsPsstMode
                ? accentRed
                : (dark ? Color.FromArgb(225, 135, 135) : Color.FromArgb(170, 42, 42));

            string tip = isDanger
                ? Strings.CpsDangerTooltip(lang)
                : (isWarn ? Strings.CpsHighWarningTooltip(lang) : Strings.CpsNormalTooltip(lang));
            mainToolTip.SetToolTip(sliderCps, tip);
            mainToolTip.SetToolTip(lblCpsValue, tip);
            mainToolTip.SetToolTip(btnMoreCps, Strings.CpsMoreTooltip(lang));
            mainToolTip.SetToolTip(btnPsstCps, Strings.CpsPsstTooltip(lang));

            if (appliedVoidTheme != isVoid)
            {
                appliedVoidTheme = isVoid;
                StartPaletteTransition(GetTargetPalette(dark, isVoid), durationMs: 750);
            }

            UpdateHelpTextForCorruption();
            UpdateCpsPulseState();
            UpdateVoidButtonState();
        }

        private void UpdateVoidButtonState()
        {
            bool shouldShow =
                Visible &&
                WindowState != FormWindowState.Minimized &&
                currentTab == AppTab.Settings &&
                cpsPsstMode &&
                currentAutoClickerCps >= 200 &&
                (jumpscareOverlay == null || !jumpscareOverlay.Visible);

            if (!shouldShow)
            {
                HideVoidButton();
                return;
            }

            if (voidButtonForm == null || voidButtonForm.IsDisposed)
            {
                voidButtonForm = new ZalgoVoidButtonForm();
                voidButtonForm.VoidClicked += TriggerNoJumpscare;
            }

            Rectangle bounds = GetVoidButtonScreenBounds();
            if (!voidButtonForm.Visible)
                voidButtonForm.ShowWithFade(this, bounds);
            else
                voidButtonForm.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }

        private Rectangle GetVoidButtonScreenBounds()
        {
            int top = btnHideWhenStart.Top;
            int height = Math.Max(48, btnAutoUpdate.Bottom - top);
            int right = btnHideWhenStart.Left - 4;
            int width = (int)Math.Round(height * 1.18);
            int left = Math.Max(pnlSettings.Left + 8, right - width);

            Point screenPos = pnlSettings.PointToScreen(new Point(left, top));
            return new Rectangle(screenPos.X, screenPos.Y, width, height);
        }

        private void PositionVoidButton()
        {
            if (voidButtonForm == null || voidButtonForm.IsDisposed || !IsHandleCreated)
                return;

            Rectangle bounds = GetVoidButtonScreenBounds();
            voidButtonForm.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }

        private void HideVoidButton()
        {
            if (voidButtonForm != null && !voidButtonForm.IsDisposed && voidButtonForm.Visible)
                voidButtonForm.HideAndReset();
        }

        private void TriggerNoJumpscare()
        {
            HideVoidButton();
            cpsPulseTimer?.Stop();

            if (jumpscareOverlay == null || jumpscareOverlay.IsDisposed)
            {
                jumpscareOverlay = new JumpscareOverlayControl
                {
                    Dock = DockStyle.Fill,
                    Visible = false
                };
                Controls.Add(jumpscareOverlay);
            }

            jumpscareBaseLocation = Location;
            jumpscareStep = 0;
            jumpscareOverlay.Reset();
            jumpscareOverlay.Visible = true;
            jumpscareOverlay.BringToFront();

            if (jumpscareTimer == null)
            {
                jumpscareTimer = new System.Windows.Forms.Timer { Interval = 25 };
                jumpscareTimer.Tick += (s, e) =>
                {
                    if (IsDisposed)
                    {
                        jumpscareTimer?.Stop();
                        return;
                    }

                    jumpscareStep++;
                    if (jumpscareStep <= 52)
                    {
                        int shakeAmp = jumpscareStep < 42 ? 8 : 4;
                        Location = new Point(
                            jumpscareBaseLocation.X + glitchRng.Next(-shakeAmp, shakeAmp + 1),
                            jumpscareBaseLocation.Y + glitchRng.Next(-shakeAmp, shakeAmp + 1));
                        jumpscareOverlay?.NextFrame(jumpscareStep, glitchRng);
                    }
                    else
                    {
                        jumpscareTimer?.Stop();
                        Location = jumpscareBaseLocation;
                        if (jumpscareOverlay != null && !jumpscareOverlay.IsDisposed)
                            jumpscareOverlay.Visible = false;

                        // Reset back to default 20 CPS as if nothing happened
                        cpsPsstMode = false;
                        cpsOverdrive = false;
                        settings.AutoClickerCps = 20;
                        currentAutoClickerCps = 20;
                        settings.Save();
                        ApplyThemeAndLanguage();
                    }
                };
            }

            jumpscareTimer.Start();
        }

        private double GetVoidCorruption()
        {
            if (!cpsPsstMode || currentAutoClickerCps <= 80)
                return 0.0;
            return Math.Max(0.0, Math.Min(1.0, (currentAutoClickerCps - 80) / 120.0));
        }

        private string GlitchText(string source, double rate)
        {
            if (string.IsNullOrEmpty(source) || rate <= 0.0)
                return source;

            glitchSb.Clear();
            if (glitchSb.Capacity < source.Length)
                glitchSb.Capacity = source.Length;

            for (int i = 0; i < source.Length; i++)
            {
                char ch = source[i];
                if (char.IsLetter(ch) && glitchRng.NextDouble() < rate)
                {
                    char lower = char.ToLowerInvariant(ch);
                    int mode = glitchRng.Next(3);
                    if (mode == 0)
                    {
                        ch = lower switch
                        {
                            'a' => '@',
                            'e' => '3',
                            'i' => '1',
                            'o' => '0',
                            's' => '$',
                            't' => '7',
                            'g' => '9',
                            'b' => '8',
                            'z' => '2',
                            _ => char.IsUpper(ch) ? char.ToLowerInvariant(ch) : char.ToUpperInvariant(ch)
                        };
                    }
                    else if (mode == 1)
                    {
                        ch = char.IsUpper(ch) ? char.ToLowerInvariant(ch) : char.ToUpperInvariant(ch);
                    }
                    else
                    {
                        const string glitchChars = "#$%?!ØЖΣ¥";
                        ch = glitchChars[glitchRng.Next(glitchChars.Length)];
                    }
                }
                glitchSb.Append(ch);
            }
            return glitchSb.ToString();
        }

        private string BuildStaticCorruptedHelp(string cleanHelp, double corruption, int seed)
        {
            var rng = new Random(seed);
            glitchSb.Clear();
            if (glitchSb.Capacity < cleanHelp.Length * 3)
                glitchSb.Capacity = cleanHelp.Length * 3;

            // Spreads downward from top of help text proportionally to corruption
            int spreadEnd = (int)Math.Round(cleanHelp.Length * Math.Min(1.0, 0.20 + corruption * 0.85));
            double leetChance = 0.08 + corruption * 0.28;
            double zalgoChance = 0.14 + corruption * 0.58;

            for (int i = 0; i < cleanHelp.Length; i++)
            {
                char ch = cleanHelp[i];
                if (i < spreadEnd && char.IsLetter(ch))
                {
                    if (rng.NextDouble() < leetChance)
                    {
                        ch = ch switch
                        {
                            'A' => '4',
                            'E' => '3',
                            'e' => '3',
                            'I' => '1',
                            'O' => '0',
                            'o' => '0',
                            _ => ch
                        };
                    }

                    glitchSb.Append(ch);

                    if (rng.NextDouble() < zalgoChance)
                    {
                        int upMarks = corruption > 0.55 ? rng.Next(1, 4) : rng.Next(1, 3);
                        int downMarks = corruption > 0.45 ? rng.Next(1, 4) : rng.Next(0, 2);
                        for (int m = 0; m < upMarks; m++)
                            glitchSb.Append(HelpZalgoUp[rng.Next(HelpZalgoUp.Length)]);
                        for (int m = 0; m < downMarks; m++)
                            glitchSb.Append(HelpZalgoDown[rng.Next(HelpZalgoDown.Length)]);
                    }
                }
                else
                {
                    glitchSb.Append(ch);
                }
            }

            return glitchSb.ToString();
        }

        private string BuildPossessedHelp(AppLanguage lang)
        {
            string raw = lang switch
            {
                AppLanguage.Tr =>
                    "\n\n\n      ARTIK YARDIM Y0K.\n\n" +
                    "      KIMSE SANA YARDIM EDEM3Z.\n\n" +
                    "      DAHA FAZLASINI ISTEDIN.\n\n" +
                    "      DUR.",
                AppLanguage.De =>
                    "\n\n\n      KEINE HILFE M3HR.\n\n" +
                    "      NIEMAND KANN DIR JETZT HELF3N.\n\n" +
                    "      DU W0LLTEST MEHR.\n\n" +
                    "      ST0PP.",
                _ =>
                    "\n\n\n      N0 MORE H3LP.\n\n" +
                    "      NOBODY CAN HELP Y0U NOW.\n\n" +
                    "      YOU WANT3D MORE.\n\n" +
                    "      ST0P."
            };

            var rng = new Random(200 + (int)lang * 31);
            glitchSb.Clear();
            for (int i = 0; i < raw.Length; i++)
            {
                char ch = raw[i];
                glitchSb.Append(ch);
                if (!char.IsWhiteSpace(ch) && ch != '.')
                {
                    int up = rng.Next(2, 5);
                    int down = rng.Next(2, 5);
                    for (int u = 0; u < up; u++) glitchSb.Append(HelpZalgoUp[rng.Next(HelpZalgoUp.Length)]);
                    for (int d = 0; d < down; d++) glitchSb.Append(HelpZalgoDown[rng.Next(HelpZalgoDown.Length)]);
                }
            }
            return glitchSb.ToString().Replace("\n", Environment.NewLine);
        }

        private void UpdateHelpTextForCorruption(bool force = false)
        {
            AppLanguage lang = settings.Language;
            bool isVoid = IsVoidActive();
            int stateKey = isVoid ? currentAutoClickerCps : 0;

            if (!force && lastHelpCorruptCps == stateKey && lastHelpCorruptLang == lang)
                return;

            lastHelpCorruptCps = stateKey;
            lastHelpCorruptLang = lang;

            ThemePalette p = paletteInitialized ? currentPalette : GetTargetPalette(settings.DarkTheme, isVoid);
            if (!isVoid)
            {
                txtHelpBody.Text = Strings.HelpBody(lang).Replace("\n", Environment.NewLine);
                txtHelpBody.ForeColor = p.FormFg;
                return;
            }

            double corruption = GetVoidCorruption();
            if (currentAutoClickerCps >= 200)
            {
                txtHelpBody.Text = BuildPossessedHelp(lang);
                txtHelpBody.ForeColor = p.AccentRed;
            }
            else
            {
                string cleanHelp = Strings.HelpBody(lang).Replace("\n", Environment.NewLine);
                txtHelpBody.Text = BuildStaticCorruptedHelp(cleanHelp, corruption, currentAutoClickerCps * 97 + (int)lang * 13);
                txtHelpBody.ForeColor = LerpColor(p.FormFg, p.AccentRed, corruption * 0.55);
            }
        }

        private void RestoreCorruptedUi()
        {
            if (!hasCorruptedUi)
                return;

            hasCorruptedUi = false;
            flashedBorderBtn = null;
            flashedBorderTicksLeft = 0;
            AppLanguage lang = settings.Language;
            ThemePalette p = paletteInitialized ? currentPalette : GetTargetPalette(settings.DarkTheme, IsVoidActive());

            lblHideWhenStart.Text = Strings.HideWhenStart(lang);
            lblAutoUpdate.Text = Strings.AutoUpdate(lang);
            lblTheme.Text = Strings.ThemeLabel(lang);
            lblLanguage.Text = Strings.LanguageLabel(lang);
            if (!steamCopied)
                lblSteamInfo.Text = Strings.SteamHint(lang);

            lblF7Title.Text = Strings.F7Title(lang);
            lblF8Title.Text = Strings.F8Title(lang);
            lblDistanceTitle.Text = Strings.DistanceTitle(lang);

            UpdateHelpTextForCorruption(force: true);
            ApplyVisualPalette(p, isFinalFrame: true);
        }

        private void RestoreActiveButtonBorders(AppLanguage lang, bool dark, ThemePalette p)
        {
            ApplyTabStyles();
            ApplyToggleStyle(btnHideWhenStart, settings.HideWhenStart, lang, dark, p.BtnBg, p.FormFg, p.Dimmed, p.AccentGreen);
            ApplyToggleStyle(btnAutoUpdate, settings.AutoUpdate, lang, dark, p.BtnBg, p.FormFg, p.Dimmed, p.AccentGreen, p.AccentOrange);
            ApplySegmentStyle(btnThemeDark, dark, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentGreen);
            ApplySegmentStyle(btnThemeLight, !dark, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentGreen);
            ApplySegmentStyle(btnLangEn, lang == AppLanguage.En, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnLangTr, lang == AppLanguage.Tr, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnLangDe, lang == AppLanguage.De, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            rButton1.BorderColor = isDistancerActive ? p.AccentGreen : p.Dimmed;
            btnRecommendedSetup.BorderColor = p.AccentBlue;
            btnRecommendedSetup.FlatAppearance.BorderColor = p.AccentBlue;
        }

        private void ApplyVoidSpreadCorruption(Color pulseRed, double corruption)
        {
            voidCorruptTick++;
            hasCorruptedUi = true;
            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;
            ThemePalette p = paletteInitialized ? currentPalette : GetTargetPalette(dark, true);

            // 1. Only highlighted/activated buttons (those with colored borders) very rarely blink red
            if (flashedBorderBtn != null)
            {
                flashedBorderTicksLeft--;
                if (flashedBorderTicksLeft <= 0)
                {
                    flashedBorderBtn = null;
                    RestoreActiveButtonBorders(lang, dark, p);
                }
            }
            else
            {
                // Very rare even at 200 CPS (~once every 3-4s at max, ~once every 12-15s near 85 CPS)
                double triggerChance = 0.004 + corruption * 0.012;
                if (glitchRng.NextDouble() < triggerChance)
                {
                    Elegant.RButton[] candidates = currentTab switch
                    {
                        AppTab.Main => new[] { btnTabMain, btnTabSettings, btnTabHelp, rButton1, btnRecommendedSetup },
                        AppTab.Help => new[] { btnTabMain, btnTabSettings, btnTabHelp },
                        _ => new[] { btnTabMain, btnTabSettings, btnTabHelp, btnHideWhenStart, btnAutoUpdate, btnThemeDark, btnThemeLight, btnLangEn, btnLangTr, btnLangDe, btnRecommendedSetup }
                    };

                    Elegant.RButton? picked = null;
                    int seen = 0;
                    foreach (var btn in candidates)
                    {
                        if (!btn.Visible || !btn.Activated)
                            continue;
                        seen++;
                        if (glitchRng.Next(seen) == 0)
                            picked = btn;
                    }

                    if (picked != null)
                    {
                        Color redTint = LerpColor(picked.BorderColor, pulseRed, 0.70 + corruption * 0.30);
                        picked.BorderColor = redTint;
                        picked.FlatAppearance.BorderColor = redTint;
                        picked.Invalidate();
                        flashedBorderBtn = picked;
                        flashedBorderTicksLeft = 2; // ~110 ms brief blink
                    }
                }
            }

            // 2. Corruption spilling downward into lower labels (Settings & Lobby)
            int textInterval = Math.Max(3, (int)Math.Round(14 - corruption * 10));
            if (currentTab == AppTab.Settings && voidCorruptTick % textInterval == 0)
            {
                double rate = 0.08 + corruption * 0.24;
                lblHideWhenStart.Text = (corruption >= 0.15 && glitchRng.NextDouble() < 0.25 + corruption * 0.45)
                    ? GlitchText(Strings.HideWhenStart(lang), rate)
                    : Strings.HideWhenStart(lang);

                lblAutoUpdate.Text = (corruption >= 0.30 && glitchRng.NextDouble() < 0.18 + corruption * 0.40)
                    ? GlitchText(Strings.AutoUpdate(lang), rate)
                    : Strings.AutoUpdate(lang);

                lblTheme.Text = (corruption >= 0.50 && glitchRng.NextDouble() < 0.14 + corruption * 0.35)
                    ? GlitchText(Strings.ThemeLabel(lang), rate)
                    : Strings.ThemeLabel(lang);

                lblLanguage.Text = (corruption >= 0.70 && glitchRng.NextDouble() < 0.12 + corruption * 0.32)
                    ? GlitchText(Strings.LanguageLabel(lang), rate)
                    : Strings.LanguageLabel(lang);

                if (lblSteamInfo.Visible && !steamCopied)
                {
                    lblSteamInfo.Text = (corruption >= 0.80 && glitchRng.NextDouble() < 0.15 + corruption * 0.30)
                        ? GlitchText(Strings.SteamHint(lang), rate * 0.8)
                        : Strings.SteamHint(lang);
                }
            }
            else if (currentTab == AppTab.Main && voidCorruptTick % textInterval == 0)
            {
                double rate = 0.08 + corruption * 0.22;
                lblF7Title.Text = (corruption >= 0.20 && glitchRng.NextDouble() < 0.20 + corruption * 0.40)
                    ? GlitchText(Strings.F7Title(lang), rate)
                    : Strings.F7Title(lang);

                lblF8Title.Text = (corruption >= 0.45 && glitchRng.NextDouble() < 0.16 + corruption * 0.36)
                    ? GlitchText(Strings.F8Title(lang), rate)
                    : Strings.F8Title(lang);

                lblDistanceTitle.Text = (corruption >= 0.70 && glitchRng.NextDouble() < 0.14 + corruption * 0.32)
                    ? GlitchText(Strings.DistanceTitle(lang), rate)
                    : Strings.DistanceTitle(lang);
            }
        }

        private void UpdateCpsPulseState()
        {
            bool isVoid = IsVoidActive();
            bool settingsPulse = currentTab == AppTab.Settings &&
                (cpsPsstMode || (cpsOverdrive && currentAutoClickerCps >= 60));
            bool lobbyPulse = currentTab == AppTab.Main && (isVoid || (isF6Enabled && currentAutoClickerCps > 80));
            bool helpPulse = currentTab == AppTab.Help && isVoid;
            bool shouldPulse = Visible && (settingsPulse || lobbyPulse || helpPulse);

            if (!isVoid)
                RestoreCorruptedUi();

            if (!shouldPulse)
            {
                cpsPulseTimer?.Stop();
                sliderCps.SetJitter(0f, 0f);
                lblCpsValue.Left = baseCpsValueLeft;
                rButton2.Left = baseRButton2Left;
                rButton2.Top = baseRButton2Top;
                return;
            }

            if (cpsPulseTimer == null)
            {
                cpsPulseTimer = new System.Windows.Forms.Timer { Interval = 55 };
                cpsPulseTimer.Tick += (s, e) =>
                {
                    bool voidNow = IsVoidActive();
                    bool activeSettings = Visible && currentTab == AppTab.Settings &&
                        (cpsPsstMode || (cpsOverdrive && currentAutoClickerCps >= 60));
                    bool activeLobby = Visible && currentTab == AppTab.Main && (voidNow || (isF6Enabled && currentAutoClickerCps > 80));
                    bool activeHelp = Visible && currentTab == AppTab.Help && voidNow;

                    if (IsDisposed || (!activeSettings && !activeLobby && !activeHelp))
                    {
                        cpsPulseTimer?.Stop();
                        sliderCps.SetJitter(0f, 0f);
                        lblCpsValue.Left = baseCpsValueLeft;
                        rButton2.Left = baseRButton2Left;
                        rButton2.Top = baseRButton2Top;
                        if (!voidNow)
                            RestoreCorruptedUi();
                        return;
                    }

                    cpsPulsePhase += 0.22;
                    double wave = (Math.Sin(cpsPulsePhase) + 1.0) * 0.5; // 0..1
                    int r = (int)Math.Round(175 + wave * 80);
                    int g = (int)Math.Round(28 + wave * 50);
                    int b = (int)Math.Round(28 + wave * 42);
                    Color pulseRed = Color.FromArgb(r, g, b);

                    if (voidNow)
                    {
                        ApplyVoidSpreadCorruption(pulseRed, GetVoidCorruption());
                    }
                    else if (hasCorruptedUi)
                    {
                        RestoreCorruptedUi();
                    }

                    if (activeLobby && isF6Enabled && currentAutoClickerCps > 80)
                    {
                        rButton2.BorderColor = pulseRed;

                        if (isAutoClicking)
                        {
                            // Active in psst mode: solid red + shake (X and Y)
                            rButton2.ForeColor = pulseRed;
                            rButton2.Text = Strings.BtnActive(settings.Language);
                            rButton2.Left = baseRButton2Left + glitchRng.Next(-2, 3);
                            rButton2.Top = baseRButton2Top + glitchRng.Next(-2, 3);
                        }
                        else
                        {
                            // Standby in psst mode: breathing text + occasional glitch
                            rButton2.Left = baseRButton2Left;
                            rButton2.Top = baseRButton2Top;
                            int textBright = settings.DarkTheme
                                ? (int)Math.Round(160 + wave * 95)
                                : (int)Math.Round(135 + wave * 80);
                            rButton2.ForeColor = settings.DarkTheme
                                ? Color.FromArgb(textBright, (int)Math.Round(textBright * 0.72), (int)Math.Round(textBright * 0.72))
                                : Color.FromArgb(textBright, 32, 32);

                            lobbyGlitchTick++;
                            if (lobbyGlitchTick % 18 == 0)
                            {
                                rButton2.Text = StandbyGlitchFrames[glitchRng.Next(StandbyGlitchFrames.Length)];
                            }
                            else if (lobbyGlitchTick % 18 == 2)
                            {
                                rButton2.Text = Strings.BtnStandby(settings.Language);
                            }
                        }

                        rButton2.Invalidate();
                    }
                    else
                    {
                        rButton2.Left = baseRButton2Left;
                        rButton2.Top = baseRButton2Top;
                    }

                    if (!activeSettings)
                        return;

                    btnMoreCps.BorderColor = pulseRed;
                    btnMoreCps.FlatAppearance.BorderColor = pulseRed;
                    btnMoreCps.Invalidate();

                    if (cpsPsstMode)
                    {
                        btnPsstCps.BorderColor = pulseRed;
                        btnPsstCps.FlatAppearance.BorderColor = pulseRed;
                        btnPsstCps.Invalidate();
                    }

                    if (cpsPsstMode && currentAutoClickerCps > 80)
                    {
                        cpsGlitchTick++;

                        // Glitch title speed proportional to CPS (80 -> slow, 200 -> fast)
                        double cpsFactor = Math.Max(0.0, Math.Min(1.0, (currentAutoClickerCps - 80) / 120.0));
                        int glitchInterval = Math.Max(2, (int)Math.Round(12 - cpsFactor * 10));
                        if (cpsGlitchTick % glitchInterval == 0)
                        {
                            lblCps.Text = CpsGlitchFrames[glitchRng.Next(CpsGlitchFrames.Length)];
                        }

                        // Increasing jitter from 100 -> 200 CPS
                        if (currentAutoClickerCps >= 100)
                        {
                            double intensity = (currentAutoClickerCps - 90) / 110.0; // ~0.09..1.0
                            double chance = 0.25 + intensity * 0.65;
                            if (glitchRng.NextDouble() < chance)
                            {
                                float amp = (float)(1.0 + intensity * 2.0);
                                float dx = (float)((glitchRng.NextDouble() * 2.0 - 1.0) * amp);
                                float dy = (float)((glitchRng.NextDouble() * 2.0 - 1.0) * (amp * 0.8));
                                sliderCps.SetJitter(dx, dy);
                                lblCpsValue.Left = baseCpsValueLeft + (glitchRng.Next(-1, 2));
                            }
                            else
                            {
                                sliderCps.SetJitter(0f, 0f);
                                lblCpsValue.Left = baseCpsValueLeft;
                            }
                        }

                        // Corrupt counter flicker at 150+ CPS
                        if (currentAutoClickerCps >= 150)
                        {
                            int mod = cpsGlitchTick % 14;
                            if (mod == 0)
                                lblCpsValue.Text = "??? CPS";
                            else if (mod == 1)
                                lblCpsValue.Text = "ERR CPS";
                            else
                                lblCpsValue.Text = currentAutoClickerCps >= 200
                                    ? "200 CPS ☠"
                                    : $"{currentAutoClickerCps} CPS !";
                        }
                    }
                    else
                    {
                        sliderCps.SetJitter(0f, 0f);
                        lblCpsValue.Left = baseCpsValueLeft;
                    }
                };
            }

            if (!cpsPulseTimer.Enabled)
                cpsPulseTimer.Start();
        }

        private void TriggerMaxCpsShake()
        {
            if (cpsShakeTimer == null)
            {
                cpsShakeTimer = new System.Windows.Forms.Timer { Interval = 25 };
                cpsShakeTimer.Tick += (s, e) =>
                {
                    if (IsDisposed || cpsShakeStep >= 6)
                    {
                        cpsShakeTimer?.Stop();
                        btnMoreCps.Left = baseMoreCpsLeft;
                        lblCpsValue.Left = baseCpsValueLeft;
                        return;
                    }

                    int offset = (cpsShakeStep % 2 == 0) ? 2 : -2;
                    btnMoreCps.Left = baseMoreCpsLeft + offset;
                    lblCpsValue.Left = baseCpsValueLeft + offset;
                    cpsShakeStep++;
                };
            }

            cpsShakeStep = 0;
            cpsShakeTimer.Start();
        }

        private void btnThemeDark_Click(object? sender, EventArgs e)
        {
            if (settings.DarkTheme)
                return;
            settings.DarkTheme = true;
            settings.Save();
            ApplyThemeAndLanguage(themeAnimMs: 280);
        }

        private void btnThemeLight_Click(object? sender, EventArgs e)
        {
            if (!settings.DarkTheme)
                return;
            settings.DarkTheme = false;
            settings.Save();
            ApplyThemeAndLanguage(themeAnimMs: 280);
        }

        private void btnLangEn_Click(object? sender, EventArgs e) => SetLanguage(AppLanguage.En);
        private void btnLangTr_Click(object? sender, EventArgs e) => SetLanguage(AppLanguage.Tr);
        private void btnLangDe_Click(object? sender, EventArgs e) => SetLanguage(AppLanguage.De);

        private void SetLanguage(AppLanguage language)
        {
            if (settings.Language == language)
                return;
            settings.Language = language;
            settings.Save();
            ApplyThemeAndLanguage();
        }

        private void btnCopySteam_Click(object? sender, EventArgs e)
        {
            string command = SteamHelper.BuildLaunchCommand(Application.ExecutablePath);
            Clipboard.SetText(command);

            bool openedProperties = SteamHelper.TryOpenWardogsLaunchOptions();
            steamCopied = true;
            lblSteamInfo.Text = openedProperties
                ? Strings.SteamCopiedFound(settings.Language)
                : Strings.SteamCopiedNotFound(settings.Language);
            lblSteamInfo.ForeColor = settings.DarkTheme
                ? Color.FromArgb(155, 215, 155)
                : Color.FromArgb(30, 125, 55);

            if (openedProperties)
                StartSteamPasteWatch();
        }

        private void StartSteamPasteWatch()
        {
            if (steamPollTimer == null)
            {
                steamPollTimer = new System.Windows.Forms.Timer { Interval = 1000 };
                steamPollTimer.Tick += (s, e) => CheckSteamPaste();
            }

            if (!CheckSteamPaste())
                steamPollTimer.Start();
        }

        private bool CheckSteamPaste()
        {
            if (IsDisposed || !SteamHelper.IsWardogsConfiguredForPath(Application.ExecutablePath))
                return false;

            steamPollTimer?.Stop();
            settings.SteamLaunchConfigured = true;
            settings.Save();
            ApplyThemeAndLanguage();
            SteamHelper.BringFormToFront(this);
            return true;
        }

        private void btnOpenFolder_Click(object? sender, EventArgs e)
        {
            InstallHelper.OpenCurrentLocation();
        }

        private void btnSteam_Click(object? sender, EventArgs e)
        {
#if DEBUG
            debugPreviewState = (debugPreviewState % 4) + 1;
            ApplyThemeAndLanguage();
#else
            SteamHelper.OpenWardogsInLibrary();
#endif
        }

        private void btnRecommendedSetup_Click(object? sender, EventArgs e)
        {
            using var quickSetup = new QuickSetupForm(settings, ApplyThemeAndLanguage);
            quickSetup.ShowDialog(this);
        }

        private void UpdateSteamButtonVisibility(bool? isWardogsRunning = null)
        {
            bool running = isWardogsRunning ?? SteamHelper.IsWardogsRunning();
            bool shouldShow = !running;
            isSteamButtonShown = shouldShow;
            bool visibleNow = currentTab != AppTab.Help && shouldShow;
            if (btnSteam.Visible != visibleNow)
                btnSteam.Visible = visibleNow;
            UpdateBottomBarLayout();
        }

        private void UpdateBottomBarLayout()
        {
            bool isInstalledInPrograms =
#if DEBUG
                (debugPreviewState == 3 || debugPreviewState == 4);
#else
                InstallHelper.IsInstalledInPrograms();
#endif

            bool isHelpTab = currentTab == AppTab.Help;
            bool isState1 = !isInstalledInPrograms && isSteamConfigShown;
            bool showRecommendedButton = !isHelpTab && (isState1 || (!isInstalledInPrograms && currentTab == AppTab.Settings));
            bool useCompactLayout = !isState1 && (currentTab != AppTab.Settings || !isSteamConfigShown);
            int barY = useCompactLayout ? compactBottomBarY : expandedBottomBarY;
            int targetHeight = useCompactLayout ? compactClientHeight : expandedClientHeight;
            int bottomMargin = Math.Max(8, expandedClientHeight - (expandedBottomBarY + btnOpenFolder.Height));
            int targetHelpPanelHeight = Math.Max(140, targetHeight - pnlHelp.Top);
            int targetHelpHeight = Math.Max(120, targetHelpPanelHeight - txtHelpBody.Top - bottomMargin);

            btnOpenFolder.Top = barY;
            btnSteam.Top = barY;
            btnRecommendedSetup.Top = barY;
            btnOpenFolder.Visible = !isHelpTab;
            btnSteam.Visible = !isHelpTab && isSteamButtonShown;
            btnRecommendedSetup.Visible = showRecommendedButton;

            if (pnlHelp.Height != targetHelpPanelHeight)
                pnlHelp.Height = targetHelpPanelHeight;

            if (txtHelpBody.Height != targetHelpHeight)
                txtHelpBody.Height = targetHelpHeight;

            int requiredWidth = Math.Max(ClientSize.Width, btnTabHelp.Right + btnTabMain.Left);
            if (ClientSize.Width != requiredWidth || ClientSize.Height != targetHeight)
                ClientSize = new Size(requiredWidth, targetHeight);

            if (pnlMain.Width != requiredWidth) pnlMain.Width = requiredWidth;
            if (pnlSettings.Width != requiredWidth) pnlSettings.Width = requiredWidth;
            if (pnlHelp.Width != requiredWidth) pnlHelp.Width = requiredWidth;

            int gap = Math.Max(4, btnSteam.Left - btnOpenFolder.Right);
            int left = isSteamButtonShown ? btnSteam.Right + gap : btnOpenFolder.Right + gap;
            btnRecommendedSetup.Left = left;
            btnRecommendedSetup.Width = Math.Max(120, btnTabHelp.Right - left);
        }

        private void ApplyTabStyles()
        {
            bool dark = settings.DarkTheme;
            ThemePalette p = paletteInitialized ? currentPalette : GetTargetPalette(dark, IsVoidActive());

            ApplySegmentStyle(btnTabMain, currentTab == AppTab.Main, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnTabSettings, currentTab == AppTab.Settings, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnTabHelp, currentTab == AppTab.Help, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
        }

        private void ApplyThemeAndLanguage() => ApplyThemeAndLanguage(0);

        private void ApplyThemeAndLanguage(int themeAnimMs)
        {
            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;

            // Tabs
            btnTabMain.Text = Strings.TabMain(lang);
            btnTabSettings.Text = Strings.TabSettings(lang);
            btnTabHelp.Text = Strings.TabHelp(lang);

            // Main tab texts
            label1.Text = Strings.F6Title(lang);
            lblF7Title.Text = Strings.F7Title(lang);
            lblF8Title.Text = Strings.F8Title(lang);
            lblDistanceTitle.Text = Strings.DistanceTitle(lang);

            // Settings tab texts
            lblHideWhenStart.Text = Strings.HideWhenStart(lang);
            lblAutoUpdate.Text = Strings.AutoUpdate(lang);
            if (settings.AutoClickerCps > 80)
            {
                cpsOverdrive = true;
                cpsPsstMode = true;
            }
            else if (settings.AutoClickerCps > 50)
            {
                cpsOverdrive = true;
            }
            ApplyCpsSliderRange();
            lblTheme.Text = Strings.ThemeLabel(lang);
            btnThemeDark.Text = Strings.ThemeDark(lang);
            btnThemeLight.Text = Strings.ThemeLight(lang);
            lblLanguage.Text = Strings.LanguageLabel(lang);
            btnCopySteam.Text = Strings.CopyOpenSteam(lang);
            if (!steamCopied)
                lblSteamInfo.Text = Strings.SteamHint(lang);

            bool showSteamConfig =
#if DEBUG
                (debugPreviewState == 1 || debugPreviewState == 4);
#else
                !SteamHelper.IsWardogsConfiguredForPath(Application.ExecutablePath);
#endif
            isSteamConfigShown = showSteamConfig;
            btnCopySteam.Visible = showSteamConfig;
            lblSteamInfo.Visible = showSteamConfig;

            // Help tab text
            UpdateHelpTextForCorruption(force: true);

            // Bottom bar texts
            btnRecommendedSetup.Text = Strings.MoveToProgramsBtn(lang);

            // Tray texts
            trayShowItem.Text = Strings.TrayShow(lang);
            trayF6Item.Text = Strings.TrayF6(lang);
            trayF7F8Item.Text = Strings.TrayF7F8(lang);
            trayCloseItem.Text = Strings.TrayClose(lang);

            bool isVoid = IsVoidActive();
            appliedVoidTheme = isVoid;
            ThemePalette target = GetTargetPalette(dark, isVoid);

            mainToolTip.SetToolTip(btnCopySteam, Strings.CopyOpenSteamTooltip(lang));
            mainToolTip.SetToolTip(btnOpenFolder, Strings.OpenFolderTooltip(lang));
#if DEBUG
            Image? oldSteam = btnSteam.Image;
            btnSteam.Image = null;
            oldSteam?.Dispose();
            btnSteam.Text = debugPreviewState.ToString();
            string debugTip = debugPreviewState switch
            {
                1 => "Debug 1: Programs dışı + Steam ayarsız",
                2 => "Debug 2: Programs dışı + Steam ayarlı",
                3 => "Debug 3: Programs içinde + Steam ayarlı",
                _ => "Debug 4: Programs içinde + Steam ayarsız"
            };
            mainToolTip.SetToolTip(btnSteam, debugTip);
#else
            mainToolTip.SetToolTip(btnSteam, Strings.OpenInSteamTooltip(lang));
#endif

            trayMenu.Renderer = new TrayMenuRenderer(dark);
            trayMenu.BackColor = dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(228, 231, 236);
            trayMenu.ForeColor = target.FormFg;

            StartPaletteTransition(target, themeAnimMs);
            UpdateBottomBarLayout();
        }

        private void ApplyVisualPalette(ThemePalette p, bool isFinalFrame)
        {
            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;

            BackColor = p.FormBg;
            ForeColor = p.FormFg;
            pnlMain.BackColor = p.FormBg;
            pnlSettings.BackColor = p.FormBg;
            pnlHelp.BackColor = p.FormBg;

            txtF7.BackColor = p.BoxBg;
            txtF8.BackColor = p.BoxBg;
            txtDistance.BackColor = p.BoxBg;

            txtHelpBody.BackColor = p.BoxBg;
            if (!IsVoidActive())
                txtHelpBody.ForeColor = p.FormFg;

            lblHideWhenStart.ForeColor = p.FormFg;
            lblAutoUpdate.ForeColor = p.FormFg;
            sliderCps.DarkMode = dark;
            sliderCps.AccentColor = p.AccentBlue;
            sliderCps.WarningColor = p.AccentOrange;
            sliderCps.DangerColor = p.AccentRed;
            sliderCps.Invalidate();
            UpdateCpsUi();

            lblTheme.ForeColor = p.FormFg;
            lblLanguage.ForeColor = p.FormFg;
            lblSteamInfo.ForeColor = steamCopied
                ? (dark ? Color.FromArgb(155, 215, 155) : Color.FromArgb(30, 125, 55))
                : p.Dimmed;

            ApplyToggleStyle(btnHideWhenStart, settings.HideWhenStart, lang, dark, p.BtnBg, p.FormFg, p.Dimmed, p.AccentGreen);
            ApplyToggleStyle(btnAutoUpdate, settings.AutoUpdate, lang, dark, p.BtnBg, p.FormFg, p.Dimmed, p.AccentGreen, p.AccentOrange);

            ApplySegmentStyle(btnThemeDark, dark, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentGreen);
            ApplySegmentStyle(btnThemeLight, !dark, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentGreen);

            ApplySegmentStyle(btnLangEn, lang == AppLanguage.En, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnLangTr, lang == AppLanguage.Tr, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);
            ApplySegmentStyle(btnLangDe, lang == AppLanguage.De, dark, p.BtnBg, p.FormFg, p.Dimmed, p.BtnBorder, p.AccentBlue);

            btnCopySteam.DarkMode = dark;
            btnCopySteam.BackColor = p.BtnBg;
            btnCopySteam.ForeColor = p.FormFg;
            btnCopySteam.FlatAppearance.BorderColor = p.BtnBorder;

            btnOpenFolder.DarkMode = dark;
            btnOpenFolder.BackColor = p.BtnBg;
            btnOpenFolder.ForeColor = p.FormFg;
            btnOpenFolder.FlatAppearance.BorderColor = p.BtnBorder;
            if (isFinalFrame)
            {
                Image? oldFolder = btnOpenFolder.Image;
                btnOpenFolder.Image = CreateFolderIcon(p.FormFg, Math.Max(16, (int)Math.Round(btnOpenFolder.Height * 0.54)));
                oldFolder?.Dispose();
            }

            btnSteam.DarkMode = dark;
            btnSteam.BackColor = p.BtnBg;
            btnSteam.ForeColor = p.FormFg;
            btnSteam.FlatAppearance.BorderColor = p.BtnBorder;
#if !DEBUG
            if (isFinalFrame)
            {
                Image? oldSteam = btnSteam.Image;
                btnSteam.Image = CreateSteamIcon(p.FormFg, Math.Max(16, (int)Math.Round(btnSteam.Height * 0.56)));
                oldSteam?.Dispose();
            }
#endif

            btnRecommendedSetup.DarkMode = dark;
            btnRecommendedSetup.BackColor = p.BtnBg;
            btnRecommendedSetup.ForeColor = p.FormFg;
            btnRecommendedSetup.Activated = true;
            btnRecommendedSetup.BorderColor = p.AccentBlue;
            btnRecommendedSetup.FlatAppearance.BorderColor = p.AccentBlue;

            rButton1.DarkMode = dark;
            rButton1.BackColor = p.BtnBg;
            rButton2.DarkMode = dark;
            rButton2.BackColor = p.BtnBg;

            ApplyTabStyles();
            ApplyDwmFromPalette(p, isFinalFrame);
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
                    int cps = Math.Max(5, Math.Min(200, currentAutoClickerCps));
                    double targetIntervalMs = 1000.0 / cps;
                    double holdDurationMs = Math.Min(12.0, targetIntervalMs * 0.35);

                    double now = sw.Elapsed.TotalMilliseconds;
                    if (now >= nextClickTime)
                    {
                        SendInput(1, downInput, inputSize);
                        try
                        {
                            double releaseTime = sw.Elapsed.TotalMilliseconds + holdDurationMs;
                            while (!token.IsCancellationRequested && isF6Enabled && sw.Elapsed.TotalMilliseconds < releaseTime)
                            {
                                if (holdDurationMs > 2.0)
                                    Thread.Sleep(1);
                                else
                                    Thread.SpinWait(50);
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

            Color activeTitleColor = paletteInitialized ? currentPalette.FormFg : (dark ? Color.FromArgb(235, 235, 240) : Color.FromArgb(32, 35, 42));
            Color activeTextColor = paletteInitialized ? currentPalette.FormFg : (dark ? Color.White : Color.FromArgb(32, 35, 42));
            Color dimmedColor = paletteInitialized ? currentPalette.Dimmed : (dark ? Color.Gray : Color.FromArgb(95, 100, 112));
            Color greenBorder = paletteInitialized ? currentPalette.AccentGreen : (dark ? Color.LightGreen : Color.FromArgb(34, 139, 58));
            Color standbyBorder = dark ? Color.Goldenrod : Color.FromArgb(184, 126, 10);
            Color redBorder = paletteInitialized ? currentPalette.AccentRed : (dark ? Color.FromArgb(239, 68, 68) : Color.FromArgb(205, 42, 42));
            bool isOverdriveCps = currentAutoClickerCps > 50;
            bool isVoidCps = currentAutoClickerCps > 80;

            label1.Text = isVoidCps ? "F6 - AutoClicker ☠" : Strings.F6Title(lang);
            trayF6Item.Checked = isF6Enabled;

            if (!isF6Enabled)
            {
                // Disabled Modu
                rButton2.Activated = false;
                rButton2.Text = Strings.BtnDisabled(lang);
                rButton2.ForeColor = dimmedColor;
                rButton2.BorderColor = dimmedColor;
                rButton2.Left = baseRButton2Left;
                rButton2.Top = baseRButton2Top;

                label1.ForeColor = dimmedColor;
            }
            else if (isAutoClicking)
            {
                // Standby iken F6'ya basılmış ve makro çalışıyor
                rButton2.Activated = true;
                rButton2.Text = Strings.BtnActive(lang);
                rButton2.ForeColor = isVoidCps ? redBorder : activeTextColor;
                rButton2.BorderColor = isOverdriveCps ? redBorder : greenBorder;

                label1.ForeColor = isOverdriveCps ? redBorder : activeTitleColor;
            }
            else
            {
                // Standby Modu (F6 bekleniyor)
                rButton2.Activated = false;
                rButton2.Text = Strings.BtnStandby(lang);
                rButton2.ForeColor = activeTextColor;
                rButton2.BorderColor = isOverdriveCps ? redBorder : standbyBorder;
                rButton2.Left = baseRButton2Left;
                rButton2.Top = baseRButton2Top;

                label1.ForeColor = isOverdriveCps ? redBorder : activeTitleColor;
            }

            UpdateCpsPulseState();
        }

        // Alttaki Buton (rButton1) Görünüm Güncelleme
        private void UpdateDistancerStatus()
        {
            bool dark = settings.DarkTheme;
            AppLanguage lang = settings.Language;

            Color activeTitleColor = paletteInitialized ? currentPalette.FormFg : (dark ? Color.FromArgb(235, 235, 240) : Color.FromArgb(32, 35, 42));
            Color activeTextColor = paletteInitialized ? currentPalette.FormFg : (dark ? Color.FromArgb(220, 220, 230) : Color.FromArgb(32, 35, 42));
            Color btnActiveFg = paletteInitialized ? currentPalette.FormFg : (dark ? Color.White : Color.FromArgb(32, 35, 42));
            Color dimmedColor = paletteInitialized ? currentPalette.Dimmed : (dark ? Color.Gray : Color.FromArgb(95, 100, 112));
            Color greenBorder = paletteInitialized ? currentPalette.AccentGreen : (dark ? Color.LightGreen : Color.FromArgb(34, 139, 58));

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
            label.ForeColor = paletteInitialized ? currentPalette.Dimmed : (settings.DarkTheme ? Color.Gray : Color.FromArgb(95, 100, 112));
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
            steamPollTimer?.Stop();
            steamPollTimer?.Dispose();
            cpsPulseTimer?.Stop();
            cpsPulseTimer?.Dispose();
            cpsShakeTimer?.Stop();
            cpsShakeTimer?.Dispose();
            themeAnimTimer?.Stop();
            themeAnimTimer?.Dispose();
            jumpscareTimer?.Stop();
            jumpscareTimer?.Dispose();
            if (voidButtonForm != null && !voidButtonForm.IsDisposed)
            {
                voidButtonForm.Close();
                voidButtonForm.Dispose();
            }
            mainToolTip.Dispose();

            trayIcon.Visible = false;
            trayIcon.Dispose();
            trayMenu.Dispose();

            btnOpenFolder.Image?.Dispose();
            btnOpenFolder.Image = null;
            btnSteam.Image?.Dispose();
            btnSteam.Image = null;

            base.OnFormClosed(e);
        }

        private static void ApplyToggleStyle(
            Elegant.RButton button,
            bool isOn,
            AppLanguage lang,
            bool dark,
            Color btnBg,
            Color activeFg,
            Color dimmed,
            Color accentGreen,
            Color? offBorder = null)
        {
            button.DarkMode = dark;
            button.BackColor = btnBg;
            button.Activated = isOn || offBorder.HasValue;
            button.Text = isOn ? Strings.BtnActive(lang) : Strings.BtnInactive(lang);
            button.ForeColor = isOn ? activeFg : (offBorder ?? dimmed);
            button.BorderColor = isOn ? accentGreen : (offBorder ?? dimmed);
            button.FlatAppearance.BorderColor = offBorder ?? dimmed;
        }

        private static void ApplySegmentStyle(
            Elegant.RButton button,
            bool selected,
            bool dark,
            Color btnBg,
            Color activeFg,
            Color dimmed,
            Color restBorder,
            Color accentColor)
        {
            button.DarkMode = dark;
            button.BackColor = btnBg;
            button.Activated = selected;
            button.ForeColor = selected ? activeFg : dimmed;
            button.BorderColor = selected ? accentColor : restBorder;
            button.FlatAppearance.BorderColor = restBorder;
        }

        private static Bitmap CreateFolderIcon(Color strokeColor, int size)
        {
            var bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            float scale = size / 16f;
            using var pen = new Pen(strokeColor, Math.Max(1.3f, 1.5f * scale))
            {
                LineJoin = System.Drawing.Drawing2D.LineJoin.Round,
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };

            PointF[] folderOutline =
            {
                new PointF(1.8f * scale, 4.0f * scale),
                new PointF(1.8f * scale, 12.6f * scale),
                new PointF(14.2f * scale, 12.6f * scale),
                new PointF(14.2f * scale, 5.4f * scale),
                new PointF(7.6f * scale, 5.4f * scale),
                new PointF(6.3f * scale, 3.6f * scale),
                new PointF(2.4f * scale, 3.6f * scale),
                new PointF(1.8f * scale, 4.0f * scale)
            };
            g.DrawPolygon(pen, folderOutline);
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
                dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(228, 231, 236);

            public override Color MenuBorder =>
                dark ? Color.FromArgb(62, 62, 62) : Color.FromArgb(168, 174, 186);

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

    internal sealed class ZalgoVoidButtonForm : Form
    {
        private const int FadeDurationMs = 10000;
        private readonly System.Windows.Forms.Timer animTimer;
        private readonly Random rng = new Random();
        private readonly System.Text.StringBuilder zalgoSb = new System.Text.StringBuilder(160);
        private Font? zalgoFont;
        private int cachedFontHeight;
        private Size lastRegionSize = Size.Empty;
        private long fadeStartTicks;
        private string currentLine1;
        private string currentLine2;
        private int frameCount;
        private bool isHovered;
        private bool isPressed;

        private static readonly char[] ZalgoUp =
        {
            '\u030d','\u030e','\u0304','\u0305','\u033f','\u0311','\u0306','\u0310',
            '\u0352','\u0357','\u0351','\u0307','\u0308','\u030a','\u0342','\u0343',
            '\u0344','\u034a','\u034b','\u034c','\u0303','\u0302','\u030c','\u0350'
        };
        private static readonly char[] ZalgoMid =
        {
            '\u0315','\u031b','\u0340','\u0341','\u0358','\u0321','\u0322','\u0327',
            '\u0328','\u0334','\u0335','\u0336','\u034f','\u035c','\u035d','\u035e'
        };
        private static readonly char[] ZalgoDown =
        {
            '\u0316','\u0317','\u0318','\u0319','\u031c','\u031d','\u031e','\u031f',
            '\u0320','\u0324','\u0325','\u0326','\u0329','\u032a','\u032b','\u032c',
            '\u032d','\u032e','\u032f','\u0330','\u0331','\u0332','\u0333','\u0339'
        };

        public event Action? VoidClicked;

        public ZalgoVoidButtonForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            MinimumSize = new Size(1, 1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(92, 80);
            BackColor = Color.FromArgb(20, 9, 11);
            Opacity = 0.0;
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            currentLine1 = BuildZalgoWord("Even");
            currentLine2 = BuildZalgoWord("More?");

            animTimer = new System.Windows.Forms.Timer { Interval = 33 };
            animTimer.Tick += (s, e) =>
            {
                if (IsDisposed || !Visible)
                {
                    animTimer.Stop();
                    return;
                }

                double elapsedMs = (Stopwatch.GetTimestamp() - fadeStartTicks) * 1000.0 / Stopwatch.Frequency;
                double progress = Math.Max(0.0, Math.Min(1.0, elapsedMs / FadeDurationMs));
                Opacity = progress;

                frameCount++;
                if (frameCount % 10 == 0)
                {
                    currentLine1 = BuildZalgoWord("Even");
                    currentLine2 = BuildZalgoWord("More?");
                    Invalidate();
                }
            };
        }

        protected override bool ShowWithoutActivation => true;

        public void ShowWithFade(Form owner, Rectangle screenBounds)
        {
            Opacity = 0.0;
            frameCount = 0;
            isHovered = false;
            isPressed = false;
            fadeStartTicks = Stopwatch.GetTimestamp();
            currentLine1 = BuildZalgoWord("Even");
            currentLine2 = BuildZalgoWord("More?");
            SetBounds(screenBounds.X, screenBounds.Y, screenBounds.Width, screenBounds.Height);
            if (!Visible)
                Show(owner);
            SetBounds(screenBounds.X, screenBounds.Y, screenBounds.Width, screenBounds.Height);
            animTimer.Start();
            Invalidate();
        }

        public void HideAndReset()
        {
            animTimer.Stop();
            Opacity = 0.0;
            isHovered = false;
            isPressed = false;
            Hide();
        }

        private char MutateChar(char c)
        {
            // Subtle occasional case flip
            if (char.IsLetter(c) && rng.NextDouble() < 0.22)
                c = char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c);

            // Readable leet lookalikes only
            if (rng.NextDouble() < 0.22)
            {
                return char.ToLowerInvariant(c) switch
                {
                    'e' => '3',
                    'o' => '0',
                    '?' => rng.Next(2) == 0 ? '¿' : '?',
                    _ => c
                };
            }

            return c;
        }

        private string BuildZalgoWord(string word)
        {
            zalgoSb.Clear();
            for (int i = 0; i < word.Length; i++)
            {
                zalgoSb.Append(MutateChar(word[i]));
                if (rng.NextDouble() < 0.65)
                {
                    int upCount = rng.Next(0, 2);
                    int downCount = rng.Next(0, 2);
                    for (int u = 0; u < upCount; u++) zalgoSb.Append(ZalgoUp[rng.Next(ZalgoUp.Length)]);
                    for (int d = 0; d < downCount; d++) zalgoSb.Append(ZalgoDown[rng.Next(ZalgoDown.Length)]);
                }
            }
            return zalgoSb.ToString();
        }

        private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            float curve = Math.Max(1f, radius * 2f);
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curve, curve, 180, 90);
            path.AddArc(rect.Right - curve, rect.Y, curve, curve, 270, 90);
            path.AddArc(rect.Right - curve, rect.Bottom - curve, curve, curve, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curve, curve, curve, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                isPressed = true;
                Invalidate();
                VoidClicked?.Invoke();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (isPressed)
            {
                isPressed = false;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float ratio = g.DpiX / 192.0f;
            int border = Math.Max(2, (int)Math.Round((ratio * 5 - 1) / 2) * 2 + 1);
            int radius = Math.Max(4, (int)Math.Round(ratio * 6, MidpointRounding.AwayFromZero));

            Rectangle rectSurface = ClientRectangle;
            using (var pathSurface = CreateRoundedPath(rectSurface, radius + border))
            {
                if (lastRegionSize != rectSurface.Size)
                {
                    lastRegionSize = rectSurface.Size;
                    Region?.Dispose();
                    Region = new Region(pathSurface);
                }

                Color fill = isPressed
                    ? Color.FromArgb(46, 16, 20)
                    : (isHovered ? Color.FromArgb(32, 13, 16) : Color.FromArgb(20, 9, 11));
                using (var fillBrush = new SolidBrush(fill))
                    g.FillPath(fillBrush, pathSurface);
            }

            Rectangle borderRect = new Rectangle(border, border, Math.Max(4, Width - 2 * border), Math.Max(4, Height - 2 * border));
            Color baseBorder = Color.FromArgb(220, 42, 42);
            Color topBorder = Color.FromArgb(250, 92, 92);

            using (var bgPath = CreateRoundedPath(borderRect, radius))
            using (var bgBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new PointF(0, borderRect.Top),
                new PointF(0, borderRect.Bottom),
                Color.FromArgb(44, baseBorder),
                Color.FromArgb(0, baseBorder)))
            {
                bgBrush.InterpolationColors = new System.Drawing.Drawing2D.ColorBlend
                {
                    Colors = new[] { Color.FromArgb(44, baseBorder), Color.FromArgb(0, baseBorder), Color.FromArgb(0, baseBorder) },
                    Positions = new[] { 0f, 0.28f, 1f }
                };
                g.FillPath(bgBrush, bgPath);

                using var borderBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new PointF(0, borderRect.Top),
                    new PointF(0, borderRect.Bottom),
                    topBorder,
                    baseBorder);
                using var borderPen = new Pen(borderBrush, border) { Alignment = System.Drawing.Drawing2D.PenAlignment.Outset };
                g.DrawPath(borderPen, bgPath);
            }

            if (zalgoFont == null || cachedFontHeight != Height)
            {
                zalgoFont?.Dispose();
                cachedFontHeight = Height;
                float fontSize = Math.Max(8.5f, Math.Min(11.5f, Height * 0.135f));
                zalgoFont = new Font("Consolas", fontSize, FontStyle.Bold);
            }

            Color textColor = isHovered ? Color.FromArgb(255, 96, 96) : Color.FromArgb(245, 70, 70);
            int halfH = Height / 2;
            Rectangle topRect = new Rectangle(4, 4, Width - 8, halfH - 2);
            Rectangle botRect = new Rectangle(4, halfH - 4, Width - 8, Height - halfH);
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoClipping;

            TextRenderer.DrawText(g, currentLine1, zalgoFont, topRect, textColor, flags);
            TextRenderer.DrawText(g, currentLine2, zalgoFont, botRect, textColor, flags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animTimer.Stop();
                animTimer.Dispose();
                zalgoFont?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class JumpscareOverlayControl : Control
    {
        private int frame;
        private int jitterX;
        private int jitterY;
        private readonly Pen scanPen = new Pen(Color.FromArgb(35, 220, 35, 35), 1f);
        private Font? cachedNoFont;
        private Font? cachedMoreFont;
        private Size cachedFontSize;

        public JumpscareOverlayControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
        }

        public void Reset()
        {
            frame = 0;
            jitterX = 0;
            jitterY = 0;
            Invalidate();
        }

        public void NextFrame(int step, Random rng)
        {
            frame = step;
            jitterX = rng.Next(-14, 15);
            jitterY = rng.Next(-12, 13);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Steady dark background (no high-frequency strobe flashing for photosensitivity safety)
            g.Clear(Color.FromArgb(14, 6, 8));

            // Subtle static scanlines
            for (int y = (frame * 7) % 12; y < Height; y += 12)
                g.DrawLine(scanPen, 0, y, Width, y);

            if (cachedFontSize != Size || cachedNoFont == null || cachedMoreFont == null)
            {
                cachedNoFont?.Dispose();
                cachedMoreFont?.Dispose();
                cachedFontSize = Size;
                float noSize = Math.Max(52f, Math.Min(Width * 0.30f, Height * 0.36f));
                float moreSize = Math.Max(42f, Math.Min(Width * 0.23f, Height * 0.25f));
                cachedNoFont = new Font("Impact", noSize, FontStyle.Bold, GraphicsUnit.Pixel);
                cachedMoreFont = new Font("Impact", moreSize, FontStyle.Bold, GraphicsUnit.Pixel);
            }

            bool showMore = frame >= 16;
            int exclamations = !showMore ? 0 : (frame < 32 ? 1 : 1 + (frame - 32) / 2);
            string text = showMore
                ? "NO\nMORE" + new string('!', exclamations)
                : "NO";
            Font font = showMore ? cachedMoreFont : cachedNoFont;
            var rect = new Rectangle(jitterX, jitterY, Width, Height);
            TextRenderer.DrawText(
                g,
                text,
                font,
                rect,
                Color.FromArgb(245, 42, 42),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoClipping);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                scanPen.Dispose();
                cachedNoFont?.Dispose();
                cachedMoreFont?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}