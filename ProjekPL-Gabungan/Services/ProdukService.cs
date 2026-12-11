using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class ProdukService
    {
        private readonly KategoriRepository _kategoriRepo = new KategoriRepository();
        private readonly MenuRepository _menuRepo = new MenuRepository();
        private readonly StokRepository _stokRepo = new StokRepository();

        public ServiceResult<List<KategoriMenu>> GetAllKategori()
        {
            try
            {
                return ServiceResult<List<KategoriMenu>>.Ok(_kategoriRepo.GetAll());
            }
            catch (Exception ex)
            {
                return ServiceResult<List<KategoriMenu>>.Fail("Gagal memuat kategori: " + ex.Message);
            }
        }

        public ServiceResult<List<Menu>> GetProduk(string keyword = null, int? idKategori = null, string status = null)
        {
            try
            {
                return ServiceResult<List<Menu>>.Ok(_menuRepo.SearchAndFilter(keyword, idKategori, status));
            }
            catch (Exception ex)
            {
                return ServiceResult<List<Menu>>.Fail("Gagal memuat daftar produk: " + ex.Message);
            }
        }

        public ServiceResult<ProdukSummary> GetProdukSummary()
        {
            try
            {
                List<Menu> all = _menuRepo.GetAll();
                ProdukSummary summary = new ProdukSummary
                {
                    TotalProduk = all.Count,
                    Tersedia = all.Count(m => m.Status == "Tersedia"),
                    Menipis = all.Count(m => m.Status == "Menipis"),
                    Habis = all.Count(m => m.Status == "Habis")
                };
                return ServiceResult<ProdukSummary>.Ok(summary);
            }
            catch (Exception ex)
            {
                return ServiceResult<ProdukSummary>.Fail("Gagal memuat ringkasan produk: " + ex.Message);
            }
        }

        public string GenerateKodeMenuBaru()
        {
            return _menuRepo.GetNextKodeMenu();
        }

        public ServiceResult<Menu> TambahProduk(Menu menu)
        {
            string err = ValidasiMenu(menu);
            if (err != null) return ServiceResult<Menu>.Fail(err);

            if (menu.Stok > 0 && !UserSession.IsLoggedIn)
            {
                return ServiceResult<Menu>.Fail("Sesi user tidak aktif. Silakan login terlebih dahulu.");
            }

            try
            {
                using (SQLiteConnection conn = DbConnection.GetConnection())
                using (SQLiteTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        menu.NamaMenu = menu.NamaMenu.Trim();
                        menu.KodeMenu = string.IsNullOrWhiteSpace(menu.KodeMenu)
                            ? _menuRepo.GetNextKodeMenu(conn, tx)
                            : menu.KodeMenu.Trim();
                        menu.Status = Menu.HitungStatusStok(menu.Stok);

                        menu.IdMenu = _menuRepo.Insert(menu, conn, tx);

                        if (menu.Stok > 0)
                        {
                            RiwayatStok riwayat = new RiwayatStok
                            {
                                KodeMutasi = _stokRepo.GetNextKodeMutasi(conn, tx),
                                IdMenu = menu.IdMenu,
                                IdUser = UserSession.CurrentUserId.Value,
                                Tanggal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                Jenis = "Masuk",
                                KategoriMutasi = "Produk Baru",
                                Jumlah = menu.Stok,
                                StokAkhir = menu.Stok,
                                Keterangan = "Stok awal produk baru " + menu.NamaMenu
                            };
                            _stokRepo.Insert(riwayat, conn, tx);
                        }

                        tx.Commit();
                        return ServiceResult<Menu>.Ok(menu, "Produk berhasil ditambahkan.");
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (SQLiteException ex) when (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ServiceResult<Menu>.Fail("Kode produk '" + menu.KodeMenu + "' sudah digunakan.");
            }
            catch (Exception ex)
            {
                return ServiceResult<Menu>.Fail("Gagal menambahkan produk: " + ex.Message);
            }
        }

        public ServiceResult UpdateProduk(Menu menu)
        {
            if (menu == null || menu.IdMenu <= 0)
            {
                return ServiceResult.Fail("Data produk tidak valid.");
            }

            string err = ValidasiMenu(menu);
            if (err != null) return ServiceResult.Fail(err);

            try
            {
                Menu existing = _menuRepo.GetById(menu.IdMenu);
                if (existing == null)
                {
                    return ServiceResult.Fail("Produk tidak ditemukan.");
                }

                menu.NamaMenu = menu.NamaMenu.Trim();
                menu.KodeMenu = string.IsNullOrWhiteSpace(menu.KodeMenu) ? existing.KodeMenu : menu.KodeMenu.Trim();
                menu.Status = Menu.HitungStatusStok(menu.Stok);

                _menuRepo.Update(menu);
                return ServiceResult.Ok("Data produk berhasil diperbarui.");
            }
            catch (SQLiteException ex) when (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ServiceResult.Fail("Kode produk '" + menu.KodeMenu + "' sudah digunakan produk lain.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail("Gagal memperbarui produk: " + ex.Message);
            }
        }

        public ServiceResult HapusProduk(int idMenu)
        {
            if (idMenu <= 0)
            {
                return ServiceResult.Fail("ID produk tidak valid.");
            }

            try
            {
                Menu existing = _menuRepo.GetById(idMenu);
                if (existing == null)
                {
                    return ServiceResult.Fail("Produk tidak ditemukan.");
                }

                _menuRepo.Delete(idMenu);
                return ServiceResult.Ok("Produk berhasil dihapus.");
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint || ex.Message.IndexOf("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ServiceResult.Fail("Produk tidak dapat dihapus karena sudah pernah digunakan dalam transaksi atau riwayat stok.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail("Gagal menghapus produk: " + ex.Message);
            }
        }

        private static string ValidasiMenu(Menu menu)
        {
            if (menu == null) return "Data produk wajib diisi.";
            if (string.IsNullOrWhiteSpace(menu.NamaMenu)) return "Nama produk wajib diisi.";
            if (menu.IdKategori <= 0) return "Kategori produk wajib dipilih.";
            if (menu.Harga < 0) return "Harga produk tidak boleh negatif.";
            if (menu.Stok < 0) return "Stok produk tidak boleh negatif.";
            return null;
        }
    }
}
