namespace ProjekPL_Gabungan.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string NamaLengkap { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public string DateRegister { get; set; }
    }
}
