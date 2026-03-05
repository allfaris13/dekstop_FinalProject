using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FinalProject__
{
    public class UserService
    {
        private Koneksi koneksi;

        public UserService()
        {
            koneksi = new Koneksi();
        }

        // METHOD LOGIN
        public (bool success, string userId, string userLevel, string userName) Login(string username, string password)
        {
            try
            {
                koneksi.OpenConnection();

                string query = "SELECT user_id, user_name, user_level \r\nFROM users \r\nWHERE user_username = @username AND user_password = @password\r\n";

                using (SqlCommand command = new SqlCommand(query, koneksi.GetConnection()))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string userId = reader["user_id"].ToString();
                            string userName = reader["user_name"].ToString();
                            string userLevel = reader["user_level"].ToString();

                            return (true, userId, userLevel, userName);

                        }
                        else
                        {
                            return (false, "", "", "");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return (false, "", "", "");

            }
            finally
            {
                koneksi.CloseConnection();
            }
        }

        // METHOD REGISTER (HANYA UNTUK ANGGOTA)
        public bool Register(string user_id, string name, string alamat, string username, string email, string telepon, string password)
        {
            try
            {
                koneksi.OpenConnection();

                // Cek apakah username sudah ada
                if (IsUsernameExists(username))
                {
                    MessageBox.Show("Username sudah digunakan!", "Registrasi Gagal",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Cek apakah email sudah ada
                if (IsEmailExists(email))
                {
                    MessageBox.Show("Email sudah digunakan!", "Registrasi Gagal",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // QUERY TETAP MENAMBAHKAN 'anggota' SEBAGAI user_level
                string query = @"INSERT INTO users 
                                (user_id, user_name, user_alamat, user_username, user_email, user_telepon, user_password, user_level) 
                                VALUES 
                                (@user_id, @name, @alamat, @username, @email, @telepon, @password, 'anggota')";

                using (SqlCommand command = new SqlCommand(query, koneksi.GetConnection()))
                {
                    command.Parameters.AddWithValue("@user_id", user_id);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@alamat", alamat);
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@telepon", telepon);
                    command.Parameters.AddWithValue("@password", password);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Registrasi berhasil! Silakan login sebagai anggota.", "Registrasi Berhasil",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Registrasi gagal!", "Registrasi Gagal",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Registrasi Gagal",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                koneksi.CloseConnection();
            }
        }

        // Method untuk cek username sudah ada
        private bool IsUsernameExists(string username)
        {
            string query = "SELECT COUNT(*) FROM users WHERE user_username = @username";
            using (SqlCommand command = new SqlCommand(query, koneksi.GetConnection()))
            {
                command.Parameters.AddWithValue("@username", username);
                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
        }

        // Method untuk cek email sudah ada
        private bool IsEmailExists(string email)
        {
            string query = "SELECT COUNT(*) FROM users WHERE user_email = @email";
            using (SqlCommand command = new SqlCommand(query, koneksi.GetConnection()))
            {
                command.Parameters.AddWithValue("@email", email);
                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
        }

        // METHOD GENERATE USER_ID YANG DIREVISI (Semua user: User1, User2, User3, dst.)
        public string GenerateUserId()
        {
            try
            {
                koneksi.OpenConnection();

                string query = @"
            SELECT ISNULL(MAX(CAST(SUBSTRING(user_id, 5, LEN(user_id)) AS INT)), 0)
            FROM users
            WHERE user_id LIKE 'User%'";

                using (SqlCommand command = new SqlCommand(query, koneksi.GetConnection()))
                {
                    int maxNumber = Convert.ToInt32(command.ExecuteScalar());
                    return "User" + (maxNumber + 1);
                }
            }
            catch
            {
                return "User1";
            }
            finally
            {
                koneksi.CloseConnection();
            }
        }

    }
}
