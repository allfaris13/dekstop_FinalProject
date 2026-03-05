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
    public partial class Form2 : Form
    {
        private string userName;

        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string userName)
        {
            InitializeComponent();
            this.userName = userName;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ShowPage(new DashboardControl());

            if (!string.IsNullOrEmpty(userName))
            {
                this.Text = "Admin Dashboard - " + userName;
                label2.Text = userName;
            }
          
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
                // Clear data user
                if (Model.name != null)
                {
                    Model.Clear();
                }

                // Kembali ke login
                Form1 mainForm = Application.OpenForms["Form1"] as Form1;
                if (mainForm != null)
                {
                    mainForm.Show();
                }

                this.Close();
            }

        }

        private void ShowPage(UserControl page)
        {
            panelContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            panelContent.Controls.Add(page);
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            ShowPage(new DashboardControl());
        }

        private void btnPenulis_Click_1(object sender, EventArgs e)
        {
            ShowPage(new AuthorControl());
        }

        private void btnPenerbit_Click(object sender, EventArgs e)
        {
            ShowPage(new PenerbitControlcs());
        }

        private void btnRak_Click(object sender, EventArgs e)
        {
            ShowPage(new RakControl());
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            ShowPage(new KategoriControl());
        }

        private void btnBuku_Click(object sender, EventArgs e)
        {
            ShowPage(new BukuControl());
        }

        private void btnPeminjaman_Click(object sender, EventArgs e)
        {
            ShowPage(new PeminjamanControl());
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}