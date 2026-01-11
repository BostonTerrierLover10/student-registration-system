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
    public partial class CreateNewAccount : Form
    {
        //Stores the connection string to connect to the database. Needs to be private to inforce encapsulation.
        private string cs;

        public CreateNewAccount(string connectionString)
        {
            // Stores the passed in connection string to a private variable.
            InitializeComponent();
            cs = connectionString;

            
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            //Reads what is typed in the textboxes. Trim gets rid of any extra spaces.
            lblStatus.Text = "";

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            

            // If any field is empty, show message and return.
            if (username == "" || email == "" || password == "")
            {
                lblStatus.Text = "Please fill in all fields.";
                return;
            }

            // Used a try catch block to catch any errors that may occur when connecting to the database.
            try
            {
                using (var conn = new MySqlConnection(cs))
                {
                    conn.Open();

                    // Create a new user account in the database and insert the provided username, email, and password.
                    string sql = @"INSERT INTO Users (Username, Email, Password)
                           VALUES (@u, @e, @p);";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        // Add parameters to prevent SQL injection.
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@e", email);
                        cmd.Parameters.AddWithValue("@p", password);
                        cmd.ExecuteNonQuery();
                    }
                }

                lblStatus.Text = ("Account created successfully!");
                
            } 
            // End of try catch block. If anything goes wrong, show an error message.
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }
    }
    }

