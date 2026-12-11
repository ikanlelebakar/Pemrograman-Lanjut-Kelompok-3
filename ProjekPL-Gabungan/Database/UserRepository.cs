using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Database
{
    public class UserRepository
    {
        public User GetByUsername(string username)
        {
            const string sql = @"
                SELECT id_user, nama_lengkap, username, password, role, status, image, date_register
                FROM users
                WHERE LOWER(username) = LOWER(@username)
                LIMIT 1;";

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username ?? "");
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapUser(reader) : null;
                }
            }
        }

        public User GetById(int idUser)
        {
            const string sql = @"
                SELECT id_user, nama_lengkap, username, password, role, status, image, date_register
                FROM users
                WHERE id_user = @id_user
                LIMIT 1;";

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id_user", idUser);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapUser(reader) : null;
                }
            }
        }

        public List<User> GetAll()
        {
            const string sql = @"
                SELECT id_user, nama_lengkap, username, password, role, status, image, date_register
                FROM users
                ORDER BY id_user ASC;";

            List<User> list = new List<User>();
            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapUser(reader));
                }
            }
            return list;
        }

        public bool UsernameExists(string username, int? excludeIdUser = null)
        {
            string sql = excludeIdUser.HasValue
                ? "SELECT COUNT(1) FROM users WHERE LOWER(username) = LOWER(@username) AND id_user <> @exclude_id;"
                : "SELECT COUNT(1) FROM users WHERE LOWER(username) = LOWER(@username);";

            using (SQLiteConnection conn = DbConnection.GetConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username ?? "");
                if (excludeIdUser.HasValue)
                {
                    cmd.Parameters.AddWithValue("@exclude_id", excludeIdUser.Value);
                }
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Insert(User user)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Insert(user, conn, null);
            }
        }

        public int Insert(User user, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                INSERT INTO users (nama_lengkap, username, password, role, status, image, date_register)
                VALUES (@nama_lengkap, @username, @password, @role, @status, @image, @date_register);
                SELECT last_insert_rowid();";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@nama_lengkap", user.NamaLengkap);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", user.Password);
                cmd.Parameters.AddWithValue("@role", user.Role);
                cmd.Parameters.AddWithValue("@status", user.Status);
                cmd.Parameters.AddWithValue("@image", string.IsNullOrWhiteSpace(user.Image) ? (object)DBNull.Value : user.Image);
                cmd.Parameters.AddWithValue("@date_register",
                    string.IsNullOrWhiteSpace(user.DateRegister)
                        ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        : user.DateRegister);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int Update(User user)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Update(user, conn, null);
            }
        }

        public int Update(User user, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = @"
                UPDATE users
                SET nama_lengkap = @nama_lengkap,
                    username = @username,
                    password = @password,
                    role = @role,
                    status = @status,
                    image = @image
                WHERE id_user = @id_user;";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@nama_lengkap", user.NamaLengkap);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", user.Password);
                cmd.Parameters.AddWithValue("@role", user.Role);
                cmd.Parameters.AddWithValue("@status", user.Status);
                cmd.Parameters.AddWithValue("@image", string.IsNullOrWhiteSpace(user.Image) ? (object)DBNull.Value : user.Image);
                cmd.Parameters.AddWithValue("@id_user", user.IdUser);

                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int idUser)
        {
            using (SQLiteConnection conn = DbConnection.GetConnection())
            {
                return Delete(idUser, conn, null);
            }
        }

        public int Delete(int idUser, SQLiteConnection conn, SQLiteTransaction tx)
        {
            const string sql = "DELETE FROM users WHERE id_user = @id_user;";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_user", idUser);
                return cmd.ExecuteNonQuery();
            }
        }

        private static User MapUser(SQLiteDataReader reader)
        {
            return new User
            {
                IdUser = Convert.ToInt32(reader["id_user"]),
                NamaLengkap = reader["nama_lengkap"].ToString(),
                Username = reader["username"].ToString(),
                Password = reader["password"].ToString(),
                Role = reader["role"].ToString(),
                Status = reader["status"].ToString(),
                Image = reader["image"] == DBNull.Value ? null : reader["image"].ToString(),
                DateRegister = reader["date_register"].ToString()
            };
        }
    }
}
