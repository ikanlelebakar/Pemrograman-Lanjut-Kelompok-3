using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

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

        // Kunci ukuran font UI ke 96-DPI pixel agar tidak meluap/terpotong saat Windows Display Scaling > 100%.
        public static Font CreateFixedFont(string family, float sizeInPoints, FontStyle style = FontStyle.Regular)
        {
            return new Font(family, sizeInPoints * 96f / 72f, style, GraphicsUnit.Pixel);
        }

        public static Font ToFixedPixelFont(Font font)
        {
            if (font == null || font.Unit != GraphicsUnit.Point) return font;
            return new Font(font.FontFamily, font.SizeInPoints * 96f / 72f, font.Style, GraphicsUnit.Pixel, font.GdiCharSet, font.GdiVerticalFont);
        }

        public static void NormalizeFixedLayout(Form form)
        {
            if (form == null) return;
            form.AutoScaleMode = AutoScaleMode.None;
            NormalizeControlFonts(form);
        }

        private static void NormalizeControlFonts(Control ctrl)
        {
            if (ctrl.Font != null && ctrl.Font.Unit == GraphicsUnit.Point)
            {
                ctrl.Font = ToFixedPixelFont(ctrl.Font);
            }

            DataGridView dgv = ctrl as DataGridView;
            if (dgv != null)
            {
                NormalizeCellStyleFont(dgv.ColumnHeadersDefaultCellStyle);
                NormalizeCellStyleFont(dgv.DefaultCellStyle);
                NormalizeCellStyleFont(dgv.RowsDefaultCellStyle);
                NormalizeCellStyleFont(dgv.AlternatingRowsDefaultCellStyle);
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    NormalizeCellStyleFont(col.DefaultCellStyle);
                }
            }

            foreach (Control child in ctrl.Controls)
            {
                NormalizeControlFonts(child);
            }
        }

        private static void NormalizeCellStyleFont(DataGridViewCellStyle style)
        {
            if (style != null && style.Font != null && style.Font.Unit == GraphicsUnit.Point)
            {
                style.Font = ToFixedPixelFont(style.Font);
            }
        }

        public static void UpdatePagination(
            Guna2Button btnPrev,
            Guna2Button btnNext,
            Guna2Button[] pageButtons,
            int halamanAktif,
            int totalHalaman,
            Color activeFill,
            Color inactiveBorder,
            Color inactiveFore,
            int gap = 6)
        {
            if (pageButtons == null) return;
            totalHalaman = Math.Max(1, totalHalaman);

            for (int i = 0; i < pageButtons.Length; i++)
            {
                Guna2Button btn = pageButtons[i];
                int nomorHalaman = i + 1;
                bool tampil = nomorHalaman <= totalHalaman;
                btn.Visible = tampil;
                if (!tampil) continue;

                bool aktif = nomorHalaman == halamanAktif;
                btn.FillColor = aktif ? activeFill : Color.White;
                btn.BorderColor = aktif ? activeFill : inactiveBorder;
                btn.ForeColor = aktif ? Color.White : inactiveFore;
            }

            if (btnPrev != null) btnPrev.Enabled = halamanAktif > 1;
            if (btnNext != null) btnNext.Enabled = halamanAktif < totalHalaman;

            if (btnNext == null) return;
            int rightEdge = btnNext.Left;
            for (int i = pageButtons.Length - 1; i >= 0; i--)
            {
                Guna2Button btn = pageButtons[i];
                if (!btn.Visible) continue;
                btn.Left = rightEdge - gap - btn.Width;
                rightEdge = btn.Left;
            }
            if (btnPrev != null)
            {
                btnPrev.Left = rightEdge - gap - btnPrev.Width;
            }
        }
    }
}
