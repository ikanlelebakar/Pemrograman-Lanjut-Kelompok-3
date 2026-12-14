using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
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
                    ServiceResult<User> loginKasir = auth.Login("kasir", "kasir123");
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
        }
    }
}
