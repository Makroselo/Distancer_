namespace Distancer_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblF7Title;
        private Label lblF8Title;
        private Label lblDistanceTitle;
        private Label lblF7Status;
        private Label lblF8Status;

        private TextBox txtF7;
        private TextBox txtF8;
        private TextBox txtDistance;
        private Label label1;

        private Elegant.RButton rButton1;
        private Elegant.RButton btnHelp;
        private Elegant.RButton btnSettings;
        private Elegant.RButton btnSteam;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblF7Title = new System.Windows.Forms.Label();
            this.lblF8Title = new System.Windows.Forms.Label();
            this.lblDistanceTitle = new System.Windows.Forms.Label();
            this.lblF7Status = new System.Windows.Forms.Label();
            this.lblF8Status = new System.Windows.Forms.Label();
            this.txtF7 = new System.Windows.Forms.TextBox();
            this.txtF8 = new System.Windows.Forms.TextBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rButton2 = new Elegant.RButton();
            this.rButton1 = new Elegant.RButton();
            this.btnHelp = new Elegant.RButton();
            this.btnSettings = new Elegant.RButton();
            this.btnSteam = new Elegant.RButton();
            this.SuspendLayout();
            // 
            // lblF7Title
            // 
            this.lblF7Title.AutoSize = true;
            this.lblF7Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblF7Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.lblF7Title.Location = new System.Drawing.Point(27, 81);
            this.lblF7Title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblF7Title.Name = "lblF7Title";
            this.lblF7Title.Size = new System.Drawing.Size(219, 25);
            this.lblF7Title.TabIndex = 2;
            this.lblF7Title.Text = "F7 - Mortar Coordinates";
            // 
            // lblF8Title
            // 
            this.lblF8Title.AutoSize = true;
            this.lblF8Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblF8Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.lblF8Title.Location = new System.Drawing.Point(27, 161);
            this.lblF8Title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblF8Title.Name = "lblF8Title";
            this.lblF8Title.Size = new System.Drawing.Size(212, 25);
            this.lblF8Title.TabIndex = 5;
            this.lblF8Title.Text = "F8 - Target Coordinates";
            // 
            // lblDistanceTitle
            // 
            this.lblDistanceTitle.AutoSize = true;
            this.lblDistanceTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDistanceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.lblDistanceTitle.Location = new System.Drawing.Point(27, 241);
            this.lblDistanceTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDistanceTitle.Name = "lblDistanceTitle";
            this.lblDistanceTitle.Size = new System.Drawing.Size(181, 25);
            this.lblDistanceTitle.TabIndex = 8;
            this.lblDistanceTitle.Text = "Calculated Distance";
            // 
            // lblF7Status
            // 
            this.lblF7Status.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblF7Status.ForeColor = System.Drawing.Color.Gray;
            this.lblF7Status.Location = new System.Drawing.Point(265, 81);
            this.lblF7Status.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblF7Status.Name = "lblF7Status";
            this.lblF7Status.Size = new System.Drawing.Size(150, 27);
            this.lblF7Status.TabIndex = 3;
            this.lblF7Status.Text = "Waiting";
            this.lblF7Status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblF8Status
            // 
            this.lblF8Status.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblF8Status.ForeColor = System.Drawing.Color.Gray;
            this.lblF8Status.Location = new System.Drawing.Point(265, 159);
            this.lblF8Status.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblF8Status.Name = "lblF8Status";
            this.lblF8Status.Size = new System.Drawing.Size(150, 27);
            this.lblF8Status.TabIndex = 6;
            this.lblF8Status.Text = "Waiting";
            this.lblF8Status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtF7
            // 
            this.txtF7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(49)))));
            this.txtF7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtF7.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtF7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.txtF7.Location = new System.Drawing.Point(27, 110);
            this.txtF7.Margin = new System.Windows.Forms.Padding(4);
            this.txtF7.Name = "txtF7";
            this.txtF7.ReadOnly = true;
            this.txtF7.Size = new System.Drawing.Size(385, 30);
            this.txtF7.TabIndex = 4;
            this.txtF7.TextChanged += new System.EventHandler(this.TxtChanged);
            // 
            // txtF8
            // 
            this.txtF8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(49)))));
            this.txtF8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtF8.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtF8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.txtF8.Location = new System.Drawing.Point(27, 190);
            this.txtF8.Margin = new System.Windows.Forms.Padding(4);
            this.txtF8.Name = "txtF8";
            this.txtF8.ReadOnly = true;
            this.txtF8.Size = new System.Drawing.Size(385, 30);
            this.txtF8.TabIndex = 7;
            this.txtF8.TextChanged += new System.EventHandler(this.TxtChanged);
            // 
            // txtDistance
            // 
            this.txtDistance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(49)))));
            this.txtDistance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDistance.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtDistance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.txtDistance.Location = new System.Drawing.Point(27, 270);
            this.txtDistance.Margin = new System.Windows.Forms.Padding(4);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.ReadOnly = true;
            this.txtDistance.Size = new System.Drawing.Size(385, 30);
            this.txtDistance.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.label1.Location = new System.Drawing.Point(27, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "F6 - AutoClicker";
            // 
            // rButton2
            // 
            this.rButton2.Activated = false;
            this.rButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.rButton2.BorderColor = System.Drawing.Color.LightGreen;
            this.rButton2.Borderless = false;
            this.rButton2.BorderRadius = 6;
            this.rButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rButton2.DarkMode = true;
            this.rButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rButton2.FlatTheme = false;
            this.rButton2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rButton2.ForeColor = System.Drawing.Color.White;
            this.rButton2.Location = new System.Drawing.Point(287, 24);
            this.rButton2.Margin = new System.Windows.Forms.Padding(4);
            this.rButton2.Name = "rButton2";
            this.rButton2.Secondary = false;
            this.rButton2.Size = new System.Drawing.Size(125, 34);
            this.rButton2.TabIndex = 1;
            this.rButton2.Text = "● Inactive";
            this.rButton2.UseMnemonic = false;
            this.rButton2.UseVisualStyleBackColor = false;
            this.rButton2.Click += new System.EventHandler(this.rButton2_Click);
            // 
            // rButton1
            // 
            this.rButton1.Activated = false;
            this.rButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.rButton1.BorderColor = System.Drawing.Color.LightGreen;
            this.rButton1.Borderless = false;
            this.rButton1.BorderRadius = 6;
            this.rButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rButton1.DarkMode = true;
            this.rButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rButton1.FlatTheme = false;
            this.rButton1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rButton1.ForeColor = System.Drawing.Color.White;
            this.rButton1.Location = new System.Drawing.Point(287, 311);
            this.rButton1.Margin = new System.Windows.Forms.Padding(4);
            this.rButton1.Name = "rButton1";
            this.rButton1.Secondary = false;
            this.rButton1.Size = new System.Drawing.Size(125, 34);
            this.rButton1.TabIndex = 1;
            this.rButton1.Text = "● Inactive";
            this.rButton1.UseMnemonic = false;
            this.rButton1.UseVisualStyleBackColor = false;
            this.rButton1.Click += new System.EventHandler(this.rButton1_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Activated = false;
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnHelp.BorderColor = System.Drawing.Color.Gray;
            this.btnHelp.Borderless = false;
            this.btnHelp.BorderRadius = 6;
            this.btnHelp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelp.DarkMode = true;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.FlatTheme = false;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(27, 311);
            this.btnHelp.Margin = new System.Windows.Forms.Padding(4);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Secondary = false;
            this.btnHelp.Size = new System.Drawing.Size(34, 34);
            this.btnHelp.TabIndex = 10;
            this.btnHelp.Text = "?";
            this.btnHelp.UseMnemonic = false;
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Activated = false;
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnSettings.BorderColor = System.Drawing.Color.Gray;
            this.btnSettings.Borderless = false;
            this.btnSettings.BorderRadius = 6;
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.DarkMode = true;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.FlatTheme = false;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI Symbol", 10F);
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(67, 311);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(4);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Secondary = false;
            this.btnSettings.Size = new System.Drawing.Size(34, 34);
            this.btnSettings.TabIndex = 11;
            this.btnSettings.Text = "⚙";
            this.btnSettings.UseMnemonic = false;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnSteam
            // 
            this.btnSteam.Activated = false;
            this.btnSteam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btnSteam.BorderColor = System.Drawing.Color.Gray;
            this.btnSteam.Borderless = false;
            this.btnSteam.BorderRadius = 6;
            this.btnSteam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSteam.DarkMode = true;
            this.btnSteam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSteam.FlatTheme = false;
            this.btnSteam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSteam.ForeColor = System.Drawing.Color.White;
            this.btnSteam.Location = new System.Drawing.Point(107, 311);
            this.btnSteam.Margin = new System.Windows.Forms.Padding(4);
            this.btnSteam.Name = "btnSteam";
            this.btnSteam.Secondary = false;
            this.btnSteam.Size = new System.Drawing.Size(34, 34);
            this.btnSteam.TabIndex = 12;
            this.btnSteam.Text = "";
            this.btnSteam.UseMnemonic = false;
            this.btnSteam.UseVisualStyleBackColor = false;
            this.btnSteam.Click += new System.EventHandler(this.btnSteam_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(442, 367);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rButton2);
            this.Controls.Add(this.rButton1);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnSteam);
            this.Controls.Add(this.lblF7Title);
            this.Controls.Add(this.lblF7Status);
            this.Controls.Add(this.txtF7);
            this.Controls.Add(this.lblF8Title);
            this.Controls.Add(this.lblF8Status);
            this.Controls.Add(this.txtF8);
            this.Controls.Add(this.lblDistanceTitle);
            this.Controls.Add(this.txtDistance);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Distancer+";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Elegant.RButton rButton2;
    }
}