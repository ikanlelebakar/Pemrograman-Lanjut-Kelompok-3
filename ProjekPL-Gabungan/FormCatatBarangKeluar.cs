using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ProjekPL_Gabungan
{
    public partial class FormCatatBarangKeluar : Form
    {
        public class PenyesuaianItem
        {
            public string Produk { get; set; }
            public string KategoriSatuan { get; set; }
            public int StokSaatIni { get; set; }
            public int JumlahKeluar { get; set; }
            public string Alasan { get; set; }
            public string Tanggal { get; set; }
        }

        private List<PenyesuaianItem> daftarPenyesuaian = new List<PenyesuaianItem>();
        private Guna2Button[] tombolAlasan;
        private Guna2Button[] tombolHalaman;
        private Guna2PictureBox picPreview;
        private string gambarTerpilihPath = "";
        private string alasanAktif = "Rusak";
        private int halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 7;
        private bool sudahDimuat = false;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeksGelap = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaTeksAbu = Color.FromArgb(100, 116, 139);

        public FormCatatBarangKeluar()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            tombolAlasan = new[] { button5, button6, button3, button2, button4 };
            tombolHalaman = new[] { btnPage1, btnpage2, btnPage3 };

            SiapkanDropzoneDanPreview();
            HubungkanSemuaEvent();

            this.Load += FormCatatBarangKeluar_Load;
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

        private void FormCatatBarangKeluar_Load(object sender, EventArgs e)
        {
            if (sudahDimuat) return;
            sudahDimuat = true;

            AturTampilanTabel();
            IsiDataAwal();
            TampilkanDataTabel();
            PerbaruiPreviewStok();
        }

        private void HubungkanSemuaEvent()
        {
            // Navigasi sidebar
            btnDashboard.Click += (s, e) => FormLogin.Buka(this, new FormDashboard());
            btnAddKasir.Click += (s, e) => FormLogin.Buka(this, new FormTambahKasir());
            btnTambahProduk.Click += (s, e) => FormLogin.Buka(this, new FormTambahProduk());
            btnRiwayatStok.Click += (s, e) => FormLogin.Buka(this, new FormRiwayatStok());
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    FormLogin.Buka(this, FormLogin.Instance);
            };

            // Tombol chip alasan
            foreach (var btn in tombolAlasan)
            {
                string alasanTarget = btn.Text.Trim();
                btn.Click += (s, e) => SetTombolAlasanAktif(btn, alasanTarget);
            }

            // Stepper pengurangan jumlah ("-")
            label5.Click += (s, e) =>
            {
                int jumlah = AmbilAngka(textBox3.Text, 1);
                if (jumlah > 1)
                {
                    textBox3.Text = (jumlah - 1).ToString();
                    PerbaruiPreviewStok();
                }
            };

            // Pencarian
            txtSearch.TextChanged += (s, e) =>
            {
                halamanAktif = 1;
                TampilkanDataTabel();
            };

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

            // DataGridView
            dgvProduk.CellClick += DgvProduk_CellClick;
            dgvProduk.CellPainting += DgvProduk_CellPainting;
        }

        private void SiapkanDropzoneDanPreview()
        {
            panel2.AllowDrop = true;
            panel2.Cursor = Cursors.Hand;
            panel2.DragEnter += Dropzone_DragEnter;
            panel2.DragDrop += Dropzone_DragDrop;
            panel2.Click += Dropzone_Click;

            foreach (Control child in panel2.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += Dropzone_Click;
            }

            picPreview = new Guna2PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false,
                AllowDrop = true,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(244, 248, 250),
                BorderRadius = 10
            };
            picPreview.DragEnter += Dropzone_DragEnter;
            picPreview.DragDrop += Dropzone_DragDrop;
            picPreview.Click += Dropzone_Click;

            panel2.Controls.Add(picPreview);
            picPreview.BringToFront();
        }

        private void Dropzone_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Foto Bukti";
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    MuatGambarBukti(ofd.FileName);
                }
            }
        }

        private void Dropzone_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0 && CekFormatGambarValid(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void Dropzone_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                MuatGambarBukti(files[0]);
            }
        }

        private bool CekFormatGambarValid(string path)
        {
            string ext = Path.GetExtension(path)?.ToLower() ?? "";
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        private void MuatGambarBukti(string filePath)
        {
            if (!File.Exists(filePath)) return;

            if (!CekFormatGambarValid(filePath))
            {
                MessageBox.Show("Format gambar harus JPG atau PNG!", "Format Tidak Didukung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FileInfo info = new FileInfo(filePath);
            if (info.Length > 2 * 1024 * 1024)
            {
                MessageBox.Show("Ukuran file gambar maksimal 2 MB!", "Ukuran Terlalu Besar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    Image loaded = Image.FromStream(ms);
                    picPreview.Image = new Bitmap(loaded);
                    picPreview.Visible = true;
                    picPreview.BringToFront();
                    gambarTerpilihPath = filePath;
                }
            }
            catch
            {
                MessageBox.Show("Gagal memuat file gambar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturTampilanTabel()
        {
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AllowUserToDeleteRows = false;
            dgvProduk.ReadOnly = true;
            dgvProduk.RowHeadersVisible = false;
            dgvProduk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.MultiSelect = false;
            dgvProduk.EnableHeadersVisualStyles = false;
            dgvProduk.ColumnHeadersHeight = 36;
            dgvProduk.RowTemplate.Height = 46;
            dgvProduk.GridColor = WarnaBorder;
            dgvProduk.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void IsiDataAwal()
        {
            daftarPenyesuaian = new List<PenyesuaianItem>
            {
                new PenyesuaianItem { Produk = "Caffe Latte", KategoriSatuan = "Coffee - Cup", StokSaatIni = 38, JumlahKeluar = 3, Alasan = "Rusak", Tanggal = "12 Jun 2026" },
                new PenyesuaianItem { Produk = "Dalgona Coffee", KategoriSatuan = "Coffee - Cup", StokSaatIni = 3, JumlahKeluar = 3, Alasan = "Kadaluarsa", Tanggal = "11 Jun 2026" },
                new PenyesuaianItem { Produk = "Matcha Latte", KategoriSatuan = "Tea - Cup", StokSaatIni = 9, JumlahKeluar = 5, Alasan = "Koreksi Stok", Tanggal = "11 Jun 2026" },
                new PenyesuaianItem { Produk = "Croissant", KategoriSatuan = "Snack - Porsi", StokSaatIni = 16, JumlahKeluar = 2, Alasan = "Rusak", Tanggal = "10 Jun 2026" },
                new PenyesuaianItem { Produk = "Chai Tea Latte", KategoriSatuan = "Tea - Cup", StokSaatIni = 22, JumlahKeluar = 1, Alasan = "Hilang", Tanggal = "10 Jun 2026" },
                new PenyesuaianItem { Produk = "Cappuccino", KategoriSatuan = "Coffee - Cup", StokSaatIni = 35, JumlahKeluar = 2, Alasan = "Koreksi Stok", Tanggal = "09 Jun 2026" },
                new PenyesuaianItem { Produk = "Italian Affogato", KategoriSatuan = "Dessert - Porsi", StokSaatIni = 8, JumlahKeluar = 2, Alasan = "Kadaluarsa", Tanggal = "08 Jun 2026" }
            };
        }

        private List<PenyesuaianItem> AmbilDataTerfilter()
        {
            string keyword = (txtSearch.Text ?? "").Trim().ToLower();
            return daftarPenyesuaian.Where(p =>
                string.IsNullOrEmpty(keyword) ||
                p.Produk.ToLower().Contains(keyword) ||
                p.Alasan.ToLower().Contains(keyword) ||
                p.Tanggal.ToLower().Contains(keyword)
            ).ToList();
        }

        private void TampilkanDataTabel()
        {
            dgvProduk.Rows.Clear();
            var hasilFilter = AmbilDataTerfilter();
            var dataHalaman = hasilFilter
                .Skip((halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            foreach (var item in dataHalaman)
            {
                dgvProduk.Rows.Add(item.Produk, $"-{item.JumlahKeluar}", item.Alasan, item.Tanggal);
            }

            int totalDisplay = string.IsNullOrWhiteSpace(txtSearch.Text) ? 36 : hasilFilter.Count;
            lblInfoProduk.Text = $"Menampilkan {dataHalaman.Count} dari {totalDisplay} produk";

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

        private void SetTombolAlasanAktif(Guna2Button tombolTerpilih, string alasan)
        {
            alasanAktif = alasan;
            foreach (var btn in tombolAlasan)
            {
                btn.FillColor = Color.White;
                btn.BorderColor = WarnaBorder;
                btn.ForeColor = WarnaTeksAbu;
                btn.Font = BuatFont(8.5F, FontStyle.Regular);
            }

            if (tombolTerpilih != null)
            {
                tombolTerpilih.FillColor = WarnaUtama;
                tombolTerpilih.BorderColor = WarnaUtama;
                tombolTerpilih.ForeColor = Color.White;
                tombolTerpilih.Font = BuatFont(8.5F, FontStyle.Bold);
            }
        }

        private int AmbilAngka(string teks, int defaultVal)
        {
            return int.TryParse((teks ?? "").Trim(), out int hasil) ? hasil : defaultVal;
        }

        private void PerbaruiPreviewStok()
        {
            int stokSebelum = AmbilAngka(textBox1.Text, 38);
            int jumlahKeluar = AmbilAngka(textBox3.Text, 3);
            int stokSetelah = Math.Max(0, stokSebelum - jumlahKeluar);

            label11.Text = stokSebelum.ToString();
            label12.Text = stokSetelah.ToString();
        }

        private void DgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string namaProduk = dgvProduk.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var item = daftarPenyesuaian.FirstOrDefault(p => p.Produk == namaProduk);
            if (item == null) return;

            textBox2.Text = item.Produk;
            textBox1.Text = item.StokSaatIni.ToString();
            textBox3.Text = item.JumlahKeluar.ToString();
            label7.Text = item.Produk;
            label8.Text = item.KategoriSatuan;

            var btnAlasan = tombolAlasan.FirstOrDefault(b => b.Text.Equals(item.Alasan, StringComparison.OrdinalIgnoreCase));
            if (btnAlasan != null)
                SetTombolAlasanAktif(btnAlasan, item.Alasan);

            PerbaruiPreviewStok();
        }

        private void DgvProduk_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                string namaProduk = e.Value?.ToString() ?? "";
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

                TextRenderer.DrawText(e.Graphics, namaProduk, e.CellStyle.Font,
                    textRect, WarnaTeksGelap, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 1)
            {
                e.PaintBackground(e.CellBounds, true);
                string teksJumlah = e.Value?.ToString() ?? "";
                using (Font fJumlah = BuatFont(9F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, teksJumlah, fJumlah,
                        e.CellBounds, Color.FromArgb(185, 28, 28), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
            }
            else if (e.ColumnIndex == 2)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                string alasan = e.Value?.ToString() ?? "";
                Color bgBadge = Color.FromArgb(254, 226, 226);
                Color fgBadge = Color.FromArgb(185, 28, 28);

                if (alasan.Equals("Koreksi Stok", StringComparison.OrdinalIgnoreCase))
                {
                    bgBadge = Color.FromArgb(224, 242, 254);
                    fgBadge = Color.FromArgb(3, 105, 161);
                }
                else if (alasan.Equals("Kadaluarsa", StringComparison.OrdinalIgnoreCase) || alasan.Equals("Hilang", StringComparison.OrdinalIgnoreCase))
                {
                    bgBadge = Color.FromArgb(254, 243, 199);
                    fgBadge = Color.FromArgb(180, 83, 9);
                }

                int badgeW = Math.Min(104, e.CellBounds.Width - 10);
                int badgeH = 24;
                Rectangle badgeRect = new Rectangle(
                    e.CellBounds.Left + 4,
                    e.CellBounds.Top + (e.CellBounds.Height - badgeH) / 2,
                    badgeW, badgeH);

                using (GraphicsPath path = BuatRoundedRect(badgeRect, 12))
                using (SolidBrush b = new SolidBrush(bgBadge))
                {
                    e.Graphics.FillPath(b, path);
                }

                using (Font fBadge = BuatFont(7.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, alasan, fBadge,
                        badgeRect, fgBadge, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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

        // ================= EVENT BAWAAN DESIGNER & NAVIGASI =================

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(1, 1, panel2.Width - 3, panel2.Height - 3);
            using (GraphicsPath path = BuatRoundedRect(rect, 10))
            using (Pen dashPen = new Pen(Color.FromArgb(157, 182, 195), 2f))
            {
                dashPen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawPath(dashPen, path);
            }
        }

        private void lblDeskripsi_Click(object sender, EventArgs e) { }
        private void lblIdProduk_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e)
        {
            int stokSaatIni = AmbilAngka(textBox1.Text, 38);
            int jumlah = AmbilAngka(textBox3.Text, 1);
            if (jumlah < stokSaatIni)
            {
                textBox3.Text = (jumlah + 1).ToString();
                PerbaruiPreviewStok();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FormRiwayatStok();
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = this.Location;
            frm.Size = this.Size;
            FormLogin.Buka(this, frm);
        }
    }
}