using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Justin_s_Student_Registration_System
{
    public partial class Courses : Form
    {
        // Passes in the userID and connection string from the dashboard form. They are private to enforce encapsulation.
        // Used readonly since these values must never change.
        private readonly int _UserID;
        private readonly string _cs;
        public Courses(int UserID, string connectionString)
        {
            InitializeComponent();
            // Stored the passed in values to the private variables.
            _UserID = UserID;
            _cs = connectionString;
        }
        
        // Represents one course.
        private class CourseItem
        {
            // Store courseID and courseName.
            public string CourseID { get; set; }     
            public string CourseName { get; set; }   
            
            // When the course text needs to be displayed, show it like this.
            public override string ToString() => $"{CourseID} - {CourseName}";
        }

        private void Courses_Load(object sender, EventArgs e)
        {
            // When the form loads, clear any previous messages and load the available courses.
            lblStatus.Text = "";
            LoadAvailableCourses();
        }

        // Reads all available courses from the database.
        private void LoadAvailableCourses()
        {
            lstcourses.Items.Clear();

            // Used a try catch block to catch any errors that may occur when connecting to the database.
            try
            {
                // Established a connection to the database.
                using (var conn = new MySqlConnection(_cs))
                {
                    conn.Open();

                    // Retrieves CourseID and CourseName and executes the query.
                    const string sql = "SELECT CourseID, CourseName FROM Courses ORDER BY CourseID;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Loop through all courses creates a courseitem and adds it to the listbox.
                        while (reader.Read())
                        {
                            lstcourses.Items.Add(new CourseItem
                            {
                                CourseID = reader["CourseID"].ToString(),
                                CourseName = reader["CourseName"].ToString()
                            });
                        }
                    }
                }
            }
            // End of try catch block. If anything goes wrong, show an error message.
            catch (Exception ex)
            {
                lblStatus.Text = "Load error: " + ex.Message;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";


            // Check if a course is selected.
            if (lstcourses.SelectedItem == null)
            {
                lblStatus.Text = "Select a course first.";
                return;
            }

            // Extracts the CourseID from the selected course.
            string selectedText = lstcourses.SelectedItem.ToString();
            string leftSide = selectedText.Split(new[] { '–', '-' }, 2)[0].Trim();
            string courseId = leftSide.Replace(" ", "");

            // Used a try catch block to catch any errors that may occur when connecting to the database.
            try
            {
                using (var conn = new MySqlConnection(_cs))
                {
                    conn.Open();

                    // Enforces the 3 classes per student limit.
                    const string countSql = @"SELECT COUNT(*) FROM Registrations WHERE Users_UserID = @uid;";
                    using (var countCmd = new MySqlCommand(countSql, conn))
                    {
                        countCmd.Parameters.AddWithValue("@uid", _UserID);
                        int currentCount = Convert.ToInt32(countCmd.ExecuteScalar());

                        if (currentCount >= 3)
                        {
                            lblStatus.Text = "You can only register for 3 courses.";
                            return;
                        }
                    }

                    //Registers the student for the selected course.
                    const string insertSql = @"INSERT INTO Registrations (Users_UserID, Courses_CourseID)
                                       VALUES (@uid, @cid);";
                    using (var cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _UserID);
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.ExecuteNonQuery();
                    }
                }

                lblStatus.Text = "Registration successful!";
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                // Unless the student is already registered for that course.
                lblStatus.Text = "Already registered for this course.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
            // End of try catch block.
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            // Checks if a course is selected.
            if (lstcourses.SelectedItem == null)
            {
                lblStatus.Text = "Select a course first.";
                return;
            }

            // Extracts the CourseID from the selected course.
            string selectedText = lstcourses.SelectedItem.ToString();
            string leftSide = selectedText.Split(new[] { '–', '-' }, 2)[0].Trim();
            string courseId = leftSide.Replace(" ", "");

            // Used a try catch block to catch any errors that may occur when connecting to the database.
            try
            {
                // Established a connection to the database.
                using (var conn = new MySqlConnection(_cs))
                {
                    conn.Open();

                    string sql = @"DELETE FROM Registrations
                           WHERE Users_UserID = @uid
                             AND Courses_CourseID = @cid;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _UserID);
                        cmd.Parameters.AddWithValue("@cid", courseId);

                        // Executes the delete command and checks how many rows were affected.
                        int rows = cmd.ExecuteNonQuery();
                        lblStatus.Text = rows > 0 ? "Course removed!" : "Not registered for that course.";
                    }
                }
            }
            // End of try catch block. If anything goes wrong, show an error message.
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }
    }

    }
















