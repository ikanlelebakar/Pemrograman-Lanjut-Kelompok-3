namespace ProjekPL_Gabungan
{
    partial class ModalBayar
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
            this.components = new System.ComponentModel.Container();
            this.borderlessModalBayar = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.lblJudulModal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnTutupModal = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnMetodeQris = new Guna.UI2.WinForms.Guna2Button();
            this.btnMetodeTunai = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTotalBayar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotalBayar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudulInputNominal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNominalDiterima = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtNominalDiterima = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnNominal30Ribu = new Guna.UI2.WinForms.Guna2Button();
            this.btnNominal50Ribu = new Guna.UI2.WinForms.Guna2Button();
            this.btnNominal100Ribu = new Guna.UI2.WinForms.Guna2Button();
            this.btnUangPas = new Guna.UI2.WinForms.Guna2Button();
            this.lblJudulKembalian = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNilaiKembalian = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.btnKonfirmasiCetak = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTotalBayar.SuspendLayout();
            this.SuspendLayout();
            // 
            // borderlessModalBayar
            // 
            this.borderlessModalBayar.BorderRadius = 16;
            this.borderlessModalBayar.ContainerControl = this;
            this.borderlessModalBayar.DockForm = false;
            this.borderlessModalBayar.DockIndicatorTransparencyValue = 0.6D;
            this.borderlessModalBayar.ResizeForm = false;
            this.borderlessModalBayar.TransparentWhileDrag = true;
            // 
            // lblJudulModal
            // 
            this.lblJudulModal.BackColor = System.Drawing.Color.Transparent;
            this.lblJudulModal.Font = new System.Drawing.Font("Poppins", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudulModal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(66)))), ((int)(((byte)(89)))));
            this.lblJudulModal.Location = new System.Drawing.Point(24, 22);
            this.lblJudulModal.Name = "lblJudulModal";
            this.lblJudulModal.Size = new System.Drawing.Size(189, 32);
            this.lblJudulModal.TabIndex = 0;
            this.lblJudulModal.Text = "Metode Pembayaran";
            // 
            // btnTutupModal
            // 
            this.btnTutupModal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTutupModal.FillColor = System.Drawing.Color.White;
            this.btnTutupModal.IconColor = System.Drawing.Color.Black;
            this.btnTutupModal.Location = new System.Drawing.Point(381, 22);
            this.btnTutupModal.Name = "btnTutupModal";
            this.btnTutupModal.Size = new System.Drawing.Size(30, 30);
            this.btnTutupModal.TabIndex = 1;
            this.btnTutupModal.Click += new System.EventHandler(this.btnTutupModal_Click);
            // 
            // btnMetodeQris
            // 
            this.btnMetodeQris.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnMetodeQris.BorderRadius = 10;
            this.btnMetodeQris.BorderThickness = 1;
            this.btnMetodeQris.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnMetodeQris.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(193)))), ((int)(((byte)(240)))));
            this.btnMetodeQris.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(241)))), ((int)(((byte)(253)))));
            this.btnMetodeQris.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeQris.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMetodeQris.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMetodeQris.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMetodeQris.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMetodeQris.FillColor = System.Drawing.Color.White;
            this.btnMetodeQris.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMetodeQris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeQris.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(193)))), ((int)(((byte)(240)))));
            this.btnMetodeQris.HoverState.FillColor = System.Drawing.Color.AliceBlue;
            this.btnMetodeQris.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeQris.Image = global::ProjekPL_Gabungan.Properties.Resources.Qris;
            this.btnMetodeQris.ImageOffset = new System.Drawing.Point(7, -16);
            this.btnMetodeQris.ImageSize = new System.Drawing.Size(80, 42);
            this.btnMetodeQris.Location = new System.Drawing.Point(218, 65);
            this.btnMetodeQris.Name = "btnMetodeQris";
            this.btnMetodeQris.Size = new System.Drawing.Size(184, 95);
            this.btnMetodeQris.TabIndex = 3;
            this.btnMetodeQris.Text = "Qris";
            this.btnMetodeQris.TextOffset = new System.Drawing.Point(-20, 26);
            this.btnMetodeQris.Click += new System.EventHandler(this.btnMetodeQris_Click);
            // 
            // btnMetodeTunai
            // 
            this.btnMetodeTunai.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnMetodeTunai.BorderRadius = 10;
            this.btnMetodeTunai.BorderThickness = 1;
            this.btnMetodeTunai.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnMetodeTunai.Checked = true;
            this.btnMetodeTunai.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(193)))), ((int)(((byte)(240)))));
            this.btnMetodeTunai.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(241)))), ((int)(((byte)(253)))));
            this.btnMetodeTunai.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeTunai.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMetodeTunai.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMetodeTunai.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMetodeTunai.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMetodeTunai.FillColor = System.Drawing.Color.White;
            this.btnMetodeTunai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMetodeTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeTunai.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(193)))), ((int)(((byte)(240)))));
            this.btnMetodeTunai.HoverState.FillColor = System.Drawing.Color.AliceBlue;
            this.btnMetodeTunai.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnMetodeTunai.Image = global::ProjekPL_Gabungan.Properties.Resources.money;
            this.btnMetodeTunai.ImageOffset = new System.Drawing.Point(7, -16);
            this.btnMetodeTunai.ImageSize = new System.Drawing.Size(60, 42);
            this.btnMetodeTunai.Location = new System.Drawing.Point(24, 65);
            this.btnMetodeTunai.Name = "btnMetodeTunai";
            this.btnMetodeTunai.Size = new System.Drawing.Size(184, 95);
            this.btnMetodeTunai.TabIndex = 2;
            this.btnMetodeTunai.Text = "Tunai";
            this.btnMetodeTunai.TextOffset = new System.Drawing.Point(-18, 26);
            this.btnMetodeTunai.Click += new System.EventHandler(this.btnMetodeTunai_Click);
            // 
            // pnlTotalBayar
            // 
            this.pnlTotalBayar.BorderRadius = 10;
            this.pnlTotalBayar.Controls.Add(this.lblTotalBayar);
            this.pnlTotalBayar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.pnlTotalBayar.Location = new System.Drawing.Point(28, 178);
            this.pnlTotalBayar.Name = "pnlTotalBayar";
            this.pnlTotalBayar.Size = new System.Drawing.Size(376, 44);
            this.pnlTotalBayar.TabIndex = 4;
            // 
            // lblTotalBayar
            // 
            this.lblTotalBayar.AutoSize = false;
            this.lblTotalBayar.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBayar.Font = new System.Drawing.Font("Poppins", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBayar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.lblTotalBayar.Location = new System.Drawing.Point(12, 12);
            this.lblTotalBayar.Name = "lblTotalBayar";
            this.lblTotalBayar.Size = new System.Drawing.Size(152, 25);
            this.lblTotalBayar.TabIndex = 0;
            this.lblTotalBayar.Text = "Total Bayar: Rp 26.400";
            this.lblTotalBayar.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblJudulInputNominal
            // 
            this.lblJudulInputNominal.BackColor = System.Drawing.Color.Transparent;
            this.lblJudulInputNominal.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudulInputNominal.Location = new System.Drawing.Point(28, 238);
            this.lblJudulInputNominal.Name = "lblJudulInputNominal";
            this.lblJudulInputNominal.Size = new System.Drawing.Size(87, 24);
            this.lblJudulInputNominal.TabIndex = 5;
            this.lblJudulInputNominal.Text = "Input Nominal";
            // 
            // lblNominalDiterima
            // 
            this.lblNominalDiterima.BackColor = System.Drawing.Color.Transparent;
            this.lblNominalDiterima.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNominalDiterima.ForeColor = System.Drawing.Color.Gray;
            this.lblNominalDiterima.Location = new System.Drawing.Point(28, 262);
            this.lblNominalDiterima.Name = "lblNominalDiterima";
            this.lblNominalDiterima.Size = new System.Drawing.Size(105, 24);
            this.lblNominalDiterima.TabIndex = 6;
            this.lblNominalDiterima.Text = "Nominal Diterima";
            // 
            // txtNominalDiterima
            // 
            this.txtNominalDiterima.BorderRadius = 10;
            this.txtNominalDiterima.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNominalDiterima.DefaultText = "";
            this.txtNominalDiterima.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNominalDiterima.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNominalDiterima.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNominalDiterima.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNominalDiterima.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNominalDiterima.Font = new System.Drawing.Font("Poppins", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNominalDiterima.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNominalDiterima.Location = new System.Drawing.Point(28, 284);
            this.txtNominalDiterima.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtNominalDiterima.Name = "txtNominalDiterima";
            this.txtNominalDiterima.PlaceholderText = "Rp 0";
            this.txtNominalDiterima.SelectedText = "";
            this.txtNominalDiterima.Size = new System.Drawing.Size(376, 40);
            this.txtNominalDiterima.TabIndex = 7;
            // 
            // btnNominal30Ribu
            // 
            this.btnNominal30Ribu.BorderRadius = 6;
            this.btnNominal30Ribu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal30Ribu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal30Ribu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNominal30Ribu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNominal30Ribu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.btnNominal30Ribu.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNominal30Ribu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnNominal30Ribu.Location = new System.Drawing.Point(28, 334);
            this.btnNominal30Ribu.Name = "btnNominal30Ribu";
            this.btnNominal30Ribu.Size = new System.Drawing.Size(188, 30);
            this.btnNominal30Ribu.TabIndex = 8;
            this.btnNominal30Ribu.Text = "Rp 30.000";
            // 
            // btnNominal50Ribu
            // 
            this.btnNominal50Ribu.BorderRadius = 6;
            this.btnNominal50Ribu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal50Ribu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal50Ribu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNominal50Ribu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNominal50Ribu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.btnNominal50Ribu.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNominal50Ribu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnNominal50Ribu.Location = new System.Drawing.Point(27, 370);
            this.btnNominal50Ribu.Name = "btnNominal50Ribu";
            this.btnNominal50Ribu.Size = new System.Drawing.Size(189, 30);
            this.btnNominal50Ribu.TabIndex = 9;
            this.btnNominal50Ribu.Text = "Rp 50.000";
            // 
            // btnNominal100Ribu
            // 
            this.btnNominal100Ribu.BorderRadius = 6;
            this.btnNominal100Ribu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal100Ribu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNominal100Ribu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNominal100Ribu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNominal100Ribu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.btnNominal100Ribu.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNominal100Ribu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnNominal100Ribu.Location = new System.Drawing.Point(220, 334);
            this.btnNominal100Ribu.Name = "btnNominal100Ribu";
            this.btnNominal100Ribu.Size = new System.Drawing.Size(182, 30);
            this.btnNominal100Ribu.TabIndex = 10;
            this.btnNominal100Ribu.Text = "Rp 100.000";
            // 
            // btnUangPas
            // 
            this.btnUangPas.BorderRadius = 6;
            this.btnUangPas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUangPas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUangPas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUangPas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUangPas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.btnUangPas.Font = new System.Drawing.Font("Poppins", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUangPas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnUangPas.Location = new System.Drawing.Point(222, 370);
            this.btnUangPas.Name = "btnUangPas";
            this.btnUangPas.Size = new System.Drawing.Size(180, 30);
            this.btnUangPas.TabIndex = 11;
            this.btnUangPas.Text = "Uang Pas";
            // 
            // lblJudulKembalian
            // 
            this.lblJudulKembalian.BackColor = System.Drawing.Color.Transparent;
            this.lblJudulKembalian.ForeColor = System.Drawing.Color.Gray;
            this.lblJudulKembalian.Location = new System.Drawing.Point(28, 417);
            this.lblJudulKembalian.Name = "lblJudulKembalian";
            this.lblJudulKembalian.Size = new System.Drawing.Size(52, 15);
            this.lblJudulKembalian.TabIndex = 12;
            this.lblJudulKembalian.Text = "Kembalian";
            // 
            // lblNilaiKembalian
            // 
            this.lblNilaiKembalian.BackColor = System.Drawing.Color.Transparent;
            this.lblNilaiKembalian.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNilaiKembalian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.lblNilaiKembalian.Location = new System.Drawing.Point(28, 435);
            this.lblNilaiKembalian.Name = "lblNilaiKembalian";
            this.lblNilaiKembalian.Size = new System.Drawing.Size(45, 24);
            this.lblNilaiKembalian.TabIndex = 13;
            this.lblNilaiKembalian.Text = "Rp 0";
            // 
            // btnBatal
            // 
            this.btnBatal.BorderColor = System.Drawing.Color.Silver;
            this.btnBatal.BorderRadius = 8;
            this.btnBatal.BorderThickness = 1;
            this.btnBatal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBatal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBatal.FillColor = System.Drawing.Color.White;
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.Gray;
            this.btnBatal.Location = new System.Drawing.Point(28, 468);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(182, 40);
            this.btnBatal.TabIndex = 14;
            this.btnBatal.Text = "Batal";
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnKonfirmasiCetak
            // 
            this.btnKonfirmasiCetak.BorderColor = System.Drawing.Color.Silver;
            this.btnKonfirmasiCetak.BorderRadius = 8;
            this.btnKonfirmasiCetak.BorderThickness = 1;
            this.btnKonfirmasiCetak.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnKonfirmasiCetak.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnKonfirmasiCetak.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnKonfirmasiCetak.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnKonfirmasiCetak.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(46)))), ((int)(((byte)(66)))));
            this.btnKonfirmasiCetak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKonfirmasiCetak.ForeColor = System.Drawing.Color.White;
            this.btnKonfirmasiCetak.Location = new System.Drawing.Point(222, 468);
            this.btnKonfirmasiCetak.Name = "btnKonfirmasiCetak";
            this.btnKonfirmasiCetak.Size = new System.Drawing.Size(182, 40);
            this.btnKonfirmasiCetak.TabIndex = 15;
            this.btnKonfirmasiCetak.Text = "Konfirmasi && Cetak";
            // 
            // ModalBayar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(436, 534);
            this.Controls.Add(this.btnKonfirmasiCetak);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.lblNilaiKembalian);
            this.Controls.Add(this.lblJudulKembalian);
            this.Controls.Add(this.btnUangPas);
            this.Controls.Add(this.btnNominal100Ribu);
            this.Controls.Add(this.btnNominal50Ribu);
            this.Controls.Add(this.btnNominal30Ribu);
            this.Controls.Add(this.txtNominalDiterima);
            this.Controls.Add(this.lblNominalDiterima);
            this.Controls.Add(this.lblJudulInputNominal);
            this.Controls.Add(this.pnlTotalBayar);
            this.Controls.Add(this.btnMetodeQris);
            this.Controls.Add(this.btnMetodeTunai);
            this.Controls.Add(this.btnTutupModal);
            this.Controls.Add(this.lblJudulModal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModalBayar";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ModalBayar";
            this.Load += new System.EventHandler(this.ModalBayar_Load);
            this.pnlTotalBayar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessModalBayar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudulModal;
        private Guna.UI2.WinForms.Guna2ControlBox btnTutupModal;
        private Guna.UI2.WinForms.Guna2Button btnMetodeTunai;
        private Guna.UI2.WinForms.Guna2Button btnMetodeQris;
        private Guna.UI2.WinForms.Guna2Panel pnlTotalBayar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalBayar;
        private Guna.UI2.WinForms.Guna2TextBox txtNominalDiterima;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNominalDiterima;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudulInputNominal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudulKembalian;
        private Guna.UI2.WinForms.Guna2Button btnUangPas;
        private Guna.UI2.WinForms.Guna2Button btnNominal100Ribu;
        private Guna.UI2.WinForms.Guna2Button btnNominal50Ribu;
        private Guna.UI2.WinForms.Guna2Button btnNominal30Ribu;
        private Guna.UI2.WinForms.Guna2Button btnKonfirmasiCetak;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNilaiKembalian;
    }
}
