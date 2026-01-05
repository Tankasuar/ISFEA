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
    public partial class medmanage : Form
    {
        string userRole;

        // Path to the pharmacy database file
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");

        public medmanage(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        //  Downloads all medicine data from the database and displays it in the grid
        private void LoadGrid()
        {
            try
            {
                string sql = "SELECT * FROM Medicines";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt); // Fills a temporary table with the data
                dataGridView1.DataSource = dt; // Shows that table on your screen
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // Adds a new medicine to the pharmacy inventory
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Brackets [] are used to ensure Access doesn't confuse column names with commands
                string query = "INSERT INTO Medicines ([MedicineName], [Category], [Price], [StockQuantity]) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                // Mapping values from your entry boxes to the SQL query
                cmd.Parameters.AddWithValue("?", textBox2.Text.Trim()); // Name
                cmd.Parameters.AddWithValue("?", textBox3.Text.Trim()); // Category
                cmd.Parameters.AddWithValue("?", textBox4.Text.Trim()); // Price
                cmd.Parameters.AddWithValue("?", textBox5.Text.Trim()); // Quantity

                conn.Open();
                cmd.ExecuteNonQuery(); // Saves the new item
                MessageBox.Show("Medicine Record Inserted Successfully!");

                LoadGrid(); // Refresh the list to show the new item
                Clear();    // Clear the boxes for the next entry
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
            finally
            {
                conn.Close(); // Close database connection
            }
        }

        //  Updates details 
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Finds the medicine by its unique ID and changes its details
                string sql = "UPDATE Medicines SET [MedicineName] = ?, [Category] = ?, [Price] = ?, [StockQuantity] = ? WHERE [MedicineID] = ?";

                OleDbCommand cmd = new OleDbCommand(sql, conn);

                // Parameters must stay in the same order as the SQL string above
                cmd.Parameters.AddWithValue("?", textBox2.Text); // New Name
                cmd.Parameters.AddWithValue("?", textBox3.Text); // New Category
                cmd.Parameters.AddWithValue("?", textBox4.Text); // New Price
                cmd.Parameters.AddWithValue("?", textBox5.Text); // New Quantity
                cmd.Parameters.AddWithValue("?", textBox1.Text); // The ID of the medicine 

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Record Updated Successfully!");
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("No record found with ID: " + textBox1.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // Removes a medicine from the system entirely
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM Medicines WHERE [MedicineID] = ?";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("?", textBox1.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully!");
                LoadGrid();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        //  When a raw is clicked in the table, it "copies" the data into the boxes for editing
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString(); // Medicine ID
                textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString(); // Medicine Name
                textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString(); // Category
                textBox4.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString(); // Price
                textBox5.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString(); // Quantity
            }
        }

        //  Clears all input boxes
        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        //  Manual button to refresh the table
        private void button6_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        //  Exit this screen and return to the Dashboard
        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainDashboard md = new MainDashboard(userRole);
            md.Show();
            this.Hide();
        }
    }
}