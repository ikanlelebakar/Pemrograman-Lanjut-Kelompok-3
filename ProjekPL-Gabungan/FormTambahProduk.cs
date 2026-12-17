using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormTambahProduk : Form
    {
        private readonly ProdukService _produkService = new ProdukService();
        private List<KategoriMenu> _daftarKategori = new List<KategoriMenu>();
        private List<Models.Menu> _daftarProduk = new List<Models.Menu>();
        private readonly Dictionary<string, Image> _cacheGambar = new Dictionary<string, Image>();

        private int? _selectedMenuId;
        private string _kategoriFilterNama = "Semua";
        private string _pendingUploadSourcePath;
        private string _currentImageRelativePath;
        private Guna2PictureBox picPreviewGambar;
        private bool _sudahDimuat;
        private int _halamanAktif = 1;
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
            this.FormClosed += FormTambahProduk_FormClosed;
        }

        private void FormTambahProduk_FormClosed(object sender, FormClosedEventArgs e)
        {
            BersihkanCacheGambar();
            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
                FormLogin.Keluar();
        }

        private void BersihkanCacheGambar()
        {
            foreach (Image img in _cacheGambar.Values)
            {
                if (img != null) img.Dispose();
            }
            _cacheGambar.Clear();
        }

        private void SiapkanDropzoneDanPreview()
        {
            pnlDropzoneGambar.AllowDrop = true;
            pnlDropzoneGambar.Cursor = Cursors.Hand;
            pnlDropzoneGambar.DragEnter += pnlDropzoneGambar_DragEnter;
            pnlDropzoneGambar.DragDrop += pnlDropzoneGambar_DragDrop;
            pnlDropzoneGambar.Click += btnImportGambar_Click;

            foreach (Control child in pnlDropzoneGambar.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += btnImportGambar_Click;
            }

            picPreviewGambar = new Guna2PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false,
                AllowDrop = true,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(244, 248, 250),
                BorderRadius = 10
            };
            picPreviewGambar.DragEnter += pnlDropzoneGambar_DragEnter;
            picPreviewGambar.DragDrop += pnlDropzoneGambar_DragDrop;
            picPreviewGambar.Click += btnImportGambar_Click;

            pnlDropzoneGambar.Controls.Add(picPreviewGambar);
            picPreviewGambar.BringToFront();
        }

        private void pnlDropzoneGambar_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0 && UiHelper.IsValidImageExtension(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void pnlDropzoneGambar_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                MuatGambarKeForm(files[0]);
            }
        }

        private void MuatGambarKeForm(string filePath)
        {
            if (!File.Exists(filePath)) return;

            if (!UiHelper.IsValidImageExtension(filePath))
            {
                MessageBox.Show("Format gambar harus JPG atau PNG!", "Format Tidak Didukung",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FileInfo info = new FileInfo(filePath);
            if (info.Length > 2 * 1024 * 1024)
            {
                MessageBox.Show("Ukuran file gambar maksimal 2 MB!", "Ukuran Terlalu Besar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Image img = UiHelper.LoadImageSafe(filePath);
            if (img != null)
            {
                _pendingUploadSourcePath = filePath;
                SetPreviewImage(img);
            }
        }

        private void SetPreviewImage(Image img)
        {
            Image old = picPreviewGambar.Image;
            picPreviewGambar.Image = img;
            picPreviewGambar.Visible = img != null;
            if (img != null) picPreviewGambar.BringToFront();
            if (old != null && !_cacheGambar.ContainsValue(old)) old.Dispose();
        }

        private Image AmbilGambarCached(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            Image cached;
            if (_cacheGambar.TryGetValue(path, out cached)) return cached;

            Image loaded = UiHelper.LoadImageSafe(path);
            if (loaded != null) _cacheGambar[path] = loaded;
            return loaded;
        }

        private void HubungkanSemuaEvent()
        {
            btnImportGambar.Click += btnImportGambar_Click;
            btnTambah.Click += btnTambah_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;

            btnFilterCoffee.Click += (s, e) => SetTombolFilterAktif(btnFilterCoffee, "Coffee");
            btnFilterTea.Click += (s, e) => SetTombolFilterAktif(btnFilterTea, "Tea");
            btnFilterDessert.Click += (s, e) => SetTombolFilterAktif(btnFilterDessert, "Dessert");
            btnFilterSnack.Click += (s, e) => SetTombolFilterAktif(btnFilterSnack, "Snack");

            txtSearch.TextChanged += txtSearch_TextChanged;
            txtStokAwal.TextChanged += txtStokAwal_TextChanged;

            dgvProduk.CellClick += dgvProduk_CellClick;
            dgvProduk.CellPainting += dgvProduk_CellPainting;

            btnDashboard.Click += btnDashboard_Click;
            btnAddKasir.Click += btnAddKasir_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            MuatDataProduk();
        }

        private void txtStokAwal_TextChanged(object sender, EventArgs e)
        {
            int stok;
            if (int.TryParse((txtStokAwal.Text ?? "").Trim(), out stok))
            {
                cmbStatus.Text = Models.Menu.HitungStatusStok(stok);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormDashboard());
        }

        private void btnAddKasir_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahKasir());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormLogin.Logout(this);
            }
        }

        private void FormTambahProduk_Load(object sender, EventArgs e)
        {
            if (_sudahDimuat) return;
            _sudahDimuat = true;

            lblTanggal.Text = DateTime.Now.ToString("dd MMMM yyyy", new CultureInfo("id-ID"));
            SiapkanKontrolInput();
            AturTampilanTabel();
            MuatDataProduk();
            UpdateKartuStatistik();
            BersihkanForm();
        }

        private void SiapkanKontrolInput()
        {
            ServiceResult<List<KategoriMenu>> katRes = _produkService.GetAllKategori();
            if (katRes.Sukses && katRes.Data != null)
            {
                _daftarKategori = katRes.Data;
            }

            cmbKategori.DataSource = null;
            cmbKategori.DisplayMember = "NamaKategori";
            cmbKategori.ValueMember = "IdKategori";
            cmbKategori.DataSource = _daftarKategori;
            if (_daftarKategori.Count > 0) cmbKategori.SelectedIndex = 0;

            cmbSatuan.Items.Clear();
            cmbSatuan.Items.AddRange(new object[] { "Cup", "Porsi", "Botol", "Pack" });
            cmbSatuan.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Tersedia", "Menipis", "Habis" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Enabled = false;
        }

        private void AturTampilanTabel()
        {
            Color gridSoft = Color.FromArgb(226, 232, 240);
            Color headerBg = Color.FromArgb(27, 54, 71);
            Color altBg = Color.FromArgb(248, 250, 252);
            Color selBg = Color.FromArgb(232, 240, 245);

            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AllowUserToDeleteRows = false;
            dgvProduk.AllowUserToResizeRows = false;
            dgvProduk.ReadOnly = true;
            dgvProduk.RowHeadersVisible = false;
            dgvProduk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.MultiSelect = false;
            dgvProduk.EnableHeadersVisualStyles = false;
            dgvProduk.BorderStyle = BorderStyle.None;
            dgvProduk.BackgroundColor = Color.White;
            dgvProduk.GridColor = gridSoft;
            dgvProduk.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProduk.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProduk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProduk.ColumnHeadersHeight = 42;
            dgvProduk.RowTemplate.Height = 52;
            dgvProduk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProduk.ColumnHeadersDefaultCellStyle.BackColor = headerBg;
            dgvProduk.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProduk.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBg;
            dgvProduk.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvProduk.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvProduk.DefaultCellStyle.BackColor = Color.White;
            dgvProduk.DefaultCellStyle.ForeColor = WarnaTeks;
            dgvProduk.DefaultCellStyle.SelectionBackColor = selBg;
            dgvProduk.DefaultCellStyle.SelectionForeColor = WarnaTeks;
            dgvProduk.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvProduk.AlternatingRowsDefaultCellStyle.BackColor = altBg;
            dgvProduk.AlternatingRowsDefaultCellStyle.ForeColor = WarnaTeks;
            dgvProduk.AlternatingRowsDefaultCellStyle.SelectionBackColor = selBg;
            dgvProduk.AlternatingRowsDefaultCellStyle.SelectionForeColor = WarnaTeks;

            dgvProduk.ThemeStyle.BackColor = Color.White;
            dgvProduk.ThemeStyle.GridColor = gridSoft;
            dgvProduk.ThemeStyle.HeaderStyle.BackColor = headerBg;
            dgvProduk.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvProduk.ThemeStyle.HeaderStyle.Height = 42;
            dgvProduk.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvProduk.ThemeStyle.RowsStyle.Height = 52;
            dgvProduk.ThemeStyle.RowsStyle.SelectionBackColor = selBg;
            dgvProduk.ThemeStyle.RowsStyle.SelectionForeColor = WarnaTeks;
            dgvProduk.ThemeStyle.AlternatingRowsStyle.BackColor = altBg;
            dgvProduk.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = selBg;
            dgvProduk.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = WarnaTeks;

            foreach (DataGridViewColumn col in dgvProduk.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            AturKolomProduk(colKodeProduk, 58F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomProduk(colProduk, 185F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomProduk(colKategori, 70F, DataGridViewContentAlignment.MiddleLeft);
            AturKolomProduk(colHarga, 84F, DataGridViewContentAlignment.MiddleRight, new Padding(4, 0, 10, 0));
            AturKolomProduk(colStok, 82F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
            AturKolomProduk(colStatus, 85F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
            AturKolomProduk(colAksi, 50F, DataGridViewContentAlignment.MiddleCenter, Padding.Empty);
        }

        private static void AturKolomProduk(DataGridViewColumn col, float fillWeight, DataGridViewContentAlignment align, Padding? padding = null)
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

        private int? AmbilIdKategoriFilter()
        {
            if (string.Equals(_kategoriFilterNama, "Semua", StringComparison.OrdinalIgnoreCase))
                return null;

            KategoriMenu kat = _daftarKategori.FirstOrDefault(
                k => string.Equals(k.NamaKategori, _kategoriFilterNama, StringComparison.OrdinalIgnoreCase));
            return kat != null ? (int?)kat.IdKategori : null;
        }

        private void MuatDataProduk()
        {
            string keyword = (txtSearch.Text ?? "").Trim();
            int? idKategori = AmbilIdKategoriFilter();

            ServiceResult<List<Models.Menu>> res = _produkService.GetProduk(
                string.IsNullOrEmpty(keyword) ? null : keyword,
                idKategori,
                null);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarProduk = res.Data ?? new List<Models.Menu>();
            TampilkanDataTabel();
        }

        private void TampilkanDataTabel()
        {
            dgvProduk.Rows.Clear();

            int totalHalaman = Math.Max(1, (int)Math.Ceiling((double)_daftarProduk.Count / DATA_PER_HALAMAN));
            if (_halamanAktif > totalHalaman) _halamanAktif = totalHalaman;

            List<Models.Menu> dataHalaman = _daftarProduk
                .Skip((_halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            foreach (Models.Menu p in dataHalaman)
            {
                int idx = dgvProduk.Rows.Add(
                    p.KodeMenu,
                    p.NamaMenu,
                    p.NamaKategori,
                    UiHelper.FormatRupiah(p.Harga),
                    p.Stok,
                    p.Status,
                    "Hapus");
                dgvProduk.Rows[idx].Tag = p;
            }

            lblInfoProduk.Text = string.Format("Menampilkan {0} dari {1} produk", dataHalaman.Count, _daftarProduk.Count);
            PerbaruiTampilanTombolHalaman();
        }

        private void PerbaruiTampilanTombolHalaman()
        {
            Guna2Button[] tombolHal = { btnHalaman1, btnHalaman2, btnHalaman3 };
            for (int i = 0; i < tombolHal.Length; i++)
            {
                bool aktif = (i + 1) == _halamanAktif;
                tombolHal[i].FillColor = aktif ? WarnaUtama : Color.White;
                tombolHal[i].BorderColor = aktif ? WarnaUtama : WarnaBorder;
                tombolHal[i].ForeColor = aktif ? Color.White : WarnaMuted;
            }
        }

        private void UpdateKartuStatistik()
        {
            ServiceResult<ProdukSummary> res = _produkService.GetProdukSummary();
            if (!res.Sukses || res.Data == null) return;

            lblNilaiTotalProduk.Text = res.Data.TotalProduk.ToString();
            lblNilaiTersedia.Text = res.Data.Tersedia.ToString();
            lblNilaiMenipis.Text = res.Data.Menipis.ToString();
            lblNilaiHabis.Text = res.Data.Habis.ToString();
        }

        private void BersihkanForm()
        {
            _selectedMenuId = null;
            _pendingUploadSourcePath = null;
            _currentImageRelativePath = null;

            txtIdProduk.Text = _produkService.GenerateKodeMenuBaru();
            txtNamaProduk.Text = "";
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbSatuan.Items.Count > 0) cmbSatuan.SelectedIndex = 0;
            txtHarga.Text = "0";
            txtStokAwal.Text = "0";
            txtStokMinimum.Text = "10";
            cmbStatus.Text = Models.Menu.HitungStatusStok(0);
            txtDeskripsi.Text = "";

            SetPreviewImage(null);
            dgvProduk.ClearSelection();
        }

        private void btnImportGambar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Gambar Produk";
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    MuatGambarKeForm(ofd.FileName);
                }
            }
        }

        private string SimpanGambarJikaAda(out bool batal)
        {
            batal = false;
            if (string.IsNullOrWhiteSpace(_pendingUploadSourcePath))
            {
                return _currentImageRelativePath;
            }

            string err;
            string saved = UiHelper.SaveUploadedImage(_pendingUploadSourcePath, "Products", out err);
            if (err != null)
            {
                MessageBox.Show(err, "Upload Gambar Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                batal = true;
                return null;
            }
            return saved;
        }

        private Models.Menu BangunMenuDariForm(string gambarPath)
        {
            double harga = UiHelper.ParseRupiah(txtHarga.Text);
            int stok;
            int.TryParse((txtStokAwal.Text ?? "0").Trim(), out stok);

            int idKategori = 0;
            if (cmbKategori.SelectedValue is int)
            {
                idKategori = (int)cmbKategori.SelectedValue;
            }
            else if (cmbKategori.SelectedItem is KategoriMenu)
            {
                idKategori = ((KategoriMenu)cmbKategori.SelectedItem).IdKategori;
            }

            return new Models.Menu
            {
                IdMenu = _selectedMenuId ?? 0,
                KodeMenu = (txtIdProduk.Text ?? "").Trim(),
                IdKategori = idKategori,
                NamaMenu = (txtNamaProduk.Text ?? "").Trim(),
                Deskripsi = (txtDeskripsi.Text ?? "").Trim(),
                Harga = harga,
                Stok = stok,
                Gambar = gambarPath
            };
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            bool batal;
            string gambarPath = SimpanGambarJikaAda(out batal);
            if (batal) return;

            Models.Menu menu = BangunMenuDariForm(gambarPath);
            menu.IdMenu = 0;

            ServiceResult<Models.Menu> res = _produkService.TambahProduk(menu);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Menambah Produk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataProduk();
            UpdateKartuStatistik();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedMenuId.HasValue)
            {
                MessageBox.Show("Klik salah satu produk di tabel terlebih dahulu untuk di-update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool batal;
            string gambarPath = SimpanGambarJikaAda(out batal);
            if (batal) return;

            Models.Menu menu = BangunMenuDariForm(gambarPath);
            ServiceResult res = _produkService.UpdateProduk(menu);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Memperbarui Produk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataProduk();
            UpdateKartuStatistik();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!_selectedMenuId.HasValue)
            {
                MessageBox.Show("Pilih produk dari tabel yang ingin dihapus.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string namaProduk = txtNamaProduk.Text;
            if (MessageBox.Show("Yakin ingin menghapus '" + namaProduk + "'?", "Konfirmasi Hapus",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ServiceResult res = _produkService.HapusProduk(_selectedMenuId.Value);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Menghapus Produk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataProduk();
            UpdateKartuStatistik();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void SetTombolFilterAktif(Guna2Button tombolAktif, string kategori)
        {
            _kategoriFilterNama = kategori;
            _halamanAktif = 1;

            Guna2Button[] semuaFilter = { btnFilterSemua, btnFilterCoffee, btnFilterTea, btnFilterDessert, btnFilterSnack };
            foreach (Guna2Button btn in semuaFilter)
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

            MuatDataProduk();
        }

        private void dgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProduk.Rows.Count) return;

            Models.Menu produk = dgvProduk.Rows[e.RowIndex].Tag as Models.Menu;
            if (produk == null) return;

            _selectedMenuId = produk.IdMenu;
            _pendingUploadSourcePath = null;
            _currentImageRelativePath = produk.Gambar;

            txtIdProduk.Text = produk.KodeMenu ?? "";
            txtNamaProduk.Text = produk.NamaMenu ?? "";
            cmbKategori.SelectedValue = produk.IdKategori;
            txtHarga.Text = produk.Harga.ToString("0");
            txtStokAwal.Text = produk.Stok.ToString();
            cmbStatus.Text = produk.Status ?? Models.Menu.HitungStatusStok(produk.Stok);
            txtDeskripsi.Text = produk.Deskripsi ?? "";

            Image img = UiHelper.LoadImageSafe(produk.Gambar);
            SetPreviewImage(img);

            if (e.ColumnIndex == dgvProduk.Columns.Count - 1)
            {
                btnHapus_Click(sender, EventArgs.Empty);
            }
        }

        private void dgvProduk_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProduk.Rows.Count) return;

            Models.Menu produk = dgvProduk.Rows[e.RowIndex].Tag as Models.Menu;

            if (e.ColumnIndex == 1)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

                string namaProduk = e.Value != null ? e.Value.ToString() : "";
                int thumbSize = 30;
                int thumbX = e.CellBounds.Left + 8;
                int thumbY = e.CellBounds.Top + (e.CellBounds.Height - thumbSize) / 2;
                Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbSize, thumbSize);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Image imgProduk = produk != null ? AmbilGambarCached(produk.Gambar) : null;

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
                    using (Font fEmoji = new Font("Segoe UI Emoji", 9.5F, FontStyle.Regular))
                    {
                        TextRenderer.DrawText(e.Graphics, "☕", fEmoji,
                            thumbRect, WarnaMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }

                int textLeft = thumbX + thumbSize + 8;
                Rectangle textRect = new Rectangle(
                    textLeft,
                    e.CellBounds.Top,
                    Math.Max(20, e.CellBounds.Right - textLeft - 6),
                    e.CellBounds.Height);

                TextRenderer.DrawText(e.Graphics, namaProduk, e.CellStyle.Font, textRect,
                    WarnaTeks, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 4)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                int stok = Convert.ToInt32(e.Value ?? 0);
                string status = dgvProduk.Rows[e.RowIndex].Cells[5].Value != null
                    ? dgvProduk.Rows[e.RowIndex].Cells[5].Value.ToString()
                    : "Tersedia";

                Color barColor = Color.FromArgb(34, 197, 94);
                if (status == "Menipis") barColor = Color.FromArgb(234, 179, 8);
                else if (status == "Habis") barColor = Color.FromArgb(239, 68, 68);

                string stokText = stok.ToString();
                Size numSize = TextRenderer.MeasureText(stokText, e.CellStyle.Font, Size.Empty, TextFormatFlags.NoPadding);
                int numW = Math.Max(20, numSize.Width + 2);
                int gap = 6;
                int barMaxW = Math.Max(24, Math.Min(42, e.CellBounds.Width - numW - gap - 12));
                int totalW = barMaxW + gap + numW;
                int barX = e.CellBounds.Left + (e.CellBounds.Width - totalW) / 2;
                int barH = 5;
                int barY = e.CellBounds.Top + (e.CellBounds.Height - barH) / 2;

                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
                    e.Graphics.FillRectangle(bgBrush, barX, barY, barMaxW, barH);

                int fillW = Math.Min(barMaxW, (int)(barMaxW * (Math.Min(stok, 40) / 40.0)));
                if (stok > 0 && fillW < 6) fillW = 6;
                using (SolidBrush fgBrush = new SolidBrush(barColor))
                    e.Graphics.FillRectangle(fgBrush, barX, barY, fillW, barH);

                TextRenderer.DrawText(e.Graphics, stokText, e.CellStyle.Font,
                    new Rectangle(barX + barMaxW + gap, e.CellBounds.Top, numW, e.CellBounds.Height),
                    WarnaTeks, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 5)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                string status = e.Value != null ? e.Value.ToString() : "Tersedia";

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

                int badgeW = Math.Min(78, Math.Max(48, e.CellBounds.Width - 8));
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

                using (Font fBadge = new Font("Poppins", 7.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, "● " + status, fBadge,
                        rect, fgBadge, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 6)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void pnlDropzoneGambar_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(1, 1, pnlDropzoneGambar.Width - 3, pnlDropzoneGambar.Height - 3);
            using (GraphicsPath path = BuatRoundedRect(rect, 10))
            using (Pen dashPen = new Pen(Color.FromArgb(157, 182, 195), 2f))
            {
                dashPen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawPath(dashPen, path);
            }
        }

        private void btnFilterSemua_Click(object sender, EventArgs e)
        {
            SetTombolFilterAktif(btnFilterSemua, "Semua");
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
            int totalHalaman = Math.Max(1, (int)Math.Ceiling((double)_daftarProduk.Count / DATA_PER_HALAMAN));
            if (_halamanAktif < totalHalaman)
            {
                _halamanAktif++;
                TampilkanDataTabel();
            }
        }

        private void btnHalamanSebelumnya_Click(object sender, EventArgs e)
        {
            if (_halamanAktif > 1)
            {
                _halamanAktif--;
                TampilkanDataTabel();
            }
        }

        private void btnRiwayatStok_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormRiwayatStok());
        }
    }
}
