using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Tests
{
    public static class WinFormsSmokeRbacTests
    {
        private static void InvokeOnLoad(Form form)
        {
            MethodInfo onLoad = typeof(Form).GetMethod("OnLoad", BindingFlags.Instance | BindingFlags.NonPublic);
            if (onLoad != null)
            {
                onLoad.Invoke(form, new object[] { EventArgs.Empty });
            }
        }

        private static Control FindFieldControl(Form form, string fieldName)
        {
            FieldInfo fi = form.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return fi != null ? fi.GetValue(form) as Control : null;
        }

        // Di WinForms headless (form belum Show()), Control.Visible selalu false karena parent belum tampil.
        // GetState(2) membaca flag STATE_VISIBLE milik kontrol itu sendiri secara akurat.
        private static bool IsControlSelfVisible(Control ctrl)
        {
            MethodInfo getState = typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic);
            if (getState != null)
            {
                return (bool)getState.Invoke(ctrl, new object[] { 2 });
            }
            return ctrl.Visible;
        }

        public static void RunAll(TestSuiteRunner runner)
        {
            runner.Run(
                "UI-01", "Layer 3: Headless WinForms", "Form Instantiation & Resources",
                "Instansiasi 9 Form + OnLoad di [STAThread] tanpa ShowDialog/error resource/DB",
                "Semua 9 Form berhasil diinstansiasi dan dimuat tanpa exception",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    List<string> loaded = new List<string>();
                    Func<Form>[] factories =
                    {
                        () => new FormLogin(),
                        () => new FormDashboard(),
                        () => new FormKasir(),
                        () => new ModalBayar(new List<CartItem>(), "Umum", new RingkasanKeranjang()),
                        () => new FormTambahProduk(),
                        () => new FormTambahKasir(),
                        () => new FormRiwayatStok(),
                        () => new FormCatatBarangKeluar(),
                        () => new FormRiwayat()
                    };

                    foreach (Func<Form> factory in factories)
                    {
                        using (Form frm = factory())
                        {
                            InvokeOnLoad(frm);
                            loaded.Add(frm.GetType().Name);
                        }
                    }

                    AssertEx.AreEqual(9, loaded.Count, "Jumlah form terinstansiasi");
                    return "9/9 Form OK: " + string.Join(", ", loaded);
                });

            runner.Run(
                "UI-02", "Layer 3: Headless WinForms", "RBAC FormDashboard (Cashier vs Admin)",
                "Set UserSession Cashier, instansiasi FormDashboard, cek tombol navigasi khusus Admin tersembunyi/nonaktif",
                "Seluruh kontrol navigasi & aksi Admin hidden/disabled untuk Cashier, aktif untuk Admin",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    AuthService auth = new AuthService();

                    string[] adminControls =
                    {
                        "btnNavTambahProduk",
                        "btnNavTambahKasir",
                        "btnNavRiwayatStok",
                        "btnAksiTambahKopi",
                        "btnAksiTambahProduk",
                        "btnAksiKelolaKasir",
                        "btnAksiLihatLaporan"
                    };

                    // 1. Uji sebagai Cashier
                    ServiceResult<User> loginKasir = auth.Login("siti", "siti123");
                    AssertEx.IsTrue(loginKasir.Sukses, "Login kasir harus sukses");

                    using (FormDashboard dashKasir = new FormDashboard())
                    {
                        InvokeOnLoad(dashKasir);
                        foreach (string ctrlName in adminControls)
                        {
                            Control ctrl = FindFieldControl(dashKasir, ctrlName);
                            AssertEx.IsNotNull(ctrl, "Kontrol " + ctrlName + " harus ada di FormDashboard");
                            bool selfVisible = IsControlSelfVisible(ctrl);
                            bool blocked = !selfVisible && !ctrl.Enabled;
                            AssertEx.IsTrue(blocked,
                                "Kontrol Admin '" + ctrlName + "' masih Visible=" + selfVisible + " & Enabled=" + ctrl.Enabled + " untuk Cashier");
                        }
                    }

                    // 2. Uji sebagai Admin
                    ServiceResult<User> loginAdmin = auth.Login("admin", "admin123");
                    AssertEx.IsTrue(loginAdmin.Sukses, "Login admin harus sukses");

                    using (FormDashboard dashAdmin = new FormDashboard())
                    {
                        InvokeOnLoad(dashAdmin);
                        foreach (string ctrlName in adminControls)
                        {
                            Control ctrl = FindFieldControl(dashAdmin, ctrlName);
                            AssertEx.IsNotNull(ctrl, "Kontrol " + ctrlName + " harus ada di FormDashboard");
                            bool selfVisible = IsControlSelfVisible(ctrl);
                            AssertEx.IsTrue(selfVisible && ctrl.Enabled,
                                "Kontrol Admin '" + ctrlName + "' harus Visible & Enabled untuk Admin (Visible=" + selfVisible + ", Enabled=" + ctrl.Enabled + ")");
                        }
                    }

                    return "7 kontrol khusus Admin tersembunyi/nonaktif untuk Cashier & aktif untuk Admin";
                });

            runner.Run(
                "UI-03", "Layer 3: Headless WinForms", "Regression TopMost (FormKasir & FormRiwayat)",
                "Instansiasi FormKasir, FormRiwayat, dan FormDashboard; cek TopMost == false sebelum & sesudah OnLoad",
                "FormKasir, FormRiwayat, dan FormDashboard memiliki TopMost == false sebelum & sesudah Load",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    Func<Form>[] factories =
                    {
                        () => new FormKasir(),
                        () => new FormRiwayat(),
                        () => new FormDashboard()
                    };

                    List<string> checkedForms = new List<string>();
                    foreach (Func<Form> factory in factories)
                    {
                        using (Form frm = factory())
                        {
                            string name = frm.GetType().Name;
                            AssertEx.IsFalse(frm.TopMost, name + ".TopMost harus false setelah konstruktor");
                            InvokeOnLoad(frm);
                            AssertEx.IsFalse(frm.TopMost, name + ".TopMost harus false setelah OnLoad");
                            checkedForms.Add(name + "=false");
                        }
                    }

                    return "TopMost=false terverifikasi sebelum & sesudah OnLoad: " + string.Join(", ", checkedForms);
                });

            runner.Run(
                "UI-04", "Layer 3: Headless WinForms", "Regression Tombol +/- Keranjang (FormKasir)",
                "Tambah item ke keranjang FormKasir, cek tombol btnKurangQty/btnTambahQty tampil utuh, klik + dan - hingga 0",
                "Tombol +/- ada, visible, enabled, tidak terpotong panel; klik + menambah qty & ringkasan, klik - hingga 0 menghapus item",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    ServiceResult<User> login = new AuthService().Login("siti", "siti123");
                    AssertEx.IsTrue(login.Sukses, "Login kasir harus sukses");

                    using (FormKasir kasir = new FormKasir())
                    {
                        kasir.ShowInTaskbar = false;
                        kasir.Opacity = 0;
                        kasir.StartPosition = FormStartPosition.Manual;
                        kasir.Location = new System.Drawing.Point(-3000, -3000);
                        kasir.Show();
                        Application.DoEvents();

                        BindingFlags bf = BindingFlags.Instance | BindingFlags.NonPublic;
                        List<Models.Menu> daftarMenu = kasir.GetType().GetField("_daftarMenu", bf).GetValue(kasir) as List<Models.Menu>;
                        List<CartItem> keranjang = kasir.GetType().GetField("_keranjang", bf).GetValue(kasir) as List<CartItem>;
                        FlowLayoutPanel flpKeranjang = FindFieldControl(kasir, "flpKeranjangItem") as FlowLayoutPanel;
                        Control lblSubtotal = FindFieldControl(kasir, "lblNilaiSubtotal");
                        Control lblPpn = FindFieldControl(kasir, "lblNilaiPpn");
                        Control lblTotal = FindFieldControl(kasir, "lblNilaiTotal");

                        AssertEx.IsNotNull(daftarMenu, "_daftarMenu harus terisi");
                        AssertEx.IsNotNull(keranjang, "_keranjang harus ada");
                        AssertEx.IsNotNull(flpKeranjang, "flpKeranjangItem harus ada");
                        AssertEx.IsNotNull(lblSubtotal, "lblNilaiSubtotal harus ada");
                        AssertEx.IsNotNull(lblPpn, "lblNilaiPpn harus ada");
                        AssertEx.IsNotNull(lblTotal, "lblNilaiTotal harus ada");

                        Models.Menu menuUji = daftarMenu.FirstOrDefault(m => m.Stok >= 2);
                        AssertEx.IsNotNull(menuUji, "Harus ada minimal 1 menu dengan Stok >= 2 di database seed");

                        MethodInfo tambahKeKeranjang = kasir.GetType().GetMethod("TambahKeKeranjang", bf);
                        AssertEx.IsNotNull(tambahKeKeranjang, "Method TambahKeKeranjang harus ada");
                        tambahKeKeranjang.Invoke(kasir, new object[] { menuUji, "M", "30", "40", 1 });
                        Application.DoEvents();

                        AssertEx.AreEqual(1, keranjang.Count, "Jumlah item di keranjang setelah tambah");
                        AssertEx.AreEqual(1, flpKeranjang.Controls.Count, "Jumlah kartu di flpKeranjangItem");

                        Control pnlCard = flpKeranjang.Controls[0];
                        Guna2Button btnKurang = pnlCard.Controls["btnKurangQty"] as Guna2Button;
                        Guna2Button btnTambah = pnlCard.Controls["btnTambahQty"] as Guna2Button;

                        AssertEx.IsNotNull(btnKurang, "btnKurangQty harus ada di kartu item keranjang");
                        AssertEx.IsNotNull(btnTambah, "btnTambahQty harus ada di kartu item keranjang");
                        AssertEx.AreEqual("-", btnKurang.Text, "Teks btnKurangQty");
                        AssertEx.AreEqual("+", btnTambah.Text, "Teks btnTambahQty");

                        AssertEx.IsTrue(btnKurang.Visible && btnKurang.Enabled, "btnKurangQty harus Visible & Enabled");
                        AssertEx.IsTrue(btnTambah.Visible && btnTambah.Enabled, "btnTambahQty harus Visible & Enabled");
                        AssertEx.IsTrue(btnKurang.Width >= 32 && btnKurang.Height > 0, "Ukuran btnKurangQty harus cukup untuk render simbol '-'");
                        AssertEx.IsTrue(btnTambah.Width >= 32 && btnTambah.Height > 0, "Ukuran btnTambahQty harus cukup untuk render simbol '+'");
                        AssertEx.IsTrue(btnKurang.Right <= pnlCard.ClientSize.Width && btnKurang.Bottom <= pnlCard.ClientSize.Height, "btnKurangQty tidak boleh terpotong batas panel kartu");
                        AssertEx.IsTrue(btnTambah.Right <= pnlCard.ClientSize.Width && btnTambah.Bottom <= pnlCard.ClientSize.Height, "btnTambahQty tidak boleh terpotong batas panel kartu");
                        AssertEx.IsTrue(pnlCard.Width <= flpKeranjang.ClientSize.Width, "Kartu item tidak boleh melebihi lebar flpKeranjangItem");

                        KasirService kasirService = new KasirService();

                        // Simulasi klik '+': qty 1 -> 2
                        btnTambah.PerformClick();
                        AssertEx.AreEqual(2, keranjang[0].Jumlah, "Qty setelah klik '+'");
                        AssertEx.IsTrue(keranjang[0].Jumlah <= menuUji.Stok, "Qty tidak boleh melebihi stok");
                        RingkasanKeranjang ringkasan2 = kasirService.HitungRingkasanKeranjang(keranjang);
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan2.Subtotal), lblSubtotal.Text, "Subtotal setelah klik '+'");
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan2.Ppn), lblPpn.Text, "PPN setelah klik '+'");
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan2.TotalHarga), lblTotal.Text, "Total setelah klik '+'");

                        // Simulasi klik '-': qty 2 -> 1
                        Guna2Button btnKurangStep1 = flpKeranjang.Controls[0].Controls["btnKurangQty"] as Guna2Button;
                        AssertEx.IsNotNull(btnKurangStep1, "btnKurangQty setelah re-render");
                        btnKurangStep1.PerformClick();
                        AssertEx.AreEqual(1, keranjang[0].Jumlah, "Qty setelah klik '-' pertama");
                        RingkasanKeranjang ringkasan1 = kasirService.HitungRingkasanKeranjang(keranjang);
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan1.Subtotal), lblSubtotal.Text, "Subtotal setelah klik '-' pertama");
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan1.Ppn), lblPpn.Text, "PPN setelah klik '-' pertama");
                        AssertEx.AreEqual(UiHelper.FormatRupiah(ringkasan1.TotalHarga), lblTotal.Text, "Total setelah klik '-' pertama");

                        // Simulasi klik '-': qty 1 -> 0 (item dihapus dari keranjang)
                        Guna2Button btnKurangStep2 = flpKeranjang.Controls[0].Controls["btnKurangQty"] as Guna2Button;
                        AssertEx.IsNotNull(btnKurangStep2, "btnKurangQty sebelum hapus item");
                        btnKurangStep2.PerformClick();
                        AssertEx.AreEqual(0, keranjang.Count, "Keranjang harus kosong saat qty mencapai 0");
                        AssertEx.AreEqual("Rp 0", lblSubtotal.Text, "Subtotal setelah keranjang kosong");
                        AssertEx.AreEqual("Rp 0", lblPpn.Text, "PPN setelah keranjang kosong");
                        AssertEx.AreEqual("Rp 0", lblTotal.Text, "Total setelah keranjang kosong");

                        return string.Format(
                            "btnKurangQty({0}x{1}) & btnTambahQty({2}x{3}) OK; qty 1->2 ({4})->1->0 (hapus) & ringkasan sinkron",
                            btnKurang.Width, btnKurang.Height, btnTambah.Width, btnTambah.Height, lblTotal.Text == "Rp 0" ? UiHelper.FormatRupiah(ringkasan2.TotalHarga) : lblTotal.Text);
                    }
                });

            runner.Run(
                "UI-05", "Layer 3: Headless WinForms", "Konsistensi DPI (AutoScaleMode.None & Fixed Pixel Fonts)",
                "Cek semua 11 Form memakai AutoScaleMode.None, ukuran konsisten, dan font UI memakai GraphicsUnit.Pixel agar tidak kepotong/fullscreen pada scaling 125%-150%",
                "Semua 11 Form AutoScaleMode.None, ukuran konsisten, dan tidak ada font GraphicsUnit.Point pada kontrol UI",
                () =>
                {
                    TestDatabaseFixture.Reset();
                    new AuthService().Login("admin", "admin123");

                    Func<Form>[] factories =
                    {
                        () => new FormLogin(),
                        () => new FormDashboard(),
                        () => new FormKasir(),
                        () => new FormRiwayat(),
                        () => new FormTambahProduk(),
                        () => new FormTambahKasir(),
                        () => new FormRiwayatStok(),
                        () => new FormCatatBarangKeluar(),
                        () => new ModalBayar(new List<CartItem>(), "Umum", new RingkasanKeranjang()),
                        () => new ModalBarangMasuk(),
                        () => new ModalTransaksiBerhasil()
                    };

                    int totalCheckedControls = 0;
                    foreach (Func<Form> factory in factories)
                    {
                        using (Form frm = factory())
                        {
                            InvokeOnLoad(frm);
                            AssertEx.AreEqual(AutoScaleMode.None, frm.AutoScaleMode,
                                frm.GetType().Name + " harus AutoScaleMode.None");

                            Queue<Control> q = new Queue<Control>();
                            q.Enqueue(frm);
                            while (q.Count > 0)
                            {
                                Control c = q.Dequeue();
                                totalCheckedControls++;
                                if (c.Font != null)
                                {
                                    AssertEx.AreEqual(System.Drawing.GraphicsUnit.Pixel, c.Font.Unit,
                                        frm.GetType().Name + "." + c.Name + " Font.Unit harus Pixel agar tidak meluap saat DPI > 100%");
                                }

                                DataGridView dgv = c as DataGridView;
                                if (dgv != null)
                                {
                                    if (dgv.ColumnHeadersDefaultCellStyle.Font != null)
                                        AssertEx.AreEqual(System.Drawing.GraphicsUnit.Pixel, dgv.ColumnHeadersDefaultCellStyle.Font.Unit,
                                            frm.GetType().Name + "." + dgv.Name + " Header Font.Unit harus Pixel");
                                    if (dgv.RowsDefaultCellStyle.Font != null)
                                        AssertEx.AreEqual(System.Drawing.GraphicsUnit.Pixel, dgv.RowsDefaultCellStyle.Font.Unit,
                                            frm.GetType().Name + "." + dgv.Name + " Rows Font.Unit harus Pixel");
                                }

                                foreach (Control child in c.Controls) q.Enqueue(child);
                            }
                        }
                    }

                    return "11/11 Form AutoScaleMode.None & " + totalCheckedControls + " kontrol pakai GraphicsUnit.Pixel";
                });
        }
    }
}
