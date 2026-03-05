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
    public partial class LoginControll : UserControl
    {
        private UserService userService;

        public LoginControll()
        {
            InitializeComponent();
            userService = new UserService();
        }

        private void bLogin_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan password harus diisi!");
                return;
            }

            var result = userService.Login(username, password);

            if (result.success)
            {
                if (result.userLevel == "admin")
                {
                    Form2 formAdmin = new Form2(result.userName);
                    formAdmin.Show();
                }
                else if (result.userLevel == "anggota")
                {
                    // DAPATKAN userId DARI DATABASE
                    string userId = GetUserIdByUsername(username);

                    Form3 formAnggota = new Form3(userId, result.userName);
                    formAnggota.Show();
                }

                Form1 mainForm = this.FindForm() as Form1;
                if (mainForm != null)
                {
                    mainForm.Hide();
                }
            }
            else
            {
                MessageBox.Show("Login gagal! Username atau password salah.");
            }
        }

        // Method untuk mendapatkan userId berdasarkan username
        private string GetUserIdByUsername(string username)
        {
            try
            {
                string connectionString = "Data Source=DESKTOP-QL262L3\\SQLEXPRESS;Initial Catalog=alfianperpus;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT user_id FROM users WHERE user_username = @username";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting user ID: {ex.Message}");
                return "";
            }
        }

        private void LoginControll_Load(object sender, EventArgs e)
        {

        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 mainForm = this.FindForm() as Form1;
            if (mainForm != null)
            {
                mainForm.ShowRegister();
            }
        }
    }
}