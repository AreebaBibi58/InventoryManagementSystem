using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManangementSystem
{
    public partial class Form5 : Form
    {
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadOrders();
            LoadProductsToCombo();
            LoadSuppliersToCombo();
            FillStatusCombo();

            txtOrderID.Enabled = true;
        }

        // 1. Products Load Karne Ka Function (FIXED)
        private void LoadProductsToCombo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Yahan hum SELECT * use kar rahe hain taake column name ka masla hi na rahe
                    string query = "SELECT * FROM Products";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        cmbProductName.DataSource = dt;

                        // Code khud check karega ke database mein column ka asal naam kya hai
                        if (dt.Columns.Contains("Product_Name"))
                        {
                            cmbProductName.DisplayMember = "Product_Name";
                            cmbProductName.ValueMember = "Product_ID";
                        }
                        else if (dt.Columns.Contains("Name"))
                        {
                            cmbProductName.DisplayMember = "Name";
                            cmbProductName.ValueMember = "ID";
                        }

                        cmbProductName.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("No data found in the 'Products' table. Please add products first!", "Database Info");
                    }
                }
            }
            catch (Exception ex)
            {
                // Ab error chhupega nahi! Agar koi masla hua toh screen par nazar aayega
                MessageBox.Show("Product Name Load Error: \n\n" + ex.Message, "Error Caught!");
            }
        }

        // 2. Suppliers Load Karne Ka Function 
        private void LoadSuppliersToCombo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Agar aapke Supplier table mein columns ka naam alag hai (maslan Supplier_Name), 
                    // toh error aane par is line ko badal lijiye ga.
                    string query = "SELECT ID, Name FROM Suppliers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbOrderName.DataSource = dt;
                    cmbOrderName.DisplayMember = "Name";
                    cmbOrderName.ValueMember = "Name";
                    cmbOrderName.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                // Agar Suppliers ki table ya column names nahi milenge toh ab yeh alert dega
                MessageBox.Show("Error loading Suppliers (Incorrect table or column name): \n\n" + ex.Message, "Database Error");
            }
        }

        // 3. Status Mein Kya Daalna Hai
        private void FillStatusCombo()
        {
            cmbOrderStatus.Items.Clear();
            cmbOrderStatus.Items.Add("Pending");
            cmbOrderStatus.Items.Add("Processing");
            cmbOrderStatus.Items.Add("Completed");
            cmbOrderStatus.Items.Add("Cancelled");
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_ViewOrders", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // ================= BUTTON LOGICS =================

        public void PlaceOrderLogic()
        {
            if (cmbProductName.SelectedValue == null || txtOrderQuantity.Text == "" || cmbOrderName.Text == "")
            {
                MessageBox.Show("All fields are required!", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_PlaceOrder", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Product_ID", Convert.ToInt32(cmbProductName.SelectedValue));
                    cmd.Parameters.AddWithValue("@Supplier_Name", cmbOrderName.Text);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtOrderQuantity.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order placed successfully!", "Success");
                    LoadOrders();
                    ClearFields();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void ClearFields()
        {
            txtOrderID.Clear();
            txtOrderQuantity.Clear();
            cmbProductName.SelectedIndex = -1;
            cmbOrderName.SelectedIndex = -1;
            cmbOrderStatus.SelectedIndex = -1;
        }

        // Grid Click par data wapis dabbon mein
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                txtOrderID.Text = row.Cells[0].Value.ToString();
                cmbProductName.SelectedValue = row.Cells[1].Value;
                cmbOrderName.Text = row.Cells[2].Value.ToString();
                txtOrderQuantity.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnPurchasedOrder_Click(object sender, EventArgs e)
        {
            PlaceOrderLogic();
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnSalesOrder_Click(object sender, EventArgs e)
        {
            if (txtOrderID.Text == "")
            {
                MessageBox.Show("Please enter an Order ID to cancel the order!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_CancelOrder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Order_ID", Convert.ToInt32(txtOrderID.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order cancelled/deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadOrders();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnTrackOrderStatus_Click(object sender, EventArgs e)
        {
            if (cmbOrderStatus.Text != "")
            {
                MessageBox.Show("The current status of your order is '" + cmbOrderStatus.Text + "'.", "Order Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select an order or choose a status first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form5_Load_1(object sender, EventArgs e)
        {
            LoadOrders();
            LoadProductsToCombo();
            LoadSuppliersToCombo();
            FillStatusCombo();
            txtOrderID.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Form6 (Reports Screen) ko open karne ka code
            Form6 nextScreen = new Form6();
            nextScreen.Show(); // Nayi screen dikhaye ga
            this.Hide();       // Purani screen (Form5) ko chupa de ga
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
          
            Form4 previousScreen = new Form4();
            previousScreen.Show();
            this.Hide();
        
    }
    }
}