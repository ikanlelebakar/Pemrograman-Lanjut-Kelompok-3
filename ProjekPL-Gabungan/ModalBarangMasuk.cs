using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class ModalBarangMasuk : Form
    {
        private readonly StokService _stokService = new StokService();
        private readonly List<Models.Menu> _daftarProduk;

        public RiwayatStok RiwayatBerhasil { get; private set; }
        public string NamaProdukTerpilih { get; private set; }
        public int JumlahMasukTerpilih { get; private set; }

        public ModalBarangMasuk()
            : this(new List<Models.Menu>())
        {
        }

        public ModalBarangMasuk(List<Models.Menu> daftarProduk)
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);
            _daftarProduk = daftarProduk ?? new List<Models.Menu>();
            this.AcceptButton = btnSimpanStokMasuk;
            this.CancelButton = btnBatal;
        }

        private void ModalBarangMasuk_Load(object sender, EventArgs e)
        {
            cmbPilihProduk.DisplayMember = "NamaMenu";
            cmbPilihProduk.ValueMember = "IdMenu";
            cmbPilihProduk.DataSource = _daftarProduk;
            if (_daftarProduk.Count > 0)
            {
                cmbPilihProduk.SelectedIndex = 0;
            }
        }

        private void btnSimpanStokMasuk_Click(object sender, EventArgs e)
        {
            Models.Menu menuTerpilih = cmbPilihProduk.SelectedItem as Models.Menu;
            if (menuTerpilih == null)
            {
                MessageBox.Show("Pilih produk terlebih dahulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int jumlahMasuk = (int)numJumlahMasuk.Value;
            string keterangan = string.IsNullOrWhiteSpace(txtKeterangan.Text)
                ? "Restock supplier"
                : txtKeterangan.Text.Trim();

            ServiceResult<RiwayatStok> res = _stokService.CatatBarangMasuk(menuTerpilih.IdMenu, jumlahMasuk, keterangan);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Mencatat Stok Masuk",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RiwayatBerhasil = res.Data;
            NamaProdukTerpilih = menuTerpilih.NamaMenu;
            JumlahMasukTerpilih = jumlahMasuk;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnTutupModal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
