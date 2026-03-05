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
    public partial class PeminjamanControl : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        public PeminjamanControl()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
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

            // Add columns sesuai permintaan
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPeminjamanId",
                DataPropertyName = "peminjaman_id",
                HeaderText = "ID Peminjaman",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colUserId",
                DataPropertyName = "peminjaman_user_id",
                HeaderText = "ID User",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colJudulBuku",
                DataPropertyName = "judul_buku",
                HeaderText = "Judul Buku",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTanggalPinjam",
                DataPropertyName = "peminjaman_tanggal_pinjam",
                HeaderText = "Tanggal Pinjam",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTanggalKembali",
                DataPropertyName = "tanggal_kembali_display",
                HeaderText = "Tanggal Kembali",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colCatatan",
                DataPropertyName = "catatan",
                HeaderText = "Catatan",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDenda",
                DataPropertyName = "denda",
                HeaderText = "Denda",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colStatus",
                DataPropertyName = "status_peminjaman",
                HeaderText = "Status",
                Width = 100
            });
        }

        private void LoadPeminjaman()
        {
            try
            {
                string query = @"SELECT 
                    pm.peminjaman_id,
                    pm.peminjaman_user_id,
                    STUFF((
                        SELECT ', ' + b.buku_judul
                        FROM peminjaman_detail pd
                        INNER JOIN buku b ON pd.peminjaman_detail_buku_id = b.buku_id
                        WHERE pd.peminjaman_detail_peminjaman_id = pm.peminjaman_id
                        FOR XML PATH('')
                    ), 1, 2, '') as judul_buku,
                    CONVERT(varchar, pm.peminjaman_tanggal_pinjam, 105) as peminjaman_tanggal_pinjam,
                    CASE 
                        WHEN pm.peminjaman_status_kembali = 1 THEN CONVERT(varchar, pm.peminjaman_tanggal_kembali, 105)
                        ELSE '-'
                    END as tanggal_kembali_display,
                    ISNULL(pm.peminjaman_catatan, '-') as catatan,
                    ISNULL('Rp ' + CONVERT(varchar, pm.peminjaman_denda), 'Rp 0') as denda,
                    CASE 
                        WHEN pm.peminjaman_status_kembali = 1 THEN 'Sudah Kembali'
                        WHEN pm.peminjaman_status_kembali = 0 THEN 'Masih Dipinjam'
                        ELSE 'Belum Kembali'
                    END as status_peminjaman
                    FROM peminjaman pm
                    ORDER BY pm.peminjaman_tanggal_pinjam DESC";

                adapter = new SqlDataAdapter(query, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;

                // Apply styling untuk status
                ApplyStatusStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading peminjaman: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyStatusStyling()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["colStatus"].Value != null)
                {
                    string status = row.Cells["colStatus"].Value.ToString();

                    if (status == "Sudah Kembali")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightGreen;
                        row.Cells["colStatus"].Style.ForeColor = Color.DarkGreen;
                    }
                    else if (status == "Masih Dipinjam")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightCoral;
                        row.Cells["colStatus"].Style.ForeColor = Color.DarkRed;
                    }
                    else
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightYellow;
                        row.Cells["colStatus"].Style.ForeColor = Color.DarkOrange;
                    }
                }
            }
        }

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
                        dv.RowFilter = $"peminjaman_id LIKE '%{search}%' OR " +
                                      $"peminjaman_user_id LIKE '%{search}%' OR " +
                                      $"judul_buku LIKE '%{search}%' OR " +
                                      $"status_peminjaman LIKE '%{search}%'";
                    }
                    else
                    {
                        dataTable.DefaultView.RowFilter = "";
                    }
                }
            }
            catch (Exception ex)
            {
                // Ignore search error
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional - untuk detail klik nanti
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyStatusStyling();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPeminjaman();
            MessageBox.Show("Data peminjaman telah diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void richCatatan_TextChanged(object sender, EventArgs e)
        {
            // Untuk catatan nanti
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Untuk aksi simpan nanti
            MessageBox.Show("Fitur ini akan dikembangkan untuk pengembalian buku dan denda.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event ketika row dipilih (bisa dikembangkan nanti)
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string peminjamanId = selectedRow.Cells["colPeminjamanId"].Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(peminjamanId))
                {
                    // Tampilkan detail di richTextBox jika ada
                    string catatan = selectedRow.Cells["colCatatan"].Value?.ToString() ?? "-";
                    richCatatan.Text = catatan;
                }
            }
        }
    }
}