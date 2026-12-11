using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Database
{
    public class StokRepository
    {
        private const string BaseSelect = @"
            SELECT r.id_riwayat, r.kode_mutasi, r.id_menu, m.kode_menu, m.nama_menu,
                   r.id_user, u.nama_lengkap AS nama_user, r.tanggal,
                   r.jenis, r.kategori_mutasi, r.jumlah, r.stok_akhir, r.keterangan
            FROM riwayat_stok r
            INNER JOIN menu m ON r.id_menu = m.id_menu
            INNER JOIN users u ON r.id_user = u.id_user";

        public int Insert(RiwayatStok riwayat)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Insert(riwayat, conn, null);
            }
        }

        public int Insert(RiwayatStok riwayat, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO riwayat_stok (
                    kode_mutasi, id_menu, id_user, tanggal,
                    jenis, kategori_mutasi, jumlah, stok_akhir, keterangan
                ) VALUES (
                    @kode_mutasi, @id_menu, @id_user, @tanggal,
                    @jenis, @kategori_mutasi, @jumlah, @stok_akhir, @keterangan
                );
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@kode_mutasi", riwayat.KodeMutasi);
                cmd.Parameters.AddWithValue("@id_menu", riwayat.IdMenu);
                cmd.Parameters.AddWithValue("@id_user", riwayat.IdUser);
                cmd.Parameters.AddWithValue("@tanggal",
                    string.IsNullOrWhiteSpace(riwayat.Tanggal)
                        ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        : riwayat.Tanggal);
                cmd.Parameters.AddWithValue("@jenis", riwayat.Jenis);
                cmd.Parameters.AddWithValue("@kategori_mutasi", riwayat.KategoriMutasi);
                cmd.Parameters.AddWithValue("@jumlah", riwayat.Jumlah);
                cmd.Parameters.AddWithValue("@stok_akhir", riwayat.StokAkhir);
                cmd.Parameters.AddWithValue("@keterangan",
                    string.IsNullOrWhiteSpace(riwayat.Keterangan) ? (object)DBNull.Value : riwayat.Keterangan);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<RiwayatStok> GetAllFiltered(string keyword, string kategoriMutasi, DateTime? startDate, DateTime? endDate)
        {
            StringBuilder sql = new StringBuilder(BaseSelect);
            sql.Append(" WHERE 1=1");

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql.Append(" AND (LOWER(r.kode_mutasi) LIKE @keyword OR LOWER(m.nama_menu) LIKE @keyword OR LOWER(m.kode_menu) LIKE @keyword OR LOWER(COALESCE(r.keterangan, '')) LIKE @keyword)");
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword.Trim().ToLower() + "%");
                }

                if (!string.IsNullOrWhiteSpace(kategoriMutasi) && !kategoriMutasi.Equals("Semua", StringComparison.OrdinalIgnoreCase))
                {
                    sql.Append(" AND r.kategori_mutasi = @kategori_mutasi");
                    cmd.Parameters.AddWithValue("@kategori_mutasi", kategoriMutasi.Trim());
                }

                if (startDate.HasValue)
                {
                    sql.Append(" AND r.tanggal >= @start_date");
                    cmd.Parameters.AddWithValue("@start_date", startDate.Value.Date.ToString("yyyy-MM-dd 00:00:00"));
                }

                if (endDate.HasValue)
                {
                    sql.Append(" AND r.tanggal <= @end_date");
                    cmd.Parameters.AddWithValue("@end_date", endDate.Value.Date.ToString("yyyy-MM-dd 23:59:59"));
                }

                sql.Append(" ORDER BY r.tanggal DESC, r.id_riwayat DESC;");
                cmd.CommandText = sql.ToString();

                List<RiwayatStok> list = new List<RiwayatStok>();
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapRiwayat(reader));
                    }
                }
                return list;
            }
        }

        public RiwayatStok GetById(int idRiwayat)
        {
            string sql = BaseSelect + " WHERE r.id_riwayat = @id_riwayat LIMIT 1;";
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id_riwayat", idRiwayat);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapRiwayat(reader) : null;
                }
            }
        }

        public string GetNextKodeMutasi()
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetNextKodeMutasi(conn, null);
            }
        }

        public string GetNextKodeMutasi(SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = "SELECT kode_mutasi FROM riwayat_stok WHERE kode_mutasi LIKE 'MVT-%';";
            int maxNum = 0;

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string kode = reader["kode_mutasi"].ToString();
                    int num;
                    if (kode.Length > 4 && int.TryParse(kode.Substring(4), out num) && num > maxNum)
                    {
                        maxNum = num;
                    }
                }
            }

            return "MVT-" + (maxNum + 1).ToString("D4");
        }

        public StokSummary GetMonthlySummary(int year, int month)
        {
            DateTime awalBulan = new DateTime(year, month, 1);
            DateTime akhirBulan = awalBulan.AddMonths(1).AddDays(-1);
            string awalBulanStr = awalBulan.ToString("yyyy-MM-dd 00:00:00");
            string akhirBulanStr = akhirBulan.ToString("yyyy-MM-dd 23:59:59");
            string awalHariStr = DateTime.Today.ToString("yyyy-MM-dd 00:00:00");
            string akhirHariStr = DateTime.Today.ToString("yyyy-MM-dd 23:59:59");

            const string sqlRiwayat = @"
                SELECT
                    COALESCE(SUM(CASE WHEN tanggal >= @awal_bulan AND tanggal <= @akhir_bulan AND jenis = 'Masuk' THEN jumlah ELSE 0 END), 0) AS total_masuk,
                    COALESCE(SUM(CASE WHEN tanggal >= @awal_bulan AND tanggal <= @akhir_bulan AND jenis = 'Keluar' THEN ABS(jumlah) ELSE 0 END), 0) AS total_keluar,
                    COALESCE(SUM(CASE WHEN tanggal >= @awal_hari AND tanggal <= @akhir_hari THEN 1 ELSE 0 END), 0) AS perubahan_hari_ini
                FROM riwayat_stok;";

            const string sqlMenipis = "SELECT COUNT(1) FROM menu WHERE status IN ('Menipis', 'Habis');";

            StokSummary summary = new StokSummary();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                using (SQLiteCommand cmd = new SQLiteCommand(sqlRiwayat, conn))
                {
                    cmd.Parameters.AddWithValue("@awal_bulan", awalBulanStr);
                    cmd.Parameters.AddWithValue("@akhir_bulan", akhirBulanStr);
                    cmd.Parameters.AddWithValue("@awal_hari", awalHariStr);
                    cmd.Parameters.AddWithValue("@akhir_hari", akhirHariStr);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            summary.TotalMasukBulanIni = Convert.ToInt32(reader["total_masuk"]);
                            summary.TotalKeluarBulanIni = Convert.ToInt32(reader["total_keluar"]);
                            summary.PerubahanHariIni = Convert.ToInt32(reader["perubahan_hari_ini"]);
                        }
                    }
                }

                using (SQLiteCommand cmdMenipis = new SQLiteCommand(sqlMenipis, conn))
                {
                    summary.JumlahStokMenipis = Convert.ToInt32(cmdMenipis.ExecuteScalar());
                }
            }
            return summary;
        }

        private static RiwayatStok MapRiwayat(SQLiteDataReader reader)
        {
            return new RiwayatStok
            {
                IdRiwayat = Convert.ToInt32(reader["id_riwayat"]),
                KodeMutasi = reader["kode_mutasi"].ToString(),
                IdMenu = Convert.ToInt32(reader["id_menu"]),
                KodeMenu = reader["kode_menu"].ToString(),
                NamaMenu = reader["nama_menu"].ToString(),
                IdUser = Convert.ToInt32(reader["id_user"]),
                NamaUser = reader["nama_user"].ToString(),
                Tanggal = reader["tanggal"].ToString(),
                Jenis = reader["jenis"].ToString(),
                KategoriMutasi = reader["kategori_mutasi"].ToString(),
                Jumlah = Convert.ToInt32(reader["jumlah"]),
                StokAkhir = Convert.ToInt32(reader["stok_akhir"]),
                Keterangan = reader["keterangan"] == DBNull.Value ? null : reader["keterangan"].ToString()
            };
        }
    }
}
