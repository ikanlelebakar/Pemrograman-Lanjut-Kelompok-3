namespace ProjekPL_Gabungan.Models
{
    public class RiwayatStok
    {
        public int IdRiwayat { get; set; }
        public string KodeMutasi { get; set; }
        public int IdMenu { get; set; }
        public string KodeMenu { get; set; }
        public string NamaMenu { get; set; }
        public int IdUser { get; set; }
        public string NamaUser { get; set; }
        public string Tanggal { get; set; }
        public string Jenis { get; set; }
        public string KategoriMutasi { get; set; }
        public int Jumlah { get; set; }
        public int StokAkhir { get; set; }
        public int StokSebelum { get { return StokAkhir - Jumlah; } }
        public string Keterangan { get; set; }
    }
}
