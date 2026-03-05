using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FinalProject__
{
    public partial class DashboardControl : UserControl
    {
        private SqlConnection connection;

        public DashboardControl()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadDashboardData();
        }

        private void InitializeDatabase()
        {
            try
            {
                string connectionString = "Data Source=DESKTOP-QL262L3\\SQLEXPRESS;Initial Catalog=alfianperpus;Integrated Security=True";
                connection = new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                // Get jumlah penulis
                string queryPenulis = "SELECT COUNT(*) FROM penulis";
                using (SqlCommand cmd = new SqlCommand(queryPenulis, connection))
                {
                    int jumlahPenulis = Convert.ToInt32(cmd.ExecuteScalar());
                    labelPenulis.Text = jumlahPenulis.ToString();
                }

                // Get jumlah penerbit
                string queryPenerbit = "SELECT COUNT(*) FROM penerbit";
                using (SqlCommand cmd = new SqlCommand(queryPenerbit, connection))
                {
                    int jumlahPenerbit = Convert.ToInt32(cmd.ExecuteScalar());
                    labelPenerbit.Text = jumlahPenerbit.ToString();
                }

                // Get jumlah rak
                string queryRak = "SELECT COUNT(*) FROM rak";
                using (SqlCommand cmd = new SqlCommand(queryRak, connection))
                {
                    int jumlahRak = Convert.ToInt32(cmd.ExecuteScalar());
                    labelRak.Text = jumlahRak.ToString();
                }

                // Get jumlah kategori
                string queryKategori = "SELECT COUNT(*) FROM kategori";
                using (SqlCommand cmd = new SqlCommand(queryKategori, connection))
                {
                    int jumlahKategori = Convert.ToInt32(cmd.ExecuteScalar());
                    labelKategori.Text = jumlahKategori.ToString();
                }

                // Get jumlah buku
                string queryBuku = "SELECT COUNT(*) FROM buku";
                using (SqlCommand cmd = new SqlCommand(queryBuku, connection))
                {
                    int jumlahBuku = Convert.ToInt32(cmd.ExecuteScalar());
                    labelBuku.Text = jumlahBuku.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        // Method untuk refresh data
        public void RefreshData()
        {
            LoadDashboardData();
        }

        // Event handlers untuk labels
        private void label1_Click(object sender, EventArgs e)
        {
            // Title label click handler
        }

        private void labelPenulis_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Penulis: {labelPenulis.Text}", "Info Penulis", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelPenerbit_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Penerbit: {labelPenerbit.Text}", "Info Penerbit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelRak_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Rak: {labelRak.Text}", "Info Rak", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelKategori_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Kategori: {labelKategori.Text}", "Info Kategori", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelBuku_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Buku: {labelBuku.Text}", "Info Buku", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event ketika control di-load
        private void DashboardControl_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
    }
}