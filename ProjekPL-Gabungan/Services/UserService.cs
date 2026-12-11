using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public ServiceResult<List<User>> GetAllUsers()
        {
            try
            {
                return ServiceResult<List<User>>.Ok(_userRepo.GetAll());
            }
            catch (Exception ex)
            {
                return ServiceResult<List<User>>.Fail("Gagal memuat data user: " + ex.Message);
            }
        }

        public ServiceResult<User> TambahUser(User user)
        {
            string err = ValidasiUser(user, false);
            if (err != null) return ServiceResult<User>.Fail(err);

            try
            {
                user.NamaLengkap = user.NamaLengkap.Trim();
                user.Username = user.Username.Trim();
                user.Role = NormalisasiRole(user.Role);
                user.Status = NormalisasiStatus(user.Status);

                if (_userRepo.UsernameExists(user.Username))
                {
                    return ServiceResult<User>.Fail("Username '" + user.Username + "' sudah digunakan.");
                }

                user.DateRegister = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                user.IdUser = _userRepo.Insert(user);
                return ServiceResult<User>.Ok(user, "User berhasil ditambahkan.");
            }
            catch (Exception ex)
            {
                return ServiceResult<User>.Fail("Gagal menambahkan user: " + ex.Message);
            }
        }

        public ServiceResult UpdateUser(User user)
        {
            if (user == null || user.IdUser <= 0)
            {
                return ServiceResult.Fail("Data user tidak valid.");
            }

            try
            {
                User existing = _userRepo.GetById(user.IdUser);
                if (existing == null)
                {
                    return ServiceResult.Fail("User tidak ditemukan.");
                }

                if (string.IsNullOrEmpty(user.Password))
                {
                    user.Password = existing.Password;
                }

                string err = ValidasiUser(user, true);
                if (err != null) return ServiceResult.Fail(err);

                user.NamaLengkap = user.NamaLengkap.Trim();
                user.Username = user.Username.Trim();
                user.Role = NormalisasiRole(user.Role);
                user.Status = NormalisasiStatus(user.Status);

                if (_userRepo.UsernameExists(user.Username, user.IdUser))
                {
                    return ServiceResult.Fail("Username '" + user.Username + "' sudah digunakan user lain.");
                }

                _userRepo.Update(user);
                return ServiceResult.Ok("Data user berhasil diperbarui.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail("Gagal memperbarui user: " + ex.Message);
            }
        }

        public ServiceResult HapusUser(int idUser)
        {
            if (idUser <= 0)
            {
                return ServiceResult.Fail("ID user tidak valid.");
            }

            if (UserSession.CurrentUserId.HasValue && UserSession.CurrentUserId.Value == idUser)
            {
                return ServiceResult.Fail("Tidak dapat menghapus akun yang sedang digunakan untuk login.");
            }

            try
            {
                User existing = _userRepo.GetById(idUser);
                if (existing == null)
                {
                    return ServiceResult.Fail("User tidak ditemukan.");
                }

                _userRepo.Delete(idUser);
                return ServiceResult.Ok("User berhasil dihapus.");
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint || ex.Message.IndexOf("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ServiceResult.Fail("User tidak dapat dihapus karena masih memiliki riwayat transaksi atau stok. Ubah status menjadi Nonaktif sebagai gantinya.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail("Gagal menghapus user: " + ex.Message);
            }
        }

        private static string ValidasiUser(User user, bool isUpdate)
        {
            if (user == null) return "Data user wajib diisi.";
            if (string.IsNullOrWhiteSpace(user.NamaLengkap)) return "Nama lengkap wajib diisi.";
            if (string.IsNullOrWhiteSpace(user.Username)) return "Username wajib diisi.";
            if (!isUpdate && string.IsNullOrEmpty(user.Password)) return "Password wajib diisi.";
            if (NormalisasiRole(user.Role) == null) return "Role harus 'Admin' atau 'Cashier'.";
            if (NormalisasiStatus(user.Status) == null) return "Status harus 'Aktif' atau 'Nonaktif'.";
            return null;
        }

        private static string NormalisasiRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role)) return null;
            string r = role.Trim();
            if (r.Equals("Admin", StringComparison.OrdinalIgnoreCase)) return "Admin";
            if (r.Equals("Cashier", StringComparison.OrdinalIgnoreCase)) return "Cashier";
            return null;
        }

        private static string NormalisasiStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "Aktif";
            string s = status.Trim();
            if (s.Equals("Aktif", StringComparison.OrdinalIgnoreCase)) return "Aktif";
            if (s.Equals("Nonaktif", StringComparison.OrdinalIgnoreCase)) return "Nonaktif";
            return null;
        }
    }
}
