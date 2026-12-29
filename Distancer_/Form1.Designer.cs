namespace Distancer_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Top navigation tabs
        private Elegant.RButton btnTabMain;
        private Elegant.RButton btnTabSettings;
        private Elegant.RButton btnTabHelp;

        // Content panels (shared fixed bounds)
        private Panel pnlMain;
        private Panel pnlSettings;
        private Panel pnlHelp;

        // Main panel controls
        private Label label1;
        private Elegant.RButton rButton2;
        private Label lblF7Title;
        private Label lblF8Title;
        private Label lblDistanceTitle;
        private Label lblF7Status;
        private Label lblF8Status;
        private TextBox txtF7;
        private TextBox txtF8;
        private TextBox txtDistance;
        private Elegant.RButton rButton1;

        // Settings panel controls
        private Label lblHideWhenStart;
        private Elegant.RButton btnHideWhenStart;
        private Label lblAutoUpdate;
        private Elegant.RButton btnAutoUpdate;
        private Label lblCps;
        private Elegant.RButton btnPsstCps;
        private Elegant.RButton btnMoreCps;
        private Elegant.ModernSlider sliderCps;
        private Label lblCpsValue;
        private Label lblTheme;
        private Elegant.RButton btnThemeDark;
        private Elegant.RButton btnThemeLight;
        private Label lblLanguage;
        private Elegant.RButton btnLangEn;
        private Elegant.RButton btnLangTr;
        private Elegant.RButton btnLangDe;
        private Elegant.RButton btnCopySteam;
        private Label lblSteamInfo;

        // Help panel controls
        private TextBox txtHelpBody;

        // Bottom persistent bar
        private Elegant.RButton btnOpenFolder;
        private Elegant.RButton btnSteam;
        private Elegant.RButton btnRecommendedSetup;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnTabMain = new Elegant.RButton();
            this.btnTabSettings = new Elegant.RButton();
            this.btnTabHelp = new Elegant.RButton();

            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.pnlHelp = new System.Windows.Forms.Panel();

            this.label1 = new System.Windows.Forms.Label();
            this.rButton2 = new Elegant.RButton();
            this.lblF7Title = new System.Windows.Forms.Label();
            this.lblF8Title = new System.Windows.Forms.Label();
            this.lblDistanceTitle = new System.Windows.Forms.Label();
            this.lblF7Status = new System.Windows.Forms.Label();
            this.lblF8Status = new System.Windows.Forms.Label();
            this.txtF7 = new System.Windows.Forms.TextBox();
            this.txtF8 = new System.Windows.Forms.TextBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.rButton1 = new Elegant.RButton();

            this.lblHideWhenStart = new System.Windows.Forms.Label();
            this.btnHideWhenStart = new Elegant.RButton();
            this.lblAutoUpdate = new System.Windows.Forms.Label();
            this.btnAutoUpdate = new Elegant.RButton();
            this.lblCps = new System.Windows.Forms.Label();
            this.btnPsstCps = new Elegant.RButton();
            this.btnMoreCps = new Elegant.RButton();
            this.sliderCps = new Elegant.ModernSlider();
            this.lblCpsValue = new System.Windows.Forms.Label();
            this.lblTheme = new System.Windows.Forms.Label();
            this.btnThemeDark = new Elegant.RButton();
            this.btnThemeLight = new Elegant.RButton();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.btnLangEn = new Elegant.RButton();
            this.btnLangTr = new Elegant.RButton();
            this.btnLangDe = new Elegant.RButton();
            this.btnCopySteam = new Elegant.RButton();
            this.lblSteamInfo = new System.Windows.Forms.Label();

            this.txtHelpBody = new System.Windows.Forms.TextBox();

            this.btnOpenFolder = new Elegant.RButton();
            this.btnSteam = new Elegant.RButton();
            this.btnRecommendedSetup = new Elegant.RButton();

            this.pnlMain.SuspendLayout();
            this.pnlSettings.SuspendLayout();
            this.pnlHelp.SuspendLayout();
            this.SuspendLayout();

            //
            // Top Navigation Tabs
            //
            this.btnTabMain.Activated = true;
            this.btnTabMain.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnTabMain.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.btnTabMain.BorderRadius = 6;
            this.btnTabMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabMain.DarkMode = true;
            this.btnTabMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabMain.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabMain.ForeColor = System.Drawing.Color.White;
            this.btnTabMain.Location = new System.Drawing.Point(27, 14);
            this.btnTabMain.Name = "btnTabMain";
            this.btnTabMain.Size = new System.Drawing.Size(124, 34);
            this.btnTabMain.TabIndex = 0;
            this.btnTabMain.Text = "Lobby";
            this.btnTabMain.UseMnemonic = false;
            this.btnTabMain.UseVisualStyleBackColor = false;
            this.btnTabMain.Click += new System.EventHandler(this.btnTabMain_Click);

            this.btnTabSettings.Activated = false;
            this.btnTabSettings.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnTabSettings.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.btnTabSettings.BorderRadius = 6;
            this.btnTabSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabSettings.DarkMode = true;
            this.btnTabSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabSettings.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabSettings.ForeColor = System.Drawing.Color.Gray;
            this.btnTabSettings.Location = new System.Drawing.Point(159, 14);
            this.btnTabSettings.Name = "btnTabSettings";
            this.btnTabSettings.Size = new System.Drawing.Size(124, 34);
            this.btnTabSettings.TabIndex = 1;
            this.btnTabSettings.Text = "Settings";
            this.btnTabSettings.UseMnemonic = false;
            this.btnTabSettings.UseVisualStyleBackColor = false;
            this.btnTabSettings.Click += new System.EventHandler(this.btnTabSettings_Click);

            this.btnTabHelp.Activated = false;
            this.btnTabHelp.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnTabHelp.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.btnTabHelp.BorderRadius = 6;
            this.btnTabHelp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabHelp.DarkMode = true;
            this.btnTabHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabHelp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTabHelp.ForeColor = System.Drawing.Color.Gray;
            this.btnTabHelp.Location = new System.Drawing.Point(291, 14);
            this.btnTabHelp.Name = "btnTabHelp";
            this.btnTabHelp.Size = new System.Drawing.Size(124, 34);
            this.btnTabHelp.TabIndex = 2;
            this.btnTabHelp.Text = "Help";
            this.btnTabHelp.UseMnemonic = false;
            this.btnTabHelp.UseVisualStyleBackColor = false;
            this.btnTabHelp.Click += new System.EventHandler(this.btnTabHelp_Click);

            //
            // pnlMain
            //
            this.pnlMain.Location = new System.Drawing.Point(0, 56);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(442, 318);
            this.pnlMain.TabIndex = 3;

            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.label1.Location = new System.Drawing.Point(27, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "F6 - AutoClicker";

            this.rButton2.Activated = false;
            this.rButton2.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.rButton2.BorderColor = System.Drawing.Color.LightGreen;
            this.rButton2.BorderRadius = 6;
            this.rButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rButton2.DarkMode = true;
            this.rButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rButton2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rButton2.ForeColor = System.Drawing.Color.White;
            this.rButton2.Location = new System.Drawing.Point(287, 10);
            this.rButton2.Name = "rButton2";
            this.rButton2.Size = new System.Drawing.Size(128, 34);
            this.rButton2.TabIndex = 1;
            this.rButton2.Text = "Inactive";
            this.rButton2.UseMnemonic = false;
            this.rButton2.UseVisualStyleBackColor = false;
            this.rButton2.Click += new System.EventHandler(this.rButton2_Click);

            this.lblF7Title.AutoSize = true;
            this.lblF7Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblF7Title.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.lblF7Title.Location = new System.Drawing.Point(27, 66);
            this.lblF7Title.Name = "lblF7Title";
            this.lblF7Title.Size = new System.Drawing.Size(219, 25);
            this.lblF7Title.TabIndex = 2;
            this.lblF7Title.Text = "F7 - Mortar Coordinates";

            this.lblF7Status.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblF7Status.ForeColor = System.Drawing.Color.Gray;
            this.lblF7Status.Location = new System.Drawing.Point(265, 66);
            this.lblF7Status.Name = "lblF7Status";
            this.lblF7Status.Size = new System.Drawing.Size(150, 27);
            this.lblF7Status.TabIndex = 3;
            this.lblF7Status.Text = "Waiting";
            this.lblF7Status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtF7.BackColor = System.Drawing.Color.FromArgb(42, 42, 49);
            this.txtF7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtF7.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtF7.ForeColor = System.Drawing.Color.FromArgb(220, 220, 230);
            this.txtF7.Location = new System.Drawing.Point(27, 95);
            this.txtF7.Name = "txtF7";
            this.txtF7.ReadOnly = true;
            this.txtF7.Size = new System.Drawing.Size(388, 30);
            this.txtF7.TabIndex = 4;
            this.txtF7.TextChanged += new System.EventHandler(this.TxtChanged);

            this.lblF8Title.AutoSize = true;
            this.lblF8Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblF8Title.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.lblF8Title.Location = new System.Drawing.Point(27, 140);
            this.lblF8Title.Name = "lblF8Title";
            this.lblF8Title.Size = new System.Drawing.Size(212, 25);
            this.lblF8Title.TabIndex = 5;
            this.lblF8Title.Text = "F8 - Target Coordinates";

            this.lblF8Status.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblF8Status.ForeColor = System.Drawing.Color.Gray;
            this.lblF8Status.Location = new System.Drawing.Point(265, 138);
            this.lblF8Status.Name = "lblF8Status";
            this.lblF8Status.Size = new System.Drawing.Size(150, 27);
            this.lblF8Status.TabIndex = 6;
            this.lblF8Status.Text = "Waiting";
            this.lblF8Status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtF8.BackColor = System.Drawing.Color.FromArgb(42, 42, 49);
            this.txtF8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtF8.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtF8.ForeColor = System.Drawing.Color.FromArgb(220, 220, 230);
            this.txtF8.Location = new System.Drawing.Point(27, 169);
            this.txtF8.Name = "txtF8";
            this.txtF8.ReadOnly = true;
            this.txtF8.Size = new System.Drawing.Size(388, 30);
            this.txtF8.TabIndex = 7;
            this.txtF8.TextChanged += new System.EventHandler(this.TxtChanged);

            this.lblDistanceTitle.AutoSize = true;
            this.lblDistanceTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDistanceTitle.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
            this.lblDistanceTitle.Location = new System.Drawing.Point(27, 214);
            this.lblDistanceTitle.Name = "lblDistanceTitle";
            this.lblDistanceTitle.Size = new System.Drawing.Size(181, 25);
            this.lblDistanceTitle.TabIndex = 8;
            this.lblDistanceTitle.Text = "Calculated Distance";

            this.txtDistance.BackColor = System.Drawing.Color.FromArgb(42, 42, 49);
            this.txtDistance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDistance.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtDistance.ForeColor = System.Drawing.Color.FromArgb(220, 220, 230);
            this.txtDistance.Location = new System.Drawing.Point(27, 243);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.ReadOnly = true;
            this.txtDistance.Size = new System.Drawing.Size(388, 30);
            this.txtDistance.TabIndex = 9;

            this.rButton1.Activated = false;
            this.rButton1.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.rButton1.BorderColor = System.Drawing.Color.LightGreen;
            this.rButton1.BorderRadius = 6;
            this.rButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rButton1.DarkMode = true;
            this.rButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rButton1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rButton1.ForeColor = System.Drawing.Color.White;
            this.rButton1.Location = new System.Drawing.Point(287, 282);
            this.rButton1.Name = "rButton1";
            this.rButton1.Size = new System.Drawing.Size(128, 34);
            this.rButton1.TabIndex = 10;
            this.rButton1.Text = "Inactive";
            this.rButton1.UseMnemonic = false;
            this.rButton1.UseVisualStyleBackColor = false;
            this.rButton1.Click += new System.EventHandler(this.rButton1_Click);

            this.pnlMain.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.label1,
                this.rButton2,
                this.lblF7Title,
                this.lblF7Status,
                this.txtF7,
                this.lblF8Title,
                this.lblF8Status,
                this.txtF8,
                this.lblDistanceTitle,
                this.txtDistance,
                this.rButton1
            });

            //
            // pnlSettings
            //
            this.pnlSettings.Location = new System.Drawing.Point(0, 56);
            this.pnlSettings.Name = "pnlSettings";
            this.pnlSettings.Size = new System.Drawing.Size(442, 328);
            this.pnlSettings.TabIndex = 4;
            this.pnlSettings.Visible = false;

            this.lblCps.AutoSize = true;
            this.lblCps.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCps.Location = new System.Drawing.Point(27, 8);
            this.lblCps.Name = "lblCps";
            this.lblCps.Text = "AutoClicker";

            this.btnPsstCps.Activated = false;
            this.btnPsstCps.BorderRadius = 5;
            this.btnPsstCps.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPsstCps.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPsstCps.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Italic);
            this.btnPsstCps.Location = new System.Drawing.Point(277, 4);
            this.btnPsstCps.Name = "btnPsstCps";
            this.btnPsstCps.Size = new System.Drawing.Size(54, 24);
            this.btnPsstCps.Text = "psst";
            this.btnPsstCps.UseMnemonic = false;
            this.btnPsstCps.UseVisualStyleBackColor = false;
            this.btnPsstCps.Visible = false;
            this.btnPsstCps.Click += new System.EventHandler(this.btnPsstCps_Click);

            this.btnMoreCps.Activated = false;
            this.btnMoreCps.BorderRadius = 5;
            this.btnMoreCps.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoreCps.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoreCps.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnMoreCps.Location = new System.Drawing.Point(337, 4);
            this.btnMoreCps.Name = "btnMoreCps";
            this.btnMoreCps.Size = new System.Drawing.Size(78, 24);
            this.btnMoreCps.Text = "More?";
            this.btnMoreCps.UseMnemonic = false;
            this.btnMoreCps.UseVisualStyleBackColor = false;
            this.btnMoreCps.Visible = false;
            this.btnMoreCps.Click += new System.EventHandler(this.btnMoreCps_Click);

            this.sliderCps.Location = new System.Drawing.Point(27, 30);
            this.sliderCps.Name = "sliderCps";
            this.sliderCps.Size = new System.Drawing.Size(306, 28);
            this.sliderCps.Min = 5;
            this.sliderCps.Max = 50;
            this.sliderCps.Step = 5;
            this.sliderCps.DefaultMark = 20;
            this.sliderCps.WarningThreshold = 30;
            this.sliderCps.DangerThreshold = 45;
            this.sliderCps.VoidThreshold = 80;
            this.sliderCps.Value = 20;
            this.sliderCps.ValueChanged += new System.EventHandler(this.sliderCps_ValueChanged);

            this.lblCpsValue.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCpsValue.Location = new System.Drawing.Point(337, 32);
            this.lblCpsValue.Name = "lblCpsValue";
            this.lblCpsValue.Size = new System.Drawing.Size(78, 24);
            this.lblCpsValue.Text = "20 CPS";
            this.lblCpsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblHideWhenStart.AutoSize = true;
            this.lblHideWhenStart.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHideWhenStart.Location = new System.Drawing.Point(27, 72);
            this.lblHideWhenStart.Name = "lblHideWhenStart";

            this.btnHideWhenStart.BorderRadius = 6;
            this.btnHideWhenStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHideWhenStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHideWhenStart.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHideWhenStart.Location = new System.Drawing.Point(299, 65);
            this.btnHideWhenStart.Name = "btnHideWhenStart";
            this.btnHideWhenStart.Size = new System.Drawing.Size(116, 36);
            this.btnHideWhenStart.UseMnemonic = false;
            this.btnHideWhenStart.UseVisualStyleBackColor = false;
            this.btnHideWhenStart.Click += new System.EventHandler(this.btnHideWhenStart_Click);

            this.lblAutoUpdate.AutoSize = true;
            this.lblAutoUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoUpdate.Location = new System.Drawing.Point(27, 116);
            this.lblAutoUpdate.Name = "lblAutoUpdate";

            this.btnAutoUpdate.BorderRadius = 6;
            this.btnAutoUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutoUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutoUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAutoUpdate.Location = new System.Drawing.Point(299, 109);
            this.btnAutoUpdate.Name = "btnAutoUpdate";
            this.btnAutoUpdate.Size = new System.Drawing.Size(116, 36);
            this.btnAutoUpdate.UseMnemonic = false;
            this.btnAutoUpdate.UseVisualStyleBackColor = false;
            this.btnAutoUpdate.Click += new System.EventHandler(this.btnAutoUpdate_Click);

            this.lblTheme.AutoSize = true;
            this.lblTheme.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTheme.Location = new System.Drawing.Point(27, 160);
            this.lblTheme.Name = "lblTheme";

            this.btnThemeDark.BorderRadius = 6;
            this.btnThemeDark.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemeDark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemeDark.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnThemeDark.Location = new System.Drawing.Point(215, 153);
            this.btnThemeDark.Name = "btnThemeDark";
            this.btnThemeDark.Size = new System.Drawing.Size(96, 36);
            this.btnThemeDark.UseMnemonic = false;
            this.btnThemeDark.UseVisualStyleBackColor = false;
            this.btnThemeDark.Click += new System.EventHandler(this.btnThemeDark_Click);

            this.btnThemeLight.BorderRadius = 6;
            this.btnThemeLight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemeLight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemeLight.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnThemeLight.Location = new System.Drawing.Point(319, 153);
            this.btnThemeLight.Name = "btnThemeLight";
            this.btnThemeLight.Size = new System.Drawing.Size(96, 36);
            this.btnThemeLight.UseMnemonic = false;
            this.btnThemeLight.UseVisualStyleBackColor = false;
            this.btnThemeLight.Click += new System.EventHandler(this.btnThemeLight_Click);

            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLanguage.Location = new System.Drawing.Point(27, 202);
            this.lblLanguage.Name = "lblLanguage";

            this.btnLangEn.BorderRadius = 6;
            this.btnLangEn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLangEn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLangEn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLangEn.Location = new System.Drawing.Point(27, 228);
            this.btnLangEn.Name = "btnLangEn";
            this.btnLangEn.Size = new System.Drawing.Size(124, 36);
            this.btnLangEn.Text = "English";
            this.btnLangEn.UseMnemonic = false;
            this.btnLangEn.UseVisualStyleBackColor = false;
            this.btnLangEn.Click += new System.EventHandler(this.btnLangEn_Click);

            this.btnLangTr.BorderRadius = 6;
            this.btnLangTr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLangTr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLangTr.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLangTr.Location = new System.Drawing.Point(159, 228);
            this.btnLangTr.Name = "btnLangTr";
            this.btnLangTr.Size = new System.Drawing.Size(124, 36);
            this.btnLangTr.Text = "Türkçe";
            this.btnLangTr.UseMnemonic = false;
            this.btnLangTr.UseVisualStyleBackColor = false;
            this.btnLangTr.Click += new System.EventHandler(this.btnLangTr_Click);

            this.btnLangDe.BorderRadius = 6;
            this.btnLangDe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLangDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLangDe.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLangDe.Location = new System.Drawing.Point(291, 228);
            this.btnLangDe.Name = "btnLangDe";
            this.btnLangDe.Size = new System.Drawing.Size(124, 36);
            this.btnLangDe.Text = "Deutsch";
            this.btnLangDe.UseMnemonic = false;
            this.btnLangDe.UseVisualStyleBackColor = false;
            this.btnLangDe.Click += new System.EventHandler(this.btnLangDe_Click);

            this.btnCopySteam.BorderRadius = 6;
            this.btnCopySteam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopySteam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopySteam.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCopySteam.Location = new System.Drawing.Point(27, 274);
            this.btnCopySteam.Name = "btnCopySteam";
            this.btnCopySteam.Size = new System.Drawing.Size(388, 30);
            this.btnCopySteam.UseMnemonic = false;
            this.btnCopySteam.UseVisualStyleBackColor = false;
            this.btnCopySteam.Click += new System.EventHandler(this.btnCopySteam_Click);

            this.lblSteamInfo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSteamInfo.Location = new System.Drawing.Point(27, 306);
            this.lblSteamInfo.Name = "lblSteamInfo";
            this.lblSteamInfo.Size = new System.Drawing.Size(388, 18);

            this.pnlSettings.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblCps,
                this.btnPsstCps,
                this.btnMoreCps,
                this.sliderCps,
                this.lblCpsValue,
                this.lblHideWhenStart,
                this.btnHideWhenStart,
                this.lblAutoUpdate,
                this.btnAutoUpdate,
                this.lblTheme,
                this.btnThemeDark,
                this.btnThemeLight,
                this.lblLanguage,
                this.btnLangEn,
                this.btnLangTr,
                this.btnLangDe,
                this.btnCopySteam,
                this.lblSteamInfo
            });

            //
            // pnlHelp
            //
            this.pnlHelp.Location = new System.Drawing.Point(0, 56);
            this.pnlHelp.Name = "pnlHelp";
            this.pnlHelp.Size = new System.Drawing.Size(442, 318);
            this.pnlHelp.TabIndex = 5;
            this.pnlHelp.Visible = false;

            this.txtHelpBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHelpBody.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHelpBody.Location = new System.Drawing.Point(27, 10);
            this.txtHelpBody.Multiline = true;
            this.txtHelpBody.Name = "txtHelpBody";
            this.txtHelpBody.ReadOnly = true;
            this.txtHelpBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHelpBody.Size = new System.Drawing.Size(388, 300);
            this.txtHelpBody.TabStop = false;

            this.pnlHelp.Controls.Add(this.txtHelpBody);

            //
            // Bottom Persistent Bar
            //
            this.btnOpenFolder.Activated = false;
            this.btnOpenFolder.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnOpenFolder.BorderColor = System.Drawing.Color.Gray;
            this.btnOpenFolder.BorderRadius = 6;
            this.btnOpenFolder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenFolder.DarkMode = true;
            this.btnOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenFolder.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOpenFolder.Location = new System.Drawing.Point(27, 388);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(34, 34);
            this.btnOpenFolder.TabIndex = 6;
            this.btnOpenFolder.Text = "";
            this.btnOpenFolder.UseMnemonic = false;
            this.btnOpenFolder.UseVisualStyleBackColor = false;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);

            this.btnSteam.Activated = false;
            this.btnSteam.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnSteam.BorderColor = System.Drawing.Color.Gray;
            this.btnSteam.BorderRadius = 6;
            this.btnSteam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSteam.DarkMode = true;
            this.btnSteam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSteam.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSteam.Location = new System.Drawing.Point(69, 388);
            this.btnSteam.Name = "btnSteam";
            this.btnSteam.Size = new System.Drawing.Size(34, 34);
            this.btnSteam.TabIndex = 7;
            this.btnSteam.Text = "";
            this.btnSteam.UseMnemonic = false;
            this.btnSteam.UseVisualStyleBackColor = false;
            this.btnSteam.Click += new System.EventHandler(this.btnSteam_Click);

            this.btnRecommendedSetup.Activated = true;
            this.btnRecommendedSetup.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.btnRecommendedSetup.BorderColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.btnRecommendedSetup.BorderRadius = 6;
            this.btnRecommendedSetup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecommendedSetup.DarkMode = true;
            this.btnRecommendedSetup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecommendedSetup.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRecommendedSetup.ForeColor = System.Drawing.Color.White;
            this.btnRecommendedSetup.Location = new System.Drawing.Point(111, 388);
            this.btnRecommendedSetup.Name = "btnRecommendedSetup";
            this.btnRecommendedSetup.Size = new System.Drawing.Size(304, 34);
            this.btnRecommendedSetup.TabIndex = 8;
            this.btnRecommendedSetup.Text = "Run recommended setup";
            this.btnRecommendedSetup.UseMnemonic = false;
            this.btnRecommendedSetup.UseVisualStyleBackColor = false;
            this.btnRecommendedSetup.Click += new System.EventHandler(this.btnRecommendedSetup_Click);

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.ClientSize = new System.Drawing.Size(442, 436);
            this.Controls.Add(this.btnTabMain);
            this.Controls.Add(this.btnTabSettings);
            this.Controls.Add(this.btnTabHelp);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSettings);
            this.Controls.Add(this.pnlHelp);
            this.Controls.Add(this.btnOpenFolder);
            this.Controls.Add(this.btnSteam);
            this.Controls.Add(this.btnRecommendedSetup);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Distancer+";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlSettings.ResumeLayout(false);
            this.pnlSettings.PerformLayout();
            this.pnlHelp.ResumeLayout(false);
            this.pnlHelp.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
