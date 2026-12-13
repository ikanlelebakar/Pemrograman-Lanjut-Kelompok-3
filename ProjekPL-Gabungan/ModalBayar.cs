using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class ModalBayar : Form
    {
        private readonly KasirService _kasirService = new KasirService();
        private readonly List<CartItem> _keranjang;
        private readonly string _namaPelanggan;
        private readonly RingkasanKeranjang _ringkasan;
        private string _metodePembayaran = "Tunai";

        private static readonly Color WarnaAktif = Color.FromArgb(29, 64, 82);
        private static readonly Color WarnaNormal = Color.White;
        private static readonly Color WarnaBorder = Color.FromArgb(213, 224, 229);

        public Transaksi TransaksiBerhasil { get; private set; }

        public ModalBayar()
            : this(new List<CartItem>(), "Umum", new RingkasanKeranjang())
        {
        }

        public ModalBayar(List<CartItem> keranjang, string namaPelanggan, RingkasanKeranjang ringkasan)
        {
            InitializeComponent();
            _keranjang = keranjang ?? new List<CartItem>();
            _namaPelanggan = string.IsNullOrWhiteSpace(namaPelanggan) ? "Umum" : namaPelanggan.Trim();
            _ringkasan = ringkasan ?? _kasirService.HitungRingkasanKeranjang(_keranjang);

            HubungkanEvent();
        }

        private void HubungkanEvent()
        {
            txtNominalDiterima.TextChanged += txtNominalDiterima_TextChanged;
            btnNominal30Ribu.Click += btnNominal30Ribu_Click;
            btnNominal50Ribu.Click += btnNominal50Ribu_Click;
            btnNominal100Ribu.Click += btnNominal100Ribu_Click;
            btnUangPas.Click += btnUangPas_Click;
            btnKonfirmasiCetak.Click += btnKonfirmasiCetak_Click;
        }

        private void ModalBayar_Load(object sender, EventArgs e)
        {
            lblTotalBayar.Text = "Total Bayar: " + UiHelper.FormatRupiah(_ringkasan.TotalHarga);
            PilihMetode("Tunai");
            txtNominalDiterima.Text = "";
            HitungDanTampilkanKembalian();
        }

        private void txtNominalDiterima_TextChanged(object sender, EventArgs e)
        {
            HitungDanTampilkanKembalian();
        }

        private void btnNominal30Ribu_Click(object sender, EventArgs e)
        {
            SetNominalDiterima(30000);
        }

        private void btnNominal50Ribu_Click(object sender, EventArgs e)
        {
            SetNominalDiterima(50000);
        }

        private void btnNominal100Ribu_Click(object sender, EventArgs e)
        {
            SetNominalDiterima(100000);
        }

        private void btnUangPas_Click(object sender, EventArgs e)
        {
            SetNominalDiterima(_ringkasan.TotalHarga);
        }

        private void PilihMetode(string metode)
        {
            _metodePembayaran = metode;
            bool isTunai = string.Equals(metode, "Tunai", StringComparison.OrdinalIgnoreCase);

            btnMetodeTunai.FillColor = isTunai ? WarnaAktif : WarnaNormal;
            btnMetodeTunai.ForeColor = isTunai ? Color.White : WarnaAktif;
            btnMetodeTunai.BorderColor = isTunai ? WarnaAktif : WarnaBorder;

            btnMetodeQris.FillColor = !isTunai ? WarnaAktif : WarnaNormal;
            btnMetodeQris.ForeColor = !isTunai ? Color.White : WarnaAktif;
            btnMetodeQris.BorderColor = !isTunai ? WarnaAktif : WarnaBorder;

            txtNominalDiterima.ReadOnly = !isTunai;
            btnNominal30Ribu.Enabled = isTunai;
            btnNominal50Ribu.Enabled = isTunai;
            btnNominal100Ribu.Enabled = isTunai;
            btnUangPas.Enabled = isTunai;

            if (!isTunai)
            {
                txtNominalDiterima.Text = _ringkasan.TotalHarga.ToString("0");
            }
            else if (string.IsNullOrWhiteSpace(txtNominalDiterima.Text))
            {
                txtNominalDiterima.Focus();
            }

            HitungDanTampilkanKembalian();
        }

        private void SetNominalDiterima(double nominal)
        {
            if (!string.Equals(_metodePembayaran, "Tunai", StringComparison.OrdinalIgnoreCase))
            {
                PilihMetode("Tunai");
            }
            txtNominalDiterima.Text = nominal.ToString("0");
            HitungDanTampilkanKembalian();
        }

        private void HitungDanTampilkanKembalian()
        {
            double bayar = string.Equals(_metodePembayaran, "QRIS", StringComparison.OrdinalIgnoreCase)
                ? _ringkasan.TotalHarga
                : UiHelper.ParseRupiah(txtNominalDiterima.Text);

            ServiceResult<double> res = _kasirService.HitungKembalian(_ringkasan.TotalHarga, bayar);
            if (res.Sukses)
            {
                lblNilaiKembalian.Text = UiHelper.FormatRupiah(res.Data);
                lblNilaiKembalian.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                double kurang = Math.Max(0, _ringkasan.TotalHarga - bayar);
                lblNilaiKembalian.Text = "Kurang " + UiHelper.FormatRupiah(kurang);
                lblNilaiKembalian.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private void btnKonfirmasiCetak_Click(object sender, EventArgs e)
        {
            double jumlahBayar = string.Equals(_metodePembayaran, "QRIS", StringComparison.OrdinalIgnoreCase)
                ? _ringkasan.TotalHarga
                : UiHelper.ParseRupiah(txtNominalDiterima.Text);

            ServiceResult<Transaksi> res = _kasirService.ProsesPembayaran(
                _keranjang,
                _namaPelanggan,
                _metodePembayaran,
                jumlahBayar);

            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Pembayaran Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TransaksiBerhasil = res.Data;
            string info = string.Format(
                "Pembayaran berhasil!\n\nNo. Faktur : {0}\nPelanggan  : {1}\nMetode     : {2}\nTotal      : {3}\nDiterima   : {4}\nKembalian  : {5}",
                TransaksiBerhasil.NoFaktur,
                TransaksiBerhasil.NamaPelanggan,
                TransaksiBerhasil.MetodePembayaran,
                UiHelper.FormatRupiah(TransaksiBerhasil.TotalHarga),
                UiHelper.FormatRupiah(TransaksiBerhasil.JumlahBayar),
                UiHelper.FormatRupiah(TransaksiBerhasil.Kembalian));

            MessageBox.Show(info, "Transaksi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnTutupModal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnMetodeTunai_Click(object sender, EventArgs e)
        {
            PilihMetode("Tunai");
        }

        private void btnMetodeQris_Click(object sender, EventArgs e)
        {
            PilihMetode("QRIS");
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
