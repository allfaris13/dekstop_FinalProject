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
    public partial class UserPeminjaman : UserControl
    {
        private SqlConnection connection;
        private DataTable selectedBooks;
        private string currentUserId;
        private bool isEditMode = false;
        private string editingBookId = "";
        private DataTable availableBooksData; // Menyimpan data buku tersedia

        public UserPeminjaman(string userId)
        {
            InitializeComponent();
            currentUserId = userId;
            InitializeDatabase();
            SetupDataGridView();
            InitializeSelectedBooks();
            ClearBookDetails();
            LoadAvailableBooks();
        }

        public UserPeminjaman()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDataGridView();
            InitializeSelectedBooks();
            ClearBookDetails();
            LoadAvailableBooks();
        }

        public void SetUserId(string userId)
        {
            currentUserId = userId;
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

        private void InitializeSelectedBooks()
        {
            selectedBooks = new DataTable();
            selectedBooks.Columns.Add("buku_id", typeof(string));
            selectedBooks.Columns.Add("buku_judul", typeof(string));
            selectedBooks.Columns.Add("penulis_nama", typeof(string));
            selectedBooks.Columns.Add("penerbit_nama", typeof(string));
        }

        private void ClearBookDetails()
        {
            label5.Text = "-";
            label6.Text = "-";
            label7.Text = "-";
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
                Name = "colBukuId",
                DataPropertyName = "buku_id",
                HeaderText = "ID Buku",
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
        }

        private void LoadAvailableBooks()
        {
            try
            {
                string query = @"SELECT 
                    b.buku_id,
                    b.buku_judul,
                    p.penulis_nama,
                    pb.penerbit_nama
                    FROM buku b
                    LEFT JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                    LEFT JOIN penerbit pb ON b.buku_penerbit_id = pb.penerbit_id
                    WHERE b.buku_id NOT IN (
                        SELECT DISTINCT pd.peminjaman_detail_buku_id 
                        FROM peminjaman_detail pd
                        INNER JOIN peminjaman pm ON pd.peminjaman_detail_peminjaman_id = pm.peminjaman_id
                        WHERE pm.peminjaman_status_kembali IS NULL OR pm.peminjaman_status_kembali = 0
                    )
                    ORDER BY b.buku_judul";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Simpan data buku tersedia untuk referensi
                availableBooksData = dt.Copy();

                Console.WriteLine($"Jumlah buku tersedia: {dt.Rows.Count}");

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada buku yang tersedia untuk dipinjam!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Buat DataTable untuk combo box
                DataTable comboDt = CreateComboBoxDataTable(dt);

                comboBox1.DataSource = comboDt;
                comboBox1.DisplayMember = "Display";
                comboBox1.ValueMember = "Value";
                comboBox1.SelectedIndex = 0;
                ClearBookDetails();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error details: {ex.ToString()}");
            }
        }

        // Method baru: Membuat DataTable untuk ComboBox
        private DataTable CreateComboBoxDataTable(DataTable sourceData = null)
        {
            DataTable comboDt = new DataTable();
            comboDt.Columns.Add("Display", typeof(string));
            comboDt.Columns.Add("Value", typeof(string));
            comboDt.Columns.Add("buku_judul", typeof(string));
            comboDt.Columns.Add("penulis_nama", typeof(string));
            comboDt.Columns.Add("penerbit_nama", typeof(string));

            // Tambahkan item kosong di awal
            DataRow emptyRow = comboDt.NewRow();
            emptyRow["Display"] = "-- Pilih Buku --";
            emptyRow["Value"] = "";
            emptyRow["buku_judul"] = "";
            emptyRow["penulis_nama"] = "";
            emptyRow["penerbit_nama"] = "";
            comboDt.Rows.InsertAt(emptyRow, 0);

            // Jika ada source data, tambahkan buku-buku
            if (sourceData != null)
            {
                foreach (DataRow row in sourceData.Rows)
                {
                    DataRow newRow = comboDt.NewRow();
                    newRow["Display"] = $"{row["buku_id"]} - {row["buku_judul"]}";
                    newRow["Value"] = row["buku_id"];
                    newRow["buku_judul"] = row["buku_judul"];
                    newRow["penulis_nama"] = row["penulis_nama"];
                    newRow["penerbit_nama"] = row["penerbit_nama"];
                    comboDt.Rows.Add(newRow);
                }
            }

            return comboDt;
        }

        // Method baru: Memperbarui ComboBox dengan buku yang dipilih di DataGridView
        private void UpdateComboBoxWithSelectedBook(string bukuId, string judulBuku, string penulis, string penerbit)
        {
            // Cek apakah buku sudah ada di ComboBox
            bool foundInComboBox = false;

            for (int i = 0; i < comboBox1.Items.Count; i++)
            {
                DataRowView item = (DataRowView)comboBox1.Items[i];
                if (item["Value"].ToString() == bukuId)
                {
                    comboBox1.SelectedIndex = i;
                    foundInComboBox = true;
                    break;
                }
            }

            // Jika tidak ditemukan, tambahkan ke ComboBox
            if (!foundInComboBox)
            {
                // Ambil DataTable dari ComboBox
                DataTable comboDt = (DataTable)comboBox1.DataSource;

                // Tambahkan buku yang dipilih ke ComboBox
                DataRow newRow = comboDt.NewRow();
                newRow["Display"] = $"{bukuId} - {judulBuku}";
                newRow["Value"] = bukuId;
                newRow["buku_judul"] = judulBuku;
                newRow["penulis_nama"] = penulis;
                newRow["penerbit_nama"] = penerbit;
                comboDt.Rows.Add(newRow);

                // Set ComboBox ke buku yang baru ditambahkan
                comboBox1.DataSource = comboDt;
                comboBox1.DisplayMember = "Display";
                comboBox1.ValueMember = "Value";

                // Cari index buku yang baru ditambahkan
                for (int i = 0; i < comboBox1.Items.Count; i++)
                {
                    DataRowView item = (DataRowView)comboBox1.Items[i];
                    if (item["Value"].ToString() == bukuId)
                    {
                        comboBox1.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void UpdateBookDetails()
        {
            if (comboBox1.SelectedItem != null && comboBox1.SelectedIndex > 0)
            {
                DataRowView selectedRow = (DataRowView)comboBox1.SelectedItem;
                label5.Text = selectedRow["buku_judul"].ToString();
                label6.Text = selectedRow["penulis_nama"].ToString();
                label7.Text = selectedRow["penerbit_nama"].ToString();
            }
            else
            {
                ClearBookDetails();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBookDetails();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox1.SelectedIndex == 0)
            {
                MessageBox.Show("Pilih buku terlebih dahulu!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView selectedRow = (DataRowView)comboBox1.SelectedItem;
            string bukuId = selectedRow["Value"].ToString();
            string judulBuku = selectedRow["buku_judul"].ToString();

            bool alreadyExists = selectedBooks.AsEnumerable()
                .Any(row => row["buku_id"].ToString() == bukuId);

            if (alreadyExists)
            {
                MessageBox.Show($"Buku '{judulBuku}' sudah ditambahkan ke daftar!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                DataRow[] rowsToEdit = selectedBooks.Select($"buku_id = '{editingBookId}'");
                if (rowsToEdit.Length > 0)
                {
                    DataRow rowToEdit = rowsToEdit[0];
                    rowToEdit["buku_id"] = bukuId;
                    rowToEdit["buku_judul"] = selectedRow["buku_judul"];
                    rowToEdit["penulis_nama"] = selectedRow["penulis_nama"];
                    rowToEdit["penerbit_nama"] = selectedRow["penerbit_nama"];

                    MessageBox.Show($"Buku berhasil diubah menjadi '{judulBuku}'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ExitEditMode();
            }
            else
            {
                DataRow newRow = selectedBooks.NewRow();
                newRow["buku_id"] = bukuId;
                newRow["buku_judul"] = selectedRow["buku_judul"];
                newRow["penulis_nama"] = selectedRow["penulis_nama"];
                newRow["penerbit_nama"] = selectedRow["penerbit_nama"];
                selectedBooks.Rows.Add(newRow);

                MessageBox.Show($"Buku '{judulBuku}' berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            dataGridView1.DataSource = selectedBooks;
            comboBox1.SelectedIndex = 0;
            ClearBookDetails();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih buku yang ingin diedit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            if (selectedRow.Cells["colBukuId"].Value == null || selectedRow.Cells["colJudul"].Value == null)
            {
                MessageBox.Show("Data buku tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string bukuId = selectedRow.Cells["colBukuId"].Value.ToString();
            string judulBuku = selectedRow.Cells["colJudul"].Value.ToString();
            string penulis = selectedRow.Cells["colPenulis"].Value?.ToString() ?? "";
            string penerbit = selectedRow.Cells["colPenerbit"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(bukuId) || string.IsNullOrEmpty(judulBuku))
            {
                MessageBox.Show("Data buku tidak lengkap!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirmResult = MessageBox.Show($"Apakah Anda yakin ingin mengedit buku:\n{judulBuku}?",
                "Konfirmasi Edit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                // Perbarui ComboBox dengan buku yang dipilih
                UpdateComboBoxWithSelectedBook(bukuId, judulBuku, penulis, penerbit);

                // Masuk ke mode edit
                EnterEditMode(bukuId, judulBuku);
            }
        }

        private void EnterEditMode(string bukuId, string judulBuku)
        {
            isEditMode = true;
            editingBookId = bukuId;
            btnTambah.Text = "Update";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["colBukuId"].Value != null && row.Cells["colBukuId"].Value.ToString() == bukuId)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }

            MessageBox.Show($"Sedang mengedit buku: {judulBuku}\nPilih buku baru dan klik Update untuk menyimpan perubahan.", "Mode Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExitEditMode()
        {
            isEditMode = false;
            editingBookId = "";
            btnTambah.Text = "Tambah";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih buku yang ingin dihapus!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                ExitEditMode();
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            if (selectedRow.Cells["colBukuId"].Value == null || selectedRow.Cells["colJudul"].Value == null)
            {
                MessageBox.Show("Data buku tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string bukuId = selectedRow.Cells["colBukuId"].Value.ToString();
            string judulBuku = selectedRow.Cells["colJudul"].Value.ToString();

            var confirmResult = MessageBox.Show($"Apakah Anda yakin ingin menghapus buku:\n{judulBuku}?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                DataRow[] rowsToDelete = selectedBooks.Select($"buku_id = '{bukuId}'");
                foreach (DataRow row in rowsToDelete)
                {
                    selectedBooks.Rows.Remove(row);
                }

                dataGridView1.DataSource = selectedBooks;

                MessageBox.Show($"Buku '{judulBuku}' berhasil dihapus dari daftar!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                comboBox1.SelectedIndex = 0;
                ClearBookDetails();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Update detail di label
                label5.Text = row.Cells["colJudul"].Value?.ToString() ?? "-";
                label6.Text = row.Cells["colPenulis"].Value?.ToString() ?? "-";
                label7.Text = row.Cells["colPenerbit"].Value?.ToString() ?? "-";

                // Dapatkan data buku untuk update ComboBox
                string bukuId = row.Cells["colBukuId"].Value?.ToString() ?? "";
                string judulBuku = row.Cells["colJudul"].Value?.ToString() ?? "";
                string penulis = row.Cells["colPenulis"].Value?.ToString() ?? "";
                string penerbit = row.Cells["colPenerbit"].Value?.ToString() ?? "";

                // Update ComboBox dengan buku yang dipilih
                if (!string.IsNullOrEmpty(bukuId) && !string.IsNullOrEmpty(judulBuku))
                {
                    UpdateComboBoxWithSelectedBook(bukuId, judulBuku, penulis, penerbit);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                // Update detail di label
                label5.Text = row.Cells["colJudul"].Value?.ToString() ?? "-";
                label6.Text = row.Cells["colPenulis"].Value?.ToString() ?? "-";
                label7.Text = row.Cells["colPenerbit"].Value?.ToString() ?? "-";

                // Dapatkan data buku untuk update ComboBox
                string bukuId = row.Cells["colBukuId"].Value?.ToString() ?? "";
                string judulBuku = row.Cells["colJudul"].Value?.ToString() ?? "";
                string penulis = row.Cells["colPenulis"].Value?.ToString() ?? "";
                string penerbit = row.Cells["colPenerbit"].Value?.ToString() ?? "";

                // Update ComboBox dengan buku yang dipilih
                if (!string.IsNullOrEmpty(bukuId) && !string.IsNullOrEmpty(judulBuku))
                {
                    UpdateComboBoxWithSelectedBook(bukuId, judulBuku, penulis, penerbit);
                }
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (selectedBooks.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada buku yang dipilih!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(currentUserId))
            {
                MessageBox.Show("User ID tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isEditMode)
            {
                ExitEditMode();
            }

            if (!ShowConfirmationDialog())
            {
                return;
            }

            ProcessPeminjaman();
        }

        private bool ShowConfirmationDialog()
        {
            string daftarBuku = "";
            foreach (DataRow row in selectedBooks.Rows)
            {
                daftarBuku += $"- {row["buku_judul"]} ({row["penulis_nama"]})\n";
            }

            string message = $"Apakah Anda yakin ingin meminjam buku-buku berikut?\n\n" +
                           $"Jumlah buku: {selectedBooks.Rows.Count}\n\n" +
                           $"Daftar buku:\n{daftarBuku}\n" +
                           $"Tanggal kembali: {DateTime.Now.AddDays(7):dd/MM/yyyy}";

            DialogResult result = MessageBox.Show(message,
                "Konfirmasi Peminjaman",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return result == DialogResult.Yes;
        }

        private void ProcessPeminjaman()
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Generate peminjaman_id yang AMAN
                        string peminjamanId = GeneratePeminjamanId(transaction);

                        // 2. Insert ke tabel peminjaman
                        string insertPeminjaman = @"INSERT INTO peminjaman 
                            (peminjaman_id, peminjaman_user_id, peminjaman_tanggal_pinjam, peminjaman_tanggal_kembali, peminjaman_status_kembali)
                            VALUES (@peminjaman_id, @user_id, @tanggal_pinjam, @tanggal_kembali, 0)";

                        using (SqlCommand cmd = new SqlCommand(insertPeminjaman, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@peminjaman_id", peminjamanId);
                            cmd.Parameters.AddWithValue("@user_id", currentUserId);
                            cmd.Parameters.AddWithValue("@tanggal_pinjam", DateTime.Now);
                            cmd.Parameters.AddWithValue("@tanggal_kembali", DateTime.Now.AddDays(7));

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Gagal menyimpan data peminjaman!");
                            }
                        }

                        // 3. Insert ke tabel peminjaman_detail untuk setiap buku
                        string insertDetail = @"INSERT INTO peminjaman_detail 
                            (peminjaman_detail_peminjaman_id, peminjaman_detail_buku_id)
                            VALUES (@peminjaman_id, @buku_id)";

                        foreach (DataRow row in selectedBooks.Rows)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@peminjaman_id", peminjamanId);
                                cmd.Parameters.AddWithValue("@buku_id", row["buku_id"]);

                                int detailAffected = cmd.ExecuteNonQuery();

                                if (detailAffected == 0)
                                {
                                    throw new Exception($"Gagal menyimpan detail peminjaman untuk buku {row["buku_id"]}!");
                                }
                            }
                        }

                        transaction.Commit();

                        MessageBox.Show($"Peminjaman berhasil disimpan!\n" +
                                      $"ID Peminjaman: {peminjamanId}\n" +
                                      $"Jumlah buku: {selectedBooks.Rows.Count}\n" +
                                      $"Tanggal kembali: {DateTime.Now.AddDays(7):dd/MM/yyyy}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reset form
                        selectedBooks.Clear();
                        dataGridView1.DataSource = selectedBooks;
                        LoadAvailableBooks();

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Error menyimpan peminjaman: {ex.Message}");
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

        private string GeneratePeminjamanId(SqlTransaction transaction = null)
        {
            try
            {
                bool isExternalTransaction = transaction != null;

                if (!isExternalTransaction)
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();
                    transaction = connection.BeginTransaction();
                }

                try
                {
                    string query = @"SELECT MAX(peminjaman_id) FROM peminjaman WITH (UPDLOCK) 
                                   WHERE peminjaman_id LIKE 'PJM%'";

                    using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                    {
                        object result = cmd.ExecuteScalar();
                        int nextNumber = 1;

                        if (result != null && result != DBNull.Value && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string lastId = result.ToString();

                            if (lastId.StartsWith("PJM") && lastId.Length > 3)
                            {
                                string numberPart = lastId.Substring(3);
                                if (int.TryParse(numberPart, out int lastNumber))
                                {
                                    nextNumber = lastNumber + 1;
                                }
                                else
                                {
                                    nextNumber = GetPeminjamanCount(transaction) + 1;
                                }
                            }
                            else
                            {
                                nextNumber = GetPeminjamanCount(transaction) + 1;
                            }
                        }

                        string newId = "PJM" + nextNumber.ToString("D3");

                        string verifyQuery = "SELECT COUNT(*) FROM peminjaman WHERE peminjaman_id = @newId";
                        using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, connection, transaction))
                        {
                            verifyCmd.Parameters.AddWithValue("@newId", newId);
                            int count = Convert.ToInt32(verifyCmd.ExecuteScalar());

                            if (count > 0)
                            {
                                newId = "PJM" + DateTime.Now.ToString("yyyyMMddHHmmss");
                            }
                        }

                        if (!isExternalTransaction)
                            transaction.Commit();

                        return newId;
                    }
                }
                catch (Exception ex)
                {
                    if (!isExternalTransaction)
                        transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return "PJM" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            }
        }

        private int GetPeminjamanCount(SqlTransaction transaction = null)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM peminjaman";
                using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    object result = cmd.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        private void btnBatalEdit_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                ExitEditMode();
                MessageBox.Show("Edit dibatalkan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Optional
        }

        private void label6_Click(object sender, EventArgs e)
        {
            // Optional
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Optional
        }

        private void UserPeminjaman_Load(object sender, EventArgs e)
        {
            ClearBookDetails();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                ExitEditMode();
            }

            LoadAvailableBooks();
            MessageBox.Show("Daftar buku telah diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}