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
    public partial class sup : Form
    {
        string userRole;
        // Sets up the connection string to find the Access database file
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");

        public sup(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        //  Adds a new supplier record
        private void button1_Click(object sender, EventArgs e)
        {
            //  Prevents saving if the name field is empty
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter a Supplier Name.");
                return;
            }

            try
            {
                // SQL Command: Uses '?' as placeholders to prevent SQL injection security risks
                string query = "INSERT INTO Suppliers ([SupplierName], [ContactPerson], [Phone], [City]) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                // Mapping Textbox values to the SQL placeholders in exact order
                cmd.Parameters.AddWithValue("?", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("?", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("?", textBox5.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery(); // Executes the insert query
                MessageBox.Show("Supplier Added Successfully!");

                LoadGrid(); // Updates the visual table
                Clear();    // Resets the input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
            finally
            {
                //  Always check and close connection to avoid database locking
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // Retrieves all data from 'Suppliers' table and shows it in the UI
        private void LoadGrid()
        {
            try
            {
                string sql = "SELECT * FROM Suppliers";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt); // Fills the virtual table with database data
                dataGridView1.DataSource = dt; // Binds data to the grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message);
            }
        }

        //  Manual refresh of the data grid
        private void button6_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        // Updates an existing record using the unique ID
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Targets a specific record using the ID in the WHERE clause
                string sql = "UPDATE Suppliers SET [SupplierName] = ?, [ContactPerson] = ?, [Phone] = ?, [City] = ? WHERE [ID] = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("?", textBox2.Text);
                cmd.Parameters.AddWithValue("?", textBox3.Text);
                cmd.Parameters.AddWithValue("?", textBox4.Text);
                cmd.Parameters.AddWithValue("?", textBox5.Text);
                cmd.Parameters.AddWithValue("?", textBox1.Text);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                //  Checks if the ID actually existed in the database
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Supplier Updated Successfully!");
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("Supplier ID not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        //  Permanently removes a record based on ID
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM Suppliers WHERE [ID] = ?";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("?", textBox1.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier Deleted Successfully!");
                conn.Close();
                LoadGrid();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        //  Wipes all text from the entry boxes
        private void Clear()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        // Triggers Clear 
        private void button3_Click(object sender, EventArgs e)
        {
            Clear();
        }

        // Automatically fills the Textboxes when a row in the grid is clicked
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                // Transfers data from Grid Columns (0-4) to Textboxes (1-5)
                textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                textBox5.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            }
        }

        //  Returns to the Main Dashboard screen
        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainDashboard md = new MainDashboard(userRole);
            md.Show();
            this.Hide(); // Hides current form to keep application running
        }
    }
}