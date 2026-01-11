using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Justin_s_Student_Registration_System
{
    public partial class frmDashboard : Form
    {
        // Values are passed on from the login form. They are private to enforce encapsulation.
        private int _userId;
        private string _email;
        private string _cs;
        
        // Constructor that takes userID, email, and connection string as parameters. You need these to log into the dashboard.
        public frmDashboard(int userId, string email, string connectionString)
        {
            // Stores the passed in values to the private variables.
            InitializeComponent();
            _userId = userId;
            _email = email;
            _cs = connectionString;
            


            // Displays the userID and email on the dashboard form.
            lblUserID.Text = userId.ToString();
            lblemail.Text = email;
            

            

        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            // Opens the courses form when the button is clicked. Also passes in the userID and connection string.
            var coursesForm = new Courses(_userId, _cs);
            coursesForm.ShowDialog();
        }



        private void lstCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        // Logs the user out when the logout button is clicked. Also creates a new login form.
        private void btnLogout_Click(object sender, EventArgs e)
        {
            
            FormLogin login = new FormLogin();
            login.Show();

            
            this.Close();
        }
    }
}










