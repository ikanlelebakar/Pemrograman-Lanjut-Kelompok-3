namespace ProjekPL_Gabungan.Utils
{
    public class ServiceResult
    {
        public bool Sukses { get; set; }
        public string Pesan { get; set; }

        public static ServiceResult Ok(string pesan = "")
        {
            return new ServiceResult { Sukses = true, Pesan = pesan ?? "" };
        }

        public static ServiceResult Fail(string pesan)
        {
            return new ServiceResult { Sukses = false, Pesan = pesan ?? "Terjadi kesalahan." };
        }
    }

    public class ServiceResult<T>
    {
        public bool Sukses { get; set; }
        public string Pesan { get; set; }
        public T Data { get; set; }

        public static ServiceResult<T> Ok(T data, string pesan = "")
        {
            return new ServiceResult<T> { Sukses = true, Data = data, Pesan = pesan ?? "" };
        }

        public static ServiceResult<T> Fail(string pesan)
        {
            return new ServiceResult<T> { Sukses = false, Data = default(T), Pesan = pesan ?? "Terjadi kesalahan." };
        }
    }
}
