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
    public partial class BukuControl : UserControl
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private string currentBukuId = "";

        public BukuControl()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            LoadComboBoxData();
            LoadBuku();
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

            // Add columns sesuai dengan struktur tabel buku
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
                HeaderText = "Judul",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colISBN",
                DataPropertyName = "buku_isbn",
                HeaderText = "ISBN",
                Width = 100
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
                Name = "colPenulis",
                DataPropertyName = "penulis_nama",
                HeaderText = "Penulis",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colKategori",
                DataPropertyName = "kategori_nama",
                HeaderText = "Kategori",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPenerbit",
                DataPropertyName = "penerbit_nama",
                HeaderText = "Penerbit",
                Width = 100
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colRak",
                DataPropertyName = "rak_nama",
                HeaderText = "Rak",
                Width = 80
            });
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Load data penulis
                string queryPenulis = "SELECT penulis_id, penulis_nama FROM penulis";
                using (SqlCommand cmd = new SqlCommand(queryPenulis, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboPenulis.Items.Clear();
                        comboPenulis.Items.Add("-- Pilih Penulis --");
                        while (reader.Read())
                        {
                            comboPenulis.Items.Add(new ComboboxItem
                            {
                                Text = reader["penulis_nama"].ToString(),
                                Value = reader["penulis_id"].ToString()
                            });
                        }
                    }
                }

                // Load data kategori
                string queryKategori = "SELECT kategori_id, kategori_nama FROM kategori";
                using (SqlCommand cmd = new SqlCommand(queryKategori, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboKategori.Items.Clear();
                        comboKategori.Items.Add("-- Pilih Kategori --");
                        while (reader.Read())
                        {
                            comboKategori.Items.Add(new ComboboxItem
                            {
                                Text = reader["kategori_nama"].ToString(),
                                Value = reader["kategori_id"].ToString()
                            });
                        }
                    }
                }

                // Load data penerbit
                string queryPenerbit = "SELECT penerbit_id, penerbit_nama FROM penerbit";
                using (SqlCommand cmd = new SqlCommand(queryPenerbit, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboPenerbit.Items.Clear();
                        comboPenerbit.Items.Add("-- Pilih Penerbit --");
                        while (reader.Read())
                        {
                            comboPenerbit.Items.Add(new ComboboxItem
                            {
                                Text = reader["penerbit_nama"].ToString(),
                                Value = reader["penerbit_id"].ToString()
                            });
                        }
                    }
                }

                // Load data rak
                string queryRak = "SELECT rak_id, rak_nama FROM rak";
                using (SqlCommand cmd = new SqlCommand(queryRak, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboRak.Items.Clear();
                        comboRak.Items.Add("-- Pilih Rak --");
                        while (reader.Read())
                        {
                            comboRak.Items.Add(new ComboboxItem
                            {
                                Text = reader["rak_nama"].ToString(),
                                Value = reader["rak_id"].ToString()
                            });
                        }
                    }
                }

                // Set default selection
                comboPenulis.SelectedIndex = 0;
                comboKategori.SelectedIndex = 0;
                comboPenerbit.SelectedIndex = 0;
                comboRak.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading combo box data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private void LoadBuku()
        {
            try
            {
                string query = @"SELECT b.buku_id, b.buku_judul, b.buku_isbn, b.buku_tahun_terbit,
                                p.penulis_nama, k.kategori_nama, pb.penerbit_nama, r.rak_nama
                                FROM buku b
                                LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                                LEFT JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                                LEFT JOIN penerbit pb ON b.buku_penerbit_id = pb.penerbit_id
                                LEFT JOIN rak r ON b.buku_rak_id = r.rak_id";

                adapter = new SqlDataAdapter(query, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading buku: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event untuk ketika cell di klik
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                currentBukuId = row.Cells["colId"].Value?.ToString() ?? "";
                txtJudul.Text = row.Cells["colJudul"].Value?.ToString() ?? "";
                txtISBN.Text = row.Cells["colISBN"].Value?.ToString() ?? "";
                txtThnTerbit.Text = row.Cells["colTahun"].Value?.ToString() ?? "";

                // Set combo boxes based on displayed text
                SetComboBoxSelection(comboPenulis, row.Cells["colPenulis"].Value?.ToString());
                SetComboBoxSelection(comboKategori, row.Cells["colKategori"].Value?.ToString());
                SetComboBoxSelection(comboPenerbit, row.Cells["colPenerbit"].Value?.ToString());
                SetComboBoxSelection(comboRak, row.Cells["colRak"].Value?.ToString());
            }
        }

        private void SetComboBoxSelection(ComboBox comboBox, string displayText)
        {
            if (!string.IsNullOrEmpty(displayText))
            {
                foreach (var item in comboBox.Items)
                {
                    if (item is ComboboxItem comboItem && comboItem.Text == displayText)
                    {
                        comboBox.SelectedItem = item;
                        return;
                    }
                }
            }
            comboBox.SelectedIndex = 0;
        }

        // Event untuk ketika selection berubah
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                if (row.Cells["colId"].Value != null)
                {
                    currentBukuId = row.Cells["colId"].Value?.ToString() ?? "";
                    txtJudul.Text = row.Cells["colJudul"].Value?.ToString() ?? "";
                    txtISBN.Text = row.Cells["colISBN"].Value?.ToString() ?? "";
                    txtThnTerbit.Text = row.Cells["colTahun"].Value?.ToString() ?? "";

                    SetComboBoxSelection(comboPenulis, row.Cells["colPenulis"].Value?.ToString());
                    SetComboBoxSelection(comboKategori, row.Cells["colKategori"].Value?.ToString());
                    SetComboBoxSelection(comboPenerbit, row.Cells["colPenerbit"].Value?.ToString());
                    SetComboBoxSelection(comboRak, row.Cells["colRak"].Value?.ToString());
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                string newId = GenerateBukuId();

                // Validasi tambahan: cek apakah ID sudah ada
                if (IsBukuIdExists(newId))
                {
                    MessageBox.Show($"ID {newId} sudah ada di database. Silakan coba lagi.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string penulisId = GetSelectedId(comboPenulis);
                string kategoriId = GetSelectedId(comboKategori);
                string penerbitId = GetSelectedId(comboPenerbit);
                string rakId = GetSelectedId(comboRak);

                string query = @"INSERT INTO buku (buku_id, buku_penulis_id, buku_kategori_id, buku_penerbit_id, 
                                buku_rak_id, buku_judul, buku_isbn, buku_tahun_terbit) 
                                VALUES (@id, @penulis, @kategori, @penerbit, @rak, @judul, @isbn, @tahun)";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@penulis", penulisId);
                    cmd.Parameters.AddWithValue("@kategori", kategoriId);
                    cmd.Parameters.AddWithValue("@penerbit", penerbitId);
                    cmd.Parameters.AddWithValue("@rak", rakId);
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim());
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text.Trim());
                    cmd.Parameters.AddWithValue("@tahun", txtThnTerbit.Text.Trim());

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    cmd.ExecuteNonQuery();
                }

                ClearInputs();
                LoadBuku();
                MessageBox.Show("Buku berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentBukuId))
            {
                MessageBox.Show("Pilih buku yang akan diedit!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // **TRIGGER CONFIRMATION SEDERHANA**
            DialogResult confirmResult = MessageBox.Show(
                "Apakah anda yakin ingin mengedit data buku ini?",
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
                if (!ValidateInput())
                    return;

                string penulisId = GetSelectedId(comboPenulis);
                string kategoriId = GetSelectedId(comboKategori);
                string penerbitId = GetSelectedId(comboPenerbit);
                string rakId = GetSelectedId(comboRak);

                string query = @"UPDATE buku SET buku_penulis_id = @penulis, buku_kategori_id = @kategori, 
                                buku_penerbit_id = @penerbit, buku_rak_id = @rak, buku_judul = @judul, 
                                buku_isbn = @isbn, buku_tahun_terbit = @tahun 
                                WHERE buku_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@penulis", penulisId);
                    cmd.Parameters.AddWithValue("@kategori", kategoriId);
                    cmd.Parameters.AddWithValue("@penerbit", penerbitId);
                    cmd.Parameters.AddWithValue("@rak", rakId);
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim());
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text.Trim());
                    cmd.Parameters.AddWithValue("@tahun", txtThnTerbit.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", currentBukuId);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ClearInputs();
                        LoadBuku();
                        MessageBox.Show("Buku berhasil diupdate!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrEmpty(currentBukuId))
            {
                MessageBox.Show("Pilih buku yang akan dihapus!\nKlik pada data di tabel.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Hapus buku: {txtJudul.Text}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM buku WHERE buku_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", currentBukuId);

                        if (connection.State != ConnectionState.Open)
                            connection.Open();

                        cmd.ExecuteNonQuery();
                    }

                    ClearInputs();
                    LoadBuku();
                    MessageBox.Show("Buku berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtJudul.Text) ||
                string.IsNullOrWhiteSpace(txtISBN.Text) ||
                string.IsNullOrWhiteSpace(txtThnTerbit.Text) ||
                comboPenulis.SelectedIndex <= 0 ||
                comboKategori.SelectedIndex <= 0 ||
                comboPenerbit.SelectedIndex <= 0 ||
                comboRak.SelectedIndex <= 0)
            {
                MessageBox.Show("Harap isi semua field dan pilih semua opsi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validasi tahun terbit (4 digit angka)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtThnTerbit.Text, @"^\d{4}$"))
            {
                MessageBox.Show("Tahun terbit harus 4 digit angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validasi ISBN (13 digit)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtISBN.Text, @"^\d{13}$"))
            {
                MessageBox.Show("ISBN harus 13 digit angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private string GenerateBukuId()
        {
            try
            {
                string query = "SELECT MAX(buku_id) FROM buku";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return "B001"; // Jika tabel kosong
                    }

                    string lastId = result.ToString();
                    if (string.IsNullOrEmpty(lastId))
                    {
                        return "B001";
                    }

                    // Extract number dari B001, B002, dst
                    string numberPart = lastId.Substring(1); // Ambil bagian setelah 'B'
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        int newNumber = lastNumber + 1;
                        return "B" + newNumber.ToString("D3"); // Format: B001, B002, dst.
                    }
                    else
                    {
                        return "B001"; // Fallback
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "B001"; // Fallback
            }
        }

        // Method tambahan untuk cek duplikasi ID
        private bool IsBukuIdExists(string bukuId)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM buku WHERE buku_id = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", bukuId);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string GetSelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboboxItem selectedItem && comboBox.SelectedIndex > 0)
            {
                return selectedItem.Value;
            }
            return "";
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
                        dv.RowFilter = $"buku_judul LIKE '%{search}%' OR buku_isbn LIKE '%{search}%' OR buku_id LIKE '%{search}%' OR penulis_nama LIKE '%{search}%' OR kategori_nama LIKE '%{search}%' OR penerbit_nama LIKE '%{search}%'";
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
            txtJudul.Clear();
            txtISBN.Clear();
            txtThnTerbit.Clear();
            comboPenulis.SelectedIndex = 0;
            comboKategori.SelectedIndex = 0;
            comboPenerbit.SelectedIndex = 0;
            comboRak.SelectedIndex = 0;
            currentBukuId = "";
        }

        // Event handlers lainnya
        private void txtJudul_TextChanged(object sender, EventArgs e) { }
        private void txtISBN_TextChanged(object sender, EventArgs e) { }
        private void txtThnTerbit_TextChanged(object sender, EventArgs e) { }
        private void comboPenulis_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboKategori_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboPenerbit_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboRak_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }

    // Helper class untuk ComboBox items
    public class ComboboxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}