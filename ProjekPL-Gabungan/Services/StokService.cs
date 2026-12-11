using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class StokService
    {
        private readonly MenuRepository _menuRepo = new MenuRepository();
        private readonly StokRepository _stokRepo = new StokRepository();

        public ServiceResult<List<RiwayatStok>> GetRiwayatStok(
            string keyword = null,
            string kategoriMutasi = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            try
            {
                return ServiceResult<List<RiwayatStok>>.Ok(
                    _stokRepo.GetAllFiltered(keyword, kategoriMutasi, startDate, endDate));
            }
            catch (Exception ex)
            {
                return ServiceResult<List<RiwayatStok>>.Fail("Gagal memuat riwayat stok: " + ex.Message);
            }
        }

        public ServiceResult<StokSummary> GetStokSummary()
        {
            try
            {
                DateTime now = DateTime.Today;
                return ServiceResult<StokSummary>.Ok(_stokRepo.GetMonthlySummary(now.Year, now.Month));
            }
            catch (Exception ex)
            {
                return ServiceResult<StokSummary>.Fail("Gagal memuat ringkasan stok: " + ex.Message);
            }
        }

        public ServiceResult<RiwayatStok> CatatBarangMasuk(int idMenu, int jumlahPositif, string keterangan)
        {
            if (jumlahPositif <= 0)
            {
                return ServiceResult<RiwayatStok>.Fail("Jumlah barang masuk harus lebih dari 0.");
            }

            return CatatMutasiStok(idMenu, "Masuk", "Barang Masuk", jumlahPositif, keterangan);
        }

        public ServiceResult<RiwayatStok> CatatBarangKeluar(int idMenu, int jumlahPositif, string kategoriMutasi, string keterangan)
        {
            if (jumlahPositif <= 0)
            {
                return ServiceResult<RiwayatStok>.Fail("Jumlah barang keluar harus lebih dari 0.");
            }

            string kategori = string.IsNullOrWhiteSpace(kategoriMutasi) ? "Barang Keluar" : kategoriMutasi.Trim();
            return CatatMutasiStok(idMenu, "Keluar", kategori, -Math.Abs(jumlahPositif), keterangan);
        }

        public ServiceResult<RiwayatStok> CatatMutasiStok(
            int idMenu,
            string jenis,
            string kategoriMutasi,
            int jumlah,
            string keterangan)
        {
            if (!UserSession.IsLoggedIn)
            {
                return ServiceResult<RiwayatStok>.Fail("Sesi user tidak aktif. Silakan login terlebih dahulu.");
            }

            if (idMenu <= 0)
            {
                return ServiceResult<RiwayatStok>.Fail("Produk wajib dipilih.");
            }

            if (jumlah == 0)
            {
                return ServiceResult<RiwayatStok>.Fail("Jumlah mutasi tidak boleh 0.");
            }

            string jenisNorm = NormalisasiJenis(jenis);
            if (jenisNorm == null)
            {
                return ServiceResult<RiwayatStok>.Fail("Jenis mutasi harus 'Masuk' atau 'Keluar'.");
            }

            string kategoriNorm = NormalisasiKategoriMutasi(kategoriMutasi);
            if (kategoriNorm == null)
            {
                return ServiceResult<RiwayatStok>.Fail("Kategori mutasi harus 'Barang Masuk', 'Barang Keluar', 'Produk Baru', atau 'Penyesuaian'.");
            }

            int jumlahSigned = jenisNorm == "Masuk" ? Math.Abs(jumlah) : -Math.Abs(jumlah);
            string nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                using (SQLiteConnection conn = DbConnection.GetConnection())
                using (SQLiteTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        Menu menu = _menuRepo.GetById(idMenu, conn, tx);
                        if (menu == null)
                        {
                            tx.Rollback();
                            return ServiceResult<RiwayatStok>.Fail("Produk tidak ditemukan.");
                        }

                        int stokBaru = menu.Stok + jumlahSigned;
                        if (stokBaru < 0)
                        {
                            tx.Rollback();
                            return ServiceResult<RiwayatStok>.Fail(
                                "Stok '" + menu.NamaMenu + "' tidak mencukupi (tersedia: " + menu.Stok + ", keluar: " + Math.Abs(jumlahSigned) + ").");
                        }

                        _menuRepo.UpdateStokDanStatus(menu.IdMenu, stokBaru, Menu.HitungStatusStok(stokBaru), conn, tx);

                        RiwayatStok riwayat = new RiwayatStok
                        {
                            KodeMutasi = _stokRepo.GetNextKodeMutasi(conn, tx),
                            IdMenu = menu.IdMenu,
                            KodeMenu = menu.KodeMenu,
                            NamaMenu = menu.NamaMenu,
                            IdUser = UserSession.CurrentUserId.Value,
                            NamaUser = UserSession.CurrentNamaLengkap,
                            Tanggal = nowStr,
                            Jenis = jenisNorm,
                            KategoriMutasi = kategoriNorm,
                            Jumlah = jumlahSigned,
                            StokAkhir = stokBaru,
                            Keterangan = string.IsNullOrWhiteSpace(keterangan) ? null : keterangan.Trim()
                        };

                        riwayat.IdRiwayat = _stokRepo.Insert(riwayat, conn, tx);
                        tx.Commit();
                        return ServiceResult<RiwayatStok>.Ok(riwayat, "Mutasi stok berhasil dicatat.");
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                return ServiceResult<RiwayatStok>.Fail("Gagal mencatat mutasi stok: " + ex.Message);
            }
        }

        private static string NormalisasiJenis(string jenis)
        {
            if (string.IsNullOrWhiteSpace(jenis)) return null;
            string j = jenis.Trim();
            if (j.Equals("Masuk", StringComparison.OrdinalIgnoreCase)) return "Masuk";
            if (j.Equals("Keluar", StringComparison.OrdinalIgnoreCase)) return "Keluar";
            return null;
        }

        private static string NormalisasiKategoriMutasi(string kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori)) return null;
            string k = kategori.Trim();
            if (k.Equals("Barang Masuk", StringComparison.OrdinalIgnoreCase)) return "Barang Masuk";
            if (k.Equals("Barang Keluar", StringComparison.OrdinalIgnoreCase)) return "Barang Keluar";
            if (k.Equals("Produk Baru", StringComparison.OrdinalIgnoreCase)) return "Produk Baru";
            if (k.Equals("Penyesuaian", StringComparison.OrdinalIgnoreCase)) return "Penyesuaian";
            return null;
        }
    }
}
