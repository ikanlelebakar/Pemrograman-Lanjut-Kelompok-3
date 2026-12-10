using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ProjekPL_Gabungan
{
    public partial class FormRiwayatStok : Form
    {
        public class RiwayatStokItem
        {
            public string Id { get; set; }
            public string TanggalSingkat { get; set; }
            public string Jam { get; set; }
            public string WaktuLengkap { get; set; }
            public string Petugas { get; set; }
            public string NamaProduk { get; set; }
            public string Kategori { get; set; }
            public string Satuan { get; set; }
            public string Jenis { get; set; }
            public string KategoriFilter { get; set; }
            public int Perubahan { get; set; }
            public int StokSebelum { get; set; }
            public int StokSesudah { get; set; }
            public int StokMinimum { get; set; }
            public string Keterangan { get; set; }
            public string Referensi { get; set; }
            public string CatatanDetail { get; set; }
        }

        private List<RiwayatStokItem> daftarRiwayat = new List<RiwayatStokItem>();
        private RiwayatStokItem itemTerpilih;
        private string filterJenisAktif = "Semua";
        private int indeksPeriode = 0;
        private readonly string[] daftarPeriode = { "7 hari terakhir", "30 hari terakhir", "Semua waktu" };
        private int halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 7;
        private bool sudahDimuat = false;

        private Guna2Button[] tombolFilterKategori;
        private Guna2Button[] tombolHalaman;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeksGelap = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaTeksAbu = Color.FromArgb(100, 116, 139);

        public FormRiwayatStok()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            tombolFilterKategori = new[]
            {
                btnFilterSemua,
                btnFilterMasuk,
                btnFilterBarangKeluar,
                btnFilterBaru,
                btnFilterPenyesuaian
            };

            tombolHalaman = new[]
            {
                btnPage1,
                btnpage2,
                btnPage3
            };

            HubungkanEvent();
            this.Load += FormRiwayatStok_Load;
            this.FormClosed += (s, e) =>
            {
                if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
                    FormLogin.Instance.Show();
            };
        }

        private Font BuatFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return new Font(family, size, style);
        }

        private void FormRiwayatStok_Load(object sender, EventArgs e)
        {
            if (sudahDimuat) return;
            sudahDimuat = true;

            AturTampilanTabel();
            IsiDataAwalFigma();
            TampilkanDataTabel();
            UpdateKartuStatistik();

            if (daftarRiwayat.Count > 0)
                TampilkanDetailPerubahan(daftarRiwayat[0]);
        }

        private void HubungkanEvent()
        {
            btnDashboard.Click += (s, e) => FormLogin.Buka(this, new FormDashboard());
            btnAddKasir.Click += (s, e) => FormLogin.Buka(this, new FormTambahKasir());
            btnTambahProduk.Click += (s, e) => FormLogin.Buka(this, new FormTambahProduk());

            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    FormLogin.Buka(this, FormLogin.Instance);
            };

            // Tombol filter kategori
            foreach (var btn in tombolFilterKategori)
            {
                string kategoriTarget = btn.Text.Trim();
                btn.Click += (s, e) => SetTombolFilterAktif(btn, kategoriTarget);
            }

            // Tombol filter periode
            btnFilterPeriode.Click += (s, e) =>
            {
                indeksPeriode = (indeksPeriode + 1) % daftarPeriode.Length;
                btnFilterPeriode.Text = daftarPeriode[indeksPeriode];
                halamanAktif = 1;
                TampilkanDataTabel();
            };

            // Aksi utama
            btnCatatBarangMasuk.Click += BtnCatatBarangMasuk_Click;
            btnBatalkanPerubahan.Click += BtnBatalkanPerubahan_Click;

            // Pagination
            btnPrefProduk.Click += (s, e) =>
            {
                if (halamanAktif > 1)
                {
                    halamanAktif--;
                    TampilkanDataTabel();
                }
            };

            btnPage1.Click += (s, e) => { halamanAktif = 1; TampilkanDataTabel(); };
            btnpage2.Click += (s, e) => { halamanAktif = 2; TampilkanDataTabel(); };
            btnPage3.Click += (s, e) => { halamanAktif = 3; TampilkanDataTabel(); };

            btnNextProduk.Click += (s, e) =>
            {
                int totalHal = Math.Max(1, (int)Math.Ceiling((double)AmbilDataTerfilter().Count / DATA_PER_HALAMAN));
                if (halamanAktif < totalHal)
                {
                    halamanAktif++;
                    TampilkanDataTabel();
                }
            };

            // Search bar (menggunakan PlaceholderText bawaan Guna2TextBox)
            txtSearch.TextChanged += (s, e) =>
            {
                halamanAktif = 1;
                TampilkanDataTabel();
            };

            // DataGridView
            dvgRiwayat.CellClick += GridRiwayat_CellClick;
            dvgRiwayat.CellPainting += GridRiwayat_CellPainting;
        }

        private void AturTampilanTabel()
        {
            dvgRiwayat.AllowUserToAddRows = false;
            dvgRiwayat.AllowUserToDeleteRows = false;
            dvgRiwayat.ReadOnly = true;
            dvgRiwayat.RowHeadersVisible = false;
            dvgRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgRiwayat.MultiSelect = false;

            dvgRiwayat.RowTemplate.Height = 52;
            dvgRiwayat.ColumnHeadersHeight = 36;
            dvgRiwayat.EnableHeadersVisualStyles = false;
            dvgRiwayat.BackgroundColor = Color.White;
            dvgRiwayat.GridColor = WarnaBorder;
            dvgRiwayat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dvgRiwayat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            Color headerBg = Color.FromArgb(27, 54, 71);
            Color altBg = Color.FromArgb(247, 250, 251);
            Color selBg = Color.FromArgb(232, 240, 245);

            dvgRiwayat.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
            dvgRiwayat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgRiwayat.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBg;
            dvgRiwayat.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dvgRiwayat.ColumnHeadersDefaultCellStyle.Font = BuatFont(8.2F, FontStyle.Bold);

            dvgRiwayat.DefaultCellStyle.Font = BuatFont(9F, FontStyle.Regular);
            dvgRiwayat.DefaultCellStyle.ForeColor = WarnaTeksGelap;
            dvgRiwayat.DefaultCellStyle.BackColor = Color.White;
            dvgRiwayat.DefaultCellStyle.SelectionBackColor = selBg;
            dvgRiwayat.DefaultCellStyle.SelectionForeColor = WarnaTeksGelap;

            dvgRiwayat.AlternatingRowsDefaultCellStyle.BackColor = altBg;
            dvgRiwayat.AlternatingRowsDefaultCellStyle.ForeColor = WarnaTeksGelap;
            dvgRiwayat.AlternatingRowsDefaultCellStyle.SelectionBackColor = selBg;
            dvgRiwayat.AlternatingRowsDefaultCellStyle.SelectionForeColor = WarnaTeksGelap;

            dvgRiwayat.ThemeStyle.HeaderStyle.BackColor = headerBg;
            dvgRiwayat.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dvgRiwayat.ThemeStyle.RowsStyle.BackColor = Color.White;
            dvgRiwayat.ThemeStyle.RowsStyle.SelectionBackColor = selBg;
            dvgRiwayat.ThemeStyle.RowsStyle.SelectionForeColor = WarnaTeksGelap;
            dvgRiwayat.ThemeStyle.AlternatingRowsStyle.BackColor = altBg;
            dvgRiwayat.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = selBg;
            dvgRiwayat.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = WarnaTeksGelap;
        }

        private void IsiDataAwalFigma()
        {
            daftarRiwayat = new List<RiwayatStokItem>
            {
                new RiwayatStokItem
                {
                    Id = "MVT-0112", TanggalSingkat = "12 Jun", Jam = "10:24",
                    WaktuLengkap = "12 June, 2026, 10:24", Petugas = "Habib (Kasir)",
                    NamaProduk = "Caffe Latte", Kategori = "Coffee", Satuan = "Cup",
                    Jenis = "Keluar", KategoriFilter = "Barang Keluar",
                    Perubahan = -2, StokSebelum = 40, StokSesudah = 38, StokMinimum = 5,
                    Keterangan = "Terjual (TRX-045)", Referensi = "TRX-045",
                    CatatanDetail = "Otomatis dari penjualan"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0111", TanggalSingkat = "12 Jun", Jam = "09:45",
                    WaktuLengkap = "12 June, 2026, 09:45", Petugas = "Habib (Kasir)",
                    NamaProduk = "Chai Tea Latte", Kategori = "Tea", Satuan = "Cup",
                    Jenis = "Keluar", KategoriFilter = "Barang Keluar",
                    Perubahan = -1, StokSebelum = 22, StokSesudah = 21, StokMinimum = 5,
                    Keterangan = "Terjual (TRX-044)", Referensi = "TRX-044",
                    CatatanDetail = "Otomatis dari penjualan"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0110", TanggalSingkat = "12 Jun", Jam = "08:10",
                    WaktuLengkap = "12 June, 2026, 08:10", Petugas = "Admin Gudang",
                    NamaProduk = "Croissant", Kategori = "Snack", Satuan = "Porsi",
                    Jenis = "Masuk", KategoriFilter = "Barang Masuk",
                    Perubahan = 24, StokSebelum = 12, StokSesudah = 36, StokMinimum = 5,
                    Keterangan = "Restock supplier", Referensi = "PO-2026-019",
                    CatatanDetail = "Restock rutin pagi hari"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0109", TanggalSingkat = "11 Jun", Jam = "16:40",
                    WaktuLengkap = "11 June, 2026, 16:40", Petugas = "Habib (Kasir)",
                    NamaProduk = "Dalgona Coffee", Kategori = "Coffee", Satuan = "Cup",
                    Jenis = "Keluar", KategoriFilter = "Penyesuaian",
                    Perubahan = -3, StokSebelum = 3, StokSesudah = 0, StokMinimum = 5,
                    Keterangan = "Rusak / kadaluarsa", Referensi = "ADJ-014",
                    CatatanDetail = "Bahan susu kedaluwarsa"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0108", TanggalSingkat = "11 Jun", Jam = "14:05",
                    WaktuLengkap = "11 June, 2026, 14:05", Petugas = "Admin",
                    NamaProduk = "Cappuccino", Kategori = "Coffee", Satuan = "Cup",
                    Jenis = "Masuk", KategoriFilter = "Produk Baru",
                    Perubahan = 35, StokSebelum = 0, StokSesudah = 35, StokMinimum = 5,
                    Keterangan = "Produk baru ditambahkan", Referensi = "PRD-005",
                    CatatanDetail = "Stok awal menu baru"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0107", TanggalSingkat = "11 Jun", Jam = "11:30",
                    WaktuLengkap = "11 June, 2026, 11:30", Petugas = "Admin",
                    NamaProduk = "Matcha Latte", Kategori = "Tea", Satuan = "Cup",
                    Jenis = "Keluar", KategoriFilter = "Penyesuaian",
                    Perubahan = -5, StokSebelum = 9, StokSesudah = 4, StokMinimum = 5,
                    Keterangan = "Penyesuaian stok", Referensi = "OPN-008",
                    CatatanDetail = "Selisih stock opname mingguan"
                },
                new RiwayatStokItem
                {
                    Id = "MVT-0106", TanggalSingkat = "10 Jun", Jam = "15:20",
                    WaktuLengkap = "10 June, 2026, 15:20", Petugas = "Admin Gudang",
                    NamaProduk = "Caffe Latte", Kategori = "Coffee", Satuan = "Cup",
                    Jenis = "Masuk", KategoriFilter = "Barang Masuk",
                    Perubahan = 30, StokSebelum = 12, StokSesudah = 42, StokMinimum = 5,
                    Keterangan = "Restock supplier", Referensi = "PO-2026-018",
                    CatatanDetail = "Pengiriman biji kopi & susu"
                }
            };
        }

        private List<RiwayatStokItem> AmbilDataTerfilter()
        {
            string keyword = (txtSearch.Text ?? "").Trim().ToLower();

            return daftarRiwayat.Where(r =>
                (filterJenisAktif == "Semua" || r.KategoriFilter.Equals(filterJenisAktif, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(keyword) ||
                 r.Id.ToLower().Contains(keyword) ||
                 r.NamaProduk.ToLower().Contains(keyword) ||
                 r.Kategori.ToLower().Contains(keyword) ||
                 r.Keterangan.ToLower().Contains(keyword))
            ).ToList();
        }

        private void TampilkanDataTabel()
        {
            dvgRiwayat.Rows.Clear();
            var hasilFilter = AmbilDataTerfilter();
            var dataHalaman = hasilFilter
                .Skip((halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            foreach (var r in dataHalaman)
            {
                string jumlahTeks = r.Perubahan > 0 ? $"+{r.Perubahan}" : r.Perubahan.ToString();
                string stokTeks = $"{r.StokSebelum} → {r.StokSesudah}";
                dvgRiwayat.Rows.Add(r.Id, r.TanggalSingkat, r.NamaProduk, r.Jenis, jumlahTeks, stokTeks, r.Keterangan, "Detail");
            }

            int totalCatatan = Math.Max(86, 79 + hasilFilter.Count);
            lblInfoRiwayat.Text = $"Menampilkan {dataHalaman.Count} dari {totalCatatan} catatan";

            PerbaruiTombolHalaman();
        }

        private void PerbaruiTombolHalaman()
        {
            for (int i = 0; i < tombolHalaman.Length; i++)
            {
                var btn = tombolHalaman[i];
                bool aktif = (i + 1) == halamanAktif;
                btn.FillColor = aktif ? WarnaUtama : Color.White;
                btn.BorderColor = aktif ? WarnaUtama : WarnaBorder;
                btn.ForeColor = aktif ? Color.White : WarnaTeksAbu;
                btn.Font = BuatFont(8.5F, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void UpdateKartuStatistik()
        {
            int tambahanMasuk = daftarRiwayat.Where(r => r.Perubahan > 0).Sum(r => r.Perubahan) - 89;
            int tambahanKeluar = daftarRiwayat.Where(r => r.Perubahan < 0).Sum(r => Math.Abs(r.Perubahan)) - 11;

            int totalMasuk = 312 + tambahanMasuk;
            int totalKeluar = 248 + tambahanKeluar;
            int hariIni = 8 + Math.Max(0, daftarRiwayat.Count - 7);
            int menipis = Math.Max(3, daftarRiwayat.Count(r => r.StokSesudah <= r.StokMinimum));

            lblValCard1.Text = $"+{totalMasuk}";
            lblValCard2.Text = $"-{totalKeluar}";
            lblValCard3.Text = hariIni.ToString();
            lblValCard4.Text = $"{menipis} produk";
        }

        private void SetTombolFilterAktif(Guna2Button tombolAktif, string filter)
        {
            filterJenisAktif = filter;
            halamanAktif = 1;

            foreach (var btn in tombolFilterKategori)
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

            TampilkanDataTabel();
        }

        private void TampilkanDetailPerubahan(RiwayatStokItem item)
        {
            if (item == null) return;
            itemTerpilih = item;

            lbldetailID.Text = item.Id;
            lblDetailWaktu.Text = $"Waktu: {item.WaktuLengkap}";
            lblDetailPetugas.Text = $"Petugas: {item.Petugas}";
            lblNamaproduk.Text = item.NamaProduk;
            lblDetailKategori.Text = $"{item.Kategori} • {item.Satuan}";

            bool masuk = item.Jenis == "Masuk";
            Color badgeBg = masuk ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
            Color badgeFg = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
            lblDetailJenis.Text = masuk ? "↓ Masuk" : "↑ Keluar";
            lblDetailJenis.FillColor = badgeBg;
            lblDetailJenis.HoverState.FillColor = badgeBg;
            lblDetailJenis.PressedColor = badgeBg;
            lblDetailJenis.ForeColor = badgeFg;

            lblDetailstokSebelum.Text = item.StokSebelum.ToString();

            lblDeyailPerubahanVal.Text = item.Perubahan > 0 ? $"+{item.Perubahan}" : item.Perubahan.ToString();
            lblDeyailPerubahanVal.ForeColor = item.Perubahan > 0
                ? Color.FromArgb(21, 128, 61)
                : Color.FromArgb(185, 28, 28);

            lblDetailStokSesudah.Text = item.StokSesudah.ToString();
            lblDetailreferensi.Text = item.Referensi;
            lblDetailCatatan.Text = item.CatatanDetail;

            if (item.StokSesudah <= 0)
                lblInfoStokMin.Text = $"Stok minimum {item.StokMinimum}. Stok habis, segera restock!";
            else if (item.StokSesudah <= item.StokMinimum)
                lblInfoStokMin.Text = $"Stok minimum {item.StokMinimum}. Stok mulai menipis!";
            else
                lblInfoStokMin.Text = $"Stok minimum {item.StokMinimum}. Stok masih aman.";
        }

        private void GridRiwayat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idTerpilih = dvgRiwayat.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var item = daftarRiwayat.FirstOrDefault(r => r.Id == idTerpilih);
            if (item != null)
            {
                TampilkanDetailPerubahan(item);
            }
        }

        private void GridRiwayat_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idRow = dvgRiwayat.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var item = daftarRiwayat.FirstOrDefault(r => r.Id == idRow);
            if (item == null) return;

            if (e.ColumnIndex == 1)
            {
                e.PaintBackground(e.CellBounds, true);
                Rectangle topRect = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top + 7, e.CellBounds.Width - 10, 19);
                Rectangle botRect = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top + 26, e.CellBounds.Width - 10, 18);

                using (Font fTop = BuatFont(8.5F, FontStyle.Regular))
                using (Font fBot = BuatFont(7.8F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(e.Graphics, item.TanggalSingkat, fTop,
                        topRect, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(e.Graphics, item.Jam, fBot,
                        botRect, Color.FromArgb(148, 163, 184), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 2)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int iconSize = 28;
                int iconX = e.CellBounds.Left + 6;
                int iconY = e.CellBounds.Top + (e.CellBounds.Height - iconSize) / 2;
                Rectangle iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);

                using (GraphicsPath path = BuatRoundedRect(iconRect, 6))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(120, 82, 58)))
                {
                    e.Graphics.FillPath(bg, path);
                }

                using (Font fEmoji = new Font("Segoe UI Emoji", 9.5F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(e.Graphics, "☕", fEmoji,
                        iconRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                Rectangle textRect = new Rectangle(iconX + iconSize + 10, e.CellBounds.Top,
                    Math.Max(20, e.CellBounds.Width - (iconSize + 20)), e.CellBounds.Height);

                TextRenderer.DrawText(e.Graphics, item.NamaProduk, e.CellStyle.Font,
                    textRect, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 3)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                bool masuk = item.Jenis == "Masuk";
                Color bgBadge = masuk ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
                Color fgBadge = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                string teksBadge = masuk ? "↓ Masuk" : "↑ Keluar";

                int badgeW = Math.Min(78, e.CellBounds.Width - 6);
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

                using (Font fBadge = BuatFont(7.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, teksBadge, fBadge,
                        badgeRect, fgBadge, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 4)
            {
                e.PaintBackground(e.CellBounds, true);
                bool masuk = item.Perubahan > 0;
                Color fgColor = masuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                string teksJumlah = masuk ? $"+{item.Perubahan}" : item.Perubahan.ToString();

                using (Font fJumlah = BuatFont(9F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, teksJumlah, fJumlah,
                        e.CellBounds, fgColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 5)
            {
                e.PaintBackground(e.CellBounds, true);
                string teksSebelum = $"{item.StokSebelum} → ";
                string teksSesudah = item.StokSesudah.ToString();

                using (Font fontNormal = BuatFont(8.5F, FontStyle.Regular))
                using (Font fontBold = BuatFont(8.5F, FontStyle.Bold))
                {
                    Size szSebelum = TextRenderer.MeasureText(teksSebelum, fontNormal);

                    Rectangle rectSebelum = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top, szSebelum.Width, e.CellBounds.Height);
                    Rectangle rectSesudah = new Rectangle(rectSebelum.Right - 4, e.CellBounds.Top, e.CellBounds.Width - szSebelum.Width, e.CellBounds.Height);

                    TextRenderer.DrawText(e.Graphics, teksSebelum, fontNormal, rectSebelum, WarnaTeksAbu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(e.Graphics, teksSesudah, fontBold, rectSesudah, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 7)
            {
                e.PaintBackground(e.CellBounds, true);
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

        private void BtnCatatBarangMasuk_Click(object sender, EventArgs e)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Catat Barang Masuk";
                dialog.Size = new Size(400, 350);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = Color.FromArgb(244, 247, 248);

                Guna2HtmlLabel lbl1 = new Guna2HtmlLabel
                {
                    Text = "Pilih Produk:",
                    Left = 24,
                    Top = 20,
                    Font = BuatFont(9.5F, FontStyle.Bold),
                    ForeColor = WarnaUtama,
                    BackColor = Color.Transparent
                };

                Guna2ComboBox cmbProduk = new Guna2ComboBox
                {
                    Left = 24,
                    Top = 46,
                    Width = 336,
                    Height = 36,
                    BorderColor = WarnaUtama,
                    BorderRadius = 6,
                    FillColor = Color.White,
                    Font = BuatFont(9F),
                    ForeColor = WarnaUtama,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbProduk.Items.AddRange(new object[] { "Caffe Latte", "Chai Tea Latte", "Italian Affogato", "Dalgona Coffee", "Cappuccino", "Croissant", "Matcha Latte" });
                cmbProduk.SelectedIndex = 0;

                Guna2HtmlLabel lbl2 = new Guna2HtmlLabel
                {
                    Text = "Jumlah Masuk:",
                    Left = 24,
                    Top = 94,
                    Font = BuatFont(9.5F, FontStyle.Bold),
                    ForeColor = WarnaUtama,
                    BackColor = Color.Transparent
                };

                NumericUpDown numJumlah = new NumericUpDown
                {
                    Left = 24,
                    Top = 120,
                    Width = 336,
                    Minimum = 1,
                    Maximum = 1000,
                    Value = 10,
                    Font = BuatFont(9.5F)
                };

                Guna2HtmlLabel lbl3 = new Guna2HtmlLabel
                {
                    Text = "Keterangan / Referensi:",
                    Left = 24,
                    Top = 160,
                    Font = BuatFont(9.5F, FontStyle.Bold),
                    ForeColor = WarnaUtama,
                    BackColor = Color.Transparent
                };

                Guna2TextBox txtKet = new Guna2TextBox
                {
                    Left = 24,
                    Top = 186,
                    Width = 336,
                    Height = 36,
                    BorderColor = WarnaUtama,
                    BorderRadius = 6,
                    FillColor = Color.White,
                    Font = BuatFont(9F),
                    ForeColor = WarnaUtama,
                    Text = "Restock supplier"
                };

                Guna2Button btnSimpan = new Guna2Button
                {
                    Text = "Simpan Stok Masuk",
                    Left = 180,
                    Top = 244,
                    Width = 180,
                    Height = 40,
                    BorderRadius = 10,
                    FillColor = WarnaUtama,
                    ForeColor = Color.White,
                    Font = BuatFont(9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    DialogResult = DialogResult.OK
                };

                dialog.Controls.AddRange(new Control[] { lbl1, cmbProduk, lbl2, numJumlah, lbl3, txtKet, btnSimpan });
                dialog.AcceptButton = btnSimpan;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    string namaTerpilih = cmbProduk.SelectedItem.ToString();
                    int jumlahMasuk = (int)numJumlah.Value;
                    var riwayatTerakhir = daftarRiwayat.FirstOrDefault(r => r.NamaProduk == namaTerpilih);
                    int stokAwal = riwayatTerakhir != null ? riwayatTerakhir.StokSesudah : 10;

                    int nomorBaru = 113 + daftarRiwayat.Count;
                    var baru = new RiwayatStokItem
                    {
                        Id = $"MVT-{nomorBaru:D4}",
                        TanggalSingkat = "12 Jun",
                        Jam = DateTime.Now.ToString("HH:mm"),
                        WaktuLengkap = $"12 June, 2026, {DateTime.Now:HH:mm}",
                        Petugas = "Admin Gudang",
                        NamaProduk = namaTerpilih,
                        Kategori = riwayatTerakhir?.Kategori ?? "Coffee",
                        Satuan = riwayatTerakhir?.Satuan ?? "Cup",
                        Jenis = "Masuk",
                        KategoriFilter = "Barang Masuk",
                        Perubahan = jumlahMasuk,
                        StokSebelum = stokAwal,
                        StokSesudah = stokAwal + jumlahMasuk,
                        StokMinimum = 5,
                        Keterangan = string.IsNullOrWhiteSpace(txtKet.Text) ? "Restock supplier" : txtKet.Text.Trim(),
                        Referensi = $"PO-2026-{nomorBaru}",
                        CatatanDetail = "Input manual barang masuk"
                    };

                    daftarRiwayat.Insert(0, baru);
                    halamanAktif = 1;
                    TampilkanDataTabel();
                    UpdateKartuStatistik();
                    TampilkanDetailPerubahan(baru);
                    MessageBox.Show($"Stok {namaTerpilih} berhasil ditambah +{jumlahMasuk}!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnExportLaporan_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Export Laporan Riwayat Stok";
                sfd.Filter = "File CSV (*.csv)|*.csv";
                sfd.FileName = "Laporan_Riwayat_Stok_Caffeku.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("ID,Waktu,Produk,Kategori,Jenis,Perubahan,Stok Sebelum,Stok Sesudah,Keterangan,Referensi,Petugas");
                    foreach (var r in AmbilDataTerfilter())
                    {
                        sb.AppendLine($"{r.Id},\"{r.WaktuLengkap}\",\"{r.NamaProduk}\",{r.Kategori},{r.Jenis},{r.Perubahan},{r.StokSebelum},{r.StokSesudah},\"{r.Keterangan}\",{r.Referensi},\"{r.Petugas}\"");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Laporan riwayat stok berhasil di-export!", "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnBatalkanPerubahan_Click(object sender, EventArgs e)
        {
            if (itemTerpilih == null) return;

            if (MessageBox.Show($"Batalkan catatan mutasi '{itemTerpilih.Id}' ({itemTerpilih.NamaProduk})?",
                "Konfirmasi Pembatalan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                daftarRiwayat.Remove(itemTerpilih);
                TampilkanDataTabel();
                UpdateKartuStatistik();
                if (daftarRiwayat.Count > 0)
                    TampilkanDetailPerubahan(daftarRiwayat[0]);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void lblDetailJenis_Click(object sender, EventArgs e) { }
        private void lblDetailreferensi_Click(object sender, EventArgs e) { }
        private void btnExportLaporan_Click(object sender, EventArgs e) { BtnExportLaporan_Click(sender, e); }
        private void label6_Click(object sender, EventArgs e) { }
        private void lblPageTitle_Click(object sender, EventArgs e) { }
        private void btnRiwayatStok_Click(object sender, EventArgs e) { }

        private void btnCatatBarangKeluar_Click(object sender, EventArgs e)
        {
            var frm = new FormCatatBarangKeluar();
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = this.Location;
            frm.Size = this.Size;
            FormLogin.Buka(this, frm);
        }
    }
}