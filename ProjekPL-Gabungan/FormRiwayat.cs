using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormRiwayat : Form
    {
        private class RowSlot
        {
            public Guna2Panel Panel;
            public Guna2HtmlLabel LblNo;
            public Guna2HtmlLabel LblWaktu;
            public Guna2HtmlLabel LblKasir;
            public Guna2HtmlLabel LblMetode;
            public Guna2HtmlLabel LblTotal;
            public Guna2Button BtnStatus;
            public Guna2Button BtnDetail;
        }

        private readonly KasirService _kasirService = new KasirService();
        private List<Transaksi> _daftarTransaksi = new List<Transaksi>();
        private TransaksiDetailView _detailTerpilih;

        private RowSlot[] _rowSlots;
        private Guna2Button[] _tombolFilter;
        private FlowLayoutPanel flpItemDetailTransaksi;

        private string _filterStatus;
        private string _filterMetode;
        private int _halamanAktif = 1;
        private const int DATA_PER_HALAMAN = 5;

        private static readonly Color WarnaUtama = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);
        private static readonly Color WarnaTeks = Color.FromArgb(22, 48, 63);
        private static readonly Color WarnaMuted = Color.FromArgb(100, 116, 139);

        public FormRiwayat()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);
            SiapkanSlotDanPanel();
            HubungkanEvent();
        }

        private Font BuatFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = FontFamily.Families.Any(f => f.Name == "Poppins") ? "Poppins" : "Segoe UI";
            return UiHelper.CreateFixedFont(family, size, style);
        }

        private void SiapkanSlotDanPanel()
        {
            _rowSlots = new[]
            {
                new RowSlot { Panel = pnlBarisTransaksi1, LblNo = lblNoFakturBaris1, LblWaktu = lblWaktuBaris1, LblKasir = lblKasirBaris1, LblMetode = lblMetodeBaris1, LblTotal = lblTotalBaris1, BtnStatus = btnStatusBaris1, BtnDetail = btnDetailBaris1 },
                new RowSlot { Panel = pnlBarisTransaksi2, LblNo = lblNoFakturBaris2, LblWaktu = lblWaktuBaris2, LblKasir = lblKasirBaris2, LblMetode = lblMetodeBaris2, LblTotal = lblTotalBaris2, BtnStatus = btnStatusBaris2, BtnDetail = btnDetailBaris2 },
                new RowSlot { Panel = pnlBarisTransaksi3, LblNo = lblNoFakturBaris3, LblWaktu = lblWaktuBaris3, LblKasir = lblKasirBaris3, LblMetode = lblMetodeBaris3, LblTotal = lblTotalBaris3, BtnStatus = btnStatusBaris3, BtnDetail = btnDetailBaris3 },
                new RowSlot { Panel = pnlBarisTransaksi4, LblNo = lblNoFakturBaris4, LblWaktu = lblWaktuBaris4, LblKasir = lblKasirBaris4, LblMetode = lblMetodeBaris4, LblTotal = lblTotalBaris4, BtnStatus = btnStatusBaris4, BtnDetail = btnDetailBaris4 },
                new RowSlot { Panel = pnlBarisTransaksi5, LblNo = lblNoFakturBaris5, LblWaktu = lblWaktuBaris5, LblKasir = lblKasirBaris5, LblMetode = lblMetodeBaris5, LblTotal = lblTotalBaris5, BtnStatus = btnStatusBaris5, BtnDetail = btnDetailBaris5 }
            };

            _tombolFilter = new[]
            {
                btnFilterSemua, btnFilterSukses, btnFilterBatal, btnFilterTunai, btnFilterQris
            };

            foreach (Control c in pnlItemDetail.Controls) c.Visible = false;
            flpItemDetailTransaksi = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                BackColor = Color.Transparent,
                Padding = new Padding(2)
            };
            pnlItemDetail.Controls.Add(flpItemDetailTransaksi);
            flpItemDetailTransaksi.BringToFront();
        }

        private void HubungkanEvent()
        {
            btnLogout.Click += btnLogout_Click;
            btnNavRiwayat.Click += btnNavRiwayat_Click;

            btnFilterSemua.Click += (s, e) => SetFilter(btnFilterSemua, null, null);
            btnFilterSukses.Click += (s, e) => SetFilter(btnFilterSukses, "Lunas", null);
            btnFilterBatal.Click += (s, e) => SetFilter(btnFilterBatal, "Batal", null);
            btnFilterTunai.Click += (s, e) => SetFilter(btnFilterTunai, null, "Tunai");
            btnFilterQris.Click += (s, e) => SetFilter(btnFilterQris, null, "QRIS");

            txtCariNoTransaksi.TextChanged += txtCariNoTransaksi_TextChanged;

            btnHalamanSebelumnya.Click += btnHalamanSebelumnya_Click;
            btnHalaman1.Click += btnHalaman1_Click;
            btnHalaman2.Click += btnHalaman2_Click;
            btnHalaman3.Click += btnHalaman3_Click;
            btnHalamanSelanjutnya.Click += btnHalamanSelanjutnya_Click;

            foreach (RowSlot slot in _rowSlots)
            {
                RowSlot currentSlot = slot;
                currentSlot.BtnDetail.Click += (s, e) =>
                {
                    Transaksi trx = currentSlot.Panel.Tag as Transaksi;
                    if (trx != null) TampilkanDetailTransaksi(trx.IdTransaksi);
                };
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private void btnNavRiwayat_Click(object sender, EventArgs e)
        {
            MuatRiwayatTransaksi();
        }

        private void txtCariNoTransaksi_TextChanged(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            MuatRiwayatTransaksi();
        }

        private void btnHalamanSebelumnya_Click(object sender, EventArgs e)
        {
            if (_halamanAktif > 1)
            {
                _halamanAktif--;
                RenderBarisHalaman();
            }
        }

        private void btnHalaman1_Click(object sender, EventArgs e)
        {
            _halamanAktif = 1;
            RenderBarisHalaman();
        }

        private void btnHalaman2_Click(object sender, EventArgs e)
        {
            _halamanAktif = 2;
            RenderBarisHalaman();
        }

        private void btnHalaman3_Click(object sender, EventArgs e)
        {
            _halamanAktif = 3;
            RenderBarisHalaman();
        }

        private void btnHalamanSelanjutnya_Click(object sender, EventArgs e)
        {
            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarTransaksi.Count / DATA_PER_HALAMAN));
            if (_halamanAktif < totalHal)
            {
                _halamanAktif++;
                RenderBarisHalaman();
            }
        }

        private void FormRiwayat_Load(object sender, EventArgs e)
        {
            TampilkanProfilUser();
            SetFilter(btnFilterSemua, null, null);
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

        private void SetFilter(Guna2Button aktif, string status, string metode)
        {
            _filterStatus = status;
            _filterMetode = metode;
            _halamanAktif = 1;

            foreach (Guna2Button btn in _tombolFilter)
            {
                bool isAktif = btn == aktif;
                btn.FillColor = isAktif ? WarnaUtama : Color.White;
                btn.ForeColor = isAktif ? Color.White : WarnaTeks;
                btn.BorderColor = isAktif ? WarnaUtama : WarnaBorder;
                btn.BorderThickness = 1;
            }

            MuatRiwayatTransaksi();
        }

        private void MuatRiwayatTransaksi()
        {
            string keyword = (txtCariNoTransaksi.Text ?? "").Trim();
            ServiceResult<List<Transaksi>> res = _kasirService.GetRiwayatTransaksi(
                string.IsNullOrEmpty(keyword) ? null : keyword,
                _filterStatus,
                _filterMetode,
                null,
                null);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _daftarTransaksi = res.Data ?? new List<Transaksi>();
            RenderBarisHalaman();

            if (_daftarTransaksi.Count > 0)
            {
                TampilkanDetailTransaksi(_daftarTransaksi[0].IdTransaksi);
            }
            else
            {
                KosongkanDetail();
            }
        }

        private void RenderBarisHalaman()
        {
            int totalHal = Math.Max(1, (int)Math.Ceiling((double)_daftarTransaksi.Count / DATA_PER_HALAMAN));
            if (_halamanAktif > totalHal) _halamanAktif = totalHal;

            List<Transaksi> halaman = _daftarTransaksi
                .Skip((_halamanAktif - 1) * DATA_PER_HALAMAN)
                .Take(DATA_PER_HALAMAN)
                .ToList();

            for (int i = 0; i < _rowSlots.Length; i++)
            {
                RowSlot slot = _rowSlots[i];
                if (i < halaman.Count)
                {
                    Transaksi trx = halaman[i];
                    slot.Panel.Visible = true;
                    slot.Panel.Tag = trx;
                    slot.LblNo.Text = trx.NoFaktur;
                    slot.LblWaktu.Text = UiHelper.FormatJam(trx.TanggalTransaksi);
                    slot.LblKasir.Text = string.IsNullOrWhiteSpace(trx.NamaKasir) ? "-" : trx.NamaKasir;
                    slot.LblMetode.Text = trx.MetodePembayaran;
                    slot.LblTotal.Text = UiHelper.FormatRupiah(trx.TotalHarga);

                    bool batal = string.Equals(trx.StatusTransaksi, "Batal", StringComparison.OrdinalIgnoreCase);
                    slot.BtnStatus.Text = batal ? "Batal" : "Lunas";
                    slot.BtnStatus.FillColor = batal ? Color.FromArgb(254, 226, 226) : Color.FromArgb(209, 250, 229);
                    slot.BtnStatus.ForeColor = batal ? Color.FromArgb(185, 28, 28) : Color.FromArgb(21, 128, 61);
                }
                else
                {
                    slot.Panel.Visible = false;
                    slot.Panel.Tag = null;
                }
            }

            lblInfoRiwayat.Text = string.Format("Menampilkan {0} dari {1} catatan", halaman.Count, _daftarTransaksi.Count);
            UiHelper.UpdatePagination(
                btnHalamanSebelumnya,
                btnHalamanSelanjutnya,
                new[] { btnHalaman1, btnHalaman2, btnHalaman3 },
                _halamanAktif,
                totalHal,
                Color.FromArgb(22, 48, 63),
                Color.FromArgb(172, 180, 194),
                Color.FromArgb(22, 48, 63));
        }

        private void KosongkanDetail()
        {
            _detailTerpilih = null;
            btnNoFakturDetail.Text = "-";
            lblWaktuDetail.Text = "Waktu: -";
            lblKasirDetail.Text = "Kasir: -";
            lblPelangganDetail.Text = "Pelanggan: -";
            flpItemDetailTransaksi.Controls.Clear();
            lblNilaiSubtotalDetail.Text = "Rp 0";
            lblNilaiPpnDetail.Text = "Rp 0";
            lblNilaiTotalDetail.Text = "Rp 0";
            lblNilaiMetodeDetail.Text = "-";
            lblNilaiDiterimaDetail.Text = "Rp 0";
            lblNilaiKembalianDetail.Text = "Rp 0";
            btnCetakStruk.Enabled = false;
            btnBatalkanTransaksi.Enabled = false;
        }

        private void TampilkanDetailTransaksi(int idTransaksi)
        {
            ServiceResult<TransaksiDetailView> res = _kasirService.GetDetailTransaksi(idTransaksi);
            if (!res.Sukses || res.Data == null || res.Data.Header == null)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _detailTerpilih = res.Data;
            Transaksi h = _detailTerpilih.Header;

            btnNoFakturDetail.Text = h.NoFaktur;
            lblWaktuDetail.Text = "Waktu: " + UiHelper.FormatWaktuLengkap(h.TanggalTransaksi);
            lblKasirDetail.Text = "Kasir: " + (string.IsNullOrWhiteSpace(h.NamaKasir) ? "-" : h.NamaKasir);
            lblPelangganDetail.Text = "Pelanggan: " + (string.IsNullOrWhiteSpace(h.NamaPelanggan) ? "Umum" : h.NamaPelanggan);

            flpItemDetailTransaksi.SuspendLayout();
            flpItemDetailTransaksi.Controls.Clear();
            foreach (DetailTransaksi d in _detailTerpilih.Items)
            {
                Panel pnlRowItem = new Panel
                {
                    Width = 192,
                    Height = 52,
                    Margin = new Padding(0, 0, 0, 4),
                    BackColor = Color.FromArgb(248, 250, 252)
                };

                Label lblNamaItem = new Label
                {
                    Text = string.Format("{0} ({1}x)", d.NamaMenu, d.Jumlah),
                    Location = new Point(4, 4),
                    Size = new Size(184, 18),
                    Font = BuatFont(8F, FontStyle.Bold),
                    ForeColor = WarnaTeks,
                    AutoEllipsis = true
                };

                string varian = string.IsNullOrWhiteSpace(d.UkuranCup)
                    ? "Reguler"
                    : string.Format("Cup {0} • Es {1} • Gula {2}", d.UkuranCup, d.TakaranEs ?? "-", d.TakaranGula ?? "-");

                Label lblVarianItem = new Label
                {
                    Text = varian,
                    Location = new Point(4, 21),
                    Size = new Size(184, 14),
                    Font = BuatFont(7F),
                    ForeColor = WarnaMuted,
                    AutoEllipsis = true
                };

                Label lblHargaItem = new Label
                {
                    Text = string.Format("{0}  →  {1}", UiHelper.FormatRupiah(d.HargaSatuan), UiHelper.FormatRupiah(d.SubtotalItem)),
                    Location = new Point(4, 35),
                    Size = new Size(184, 15),
                    Font = BuatFont(7.5F, FontStyle.Bold),
                    ForeColor = WarnaUtama
                };

                pnlRowItem.Controls.AddRange(new Control[] { lblNamaItem, lblVarianItem, lblHargaItem });
                flpItemDetailTransaksi.Controls.Add(pnlRowItem);
            }
            flpItemDetailTransaksi.ResumeLayout();

            lblNilaiSubtotalDetail.Text = UiHelper.FormatRupiah(h.Subtotal);
            lblNilaiPpnDetail.Text = UiHelper.FormatRupiah(h.Ppn);
            lblNilaiTotalDetail.Text = UiHelper.FormatRupiah(h.TotalHarga);
            lblNilaiMetodeDetail.Text = h.MetodePembayaran;
            lblNilaiDiterimaDetail.Text = UiHelper.FormatRupiah(h.JumlahBayar);
            lblNilaiKembalianDetail.Text = UiHelper.FormatRupiah(h.Kembalian);

            bool sudahBatal = string.Equals(h.StatusTransaksi, "Batal", StringComparison.OrdinalIgnoreCase);
            btnCetakStruk.Enabled = true;
            btnBatalkanTransaksi.Enabled = !sudahBatal;
        }

        private void btnCetakStruk_Click(object sender, EventArgs e)
        {
            if (_detailTerpilih == null || _detailTerpilih.Header == null) return;

            Transaksi h = _detailTerpilih.Header;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========== CAFFEKU ==========");
            sb.AppendLine("No. Faktur : " + h.NoFaktur);
            sb.AppendLine("Waktu      : " + UiHelper.FormatWaktuLengkap(h.TanggalTransaksi));
            sb.AppendLine("Kasir      : " + (h.NamaKasir ?? "-"));
            sb.AppendLine("Pelanggan  : " + (h.NamaPelanggan ?? "Umum"));
            sb.AppendLine("Status     : " + h.StatusTransaksi);
            sb.AppendLine("-----------------------------");
            foreach (DetailTransaksi d in _detailTerpilih.Items)
            {
                sb.AppendLine(string.Format("{0} x{1}  {2}", d.NamaMenu, d.Jumlah, UiHelper.FormatRupiah(d.SubtotalItem)));
                if (!string.IsNullOrWhiteSpace(d.UkuranCup))
                {
                    sb.AppendLine(string.Format("   Cup {0} | Es {1} | Gula {2}", d.UkuranCup, d.TakaranEs ?? "-", d.TakaranGula ?? "-"));
                }
            }
            sb.AppendLine("-----------------------------");
            sb.AppendLine("Sub Total  : " + UiHelper.FormatRupiah(h.Subtotal));
            sb.AppendLine("PPN (10%)  : " + UiHelper.FormatRupiah(h.Ppn));
            sb.AppendLine("Total      : " + UiHelper.FormatRupiah(h.TotalHarga));
            sb.AppendLine("Metode     : " + h.MetodePembayaran);
            sb.AppendLine("Diterima   : " + UiHelper.FormatRupiah(h.JumlahBayar));
            sb.AppendLine("Kembalian  : " + UiHelper.FormatRupiah(h.Kembalian));
            sb.AppendLine("=============================");

            MessageBox.Show(sb.ToString(), "Struk Transaksi - " + h.NoFaktur,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBatalkanTransaksi_Click(object sender, EventArgs e)
        {
            if (_detailTerpilih == null || _detailTerpilih.Header == null) return;

            Transaksi h = _detailTerpilih.Header;
            if (MessageBox.Show(
                "Yakin ingin membatalkan transaksi '" + h.NoFaktur + "'?\nStok produk akan dikembalikan secara otomatis.",
                "Konfirmasi Pembatalan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ServiceResult res = _kasirService.BatalkanTransaksi(h.IdTransaksi);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Membatalkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.Pesan, "Transaksi Dibatalkan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            int idSebelumnya = h.IdTransaksi;
            MuatRiwayatTransaksi();
            if (_daftarTransaksi.Any(t => t.IdTransaksi == idSebelumnya))
            {
                TampilkanDetailTransaksi(idSebelumnya);
            }
        }

        private void btnNavKasir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
