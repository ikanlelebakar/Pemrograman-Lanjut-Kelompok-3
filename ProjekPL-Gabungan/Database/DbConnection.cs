using System;
using System.Data.SQLite;
using System.IO;

namespace ProjekPL_Gabungan.Database
{
    public static class DbConnection
    {
        internal static string CustomDatabasePath { get; set; }

        public static string ResolveDatabasePath()
        {
            if (!string.IsNullOrWhiteSpace(CustomDatabasePath) && File.Exists(CustomDatabasePath))
            {
                return CustomDatabasePath;
            }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string primaryPath = Path.Combine(baseDir, "Database", "caffeku.db");
            if (File.Exists(primaryPath))
            {
                return primaryPath;
            }

            string projectRootFallback = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Database", "caffeku.db"));
            if (File.Exists(projectRootFallback))
            {
                return projectRootFallback;
            }

            throw new FileNotFoundException(
                "File database caffeku.db tidak ditemukan di '" + primaryPath + "' maupun '" + projectRootFallback + "'.",
                primaryPath);
        }

        public static SQLiteConnection GetConnection()
        {
            string dbPath = ResolveDatabasePath();
            string connString = "Data Source=" + dbPath + ";Version=3;Foreign Keys=True;";
            SQLiteConnection conn = new SQLiteConnection(connString);
            conn.Open();

            using (SQLiteCommand pragmaCmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                pragmaCmd.ExecuteNonQuery();
            }

            return conn;
        }
    }
}
