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
    public partial class Form3 : Form
    {
        private string currentUserId;
        private string userName;

        public Form3(string userId, string userName)
        {
            InitializeComponent();
            this.currentUserId = userId;
            this.userName = userName;
        }

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Tampilkan UserBuku pertama kali
            ShowUserBuku();

            if (!string.IsNullOrEmpty(userName))
            {
                this.Text = "Anggota Dashboard - " + userName;
                label2.Text = userName;
            }
            else
            {
                this.Text = "Anggota Dashboard";
                label2.Text = "";
            }
        }

        private void ShowUserBuku()
        {
            panelContent.Controls.Clear();
            UserBuku userBuku = new UserBuku(currentUserId);
            userBuku.Dock = DockStyle.Fill;
            panelContent.Controls.Add(userBuku);
        }

        private void ShowUserPeminjaman()
        {
            panelContent.Controls.Clear();
            UserPeminjaman userPinjam = new UserPeminjaman(currentUserId);
            userPinjam.Dock = DockStyle.Fill;
            panelContent.Controls.Add(userPinjam);
        }

        private void ShowUserRiwayat()
        {
            panelContent.Controls.Clear();
            UserRiwayat userRiwayat = new UserRiwayat(currentUserId);
            userRiwayat.Dock = DockStyle.Fill;
            panelContent.Controls.Add(userRiwayat);
        }

        private void btnBuku_Click(object sender, EventArgs e)
        {
            ShowUserBuku();
        }

        private void btnPinjam_Click(object sender, EventArgs e)
        {
            ShowUserPeminjaman();
        }

        private void btnRiwayat_Click(object sender, EventArgs e)
        {
            ShowUserRiwayat();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            Logout();
        }

        private void Logout()
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout",
                                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (Model.name != null)
                {
                    Model.Clear();
                }

                Form1 mainForm = Application.OpenForms["Form1"] as Form1;
                if (mainForm != null)
                {
                    mainForm.Show();
                }

                this.Close();
            }
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Optional
        }
    }
}