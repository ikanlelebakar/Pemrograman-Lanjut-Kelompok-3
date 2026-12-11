using System.Collections.Generic;

namespace ProjekPL_Gabungan.Models
{
    public class CartItem
    {
        public int IdMenu { get; set; }
        public string NamaMenu { get; set; }
        public double HargaSatuan { get; set; }
        public string UkuranCup { get; set; }
        public string TakaranEs { get; set; }
        public string TakaranGula { get; set; }
        public int Jumlah { get; set; }
        public double SubtotalItem { get { return Jumlah * HargaSatuan; } }
    }

    public class RingkasanKeranjang
    {
        public double Subtotal { get; set; }
        public double Ppn { get; set; }
        public double TotalHarga { get; set; }
    }

    public class DashboardSummary
    {
        public int TotalCustomer { get; set; }
        public double IncomeHariIni { get; set; }
        public double TotalIncome { get; set; }
        public int TotalPesanan { get; set; }
        public List<Transaksi> RecentOrders { get; set; }
        public List<Menu> PeringatanStok { get; set; }

        public DashboardSummary()
        {
            RecentOrders = new List<Transaksi>();
            PeringatanStok = new List<Menu>();
        }
    }

    public class ProdukSummary
    {
        public int TotalProduk { get; set; }
        public int Tersedia { get; set; }
        public int Menipis { get; set; }
        public int Habis { get; set; }
    }

    public class StokSummary
    {
        public int TotalMasukBulanIni { get; set; }
        public int TotalKeluarBulanIni { get; set; }
        public int PerubahanHariIni { get; set; }
        public int JumlahStokMenipis { get; set; }
    }

    public class TransaksiDetailView
    {
        public Transaksi Header { get; set; }
        public List<DetailTransaksi> Items { get; set; }

        public TransaksiDetailView()
        {
            Items = new List<DetailTransaksi>();
        }
    }
}
