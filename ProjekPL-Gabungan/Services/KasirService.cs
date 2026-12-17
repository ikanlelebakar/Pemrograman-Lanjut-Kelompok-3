using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class KasirService
    {
        private const double TarifPpn = 0.10;

        private readonly MenuRepository _menuRepo = new MenuRepository();
        private readonly TransaksiRepository _transaksiRepo = new TransaksiRepository();
        private readonly StokRepository _stokRepo = new StokRepository();

        public RingkasanKeranjang HitungRingkasanKeranjang(List<CartItem> keranjang)
        {
            double subtotal = 0;
            if (keranjang != null)
            {
                foreach (CartItem item in keranjang)
                {
                    if (item != null && item.Jumlah > 0 && item.HargaSatuan >= 0)
                    {
                        subtotal += item.SubtotalItem;
                    }
                }
            }

            subtotal = Math.Round(subtotal, 2);
            double ppn = Math.Round(subtotal * TarifPpn, 2);
            return new RingkasanKeranjang
            {
                Subtotal = subtotal,
                Ppn = ppn,
                TotalHarga = Math.Round(subtotal + ppn, 2)
            };
        }

        public ServiceResult<double> HitungKembalian(double totalHarga, double jumlahBayar)
        {
            if (totalHarga < 0 || jumlahBayar < 0)
            {
                return ServiceResult<double>.Fail("Nominal tidak valid.");
            }

            if (jumlahBayar < totalHarga)
            {
                return ServiceResult<double>.Fail("Jumlah bayar kurang dari total harga.");
            }

            return ServiceResult<double>.Ok(Math.Round(jumlahBayar - totalHarga, 2));
        }

        public ServiceResult<Transaksi> ProsesPembayaran(
            List<CartItem> keranjang,
            string namaPelanggan,
            string metodePembayaran,
            double jumlahBayar)
        {
            if (!UserSession.IsLoggedIn)
            {
                return ServiceResult<Transaksi>.Fail("Sesi kasir tidak aktif. Silakan login terlebih dahulu.");
            }

            if (keranjang == null || keranjang.Count == 0)
            {
                return ServiceResult<Transaksi>.Fail("Keranjang belanja masih kosong.");
            }

            if (string.IsNullOrWhiteSpace(namaPelanggan))
            {
                return ServiceResult<Transaksi>.Fail("Nama pelanggan wajib diisi.");
            }

            string metode = NormalisasiMetode(metodePembayaran);
            if (metode == null)
            {
                return ServiceResult<Transaksi>.Fail("Metode pembayaran harus 'Tunai', 'QRIS', atau 'Debit'.");
            }

            foreach (CartItem item in keranjang)
            {
                if (item == null || item.IdMenu <= 0 || item.Jumlah <= 0 || item.HargaSatuan < 0)
                {
                    return ServiceResult<Transaksi>.Fail("Terdapat item keranjang yang tidak valid.");
                }
            }

            RingkasanKeranjang ringkasan = HitungRingkasanKeranjang(keranjang);
            double bayarEfektif = (metode == "QRIS" || metode == "Debit") ? ringkasan.TotalHarga : jumlahBayar;
            ServiceResult<double> hasilKembalian = HitungKembalian(ringkasan.TotalHarga, bayarEfektif);
            if (!hasilKembalian.Sukses)
            {
                return ServiceResult<Transaksi>.Fail(hasilKembalian.Pesan);
            }

            DateTime now = DateTime.Now;
            string nowStr = now.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                using (SQLiteConnection conn = DbConnection.GetConnection())
                using (SQLiteTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        Dictionary<int, int> qtyPerMenu = new Dictionary<int, int>();
                        foreach (CartItem item in keranjang)
                        {
                            if (!qtyPerMenu.ContainsKey(item.IdMenu)) qtyPerMenu[item.IdMenu] = 0;
                            qtyPerMenu[item.IdMenu] += item.Jumlah;
                        }

                        Dictionary<int, Menu> menuMap = new Dictionary<int, Menu>();
                        foreach (KeyValuePair<int, int> kv in qtyPerMenu)
                        {
                            Menu menu = _menuRepo.GetById(kv.Key, conn, tx);
                            if (menu == null)
                            {
                                tx.Rollback();
                                return ServiceResult<Transaksi>.Fail("Produk dengan ID " + kv.Key + " tidak ditemukan.");
                            }
                            if (menu.Stok < kv.Value)
                            {
                                tx.Rollback();
                                return ServiceResult<Transaksi>.Fail(
                                    "Stok '" + menu.NamaMenu + "' tidak mencukupi (tersedia: " + menu.Stok + ", diminta: " + kv.Value + ").");
                            }
                            menuMap[kv.Key] = menu;
                        }

                        string noFaktur = _transaksiRepo.GetNextNoFaktur(now, conn, tx);
                        Transaksi transaksi = new Transaksi
                        {
                            NoFaktur = noFaktur,
                            TanggalTransaksi = nowStr,
                            IdUser = UserSession.CurrentUserId.Value,
                            NamaKasir = UserSession.CurrentNamaLengkap,
                            NamaPelanggan = namaPelanggan.Trim(),
                            Subtotal = ringkasan.Subtotal,
                            Ppn = ringkasan.Ppn,
                            TotalHarga = ringkasan.TotalHarga,
                            MetodePembayaran = metode,
                            JumlahBayar = bayarEfektif,
                            Kembalian = hasilKembalian.Data,
                            StatusTransaksi = "Lunas"
                        };

                        transaksi.IdTransaksi = _transaksiRepo.InsertTransaksi(transaksi, conn, tx);

                        foreach (CartItem item in keranjang)
                        {
                            DetailTransaksi detail = new DetailTransaksi
                            {
                                IdTransaksi = transaksi.IdTransaksi,
                                IdMenu = item.IdMenu,
                                UkuranCup = string.IsNullOrWhiteSpace(item.UkuranCup) ? null : item.UkuranCup.Trim(),
                                TakaranEs = string.IsNullOrWhiteSpace(item.TakaranEs) ? null : item.TakaranEs.Trim(),
                                TakaranGula = string.IsNullOrWhiteSpace(item.TakaranGula) ? null : item.TakaranGula.Trim(),
                                Jumlah = item.Jumlah,
                                HargaSatuan = item.HargaSatuan,
                                SubtotalItem = Math.Round(item.SubtotalItem, 2)
                            };
                            _transaksiRepo.InsertDetail(detail, conn, tx);
                        }

                        foreach (KeyValuePair<int, int> kv in qtyPerMenu)
                        {
                            Menu menu = menuMap[kv.Key];
                            int stokBaru = menu.Stok - kv.Value;
                            string statusBaru = Menu.HitungStatusStok(stokBaru);
                            _menuRepo.UpdateStokDanStatus(menu.IdMenu, stokBaru, statusBaru, conn, tx);

                            RiwayatStok riwayat = new RiwayatStok
                            {
                                KodeMutasi = _stokRepo.GetNextKodeMutasi(conn, tx),
                                IdMenu = menu.IdMenu,
                                IdUser = UserSession.CurrentUserId.Value,
                                Tanggal = nowStr,
                                Jenis = "Keluar",
                                KategoriMutasi = "Barang Keluar",
                                Jumlah = -kv.Value,
                                StokAkhir = stokBaru,
                                Keterangan = "Terjual (" + noFaktur + ")"
                            };
                            _stokRepo.Insert(riwayat, conn, tx);
                        }

                        tx.Commit();
                        return ServiceResult<Transaksi>.Ok(transaksi, "Transaksi berhasil disimpan.");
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
                return ServiceResult<Transaksi>.Fail("Gagal memproses pembayaran: " + ex.Message);
            }
        }

        public ServiceResult<List<Transaksi>> GetRiwayatTransaksi(
            string keyword = null,
            string status = null,
            string metode = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            try
            {
                return ServiceResult<List<Transaksi>>.Ok(
                    _transaksiRepo.GetAllFiltered(keyword, status, metode, startDate, endDate));
            }
            catch (Exception ex)
            {
                return ServiceResult<List<Transaksi>>.Fail("Gagal memuat riwayat transaksi: " + ex.Message);
            }
        }

        public ServiceResult<TransaksiDetailView> GetDetailTransaksi(int idTransaksi)
        {
            if (idTransaksi <= 0)
            {
                return ServiceResult<TransaksiDetailView>.Fail("ID transaksi tidak valid.");
            }

            try
            {
                Transaksi header = _transaksiRepo.GetById(idTransaksi);
                if (header == null)
                {
                    return ServiceResult<TransaksiDetailView>.Fail("Transaksi tidak ditemukan.");
                }

                TransaksiDetailView view = new TransaksiDetailView
                {
                    Header = header,
                    Items = _transaksiRepo.GetDetailsByTransaksiId(idTransaksi)
                };
                return ServiceResult<TransaksiDetailView>.Ok(view);
            }
            catch (Exception ex)
            {
                return ServiceResult<TransaksiDetailView>.Fail("Gagal memuat detail transaksi: " + ex.Message);
            }
        }

        public ServiceResult BatalkanTransaksi(int idTransaksi)
        {
            if (!UserSession.IsLoggedIn)
            {
                return ServiceResult.Fail("Sesi user tidak aktif. Silakan login terlebih dahulu.");
            }

            if (idTransaksi <= 0)
            {
                return ServiceResult.Fail("ID transaksi tidak valid.");
            }

            string nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                using (SQLiteConnection conn = DbConnection.GetConnection())
                using (SQLiteTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        Transaksi transaksi = _transaksiRepo.GetById(idTransaksi, conn, tx);
                        if (transaksi == null)
                        {
                            tx.Rollback();
                            return ServiceResult.Fail("Transaksi tidak ditemukan.");
                        }

                        if (string.Equals(transaksi.StatusTransaksi, "Batal", StringComparison.OrdinalIgnoreCase))
                        {
                            tx.Rollback();
                            return ServiceResult.Fail("Transaksi ini sudah dibatalkan sebelumnya.");
                        }

                        List<DetailTransaksi> details = _transaksiRepo.GetDetailsByTransaksiId(idTransaksi, conn, tx);
                        _transaksiRepo.UpdateStatus(idTransaksi, "Batal", conn, tx);

                        Dictionary<int, int> qtyPerMenu = details
                            .GroupBy(d => d.IdMenu)
                            .ToDictionary(g => g.Key, g => g.Sum(x => x.Jumlah));

                        foreach (KeyValuePair<int, int> kv in qtyPerMenu)
                        {
                            Menu menu = _menuRepo.GetById(kv.Key, conn, tx);
                            if (menu == null) continue;

                            int stokBaru = menu.Stok + kv.Value;
                            string statusBaru = Menu.HitungStatusStok(stokBaru);
                            _menuRepo.UpdateStokDanStatus(menu.IdMenu, stokBaru, statusBaru, conn, tx);

                            RiwayatStok riwayat = new RiwayatStok
                            {
                                KodeMutasi = _stokRepo.GetNextKodeMutasi(conn, tx),
                                IdMenu = menu.IdMenu,
                                IdUser = UserSession.CurrentUserId.Value,
                                Tanggal = nowStr,
                                Jenis = "Masuk",
                                KategoriMutasi = "Penyesuaian",
                                Jumlah = kv.Value,
                                StokAkhir = stokBaru,
                                Keterangan = "Pembatalan transaksi (" + transaksi.NoFaktur + ")"
                            };
                            _stokRepo.Insert(riwayat, conn, tx);
                        }

                        tx.Commit();
                        return ServiceResult.Ok("Transaksi " + transaksi.NoFaktur + " berhasil dibatalkan dan stok dikembalikan.");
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
                return ServiceResult.Fail("Gagal membatalkan transaksi: " + ex.Message);
            }
        }

        private static string NormalisasiMetode(string metode)
        {
            if (string.IsNullOrWhiteSpace(metode)) return null;
            string m = metode.Trim();
            if (m.Equals("Tunai", StringComparison.OrdinalIgnoreCase)) return "Tunai";
            if (m.Equals("QRIS", StringComparison.OrdinalIgnoreCase)) return "QRIS";
            if (m.Equals("Debit", StringComparison.OrdinalIgnoreCase)) return "Debit";
            return null;
        }
    }
}
