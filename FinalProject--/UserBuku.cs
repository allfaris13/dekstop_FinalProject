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
    public partial class UserBuku : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentUserId;

        public UserBuku(string userId)
        {
            InitializeComponent();
            currentUserId = userId;
            Console.WriteLine($"UserBuku Constructor - User ID: {currentUserId}");
            InitializeDatabase();
            SetupDataGridView();
            LoadBuku();
        }

        public UserBuku()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            LoadBuku();
        }

        public void SetUserId(string userId)
        {
            currentUserId = userId;
            Console.WriteLine($"SetUserId Method - User ID: {currentUserId}");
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

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;

            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                DataPropertyName = "buku_id",
                HeaderText = "ID",
                Width = 80
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colJudul",
                DataPropertyName = "buku_judul",
                HeaderText = "Judul Buku",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPenulis",
                DataPropertyName = "penulis_nama",
                HeaderText = "Penulis",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPenerbit",
                DataPropertyName = "penerbit_nama",
                HeaderText = "Penerbit",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTahun",
                DataPropertyName = "buku_tahun_terbit",
                HeaderText = "Tahun",
                Width = 60
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colISBN",
                DataPropertyName = "buku_isbn",
                HeaderText = "ISBN",
                Width = 100
            });

            // KOLOM STATUS DIHAPUS
            // Semua buku ditampilkan tanpa status ketersediaan
        }

        private void LoadBuku()
        {
            try
            {
                // QUERY DIHAPUS LOGIC STATUS KETERSEDIAAN
                string query = @"SELECT 
                    b.buku_id, 
                    b.buku_judul, 
                    p.penulis_nama,
                    pb.penerbit_nama,
                    b.buku_tahun_terbit,
                    b.buku_isbn
                    FROM buku b
                    LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                    LEFT JOIN penerbit pb ON b.buku_penerbit_id = pb.penerbit_id
                    ORDER BY b.buku_judul";

                adapter = new SqlDataAdapter(query, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;

                // HAPUS APPLY STATUS COLOR
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading buku: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // HAPUS METHOD ApplyStatusColor()
        // Tidak diperlukan lagi karena tidak ada kolom status

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataTable != null)
                {
                    string search = txtSearch.Text.Trim();
                    if (!string.IsNullOrEmpty(search))
                    {
                        DataView dv = dataTable.DefaultView;
                        dv.RowFilter = $"buku_judul LIKE '%{search}%' OR " +
                                      $"penulis_nama LIKE '%{search}%' OR " +
                                      $"penerbit_nama LIKE '%{search}%' OR " +
                                      $"buku_id LIKE '%{search}%' OR " +
                                      $"buku_isbn LIKE '%{search}%'";
                    }
                    else
                    {
                        dataTable.DefaultView.RowFilter = "";
                    }
                }
            }
            catch (Exception)
            {
                // Ignore search error
            }
        }

        // HAPUS dataGridView1_DataBindingComplete
        // Tidak diperlukan karena tidak ada status color

        // HAPUS dataGridView1_CellFormatting
        // Tidak diperlukan karena tidak ada status color

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional - tidak ada action untuk pinjam buku di sini
        }

        public void RefreshData()
        {
            LoadBuku();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
            MessageBox.Show("Data buku telah diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event untuk menampilkan detail buku saat baris dipilih (OPTIONAL)
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                // Anda bisa menampilkan detail buku di label atau textbox jika diperlukan
                // Contoh:
                // lblDetailJudul.Text = row.Cells["colJudul"].Value?.ToString() ?? "-";
                // lblDetailPenulis.Text = row.Cells["colPenulis"].Value?.ToString() ?? "-";
                // lblDetailPenerbit.Text = row.Cells["colPenerbit"].Value?.ToString() ?? "-";
            }
        }

        // Event ketika user control dimuat
        private void UserBuku_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentUserId))
            {
                LoadBuku();
            }
        }

        // Event untuk menampilkan semua data (reset filter)
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadBuku();
        }
    }
}