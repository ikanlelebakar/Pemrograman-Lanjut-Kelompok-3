using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Database
{
    public class KategoriRepository
    {
        public List<KategoriMenu> GetAll()
        {
            const string sql = @"
                SELECT id_kategori, nama_kategori, keterangan
                FROM kategori_menu
                ORDER BY id_kategori ASC;";

            List<KategoriMenu> list = new List<KategoriMenu>();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapKategori(reader));
                }
            }
            return list;
        }

        public KategoriMenu GetById(int idKategori)
        {
            const string sql = @"
                SELECT id_kategori, nama_kategori, keterangan
                FROM kategori_menu
                WHERE id_kategori = @id_kategori
                LIMIT 1;";

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id_kategori", idKategori);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapKategori(reader) : null;
                }
            }
        }

        public int Insert(KategoriMenu kategori)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Insert(kategori, conn, null);
            }
        }

        public int Insert(KategoriMenu kategori, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO kategori_menu (nama_kategori, keterangan)
                VALUES (@nama_kategori, @keterangan);
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@nama_kategori", kategori.NamaKategori);
                cmd.Parameters.AddWithValue("@keterangan",
                    string.IsNullOrWhiteSpace(kategori.Keterangan) ? (object)DBNull.Value : kategori.Keterangan);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int Update(KategoriMenu kategori)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Update(kategori, conn, null);
            }
        }

        public int Update(KategoriMenu kategori, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                UPDATE kategori_menu
                SET nama_kategori = @nama_kategori,
                    keterangan = @keterangan
                WHERE id_kategori = @id_kategori;";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@nama_kategori", kategori.NamaKategori);
                cmd.Parameters.AddWithValue("@keterangan",
                    string.IsNullOrWhiteSpace(kategori.Keterangan) ? (object)DBNull.Value : kategori.Keterangan);
                cmd.Parameters.AddWithValue("@id_kategori", kategori.IdKategori);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int idKategori)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Delete(idKategori, conn, null);
            }
        }

        public int Delete(int idKategori, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = "DELETE FROM kategori_menu WHERE id_kategori = @id_kategori;";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_kategori", idKategori);
                return cmd.ExecuteNonQuery();
            }
        }

        private static KategoriMenu MapKategori(SQLiteDataReader reader)
        {
            return new KategoriMenu
            {
                IdKategori = Convert.ToInt32(reader["id_kategori"]),
                NamaKategori = reader["nama_kategori"].ToString(),
                Keterangan = reader["keterangan"] == DBNull.Value ? null : reader["keterangan"].ToString()
            };
        }
    }
}
