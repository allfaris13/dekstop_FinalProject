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
    public partial class RakControl : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentRakId = "";

        public RakControl()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            LoadRak();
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

            // Clear existing columns
            dataGridView1.Columns.Clear();

            // Add columns sesuai dengan struktur tabel rak
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                DataPropertyName = "rak_id",
                HeaderText = "ID",
                Width = 80
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colNama",
                DataPropertyName = "rak_nama",
                HeaderText = "Nama Rak",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colLokasi",
                DataPropertyName = "rak_lokasi",
                HeaderText = "Lokasi",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colKapasitas",
                DataPropertyName = "rak_kapasitas",
                HeaderText = "Kapasitas",
                Width = 80
            });
        }

        private void LoadRak()
        {
            try
            {
                string query = "SELECT rak_id, rak_nama, rak_lokasi, rak_kapasitas FROM rak ORDER BY rak_id";
                adapter = new SqlDataAdapter(query, connection);

                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rak: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event untuk ketika cell di klik
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Pastikan bukan header
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Ambil data dari row yang diklik
                currentRakId = row.Cells["colId"].Value?.ToString() ?? "";
                txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                txtLokasii.Text = row.Cells["colLokasi"].Value?.ToString() ?? "";
                txtKapasitas.Text = row.Cells["colKapasitas"].Value?.ToString() ?? "";
            }
        }

        // Event untuk ketika selection berubah
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                if (row.Cells["colId"].Value != null)
                {
                    currentRakId = row.Cells["colId"].Value?.ToString() ?? "";
                    txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                    txtLokasii.Text = row.Cells["colLokasi"].Value?.ToString() ?? "";
                    txtKapasitas.Text = row.Cells["colKapasitas"].Value?.ToString() ?? "";
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                    string.IsNullOrWhiteSpace(txtLokasii.Text) ||
                    string.IsNullOrWhiteSpace(txtKapasitas.Text))
                {
                    MessageBox.Show("Harap isi semua field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi kapasitas (harus angka positif)
                if (!IsValidKapasitas(txtKapasitas.Text))
                {
                    MessageBox.Show("Kapasitas harus berupa angka positif!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string newId = GenerateRakId();

                string query = "INSERT INTO rak (rak_id, rak_nama, rak_lokasi, rak_kapasitas) " +
                              "VALUES (@id, @nama, @lokasi, @kapasitas)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@lokasi", txtLokasii.Text.Trim());
                    cmd.Parameters.AddWithValue("@kapasitas", Convert.ToInt32(txtKapasitas.Text.Trim()));

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadRak();
                        MessageBox.Show("Rak berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627) // Primary key violation
                {
                    // Coba generate ID baru dan insert ulang
                    RetryInsertWithNewId();
                }
                else
                {
                    MessageBox.Show($"Database Error: {sqlEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void RetryInsertWithNewId()
        {
            try
            {
                string newId = GenerateRakId();
                string query = "INSERT INTO rak (rak_id, rak_nama, rak_lokasi, rak_kapasitas) " +
                              "VALUES (@id, @nama, @lokasi, @kapasitas)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@lokasi", txtLokasii.Text.Trim());
                    cmd.Parameters.AddWithValue("@kapasitas", Convert.ToInt32(txtKapasitas.Text.Trim()));

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadRak();
                        MessageBox.Show("Rak berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrying insert: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentRakId))
            {
                MessageBox.Show("Pilih rak yang akan diedit!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // **TRIGGER CONFIRMATION SEDERHANA**
            DialogResult confirmResult = MessageBox.Show(
                "Apakah anda yakin ingin mengedit data rak ini?",
                "Konfirmasi Edit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Jika user memilih No, batalkan proses edit
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                    string.IsNullOrWhiteSpace(txtLokasii.Text) ||
                    string.IsNullOrWhiteSpace(txtKapasitas.Text))
                {
                    MessageBox.Show("Harap isi semua field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi kapasitas (harus angka positif)
                if (!IsValidKapasitas(txtKapasitas.Text))
                {
                    MessageBox.Show("Kapasitas harus berupa angka positif!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE rak SET rak_nama = @nama, rak_lokasi = @lokasi, " +
                              "rak_kapasitas = @kapasitas " +
                              "WHERE rak_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@lokasi", txtLokasii.Text.Trim());
                    cmd.Parameters.AddWithValue("@kapasitas", Convert.ToInt32(txtKapasitas.Text.Trim()));
                    cmd.Parameters.AddWithValue("@id", currentRakId);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadRak();
                        MessageBox.Show("Rak berhasil diupdate!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan atau tidak ada perubahan!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentRakId))
            {
                MessageBox.Show("Pilih rak yang akan dihapus!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Hapus rak: {txtNama.Text}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // CEK APAKAH RAK SEDANG DIGUNAKAN DI TABEL BUKU
                    string checkQuery = @"
                        SELECT COUNT(*) as jumlah_buku, 
                               STRING_AGG(b.buku_judul, ', ') WITHIN GROUP (ORDER BY b.buku_judul) as daftar_buku
                        FROM buku b 
                        WHERE b.buku_rak_id = @id";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@id", currentRakId);

                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        using (SqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int jumlahBuku = reader.GetInt32(0);

                                if (jumlahBuku > 0)
                                {
                                    string daftarBuku = reader.IsDBNull(1) ? "beberapa buku" : reader.GetString(1);

                                    // Potong daftar buku jika terlalu panjang
                                    if (daftarBuku.Length > 100)
                                    {
                                        daftarBuku = daftarBuku.Substring(0, 100) + "...";
                                    }

                                    MessageBox.Show(
                                        $"TIDAK DAPAT MENGHAPUS RAK!\n\n" +
                                        $"Rak \"{txtNama.Text}\" sedang digunakan oleh {jumlahBuku} buku.\n\n" +
                                        $"Buku yang menggunakan rak ini:\n{daftarBuku}\n\n" +
                                        $"Silakan edit atau hapus buku-buku tersebut terlebih dahulu sebelum menghapus rak.",
                                        "Tidak Dapat Dihapus",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error
                                    );
                                    return;
                                }
                            }
                        }
                    }

                    // JIKA TIDAK ADA BUKU YANG MENGGUNAKAN, LANJUTKAN PENGHAPUSAN
                    string deleteQuery = "DELETE FROM rak WHERE rak_id = @id";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", currentRakId);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ClearInputs();
                            LoadRak();
                            MessageBox.Show("Rak berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    // Handle SQL specific errors
                    if (sqlEx.Number == 547) // Foreign key constraint violation
                    {
                        MessageBox.Show(
                            $"TIDAK DAPAT MENGHAPUS RAK!\n\n" +
                            $"Rak \"{txtNama.Text}\" sedang digunakan oleh satu atau lebih buku dalam sistem.\n\n" +
                            $"Silakan edit atau hapus buku-buku yang menggunakan rak ini terlebih dahulu.",
                            "Constraint Violation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                    else
                    {
                        MessageBox.Show($"Database Error: {sqlEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                        connection.Close();
                }
            }
        }

        private string GenerateRakId()
        {
            try
            {
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(rak_id, 2, 3) AS INT)), 0) + 1 FROM rak";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                    return "R" + nextNumber.ToString("D3"); // Format: R001, R002, dst.
                }
            }
            catch (Exception ex)
            {
                // Fallback: cari ID terakhir dan increment
                try
                {
                    string fallbackQuery = "SELECT TOP 1 rak_id FROM rak ORDER BY rak_id DESC";
                    using (SqlCommand cmd = new SqlCommand(fallbackQuery, connection))
                    {
                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string lastId = result.ToString();
                            if (lastId.StartsWith("R") && int.TryParse(lastId.Substring(1), out int lastNumber))
                            {
                                return "R" + (lastNumber + 1).ToString("D3");
                            }
                        }
                    }
                }
                catch
                {
                    // Jika semua gagal, return default
                }
                return "R001";
            }
        }

        // Validasi kapasitas (harus angka positif)
        private bool IsValidKapasitas(string kapasitas)
        {
            if (int.TryParse(kapasitas, out int result))
            {
                return result > 0;
            }
            return false;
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
                        dv.RowFilter = $"rak_nama LIKE '%{search}%' OR rak_lokasi LIKE '%{search}%' OR rak_id LIKE '%{search}%'";
                    }
                    else
                    {
                        dataTable.DefaultView.RowFilter = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtNama.Clear();
            txtLokasii.Clear();
            txtKapasitas.Clear();
            currentRakId = "";
        }

        // Event handlers lainnya
        private void txtNama_TextChanged(object sender, EventArgs e) { }
        private void txtKapasitas_TextChanged(object sender, EventArgs e) { }
        private void txtLokasii_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}