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
using System.Text.RegularExpressions;

namespace FinalProject__
{
    public partial class PenerbitControlcs : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentPenerbitId = "";

        public PenerbitControlcs()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            LoadPenerbit();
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

            // Add columns sesuai dengan struktur tabel penerbit
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                DataPropertyName = "penerbit_id",
                HeaderText = "ID",
                Width = 80
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colNama",
                DataPropertyName = "penerbit_nama",
                HeaderText = "Nama Penerbit",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAlamat",
                DataPropertyName = "penerbit_alamat",
                HeaderText = "Alamat",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTelepon",
                DataPropertyName = "penerbit_telepon",
                HeaderText = "Telepon",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colEmail",
                DataPropertyName = "penerbit_email",
                HeaderText = "Email",
                Width = 150
            });
        }

        private void LoadPenerbit()
        {
            try
            {
                string query = "SELECT penerbit_id, penerbit_nama, penerbit_alamat, penerbit_telepon, penerbit_email FROM penerbit ORDER BY penerbit_id";
                adapter = new SqlDataAdapter(query, connection);

                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading penerbit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event untuk ketika cell di klik
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Pastikan bukan header
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Ambil data dari row yang diklik
                currentPenerbitId = row.Cells["colId"].Value?.ToString() ?? "";
                txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                txtAlamat.Text = row.Cells["colAlamat"].Value?.ToString() ?? "";
                txtTelepon.Text = row.Cells["colTelepon"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["colEmail"].Value?.ToString() ?? "";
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
                    currentPenerbitId = row.Cells["colId"].Value?.ToString() ?? "";
                    txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                    txtAlamat.Text = row.Cells["colAlamat"].Value?.ToString() ?? "";
                    txtTelepon.Text = row.Cells["colTelepon"].Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["colEmail"].Value?.ToString() ?? "";
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                    string.IsNullOrWhiteSpace(txtAlamat.Text) ||
                    string.IsNullOrWhiteSpace(txtTelepon.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Harap isi semua field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi email
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Format email tidak valid!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi telepon (hanya angka)
                if (!IsValidPhone(txtTelepon.Text))
                {
                    MessageBox.Show("Telepon harus berupa angka (maksimal 13 digit)!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string newId = GeneratePenerbitId();

                string query = "INSERT INTO penerbit (penerbit_id, penerbit_nama, penerbit_alamat, penerbit_telepon, penerbit_email) " +
                              "VALUES (@id, @nama, @alamat, @telepon, @email)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadPenerbit();
                        MessageBox.Show("Penerbit berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string newId = GeneratePenerbitId();
                string query = "INSERT INTO penerbit (penerbit_id, penerbit_nama, penerbit_alamat, penerbit_telepon, penerbit_email) " +
                              "VALUES (@id, @nama, @alamat, @telepon, @email)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadPenerbit();
                        MessageBox.Show("Penerbit berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrEmpty(currentPenerbitId))
            {
                MessageBox.Show("Pilih penerbit yang akan diedit!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // **TRIGGER CONFIRMATION SEDERHANA**
            DialogResult confirmResult = MessageBox.Show(
                "Apakah anda yakin ingin mengedit data penerbit ini?",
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
                    string.IsNullOrWhiteSpace(txtAlamat.Text) ||
                    string.IsNullOrWhiteSpace(txtTelepon.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Harap isi semua field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi email
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Format email tidak valid!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi telepon
                if (!IsValidPhone(txtTelepon.Text))
                {
                    MessageBox.Show("Telepon harus berupa angka (maksimal 13 digit)!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE penerbit SET penerbit_nama = @nama, penerbit_alamat = @alamat, " +
                              "penerbit_telepon = @telepon, penerbit_email = @email " +
                              "WHERE penerbit_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", currentPenerbitId);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadPenerbit();
                        MessageBox.Show("Penerbit berhasil diupdate!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrEmpty(currentPenerbitId))
            {
                MessageBox.Show("Pilih penerbit yang akan dihapus!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Hapus penerbit: {txtNama.Text}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // CEK APAKAH PENERBIT SEDANG DIGUNAKAN DI TABEL BUKU
                    string checkQuery = @"
                        SELECT COUNT(*) as jumlah_buku, 
                               STRING_AGG(b.buku_judul, ', ') WITHIN GROUP (ORDER BY b.buku_judul) as daftar_buku
                        FROM buku b 
                        WHERE b.buku_penerbit_id = @id";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@id", currentPenerbitId);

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
                                        $"TIDAK DAPAT MENGHAPUS PENERBIT!\n\n" +
                                        $"Penerbit \"{txtNama.Text}\" sedang digunakan oleh {jumlahBuku} buku.\n\n" +
                                        $"Buku yang menggunakan penerbit ini:\n{daftarBuku}\n\n" +
                                        $"Silakan edit atau hapus buku-buku tersebut terlebih dahulu sebelum menghapus penerbit.",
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
                    string deleteQuery = "DELETE FROM penerbit WHERE penerbit_id = @id";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", currentPenerbitId);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ClearInputs();
                            LoadPenerbit();
                            MessageBox.Show("Penerbit berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    // Handle SQL specific errors
                    if (sqlEx.Number == 547) // Foreign key constraint violation
                    {
                        MessageBox.Show(
                            $"TIDAK DAPAT MENGHAPUS PENERBIT!\n\n" +
                            $"Penerbit \"{txtNama.Text}\" sedang digunakan oleh satu atau lebih buku dalam sistem.\n\n" +
                            $"Silakan edit atau hapus buku-buku yang menggunakan penerbit ini terlebih dahulu.",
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

        private string GeneratePenerbitId()
        {
            try
            {
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(penerbit_id, 3, 3) AS INT)), 0) + 1 FROM penerbit";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                    return "PB" + nextNumber.ToString("D3"); // Format: PB001, PB002, dst.
                }
            }
            catch (Exception ex)
            {
                // Fallback: cari ID terakhir dan increment
                try
                {
                    string fallbackQuery = "SELECT TOP 1 penerbit_id FROM penerbit ORDER BY penerbit_id DESC";
                    using (SqlCommand cmd = new SqlCommand(fallbackQuery, connection))
                    {
                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string lastId = result.ToString();
                            if (lastId.StartsWith("PB") && int.TryParse(lastId.Substring(2), out int lastNumber))
                            {
                                return "PB" + (lastNumber + 1).ToString("D3");
                            }
                        }
                    }
                }
                catch
                {
                    // Jika semua gagal, return default
                }
                return "PB001";
            }
        }

        // Validasi email sederhana
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Validasi telepon (hanya angka, maksimal 13 digit)
        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^\d{1,13}$");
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
                        dv.RowFilter = $"penerbit_nama LIKE '%{search}%' OR penerbit_alamat LIKE '%{search}%' OR penerbit_email LIKE '%{search}%' OR penerbit_telepon LIKE '%{search}%'";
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
            txtAlamat.Clear();
            txtTelepon.Clear();
            txtEmail.Clear();
            currentPenerbitId = "";
        }

        // Event handlers lainnya
        private void txtNama_TextChanged(object sender, EventArgs e) { }
        private void txtAlamat_TextChanged(object sender, EventArgs e) { }
        private void txtTelepon_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}