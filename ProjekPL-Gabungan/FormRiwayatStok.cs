using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormRiwayatStok : Form
    {
        private readonly StokService _stokService = new StokService();
        private readonly ProdukService _produkService = new ProdukService();

        private List<RiwayatStok> _daftarRiwayat = new List<RiwayatStok>();
        private RiwayatStok _itemTerpilih;
        private string _filterKategoriAktif = "Semua";
        private int _indeksPeriode = 2;
        private readonly string[] _daftarPeriode = { "7 hari terakhir", "30 hari terakhir", "Semua waktu" };
        private int _halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 7;
        private bool _sudahDimuat;

        private readonly Guna2Button[] _tombolFilterKategori;
        private readonly Guna2Button[] _tombolHalaman;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeksGelap = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaTeksAbu = Color.FromArgb(100, 116, 139);

        public FormRiwayatStok()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            _tombolFilterKategori = new[]
            {
                btnFilterSemua,
                btnFilterMasuk,
                btnFilterBarangKeluar,
                btnFilterBaru,
                btnFilterPenyesuaian
            };

            _tombolHalaman = new[]
            {
                btnHalaman1,
                btnHalaman2,
                btnHalaman3
            };

            HubungkanEvent();
            this.Load += FormRiwayatStok_Load;
            this.FormClosed += FormRiwayatStok_FormClosed;
        }

        private void FormRiwayatStok_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
                FormLogin.Keluar();
        }

        private Font BuatFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return UiHelper.CreateFixedFont(family, size, style);
        }

        private void FormRiwayatStok_Load(object sender, EventArgs e)
        {
            if (_sudahDimuat) return;
            _sudahDimuat = true;

            lblTanggal.Text = DateTime.Now.ToString("dd MMMM yyyy", new CultureInfo("id-ID"));
            btnFilterPeriode.Text = _daftarPeriode[_indeksPeriode];

            AturTampilanTabel();
            MuatSemuaData();
        }

        private void MuatSemuaData()
        {
            UpdateKartuStatistik();
            MuatDataRiwayat();
        }

        private void HubungkanEvent()
        {
            btnDashboard.Click += btnDashboard_Click;
            btnAddKasir.Click += btnAddKasir_Click;
            btnTambahProduk.Click += btnTambahProduk_Click;
            btnLogout.Click += btnLogout_Click;

            foreach (Guna2Button btn in _tombolFilterKategori)
            {
                Guna2Button currentBtn = btn;
                string kategoriTarget = currentBtn.Text.Trim();
                currentBtn.Click += (s, e) => SetTombolFilterAktif(currentBtn, kategoriTarget);
            }

            btnFilterPeriode.Click += btnFilterPeriode_Click;
            btnCatatBarangMasuk.Click += btnCatatBarangMasuk_Click;
            btnBatalkanPerubahan.Click += btnBatalkanPerubahan_Click;

            btnHalamanSebelumnya.Click += btnHalamanSebelumnya_Click;
            btnHalaman1.Click += btnHalaman1_Click;
            btnHalaman2.Click += btnHalaman2_Click;
            btnHalaman3.Click += btnHalaman3_Click;
            btnHalamanSelanjutnya.Click += btnHalamanSelanjutnya_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvRiwayatStok.CellClick += dgvRiwayatStok_CellClick;
            dgvRiwayatStok.CellPainting += dgvRiwayatStok_CellPainting;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormDashboard());
        }

        private void btnAddKasir_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahKasir());
        }

        private void btnTambahProduk_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahProduk());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormLogin.Logout(this);
            }
        }

        private void btnFilterPeriode_Click(object sender, EventArgs e)
        {
            _indeksPeriode = (_indeksPeriode + 1) % _daftarPeriode.Length;
            btnFilterPeriode.Text = _daftarPeriode[_indeksPeriode];
            _halamanAktif = 1;
            MuatDataRiwayat();
        }

        private void btnHalamanSebelumnya_Click(object sender, EventArgs e)
        {
            if (_halamanAktif > 1)
            {
                _halamanAktif--;
                TampilkanDataTabel();
            }
        }

        private void btnHalaman1_Click(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            TampilkanDataTabel();
        }

        private void btnHalaman2_Click(object sender, EventArgs e)
        {
            _halamanAktif = 2;
            TampilkanDataTabel();
        }

        private void btnHalaman3_Click(object sender, EventArgs e)
        {
            _halamanAktif = 3;
            TampilkanDataTabel();
        }

        private void btnHalamanSelanjutnya_Click(object sender, EventArgs e)
        {
            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarRiwayat.Count / DATA_PER_HALAMAN));
            if (_halamanAktif < totalHal)
            {
                _halamanAktif++;
                TampilkanDataTabel();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            MuatDataRiwayat();
        }

        private void AturTampilanTabel()
        {
            Color gridSoft = Color.FromArgb(226, 232, 240);
            Color headerBg = Color.FromArgb(27, 54, 71);
            Color altBg = Color.FromArgb(248, 250, 252);
            Color selBg = Color.FromArgb(232, 240, 245);

            dgvRiwayatStok.AllowUserToAddRows = false;
            dgvRiwayatStok.AllowUserToDeleteRows = false;
            dgvRiwayatStok.AllowUserToResizeRows = false;
            dgvRiwayatStok.ReadOnly = true;
            dgvRiwayatStok.RowHeadersVisible = false;
            dgvRiwayatStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRiwayatStok.MultiSelect = false;

            dgvRiwayatStok.RowTemplate.Height = 52;
            dgvRiwayatStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRiwayatStok.ColumnHeadersHeight = 42;
            dgvRiwayatStok.EnableHeadersVisualStyles = false;
            dgvRiwayatStok.BorderStyle = BorderStyle.None;
            dgvRiwayatStok.BackgroundColor = Color.White;
            dgvRiwayatStok.GridColor = gridSoft;
            dgvRiwayatStok.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRiwayatStok.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRiwayatStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBg;
            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.Font = BuatFont(8.2F, FontStyle.Bold);
            dgvRiwayatStok.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvRiwayatStok.DefaultCellStyle.Font = BuatFont(8.8F, FontStyle.Regular);
            dgvRiwayatStok.DefaultCellStyle.ForeColor = WarnaTeksGelap;
            dgvRiwayatStok.DefaultCellStyle.BackColor = Color.White;
            dgvRiwayatStok.DefaultCellStyle.SelectionBackColor = selBg;
            dgvRiwayatStok.DefaultCellStyle.SelectionForeColor = WarnaTeksGelap;
            dgvRiwayatStok.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvRiwayatStok.AlternatingRowsDefaultCellStyle.BackColor = altBg;
            dgvRiwayatStok.AlternatingRowsDefaultCellStyle.ForeColor = WarnaTeksGelap;
            dgvRiwayatStok.AlternatingRowsDefaultCellStyle.SelectionBackColor = selBg;
            dgvRiwayatStok.AlternatingRowsDefaultCellStyle.SelectionForeColor = WarnaTeksGelap;

            dgvRiwayatStok.ThemeStyle.BackColor = Color.White;
            dgvRiwayatStok.ThemeStyle.GridColor = gridSoft;
            dgvRiwayatStok.ThemeStyle.HeaderStyle.BackColor = headerBg;
            dgvRiwayatStok.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvRiwayatStok.ThemeStyle.HeaderStyle.Height = 42;
            dgvRiwayatStok.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvRiwayatStok.ThemeStyle.RowsStyle.Height = 52;
            dgvRiwayatStok.ThemeStyle.RowsStyle.SelectionBackColor = selBg;
            dgvRiwayatStok.ThemeStyle.RowsStyle.SelectionForeColor = WarnaTeksGelap;
            dgvRiwayatStok.ThemeStyle.AlternatingRowsStyle.BackColor = altBg;
            dgvRiwayatStok.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = selBg;
            dgvRiwayatStok.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = WarnaTeksGelap;

            foreach (DataGridViewColumn col in dgvRiwayatStok.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            AturKolomRiwayat(colKodeMutasi, 58F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomRiwayat(colWaktu, 64F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomRiwayat(colProduk, 164F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomRiwayat(colJenis, 78F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
            AturKolomRiwayat(colJumlah, 56F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
            AturKolomRiwayat(colStok, 68F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
            AturKolomRiwayat(colKeterangan, 192F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomRiwayat(colAksi, 46F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
        }

        private static void AturKolomRiwayat(DataGridViewColumn col, float fillWeight, DataGridViewContentAlignment align, Padding? padding = null)
        {
            col.FillWeight = fillWeight;
            col.HeaderCell.Style.Alignment = align;
            col.DefaultCellStyle.Alignment = align;
            if (padding.HasValue)
            {
                col.HeaderCell.Style.Padding = padding.Value;
                col.DefaultCellStyle.Padding = padding.Value;
            }
        }

        private void MuatDataRiwayat()
        {
            string keyword = (txtSearch.Text ?? "").Trim();
            string kategori = string.Equals(_filterKategoriAktif, "Semua", StringComparison.OrdinalIgnoreCase)
                ? null
                : _filterKategoriAktif;

            DateTime? startDate = null;
            DateTime? endDate = null;
            if (_indeksPeriode == 0)
            {
                startDate = DateTime.Today.AddDays(-6);
                endDate = DateTime.Today;
            }
            else if (_indeksPeriode == 1)
            {
                startDate = DateTime.Today.AddDays(-29);
                endDate = DateTime.Today;
            }

            ServiceResult<List<RiwayatStok>> res = _stokService.GetRiwayatStok(
                string.IsNullOrEmpty(keyword) ? null : keyword,
                kategori,
                startDate,
                endDate);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarRiwayat = res.Data ?? new List<RiwayatStok>();
            TampilkanDataTabel();

            if (_daftarRiwayat.Count > 0)
            {
                TampilkanDetailPerubahan(_daftarRiwayat[0]);
            }
            else
            {
                KosongkanDetailPerubahan();
            }
        }

        private void TampilkanDataTabel()
        {
            dgvRiwayatStok.Rows.Clear();

            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarRiwayat.Count / DATA_PER_HALAMAN));
            if (_halamanAktif > totalHal) _halamanAktif = totalHal;

            List<RiwayatStok> dataHalaman = _daftarRiwayat
                .Skip((_halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            foreach (RiwayatStok r in dataHalaman)
            {
                string jumlahTeks = r.Jumlah > 0 ? "+" + r.Jumlah : r.Jumlah.ToString();
                string stokTeks = r.StokSebelum + " → " + r.StokAkhir;
                int idx = dgvRiwayatStok.Rows.Add(
                    r.KodeMutasi,
                    UiHelper.FormatTanggalSingkat(r.Tanggal),
                    r.NamaMenu,
                    r.Jenis,
                    jumlahTeks,
                    stokTeks,
                    r.Keterangan ?? "-",
                    "Detail");
                dgvRiwayatStok.Rows[idx].Tag = r;
            }

            lblInfoRiwayat.Text = string.Format("Menampilkan {0} dari {1} catatan", dataHalaman.Count, _daftarRiwayat.Count);
            PerbaruiTombolHalaman(totalHal);
        }

        private void PerbaruiTombolHalaman(int totalHal)
        {
            UiHelper.UpdatePagination(
                btnHalamanSebelumnya,
                btnHalamanSelanjutnya,
                _tombolHalaman,
                _halamanAktif,
                totalHal,
                WarnaUtama,
                WarnaBorder,
                WarnaTeksAbu,
                3);
        }

        private void UpdateKartuStatistik()
        {
            ServiceResult<StokSummary> res = _stokService.GetStokSummary();
            if (!res.Sukses || res.Data == null) return;

            lblNilaiTotalMasuk.Text = "+" + res.Data.TotalMasukBulanIni;
            lblNilaiTotalKeluar.Text = "-" + res.Data.TotalKeluarBulanIni;
            lblNilaiPerubahanHariIni.Text = res.Data.PerubahanHariIni.ToString();
            lblNilaiStokMenipis.Text = res.Data.JumlahStokMenipis + " produk";
        }

        private void SetTombolFilterAktif(Guna2Button tombolAktif, string filter)
        {
            _filterKategoriAktif = filter;
            _halamanAktif = 1;

            foreach (Guna2Button btn in _tombolFilterKategori)
            {
                btn.FillColor = Color.White;
                btn.BorderColor = WarnaBorder;
                btn.ForeColor = WarnaTeksAbu;
                btn.Font = BuatFont(8.5F, FontStyle.Regular);
            }

            if (tombolAktif != null)
            {
                tombolAktif.FillColor = WarnaUtama;
                tombolAktif.BorderColor = WarnaUtama;
                tombolAktif.ForeColor = Color.White;
                tombolAktif.Font = BuatFont(8.5F, FontStyle.Bold);
            }

            MuatDataRiwayat();
        }

        private void KosongkanDetailPerubahan()
        {
            _itemTerpilih = null;
            btnKodeMutasiDetail.Text = "-";
            lblDetailWaktu.Text = "Waktu: -";
            lblDetailPetugas.Text = "Petugas: -";
            lblNamaProdukDetail.Text = "Belum ada data";
            lblDetailKategori.Text = "-";
            btnJenisMutasiDetail.Text = "-";
            lblNilaiStokSebelum.Text = "0";
            lblNilaiPerubahan.Text = "0";
            lblNilaiStokSesudah.Text = "0";
            lblNilaiReferensi.Text = "-";
            lblDetailCatatan.Text = "-";
            lblInfoStokMin.Text = "-";
        }

        private void TampilkanDetailPerubahan(RiwayatStok item)
        {
            if (item == null) return;
            _itemTerpilih = item;

            btnKodeMutasiDetail.Text = item.KodeMutasi ?? "-";
            lblDetailWaktu.Text = "Waktu: " + UiHelper.FormatWaktuLengkap(item.Tanggal);
            lblDetailPetugas.Text = "Petugas: " + (string.IsNullOrWhiteSpace(item.NamaUser) ? "-" : item.NamaUser);
            lblNamaProdukDetail.Text = item.NamaMenu ?? "-";
            lblDetailKategori.Text = (item.KodeMenu ?? "-") + " • " + (item.KategoriMutasi ?? "-");

            bool masuk = string.Equals(item.Jenis, "Masuk", StringComparison.OrdinalIgnoreCase);
            Color badgeBg = masuk ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
            Color badgeFg = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
            btnJenisMutasiDetail.Text = masuk ? "↓ Masuk" : "↑ Keluar";
            btnJenisMutasiDetail.FillColor = badgeBg;
            btnJenisMutasiDetail.HoverState.FillColor = badgeBg;
            btnJenisMutasiDetail.PressedColor = badgeBg;
            btnJenisMutasiDetail.ForeColor = badgeFg;

            lblNilaiStokSebelum.Text = item.StokSebelum.ToString();
            lblNilaiPerubahan.Text = item.Jumlah > 0 ? "+" + item.Jumlah : item.Jumlah.ToString();
            lblNilaiPerubahan.ForeColor = item.Jumlah > 0
                ? Color.FromArgb(21, 128, 61)
                : Color.FromArgb(185, 28, 28);

            lblNilaiStokSesudah.Text = item.StokAkhir.ToString();
            lblNilaiReferensi.Text = item.KodeMutasi ?? "-";
            lblDetailCatatan.Text = string.IsNullOrWhiteSpace(item.Keterangan) ? "-" : item.Keterangan;

            string statusAkhir = Models.Menu.HitungStatusStok(item.StokAkhir);
            if (statusAkhir == "Habis")
                lblInfoStokMin.Text = "Status: Habis. Segera lakukan restock!";
            else if (statusAkhir == "Menipis")
                lblInfoStokMin.Text = "Status: Menipis (stok < 10). Pertimbangkan restock.";
            else
                lblInfoStokMin.Text = "Status: Tersedia. Stok masih aman.";
        }

        private void dgvRiwayatStok_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvRiwayatStok.Rows.Count) return;

            RiwayatStok item = dgvRiwayatStok.Rows[e.RowIndex].Tag as RiwayatStok;
            if (item != null)
            {
                TampilkanDetailPerubahan(item);
            }
        }

        private void dgvRiwayatStok_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvRiwayatStok.Rows.Count) return;

            RiwayatStok item = dgvRiwayatStok.Rows[e.RowIndex].Tag as RiwayatStok;
            if (item == null) return;

            if (e.ColumnIndex == 1)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                int textW = Math.Max(20, e.CellBounds.Width - 12);
                Rectangle topRect = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top + 8, textW, 18);
                Rectangle botRect = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top + 26, textW, 18);

                using (Font fTop = BuatFont(8.4F, FontStyle.Regular))
                using (Font fBot = BuatFont(7.6F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(e.Graphics, UiHelper.FormatTanggalSingkat(item.Tanggal), fTop,
                        topRect, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(e.Graphics, UiHelper.FormatJam(item.Tanggal), fBot,
                        botRect, Color.FromArgb(148, 163, 184), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
                e.Handled = true;
            }
            else if (e.ColumnIndex == 2)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int iconSize = 26;
                int iconX = e.CellBounds.Left + 6;
                int iconY = e.CellBounds.Top + (e.CellBounds.Height - iconSize) / 2;
                Rectangle iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);

                using (GraphicsPath path = BuatRoundedRect(iconRect, 6))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(120, 82, 58)))
                {
                    e.Graphics.FillPath(bg, path);
                }

                using (Font fEmoji = UiHelper.CreateFixedFont("Segoe UI Emoji", 9F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(e.Graphics, "☕", fEmoji,
                        iconRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                int textLeft = iconX + iconSize + 8;
                Rectangle textRect = new Rectangle(
                    textLeft,
                    e.CellBounds.Top,
                    Math.Max(20, e.CellBounds.Right - textLeft - 4),
                    e.CellBounds.Height);

                TextRenderer.DrawText(e.Graphics, item.NamaMenu ?? "", e.CellStyle.Font,
                    textRect, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 3)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                bool masuk = string.Equals(item.Jenis, "Masuk", StringComparison.OrdinalIgnoreCase);
                Color bgBadge = masuk ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
                Color fgBadge = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                string teksBadge = masuk ? "↓ Masuk" : "↑ Keluar";

                int badgeW = Math.Min(70, Math.Max(46, e.CellBounds.Width - 6));
                int badgeH = 24;
                Rectangle badgeRect = new Rectangle(
                    e.CellBounds.Left + (e.CellBounds.Width - badgeW) / 2,
                    e.CellBounds.Top + (e.CellBounds.Height - badgeH) / 2,
                    badgeW, badgeH);

                using (GraphicsPath path = BuatRoundedRect(badgeRect, 12))
                using (SolidBrush b = new SolidBrush(bgBadge))
                {
                    e.Graphics.FillPath(b, path);
                }

                using (Font fBadge = BuatFont(7.6F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, teksBadge, fBadge,
                        badgeRect, fgBadge, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 4)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                bool masuk = item.Jumlah > 0;
                Color fgColor = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                string teksJumlah = masuk ? "+" + item.Jumlah : item.Jumlah.ToString();

                using (Font fJumlah = BuatFont(8.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, teksJumlah, fJumlah,
                        e.CellBounds, fgColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
            }
            else if (e.ColumnIndex == 5)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                string teksSebelum = item.StokSebelum + " → ";
                string teksSesudah = item.StokAkhir.ToString();

                using (Font fontNormal = BuatFont(8.4F, FontStyle.Regular))
                using (Font fontBold = BuatFont(8.4F, FontStyle.Bold))
                {
                    Size szSebelum = TextRenderer.MeasureText(teksSebelum, fontNormal, Size.Empty, TextFormatFlags.NoPadding);
                    Size szSesudah = TextRenderer.MeasureText(teksSesudah, fontBold, Size.Empty, TextFormatFlags.NoPadding);
                    int totalW = szSebelum.Width + szSesudah.Width;
                    int startX = e.CellBounds.Left + Math.Max(4, (e.CellBounds.Width - totalW) / 2);

                    Rectangle rectSebelum = new Rectangle(startX, e.CellBounds.Top, szSebelum.Width, e.CellBounds.Height);
                    Rectangle rectSesudah = new Rectangle(startX + szSebelum.Width, e.CellBounds.Top,
                        Math.Max(12, e.CellBounds.Right - (startX + szSebelum.Width) - 2), e.CellBounds.Height);

                    TextRenderer.DrawText(e.Graphics, teksSebelum, fontNormal, rectSebelum, WarnaTeksAbu,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(e.Graphics, teksSesudah, fontBold, rectSesudah, WarnaTeksGelap,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                e.Handled = true;
            }
            else if (e.ColumnIndex == 7)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int boxSize = 28;
                int boxX = e.CellBounds.Left + (e.CellBounds.Width - boxSize) / 2;
                int boxY = e.CellBounds.Top + (e.CellBounds.Height - boxSize) / 2;
                Rectangle boxRect = new Rectangle(boxX, boxY, boxSize, boxSize);

                using (GraphicsPath path = BuatRoundedRect(boxRect, 7))
                using (SolidBrush bg = new SolidBrush(Color.White))
                using (Pen border = new Pen(WarnaBorder, 1.3f))
                {
                    e.Graphics.FillPath(bg, path);
                    e.Graphics.DrawPath(border, path);
                }

                int cx = boxX + boxSize / 2;
                int cy = boxY + boxSize / 2;
                using (Pen eyePen = new Pen(WarnaUtama, 1.5f))
                {
                    e.Graphics.DrawArc(eyePen, cx - 7, cy - 5, 14, 10, 0, 180);
                    e.Graphics.DrawArc(eyePen, cx - 7, cy - 5, 14, 10, 180, 180);
                    e.Graphics.DrawEllipse(eyePen, cx - 2, cy - 2, 4, 4);
                }
                e.Handled = true;
            }
        }

        private GraphicsPath BuatRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void btnCatatBarangMasuk_Click(object sender, EventArgs e)
        {
            ServiceResult<List<Models.Menu>> produkRes = _produkService.GetProduk();
            if (!produkRes.Sukses || produkRes.Data == null || produkRes.Data.Count == 0)
            {
                MessageBox.Show("Belum ada produk tersedia. Tambahkan produk terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form overlay = new Form
            {
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.None,
                Opacity = 0.45,
                BackColor = Color.Black,
                Size = this.Size,
                Location = this.Location,
                ShowInTaskbar = false
            })
            {
                overlay.Show(this);

                using (ModalBarangMasuk modal = new ModalBarangMasuk(produkRes.Data))
                {
                    modal.StartPosition = FormStartPosition.CenterParent;
                    if (modal.ShowDialog(overlay) == DialogResult.OK)
                    {
                        _halamanAktif = 1;
                        MuatSemuaData();
                        if (modal.RiwayatBerhasil != null)
                        {
                            TampilkanDetailPerubahan(modal.RiwayatBerhasil);
                        }
                        MessageBox.Show(
                            "Stok " + modal.NamaProdukTerpilih + " berhasil ditambah +" + modal.JumlahMasukTerpilih + ".",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                overlay.Close();
            }
        }

        private void btnExportLaporan_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Export Laporan Riwayat Stok";
                sfd.Filter = "File CSV (*.csv)|*.csv";
                sfd.FileName = "Laporan_Riwayat_Stok_Caffeku.csv";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Kode Mutasi,Waktu,Produk,Jenis,Kategori,Perubahan,Stok Sebelum,Stok Sesudah,Keterangan,Petugas");
                    foreach (RiwayatStok r in _daftarRiwayat)
                    {
                        sb.AppendLine(string.Format(
                            "{0},\"{1}\",\"{2}\",{3},\"{4}\",{5},{6},{7},\"{8}\",\"{9}\"",
                            r.KodeMutasi,
                            r.Tanggal,
                            r.NamaMenu,
                            r.Jenis,
                            r.KategoriMutasi,
                            r.Jumlah,
                            r.StokSebelum,
                            r.StokAkhir,
                            (r.Keterangan ?? "").Replace("\"", "\"\""),
                            r.NamaUser ?? ""));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Laporan riwayat stok berhasil di-export!", "Export Berhasil",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnBatalkanPerubahan_Click(object sender, EventArgs e)
        {
            if (_itemTerpilih == null) return;

            string jenisBalik = string.Equals(_itemTerpilih.Jenis, "Masuk", StringComparison.OrdinalIgnoreCase)
                ? "Keluar"
                : "Masuk";
            int jumlahBalik = Math.Abs(_itemTerpilih.Jumlah);

            if (MessageBox.Show(
                string.Format("Catat penyesuaian balik ({0} {1}) untuk membatalkan mutasi '{2}' ({3})?",
                    jenisBalik, jumlahBalik, _itemTerpilih.KodeMutasi, _itemTerpilih.NamaMenu),
                "Konfirmasi Penyesuaian Balik", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ServiceResult<RiwayatStok> res = _stokService.CatatMutasiStok(
                _itemTerpilih.IdMenu,
                jenisBalik,
                "Penyesuaian",
                jumlahBalik,
                "Pembatalan mutasi " + _itemTerpilih.KodeMutasi);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Membatalkan Mutasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatSemuaData();
            MessageBox.Show("Penyesuaian balik berhasil dicatat.", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void btnRiwayatStok_Click(object sender, EventArgs e)
        {
            MuatSemuaData();
        }

        private void btnCatatBarangKeluar_Click(object sender, EventArgs e)
        {
            FormCatatBarangKeluar frm = new FormCatatBarangKeluar();
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = this.Location;
            frm.Size = this.Size;
            FormLogin.Buka(this, frm);
        }

        private void dgvRiwayatStok_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTambahProduk_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lblTanggal_Click(object sender, EventArgs e)
        {

        }

        private void lblPageTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblPageSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void btnCatatBarangMasuk_Click_1(object sender, EventArgs e)
        {

        }

        private void pnlKartuTotalMasuk_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picKartuTotalMasuk_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiTotalMasuk_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulTotalMasuk_Click(object sender, EventArgs e)
        {

        }

        private void pnlKartuTotalKeluar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picKartuTotalKeluar_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiTotalKeluar_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulTotalKeluar_Click(object sender, EventArgs e)
        {

        }

        private void pnlKartuPerubahanHariIni_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picKartuPerubahanHariIni_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiPerubahanHariIni_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulPerubahanHariIni_Click(object sender, EventArgs e)
        {

        }

        private void pnlKartuStokMenipis_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picKartuStokMenipis_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiStokMenipis_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulStokMenipis_Click(object sender, EventArgs e)
        {

        }

        private void pnlDataRiwayat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHalamanSelanjutnya_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHalaman3_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHalaman2_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHalaman1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHalamanSebelumnya_Click_1(object sender, EventArgs e)
        {

        }

        private void lblInfoRiwayat_Click(object sender, EventArgs e)
        {

        }

        private void btnAddKasir_Click_1(object sender, EventArgs e)
        {

        }

        private void btnFilterPeriode_Click_1(object sender, EventArgs e)
        {

        }

        private void btnFilterPenyesuaian_Click(object sender, EventArgs e)
        {

        }

        private void btnFilterBaru_Click(object sender, EventArgs e)
        {

        }

        private void btnFilterBarangKeluar_Click(object sender, EventArgs e)
        {

        }

        private void btnFilterMasuk_Click(object sender, EventArgs e)
        {

        }

        private void btnFilterSemua_Click(object sender, EventArgs e)
        {

        }

        private void pnlDetailPerubahan_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBatalkanPerubahan_Click_1(object sender, EventArgs e)
        {

        }

        private void pnlInfoStokMin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblInfoStokMin_Click(object sender, EventArgs e)
        {

        }

        private void lblDetailCatatan_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulCatatan_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiReferensi_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulReferensi_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiStokSesudah_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulStokSesudah_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiPerubahan_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulPerubahan_Click(object sender, EventArgs e)
        {

        }

        private void lblNilaiStokSebelum_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulStokSebelum_Click(object sender, EventArgs e)
        {

        }

        private void btnJenisMutasiDetail_Click(object sender, EventArgs e)
        {

        }

        private void lblJudulJenisDetail_Click(object sender, EventArgs e)
        {

        }

        private void pnlDetailProduk_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDetailKategori_Click(object sender, EventArgs e)
        {

        }

        private void lblNamaProdukDetail_Click(object sender, EventArgs e)
        {

        }

        private void picDetailProduk_Click(object sender, EventArgs e)
        {

        }

        private void lblDetailPetugas_Click(object sender, EventArgs e)
        {

        }

        private void lblDetailWaktu_Click(object sender, EventArgs e)
        {

        }

        private void btnKodeMutasiDetail_Click(object sender, EventArgs e)
        {

        }

        private void lblDetailTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
