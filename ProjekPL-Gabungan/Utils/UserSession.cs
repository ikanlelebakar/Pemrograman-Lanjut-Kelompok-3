using ProjekPL_Gabungan.Models;

namespace ProjekPL_Gabungan.Utils
{
    public static class UserSession
    {
        public static int? CurrentUserId { get; private set; }
        public static string CurrentUsername { get; private set; }
        public static string CurrentNamaLengkap { get; private set; }
        public static string CurrentRole { get; private set; }
        public static string CurrentImage { get; private set; }
        public static bool IsLoggedIn { get { return CurrentUserId.HasValue; } }

        public static void SetSession(User user)
        {
            if (user == null)
            {
                ClearSession();
                return;
            }

            CurrentUserId = user.IdUser;
            CurrentUsername = user.Username;
            CurrentNamaLengkap = user.NamaLengkap;
            CurrentRole = user.Role;
            CurrentImage = user.Image;
        }

        public static void ClearSession()
        {
            CurrentUserId = null;
            CurrentUsername = null;
            CurrentNamaLengkap = null;
            CurrentRole = null;
            CurrentImage = null;
        }
    }
}
