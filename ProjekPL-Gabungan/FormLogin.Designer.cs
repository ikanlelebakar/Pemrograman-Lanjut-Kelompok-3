namespace ProjekPL_Gabungan
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlBrandingKiri = new System.Windows.Forms.Panel();
            this.lblFooterBranding = new System.Windows.Forms.Label();
            this.picIlustrasiLogin = new System.Windows.Forms.PictureBox();
            this.lblJudulBranding = new System.Windows.Forms.Label();
            this.lblJudulSignIn = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.pnlBrandingKiri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIlustrasiLogin)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBrandingKiri
            // 
            this.pnlBrandingKiri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.pnlBrandingKiri.Controls.Add(this.lblFooterBranding);
            this.pnlBrandingKiri.Controls.Add(this.picIlustrasiLogin);
            this.pnlBrandingKiri.Controls.Add(this.lblJudulBranding);
            this.pnlBrandingKiri.Location = new System.Drawing.Point(-2, -3);
            this.pnlBrandingKiri.Name = "pnlBrandingKiri";
            this.pnlBrandingKiri.Size = new System.Drawing.Size(624, 774);
            this.pnlBrandingKiri.TabIndex = 0;
            // 
            // lblFooterBranding
            // 
            this.lblFooterBranding.AutoSize = true;
            this.lblFooterBranding.Font = new System.Drawing.Font("Poppins", 8.830189F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooterBranding.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.lblFooterBranding.Location = new System.Drawing.Point(238, 739);
            this.lblFooterBranding.Name = "lblFooterBranding";
            this.lblFooterBranding.Size = new System.Drawing.Size(118, 23);
            this.lblFooterBranding.TabIndex = 2;
            this.lblFooterBranding.Text = "Kasir Cafe Habib";
            // 
            // picIlustrasiLogin
            // 
            this.picIlustrasiLogin.Image = global::ProjekPL_Gabungan.Properties.Resources.caffeku_login;
            this.picIlustrasiLogin.Location = new System.Drawing.Point(99, 225);
            this.picIlustrasiLogin.Name = "picIlustrasiLogin";
            this.picIlustrasiLogin.Size = new System.Drawing.Size(394, 254);
            this.picIlustrasiLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIlustrasiLogin.TabIndex = 1;
            this.picIlustrasiLogin.TabStop = false;
            // 
            // lblJudulBranding
            // 
            this.lblJudulBranding.AutoSize = true;
            this.lblJudulBranding.Font = new System.Drawing.Font("Poppins", 19.69811F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudulBranding.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.lblJudulBranding.Location = new System.Drawing.Point(31, 41);
            this.lblJudulBranding.Name = "lblJudulBranding";
            this.lblJudulBranding.Size = new System.Drawing.Size(227, 50);
            this.lblJudulBranding.TabIndex = 0;
            this.lblJudulBranding.Text = "Login Account";
            // 
            // lblJudulSignIn
            // 
            this.lblJudulSignIn.AutoSize = true;
            this.lblJudulSignIn.Font = new System.Drawing.Font("Poppins", 19.69811F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudulSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.lblJudulSignIn.Location = new System.Drawing.Point(728, 125);
            this.lblJudulSignIn.Name = "lblJudulSignIn";
            this.lblJudulSignIn.Size = new System.Drawing.Size(118, 50);
            this.lblJudulSignIn.TabIndex = 1;
            this.lblJudulSignIn.Text = "Sign In";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Poppins", 12.22642F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.lblUsername.Location = new System.Drawing.Point(731, 199);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(111, 31);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Poppins", 12.22642F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.lblPassword.Location = new System.Drawing.Point(731, 317);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(104, 31);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password:";
            // 
            // btnExit
            // 
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Poppins", 21.73585F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(1288, 25);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(47, 58);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "X";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Animated = true;
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(110)))), ((int)(((byte)(135)))));
            this.txtUsername.BorderRadius = 6;
            this.txtUsername.BorderThickness = 2;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.Transparent;
            this.txtUsername.Font = new System.Drawing.Font("Poppins", 10.86792F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.txtUsername.Location = new System.Drawing.Point(737, 247);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtUsername.PlaceholderText = "username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(326, 48);
            this.txtUsername.TabIndex = 8;
            // 
            // txtPassword
            // 
            this.txtPassword.Animated = true;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(110)))), ((int)(((byte)(135)))));
            this.txtPassword.BorderRadius = 6;
            this.txtPassword.BorderThickness = 2;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.Transparent;
            this.txtPassword.Font = new System.Drawing.Font("Poppins", 10.86792F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(15)))), ((int)(((byte)(24)))));
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.txtPassword.Location = new System.Drawing.Point(737, 367);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtPassword.PlaceholderText = "password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(326, 48);
            this.txtPassword.TabIndex = 9;
            // 
            // btnLogin
            // 
            this.btnLogin.Animated = true;
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.btnLogin.BorderRadius = 6;
            this.btnLogin.BorderThickness = 2;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.btnLogin.Font = new System.Drawing.Font("Poppins", 14.26415F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.btnLogin.Location = new System.Drawing.Point(737, 439);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(132, 44);
            this.btnLogin.TabIndex = 10;
            this.btnLogin.Text = "LOGIN";
            // 
            // FormLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblJudulSignIn);
            this.Controls.Add(this.pnlBrandingKiri);
            this.Font = new System.Drawing.Font("Poppins", 6.792453F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormLogin";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Halaman Login";
            this.pnlBrandingKiri.ResumeLayout(false);
            this.pnlBrandingKiri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIlustrasiLogin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBrandingKiri;
        private System.Windows.Forms.Label lblJudulBranding;
        private System.Windows.Forms.Label lblJudulSignIn;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.PictureBox picIlustrasiLogin;
        private System.Windows.Forms.Label lblFooterBranding;
        private System.Windows.Forms.Button btnExit;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
    }
}

