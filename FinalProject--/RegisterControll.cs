using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject__
{
    public partial class RegisterControll : UserControl
    {
        private UserService userService;

        public RegisterControll()
        {
            InitializeComponent();
            userService = new UserService();
        }

        private void RegisterControll_Load(object sender, EventArgs e)
        {
            // user_id saat load
        }

        private void bRegister_Click(object sender, EventArgs e)
        {
            // Ambil data dari textbox
            string name = txtNama.Text;
            string alamat = txtAlamat.Text;
            string username = txtUsername.Text;
            string email = txtEmail.Text;
            string telepon = txtTelepon.Text;
            string password = txtPassword.Text;

            // Validasi input
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(alamat) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(telepon) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Semua field harus diisi!", "Validasi Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi panjang password
            if (password.Length < 2)
            {
                MessageBox.Show("Password minimal 2 karakter!", "Validasi Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi format email sederhana
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Format email tidak valid!", "Validasi Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi panjang nomor telepon
            if (telepon.Length != 13)
            {
                MessageBox.Show("Nomor telepon harus 13 karakter!", "Validasi Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // user_id otomatis
            string user_id = userService.GenerateUserId();

            // Proses registrasi
            bool success = userService.Register(user_id, name, alamat, username, email, telepon, password);

            if (success)
            {
                // Jika registrasi berhasil, pindah ke login
                ClearForm();
                Form1 mainForm = this.FindForm() as Form1;
                if (mainForm != null)
                {
                    mainForm.ShowLogin();
                }
            }
        }

        // Method untuk clear form setelah registrasi berhasil
        private void ClearForm()
        {
            txtNama.Text = "";
            txtAlamat.Text = "";
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtTelepon.Text = "";
            txtPassword.Text = "";
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 mainForm = this.FindForm() as Form1;
            if (mainForm != null)
            {
                mainForm.ShowLogin();
            }
        }
    }
}