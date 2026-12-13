using System;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace ProjekPL_Gabungan.Utils
{
    public static class UiHelper
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");

        public static string FormatRupiah(double nominal)
        {
            return string.Format(IdCulture, "Rp {0:N0}", nominal);
        }

        public static double ParseRupiah(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;

            string cleaned = text
                .Replace("Rp", "")
                .Replace("rp", "")
                .Replace(".", "")
                .Replace(",", "")
                .Replace(" ", "")
                .Trim();

            double value;
            return double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        public static string ResolveAssetPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (Path.IsPathRooted(path)) return path;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path.Replace('/', Path.DirectorySeparatorChar));
        }

        public static Image LoadImageSafe(string path)
        {
            string fullPath = ResolveAssetPath(path);
            if (string.IsNullOrWhiteSpace(fullPath) || !File.Exists(fullPath)) return null;

            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image loaded = Image.FromStream(ms))
                {
                    return new Bitmap(loaded);
                }
            }
            catch
            {
                return null;
            }
        }

        public static bool IsValidImageExtension(string path)
        {
            string ext = (Path.GetExtension(path) ?? "").ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        public static string SaveUploadedImage(string sourceFilePath, string subFolder, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
            {
                error = "File gambar tidak ditemukan.";
                return null;
            }

            if (!IsValidImageExtension(sourceFilePath))
            {
                error = "Format gambar harus JPG atau PNG.";
                return null;
            }

            FileInfo info = new FileInfo(sourceFilePath);
            if (info.Length > 2 * 1024 * 1024)
            {
                error = "Ukuran file gambar maksimal 2 MB.";
                return null;
            }

            string ext = Path.GetExtension(sourceFilePath).ToLowerInvariant();
            string relativeDir = Path.Combine("Assets", "Uploads", subFolder);
            string fullDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativeDir);
            Directory.CreateDirectory(fullDir);

            string fileName = Guid.NewGuid().ToString("N") + ext;
            string destFullPath = Path.Combine(fullDir, fileName);
            File.Copy(sourceFilePath, destFullPath, true);

            return Path.Combine(relativeDir, fileName).Replace('\\', '/');
        }

        public static DateTime? ParseTanggal(string tanggal)
        {
            if (string.IsNullOrWhiteSpace(tanggal)) return null;
            DateTime dt;
            if (DateTime.TryParseExact(tanggal.Trim(),
                new[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd", "dd/MM/yyyy HH:mm:ss" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return dt;
            }
            if (DateTime.TryParse(tanggal, out dt)) return dt;
            return null;
        }

        public static string FormatTanggalSingkat(string tanggal)
        {
            DateTime? dt = ParseTanggal(tanggal);
            return dt.HasValue ? dt.Value.ToString("dd MMM", IdCulture) : (tanggal ?? "-");
        }

        public static string FormatTanggalHari(string tanggal)
        {
            DateTime? dt = ParseTanggal(tanggal);
            return dt.HasValue ? dt.Value.ToString("dd MMM yyyy", IdCulture) : (tanggal ?? "-");
        }

        public static string FormatJam(string tanggal)
        {
            DateTime? dt = ParseTanggal(tanggal);
            return dt.HasValue ? dt.Value.ToString("HH:mm") : "";
        }

        public static string FormatWaktuLengkap(string tanggal)
        {
            DateTime? dt = ParseTanggal(tanggal);
            return dt.HasValue ? dt.Value.ToString("dd MMMM yyyy, HH:mm", IdCulture) : (tanggal ?? "-");
        }
    }
}
