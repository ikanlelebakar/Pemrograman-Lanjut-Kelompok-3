namespace ProjekPL_Gabungan.Models
{
    public class DetailTransaksi
    {
        public int IdDetail { get; set; }
        public int IdTransaksi { get; set; }
        public int IdMenu { get; set; }
        public string NamaMenu { get; set; }
        public string UkuranCup { get; set; }
        public string TakaranEs { get; set; }
        public string TakaranGula { get; set; }
        public int Jumlah { get; set; }
        public double HargaSatuan { get; set; }
        public double SubtotalItem { get; set; }
    }
}
