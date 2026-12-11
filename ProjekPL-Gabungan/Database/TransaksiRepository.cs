using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Database
{
    public class TransaksiRepository
    {
        private const string BaseSelect = @"
            SELECT t.id_transaksi, t.no_faktur, t.tanggal_transaksi, t.id_user,
                   u.nama_lengkap AS nama_kasir, t.nama_pelanggan,
                   t.subtotal, t.ppn, t.total_harga, t.metode_pembayaran,
                   t.jumlah_bayar, t.kembalian, t.status_transaksi
            FROM transaksi t
            INNER JOIN users u ON t.id_user = u.id_user";

        public int InsertTransaksi(Transaksi transaksi)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return InsertTransaksi(transaksi, conn, null);
            }
        }

        public int InsertTransaksi(Transaksi transaksi, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO transaksi (
                    no_faktur, tanggal_transaksi, id_user, nama_pelanggan,
                    subtotal, ppn, total_harga, metode_pembayaran,
                    jumlah_bayar, kembalian, status_transaksi
                ) VALUES (
                    @no_faktur, @tanggal_transaksi, @id_user, @nama_pelanggan,
                    @subtotal, @ppn, @total_harga, @metode_pembayaran,
                    @jumlah_bayar, @kembalian, @status_transaksi
                );
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@no_faktur", transaksi.NoFaktur);
                cmd.Parameters.AddWithValue("@tanggal_transaksi",
                    string.IsNullOrWhiteSpace(transaksi.TanggalTransaksi)
                        ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        : transaksi.TanggalTransaksi);
                cmd.Parameters.AddWithValue("@id_user", transaksi.IdUser);
                cmd.Parameters.AddWithValue("@nama_pelanggan",
                    string.IsNullOrWhiteSpace(transaksi.NamaPelanggan) ? "Umum" : transaksi.NamaPelanggan);
                cmd.Parameters.AddWithValue("@subtotal", transaksi.Subtotal);
                cmd.Parameters.AddWithValue("@ppn", transaksi.Ppn);
                cmd.Parameters.AddWithValue("@total_harga", transaksi.TotalHarga);
                cmd.Parameters.AddWithValue("@metode_pembayaran", transaksi.MetodePembayaran);
                cmd.Parameters.AddWithValue("@jumlah_bayar", transaksi.JumlahBayar);
                cmd.Parameters.AddWithValue("@kembalian", transaksi.Kembalian);
                cmd.Parameters.AddWithValue("@status_transaksi",
                    string.IsNullOrWhiteSpace(transaksi.StatusTransaksi) ? "Lunas" : transaksi.StatusTransaksi);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int InsertDetail(DetailTransaksi detail)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return InsertDetail(detail, conn, null);
            }
        }

        public int InsertDetail(DetailTransaksi detail, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO detail_transaksi (
                    id_transaksi, id_menu, ukuran_cup, takaran_es, takaran_gula,
                    jumlah, harga_satuan, subtotal_item
                ) VALUES (
                    @id_transaksi, @id_menu, @ukuran_cup, @takaran_es, @takaran_gula,
                    @jumlah, @harga_satuan, @subtotal_item
                );
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_transaksi", detail.IdTransaksi);
                cmd.Parameters.AddWithValue("@id_menu", detail.IdMenu);
                cmd.Parameters.AddWithValue("@ukuran_cup",
                    string.IsNullOrWhiteSpace(detail.UkuranCup) ? (object)DBNull.Value : detail.UkuranCup);
                cmd.Parameters.AddWithValue("@takaran_es",
                    string.IsNullOrWhiteSpace(detail.TakaranEs) ? (object)DBNull.Value : detail.TakaranEs);
                cmd.Parameters.AddWithValue("@takaran_gula",
                    string.IsNullOrWhiteSpace(detail.TakaranGula) ? (object)DBNull.Value : detail.TakaranGula);
                cmd.Parameters.AddWithValue("@jumlah", detail.Jumlah);
                cmd.Parameters.AddWithValue("@harga_satuan", detail.HargaSatuan);
                cmd.Parameters.AddWithValue("@subtotal_item", detail.SubtotalItem);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public Transaksi GetById(int idTransaksi)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetById(idTransaksi, conn, null);
            }
        }

        public Transaksi GetById(int idTransaksi, SQLiteConnection conn, SQLiteTransaction tx)
        {
            string sql = BaseSelect + " WHERE t.id_transaksi = @id_transaksi LIMIT 1;";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_transaksi", idTransaksi);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapTransaksi(reader) : null;
                }
            }
        }

        public List<DetailTransaksi> GetDetailsByTransaksiId(int idTransaksi)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetDetailsByTransaksiId(idTransaksi, conn, null);
            }
        }

        public List<DetailTransaksi> GetDetailsByTransaksiId(int idTransaksi, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                SELECT d.id_detail, d.id_transaksi, d.id_menu, m.nama_menu,
                       d.ukuran_cup, d.takaran_es, d.takaran_gula,
                       d.jumlah, d.harga_satuan, d.subtotal_item
                FROM detail_transaksi d
                INNER JOIN menu m ON d.id_menu = m.id_menu
                WHERE d.id_transaksi = @id_transaksi
                ORDER BY d.id_detail ASC;";

            List<DetailTransaksi> list = new List<DetailTransaksi>();
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_transaksi", idTransaksi);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapDetail(reader));
                    }
                }
            }
            return list;
        }

        public List<Transaksi> GetAllFiltered(string keyword, string status, string metode, DateTime? startDate, DateTime? endDate)
        {
            StringBuilder sql = new StringBuilder(BaseSelect);
            sql.Append(" WHERE 1=1");

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql.Append(" AND (LOWER(t.no_faktur) LIKE @keyword OR LOWER(t.nama_pelanggan) LIKE @keyword OR LOWER(u.nama_lengkap) LIKE @keyword)");
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword.Trim().ToLower() + "%");
                }

                if (!string.IsNullOrWhiteSpace(status) && !status.Equals("Semua", StringComparison.OrdinalIgnoreCase))
                {
                    sql.Append(" AND t.status_transaksi = @status");
                    cmd.Parameters.AddWithValue("@status", status.Trim());
                }

                if (!string.IsNullOrWhiteSpace(metode) && !metode.Equals("Semua", StringComparison.OrdinalIgnoreCase))
                {
                    sql.Append(" AND LOWER(t.metode_pembayaran) = LOWER(@metode)");
                    cmd.Parameters.AddWithValue("@metode", metode.Trim());
                }

                if (startDate.HasValue)
                {
                    sql.Append(" AND t.tanggal_transaksi >= @start_date");
                    cmd.Parameters.AddWithValue("@start_date", startDate.Value.Date.ToString("yyyy-MM-dd 00:00:00"));
                }

                if (endDate.HasValue)
                {
                    sql.Append(" AND t.tanggal_transaksi <= @end_date");
                    cmd.Parameters.AddWithValue("@end_date", endDate.Value.Date.ToString("yyyy-MM-dd 23:59:59"));
                }

                sql.Append(" ORDER BY t.tanggal_transaksi DESC, t.id_transaksi DESC;");
                cmd.CommandText = sql.ToString();

                List<Transaksi> list = new List<Transaksi>();
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapTransaksi(reader));
                    }
                }
                return list;
            }
        }

        public List<Transaksi> GetRecentOrders(int limit)
        {
            string sql = BaseSelect + " ORDER BY t.tanggal_transaksi DESC, t.id_transaksi DESC LIMIT @limit;";
            List<Transaksi> list = new List<Transaksi>();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@limit", limit > 0 ? limit : 10);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapTransaksi(reader));
                    }
                }
            }
            return list;
        }

        public int UpdateStatus(int idTransaksi, string statusBaru)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return UpdateStatus(idTransaksi, statusBaru, conn, null);
            }
        }

        public int UpdateStatus(int idTransaksi, string statusBaru, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                UPDATE transaksi
                SET status_transaksi = @status_transaksi
                WHERE id_transaksi = @id_transaksi;";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@status_transaksi", statusBaru);
                cmd.Parameters.AddWithValue("@id_transaksi", idTransaksi);
                return cmd.ExecuteNonQuery();
            }
        }

        public string GetNextNoFaktur(DateTime tanggal)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetNextNoFaktur(tanggal, conn, null);
            }
        }

        public string GetNextNoFaktur(DateTime tanggal, SQLiteConnection conn, SQLiteTransaction tx)
        {
            string prefix = "TRX-" + tanggal.ToString("yyyyMMdd") + "-";
            const string sql = "SELECT no_faktur FROM transaksi WHERE no_faktur LIKE @prefix;";
            int maxSeq = 0;

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix + "%");
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string faktur = reader["no_faktur"].ToString();
                        int seq;
                        if (faktur.Length > prefix.Length && int.TryParse(faktur.Substring(prefix.Length), out seq) && seq > maxSeq)
                        {
                            maxSeq = seq;
                        }
                    }
                }
            }

            return prefix + (maxSeq + 1).ToString("D3");
        }

        public DashboardSummary GetDashboardMetrics()
        {
            const string sql = @"
                SELECT
                    COUNT(DISTINCT nama_pelanggan) AS total_customer,
                    COALESCE(SUM(CASE WHEN tanggal_transaksi >= @awal_hari AND tanggal_transaksi <= @akhir_hari THEN total_harga ELSE 0 END), 0) AS income_hari_ini,
                    COALESCE(SUM(total_harga), 0) AS total_income,
                    COUNT(1) AS total_pesanan
                FROM transaksi
                WHERE status_transaksi = 'Lunas';";

            string awalHari = DateTime.Today.ToString("yyyy-MM-dd 00:00:00");
            string akhirHari = DateTime.Today.ToString("yyyy-MM-dd 23:59:59");

            DashboardSummary summary = new DashboardSummary();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@awal_hari", awalHari);
                cmd.Parameters.AddWithValue("@akhir_hari", akhirHari);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        summary.TotalCustomer = Convert.ToInt32(reader["total_customer"]);
                        summary.IncomeHariIni = Convert.ToDouble(reader["income_hari_ini"]);
                        summary.TotalIncome = Convert.ToDouble(reader["total_income"]);
                        summary.TotalPesanan = Convert.ToInt32(reader["total_pesanan"]);
                    }
                }
            }
            return summary;
        }

        private static Transaksi MapTransaksi(SQLiteDataReader reader)
        {
            return new Transaksi
            {
                IdTransaksi = Convert.ToInt32(reader["id_transaksi"]),
                NoFaktur = reader["no_faktur"].ToString(),
                TanggalTransaksi = reader["tanggal_transaksi"].ToString(),
                IdUser = Convert.ToInt32(reader["id_user"]),
                NamaKasir = reader["nama_kasir"].ToString(),
                NamaPelanggan = reader["nama_pelanggan"].ToString(),
                Subtotal = Convert.ToDouble(reader["subtotal"]),
                Ppn = Convert.ToDouble(reader["ppn"]),
                TotalHarga = Convert.ToDouble(reader["total_harga"]),
                MetodePembayaran = reader["metode_pembayaran"].ToString(),
                JumlahBayar = Convert.ToDouble(reader["jumlah_bayar"]),
                Kembalian = Convert.ToDouble(reader["kembalian"]),
                StatusTransaksi = reader["status_transaksi"].ToString()
            };
        }

        private static DetailTransaksi MapDetail(SQLiteDataReader reader)
        {
            return new DetailTransaksi
            {
                IdDetail = Convert.ToInt32(reader["id_detail"]),
                IdTransaksi = Convert.ToInt32(reader["id_transaksi"]),
                IdMenu = Convert.ToInt32(reader["id_menu"]),
                NamaMenu = reader["nama_menu"].ToString(),
                UkuranCup = reader["ukuran_cup"] == DBNull.Value ? null : reader["ukuran_cup"].ToString(),
                TakaranEs = reader["takaran_es"] == DBNull.Value ? null : reader["takaran_es"].ToString(),
                TakaranGula = reader["takaran_gula"] == DBNull.Value ? null : reader["takaran_gula"].ToString(),
                Jumlah = Convert.ToInt32(reader["jumlah"]),
                HargaSatuan = Convert.ToDouble(reader["harga_satuan"]),
                SubtotalItem = Convert.ToDouble(reader["subtotal_item"])
            };
        }
    }
}
