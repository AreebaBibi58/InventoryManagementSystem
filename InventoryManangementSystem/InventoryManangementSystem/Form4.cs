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
    public partial class Form4 : Form
    {
        // Connection String
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadStockStatus();
            // Dropdown lock hai kyunke status database se khud aayega
            cmbStockStatus.Enabled = false;
        }

        // ================= HELPER FUNCTION =================
        private void LoadStockStatus()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_ViewStockStatus", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt; // Grid ka naam theek kar diya
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtProductID.Clear();
            txtStockIN.Clear();
            txtStockOut.Clear();
            txtStockQuantity.Clear();
            cmbStockStatus.SelectedIndex = -1;
        }

        // ================= BUTTON LOGICS =================

        public void RecordStockInLogic()
        {
            if (txtProductID.Text == "" || txtStockIN.Text == "")
            {
                MessageBox.Show("Product ID and IN Quantity are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_RecordStockIN", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Product_ID", Convert.ToInt32(txtProductID.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtStockIN.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Stock IN recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStockStatus();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void RecordStockOutLogic()
        {
            if (txtProductID.Text == "" || txtStockOut.Text == "")
            {
                MessageBox.Show("Product ID and OUT Quantity are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_RecordStockOut", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Product_ID", Convert.ToInt32(txtProductID.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtStockOut.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Stock OUT recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStockStatus();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                // Yahan hum CHECK Constraint wale error ko pakar rahe hain
                if (ex.Message.Contains("CHECK constraint") || ex.Message.Contains("conflicted"))
                {
                    MessageBox.Show("Insufficient stock available! Please check the current stock in the grid first.", "Low Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        public void UpdateQuantityLogic()
        {
            if (txtProductID.Text == "" || txtStockQuantity.Text == "")
            {
                MessageBox.Show("Product ID and New Quantity are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Products SET Quantity = @Qty WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtProductID.Text));
                    cmd.Parameters.AddWithValue("@Qty", Convert.ToInt32(txtStockQuantity.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Stock quantity updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Product ID not found! Please check the existing products.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    LoadStockStatus();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void ViewStockStatusLogic()
        {
            LoadStockStatus();
        }

        // ================= MAGIC GRID CLICK =================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    txtProductID.Text = row.Cells[0].Value.ToString();

                    // Grid se status utha kar dropdown mein dikhayega
                    cmbStockStatus.Text = row.Cells[3].Value.ToString();
                }
            }
            catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void btnRecordStockIN_Click(object sender, EventArgs e)
        {
            RecordStockInLogic();
        }

        private void btnViewProductList_Click(object sender, EventArgs e)
        {
            ViewStockStatusLogic();
        }

        private void btnRecordStockOut_Click(object sender, EventArgs e)
        {
            RecordStockOutLogic();
        }

        private void btnUpdateStockQuantity_Click(object sender, EventArgs e)
        {
            UpdateQuantityLogic();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Form5 orderScreen = new Form5(); // Form5 (Order Screen) open hogi
            orderScreen.Show();
            this.Hide();                     // Form4 band ho jayegi
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form3 previousScreen = new Form3();
            previousScreen.Show();
            this.Hide();
        }
    }
    
}