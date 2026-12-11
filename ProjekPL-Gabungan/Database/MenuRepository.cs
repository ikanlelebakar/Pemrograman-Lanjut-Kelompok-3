using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Database
{
    public class MenuRepository
    {
        private const string BaseSelect = @"
            SELECT m.id_menu, m.kode_menu, m.id_kategori, k.nama_kategori,
                   m.nama_menu, m.deskripsi, m.harga, m.stok, m.status, m.gambar
            FROM menu m
            INNER JOIN kategori_menu k ON m.id_kategori = k.id_kategori";

        public List<Menu> GetAll()
        {
            return SearchAndFilter(null, null, null);
        }

        public Menu GetById(int idMenu)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetById(idMenu, conn, null);
            }
        }

        public Menu GetById(int idMenu, SQLiteConnection conn, SQLiteTransaction tx)
        {
            string sql = BaseSelect + " WHERE m.id_menu = @id_menu LIMIT 1;";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_menu", idMenu);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapMenu(reader) : null;
                }
            }
        }

        public List<Menu> SearchAndFilter(string keyword, int? idKategori, string status)
        {
            StringBuilder sql = new StringBuilder(BaseSelect);
            sql.Append(" WHERE 1=1");

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql.Append(" AND (LOWER(m.kode_menu) LIKE @keyword OR LOWER(m.nama_menu) LIKE @keyword OR LOWER(k.nama_kategori) LIKE @keyword)");
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword.Trim().ToLower() + "%");
                }

                if (idKategori.HasValue && idKategori.Value > 0)
                {
                    sql.Append(" AND m.id_kategori = @id_kategori");
                    cmd.Parameters.AddWithValue("@id_kategori", idKategori.Value);
                }

                if (!string.IsNullOrWhiteSpace(status) && !status.Equals("Semua", StringComparison.OrdinalIgnoreCase))
                {
                    sql.Append(" AND m.status = @status");
                    cmd.Parameters.AddWithValue("@status", status.Trim());
                }

                sql.Append(" ORDER BY m.id_menu ASC;");
                cmd.CommandText = sql.ToString();

                List<Menu> list = new List<Menu>();
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapMenu(reader));
                    }
                }
                return list;
            }
        }

        public List<Menu> GetStokMenipisAtauHabis()
        {
            string sql = BaseSelect + " WHERE m.status IN ('Menipis', 'Habis') ORDER BY m.stok ASC, m.nama_menu ASC;";
            List<Menu> list = new List<Menu>();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapMenu(reader));
                }
            }
            return list;
        }

        public string GetNextKodeMenu()
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return GetNextKodeMenu(conn, null);
            }
        }

        public string GetNextKodeMenu(SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = "SELECT kode_menu FROM menu WHERE kode_menu LIKE 'PRD-%';";
            int maxNum = 0;

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string kode = reader["kode_menu"].ToString();
                    int num;
                    if (kode.Length > 4 && int.TryParse(kode.Substring(4), out num) && num > maxNum)
                    {
                        maxNum = num;
                    }
                }
            }

            return "PRD-" + (maxNum + 1).ToString("D3");
        }

        public int Insert(Menu menu)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Insert(menu, conn, null);
            }
        }

        public int Insert(Menu menu, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO menu (kode_menu, id_kategori, nama_menu, deskripsi, harga, stok, status, gambar)
                VALUES (@kode_menu, @id_kategori, @nama_menu, @deskripsi, @harga, @stok, @status, @gambar);
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@kode_menu", menu.KodeMenu);
                cmd.Parameters.AddWithValue("@id_kategori", menu.IdKategori);
                cmd.Parameters.AddWithValue("@nama_menu", menu.NamaMenu);
                cmd.Parameters.AddWithValue("@deskripsi",
                    string.IsNullOrWhiteSpace(menu.Deskripsi) ? (object)DBNull.Value : menu.Deskripsi);
                cmd.Parameters.AddWithValue("@harga", menu.Harga);
                cmd.Parameters.AddWithValue("@stok", menu.Stok);
                cmd.Parameters.AddWithValue("@status", Menu.HitungStatusStok(menu.Stok));
                cmd.Parameters.AddWithValue("@gambar",
                    string.IsNullOrWhiteSpace(menu.Gambar) ? (object)DBNull.Value : menu.Gambar);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int Update(Menu menu)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Update(menu, conn, null);
            }
        }

        public int Update(Menu menu, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                UPDATE menu
                SET kode_menu = @kode_menu,
                    id_kategori = @id_kategori,
                    nama_menu = @nama_menu,
                    deskripsi = @deskripsi,
                    harga = @harga,
                    stok = @stok,
                    status = @status,
                    gambar = @gambar
                WHERE id_menu = @id_menu;";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@kode_menu", menu.KodeMenu);
                cmd.Parameters.AddWithValue("@id_kategori", menu.IdKategori);
                cmd.Parameters.AddWithValue("@nama_menu", menu.NamaMenu);
                cmd.Parameters.AddWithValue("@deskripsi",
                    string.IsNullOrWhiteSpace(menu.Deskripsi) ? (object)DBNull.Value : menu.Deskripsi);
                cmd.Parameters.AddWithValue("@harga", menu.Harga);
                cmd.Parameters.AddWithValue("@stok", menu.Stok);
                cmd.Parameters.AddWithValue("@status", Menu.HitungStatusStok(menu.Stok));
                cmd.Parameters.AddWithValue("@gambar",
                    string.IsNullOrWhiteSpace(menu.Gambar) ? (object)DBNull.Value : menu.Gambar);
                cmd.Parameters.AddWithValue("@id_menu", menu.IdMenu);

                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateStokDanStatus(int idMenu, int stokBaru, string statusBaru)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return UpdateStokDanStatus(idMenu, stokBaru, statusBaru, conn, null);
            }
        }

        public int UpdateStokDanStatus(int idMenu, int stokBaru, string statusBaru, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                UPDATE menu
                SET stok = @stok,
                    status = @status
                WHERE id_menu = @id_menu;";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@stok", stokBaru);
                cmd.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(statusBaru) ? Menu.HitungStatusStok(stokBaru) : statusBaru);
                cmd.Parameters.AddWithValue("@id_menu", idMenu);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int idMenu)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Delete(idMenu, conn, null);
            }
        }

        public int Delete(int idMenu, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = "DELETE FROM menu WHERE id_menu = @id_menu;";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_menu", idMenu);
                return cmd.ExecuteNonQuery();
            }
        }

        private static Menu MapMenu(SQLiteDataReader reader)
        {
            return new Menu
            {
                IdMenu = Convert.ToInt32(reader["id_menu"]),
                KodeMenu = reader["kode_menu"].ToString(),
                IdKategori = Convert.ToInt32(reader["id_kategori"]),
                NamaKategori = reader["nama_kategori"].ToString(),
                NamaMenu = reader["nama_menu"].ToString(),
                Deskripsi = reader["deskripsi"] == DBNull.Value ? null : reader["deskripsi"].ToString(),
                Harga = Convert.ToDouble(reader["harga"]),
                Stok = Convert.ToInt32(reader["stok"]),
                Status = reader["status"].ToString(),
                Gambar = reader["gambar"] == DBNull.Value ? null : reader["gambar"].ToString()
            };
        }
    }
}
