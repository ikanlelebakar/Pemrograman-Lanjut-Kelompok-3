using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Services;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan
{
    public partial class FormTambahKasir : Form
    {
        private readonly UserService _userService = new UserService();
        private List<User> _users = new List<User>();
        private User _selectedUser;
        private string _pendingImageSourcePath;
        private string _currentImageRelativePath;
        private Guna2PictureBox picPreviewFoto;

        public FormTambahKasir()
        {
            InitializeComponent();
            UiHelper.NormalizeFixedLayout(this);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            SiapkanPreviewGambar();
            HubungkanEvent();
        }

        private void SiapkanPreviewGambar()
        {
            btnDropzoneFoto.AllowDrop = true;
            btnDropzoneFoto.DragEnter += btnDropzoneFoto_DragEnter;
            btnDropzoneFoto.DragDrop += btnDropzoneFoto_DragDrop;
            btnDropzoneFoto.Click += btnDropzoneFoto_Click;

            picPreviewFoto = new Guna2PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false,
                AllowDrop = true,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(244, 248, 250),
                BorderRadius = 8
            };
            picPreviewFoto.DragEnter += btnDropzoneFoto_DragEnter;
            picPreviewFoto.DragDrop += btnDropzoneFoto_DragDrop;
            picPreviewFoto.Click += btnDropzoneFoto_Click;

            btnDropzoneFoto.Controls.Add(picPreviewFoto);
            picPreviewFoto.BringToFront();
        }

        private void HubungkanEvent()
        {
            btnLogout.Click += btnLogout_Click;
            btnNavRiwayatStok.Click += btnNavRiwayatStok_Click;
            btnNavTambahProduk.Click += btnNavTambahProduk_Click;

            dgvUsers.CellClick += dgvUsers_CellClick;
        }

        private void FormTambahKasir_Load(object sender, EventArgs e)
        {
            AturTampilanTabel();
            MuatDataUsers();
            BersihkanForm();
        }

        private void AturTampilanTabel()
        {
            UiTheme.StyleGrid(dgvUsers, 38);
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.MultiSelect = false;
        }

        private void MuatDataUsers()
        {
            ServiceResult<List<User>> res = _userService.GetAllUsers();
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _users = res.Data ?? new List<User>();
            dgvUsers.Rows.Clear();

            foreach (User u in _users)
            {
                int idx = dgvUsers.Rows.Add(
                    u.IdUser,
                    u.Username,
                    new string('*', string.IsNullOrEmpty(u.Password) ? 6 : u.Password.Length),
                    u.Role,
                    u.Status);
                dgvUsers.Rows[idx].Tag = u;
            }
        }

        private void BersihkanForm()
        {
            _selectedUser = null;
            _pendingImageSourcePath = null;
            _currentImageRelativePath = null;

            txtUsername.Text = "";
            txtPassword.Text = "";
            PilihCombo(txtRole, "Cashier", "Cashier");
            PilihCombo(txtStatus, "Aktif", "Aktif");

            TampilkanPreviewGambar(null);
            dgvUsers.ClearSelection();
        }

        private static void PilihCombo(Guna2ComboBox combo, string value, string fallback)
        {
            int idx = string.IsNullOrWhiteSpace(value) ? -1 : combo.FindStringExact(value.Trim());
            if (idx < 0) idx = combo.FindStringExact(fallback);
            combo.SelectedIndex = idx >= 0 ? idx : (combo.Items.Count > 0 ? 0 : -1);
        }

        private void TampilkanPreviewGambar(string path)
        {
            Image old = picPreviewFoto.Image;
            Image loaded = UiHelper.LoadImageSafe(path);
            picPreviewFoto.Image = loaded;
            picPreviewFoto.Visible = loaded != null;
            if (loaded != null) picPreviewFoto.BringToFront();
            if (old != null) old.Dispose();
        }

        private void btnDropzoneFoto_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0 && UiHelper.IsValidImageExtension(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void btnDropzoneFoto_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                PilihFileGambar(files[0]);
            }
        }

        private void btnDropzoneFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Foto Profil";
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    PilihFileGambar(ofd.FileName);
                }
            }
        }

        private void PilihFileGambar(string filePath)
        {
            if (!UiHelper.IsValidImageExtension(filePath))
            {
                MessageBox.Show("Format gambar harus JPG atau PNG.", "Format Tidak Didukung",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            System.IO.FileInfo info = new System.IO.FileInfo(filePath);
            if (info.Length > 2 * 1024 * 1024)
            {
                MessageBox.Show("Ukuran file gambar maksimal 2 MB.", "Ukuran Terlalu Besar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _pendingImageSourcePath = filePath;
            TampilkanPreviewGambar(filePath);
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvUsers.Rows.Count) return;

            User u = dgvUsers.Rows[e.RowIndex].Tag as User;
            if (u == null) return;

            _selectedUser = u;
            _pendingImageSourcePath = null;
            _currentImageRelativePath = u.Image;

            txtUsername.Text = u.Username ?? "";
            txtPassword.Text = u.Password ?? "";
            PilihCombo(txtRole, u.Role, "Cashier");
            PilihCombo(txtStatus, u.Status, "Aktif");

            TampilkanPreviewGambar(u.Image);
        }

        private string SimpanGambarJikaAda(out bool batal)
        {
            batal = false;
            if (string.IsNullOrWhiteSpace(_pendingImageSourcePath))
            {
                return _currentImageRelativePath;
            }

            string err;
            string saved = UiHelper.SaveUploadedImage(_pendingImageSourcePath, "Users", out err);
            if (err != null)
            {
                MessageBox.Show(err, "Upload Gambar Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                batal = true;
                return null;
            }
            return saved;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            bool batal;
            string imagePath = SimpanGambarJikaAda(out batal);
            if (batal) return;

            string username = (txtUsername.Text ?? "").Trim();
            User user = new User
            {
                NamaLengkap = username,
                Username = username,
                Password = txtPassword.Text ?? "",
                Role = Convert.ToString(txtRole.SelectedItem).Trim(),
                Status = Convert.ToString(txtStatus.SelectedItem).Trim(),
                Image = imagePath
            };

            ServiceResult<User> res = _userService.TambahUser(user);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Menambah User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataUsers();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Pilih salah satu user di tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool batal;
            string imagePath = SimpanGambarJikaAda(out batal);
            if (batal) return;

            string username = (txtUsername.Text ?? "").Trim();
            User user = new User
            {
                IdUser = _selectedUser.IdUser,
                NamaLengkap = string.IsNullOrWhiteSpace(_selectedUser.NamaLengkap) ? username : _selectedUser.NamaLengkap,
                Username = username,
                Password = txtPassword.Text ?? "",
                Role = Convert.ToString(txtRole.SelectedItem).Trim(),
                Status = Convert.ToString(txtStatus.SelectedItem).Trim(),
                Image = imagePath
            };

            ServiceResult res = _userService.UpdateUser(user);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Memperbarui User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataUsers();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Pilih user dari tabel yang ingin dihapus.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Yakin ingin menghapus user '" + _selectedUser.Username + "'?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ServiceResult res = _userService.HapusUser(_selectedUser.IdUser);
            if (!res.Sukses)
            {
                MessageBox.Show(res.Pesan, "Gagal Menghapus User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MuatDataUsers();
            BersihkanForm();
            MessageBox.Show(res.Pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormDashboard());
        }

        private void btnNavTambahKasir_Click(object sender, EventArgs e)
        {
            MuatDataUsers();
        }

        private void btnNavTambahProduk_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormTambahProduk());
        }

        private void btnNavRiwayatStok_Click(object sender, EventArgs e)
        {
            FormLogin.Buka(this, new FormRiwayatStok());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Kembali ke halaman login?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormLogin.Logout(this);
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            FormLogin.Keluar();
        }

        private void FormTambahKasir_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!FormLogin.SedangBerpindah && !FormLogin.SedangKeluar) FormLogin.Keluar();
        }
    }
}
