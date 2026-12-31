using System;
using System.Windows.Forms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormLogin : Form
    {
        private readonly AuthService _authService = new AuthService();

        internal static FormLogin Instance { get; private set; }
        internal static bool SedangBerpindah { get; private set; }
        internal static bool SedangKeluar { get; private set; }

        internal static void Buka(Form dari, Form tujuan)
        {
            SedangBerpindah = true;
            try
            {
                tujuan.Show();
                tujuan.Activate();
                if (dari != null && dari != Instance)
                {
                    dari.Close();
                }
            }
            finally
            {
                SedangBerpindah = false;
            }
        }

        internal static void Logout(Form dari)
        {
            new AuthService().Logout();
            if (Instance != null && !Instance.IsDisposed)
            {
                Instance.ResetInputPassword();
                Buka(dari, Instance);
            }
            else
            {
                Keluar();
            }
        }

        internal static void Keluar()
        {
            SedangKeluar = true;
            new AuthService().Logout();
            Application.Exit();
        }

        public FormLogin()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);
            Instance = this;

            txtPassword.UseSystemPasswordChar = true;
            btnLogin.Click += btnLogin_Click;
            txtUsername.KeyDown += txtUsername_KeyDown;
            txtPassword.KeyDown += txtPassword_KeyDown;
            this.FormClosed += FormLogin_FormClosed;
        }

        internal void ResetInputPassword()
        {
            txtPassword.Text = "";
            txtUsername.Focus();
        }

        private void HandleEnterLogin(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin_Click(btnLogin, EventArgs.Empty);
            }
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            HandleEnterLogin(e);
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            HandleEnterLogin(e);
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!SedangKeluar) Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = (txtUsername.Text ?? "").Trim();
            string password = txtPassword.Text ?? "";

            ServiceResult<User> hasil = _authService.Login(username, password);
            if (!hasil.Sukses)
            {
                MessageBox.Show(hasil.Pesan, "Login Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            txtPassword.Text = "";

            if (string.Equals(UserSession.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                new FormDashboard().Show();
                this.Hide();
            }
            else if (string.Equals(UserSession.CurrentRole, "Cashier", StringComparison.OrdinalIgnoreCase))
            {
                new FormKasir().Show();
                this.Hide();
            }
            else
            {
                _authService.Logout();
                MessageBox.Show("Role akun tidak dikenali: " + UserSession.CurrentRole, "Login Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Keluar();
        }
    }
}
