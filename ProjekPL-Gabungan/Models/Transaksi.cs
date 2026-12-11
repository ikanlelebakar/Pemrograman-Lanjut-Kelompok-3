namespace ProjekPL_Gabungan.Models
{
    public class Transaksi
    {
        public int IdTransaksi { get; set; }
        public string NoFaktur { get; set; }
        public string TanggalTransaksi { get; set; }
        public int IdUser { get; set; }
        public string NamaKasir { get; set; }
        public string NamaPelanggan { get; set; }
        public double Subtotal { get; set; }
        public double Ppn { get; set; }
        public double TotalHarga { get; set; }
        public string MetodePembayaran { get; set; }
        public double JumlahBayar { get; set; }
        public double Kembalian { get; set; }
        public string StatusTransaksi { get; set; }
    }
}
