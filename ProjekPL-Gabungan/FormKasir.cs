using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormKasir : Form
    {
        private readonly ProdukService _produkService = new ProdukService();
        private readonly KasirService _kasirService = new KasirService();

        private List<KategoriMenu> _daftarKategori = new List<KategoriMenu>();
        private List<Models.Menu> _daftarMenu = new List<Models.Menu>();
        private readonly List<CartItem> _keranjang = new List<CartItem>();
        private readonly Dictionary<string, Image> _cacheGambar = new Dictionary<string, Image>();

        private int? _selectedKategoriId;
        private Guna2Button[] _tombolKategori;
        private FlowLayoutPanel flpKatalogMenu;
        private FlowLayoutPanel flpKeranjangItem;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeks = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaMuted = Color.FromArgb(100, 116, 139);

        public FormKasir()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);

            this.StartPosition = FormStartPosition.CenterScreen;
            SiapkanContainerDinamis();
            HubungkanEvent();
        }

        private Font BuatFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return UiHelper.CreateFixedFont(family, size, style);
        }

        private void SiapkanContainerDinamis()
        {
            pnlTemplateMenuChai.Visible = false;
            pnlTemplateMenuLatte.Visible = false;
            pnlTemplateMenuDalgona.Visible = false;
            pnlTemplateMenuAffogato.Visible = false;

            flpKatalogMenu = new FlowLayoutPanel
            {
                Location = new Point(255, 133),
                Size = new Size(765, 622),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };
            this.Controls.Add(flpKatalogMenu);
            flpKatalogMenu.BringToFront();

            Control[] staticCartControls =
            {
                picTemplateItemKeranjang, lblTemplateNamaItem, lblTemplateVarianItem, lblTemplateQtyItem,
                btnTemplateKurangItem, btnTemplateTambahItem,
                lblTemplateJudulCup, lblTemplateJudulEs, lblTemplateJudulGula, lblTemplateJudulHarga,
                lblTemplateNilaiCup, lblTemplateNilaiEs, lblTemplateNilaiGula, lblTemplateNilaiHarga
            };
            foreach (Control c in staticCartControls) c.Visible = false;

            flpKeranjangItem = new FlowLayoutPanel
            {
                Location = new Point(1067, 174),
                Size = new Size(274, 192),
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                BackColor = Color.Transparent
            };
            this.Controls.Add(flpKeranjangItem);
            flpKeranjangItem.BringToFront();

            _tombolKategori = new[]
            {
                btnKategoriSemua, btnKategoriSlot1, btnKategoriSlot2,
                btnKategoriSlot3, btnKategoriSlot4, btnKategoriSlot5
            };
        }

        private void HubungkanEvent()
        {
            btnLogout.Click += btnLogout_Click;
            txtCariMenu.TextChanged += txtCariMenu_TextChanged;
            this.FormClosed += FormKasir_FormClosed;
        }

        private void FormKasir_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (Image img in _cacheGambar.Values)
            {
                if (img != null) img.Dispose();
            }
            _cacheGambar.Clear();

            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar)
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

        private void txtCariMenu_TextChanged(object sender, EventArgs e)
        {
            MuatKatalogMenu();
        }

        private void FormKasir_Load(object sender, EventArgs e)
        {
            TampilkanProfilUser();
            MuatKategori();
            MuatKatalogMenu();
            RenderKeranjang();
        }

        private void TampilkanProfilUser()
        {
            string nama = !string.IsNullOrWhiteSpace(UserSession.CurrentNamaLengkap)
                ? UserSession.CurrentNamaLengkap
                : (UserSession.CurrentUsername ?? "Kasir");
            lblNamaKasir.Text = nama;

            Image avatar = UiHelper.LoadImageSafe(UserSession.CurrentImage);
            if (avatar != null)
            {
                Image old = picProfilKasir.Image;
                picProfilKasir.Image = avatar;
                if (old != null) old.Dispose();
            }
        }

        private void MuatKategori()
        {
            ServiceResult<List<KategoriMenu>> res = _produkService.GetAllKategori();
            _daftarKategori = (res.Sukses && res.Data != null) ? res.Data : new List<KategoriMenu>();

            btnKategoriSemua.Text = "Semua Varian";
            btnKategoriSemua.Tag = null;
            btnKategoriSemua.Visible = true;

            Guna2Button[] slotKategori =
            {
                btnKategoriSlot1, btnKategoriSlot2, btnKategoriSlot3, btnKategoriSlot4, btnKategoriSlot5
            };
            for (int i = 0; i < slotKategori.Length; i++)
            {
                Guna2Button btn = slotKategori[i];
                if (i < _daftarKategori.Count)
                {
                    btn.Text = _daftarKategori[i].NamaKategori;
                    btn.Tag = _daftarKategori[i].IdKategori;
                    btn.Visible = true;
                }
                else
                {
                    btn.Visible = false;
                }
            }

            foreach (Guna2Button btn in _tombolKategori)
            {
                Guna2Button currentBtn = btn;
                currentBtn.Click += (s, e) =>
                {
                    _selectedKategoriId = currentBtn.Tag as int?;
                    PerbaruiStyleTombolKategori(currentBtn);
                    MuatKatalogMenu();
                };
            }

            PerbaruiStyleTombolKategori(btnKategoriSemua);
        }

        private void PerbaruiStyleTombolKategori(Guna2Button aktif)
        {
            foreach (Guna2Button btn in _tombolKategori)
            {
                bool isAktif = btn == aktif;
                btn.FillColor = isAktif ? WarnaUtama : Color.White;
                btn.ForeColor = isAktif ? Color.White : WarnaTeks;
                btn.BorderColor = isAktif ? WarnaUtama : WarnaBorder;
                btn.BorderThickness = 1;
            }
        }

        private void MuatKatalogMenu()
        {
            string keyword = (txtCariMenu.Text ?? "").Trim();
            ServiceResult<List<Models.Menu>> res = _produkService.GetProduk(
                string.IsNullOrEmpty(keyword) ? null : keyword,
                _selectedKategoriId,
                null);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarMenu = res.Data ?? new List<Models.Menu>();
            RenderKartuMenu();
        }

        private Image AmbilGambarMenu(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            Image cached;
            if (_cacheGambar.TryGetValue(path, out cached)) return cached;

            Image loaded = UiHelper.LoadImageSafe(path);
            if (loaded != null) _cacheGambar[path] = loaded;
            return loaded;
        }

        private static bool ApakahMinuman(Models.Menu menu)
        {
            string kat = (menu.NamaKategori ?? "").Trim();
            return !kat.Equals("Dessert", StringComparison.OrdinalIgnoreCase)
                && !kat.Equals("Snack", StringComparison.OrdinalIgnoreCase);
        }

        private void RenderKartuMenu()
        {
            flpKatalogMenu.SuspendLayout();
            flpKatalogMenu.Controls.Clear();

            if (_daftarMenu.Count == 0)
            {
                Label lblKosong = new Label
                {
                    Text = "Tidak ada menu yang cocok dengan pencarian.",
                    AutoSize = true,
                    Font = BuatFont(10F, FontStyle.Italic),
                    ForeColor = WarnaMuted,
                    Margin = new Padding(12, 20, 12, 12)
                };
                flpKatalogMenu.Controls.Add(lblKosong);
                flpKatalogMenu.ResumeLayout();
                return;
            }

            foreach (Models.Menu menu in _daftarMenu)
            {
                flpKatalogMenu.Controls.Add(BuatKartuMenu(menu));
            }

            flpKatalogMenu.ResumeLayout();
        }

        private Control BuatKartuMenu(Models.Menu menu)
        {
            bool isMinuman = ApakahMinuman(menu);
            bool habis = menu.Stok <= 0;

            string cup = isMinuman ? "M" : null;
            string es = isMinuman ? "30" : null;
            string gula = isMinuman ? "40" : null;
            int qty = habis ? 0 : 1;

            Guna2Panel pnlKartuMenu = new Guna2Panel
            {
                Size = new Size(364, 298),
                BorderRadius = 12,
                BorderThickness = 1,
                BorderColor = WarnaBorder,
                FillColor = Color.White,
                Margin = new Padding(0, 0, 12, 12)
            };

            Guna2PictureBox picMenu = new Guna2PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(92, 92),
                BorderRadius = 10,
                SizeMode = PictureBoxSizeMode.Zoom,
                FillColor = Color.FromArgb(241, 245, 249),
                Image = AmbilGambarMenu(menu.Gambar) ?? Properties.Resources.chai_tea
            };

            Label lblNamaMenu = new Label
            {
                Text = menu.NamaMenu,
                Location = new Point(110, 10),
                Size = new Size(242, 24),
                Font = BuatFont(10.5F, FontStyle.Bold),
                ForeColor = WarnaTeks,
                AutoEllipsis = true
            };

            Label lblDeskripsiMenu = new Label
            {
                Text = string.IsNullOrWhiteSpace(menu.Deskripsi) ? (menu.NamaKategori ?? "-") : menu.Deskripsi,
                Location = new Point(110, 34),
                Size = new Size(242, 34),
                Font = BuatFont(8F),
                ForeColor = WarnaMuted
            };

            Label lblHargaMenu = new Label
            {
                Text = UiHelper.FormatRupiah(menu.Harga),
                Location = new Point(110, 74),
                Size = new Size(130, 24),
                Font = BuatFont(10F, FontStyle.Bold),
                ForeColor = WarnaUtama
            };

            Label lblStokMenu = new Label
            {
                Text = habis ? "Habis" : "Stok: " + menu.Stok,
                Location = new Point(244, 76),
                Size = new Size(108, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Font = BuatFont(8.5F, FontStyle.Bold),
                ForeColor = habis
                    ? Color.FromArgb(185, 28, 28)
                    : (menu.Stok < 10 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(21, 128, 61))
            };

            pnlKartuMenu.Controls.AddRange(new Control[] { picMenu, lblNamaMenu, lblDeskripsiMenu, lblHargaMenu, lblStokMenu });

            if (isMinuman)
            {
                pnlKartuMenu.Controls.Add(BuatLabelKecil("Ukuran Cup", 10, 112));
                Guna2Button[] btnCup = BuatChipGroup(new[] { "S", "M", "L" }, 10, 134, 40, cup, val => cup = val);
                pnlKartuMenu.Controls.AddRange(btnCup);

                pnlKartuMenu.Controls.Add(BuatLabelKecil("Takaran Es", 174, 112));
                Guna2Button[] btnEs = BuatChipGroup(new[] { "Hot", "0", "30", "60" }, 174, 134, 42, es, val => es = val);
                pnlKartuMenu.Controls.AddRange(btnEs);

                pnlKartuMenu.Controls.Add(BuatLabelKecil("Takaran Gula", 10, 174));
                Guna2Button[] btnGula = BuatChipGroup(new[] { "20", "40", "60", "80" }, 10, 196, 38, gula, val => gula = val);
                pnlKartuMenu.Controls.AddRange(btnGula);
            }
            else
            {
                Label lblInfoMakanan = new Label
                {
                    Text = "Kategori " + (menu.NamaKategori ?? "Makanan") + " — tanpa kustomisasi minuman.",
                    Location = new Point(10, 136),
                    Size = new Size(342, 34),
                    Font = BuatFont(8.5F, FontStyle.Italic),
                    ForeColor = WarnaMuted
                };
                pnlKartuMenu.Controls.Add(lblInfoMakanan);
            }

            pnlKartuMenu.Controls.Add(BuatLabelKecil("Jumlah", 196, 174));
            Guna2Button btnKurangiQty = BuatTombolStepper("-", 196, 196);
            Label lblJumlahQty = new Label
            {
                Text = qty.ToString(),
                Location = new Point(236, 196),
                Size = new Size(42, 32),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = BuatFont(10F, FontStyle.Bold),
                ForeColor = WarnaTeks
            };
            Guna2Button btnTambahQty = BuatTombolStepper("+", 282, 196);

            btnKurangiQty.Enabled = !habis;
            btnTambahQty.Enabled = !habis;

            btnKurangiQty.Click += (s, e) =>
            {
                if (qty > 1)
                {
                    qty--;
                    lblJumlahQty.Text = qty.ToString();
                }
            };
            btnTambahQty.Click += (s, e) =>
            {
                if (qty < menu.Stok)
                {
                    qty++;
                    lblJumlahQty.Text = qty.ToString();
                }
            };

            Guna2Button btnTambahKeranjang = new Guna2Button
            {
                Text = habis ? "Stok Habis" : "Tambahkan Keranjang",
                Location = new Point(12, 246),
                Size = new Size(340, 38),
                BorderRadius = 8,
                FillColor = habis ? Color.FromArgb(148, 163, 184) : WarnaUtama,
                ForeColor = Color.White,
                Font = BuatFont(9.5F, FontStyle.Bold),
                Cursor = habis ? Cursors.No : Cursors.Hand,
                Enabled = !habis
            };

            btnTambahKeranjang.Click += (s, e) =>
            {
                if (menu.Stok <= 0)
                {
                    MessageBox.Show("Stok '" + menu.NamaMenu + "' sedang habis.", "Stok Habis",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (qty <= 0) qty = 1;
                TambahKeKeranjang(menu, cup, es, gula, qty);
                qty = 1;
                lblJumlahQty.Text = "1";
            };

            pnlKartuMenu.Controls.AddRange(new Control[] { btnKurangiQty, lblJumlahQty, btnTambahQty, btnTambahKeranjang });
            return pnlKartuMenu;
        }

        private Label BuatLabelKecil(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(130, 18),
                Font = BuatFont(8F, FontStyle.Bold),
                ForeColor = WarnaMuted
            };
        }

        private Guna2Button BuatTombolStepper(string text, int x, int y)
        {
            return new Guna2Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(34, 32),
                BorderRadius = 6,
                BorderThickness = 1,
                BorderColor = WarnaBorder,
                FillColor = Color.White,
                ForeColor = WarnaUtama,
                Font = BuatFont(10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private Guna2Button[] BuatChipGroup(string[] values, int startX, int y, int width, string defaultVal, Action<string> onSelect)
        {
            Guna2Button[] buttons = new Guna2Button[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                string val = values[i];
                bool aktif = string.Equals(val, defaultVal, StringComparison.OrdinalIgnoreCase);
                Guna2Button btn = new Guna2Button
                {
                    Text = val,
                    Location = new Point(startX + i * (width + 4), y),
                    Size = new Size(width, 30),
                    BorderRadius = 6,
                    BorderThickness = 1,
                    BorderColor = aktif ? WarnaUtama : WarnaBorder,
                    FillColor = aktif ? WarnaUtama : Color.White,
                    ForeColor = aktif ? Color.White : WarnaTeks,
                    Font = BuatFont(8F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                buttons[i] = btn;
            }

            foreach (Guna2Button b in buttons)
            {
                Guna2Button clicked = b;
                clicked.Click += (s, e) =>
                {
                    foreach (Guna2Button other in buttons)
                    {
                        bool isSelected = other == clicked;
                        other.FillColor = isSelected ? WarnaUtama : Color.White;
                        other.BorderColor = isSelected ? WarnaUtama : WarnaBorder;
                        other.ForeColor = isSelected ? Color.White : WarnaTeks;
                    }
                    onSelect(clicked.Text);
                };
            }

            return buttons;
        }

        private void TambahKeKeranjang(Models.Menu menu, string cup, string es, string gula, int qty)
        {
            int totalDiKeranjang = _keranjang.Where(c => c.IdMenu == menu.IdMenu).Sum(c => c.Jumlah);
            if (totalDiKeranjang + qty > menu.Stok)
            {
                MessageBox.Show(
                    string.Format("Jumlah melebihi stok tersedia untuk '{0}' (stok: {1}, di keranjang: {2}).",
                        menu.NamaMenu, menu.Stok, totalDiKeranjang),
                    "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartItem existing = _keranjang.FirstOrDefault(c =>
                c.IdMenu == menu.IdMenu &&
                string.Equals(c.UkuranCup ?? "", cup ?? "", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.TakaranEs ?? "", es ?? "", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.TakaranGula ?? "", gula ?? "", StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.Jumlah += qty;
            }
            else
            {
                _keranjang.Add(new CartItem
                {
                    IdMenu = menu.IdMenu,
                    NamaMenu = menu.NamaMenu,
                    HargaSatuan = menu.Harga,
                    UkuranCup = cup,
                    TakaranEs = es,
                    TakaranGula = gula,
                    Jumlah = qty
                });
            }

            RenderKeranjang();
        }

        private void RenderKeranjang()
        {
            flpKeranjangItem.SuspendLayout();
            flpKeranjangItem.Controls.Clear();

            int totalItem = _keranjang.Sum(c => c.Jumlah);
            lblJudulKeranjang.Text = "Keranjang (" + totalItem + ")";

            if (_keranjang.Count == 0)
            {
                Label lblKosong = new Label
                {
                    Text = "Keranjang masih kosong.\nPilih menu di sebelah kiri.",
                    Size = new Size(250, 48),
                    Font = BuatFont(8.5F, FontStyle.Italic),
                    ForeColor = WarnaMuted,
                    Margin = new Padding(4, 16, 4, 4)
                };
                flpKeranjangItem.Controls.Add(lblKosong);
            }
            else
            {
                foreach (CartItem item in _keranjang.ToList())
                {
                    flpKeranjangItem.Controls.Add(BuatItemKeranjangCard(item));
                }
            }

            flpKeranjangItem.ResumeLayout();

            RingkasanKeranjang ringkasan = _kasirService.HitungRingkasanKeranjang(_keranjang);
            lblNilaiSubtotal.Text = UiHelper.FormatRupiah(ringkasan.Subtotal);
            lblNilaiPpn.Text = UiHelper.FormatRupiah(ringkasan.Ppn);
            lblNilaiTotal.Text = UiHelper.FormatRupiah(ringkasan.TotalHarga);
        }

        private Control BuatItemKeranjangCard(CartItem item)
        {
            Guna2Panel pnlItem = new Guna2Panel
            {
                Size = new Size(252, 76),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = WarnaBorder,
                FillColor = Color.White,
                Margin = new Padding(0, 0, 0, 6)
            };

            Label lblNamaItem = new Label
            {
                Text = item.NamaMenu,
                Location = new Point(8, 6),
                Size = new Size(236, 20),
                Font = BuatFont(9F, FontStyle.Bold),
                ForeColor = WarnaTeks,
                AutoEllipsis = true
            };

            string detailVarian = string.IsNullOrEmpty(item.UkuranCup)
                ? "Reguler"
                : string.Format("Cup {0} • Es {1} • Gula {2}", item.UkuranCup, item.TakaranEs ?? "-", item.TakaranGula ?? "-");

            Label lblVarianItem = new Label
            {
                Text = detailVarian,
                Location = new Point(8, 26),
                Size = new Size(236, 16),
                Font = BuatFont(7.5F),
                ForeColor = WarnaMuted,
                AutoEllipsis = true
            };

            Label lblSubtotalItem = new Label
            {
                Text = UiHelper.FormatRupiah(item.SubtotalItem),
                Location = new Point(8, 48),
                Size = new Size(124, 20),
                Font = BuatFont(8.5F, FontStyle.Bold),
                ForeColor = WarnaUtama
            };

            // Guna2Button menyisakan margin internal horizontal ~20px; lebar >= 32px dibutuhkan agar simbol "-"/"+" tergambar.
            Guna2Button btnKurangQty = new Guna2Button
            {
                Name = "btnKurangQty",
                Text = "-",
                Location = new Point(138, 43),
                Size = new Size(34, 26),
                BorderRadius = 6,
                BorderThickness = 1,
                BorderColor = WarnaBorder,
                FillColor = Color.FromArgb(241, 245, 249),
                ForeColor = WarnaTeks,
                Font = BuatFont(9F, FontStyle.Bold),
                Padding = new Padding(0),
                TextOffset = new Point(0, 0),
                TextAlign = HorizontalAlignment.Center,
                Cursor = Cursors.Hand
            };
            Label lblQtyItem = new Label
            {
                Name = "lblQtyItem",
                Text = item.Jumlah.ToString(),
                Location = new Point(174, 43),
                Size = new Size(28, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = BuatFont(9F, FontStyle.Bold),
                ForeColor = WarnaTeks
            };
            Guna2Button btnTambahQty = new Guna2Button
            {
                Name = "btnTambahQty",
                Text = "+",
                Location = new Point(204, 43),
                Size = new Size(34, 26),
                BorderRadius = 6,
                BorderThickness = 1,
                BorderColor = WarnaUtama,
                FillColor = WarnaUtama,
                ForeColor = Color.White,
                Font = BuatFont(9F, FontStyle.Bold),
                Padding = new Padding(0),
                TextOffset = new Point(0, 0),
                TextAlign = HorizontalAlignment.Center,
                Cursor = Cursors.Hand
            };

            btnKurangQty.Click += (s, e) =>
            {
                item.Jumlah--;
                if (item.Jumlah <= 0) _keranjang.Remove(item);
                RenderKeranjang();
            };
            btnTambahQty.Click += (s, e) =>
            {
                Models.Menu menu = _daftarMenu.FirstOrDefault(m => m.IdMenu == item.IdMenu);
                int totalDiKeranjang = _keranjang.Where(c => c.IdMenu == item.IdMenu).Sum(c => c.Jumlah);
                if (menu != null && totalDiKeranjang + 1 > menu.Stok)
                {
                    MessageBox.Show("Stok '" + menu.NamaMenu + "' tidak mencukupi.", "Stok Terbatas",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                item.Jumlah++;
                RenderKeranjang();
            };

            pnlItem.Controls.AddRange(new Control[]
            {
                lblNamaItem, lblVarianItem, lblSubtotalItem, btnKurangQty, lblQtyItem, btnTambahQty
            });
            btnKurangQty.BringToFront();
            btnTambahQty.BringToFront();
            return pnlItem;
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if (_keranjang.Count == 0)
            {
                MessageBox.Show("Keranjang belanja masih kosong.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNamaPelanggan.Text))
            {
                MessageBox.Show("Nama pelanggan wajib diisi sebelum melanjutkan pembayaran.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamaPelanggan.Focus();
                return;
            }

            string namaPelanggan = txtNamaPelanggan.Text.Trim();
            RingkasanKeranjang ringkasan = _kasirService.HitungRingkasanKeranjang(_keranjang);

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

                using (ModalBayar modal = new ModalBayar(_keranjang, namaPelanggan, ringkasan))
                {
                    modal.StartPosition = FormStartPosition.CenterParent;
                    if (modal.ShowDialog(overlay) == DialogResult.OK || modal.TransaksiBerhasil != null)
                    {
                        _keranjang.Clear();
                        txtNamaPelanggan.Text = "";
                        RenderKeranjang();
                        MuatKatalogMenu();
                    }
                }

                overlay.Close();
            }
        }

        private void btnNavRiwayat_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (FormRiwayat halamanRiwayat = new FormRiwayat())
            {
                halamanRiwayat.StartPosition = FormStartPosition.Manual;
                halamanRiwayat.Location = this.Location;
                if (halamanRiwayat.ShowDialog() == DialogResult.Abort)
                {
                    FormLogin.Logout(this);
                    return;
                }
            }
            this.Show();
            MuatKatalogMenu();
        }

        private void btnNavKasir_Click(object sender, EventArgs e)
        {
            MuatKatalogMenu();
        }
    }
}
