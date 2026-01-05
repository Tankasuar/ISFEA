using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace ISFEA
{
    public partial class sales : Form
    {
        string userRole;
        // Connection string to the pharmacy database
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tanka\source\repos\ISFEA\ISFEA.accdb");

        public sales(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        //  Setup the form when it opens
        private void sales_Load(object sender, EventArgs e)
        {
            FillComboBox(); // Load medicine names into the dropdown
            //  Every time the user types in the quantity box, update the total price automatically
            textBox1.TextChanged += new EventHandler(textBox1_TextChanged);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal(); // Run calculation whenever text changes
        }

        //  Multiplies Price by Quantity 
        private void CalculateTotal()
        {
            try
            {
                // Only calculate if both the quantity and price are available
                if (!string.IsNullOrEmpty(textBox1.Text) && !string.IsNullOrEmpty(lblPrice.Text))
                {
                    double unitPrice = Convert.ToDouble(lblPrice.Text);
                    int qty = Convert.ToInt32(textBox1.Text);
                    double total = unitPrice * qty;

                    // Display total with 2 decimal places and OMR suffix
                    lblTotalPrice.Text = total.ToString("N2") + " OMR";
                }
                else
                {
                    lblTotalPrice.Text = "0.00 OMR";
                }
            }
            catch
            {
                //  If user types letters, reset the price to zero
                lblTotalPrice.Text = "0.00 OMR";
            }
        }

        //  The "Bill" Button - Saves the sale and reduces stock
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int medId = Convert.ToInt32(comboBoxMeds.SelectedValue);
                int qty = Convert.ToInt32(textBox1.Text);
                double unitPrice = Convert.ToDouble(lblPrice.Text);
                double total = qty * unitPrice;

                // Inventory Check: Prevent selling more than what is on the shelf
                int available = Convert.ToInt32(lblAvailableStock.Text);
                if (qty > available)
                {
                    MessageBox.Show("Not enough stock available!");
                    return;
                }

                conn.Open();

                // 1. Record the sale in the Sales table
                string saleQuery = "INSERT INTO Sales ([MedicineID], [SaleDate], [QuantitySold], [TotalAmount]) VALUES (?, ?, ?, ?)";
                OleDbCommand cmdSale = new OleDbCommand(saleQuery, conn);
                cmdSale.Parameters.AddWithValue("?", medId);
                cmdSale.Parameters.AddWithValue("?", DateTime.Now.ToShortDateString());
                cmdSale.Parameters.AddWithValue("?", qty);
                cmdSale.Parameters.AddWithValue("?", total);
                cmdSale.ExecuteNonQuery();

                // 2. Reduce the StockQuantity in the Medicines table
                string updateStock = "UPDATE Medicines SET [StockQuantity] = [StockQuantity] - ? WHERE [MedicineID] = ?";
                OleDbCommand cmdUpdate = new OleDbCommand(updateStock, conn);
                cmdUpdate.Parameters.AddWithValue("?", qty);
                cmdUpdate.Parameters.AddWithValue("?", medId);
                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Sale Successful! Total: " + total.ToString("N2") + " OMR");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing sale: " + ex.Message);
            }
            finally
            {
                conn.Close();
                // Refresh labels to show the new lower stock quantity
                comboBoxMeds_SelectedIndexChanged(null, null);
            }
        }

        // Fills the dropdown list with Medicine names from the database
        private void FillComboBox()
        {
            try
            {
                string sql = "SELECT MedicineID, MedicineName FROM Medicines";
                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxMeds.DataSource = dt;
                comboBoxMeds.DisplayMember = "MedicineName"; 
                comboBoxMeds.ValueMember = "MedicineID";     
                comboBoxMeds.SelectedIndex = -1;             // Start with an empty selection
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        //  When a user picks a medicine, show its current price and stock level
        private void comboBoxMeds_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxMeds.SelectedValue != null && comboBoxMeds.ValueMember != "")
            {
                try
                {
                    string sql = "SELECT Price, StockQuantity FROM Medicines WHERE MedicineID = ?";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("?", comboBoxMeds.SelectedValue);

                    conn.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblPrice.Text = reader["Price"].ToString();
                        lblAvailableStock.Text = reader["StockQuantity"].ToString();
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally
                {
                    conn.Close();
                    CalculateTotal(); // Recalculate if user changes the medicine choice
                }
            }
        }

        // Close sales form and return to dashboard
        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainDashboard md = new MainDashboard(userRole);
            md.Show();
            this.Hide();
        }
    }
}