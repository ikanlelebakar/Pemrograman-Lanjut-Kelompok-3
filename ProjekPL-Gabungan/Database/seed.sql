PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

INSERT INTO users (id_user, nama_lengkap, username, password, role, status, image, date_register) VALUES
(1, 'Budi Santoso', 'admin', 'admin123', 'Admin', 'Aktif', NULL, '2026-12-01 08:00:00'),
(2, 'Siti Rahmawati', 'siti', 'siti123', 'Cashier', 'Aktif', NULL, '2026-12-01 08:15:00');

INSERT INTO kategori_menu (id_kategori, nama_kategori, keterangan) VALUES
(1, 'Coffee', 'Minuman kopi klasik dan espresso-based'),
(2, 'Tea', 'Pilihan teh seduh panas dan dingin'),
(3, 'Latte', 'Minuman berbasis susu dengan espresso atau rasa'),
(4, 'Dessert', 'Kue dan hidangan penutup manis'),
(5, 'Snack', 'Camilan ringan pendamping minuman');

INSERT INTO menu (id_menu, kode_menu, id_kategori, nama_menu, deskripsi, harga, stok, status, gambar) VALUES
(1, 'PRD-001', 1, 'Americano', 'Espresso dengan tambahan air mineral', 22000.0, 25, 'Tersedia', 'Assets/Products/americano.jpg'),
(2, 'PRD-002', 2, 'Matcha Green Tea', 'Teh hijau Jepang dengan aroma autentik', 25000.0, 15, 'Tersedia', 'Assets/Products/matcha_green_tea.jpg'),
(3, 'PRD-003', 3, 'Caramel Latte', 'Espresso, susu segar, dan sirup karamel', 28000.0, 8, 'Menipis', 'Assets/Products/caramel_latte.jpg'),
(4, 'PRD-004', 4, 'Tiramisu Cake', 'Kue tiramisu lembut dengan taburan kakao', 35000.0, 5, 'Menipis', 'Assets/Products/tiramisu_cake.jpg'),
(5, 'PRD-005', 5, 'French Fries', 'Kentang goreng renyah disajikan hangat', 18000.0, 0, 'Habis', 'Assets/Products/french_fries.jpg'),
(6, 'PRD-006', 1, 'Cappuccino', 'Espresso dengan steamed milk dan foam tebal', 26000.0, 20, 'Tersedia', 'Assets/Products/cappuccino.jpg');

INSERT INTO transaksi (
    id_transaksi, no_faktur, tanggal_transaksi, id_user, nama_pelanggan,
    subtotal, ppn, total_harga, metode_pembayaran, jumlah_bayar, kembalian, status_transaksi
) VALUES
(1, 'TRX-20261211-001', '2026-12-11 09:30:00', 2, 'Andi Pratama', 79000.0, 7900.0, 86900.0, 'Tunai', 100000.0, 13100.0, 'Lunas'),
(2, 'TRX-20261211-002', '2026-12-11 11:15:00', 2, 'Rina Kusuma', 81000.0, 8100.0, 89100.0, 'QRIS', 89100.0, 0.0, 'Lunas');

INSERT INTO detail_transaksi (
    id_detail, id_transaksi, id_menu, ukuran_cup, takaran_es, takaran_gula, jumlah, harga_satuan, subtotal_item
) VALUES
(1, 1, 1, 'M', '30', '20', 2, 22000.0, 44000.0),
(2, 1, 4, NULL, NULL, NULL, 1, 35000.0, 35000.0),
(3, 2, 3, 'L', '60', '40', 2, 28000.0, 56000.0),
(4, 2, 2, 'M', 'Hot', '20', 1, 25000.0, 25000.0);

INSERT INTO riwayat_stok (
    id_riwayat, kode_mutasi, id_menu, id_user, tanggal, jenis, kategori_mutasi, jumlah, stok_akhir, keterangan
) VALUES
(1, 'MVT-0001', 1, 1, '2026-12-01 08:30:00', 'Masuk', 'Produk Baru', 27, 27, 'Stok awal produk baru Americano'),
(2, 'MVT-0002', 3, 1, '2026-12-10 14:00:00', 'Masuk', 'Barang Masuk', 10, 10, 'Restock dari supplier'),
(3, 'MVT-0003', 1, 2, '2026-12-11 09:30:00', 'Keluar', 'Barang Keluar', -2, 25, 'Terjual (TRX-20261211-001)'),
(4, 'MVT-0004', 3, 2, '2026-12-11 11:15:00', 'Keluar', 'Barang Keluar', -2, 8, 'Terjual (TRX-20261211-002)');

COMMIT;
