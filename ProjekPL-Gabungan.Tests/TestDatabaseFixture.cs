using System;
using System.Data.SQLite;
using System.IO;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Tests
{
    public static class TestDatabaseFixture
    {
        public static string TestDbPath
        {
            get
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
                return Path.Combine(dir, "caffeku_test.db");
            }
        }

        private static string ResolveSqlPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string localPath = Path.Combine(baseDir, "Database", fileName);
            if (File.Exists(localPath)) return localPath;

            string fallback = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "ProjekPL-Gabungan", "Database", fileName));
            if (File.Exists(fallback)) return fallback;

            throw new FileNotFoundException("SQL file tidak ditemukan: " + fileName, localPath);
        }

        public static void Reset()
        {
            UserSession.ClearSession();
            DbConnection.CustomDatabasePath = null;
            ReleaseLocks();

            string dbPath = TestDbPath;
            string dir = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            DeleteIfExists(dbPath);
            DeleteIfExists(dbPath + "-wal");
            DeleteIfExists(dbPath + "-shm");

            SQLiteConnection.CreateFile(dbPath);

            string schemaSql = File.ReadAllText(ResolveSqlPath("schema.sql"));
            string seedSql = File.ReadAllText(ResolveSqlPath("seed.sql"));

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;Foreign Keys=True;"))
            {
                conn.Open();
                using (SQLiteCommand cmdSchema = new SQLiteCommand(schemaSql, conn))
                {
                    cmdSchema.ExecuteNonQuery();
                }
                using (SQLiteCommand cmdSeed = new SQLiteCommand(seedSql, conn))
                {
                    cmdSeed.ExecuteNonQuery();
                }
            }

            DbConnection.CustomDatabasePath = dbPath;

            string resolved = DbConnection.ResolveDatabasePath();
            if (!string.Equals(Path.GetFullPath(resolved), Path.GetFullPath(dbPath), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Isolasi DB gagal! ResolveDatabasePath mengarah ke: " + resolved);
            }
        }

        public static void Cleanup()
        {
            UserSession.ClearSession();
            DbConnection.CustomDatabasePath = null;
            ReleaseLocks();

            string dbPath = TestDbPath;
            DeleteIfExists(dbPath);
            DeleteIfExists(dbPath + "-wal");
            DeleteIfExists(dbPath + "-shm");
        }

        private static void ReleaseLocks()
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private static void DeleteIfExists(string path)
        {
            if (!File.Exists(path)) return;
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    File.Delete(path);
                    return;
                }
                catch (IOException)
                {
                    ReleaseLocks();
                    System.Threading.Thread.Sleep(50);
                }
            }
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
