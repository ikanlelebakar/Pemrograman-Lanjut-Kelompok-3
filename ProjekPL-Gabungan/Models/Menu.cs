namespace ProjekPL_Gabungan.Models
{
    public class Menu
    {
        public int IdMenu { get; set; }
        public string KodeMenu { get; set; }
        public int IdKategori { get; set; }
        public string NamaKategori { get; set; }
        public string NamaMenu { get; set; }
        public string Deskripsi { get; set; }
        public double Harga { get; set; }
        public int Stok { get; set; }
        public string Status { get; set; }
        public string Gambar { get; set; }

        public static string HitungStatusStok(int stok)
        {
            if (stok <= 0) return "Habis";
            if (stok < 10) return "Menipis";
            return "Tersedia";
        }
    }
}
