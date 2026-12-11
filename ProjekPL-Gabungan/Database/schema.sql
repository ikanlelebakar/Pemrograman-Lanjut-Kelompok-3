PRAGMA foreign_keys = ON;

CREATE TABLE users (
    id_user INTEGER PRIMARY KEY AUTOINCREMENT,
    nama_lengkap TEXT NOT NULL,
    username TEXT NOT NULL UNIQUE,
    password TEXT NOT NULL,
    role TEXT NOT NULL CHECK(role IN ('Admin', 'Cashier')),
    status TEXT NOT NULL DEFAULT 'Aktif' CHECK(status IN ('Aktif', 'Nonaktif')),
    image TEXT,
    date_register TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE TABLE kategori_menu (
    id_kategori INTEGER PRIMARY KEY AUTOINCREMENT,
    nama_kategori TEXT NOT NULL UNIQUE,
    keterangan TEXT
);

CREATE TABLE menu (
    id_menu INTEGER PRIMARY KEY AUTOINCREMENT,
    kode_menu TEXT NOT NULL UNIQUE,
    id_kategori INTEGER NOT NULL,
    nama_menu TEXT NOT NULL,
    deskripsi TEXT,
    harga REAL NOT NULL CHECK(harga >= 0),
    stok INTEGER NOT NULL DEFAULT 0 CHECK(stok >= 0),
    status TEXT NOT NULL CHECK(status IN ('Tersedia', 'Menipis', 'Habis')),
    gambar TEXT,
    CHECK (
        (stok = 0 AND status = 'Habis') OR
        (stok >= 1 AND stok < 10 AND status = 'Menipis') OR
        (stok >= 10 AND status = 'Tersedia')
    ),
    FOREIGN KEY (id_kategori) REFERENCES kategori_menu(id_kategori)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

CREATE TABLE transaksi (
    id_transaksi INTEGER PRIMARY KEY AUTOINCREMENT,
    no_faktur TEXT NOT NULL UNIQUE,
    tanggal_transaksi TEXT NOT NULL DEFAULT (datetime('now', 'localtime')),
    id_user INTEGER NOT NULL,
    nama_pelanggan TEXT NOT NULL DEFAULT 'Umum',
    subtotal REAL NOT NULL CHECK(subtotal >= 0),
    ppn REAL NOT NULL CHECK(ppn >= 0),
    total_harga REAL NOT NULL CHECK(total_harga >= 0),
    metode_pembayaran TEXT NOT NULL CHECK(metode_pembayaran IN ('Tunai', 'QRIS', 'Debit')),
    jumlah_bayar REAL NOT NULL CHECK(jumlah_bayar >= 0),
    kembalian REAL NOT NULL CHECK(kembalian >= 0),
    status_transaksi TEXT NOT NULL DEFAULT 'Lunas' CHECK(status_transaksi IN ('Lunas', 'Tertunda', 'Batal')),
    FOREIGN KEY (id_user) REFERENCES users(id_user)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

CREATE TABLE detail_transaksi (
    id_detail INTEGER PRIMARY KEY AUTOINCREMENT,
    id_transaksi INTEGER NOT NULL,
    id_menu INTEGER NOT NULL,
    ukuran_cup TEXT CHECK(ukuran_cup IN ('S', 'M', 'L') OR ukuran_cup IS NULL),
    takaran_es TEXT CHECK(takaran_es IN ('Hot', '0', '30', '60') OR takaran_es IS NULL),
    takaran_gula TEXT CHECK(takaran_gula IN ('20', '40', '60', '80') OR takaran_gula IS NULL),
    jumlah INTEGER NOT NULL CHECK(jumlah > 0),
    harga_satuan REAL NOT NULL CHECK(harga_satuan >= 0),
    subtotal_item REAL NOT NULL CHECK(subtotal_item >= 0),
    FOREIGN KEY (id_transaksi) REFERENCES transaksi(id_transaksi)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    FOREIGN KEY (id_menu) REFERENCES menu(id_menu)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

CREATE TABLE riwayat_stok (
    id_riwayat INTEGER PRIMARY KEY AUTOINCREMENT,
    kode_mutasi TEXT NOT NULL UNIQUE,
    id_menu INTEGER NOT NULL,
    id_user INTEGER NOT NULL,
    tanggal TEXT NOT NULL DEFAULT (datetime('now', 'localtime')),
    jenis TEXT NOT NULL CHECK(jenis IN ('Masuk', 'Keluar')),
    kategori_mutasi TEXT NOT NULL CHECK(kategori_mutasi IN ('Barang Masuk', 'Barang Keluar', 'Produk Baru', 'Penyesuaian')),
    jumlah INTEGER NOT NULL CHECK(jumlah != 0),
    stok_akhir INTEGER NOT NULL CHECK(stok_akhir >= 0),
    keterangan TEXT,
    CHECK (
        (jenis = 'Masuk' AND jumlah > 0) OR
        (jenis = 'Keluar' AND jumlah < 0)
    ),
    FOREIGN KEY (id_menu) REFERENCES menu(id_menu)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    FOREIGN KEY (id_user) REFERENCES users(id_user)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

CREATE INDEX idx_menu_id_kategori ON menu(id_kategori);
CREATE INDEX idx_transaksi_id_user ON transaksi(id_user);
CREATE INDEX idx_transaksi_tanggal ON transaksi(tanggal_transaksi);
CREATE INDEX idx_transaksi_status ON transaksi(status_transaksi);
CREATE INDEX idx_detail_transaksi_id_transaksi ON detail_transaksi(id_transaksi);
CREATE INDEX idx_detail_transaksi_id_menu ON detail_transaksi(id_menu);
CREATE INDEX idx_riwayat_stok_id_menu ON riwayat_stok(id_menu);
CREATE INDEX idx_riwayat_stok_id_user ON riwayat_stok(id_user);
CREATE INDEX idx_riwayat_stok_tanggal ON riwayat_stok(tanggal);
