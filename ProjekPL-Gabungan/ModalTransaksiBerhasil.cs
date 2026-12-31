using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class ModalTransaksiBerhasil : Form
    {
        private readonly Transaksi _transaksi;
        private readonly List<CartItem> _items;

        public ModalTransaksiBerhasil()
            : this(new Transaksi(), new List<CartItem>())
        {
        }

        public ModalTransaksiBerhasil(Transaksi transaksi, List<CartItem> items)
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);
            _transaksi = transaksi ?? new Transaksi();
            _items = items != null ? new List<CartItem>(items) : new List<CartItem>();
            TampilkanData();
        }

        private void TampilkanData()
        {
            lblNoFaktur.Text = "No. Faktur: " + (string.IsNullOrWhiteSpace(_transaksi.NoFaktur) ? "-" : _transaksi.NoFaktur);
            lblNamaPelanggan.Text = string.IsNullOrWhiteSpace(_transaksi.NamaPelanggan) ? "-" : _transaksi.NamaPelanggan;
            lblMetodeBayar.Text = string.IsNullOrWhiteSpace(_transaksi.MetodePembayaran) ? "-" : _transaksi.MetodePembayaran;
            lblTotalBayar.Text = UiHelper.FormatRupiah(_transaksi.TotalHarga);
            lblUangBayar.Text = UiHelper.FormatRupiah(_transaksi.JumlahBayar);
            lblKembalian.Text = UiHelper.FormatRupiah(_transaksi.Kembalian);
        }

        private void ModalTransaksiBerhasil_Load(object sender, EventArgs e)
        {
            this.ActiveControl = btnSelesai;
        }

        private void btnSelesai_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCetakStruk_Click(object sender, EventArgs e)
        {
            try
            {
                using (PrintDocument doc = new PrintDocument())
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    doc.DocumentName = "Struk " + (_transaksi.NoFaktur ?? "");
                    doc.DefaultPageSettings.PaperSize = new PaperSize("Struk 80mm", 315, HitungTinggiStruk());
                    doc.DefaultPageSettings.Margins = new Margins(12, 12, 12, 12);
                    doc.PrintPage += DokumenStruk_PrintPage;

                    preview.Document = doc;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.Width = 480;
                    preview.Height = 700;
                    preview.ShowIcon = false;
                    preview.Text = "Preview Struk - " + (_transaksi.NoFaktur ?? "");
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan struk: " + ex.Message, "Cetak Struk",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int HitungTinggiStruk()
        {
            int baris = 22 + (_items.Count * 2);
            foreach (CartItem item in _items)
            {
                if (!string.IsNullOrEmpty(BangunKustomisasi(item)))
                {
                    baris++;
                }
            }
            return (baris * 16) + 60;
        }

        private static string BangunKustomisasi(CartItem item)
        {
            if (item == null) return string.Empty;

            List<string> bagian = new List<string>();
            if (!string.IsNullOrWhiteSpace(item.UkuranCup))
                bagian.Add("Cup: " + item.UkuranCup.Trim());
            if (!string.IsNullOrWhiteSpace(item.TakaranEs))
                bagian.Add("Es: " + item.TakaranEs.Trim());
            if (!string.IsNullOrWhiteSpace(item.TakaranGula))
                bagian.Add("Gula: " + item.TakaranGula.Trim());

            return string.Join(", ", bagian);
        }

        private void DokumenStruk_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            using (Font fontJudul = new Font("Consolas", 11F, FontStyle.Bold))
            using (Font fontNormal = new Font("Consolas", 8F, FontStyle.Regular))
            using (Font fontBold = new Font("Consolas", 8F, FontStyle.Bold))
            {
                string namaKasir = !string.IsNullOrWhiteSpace(_transaksi.NamaKasir)
                    ? _transaksi.NamaKasir
                    : (!string.IsNullOrWhiteSpace(UserSession.CurrentNamaLengkap) ? UserSession.CurrentNamaLengkap : "-");

                TulisTengah(g, "CAFFEKU", fontJudul, ref y, left, width);
                TulisTengah(g, "Struk Pembayaran", fontNormal, ref y, left, width);
                TulisGaris(g, ref y, left, width);

                TulisKiriKanan(g, "No. Faktur", string.IsNullOrWhiteSpace(_transaksi.NoFaktur) ? "-" : _transaksi.NoFaktur, fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Tanggal", UiHelper.FormatWaktuLengkap(_transaksi.TanggalTransaksi), fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Kasir", namaKasir, fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Pelanggan", string.IsNullOrWhiteSpace(_transaksi.NamaPelanggan) ? "-" : _transaksi.NamaPelanggan, fontNormal, ref y, left, width);
                TulisGaris(g, ref y, left, width);

                foreach (CartItem item in _items)
                {
                    if (item == null) continue;
                    TulisKiri(g, item.NamaMenu ?? "-", fontNormal, ref y, left, width);
                    string qtyHarga = string.Format("  {0} x {1}", item.Jumlah, UiHelper.FormatRupiah(item.HargaSatuan));
                    TulisKiriKanan(g, qtyHarga, UiHelper.FormatRupiah(item.SubtotalItem), fontNormal, ref y, left, width);

                    string kustomisasi = BangunKustomisasi(item);
                    if (!string.IsNullOrEmpty(kustomisasi))
                    {
                        TulisKiri(g, "  " + kustomisasi, fontNormal, ref y, left, width);
                    }
                }

                TulisGaris(g, ref y, left, width);
                TulisKiriKanan(g, "Subtotal", UiHelper.FormatRupiah(_transaksi.Subtotal), fontNormal, ref y, left, width);
                TulisKiriKanan(g, "PPN 10%", UiHelper.FormatRupiah(_transaksi.Ppn), fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Total", UiHelper.FormatRupiah(_transaksi.TotalHarga), fontBold, ref y, left, width);
                TulisGaris(g, ref y, left, width);

                TulisKiriKanan(g, "Metode Bayar", string.IsNullOrWhiteSpace(_transaksi.MetodePembayaran) ? "-" : _transaksi.MetodePembayaran, fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Bayar", UiHelper.FormatRupiah(_transaksi.JumlahBayar), fontNormal, ref y, left, width);
                TulisKiriKanan(g, "Kembalian", UiHelper.FormatRupiah(_transaksi.Kembalian), fontNormal, ref y, left, width);
                TulisGaris(g, ref y, left, width);

                y += 4;
                TulisTengah(g, "Terima kasih atas kunjungan Anda!", fontNormal, ref y, left, width);
            }

            e.HasMorePages = false;
        }

        private static void TulisTengah(Graphics g, string text, Font font, ref float y, float left, float width)
        {
            float tinggi = font.GetHeight(g) + 2;
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString(text, font, Brushes.Black, new RectangleF(left, y, width, tinggi), sf);
            }
            y += tinggi;
        }

        private static void TulisKiri(Graphics g, string text, Font font, ref float y, float left, float width)
        {
            float tinggi = font.GetHeight(g) + 2;
            g.DrawString(text, font, Brushes.Black, new RectangleF(left, y, width, tinggi));
            y += tinggi;
        }

        private static void TulisKiriKanan(Graphics g, string kiri, string kanan, Font font, ref float y, float left, float width)
        {
            float tinggi = font.GetHeight(g) + 2;
            RectangleF rect = new RectangleF(left, y, width, tinggi);
            g.DrawString(kiri, font, Brushes.Black, rect);
            using (StringFormat sfKanan = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString(kanan, font, Brushes.Black, rect, sfKanan);
            }
            y += tinggi;
        }

        private static void TulisGaris(Graphics g, ref float y, float left, float width)
        {
            y += 4;
            using (Pen pen = new Pen(Color.Black, 1F) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, left, y, left + width, y);
            }
            y += 6;
        }
    }
}
