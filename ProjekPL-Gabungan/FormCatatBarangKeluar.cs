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
    public partial class FormCatatBarangKeluar : Form
    {
        private readonly ProdukService _produkService = new ProdukService();
        private readonly StokService _stokService = new StokService();

        private List<Models.Menu> _daftarProduk = new List<Models.Menu>();
        private List<RiwayatStok> _daftarPenyesuaian = new List<RiwayatStok>();

        private readonly Guna2Button[] _tombolAlasan;
        private readonly Guna2Button[] _tombolHalaman;
        private Guna2ComboBox cmbPilihProduk;
        private Guna2Button btnSimpanBarangKeluar;
        private Guna2PictureBox picPreviewBukti;

        private string _alasanAktif = "Rusak";
        private int _halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 7;
        private bool _sudahDimuat;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeksGelap = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaTeksAbu = Color.FromArgb(100, 116, 139);

        public FormCatatBarangKeluar()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            _tombolAlasan = new[]
            {
                btnAlasanRusak,
                btnAlasanKadaluarsa,
                btnAlasanHilang,
                btnAlasanKoreksiStok,
                btnAlasanLainnya
            };
            _tombolHalaman = new[] { btnHalaman1, btnHalaman2, btnHalaman3 };

            SiapkanKontrolTambahan();
            SiapkanDropzoneDanPreview();
            HubungkanSemuaEvent();

            this.Load += FormCatatBarangKeluar_Load;
            this.FormClosed += FormCatatBarangKeluar_FormClosed;
        }

        private void FormCatatBarangKeluar_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
                FormLogin.Keluar();
        }

        private Font BuatFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return new Font(family, size, style);
        }

        private void SiapkanKontrolTambahan()
        {
            lblJumlahKeluar.Text = "Jumlah Keluar";
            txtNoReferensi.ReadOnly = true;
            txtNoReferensi.Text = "AUTO";
            txtTanggalInput.ReadOnly = true;
            txtStokSaatIni.ReadOnly = true;

            cmbPilihProduk = new Guna2ComboBox
            {
                Location = txtProdukPlaceholder.Location,
                Size = txtProdukPlaceholder.Size,
                BorderColor = WarnaBorder,
                BorderRadius = 6,
                FillColor = Color.White,
                Font = BuatFont(9F),
                ForeColor = WarnaTeksGelap,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            txtProdukPlaceholder.Visible = false;
            pnlFormProduk.Controls.Add(cmbPilihProduk);
            cmbPilihProduk.BringToFront();

            txtCatatan.Height = 44;
            btnSimpanBarangKeluar = new Guna2Button
            {
                Text = "Simpan Barang Keluar",
                Location = new Point(20, 566),
                Size = new Size(350, 36),
                BorderRadius = 8,
                FillColor = WarnaUtama,
                ForeColor = Color.White,
                Font = BuatFont(9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            pnlFormProduk.Controls.Add(btnSimpanBarangKeluar);
            btnSimpanBarangKeluar.BringToFront();
        }

        private void FormCatatBarangKeluar_Load(object sender, EventArgs e)
        {
            if (_sudahDimuat) return;
            _sudahDimuat = true;

            CultureInfo id = new CultureInfo("id-ID");
            lblTanggal.Text = DateTime.Now.ToString("dd MMMM yyyy", id);
            txtTanggalInput.Text = DateTime.Now.ToString("dd MMM yyyy", id);

            AturTampilanTabel();
            SetTombolAlasanAktif(btnAlasanRusak, "Rusak");
            MuatDaftarProduk();
            MuatRiwayatPenyesuaian();
        }

        private void HubungkanSemuaEvent()
        {
            btnDashboard.Click += btnDashboard_Click;
            btnAddKasir.Click += btnAddKasir_Click;
            btnTambahProduk.Click += btnTambahProduk_Click;
            btnRiwayatStok.Click += btnRiwayatStok_Click;
            btnLogout.Click += btnLogout_Click;

            foreach (Guna2Button btn in _tombolAlasan)
            {
                Guna2Button currentBtn = btn;
                string alasanTarget = currentBtn.Text.Trim();
                currentBtn.Click += (s, e) => SetTombolAlasanAktif(currentBtn, alasanTarget);
            }

            cmbPilihProduk.SelectedIndexChanged += cmbPilihProduk_SelectedIndexChanged;
            txtJumlahKeluar.TextChanged += txtJumlahKeluar_TextChanged;
            btnSimpanBarangKeluar.Click += btnSimpanBarangKeluar_Click;
            btnKurangiJumlah.Click += btnKurangiJumlah_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;

            btnHalamanSebelumnya.Click += btnHalamanSebelumnya_Click;
            btnHalaman1.Click += btnHalaman1_Click;
            btnHalaman2.Click += btnHalaman2_Click;
            btnHalaman3.Click += btnHalaman3_Click;
            btnHalamanSelanjutnya.Click += btnHalamanSelanjutnya_Click;

            dgvPenyesuaian.CellClick += dgvPenyesuaian_CellClick;
            dgvPenyesuaian.CellPainting += dgvPenyesuaian_CellPainting;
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

        private void btnRiwayatStok_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormRiwayatStok());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormLogin.Logout(this);
            }
        }

        private void cmbPilihProduk_SelectedIndexChanged(object sender, EventArgs e)
        {
            SinkronProdukTerpilih();
        }

        private void txtJumlahKeluar_TextChanged(object sender, EventArgs e)
        {
            PerbaruiPreviewStok();
        }

        private void btnKurangiJumlah_Click(object sender, EventArgs e)
        {
            int jumlah = AmbilAngka(txtJumlahKeluar.Text, 1);
            if (jumlah > 1)
            {
                txtJumlahKeluar.Text = (jumlah - 1).ToString();
                PerbaruiPreviewStok();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            MuatRiwayatPenyesuaian();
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
            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarPenyesuaian.Count / DATA_PER_HALAMAN));
            if (_halamanAktif < totalHal)
            {
                _halamanAktif++;
                TampilkanDataTabel();
            }
        }

        private void MuatDaftarProduk(int? selectMenuId = null)
        {
            ServiceResult<List<Models.Menu>> res = _produkService.GetProduk();
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarProduk = res.Data ?? new List<Models.Menu>();
            cmbPilihProduk.DataSource = null;
            cmbPilihProduk.DisplayMember = "NamaMenu";
            cmbPilihProduk.ValueMember = "IdMenu";
            cmbPilihProduk.DataSource = _daftarProduk;

            if (selectMenuId.HasValue)
            {
                cmbPilihProduk.SelectedValue = selectMenuId.Value;
            }
            else if (_daftarProduk.Count > 0)
            {
                cmbPilihProduk.SelectedIndex = 0;
            }

            SinkronProdukTerpilih();
        }

        private void SinkronProdukTerpilih()
        {
            Models.Menu menu = cmbPilihProduk.SelectedItem as Models.Menu;
            if (menu == null)
            {
                txtStokSaatIni.Text = "0";
                txtJumlahKeluar.Text = "0";
                lblNamaProdukPreview.Text = "-";
                lblKategoriPreview.Text = "-";
                PerbaruiPreviewStok();
                return;
            }

            txtStokSaatIni.Text = menu.Stok.ToString();
            txtJumlahKeluar.Text = menu.Stok > 0 ? "1" : "0";
            lblNamaProdukPreview.Text = menu.NamaMenu ?? "-";
            lblKategoriPreview.Text = menu.NamaKategori ?? "-";

            Image img = UiHelper.LoadImageSafe(menu.Gambar);
            if (img != null)
            {
                Image old = picProdukPreview.Image;
                picProdukPreview.Image = img;
                if (old != null) old.Dispose();
            }

            PerbaruiPreviewStok();
        }

        private void MuatRiwayatPenyesuaian()
        {
            string keyword = (txtSearch.Text ?? "").Trim();
            ServiceResult<List<RiwayatStok>> res = _stokService.GetRiwayatStok(
                string.IsNullOrEmpty(keyword) ? null : keyword);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarPenyesuaian = (res.Data ?? new List<RiwayatStok>())
                .Where(r => string.Equals(r.Jenis, "Keluar", StringComparison.OrdinalIgnoreCase))
                .ToList();

            TampilkanDataTabel();
        }

        private void btnSimpanBarangKeluar_Click(object sender, EventArgs e)
        {
            Models.Menu menu = cmbPilihProduk.SelectedItem as Models.Menu;
            if (menu == null)
            {
                MessageBox.Show("Pilih produk terlebih dahulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int jumlahKeluar = AmbilAngka(txtJumlahKeluar.Text, 0);
            if (jumlahKeluar <= 0)
            {
                MessageBox.Show("Jumlah barang keluar harus lebih dari 0.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJumlahKeluar.Focus();
                return;
            }

            string catatanUser = (txtCatatan.Text ?? "").Trim();
            string kategoriMutasi = string.Equals(_alasanAktif, "Koreksi Stok", StringComparison.OrdinalIgnoreCase)
                ? "Penyesuaian"
                : "Barang Keluar";
            string keterangan = string.IsNullOrWhiteSpace(catatanUser)
                ? _alasanAktif
                : string.Format("{0}: {1}", _alasanAktif, catatanUser);

            ServiceResult<RiwayatStok> res = _stokService.CatatBarangKeluar(
                menu.IdMenu,
                jumlahKeluar,
                kategoriMutasi,
                keterangan);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Menyimpan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int lastMenuId = menu.IdMenu;
            txtCatatan.Text = "";
            if (picPreviewBukti != null)
            {
                Image old = picPreviewBukti.Image;
                picPreviewBukti.Image = null;
                picPreviewBukti.Visible = false;
                if (old != null) old.Dispose();
            }

            MuatDaftarProduk(lastMenuId);
            MuatRiwayatPenyesuaian();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SiapkanDropzoneDanPreview()
        {
            pnlDropzoneBukti.AllowDrop = true;
            pnlDropzoneBukti.Cursor = Cursors.Hand;
            pnlDropzoneBukti.DragEnter += pnlDropzoneBukti_DragEnter;
            pnlDropzoneBukti.DragDrop += pnlDropzoneBukti_DragDrop;
            pnlDropzoneBukti.Click += pnlDropzoneBukti_Click;

            foreach (Control child in pnlDropzoneBukti.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += pnlDropzoneBukti_Click;
            }

            picPreviewBukti = new Guna2PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false,
                AllowDrop = true,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(244, 248, 250),
                BorderRadius = 10
            };
            picPreviewBukti.DragEnter += pnlDropzoneBukti_DragEnter;
            picPreviewBukti.DragDrop += pnlDropzoneBukti_DragDrop;
            picPreviewBukti.Click += pnlDropzoneBukti_Click;

            pnlDropzoneBukti.Controls.Add(picPreviewBukti);
            picPreviewBukti.BringToFront();
        }

        private void pnlDropzoneBukti_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Foto Bukti";
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    MuatGambarBukti(ofd.FileName);
                }
            }
        }

        private void pnlDropzoneBukti_DragEnter(object sender, DragEventArgs e)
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

        private void pnlDropzoneBukti_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                MuatGambarBukti(files[0]);
            }
        }

        private void MuatGambarBukti(string filePath)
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
                Image old = picPreviewBukti.Image;
                picPreviewBukti.Image = img;
                picPreviewBukti.Visible = true;
                picPreviewBukti.BringToFront();
                if (old != null) old.Dispose();
            }
        }

        private void AturTampilanTabel()
        {
            dgvPenyesuaian.AllowUserToAddRows = false;
            dgvPenyesuaian.AllowUserToDeleteRows = false;
            dgvPenyesuaian.ReadOnly = true;
            dgvPenyesuaian.RowHeadersVisible = false;
            dgvPenyesuaian.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPenyesuaian.MultiSelect = false;
            dgvPenyesuaian.EnableHeadersVisualStyles = false;
            dgvPenyesuaian.ColumnHeadersHeight = 36;
            dgvPenyesuaian.RowTemplate.Height = 46;
            dgvPenyesuaian.GridColor = WarnaBorder;
            dgvPenyesuaian.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private static string EkstrakAlasanSingkat(RiwayatStok item)
        {
            string ket = item.Keterangan ?? "";
            int idx = ket.IndexOf(':');
            if (idx > 0) return ket.Substring(0, idx).Trim();
            if (string.Equals(item.KategoriMutasi, "Penyesuaian", StringComparison.OrdinalIgnoreCase))
                return "Koreksi Stok";
            return string.IsNullOrWhiteSpace(ket) ? (item.KategoriMutasi ?? "-") : ket;
        }

        private void TampilkanDataTabel()
        {
            dgvPenyesuaian.Rows.Clear();

            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarPenyesuaian.Count / DATA_PER_HALAMAN));
            if (_halamanAktif > totalHal) _halamanAktif = totalHal;

            List<RiwayatStok> dataHalaman = _daftarPenyesuaian
                .Skip((_halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            foreach (RiwayatStok item in dataHalaman)
            {
                int idx = dgvPenyesuaian.Rows.Add(
                    item.NamaMenu,
                    item.Jumlah.ToString(),
                    EkstrakAlasanSingkat(item),
                    UiHelper.FormatTanggalHari(item.Tanggal));
                dgvPenyesuaian.Rows[idx].Tag = item;
            }

            lblInfoPenyesuaian.Text = string.Format("Menampilkan {0} dari {1} catatan", dataHalaman.Count, _daftarPenyesuaian.Count);
            PerbaruiTombolHalaman();
        }

        private void PerbaruiTombolHalaman()
        {
            for (int i = 0; i < _tombolHalaman.Length; i++)
            {
                Guna2Button btn = _tombolHalaman[i];
                bool aktif = (i + 1) == _halamanAktif;
                btn.FillColor = aktif ? WarnaUtama : Color.White;
                btn.BorderColor = aktif ? WarnaUtama : WarnaBorder;
                btn.ForeColor = aktif ? Color.White : WarnaTeksAbu;
            }
        }

        private void SetTombolAlasanAktif(Guna2Button tombolTerpilih, string alasan)
        {
            _alasanAktif = alasan;
            foreach (Guna2Button btn in _tombolAlasan)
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
            int hasil;
            return int.TryParse((teks ?? "").Trim(), out hasil) ? hasil : defaultVal;
        }

        private void PerbaruiPreviewStok()
        {
            int stokSebelum = AmbilAngka(txtStokSaatIni.Text, 0);
            int jumlahKeluar = Math.Max(0, AmbilAngka(txtJumlahKeluar.Text, 0));
            int stokSetelah = stokSebelum - jumlahKeluar;

            lblNilaiStokSebelum.Text = stokSebelum.ToString();
            lblNilaiStokSetelah.Text = stokSetelah.ToString();
            lblNilaiStokSetelah.ForeColor = stokSetelah < 0 ? Color.FromArgb(185, 28, 28) : WarnaTeksGelap;
        }

        private void dgvPenyesuaian_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPenyesuaian.Rows.Count) return;

            RiwayatStok item = dgvPenyesuaian.Rows[e.RowIndex].Tag as RiwayatStok;
            if (item == null) return;

            if (_daftarProduk.Any(m => m.IdMenu == item.IdMenu))
            {
                cmbPilihProduk.SelectedValue = item.IdMenu;
            }
        }

        private void dgvPenyesuaian_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPenyesuaian.Rows.Count) return;

            if (e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                string namaProduk = e.Value != null ? e.Value.ToString() : "";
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
                string teksJumlah = e.Value != null ? e.Value.ToString() : "";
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

                string alasan = e.Value != null ? e.Value.ToString() : "";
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void pnlDropzoneBukti_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(1, 1, pnlDropzoneBukti.Width - 3, pnlDropzoneBukti.Height - 3);
            using (GraphicsPath path = BuatRoundedRect(rect, 10))
            using (Pen dashPen = new Pen(Color.FromArgb(157, 182, 195), 2f))
            {
                dashPen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawPath(dashPen, path);
            }
        }

        private void btnTambahJumlah_Click(object sender, EventArgs e)
        {
            int stokSaatIni = AmbilAngka(txtStokSaatIni.Text, 0);
            int jumlah = AmbilAngka(txtJumlahKeluar.Text, 0);
            if (jumlah < stokSaatIni)
            {
                txtJumlahKeluar.Text = (jumlah + 1).ToString();
                PerbaruiPreviewStok();
            }
        }

        private void btnKembaliRiwayat_Click(object sender, EventArgs e)
        {
            FormRiwayatStok frm = new FormRiwayatStok();
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = this.Location;
            frm.Size = this.Size;
            FormLogin.Buka(this, frm);
        }
    }
}
