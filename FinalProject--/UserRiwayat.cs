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
    public partial class UserRiwayat : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentUserId;

        public UserRiwayat(string userId)
        {
            InitializeComponent();
            currentUserId = userId;
            InitializeDatabase();
            SetupDataGridView();
            LoadPeminjaman();
        }

        public UserRiwayat()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
        }

        public void SetUserId(string userId)
        {
            currentUserId = userId;
            LoadPeminjaman();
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
                Name = "colPeminjamanId",
                DataPropertyName = "peminjaman_id",
                HeaderText = "ID Peminjaman",
                Width = 0,
                Visible = false
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colBukuId",
                DataPropertyName = "buku_id",
                HeaderText = "ID Buku",
                Width = 0,
                Visible = false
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
                Width = 130
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colKategori",
                DataPropertyName = "kategori_nama",
                HeaderText = "Kategori",
                Width = 110
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPenerbit",
                DataPropertyName = "penerbit_nama",
                HeaderText = "Penerbit",
                Width = 130
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTanggalPinjam",
                DataPropertyName = "peminjaman_tanggal_pinjam",
                HeaderText = "Tanggal Pinjam",
                Width = 110,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }  // FIX FORMAT
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTanggalKembali",
                DataPropertyName = "peminjaman_tanggal_kembali",
                HeaderText = "Tanggal Kembali",
                Width = 110,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }  // FIX FORMAT
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDenda",
                DataPropertyName = "denda",
                HeaderText = "Denda",
                Width = 90
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colCatatan",
                DataPropertyName = "peminjaman_catatan",
                HeaderText = "Catatan",
                Width = 160
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colStatus",
                DataPropertyName = "status",
                HeaderText = "Status",
                Width = 100
            });
        }

        private void LoadPeminjaman(string searchTerm = "")
        {
            try
            {
                if (string.IsNullOrEmpty(currentUserId)) return;

                string query = @"SELECT 
                    pm.peminjaman_id,
                    b.buku_id,
                    b.buku_judul,
                    p.penulis_nama,
                    k.kategori_nama,
                    pb.penerbit_nama,
                    pm.peminjaman_tanggal_pinjam,
                    pm.peminjaman_tanggal_kembali,
                    pm.peminjaman_catatan,
                    pm.peminjaman_status_kembali,
                    CASE 
                        WHEN pm.peminjaman_status_kembali = 1 THEN 'Dikembalikan'
                        ELSE 'Belum kembali'
                    END as status,
                    CASE 
                        WHEN pm.peminjaman_status_kembali = 1 THEN 0
                        WHEN pm.peminjaman_tanggal_kembali >= GETDATE() THEN 0
                        ELSE DATEDIFF(day, pm.peminjaman_tanggal_kembali, GETDATE()) * 5000
                    END as denda
                    FROM peminjaman pm
                    INNER JOIN peminjaman_detail pd ON pm.peminjaman_id = pd.peminjaman_detail_peminjaman_id
                    INNER JOIN buku b ON pd.peminjaman_detail_buku_id = b.buku_id
                    LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                    LEFT JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                    LEFT JOIN penerbit pb ON b.buku_penerbit_id = pb.penerbit_id
                    WHERE pm.peminjaman_user_id = @user_id";

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += @" AND (b.buku_judul LIKE @searchTerm 
                              OR p.penulis_nama LIKE @searchTerm 
                              OR pb.penerbit_nama LIKE @searchTerm)";
                }

                query += " ORDER BY pm.peminjaman_tanggal_pinjam DESC";

                adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@user_id", currentUserId);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                }

                dataTable = new DataTable();
                adapter.Fill(dataTable);

                foreach (DataRow row in dataTable.Rows)
                {
                    decimal dendaValue = row["denda"] != DBNull.Value ? Convert.ToDecimal(row["denda"]) : 0;

                    if (dendaValue > 0)
                        row["denda"] = "Rp " + dendaValue.ToString("N0");
                    else
                        row["denda"] = "0";

                    if (row["peminjaman_catatan"] == DBNull.Value || string.IsNullOrEmpty(row["peminjaman_catatan"].ToString()))
                        row["peminjaman_catatan"] = "-";
                }

                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading peminjaman: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Timer searchTimer = new Timer();
            searchTimer.Interval = 500;
            searchTimer.Tick += (s, args) => {
                searchTimer.Stop();
                LoadPeminjaman(txtSearch.Text.Trim());
            };
            searchTimer.Start();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem != null)
            {
                DataRowView rowView = dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (rowView != null)
                {
                    string status = rowView["status"].ToString();
                    string denda = rowView["denda"].ToString();

                    if (status == "Dikembalikan")
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                    else if (denda != "0" && denda != "Rp 0")
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                    else
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        public void RefreshData()
        {
            LoadPeminjaman();
        }

        private void UserRiwayat_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentUserId))
            {
                LoadPeminjaman();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPeminjaman();
            txtSearch.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional
        }
    }
}
