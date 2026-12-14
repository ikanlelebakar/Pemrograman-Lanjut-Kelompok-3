using System;
using System.Collections.Generic;
using System.Linq;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Tests
{
    public static class ServiceIntegrationTests
    {
        public static void RunAll(TestSuiteRunner runner)
        {
            runner.Run(
                "AUTH-01", "Layer 2: Backend Services", "AuthService (Login Valid)",
                "Login admin/admin123 dan kasir/kasir123 mengisi UserSession sesuai id_user, nama_lengkap, role",
                "Kedua login sukses dan UserSession akurat",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    AuthService auth = new AuthService();

                    ServiceResult<User> resAdmin = auth.Login("admin", "admin123");
                    AssertEx.IsTrue(resAdmin.Sukses, "Login admin harus sukses");
                    AssertEx.IsTrue(UserSession.IsLoggedIn, "UserSession harus aktif");
                    AssertEx.AreEqual(1, UserSession.CurrentUserId.Value, "Admin IdUser");
                    AssertEx.AreEqual("Budi Santoso", UserSession.CurrentNamaLengkap, "Admin NamaLengkap");
                    AssertEx.AreEqual("Admin", UserSession.CurrentRole, "Admin Role");

                    auth.Logout();
                    AssertEx.IsFalse(UserSession.IsLoggedIn, "Session harus kosong setelah Logout");

                    ServiceResult<User> resKasir = auth.Login("kasir", "kasir123");
                    AssertEx.IsTrue(resKasir.Sukses, "Login kasir harus sukses");
                    AssertEx.AreEqual(2, UserSession.CurrentUserId.Value, "Kasir IdUser");
                    AssertEx.AreEqual("Siti Rahmawati", UserSession.CurrentNamaLengkap, "Kasir NamaLengkap");
                    AssertEx.AreEqual("Cashier", UserSession.CurrentRole, "Kasir Role");

                    return "Admin (id=1, Admin) & Kasir (id=2, Cashier) login sukses dan UserSession sesuai";
                });

            runner.Run(
                "AUTH-02", "Layer 2: Backend Services", "AuthService (Login Invalid & Nonaktif)",
                "Tolak password salah, username tidak terdaftar, dan akun berstatus Nonaktif",
                "Semua ditolak dengan pesan jelas dan UserSession tetap kosong",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    AuthService auth = new AuthService();
                    UserService userService = new UserService();

                    ServiceResult<User> r1 = auth.Login("admin", "salahpass");
                    AssertEx.IsFalse(r1.Sukses, "Password salah harus ditolak");
                    AssertEx.IsFalse(UserSession.IsLoggedIn, "Session harus kosong setelah password salah");

                    ServiceResult<User> r2 = auth.Login("ghost_user", "123456");
                    AssertEx.IsFalse(r2.Sukses, "Username tidak terdaftar harus ditolak");
                    AssertEx.IsFalse(UserSession.IsLoggedIn, "Session harus kosong setelah username tidak ada");

                    ServiceResult<User> created = userService.TambahUser(new User
                    {
                        NamaLengkap = "Kasir Nonaktif",
                        Username = "kasir_off",
                        Password = "123",
                        Role = "Cashier",
                        Status = "Nonaktif"
                    });
                    AssertEx.IsTrue(created.Sukses, "Buat akun nonaktif untuk uji");

                    ServiceResult<User> r3 = auth.Login("kasir_off", "123");
                    AssertEx.IsFalse(r3.Sukses, "Akun Nonaktif harus ditolak");
                    AssertEx.IsTrue(r3.Pesan.IndexOf("Nonaktif", StringComparison.OrdinalIgnoreCase) >= 0, "Pesan harus menyebut Nonaktif");
                    AssertEx.IsFalse(UserSession.IsLoggedIn, "Session harus tetap kosong untuk akun Nonaktif");

                    return "Password salah, user tak terdaftar, dan akun Nonaktif ditolak; UserSession kosong";
                });

            runner.Run(
                "USR-01", "Layer 2: Backend Services", "UserService (CRUD Kasir)",
                "Tambah kasir baru, ubah data, ubah status Aktif->Nonaktif, tolak username duplikat",
                "CRUD berjalan dan username duplikat ditolak",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    UserService svc = new UserService();

                    ServiceResult<User> addRes = svc.TambahUser(new User
                    {
                        NamaLengkap = "Dina Kasir",
                        Username = "dina_kasir",
                        Password = "pass123",
                        Role = "Cashier",
                        Status = "Aktif"
                    });
                    AssertEx.IsTrue(addRes.Sukses, "Tambah kasir baru harus sukses");
                    AssertEx.IsTrue(addRes.Data.IdUser > 0, "IdUser > 0");

                    User updated = addRes.Data;
                    updated.NamaLengkap = "Dina Pratama";
                    updated.Status = "Nonaktif";
                    ServiceResult updRes = svc.UpdateUser(updated);
                    AssertEx.IsTrue(updRes.Sukses, "Update kasir harus sukses");

                    User reloaded = svc.GetAllUsers().Data.FirstOrDefault(u => u.IdUser == updated.IdUser);
                    AssertEx.IsNotNull(reloaded, "User hasil update harus ditemukan");
                    AssertEx.AreEqual("Dina Pratama", reloaded.NamaLengkap, "NamaLengkap terupdate");
                    AssertEx.AreEqual("Nonaktif", reloaded.Status, "Status terupdate ke Nonaktif");

                    ServiceResult<User> dupRes = svc.TambahUser(new User
                    {
                        NamaLengkap = "Duplikat",
                        Username = "dina_kasir",
                        Password = "abc",
                        Role = "Cashier",
                        Status = "Aktif"
                    });
                    AssertEx.IsFalse(dupRes.Sukses, "Username duplikat harus ditolak");

                    return "Tambah, edit, nonaktifkan kasir sukses; duplikat username ditolak";
                });

            runner.Run(
                "PRD-01", "Layer 2: Backend Services", "ProdukService & Kategori",
                "Tambah kategori, tambah produk (Tersedia/Menipis/Habis), edit produk, tolak harga negatif & data kosong",
                "Kategori & produk tersimpan sesuai status stok, validasi input menolak data invalid",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    KategoriRepository katRepo = new KategoriRepository();
                    int newKatId = katRepo.Insert(new KategoriMenu { NamaKategori = "Signature", Keterangan = "Minuman spesial" });
                    AssertEx.IsTrue(newKatId > 0, "IdKategori baru > 0");

                    ProdukService svc = new ProdukService();
                    AssertEx.IsTrue(svc.GetAllKategori().Data.Any(k => k.IdKategori == newKatId), "Kategori baru terbaca di ProdukService");

                    ServiceResult<Menu> pTersedia = svc.TambahProduk(new Menu { IdKategori = newKatId, NamaMenu = "Kopi Susu Gula Aren", Harga = 24000, Stok = 15 });
                    ServiceResult<Menu> pMenipis = svc.TambahProduk(new Menu { IdKategori = newKatId, NamaMenu = "Cold Brew", Harga = 27000, Stok = 5 });
                    ServiceResult<Menu> pHabis = svc.TambahProduk(new Menu { IdKategori = newKatId, NamaMenu = "Croissant", Harga = 20000, Stok = 0 });

                    AssertEx.IsTrue(pTersedia.Sukses && pTersedia.Data.Status == "Tersedia", "Stok 15 -> Tersedia");
                    AssertEx.IsTrue(pMenipis.Sukses && pMenipis.Data.Status == "Menipis", "Stok 5 -> Menipis");
                    AssertEx.IsTrue(pHabis.Sukses && pHabis.Data.Status == "Habis", "Stok 0 -> Habis");

                    pHabis.Data.NamaMenu = "Butter Croissant";
                    pHabis.Data.Harga = 22000;
                    ServiceResult editRes = svc.UpdateProduk(pHabis.Data);
                    AssertEx.IsTrue(editRes.Sukses, "Edit produk harus sukses");

                    ServiceResult<Menu> negHarga = svc.TambahProduk(new Menu { IdKategori = newKatId, NamaMenu = "Invalid Harga", Harga = -5000, Stok = 5 });
                    AssertEx.IsFalse(negHarga.Sukses, "Harga negatif harus ditolak");

                    ServiceResult<Menu> emptyNama = svc.TambahProduk(new Menu { IdKategori = newKatId, NamaMenu = "   ", Harga = 10000, Stok = 5 });
                    AssertEx.IsFalse(emptyNama.Sukses, "Nama kosong harus ditolak");

                    ServiceResult<Menu> emptyKat = svc.TambahProduk(new Menu { IdKategori = 0, NamaMenu = "Tanpa Kat", Harga = 10000, Stok = 5 });
                    AssertEx.IsFalse(emptyKat.Sukses, "Kategori 0 harus ditolak");

                    return "Kategori baru OK, 3 status awal (Tersedia/Menipis/Habis) OK, edit OK, 3 validasi invalid ditolak";
                });

            runner.Run(
                "STK-01", "Layer 2: Backend Services", "StokService (Barang Masuk)",
                "Transisi naik stok 0 (Habis) -> +5 (Menipis) -> +10 (Tersedia) dan catat riwayat_stok Masuk positif",
                "Stok & status naik sesuai aturan, riwayat_stok mencatat jenis='Masuk' & jumlah positif",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    StokService stokSvc = new StokService();
                    MenuRepository menuRepo = new MenuRepository();

                    Menu friesAwal = menuRepo.GetById(5); // French Fries, stok 0, Habis
                    AssertEx.AreEqual(0, friesAwal.Stok, "Stok awal French Fries");
                    AssertEx.AreEqual("Habis", friesAwal.Status, "Status awal French Fries");

                    ServiceResult<RiwayatStok> r1 = stokSvc.CatatBarangMasuk(5, 5, "Restock tahap 1");
                    AssertEx.IsTrue(r1.Sukses, "Barang masuk +5 sukses");
                    AssertEx.AreEqual("Masuk", r1.Data.Jenis, "Jenis mutasi 1");
                    AssertEx.AreEqual(5, r1.Data.Jumlah, "Jumlah mutasi 1 positif");
                    Menu fries1 = menuRepo.GetById(5);
                    AssertEx.AreEqual(5, fries1.Stok, "Stok setelah +5");
                    AssertEx.AreEqual("Menipis", fries1.Status, "Status setelah +5");

                    ServiceResult<RiwayatStok> r2 = stokSvc.CatatBarangMasuk(5, 10, "Restock tahap 2");
                    AssertEx.IsTrue(r2.Sukses, "Barang masuk +10 sukses");
                    AssertEx.AreEqual("Masuk", r2.Data.Jenis, "Jenis mutasi 2");
                    AssertEx.AreEqual(10, r2.Data.Jumlah, "Jumlah mutasi 2 positif");
                    Menu fries2 = menuRepo.GetById(5);
                    AssertEx.AreEqual(15, fries2.Stok, "Stok setelah +10");
                    AssertEx.AreEqual("Tersedia", fries2.Status, "Status setelah +10");

                    return "0 (Habis) -> 5 (Menipis) -> 15 (Tersedia); riwayat_stok Masuk (+5, +10) tercatat";
                });

            runner.Run(
                "STK-02", "Layer 2: Backend Services", "StokService (Barang Keluar)",
                "Transisi turun stok 10 -> keluar 3 (7, Menipis, riwayat -3) -> keluar 7 (0, Habis) -> tolak over-stock",
                "Stok turun, riwayat simpan -3, status Menipis->Habis, over-stock ditolak",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    ProdukService produkSvc = new ProdukService();
                    StokService stokSvc = new StokService();
                    MenuRepository menuRepo = new MenuRepository();

                    Menu prod = produkSvc.TambahProduk(new Menu
                    {
                        IdKategori = 1,
                        NamaMenu = "Espresso Uji",
                        Harga = 18000,
                        Stok = 10
                    }).Data;

                    ServiceResult<RiwayatStok> k1 = stokSvc.CatatBarangKeluar(prod.IdMenu, 3, "Barang Keluar", "Rusak");
                    AssertEx.IsTrue(k1.Sukses, "Keluar 3 harus sukses");
                    AssertEx.AreEqual("Keluar", k1.Data.Jenis, "Jenis Keluar");
                    AssertEx.AreEqual(-3, k1.Data.Jumlah, "Jumlah tersimpan negatif -3");
                    Menu m1 = menuRepo.GetById(prod.IdMenu);
                    AssertEx.AreEqual(7, m1.Stok, "Stok jadi 7");
                    AssertEx.AreEqual("Menipis", m1.Status, "Status jadi Menipis");

                    ServiceResult<RiwayatStok> k2 = stokSvc.CatatBarangKeluar(prod.IdMenu, 7, "Barang Keluar", "Habis terpakai");
                    AssertEx.IsTrue(k2.Sukses, "Keluar 7 hingga 0 harus sukses");
                    Menu m2 = menuRepo.GetById(prod.IdMenu);
                    AssertEx.AreEqual(0, m2.Stok, "Stok jadi 0");
                    AssertEx.AreEqual("Habis", m2.Status, "Status jadi Habis");

                    ServiceResult<RiwayatStok> kOver = stokSvc.CatatBarangKeluar(prod.IdMenu, 1, "Barang Keluar", "Over");
                    AssertEx.IsFalse(kOver.Sukses, "Keluar melebihi stok harus ditolak");

                    return "10->7 (Menipis, jumlah=-3) -> 0 (Habis); keluar melebihi stok ditolak";
                });

            runner.Run(
                "KSR-01", "Layer 2: Backend Services", "KasirService (Keranjang & Tunai)",
                "Hitung 2 item kustomisasi (subtotal, PPN 10%, total), tolak tunai kurang, sukses tunai lebih + potong stok",
                "Subtotal=69000, PPN=6900, Total=75900, Kembalian=24100, stok berkurang & riwayat tercatat",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("kasir", "kasir123");

                    KasirService kasirSvc = new KasirService();
                    MenuRepository menuRepo = new MenuRepository();
                    StokService stokSvc = new StokService();

                    List<CartItem> cart = new List<CartItem>
                    {
                        new CartItem { IdMenu = 1, NamaMenu = "Americano", HargaSatuan = 22000, UkuranCup = "M", TakaranEs = "30", TakaranGula = "40", Jumlah = 2 },
                        new CartItem { IdMenu = 2, NamaMenu = "Matcha Green Tea", HargaSatuan = 25000, UkuranCup = "L", TakaranEs = "60", TakaranGula = "20", Jumlah = 1 }
                    };

                    AssertEx.AreClose(44000, cart[0].SubtotalItem, 0.01, "Subtotal item 1");
                    AssertEx.AreClose(25000, cart[1].SubtotalItem, 0.01, "Subtotal item 2");

                    RingkasanKeranjang ring = kasirSvc.HitungRingkasanKeranjang(cart);
                    AssertEx.AreClose(69000, ring.Subtotal, 0.01, "Subtotal");
                    AssertEx.AreClose(6900, ring.Ppn, 0.01, "PPN 10%");
                    AssertEx.AreClose(75900, ring.TotalHarga, 0.01, "TotalHarga");

                    ServiceResult<Transaksi> kurang = kasirSvc.ProsesPembayaran(cart, "Dodi", "Tunai", 50000);
                    AssertEx.IsFalse(kurang.Sukses, "Tunai kurang harus ditolak");

                    ServiceResult<Transaksi> sukses = kasirSvc.ProsesPembayaran(cart, "Dodi", "Tunai", 100000);
                    AssertEx.IsTrue(sukses.Sukses, "Tunai lebih harus sukses");
                    AssertEx.AreClose(24100, sukses.Data.Kembalian, 0.01, "Kembalian");
                    AssertEx.AreEqual("Lunas", sukses.Data.StatusTransaksi, "Status Lunas");

                    AssertEx.AreEqual(23, menuRepo.GetById(1).Stok, "Stok Americano 25->23");
                    AssertEx.AreEqual(14, menuRepo.GetById(2).Stok, "Stok Matcha 15->14");

                    List<RiwayatStok> mutasi = stokSvc.GetRiwayatStok(sukses.Data.NoFaktur).Data;
                    AssertEx.AreEqual(2, mutasi.Count, "2 mutasi stok keluar untuk faktur");

                    return "Subtotal=69000, PPN=6900, Total=75900, Kembalian=24100, stok & riwayat_stok tersinkron";
                });

            runner.Run(
                "KSR-02", "Layer 2: Backend Services", "KasirService (QRIS/Debit & Pelanggan Kosong)",
                "Checkout QRIS & Debit dengan nama pelanggan kosong -> tersimpan 'Umum', kembalian 0, status Lunas",
                "NamaPelanggan='Umum', Kembalian=0, StatusTransaksi='Lunas'",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("kasir", "kasir123");
                    KasirService kasirSvc = new KasirService();

                    List<CartItem> cart = new List<CartItem>
                    {
                        new CartItem { IdMenu = 6, NamaMenu = "Cappuccino", HargaSatuan = 26000, UkuranCup = "S", TakaranEs = "Hot", TakaranGula = "20", Jumlah = 1 }
                    };

                    ServiceResult<Transaksi> rQris = kasirSvc.ProsesPembayaran(cart, "", "QRIS", 0);
                    AssertEx.IsTrue(rQris.Sukses, "Checkout QRIS harus sukses");
                    AssertEx.AreEqual("Umum", rQris.Data.NamaPelanggan, "Pelanggan kosong -> Umum");
                    AssertEx.AreClose(0, rQris.Data.Kembalian, 0.01, "Kembalian QRIS = 0");
                    AssertEx.AreEqual("Lunas", rQris.Data.StatusTransaksi, "Status QRIS = Lunas");

                    ServiceResult<Transaksi> rDebit = kasirSvc.ProsesPembayaran(cart, "   ", "Debit", 0);
                    AssertEx.IsTrue(rDebit.Sukses, "Checkout Debit harus sukses");
                    AssertEx.AreEqual("Umum", rDebit.Data.NamaPelanggan, "Pelanggan spasi -> Umum");
                    AssertEx.AreClose(0, rDebit.Data.Kembalian, 0.01, "Kembalian Debit = 0");
                    AssertEx.AreEqual("Lunas", rDebit.Data.StatusTransaksi, "Status Debit = Lunas");

                    return "QRIS & Debit pelanggan kosong -> 'Umum', kembalian=0, status='Lunas'";
                });

            runner.Run(
                "KSR-03", "Layer 2: Backend Services", "KasirService (Validasi Stok & Atomisitas)",
                "Tolak checkout item Habis atau qty melebihi stok tanpa perubahan parsial di DB",
                "Transaksi ditolak, stok item lain dan jumlah transaksi tetap utuh",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("kasir", "kasir123");
                    KasirService kasirSvc = new KasirService();
                    MenuRepository menuRepo = new MenuRepository();

                    int trxCountBefore = kasirSvc.GetRiwayatTransaksi().Data.Count;
                    int stokAmericanoBefore = menuRepo.GetById(1).Stok;

                    List<CartItem> cartHabis = new List<CartItem>
                    {
                        new CartItem { IdMenu = 5, NamaMenu = "French Fries", HargaSatuan = 18000, Jumlah = 1 }
                    };
                    ServiceResult<Transaksi> rHabis = kasirSvc.ProsesPembayaran(cartHabis, "A", "Tunai", 50000);
                    AssertEx.IsFalse(rHabis.Sukses, "Item habis harus ditolak");

                    List<CartItem> cartMixedOver = new List<CartItem>
                    {
                        new CartItem { IdMenu = 1, NamaMenu = "Americano", HargaSatuan = 22000, Jumlah = 2 },
                        new CartItem { IdMenu = 4, NamaMenu = "Tiramisu Cake", HargaSatuan = 35000, Jumlah = 99 }
                    };
                    ServiceResult<Transaksi> rOver = kasirSvc.ProsesPembayaran(cartMixedOver, "B", "Tunai", 5000000);
                    AssertEx.IsFalse(rOver.Sukses, "Qty melebihi stok harus ditolak");

                    AssertEx.AreEqual(trxCountBefore, kasirSvc.GetRiwayatTransaksi().Data.Count, "Jumlah transaksi tidak bertambah");
                    AssertEx.AreEqual(stokAmericanoBefore, menuRepo.GetById(1).Stok, "Stok Americano tidak terpotong parsial");

                    return "Item Habis & over-stock ditolak; atomisitas terjaga (0 perubahan parsial)";
                });

            runner.Run(
                "RWY-01", "Layer 2: Backend Services", "KasirService (Riwayat & Pembatalan)",
                "Batalkan transaksi Lunas -> status Batal, stok kembali, riwayat_stok tercatat; tolak pembatalan ulang",
                "Status='Batal', stok pulih, riwayat_stok Penyesuaian Masuk tercatat, batal ulang ditolak",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("kasir", "kasir123");
                    KasirService kasirSvc = new KasirService();
                    MenuRepository menuRepo = new MenuRepository();
                    StokService stokSvc = new StokService();

                    int stokSebelumBeli = menuRepo.GetById(4).Stok; // Tiramisu Cake = 5
                    List<CartItem> cart = new List<CartItem>
                    {
                        new CartItem { IdMenu = 4, NamaMenu = "Tiramisu Cake", HargaSatuan = 35000, Jumlah = 5 }
                    };
                    ServiceResult<Transaksi> trxRes = kasirSvc.ProsesPembayaran(cart, "Pelanggan Batal", "Tunai", 200000);
                    AssertEx.IsTrue(trxRes.Sukses, "Checkout awal sukses");
                    AssertEx.AreEqual(0, menuRepo.GetById(4).Stok, "Stok jadi 0 (Habis)");
                    AssertEx.AreEqual("Habis", menuRepo.GetById(4).Status, "Status jadi Habis");

                    List<Transaksi> riwayat = kasirSvc.GetRiwayatTransaksi(trxRes.Data.NoFaktur).Data;
                    AssertEx.AreEqual(1, riwayat.Count, "Transaksi muncul di riwayat");

                    ServiceResult batalRes = kasirSvc.BatalkanTransaksi(trxRes.Data.IdTransaksi);
                    AssertEx.IsTrue(batalRes.Sukses, "Pembatalan pertama harus sukses");

                    TransaksiDetailView detail = kasirSvc.GetDetailTransaksi(trxRes.Data.IdTransaksi).Data;
                    AssertEx.AreEqual("Batal", detail.Header.StatusTransaksi, "Status transaksi jadi Batal");

                    Menu afterBatal = menuRepo.GetById(4);
                    AssertEx.AreEqual(stokSebelumBeli, afterBatal.Stok, "Stok kembali ke 5");
                    AssertEx.AreEqual("Menipis", afterBatal.Status, "Status kembali ke Menipis");

                    bool adaMutasiBalik = stokSvc.GetRiwayatStok(trxRes.Data.NoFaktur, "Penyesuaian").Data
                        .Any(r => r.Jenis == "Masuk" && r.Jumlah == 5);
                    AssertEx.IsTrue(adaMutasiBalik, "Mutasi pengembalian tercatat di riwayat_stok");

                    ServiceResult batalUlang = kasirSvc.BatalkanTransaksi(trxRes.Data.IdTransaksi);
                    AssertEx.IsFalse(batalUlang.Sukses, "Pembatalan ulang harus ditolak");

                    return "Status->Batal, stok 0->5 (Menipis), riwayat Penyesuaian +5 tercatat, batal ulang ditolak";
                });

            runner.Run(
                "DSB-01", "Layer 2: Backend Services", "DashboardService (Metrik & Sinkronisasi)",
                "Verifikasi TotalCustomer, IncomeHariIni, TotalIncome, TotalPesanan, RecentOrders, PeringatanStok (exclude Batal)",
                "Metrik akurat hanya menghitung Lunas, mengabaikan Batal, PeringatanStok sinkron",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("kasir", "kasir123");
                    KasirService kasirSvc = new KasirService();
                    DashboardService dashSvc = new DashboardService();

                    // Seed has 2 Lunas transactions from 2026-12-11: 86900 + 89100 = 176000 (2 distinct customers)
                    List<CartItem> cartLunas = new List<CartItem>
                    {
                        new CartItem { IdMenu = 1, NamaMenu = "Americano", HargaSatuan = 22000, Jumlah = 1 }
                    };
                    Transaksi trxLunas = kasirSvc.ProsesPembayaran(cartLunas, "Pelanggan Hari Ini", "QRIS", 0).Data; // 24200

                    List<CartItem> cartBatal = new List<CartItem>
                    {
                        new CartItem { IdMenu = 6, NamaMenu = "Cappuccino", HargaSatuan = 26000, Jumlah = 2 }
                    };
                    Transaksi trxBatal = kasirSvc.ProsesPembayaran(cartBatal, "Pelanggan Dibatalkan", "QRIS", 0).Data;
                    kasirSvc.BatalkanTransaksi(trxBatal.IdTransaksi);

                    ServiceResult<DashboardSummary> res = dashSvc.GetDashboardSummary(10);
                    AssertEx.IsTrue(res.Sukses && res.Data != null, "GetDashboardSummary harus sukses");

                    DashboardSummary d = res.Data;
                    AssertEx.AreEqual(3, d.TotalCustomer, "TotalCustomer (exclude Batal)");
                    AssertEx.AreClose(trxLunas.TotalHarga, d.IncomeHariIni, 0.01, "IncomeHariIni (exclude Batal & tanggal lama)");
                    AssertEx.AreClose(176000.0 + trxLunas.TotalHarga, d.TotalIncome, 0.01, "TotalIncome (seed + Lunas baru)");
                    AssertEx.AreEqual(3, d.TotalPesanan, "TotalPesanan (exclude Batal)");
                    AssertEx.IsTrue(d.RecentOrders.Count >= 4, "RecentOrders terisi");
                    AssertEx.IsTrue(d.PeringatanStok.All(m => m.Status == "Menipis" || m.Status == "Habis"), "PeringatanStok hanya Menipis/Habis");
                    AssertEx.AreEqual(3, d.PeringatanStok.Count, "3 produk Menipis/Habis pada seed");

                    return string.Format("Customer={0}, IncomeHariIni={1}, TotalIncome={2}, Pesanan={3}, PeringatanStok={4}",
                        d.TotalCustomer, d.IncomeHariIni, d.TotalIncome, d.TotalPesanan, d.PeringatanStok.Count);
                });
        }
    }
}
