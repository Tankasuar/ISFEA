using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISFEA
{
    public partial class Login : Form
    {
        // Connection link to the MS Access database file
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");

        public Login()
        {
            InitializeComponent();
        }

        //  Checks credentials when the Login button is clicked
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                //  Only open the connection if it isn't already open
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                //  Ensure the user picked a role from the dropdown
                if (role.SelectedItem == null)
                {
                    MessageBox.Show("Please select a role (Admin/Employee).");
                    return;
                }

                //  Counts matching records for the entered Username, Password, and Role
                string query = "SELECT Count(*) FROM employee WHERE Ename=@user AND password=@pass AND role=@role";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                //  Securely passes textbox values to the database query
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@user", userName.Text);
                cmd.Parameters.AddWithValue("@pass", password.Text);
                cmd.Parameters.AddWithValue("@role", role.SelectedItem.ToString());

                //  result will be 1 if found, 0 if not
                int result = Convert.ToInt32(cmd.ExecuteScalar());

                if (result > 0)
                {
                    MessageBox.Show("Login Successful! Welcome " + userName.Text);
                    string userRole = role.SelectedItem.ToString();

                    //   Sends the user's role to the next form to set permissions
                    MainDashboard dashboard = new MainDashboard(userRole);
                    dashboard.Show();
                    this.Hide(); // Hide the login screen
                }
                else
                {
                    MessageBox.Show("Invalid Username, Password, or Role. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                // Always close the connection to prevent database locking
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        //  Shuts down the application
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}