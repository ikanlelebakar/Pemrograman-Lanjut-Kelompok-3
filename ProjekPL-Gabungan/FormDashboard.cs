using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormDashboard : Form
    {
        private readonly DashboardService _dashboardService = new DashboardService();

        public FormDashboard()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            HubungkanEvent();
            TerapkanHakAkses();
        }

        private void TerapkanHakAkses()
        {
            bool isAdmin = string.Equals(UserSession.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);

            Control[] kontrolKhususAdmin =
            {
                btnNavTambahKasir,
                btnNavTambahProduk,
                btnNavRiwayatStok,
                btnAksiTambahKopi, lblAksiTambahKopi, picAksiTambahKopi,
                btnAksiTambahProduk, lblAksiTambahProduk, picAksiTambahProduk,
                btnAksiKelolaKasir, lblAksiKelolaKasir, picAksiKelolaKasir,
                btnAksiLihatLaporan, lblAksiLihatLaporan, picAksiLihatLaporan
            };

            foreach (Control ctrl in kontrolKhususAdmin)
            {
                ctrl.Visible = isAdmin;
                ctrl.Enabled = isAdmin;
            }
        }

        private void HubungkanEvent()
        {
            btnNavRiwayatStok.Click += btnNavRiwayatStok_Click;
            btnNavTambahProduk.Click += btnNavTambahProduk_Click;

            btnAksiTambahKopi.Click += btnNavTambahProduk_Click;
            lblAksiTambahKopi.Click += btnNavTambahProduk_Click;
            picAksiTambahKopi.Click += btnNavTambahProduk_Click;

            btnAksiTambahProduk.Click += btnNavTambahProduk_Click;
            lblAksiTambahProduk.Click += btnNavTambahProduk_Click;
            picAksiTambahProduk.Click += btnNavTambahProduk_Click;

            btnAksiKelolaKasir.Click += btnNavTambahKasir_Click;
            lblAksiKelolaKasir.Click += btnNavTambahKasir_Click;
            picAksiKelolaKasir.Click += btnNavTambahKasir_Click;

            btnAksiLihatLaporan.Click += btnNavRiwayatStok_Click;
            lblAksiLihatLaporan.Click += btnNavRiwayatStok_Click;
            picAksiLihatLaporan.Click += btnNavRiwayatStok_Click;

            this.Activated += FormDashboard_Activated;
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            TerapkanHakAkses();
            AturTampilanTabel();
            MuatDataDashboard();
        }

        private void FormDashboard_Activated(object sender, EventArgs e)
        {
            MuatDataDashboard();
        }

        private void AturTampilanTabel()
        {
            UiTheme.StyleGrid(dgvPeringatanStok, 34);
            dgvPeringatanStok.AllowUserToAddRows = false;
            dgvPeringatanStok.AllowUserToDeleteRows = false;
            dgvPeringatanStok.ReadOnly = true;
            dgvPeringatanStok.RowHeadersVisible = false;

            UiTheme.StyleGrid(dgvPesananTerbaru, 34);
            dgvPesananTerbaru.AllowUserToAddRows = false;
            dgvPesananTerbaru.AllowUserToDeleteRows = false;
            dgvPesananTerbaru.ReadOnly = true;
            dgvPesananTerbaru.RowHeadersVisible = false;
        }

        private void MuatDataDashboard()
        {
            ServiceResult<DashboardSummary> res = _dashboardService.GetDashboardSummary(10);
            if (!res.Sukses || res.Data == null)
            {
                MessageBox.Show(res.Pesan, "Error Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DashboardSummary summary = res.Data;
            lblNilaiTotalCustomer.Text = summary.TotalCustomer.ToString();
            lblNilaiIncomeHariIni.Text = UiHelper.FormatRupiah(summary.IncomeHariIni);
            lblNilaiTotalIncome.Text = UiHelper.FormatRupiah(summary.TotalIncome);
            lblNilaiTotalPesanan.Text = summary.TotalPesanan.ToString();

            dgvPeringatanStok.Rows.Clear();
            foreach (Models.Menu m in summary.PeringatanStok)
            {
                dgvPeringatanStok.Rows.Add(m.KodeMenu, m.NamaMenu, m.Stok, m.Status);
            }

            dgvPesananTerbaru.Rows.Clear();
            foreach (Transaksi t in summary.RecentOrders)
            {
                dgvPesananTerbaru.Rows.Add(
                    t.NoFaktur,
                    string.IsNullOrWhiteSpace(t.NamaPelanggan) ? "Umum" : t.NamaPelanggan,
                    UiHelper.FormatRupiah(t.TotalHarga),
                    t.StatusTransaksi);
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormLogin.Logout(this);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            MuatDataDashboard();
        }

        private void btnNavTambahKasir_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahKasir());
        }

        private void btnNavTambahProduk_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahProduk());
        }

        private void btnNavRiwayatStok_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormRiwayatStok());
        }

        private void FormDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar) FormLogin.Keluar();
        }
    }

    internal static class UiTheme
    {
        private static readonly Color Accent = Color.FromArgb(114, 163, 191);
        private static readonly Color Border = Color.FromArgb(213, 224, 229);
        private static readonly Color Ink = Color.FromArgb(22, 48, 63);

        private static Font Font(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return UiHelper.CreateFixedFont(family, size, style);
        }

        internal static void StyleGrid(Guna2DataGridView grid, int rowHeight)
        {
            grid.BackgroundColor = Color.White;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 33;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Accent;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Font(11, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.RowsDefaultCellStyle.ForeColor = Ink;
            grid.RowsDefaultCellStyle.Font = Font(10);
            grid.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 245);
            grid.RowsDefaultCellStyle.SelectionForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 251);
            grid.RowTemplate.Height = rowHeight;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        internal static void LoadLogo(PictureBox target)
        {
            Image logo = UiHelper.LoadImageSafe("Assets/caffeku.png");
            if (logo != null) target.Image = logo;
        }
    }
}
