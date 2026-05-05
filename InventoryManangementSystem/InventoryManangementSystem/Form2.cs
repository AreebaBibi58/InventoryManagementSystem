using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryManangementSystem
{
    public partial class Form2 : Form
    {
        // Connection string ko yahan upar rakh diya taake baar baar na likhni pare
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();
        }

        // ================= NAYE FUNCTIONS YAHAN HAIN =================

        // 1. GridView ko khud update karne ka function
        private void LoadGridData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_ViewProductList", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch { /* Error ignore */ }
        }

        // 2. Agli Auto-ID nikalne ka function
        private void GetNextProductID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT ISNULL(MAX(ID), 0) + 1 FROM Products";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtProductID.Text = nextId.ToString();
                }
            }
            catch { txtProductID.Text = "1"; }
        }

        // 3. Khali Dabbe (Empty Fields) Check karne ka function
        private bool CheckEmptyFields()
        {
            if (txtProductName.Text == "" || txtProductPrice.Text == "" ||
                txtProductQuantity.Text == "" || cmbProductCategory.Text == "" ||
                cmbProductQuality.Text == "")
            {
                MessageBox.Show("Please fill all the required fields to save the data.", "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }

        // ================= AAPKE PURANE FUNCTIONS (UPDATED) =================

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Form khulte hi table aur ID show hogi
            LoadGridData();
            GetNextProductID();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (CheckEmptyFields() == true) return; // Khali dabbe check karega

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtProductPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtProductQuantity.Text));
                    cmd.Parameters.AddWithValue("@Description", txtProductDescription.Text);
                    cmd.Parameters.AddWithValue("@Quality", cmbProductQuality.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbProductCategory.Text);
                    cmd.Parameters.AddWithValue("@Supplier", txtProductSupplier.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Add hone ke baad grid aur ID khud update hongi
                    LoadGridData();
                    GetNextProductID();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtProductID.Text))
                {
                    MessageBox.Show("Please enter a Product ID to delete!");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtProductID.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Delete hone ke baad grid aur ID khud update hongi
                    LoadGridData();
                    GetNextProductID();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnViewProductList_Click(object sender, EventArgs e)
        {
            // View button dabane par table update hoga
            LoadGridData();
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (CheckEmptyFields() == true) return; // Khali dabbe check karega

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtProductID.Text));
                    cmd.Parameters.AddWithValue("@Name", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtProductPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtProductQuantity.Text));
                    cmd.Parameters.AddWithValue("@Description", txtProductDescription.Text);
                    cmd.Parameters.AddWithValue("@Quality", cmbProductQuality.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbProductCategory.Text);
                    cmd.Parameters.AddWithValue("@Supplier", txtProductSupplier.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Edit hone ke baad table update hoga
                    LoadGridData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please check the Product ID. Error: " + ex.Message);
            }
        }
        // Yeh code Form2 ko band karne par poore program ko pakkay tareeqe se band kar dega
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Form3 supplierScreen = new Form3(); // Form3 ko memory mein layega
            supplierScreen.Show();              // Form3 (Supplier Screen) ko samne dikhayega
            this.Hide();                        // Is wali (Product Screen) ko chupa dega
        }

        
    }
    }
