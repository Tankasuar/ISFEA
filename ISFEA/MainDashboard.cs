using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace ISFEA
{
    public partial class MainDashboard : Form
    {
        // Connection string to the main database file
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");
        string currentUserRole;

        public MainDashboard(string userRole)
        {
            InitializeComponent();
            currentUserRole = userRole; // Carry the user's role from the Login screen
        }

        //  Runs automatically when the Dashboard opens
        private void MainDashboard_Load(object sender, EventArgs e)
        {
            // 1. Show who is logged in and today's date
            toolStripStatusLabel2.Text = "Logged in as: " + currentUserRole;
            toolStripStatusLabel3.Text = "Date: " + DateTime.Now.ToShortDateString();

            // 2 Hide or show buttons based on user role
            SetSecurity();

            // 3 Calculate the numbers for the summary cards
            UpdateSummaryCards();
        }

        // Controls what the user can see based on their Role (Admin vs Employee)
        private void SetSecurity()
        {
            // Check if the user is an Admin
            bool isAdmin = (currentUserRole == "Admin");

            // Hide management features from Employees
            medicineManagementToolStripMenuItem.Visible = isAdmin;
            supplierManagementFormToolStripMenuItem.Visible = isAdmin;
            reportsToolStripMenuItem.Visible = isAdmin;

            // Change color of the bottom bar to visually show role type
            statusStrip1.BackColor = isAdmin ? Color.PaleGreen : Color.LightSteelBlue;
        }

        // Pulls key numbers from the database to show on the dashboard cards
        private void UpdateSummaryCards()
        {
            try
            {
                // Open connection once to run multiple checks efficiently
                if (conn.State != ConnectionState.Open) conn.Open();

                // --- 1. Low Stock Check ---
                using (OleDbCommand cmd1 = new OleDbCommand("SELECT COUNT(*) FROM Medicines WHERE StockQuantity < 10", conn))
                {
                    lblLowStockCount.Text = cmd1.ExecuteScalar()?.ToString() ?? "0";
                }

                // --- 2. Sales Check ---
                string today = DateTime.Now.ToShortDateString();
                using (OleDbCommand cmd2 = new OleDbCommand("SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate = ?", conn))
                {
                    cmd2.Parameters.AddWithValue("?", today);
                    object salesResult = cmd2.ExecuteScalar();

                    if (salesResult != DBNull.Value && salesResult != null)
                    {
                        // "N3" + " OMR" shows 3 decimal places for Oman currency
                        lblTodaySales.Text = Convert.ToDouble(salesResult).ToString("N3") + " OMR";
                    }
                    else
                    {
                        lblTodaySales.Text = "0.000 OMR";
                    }
                }

                // --- 3. Supplier Count ---
                using (OleDbCommand cmd3 = new OleDbCommand("SELECT COUNT(*) FROM Suppliers", conn))
                {
                    lblSupplierCount.Text = cmd3.ExecuteScalar()?.ToString() ?? "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Update Error: " + ex.Message);
            }
            finally
            {
                conn.Close(); // Close database to keep it healthy
            }
        }

        // --- NAVIGATION ---
        // These events switch screens

        private void medicineManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            medmanage med = new medmanage(currentUserRole);
            med.Show();
            this.Dispose();
        }

        private void supplierManagementFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sup supp = new sup(currentUserRole);
            supp.Show();
            this.Dispose();
        }

        private void salesFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sales salle = new sales(currentUserRole);
            salle.Show();
            this.Dispose();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reportform report = new reportform(currentUserRole);
            report.Show();
            this.Dispose();
        }

        //  Closes the app and returns to the login screen
        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }
    }
}