namespace ProjekPL_Gabungan
{
    partial class ModalBarangMasuk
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
            this.borderlessModalBarangMasuk = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.lblJudulModal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnTutupModal = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblPilihProduk = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbPilihProduk = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblJumlahMasuk = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.numJumlahMasuk = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblKeterangan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtKeterangan = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.btnSimpanStokMasuk = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.numJumlahMasuk)).BeginInit();
            this.SuspendLayout();
            // 
            // borderlessModalBarangMasuk
            // 
            this.borderlessModalBarangMasuk.BorderRadius = 16;
            this.borderlessModalBarangMasuk.ContainerControl = this;
            this.borderlessModalBarangMasuk.DockForm = false;
            this.borderlessModalBarangMasuk.DockIndicatorTransparencyValue = 0.6D;
            this.borderlessModalBarangMasuk.ResizeForm = false;
            this.borderlessModalBarangMasuk.TransparentWhileDrag = true;
            // 
            // lblJudulModal
            // 
            this.lblJudulModal.BackColor = System.Drawing.Color.Transparent;
            this.lblJudulModal.Font = new System.Drawing.Font("Poppins", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudulModal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(66)))), ((int)(((byte)(89)))));
            this.lblJudulModal.Location = new System.Drawing.Point(28, 22);
            this.lblJudulModal.Name = "lblJudulModal";
            this.lblJudulModal.Size = new System.Drawing.Size(186, 32);
            this.lblJudulModal.TabIndex = 0;
            this.lblJudulModal.Text = "Catat Barang Masuk";
            // 
            // btnTutupModal
            // 
            this.btnTutupModal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTutupModal.FillColor = System.Drawing.Color.White;
            this.btnTutupModal.IconColor = System.Drawing.Color.Black;
            this.btnTutupModal.Location = new System.Drawing.Point(382, 22);
            this.btnTutupModal.Name = "btnTutupModal";
            this.btnTutupModal.Size = new System.Drawing.Size(30, 30);
            this.btnTutupModal.TabIndex = 1;
            this.btnTutupModal.Click += new System.EventHandler(this.btnTutupModal_Click);
            // 
            // lblPilihProduk
            // 
            this.lblPilihProduk.BackColor = System.Drawing.Color.Transparent;
            this.lblPilihProduk.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPilihProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.lblPilihProduk.Location = new System.Drawing.Point(28, 70);
            this.lblPilihProduk.Name = "lblPilihProduk";
            this.lblPilihProduk.Size = new System.Drawing.Size(83, 25);
            this.lblPilihProduk.TabIndex = 2;
            this.lblPilihProduk.Text = "Pilih Produk";
            // 
            // cmbPilihProduk
            // 
            this.cmbPilihProduk.BackColor = System.Drawing.Color.Transparent;
            this.cmbPilihProduk.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(224)))), ((int)(((byte)(229)))));
            this.cmbPilihProduk.BorderRadius = 8;
            this.cmbPilihProduk.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPilihProduk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPilihProduk.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.cmbPilihProduk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.cmbPilihProduk.Font = new System.Drawing.Font("Poppins", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPilihProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(63)))));
            this.cmbPilihProduk.ItemHeight = 32;
            this.cmbPilihProduk.Location = new System.Drawing.Point(28, 96);
            this.cmbPilihProduk.Name = "cmbPilihProduk";
            this.cmbPilihProduk.Size = new System.Drawing.Size(380, 38);
            this.cmbPilihProduk.TabIndex = 3;
            // 
            // lblJumlahMasuk
            // 
            this.lblJumlahMasuk.BackColor = System.Drawing.Color.Transparent;
            this.lblJumlahMasuk.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJumlahMasuk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.lblJumlahMasuk.Location = new System.Drawing.Point(28, 150);
            this.lblJumlahMasuk.Name = "lblJumlahMasuk";
            this.lblJumlahMasuk.Size = new System.Drawing.Size(104, 25);
            this.lblJumlahMasuk.TabIndex = 4;
            this.lblJumlahMasuk.Text = "Jumlah Masuk";
            // 
            // numJumlahMasuk
            // 
            this.numJumlahMasuk.BackColor = System.Drawing.Color.Transparent;
            this.numJumlahMasuk.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(224)))), ((int)(((byte)(229)))));
            this.numJumlahMasuk.BorderRadius = 8;
            this.numJumlahMasuk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numJumlahMasuk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.numJumlahMasuk.Font = new System.Drawing.Font("Poppins", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numJumlahMasuk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(63)))));
            this.numJumlahMasuk.Location = new System.Drawing.Point(28, 176);
            this.numJumlahMasuk.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numJumlahMasuk.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numJumlahMasuk.Name = "numJumlahMasuk";
            this.numJumlahMasuk.Size = new System.Drawing.Size(380, 38);
            this.numJumlahMasuk.TabIndex = 5;
            this.numJumlahMasuk.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.numJumlahMasuk.UpDownButtonForeColor = System.Drawing.Color.White;
            this.numJumlahMasuk.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblKeterangan
            // 
            this.lblKeterangan.BackColor = System.Drawing.Color.Transparent;
            this.lblKeterangan.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKeterangan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.lblKeterangan.Location = new System.Drawing.Point(28, 230);
            this.lblKeterangan.Name = "lblKeterangan";
            this.lblKeterangan.Size = new System.Drawing.Size(159, 25);
            this.lblKeterangan.TabIndex = 6;
            this.lblKeterangan.Text = "Keterangan / Referensi";
            // 
            // txtKeterangan
            // 
            this.txtKeterangan.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(224)))), ((int)(((byte)(229)))));
            this.txtKeterangan.BorderRadius = 8;
            this.txtKeterangan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKeterangan.DefaultText = "Restock supplier";
            this.txtKeterangan.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtKeterangan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtKeterangan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKeterangan.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKeterangan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.txtKeterangan.Font = new System.Drawing.Font("Poppins", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKeterangan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(63)))));
            this.txtKeterangan.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(82)))));
            this.txtKeterangan.Location = new System.Drawing.Point(28, 256);
            this.txtKeterangan.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtKeterangan.Name = "txtKeterangan";
            this.txtKeterangan.PlaceholderText = "Contoh: Restock dari supplier";
            this.txtKeterangan.SelectedText = "";
            this.txtKeterangan.Size = new System.Drawing.Size(380, 40);
            this.txtKeterangan.TabIndex = 7;
            // 
            // btnBatal
            // 
            this.btnBatal.BorderColor = System.Drawing.Color.Silver;
            this.btnBatal.BorderRadius = 8;
            this.btnBatal.BorderThickness = 1;
            this.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBatal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBatal.FillColor = System.Drawing.Color.White;
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.Gray;
            this.btnBatal.Location = new System.Drawing.Point(28, 322);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(182, 40);
            this.btnBatal.TabIndex = 8;
            this.btnBatal.Text = "Batal";
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnSimpanStokMasuk
            // 
            this.btnSimpanStokMasuk.BorderColor = System.Drawing.Color.Silver;
            this.btnSimpanStokMasuk.BorderRadius = 8;
            this.btnSimpanStokMasuk.BorderThickness = 1;
            this.btnSimpanStokMasuk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpanStokMasuk.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpanStokMasuk.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpanStokMasuk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimpanStokMasuk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimpanStokMasuk.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(46)))), ((int)(((byte)(66)))));
            this.btnSimpanStokMasuk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpanStokMasuk.ForeColor = System.Drawing.Color.White;
            this.btnSimpanStokMasuk.Location = new System.Drawing.Point(226, 322);
            this.btnSimpanStokMasuk.Name = "btnSimpanStokMasuk";
            this.btnSimpanStokMasuk.Size = new System.Drawing.Size(182, 40);
            this.btnSimpanStokMasuk.TabIndex = 9;
            this.btnSimpanStokMasuk.Text = "Simpan Stok Masuk";
            this.btnSimpanStokMasuk.Click += new System.EventHandler(this.btnSimpanStokMasuk_Click);
            // 
            // ModalBarangMasuk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(436, 388);
            this.Controls.Add(this.btnSimpanStokMasuk);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.txtKeterangan);
            this.Controls.Add(this.lblKeterangan);
            this.Controls.Add(this.numJumlahMasuk);
            this.Controls.Add(this.lblJumlahMasuk);
            this.Controls.Add(this.cmbPilihProduk);
            this.Controls.Add(this.lblPilihProduk);
            this.Controls.Add(this.btnTutupModal);
            this.Controls.Add(this.lblJudulModal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModalBarangMasuk";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Catat Barang Masuk (Restock)";
            this.Load += new System.EventHandler(this.ModalBarangMasuk_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numJumlahMasuk)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessModalBarangMasuk;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudulModal;
        private Guna.UI2.WinForms.Guna2ControlBox btnTutupModal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPilihProduk;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPilihProduk;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJumlahMasuk;
        private Guna.UI2.WinForms.Guna2NumericUpDown numJumlahMasuk;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblKeterangan;
        private Guna.UI2.WinForms.Guna2TextBox txtKeterangan;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private Guna.UI2.WinForms.Guna2Button btnSimpanStokMasuk;
    }
}
