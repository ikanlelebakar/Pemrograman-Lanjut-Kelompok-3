using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Tests
{
    public static class DatabaseIntegrityTests
    {
        public static void RunAll(TestSuiteRunner runner)
        {
            runner.Run(
                "DB-01", "Layer 1: DB Integrity", "SQLite Schema & FK",
                "Verifikasi 6 tabel tersedia, PRAGMA foreign_keys = ON, PRAGMA foreign_key_check kosong",
                "6 tabel ada, foreign_keys=1, foreign_key_check=0 baris",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    string[] expectedTables = { "users", "kategori_menu", "menu", "transaksi", "detail_transaksi", "riwayat_stok" };
                    HashSet<string> actualTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    long fkEnabled;
                    int fkViolations = 0;

                    using (SQLiteConnection conn = DbConnection.GetConnection())
                    {
                        using (SQLiteCommand cmd = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table';", conn))
                        using (SQLiteDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read()) actualTables.Add(r["name"].ToString());
                        }

                        using (SQLiteCommand cmdFk = new SQLiteCommand("PRAGMA foreign_keys;", conn))
                        {
                            fkEnabled = Convert.ToInt64(cmdFk.ExecuteScalar());
                        }

                        using (SQLiteCommand cmdCheck = new SQLiteCommand("PRAGMA foreign_key_check;", conn))
                        using (SQLiteDataReader r = cmdCheck.ExecuteReader())
                        {
                            while (r.Read()) fkViolations++;
                        }
                    }

                    foreach (string tbl in expectedTables)
                    {
                        AssertEx.IsTrue(actualTables.Contains(tbl), "Tabel '" + tbl + "' tidak ditemukan");
                    }
                    AssertEx.AreEqual(1L, fkEnabled, "PRAGMA foreign_keys");
                    AssertEx.AreEqual(0, fkViolations, "PRAGMA foreign_key_check");

                    return "6 tabel valid, foreign_keys=1, foreign_key_check=0";
                });

            runner.Run(
                "DB-02", "Layer 1: DB Integrity", "CHECK menu (stok & status)",
                "Verifikasi composite CHECK sinkronisasi stok dan status menu",
                "Kombinasi valid diterima, kombinasi tidak sinkron ditolak SQLite CHECK",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    using (SQLiteConnection conn = DbConnection.GetConnection())
                    {
                        ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-001', 1, 'Valid Habis', 10000, 0, 'Habis');");
                        ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-002', 1, 'Valid Menipis', 10000, 5, 'Menipis');");
                        ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-003', 1, 'Valid Tersedia', 10000, 10, 'Tersedia');");

                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-E1', 1, 'Bad1', 10000, 0, 'Tersedia');"),
                            "stok=0 status=Tersedia");
                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-E2', 1, 'Bad2', 10000, 5, 'Habis');"),
                            "stok=5 status=Habis");
                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO menu (kode_menu, id_kategori, nama_menu, harga, stok, status) VALUES ('TST-E3', 1, 'Bad3', 10000, 12, 'Menipis');"),
                            "stok=12 status=Menipis");
                    }

                    return "3 kombinasi valid diterima; 3 kombinasi invalid ditolak CHECK";
                });

            runner.Run(
                "DB-03", "Layer 1: DB Integrity", "CHECK riwayat_stok (jenis & jumlah)",
                "Verifikasi Masuk hanya terima jumlah > 0 dan Keluar hanya terima jumlah < 0",
                "Masuk>0 & Keluar<0 diterima; Masuk<=0 & Keluar>=0 ditolak",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    using (SQLiteConnection conn = DbConnection.GetConnection())
                    {
                        ExecuteNonQuery(conn, "INSERT INTO riwayat_stok (kode_mutasi, id_menu, id_user, jenis, kategori_mutasi, jumlah, stok_akhir) VALUES ('MVT-T01', 1, 1, 'Masuk', 'Barang Masuk', 5, 30);");
                        ExecuteNonQuery(conn, "INSERT INTO riwayat_stok (kode_mutasi, id_menu, id_user, jenis, kategori_mutasi, jumlah, stok_akhir) VALUES ('MVT-T02', 1, 1, 'Keluar', 'Barang Keluar', -3, 27);");

                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO riwayat_stok (kode_mutasi, id_menu, id_user, jenis, kategori_mutasi, jumlah, stok_akhir) VALUES ('MVT-E01', 1, 1, 'Masuk', 'Barang Masuk', -5, 22);"),
                            "Masuk dengan jumlah negatif");
                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO riwayat_stok (kode_mutasi, id_menu, id_user, jenis, kategori_mutasi, jumlah, stok_akhir) VALUES ('MVT-E02', 1, 1, 'Masuk', 'Barang Masuk', 0, 27);"),
                            "Masuk dengan jumlah 0");
                        AssertEx.Throws<SQLiteException>(() =>
                            ExecuteNonQuery(conn, "INSERT INTO riwayat_stok (kode_mutasi, id_menu, id_user, jenis, kategori_mutasi, jumlah, stok_akhir) VALUES ('MVT-E03', 1, 1, 'Keluar', 'Barang Keluar', 4, 31);"),
                            "Keluar dengan jumlah positif");
                    }

                    return "Masuk>0 & Keluar<0 valid; 3 pelanggaran CHECK ditolak";
                });

            runner.Run(
                "DB-04", "Layer 1: DB Integrity", "ON DELETE RESTRICT",
                "Tolak hapus kategori_menu yang punya produk dan menu yang tercatat di detail_transaksi",
                "Hapus kategori ditolak FK RESTRICT; ProdukService.HapusProduk mengembalikan Sukses=false aman",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    KategoriRepository katRepo = new KategoriRepository();
                    SQLiteException fkEx = AssertEx.Throws<SQLiteException>(() => katRepo.Delete(1), "Hapus kategori_menu id=1");
                    AssertEx.IsTrue(fkEx.ResultCode == SQLiteErrorCode.Constraint, "ResultCode harus Constraint");

                    ProdukService produkService = new ProdukService();
                    ServiceResult resHapusMenu = produkService.HapusProduk(1);
                    AssertEx.IsFalse(resHapusMenu.Sukses, "Hapus menu yang ada di detail_transaksi harus gagal");
                    AssertEx.IsTrue(!string.IsNullOrWhiteSpace(resHapusMenu.Pesan), "Pesan error harus ada");

                    return "FK RESTRICT kategori ditolak (Constraint); HapusProduk(1) aman ditolak: " + resHapusMenu.Pesan;
                });
        }

        private static void ExecuteNonQuery(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
