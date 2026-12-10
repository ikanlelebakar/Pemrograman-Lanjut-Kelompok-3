using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ProjekPL_Gabungan
{
    public partial class FormTambahProduk : Form
    {
        public class ProdukItem
        {
            public string Id { get; set; }
            public string Nama { get; set; }
            public string Kategori { get; set; }
            public string Satuan { get; set; }
            public decimal Harga { get; set; }
            public int Stok { get; set; }
            public int StokMinimum { get; set; }
            public string Status { get; set; }
            public string Deskripsi { get; set; }
            public string GambarPath { get; set; }
        }

        private List<ProdukItem> daftarProduk = new List<ProdukItem>();
        private Dictionary<string, Image> cacheGambar = new Dictionary<string, Image>();
        private string kategoriAktif = "Semua";
        private string gambarTerpilihPath = "";
        private Guna2PictureBox picPreview;
        private bool sudahDimuat = false;
        private int halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 7;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaTeks = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaMuted = Color.FromArgb(100, 116, 139);

        public FormTambahProduk()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            SiapkanDropzoneDanPreview();
            HubungkanSemuaEvent();

            this.Load += FormTambahProduk_Load;
            this.FormClosed += (s, e) =>
            {
                if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
                    FormLogin.Instance.Show();
            };
        }

        private void SiapkanDropzoneDanPreview()
        {
            panel2.AllowDrop = true;
            panel2.Cursor = Cursors.Hand;
            panel2.DragEnter += Dropzone_DragEnter;
            panel2.DragDrop += Dropzone_DragDrop;
            panel2.Click += BtnImportGambar_Click;

            foreach (Control child in panel2.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += BtnImportGambar_Click;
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
            picPreview.Click += BtnImportGambar_Click;

            panel2.Controls.Add(picPreview);
            picPreview.BringToFront();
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
                MuatGambarKeForm(files[0]);
            }
        }

        private bool CekFormatGambarValid(string path)
        {
            string ext = Path.GetExtension(path)?.ToLower() ?? "";
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        private void MuatGambarKeForm(string filePath)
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

            Image img = AmbilGambarAman(filePath);
            if (img != null)
            {
                gambarTerpilihPath = filePath;
                if (picPreview != null)
                {
                    picPreview.Image = img;
                    picPreview.Visible = true;
                    picPreview.BringToFront();
                }
            }
        }

        private Image AmbilGambarAman(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;

            if (cacheGambar.TryGetValue(path, out Image cached))
                return cached;

            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    Image loaded = Image.FromStream(ms);
                    Image copy = new Bitmap(loaded);
                    cacheGambar[path] = copy;
                    return copy;
                }
            }
            catch
            {
                return null;
            }
        }

        private void HubungkanSemuaEvent()
        {
            btnImportGambar.Click += BtnImportGambar_Click;
            btnTambah.Click += BtnTambah_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnHapus.Click += BtnHapus_Click;
            btnBersihkan.Click += BtnBersihkan_Click;

            btnFilterCoffee.Click += (s, e) => SetTombolFilterAktif(btnFilterCoffee, "Coffee");
            btnFilterTea.Click += (s, e) => SetTombolFilterAktif(btnFilterTea, "Tea");
            btnFilterDessert.Click += (s, e) => SetTombolFilterAktif(btnFilterDessert, "Dessert");
            btnFilterSnack.Click += (s, e) => SetTombolFilterAktif(btnFilterSnack, "Snack");

            txtSearch.TextChanged += (s, e) =>
            {
                halamanAktif = 1;
                TampilkanDataTabel();
            };

            dgvProduk.CellClick += DgvProduk_CellClick;
            dgvProduk.CellPainting += DgvProduk_CellPainting;

            btnDashboard.Click += (s, e) => FormLogin.Buka(this, new FormDashboard());
            btnAddKasir.Click += (s, e) => FormLogin.Buka(this, new FormTambahKasir());
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    FormLogin.Buka(this, FormLogin.Instance);
            };
        }

        private void FormTambahProduk_Load(object sender, EventArgs e)
        {
            if (sudahDimuat) return;
            sudahDimuat = true;

            SiapkanKontrolInput();
            AturTampilanTabel();
            IsiDataAwalFigma();
            TampilkanDataTabel();
            UpdateKartuStatistik();
            BersihkanForm();
        }

        private void SiapkanKontrolInput()
        {
            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(new object[] { "Coffee", "Tea", "Dessert", "Snack" });
            cmbKategori.SelectedIndex = 0;

            cmbSatuan.Items.Clear();
            cmbSatuan.Items.AddRange(new object[] { "Cup", "Porsi", "Botol", "Pack" });
            cmbSatuan.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Tersedia", "Menipis", "Habis" });
            cmbStatus.SelectedIndex = 0;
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
            dgvProduk.ColumnHeadersHeight = 32;
            dgvProduk.RowTemplate.Height = 46;
            dgvProduk.GridColor = WarnaBorder;
            dgvProduk.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void IsiDataAwalFigma()
        {
            daftarProduk = new List<ProdukItem>
            {
                new ProdukItem { Id = "PRD-001", Nama = "Caffe Latte", Kategori = "Coffee", Satuan = "Cup", Harga = 25000, Stok = 40, StokMinimum = 5, Status = "Tersedia", Deskripsi = "Espresso dengan susu steamed lembut." },
                new ProdukItem { Id = "PRD-002", Nama = "Chai Tea Latte", Kategori = "Tea", Satuan = "Cup", Harga = 21000, Stok = 22, StokMinimum = 5, Status = "Tersedia", Deskripsi = "Teh rempah hangat dengan susu creamy." },
                new ProdukItem { Id = "PRD-003", Nama = "Italian Affogato", Kategori = "Dessert", Satuan = "Porsi", Harga = 28000, Stok = 6, StokMinimum = 6, Status = "Menipis", Deskripsi = "Es krim vanilla disiram espresso panas." },
                new ProdukItem { Id = "PRD-004", Nama = "Dalgona Coffee", Kategori = "Coffee", Satuan = "Cup", Harga = 27000, Stok = 0, StokMinimum = 5, Status = "Habis", Deskripsi = "Kopi kocok lembut di atas susu dingin." },
                new ProdukItem { Id = "PRD-005", Nama = "Cappuccino", Kategori = "Coffee", Satuan = "Cup", Harga = 24000, Stok = 35, StokMinimum = 5, Status = "Tersedia", Deskripsi = "Espresso dengan foam susu tebal." },
                new ProdukItem { Id = "PRD-006", Nama = "Croissant", Kategori = "Snack", Satuan = "Porsi", Harga = 18000, Stok = 12, StokMinimum = 5, Status = "Tersedia", Deskripsi = "Pastry renyah berlapis mentega." },
                new ProdukItem { Id = "PRD-007", Nama = "Matcha Latte", Kategori = "Tea", Satuan = "Cup", Harga = 26000, Stok = 4, StokMinimum = 5, Status = "Menipis", Deskripsi = "Matcha premium Jepang dengan susu segar." }
            };
        }

        private string HitungStatusOtomatis(int stok, int stokMin)
        {
            if (stok <= 0) return "Habis";
            if (stok <= stokMin) return "Menipis";
            return "Tersedia";
        }

        private List<ProdukItem> AmbilDataTerfilter()
        {
            string keyword = (txtSearch.Text ?? "").Trim().ToLower();

            return daftarProduk.Where(p =>
                (kategoriAktif == "Semua" || p.Kategori.Equals(kategoriAktif, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(keyword) ||
                 p.Id.ToLower().Contains(keyword) ||
                 p.Nama.ToLower().Contains(keyword) ||
                 p.Kategori.ToLower().Contains(keyword))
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

            foreach (var p in dataHalaman)
            {
                string hargaFormat = "Rp " + p.Harga.ToString("N0", new CultureInfo("id-ID"));
                dgvProduk.Rows.Add(p.Id, p.Nama, p.Kategori, hargaFormat, p.Stok, p.Status, "Hapus");
            }

            lblInfoProduk.Text = $"Menampilkan {dataHalaman.Count} dari {hasilFilter.Count} produk";
            PerbaruiTampilanTombolHalaman();
        }

        private void PerbaruiTampilanTombolHalaman()
        {
            Guna2Button[] tombolHal = { btnPage1, btnpage2, btnPage3 };
            for (int i = 0; i < tombolHal.Length; i++)
            {
                bool aktif = (i + 1) == halamanAktif;
                tombolHal[i].FillColor = aktif ? WarnaUtama : Color.White;
                tombolHal[i].BorderColor = aktif ? WarnaUtama : WarnaBorder;
                tombolHal[i].ForeColor = aktif ? Color.White : WarnaMuted;
            }
        }

        private void UpdateKartuStatistik()
        {
            int total = daftarProduk.Count;
            int tersedia = daftarProduk.Count(p => p.Status == "Tersedia");
            int menipis = daftarProduk.Count(p => p.Status == "Menipis");
            int habis = daftarProduk.Count(p => p.Status == "Habis");

            lblValCard1.Text = total.ToString();
            lblValCard2.Text = tersedia.ToString();
            lblValCard3.Text = menipis.ToString();
            lblValCard4.Text = habis.ToString();
        }

        private string BuatIdBaru()
        {
            int maxNomor = 0;
            foreach (var p in daftarProduk)
            {
                if (p.Id.StartsWith("PRD-") && int.TryParse(p.Id.Substring(4), out int num))
                {
                    if (num > maxNomor) maxNomor = num;
                }
            }
            return $"PRD-{(maxNomor + 1):D3}";
        }

        private void BersihkanForm()
        {
            txtIdProduk.Text = BuatIdBaru();
            txtNamaProduk.Text = "";
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbSatuan.Items.Count > 0) cmbSatuan.SelectedIndex = 0;
            txtHarga.Text = "0";
            txtStokAwal.Text = "0";
            txtStokMinimum.Text = "5";
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            txtDeskripsi.Text = "";

            gambarTerpilihPath = "";
            if (picPreview != null)
            {
                picPreview.Image = null;
                picPreview.Visible = false;
            }
            dgvProduk.ClearSelection();
        }

        private void BtnImportGambar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Gambar Produk";
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    MuatGambarKeForm(ofd.FileName);
                }
            }
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNamaProduk.Text))
            {
                MessageBox.Show("Nama produk wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamaProduk.Focus();
                return;
            }

            string idBaru = !string.IsNullOrWhiteSpace(txtIdProduk.Text)
                ? txtIdProduk.Text.Trim()
                : BuatIdBaru();

            if (daftarProduk.Any(p => p.Id.Equals(idBaru, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"ID Produk '{idBaru}' sudah digunakan. Silakan ubah ID Produk atau klik Bersihkan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIdProduk.Focus();
                return;
            }

            decimal.TryParse((txtHarga.Text ?? "0").Replace(".", "").Replace(",", ""), out decimal harga);
            int.TryParse(txtStokAwal.Text ?? "0", out int stok);
            int.TryParse(txtStokMinimum.Text ?? "5", out int stokMin);
            string status = HitungStatusOtomatis(stok, stokMin);

            daftarProduk.Add(new ProdukItem
            {
                Id = idBaru,
                Nama = txtNamaProduk.Text.Trim(),
                Kategori = cmbKategori.Text ?? "Coffee",
                Satuan = cmbSatuan.Text ?? "Cup",
                Harga = harga,
                Stok = stok,
                StokMinimum = stokMin,
                Status = status,
                Deskripsi = (txtDeskripsi.Text ?? "").Trim(),
                GambarPath = gambarTerpilihPath
            });

            TampilkanDataTabel();
            UpdateKartuStatistik();
            BersihkanForm();
            MessageBox.Show("Produk berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            string idTarget = (txtIdProduk.Text ?? "").Trim();
            var produk = daftarProduk.FirstOrDefault(p => p.Id.Equals(idTarget, StringComparison.OrdinalIgnoreCase));
            if (produk == null)
            {
                MessageBox.Show("Klik salah satu produk di tabel terlebih dahulu untuk di-update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNamaProduk.Text))
            {
                MessageBox.Show("Nama produk tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse((txtHarga.Text ?? "0").Replace(".", "").Replace(",", ""), out decimal harga);
            int.TryParse(txtStokAwal.Text ?? "0", out int stok);
            int.TryParse(txtStokMinimum.Text ?? "5", out int stokMin);

            produk.Nama = txtNamaProduk.Text.Trim();
            produk.Kategori = cmbKategori.Text ?? produk.Kategori;
            produk.Satuan = cmbSatuan.Text ?? produk.Satuan;
            produk.Harga = harga;
            produk.Stok = stok;
            produk.StokMinimum = stokMin;
            produk.Status = HitungStatusOtomatis(stok, stokMin);
            produk.Deskripsi = (txtDeskripsi.Text ?? "").Trim();
            if (!string.IsNullOrEmpty(gambarTerpilihPath)) produk.GambarPath = gambarTerpilihPath;

            TampilkanDataTabel();
            UpdateKartuStatistik();
            BersihkanForm();
            MessageBox.Show("Data produk berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            string idTarget = (txtIdProduk.Text ?? "").Trim();
            var produk = daftarProduk.FirstOrDefault(p => p.Id.Equals(idTarget, StringComparison.OrdinalIgnoreCase));
            if (produk == null)
            {
                MessageBox.Show("Pilih produk dari tabel yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Yakin ingin menghapus '{produk.Nama}'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                daftarProduk.Remove(produk);
                TampilkanDataTabel();
                UpdateKartuStatistik();
                BersihkanForm();
            }
        }

        private void BtnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void SetTombolFilterAktif(Guna2Button tombolAktif, string kategori)
        {
            kategoriAktif = kategori;
            halamanAktif = 1;

            Guna2Button[] semuaFilter = { btnFilterSemua, btnFilterCoffee, btnFilterTea, btnFilterDessert, btnFilterSnack };
            foreach (var btn in semuaFilter)
            {
                btn.FillColor = Color.White;
                btn.BorderColor = WarnaBorder;
                btn.ForeColor = WarnaMuted;
            }

            if (tombolAktif != null)
            {
                tombolAktif.FillColor = WarnaUtama;
                tombolAktif.BorderColor = WarnaUtama;
                tombolAktif.ForeColor = Color.White;
            }

            TampilkanDataTabel();
        }

        private void DgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string idTerpilih = dgvProduk.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var produk = daftarProduk.FirstOrDefault(p => p.Id == idTerpilih);
            if (produk == null) return;

            txtIdProduk.Text = produk.Id;
            txtNamaProduk.Text = produk.Nama;
            cmbKategori.Text = produk.Kategori;
            cmbSatuan.Text = produk.Satuan;
            txtHarga.Text = produk.Harga.ToString("0");
            txtStokAwal.Text = produk.Stok.ToString();
            txtStokMinimum.Text = produk.StokMinimum.ToString();
            cmbStatus.Text = produk.Status;
            txtDeskripsi.Text = produk.Deskripsi ?? "";

            gambarTerpilihPath = produk.GambarPath ?? "";
            if (picPreview != null)
            {
                Image img = AmbilGambarAman(gambarTerpilihPath);
                if (img != null)
                {
                    picPreview.Image = img;
                    picPreview.Visible = true;
                    picPreview.BringToFront();
                }
                else
                {
                    picPreview.Image = null;
                    picPreview.Visible = false;
                }
            }

            if (e.ColumnIndex == dgvProduk.Columns.Count - 1)
            {
                BtnHapus_Click(sender, EventArgs.Empty);
            }
        }

        private void DgvProduk_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 1)
            {
                e.PaintBackground(e.CellBounds, true);

                string idRow = dgvProduk.Rows[e.RowIndex].Cells[0].Value?.ToString();
                string namaProduk = e.Value?.ToString() ?? "";
                var produk = daftarProduk.FirstOrDefault(p => p.Id == idRow);

                int thumbSize = 28;
                int thumbX = e.CellBounds.Left + 6;
                int thumbY = e.CellBounds.Top + (e.CellBounds.Height - thumbSize) / 2;
                Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbSize, thumbSize);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Image imgProduk = (produk != null) ? AmbilGambarAman(produk.GambarPath) : null;

                if (imgProduk != null)
                {
                    using (GraphicsPath clipPath = BuatRoundedRect(thumbRect, 6))
                    {
                        Region oldClip = e.Graphics.Clip;
                        e.Graphics.SetClip(clipPath);
                        e.Graphics.DrawImage(imgProduk, thumbRect);
                        e.Graphics.Clip = oldClip;
                    }
                    using (Pen borderPen = new Pen(WarnaBorder, 1))
                    using (GraphicsPath borderPath = BuatRoundedRect(thumbRect, 6))
                    {
                        e.Graphics.DrawPath(borderPen, borderPath);
                    }
                }
                else
                {
                    using (GraphicsPath path = BuatRoundedRect(thumbRect, 6))
                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    {
                        e.Graphics.FillPath(bg, path);
                    }
                    TextRenderer.DrawText(e.Graphics, "☕", new Font("Segoe UI Emoji", 9.5F, FontStyle.Regular),
                        thumbRect, WarnaMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                Rectangle textRect = new Rectangle(
                    thumbX + thumbSize + 6,
                    e.CellBounds.Top,
                    Math.Max(20, e.CellBounds.Width - (thumbSize + 16)),
                    e.CellBounds.Height);

                TextRenderer.DrawText(e.Graphics, namaProduk, e.CellStyle.Font, textRect,
                    WarnaTeks, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 4)
            {
                e.PaintBackground(e.CellBounds, true);
                int stok = Convert.ToInt32(e.Value ?? 0);
                string status = dgvProduk.Rows[e.RowIndex].Cells[5].Value?.ToString() ?? "Tersedia";

                Color barColor = Color.FromArgb(34, 197, 94);
                if (status == "Menipis") barColor = Color.FromArgb(234, 179, 8);
                else if (status == "Habis") barColor = Color.FromArgb(239, 68, 68);

                int barMaxW = Math.Max(26, e.CellBounds.Width - 38);
                int barH = 5;
                int barX = e.CellBounds.Left + 6;
                int barY = e.CellBounds.Top + (e.CellBounds.Height - barH) / 2;

                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
                    e.Graphics.FillRectangle(bgBrush, barX, barY, barMaxW, barH);

                int fillW = Math.Min(barMaxW, (int)(barMaxW * (Math.Min(stok, 40) / 40.0)));
                if (stok > 0 && fillW < 6) fillW = 6;
                using (SolidBrush fgBrush = new SolidBrush(barColor))
                    e.Graphics.FillRectangle(fgBrush, barX, barY, fillW, barH);

                TextRenderer.DrawText(e.Graphics, stok.ToString(), e.CellStyle.Font,
                    new Rectangle(barX + barMaxW + 5, e.CellBounds.Top, 30, e.CellBounds.Height),
                    WarnaTeks, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 5)
            {
                e.PaintBackground(e.CellBounds, true);
                string status = e.Value?.ToString() ?? "Tersedia";

                Color bgBadge = Color.FromArgb(209, 250, 229);
                Color fgBadge = Color.FromArgb(21, 128, 61);
                if (status == "Menipis")
                {
                    bgBadge = Color.FromArgb(254, 243, 199);
                    fgBadge = Color.FromArgb(180, 83, 9);
                }
                else if (status == "Habis")
                {
                    bgBadge = Color.FromArgb(254, 226, 226);
                    fgBadge = Color.FromArgb(185, 28, 28);
                }

                int badgeW = Math.Min(80, e.CellBounds.Width - 6);
                int badgeH = 24;
                Rectangle rect = new Rectangle(
                    e.CellBounds.Left + (e.CellBounds.Width - badgeW) / 2,
                    e.CellBounds.Top + (e.CellBounds.Height - badgeH) / 2,
                    badgeW, badgeH);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = BuatRoundedRect(rect, 12))
                using (SolidBrush b = new SolidBrush(bgBadge))
                {
                    e.Graphics.FillPath(b, path);
                }

                TextRenderer.DrawText(e.Graphics, "● " + status, new Font("Poppins", 7.5F, FontStyle.Bold),
                    rect, fgBadge, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 6)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int boxSize = 28;
                int boxX = e.CellBounds.Left + (e.CellBounds.Width - boxSize) / 2;
                int boxY = e.CellBounds.Top + (e.CellBounds.Height - boxSize) / 2;
                Rectangle boxRect = new Rectangle(boxX, boxY, boxSize, boxSize);

                using (GraphicsPath boxPath = BuatRoundedRect(boxRect, 7))
                using (SolidBrush bgBrush = new SolidBrush(Color.White))
                using (Pen borderPen = new Pen(Color.FromArgb(228, 174, 174), 1.4f))
                {
                    e.Graphics.FillPath(bgBrush, boxPath);
                    e.Graphics.DrawPath(borderPen, boxPath);
                }

                int cx = boxX + boxSize / 2;
                int cy = boxY + boxSize / 2;
                using (Pen trashPen = new Pen(Color.FromArgb(217, 65, 65), 1.6f))
                {
                    trashPen.StartCap = LineCap.Round;
                    trashPen.EndCap = LineCap.Round;
                    trashPen.LineJoin = LineJoin.Round;

                    e.Graphics.DrawRectangle(trashPen, cx - 2, cy - 6, 4, 2);
                    e.Graphics.DrawLine(trashPen, cx - 6, cy - 4, cx + 6, cy - 4);
                    Point[] bodyPoints = new Point[]
                    {
                        new Point(cx - 4, cy - 4),
                        new Point(cx - 3, cy + 5),
                        new Point(cx + 3, cy + 5),
                        new Point(cx + 4, cy - 4)
                    };
                    e.Graphics.DrawLines(trashPen, bodyPoints);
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

        private void lblTotalProduk_Click(object sender, EventArgs e) { }
        private void dgvProduk_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblInfoProduk_Click(object sender, EventArgs e) { }

        private void btnFilterSemua_Click(object sender, EventArgs e)
        {
            SetTombolFilterAktif(btnFilterSemua, "Semua");
        }

        private void btnPage1_Click(object sender, EventArgs e)
        {
            halamanAktif = 1;
            TampilkanDataTabel();
        }

        private void btnpage2_Click(object sender, EventArgs e)
        {
            halamanAktif = 2;
            TampilkanDataTabel();
        }

        private void btnPage3_Click(object sender, EventArgs e)
        {
            halamanAktif = 3;
            TampilkanDataTabel();
        }

        private void btnNextProduk_Click(object sender, EventArgs e)
        {
            int totalData = AmbilDataTerfilter().Count;
            int totalHalaman = Math.Max(1, (int)Math.Ceiling((double)totalData / DATA_PER_HALAMAN));
            if (halamanAktif < totalHalaman)
            {
                halamanAktif++;
                TampilkanDataTabel();
            }
        }

        private void btnPrefProduk_Click(object sender, EventArgs e)
        {
            if (halamanAktif > 1)
            {
                halamanAktif--;
                TampilkanDataTabel();
            }
        }

        private void btnRiwayatStok_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormRiwayatStok());
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void btnTambahProduk_Click(object sender, EventArgs e) { }
    }
}
