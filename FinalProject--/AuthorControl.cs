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
    public partial class AuthorControl : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentAuthorId = "";

        public AuthorControl()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            LoadAuthors();
            datePenulis.Format = DateTimePickerFormat.Custom;
            datePenulis.CustomFormat = " ";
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

            // Add columns
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                DataPropertyName = "penulis_id",
                HeaderText = "ID",
                Width = 80
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colNama",
                DataPropertyName = "penulis_nama",
                HeaderText = "Nama",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAlamat",
                DataPropertyName = "penulis_alamat",
                HeaderText = "Alamat",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTanggalLahir",
                DataPropertyName = "penulis_tanggal_lahir",
                HeaderText = "Tanggal Lahir",
                Width = 100
            });
        }

        private void LoadAuthors()
        {
            try
            {
                string query = "SELECT penulis_id, penulis_nama, penulis_alamat, penulis_tanggal_lahir FROM penulis";
                adapter = new SqlDataAdapter(query, connection);

                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading authors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // **FIXED: Simple Cell Click Event**
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Pastikan bukan header
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Ambil data dari row yang diklik
                currentAuthorId = row.Cells["colId"].Value?.ToString() ?? "";
                txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                txtAlamat.Text = row.Cells["colAlamat"].Value?.ToString() ?? "";
                string tglLahirString = row.Cells["colTanggalLahir"].Value?.ToString();

                if (row.Cells["colTanggalLahir"].Value != null &&
                    DateTime.TryParse(row.Cells["colTanggalLahir"].Value.ToString(), out DateTime tanggalLahir))
                {
                    datePenulis.Format = DateTimePickerFormat.Long;
                    datePenulis.Value = tanggalLahir.Date;
                }

                // Debug: Tampilkan di console untuk testing
                Console.WriteLine($"Selected: {currentAuthorId} - {txtNama.Text}");
            }
        }

        // **FIXED: Simple Selection Changed Event**
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                if (row.Cells["colId"].Value != null)
                {
                    currentAuthorId = row.Cells["colId"].Value?.ToString() ?? "";
                    txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                    txtAlamat.Text = row.Cells["colAlamat"].Value?.ToString() ?? "";

                    if (row.Cells["colTanggalLahir"].Value != null &&
                        DateTime.TryParse(row.Cells["colTanggalLahir"].Value.ToString(), out DateTime tanggalLahir))
                    {
                        datePenulis.Value = tanggalLahir;
                    }
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) || string.IsNullOrWhiteSpace(txtAlamat.Text))
                {
                    MessageBox.Show("Harap isi Nama dan Alamat!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string newId = GenerateAuthorId();
                string query = "INSERT INTO penulis (penulis_id, penulis_nama, penulis_alamat, penulis_tanggal_lahir) VALUES (@id, @nama, @alamat, @tgl)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@tgl", datePenulis.Value);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    cmd.ExecuteNonQuery();
                }

                ClearInputs();
                LoadAuthors();
                MessageBox.Show("Penulis berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentAuthorId))
            {
                MessageBox.Show("Pilih penulis yang akan diedit!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // **TRIGGER CONFIRMATION SEDERHANA**
            DialogResult confirmResult = MessageBox.Show(
                "Apakah anda yakin ingin mengedit data penulis ini?",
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
                string query = "UPDATE penulis SET penulis_nama = @nama, penulis_alamat = @alamat, penulis_tanggal_lahir = @tgl WHERE penulis_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@tgl", datePenulis.Value);
                    cmd.Parameters.AddWithValue("@id", currentAuthorId);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadAuthors();
                        MessageBox.Show("Penulis berhasil diupdate!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentAuthorId))
            {
                MessageBox.Show("Pilih penulis yang akan dihapus!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Hapus penulis: {txtNama.Text}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // CEK APAKAH PENULIS SEDANG DIGUNAKAN DI TABEL BUKU
                    string checkQuery = @"
                        SELECT COUNT(*) as jumlah_buku, 
                               STRING_AGG(b.buku_judul, ', ') WITHIN GROUP (ORDER BY b.buku_judul) as daftar_buku
                        FROM buku b 
                        WHERE b.buku_penulis_id = @id";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@id", currentAuthorId);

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
                                        $"TIDAK DAPAT MENGHAPUS PENULIS!\n\n" +
                                        $"Penulis \"{txtNama.Text}\" sedang digunakan oleh {jumlahBuku} buku.\n\n" +
                                        $"Buku yang menggunakan penulis ini:\n{daftarBuku}\n\n" +
                                        $"Silakan edit atau hapus buku-buku tersebut terlebih dahulu sebelum menghapus penulis.",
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
                    string deleteQuery = "DELETE FROM penulis WHERE penulis_id = @id";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", currentAuthorId);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ClearInputs();
                            LoadAuthors();
                            MessageBox.Show("Penulis berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    // Handle SQL specific errors
                    if (sqlEx.Number == 547) // Foreign key constraint violation
                    {
                        MessageBox.Show(
                            $"TIDAK DAPAT MENGHAPUS PENULIS!\n\n" +
                            $"Penulis \"{txtNama.Text}\" sedang digunakan oleh satu atau lebih buku dalam sistem.\n\n" +
                            $"Silakan edit atau hapus buku-buku yang menggunakan penulis ini terlebih dahulu.",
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
                    connection.Close();
                }
            }
        }

        private string GenerateAuthorId()
        {
            try
            {
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(penulis_id, 2, 3) AS INT)), 0) + 1 FROM penulis";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                    return "P" + nextNumber.ToString("D3");
                }
            }
            catch (Exception ex)
            {
                // Fallback: cari ID terakhir dan increment
                try
                {
                    string fallbackQuery = "SELECT TOP 1 penulis_id FROM penulis ORDER BY penulis_id DESC";
                    using (SqlCommand cmd = new SqlCommand(fallbackQuery, connection))
                    {
                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string lastId = result.ToString();
                            if (lastId.StartsWith("P") && int.TryParse(lastId.Substring(1), out int lastNumber))
                            {
                                return "P" + (lastNumber + 1).ToString("D3");
                            }
                        }
                    }
                }
                catch
                {
                    // Jika semua gagal, return default
                }
                return "P001";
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
                        dv.RowFilter = $"penulis_nama LIKE '%{search}%' OR penulis_alamat LIKE '%{search}%'";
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
            datePenulis.Value = DateTime.Now;
            datePenulis.Format = DateTimePickerFormat.Custom;
            datePenulis.CustomFormat = " ";
            currentAuthorId = "";
        }

        // Other events tetap ada tapi kosong
        private void AuthorControl_Load(object sender, EventArgs e) { }
        private void txtNama_TextChanged(object sender, EventArgs e) { }
        private void txtAlamat_TextChanged(object sender, EventArgs e) { }
        private void datePenulis_ValueChanged(object sender, EventArgs e)
        {
            // Format tanggal ketika dipilih
            if (datePenulis.Format == DateTimePickerFormat.Custom && datePenulis.CustomFormat == " ")
            {
                datePenulis.Format = DateTimePickerFormat.Long;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}