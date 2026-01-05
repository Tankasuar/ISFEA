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
    public partial class reportform : Form
    {
        // Store the role of the user (Admin or Employee)
        string userRole;

        // Setup the path to your Access database
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");

        public reportform(string role)
        {
            InitializeComponent();
            userRole = role; // Pass the role from the previous screen
        }

        // Button Click to show Total Sales for today
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Get today's date in short format (MM/DD/YYYY)
                string today = DateTime.Now.ToShortDateString();

                // SQL Query to add up all 'TotalAmount' from the Sales table for today
                string sql = "SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("?", today); // Replace '?' with today's date

                conn.Open(); // Open database
                object result = cmd.ExecuteScalar(); // Run the query and get one single value (the sum)

                // Check if there is actually data returned
                if (result != DBNull.Value && result != null)
                {
                    double totalValue = Convert.ToDouble(result);
                    // Format the number to 3 decimal places and add OMR
                    lblTotalSales.Text = "Today's Total: " + totalValue.ToString("N3") + " OMR";
                }
                else
                {
                    lblTotalSales.Text = "No sales recorded today.";
                }
            }
            catch (Exception ex)
            {
                // Show message if something goes wrong (like database missing)
                MessageBox.Show("Error calculating total: " + ex.Message);
            }
            finally
            {
                conn.Close(); 
            }
        }

        // Button Click to show items that are running out of stock
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // SQL to find medicines where quantity is less than 5
                string sql = "SELECT MedicineName, StockQuantity FROM Medicines WHERE StockQuantity < 5";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                da.Fill(dt); // Put the result into a temporary table

                // Display that table in the DataGridView on the screen
                dataGridViewReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Runs automatically when the Report Form opens
        private void reportform_Load(object sender, EventArgs e)
        {
            // Fills the local data set with Sales data for the printed report
            this.salesTableAdapter1.Fill(this.iSFEADataSet1.Sales);

            // Refresh the visual report viewer
            this.reportViewer1.RefreshReport();
        }

        //  Go back to the Dashboard
        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainDashboard dash = new MainDashboard(userRole);
            dash.Show(); // Show the dashboard
            this.Close(); // Close this report window to save memory
        }
    }
}