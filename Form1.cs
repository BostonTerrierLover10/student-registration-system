using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Justin_s_Student_Registration_System
{
    public partial class FormLogin : Form
    {
        private String connectionString = "Server=localhost;Port=3306;Database=student registration system;Uid=root;Pwd=YOUR_PASSWORD_HERE;";
        public FormLogin()
        {
            InitializeComponent();
            // Hide the password characters.
            txtPassword.UseSystemPasswordChar = true;
            
        }
        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void lblWelcome_Click(object sender, EventArgs e)
        {
            
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Reads what is typed in the textboxes. Trim gets rid of any extra spaces.
            lblStatus.Text = "";

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // If username or password is empty, show message and return.
            if (username == "" || password == "")
            {
                lblStatus.Text = "Enter username and password.";
                return;
            }
            // Used a try catch block to catch any errors that may occur when connecting to the database.
            try
            {
                // Established a connection to the database.
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // SQL query to select user with matching username and password so they can log in.
                    string sql = @"
                SELECT UserID, Email
                FROM Users
                WHERE Username = @u AND Password = @p
                LIMIT 1;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        // Add parameters to prevent SQL injection.
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);

                        // If a matching user isn't found, show error message.
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblStatus.Text = "Invalid username or password.";
                                return;
                            }

                          
                            // Reads the userID and converts it to an int.
                            int userId = Convert.ToInt32(reader["UserID"]);
                            //Reads email and converts it to a string.
                            string email = reader["Email"].ToString();
                            
                            
                            //Create dashboard form and pass userID, email, and connection string to it.
                            var dashboard = new frmDashboard(userId, email, connectionString);
                            dashboard.Show();
                            this.Hide();
                        }
                    }
                }
            }
            // End of try catch block. If anything goes wrong, show an error message.
            catch (Exception ex)
            {
                lblStatus.Text = "Login error: " + ex.Message;
            }
        }
        // Wired the button to open the create new account form.
        private void btnCreateNewAccount_Click(object sender, EventArgs e)
        {
            CreateNewAccount createForm = new CreateNewAccount(connectionString);
            createForm.ShowDialog();
        }
    }
}
