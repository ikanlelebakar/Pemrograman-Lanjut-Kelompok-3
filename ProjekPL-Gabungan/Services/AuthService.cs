using System;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public ServiceResult<User> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return ServiceResult<User>.Fail("Username dan password wajib diisi.");
            }

            try
            {
                User user = _userRepo.GetByUsername(username.Trim());
                if (user == null || user.Password != password)
                {
                    return ServiceResult<User>.Fail("Username atau password salah.");
                }

                if (!string.Equals(user.Status, "Aktif", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceResult<User>.Fail("Akun Anda berstatus Nonaktif. Hubungi Admin.");
                }

                UserSession.SetSession(user);
                return ServiceResult<User>.Ok(user, "Login berhasil.");
            }
            catch (Exception ex)
            {
                return ServiceResult<User>.Fail("Gagal memproses login: " + ex.Message);
            }
        }

        public void Logout()
        {
            UserSession.ClearSession();
        }
    }
}
