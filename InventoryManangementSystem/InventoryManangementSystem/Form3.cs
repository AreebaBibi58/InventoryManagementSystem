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
    public partial class Form3 : Form
    {
        // Connection String
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public Form3()
        {
            InitializeComponent();
        }

        // ================= HELPER FUNCTIONS =================

        private void LoadGridData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_ViewSupplierList", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch { /* Ignore error */ }
        }

        private void GetNextSupplierID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT ISNULL(MAX(ID), 0) + 1 FROM Suppliers";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtSupplierID.Text = nextId.ToString();
                }
            }
            catch { txtSupplierID.Text = "1"; }
        }

        private void ClearFields()
        {
            txtSupplierName.Clear();
            txtSupplierAddress.Clear();
            txtSupplierEmail.Clear();
            txtSupplierDescription.Clear();
            cmbSupplierCategory.SelectedIndex = -1;

            GetNextSupplierID();
            txtSupplierContact.Text = "+92"; // Contact wapas default par
        }

        // Form Load Event
        private void Form3_Load(object sender, EventArgs e)
        {
            LoadGridData();
            ClearFields();

            // 🔥 REQUIREMENT FULFILLED: User 13 characters (+92 aur 10 numbers) se zyada type hi nahi kar payega!
            txtSupplierContact.MaxLength = 13;
        }

        // ================= VALIDATION LOGIC =================
        private bool ValidateData()
        {
            // 🔥 REQUIREMENT FULFILLED: Agar koi EK dabba bhi khali hua toh error aayega
            if (txtSupplierName.Text == "" || txtSupplierContact.Text == "" ||
                txtSupplierAddress.Text == "" || txtSupplierEmail.Text == "" ||
                txtSupplierDescription.Text == "" || cmbSupplierCategory.Text == "")
            {
                MessageBox.Show("Please fill all the required fields. You cannot leave any field empty.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 🔥 REQUIREMENT FULFILLED: Email mein @ lazmi check karega
            if (!txtSupplierEmail.Text.Contains("@"))
            {
                MessageBox.Show("Invalid email! The email must contain an '@' symbol.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 🔥 REQUIREMENT FULFILLED: Contact +92 se shuru ho aur poore 10 numbers hon
            string contact = txtSupplierContact.Text.Trim();
            if (!contact.StartsWith("+92") || contact.Length != 13 || !contact.Substring(3).All(char.IsDigit))
            {
                MessageBox.Show("Invalid contact number! It must start with '+92' followed by exactly 10 digits.", "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // ================= BUTTON CLICKS =================

        public void AddSupplierLogic()
        {
            if (!ValidateData()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddSupplier", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@Contact", txtSupplierContact.Text);
                    cmd.Parameters.AddWithValue("@Address", txtSupplierAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtSupplierEmail.Text);
                    cmd.Parameters.AddWithValue("@Description", txtSupplierDescription.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbSupplierCategory.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadGridData(); // Grid Foran Update hogi
                    ClearFields();  // Dabbe saaf ho jayenge
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UNIQUE KEY constraint"))
                    MessageBox.Show("This email already exists for another supplier. Please use a different email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void EditSupplierLogic()
        {
            if (!ValidateData()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditSupplier", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtSupplierID.Text));
                    cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@Contact", txtSupplierContact.Text);
                    cmd.Parameters.AddWithValue("@Address", txtSupplierAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtSupplierEmail.Text);
                    cmd.Parameters.AddWithValue("@Description", txtSupplierDescription.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbSupplierCategory.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadGridData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void DeleteSupplierLogic()
        {
            if (txtSupplierID.Text == "")
            {
                MessageBox.Show("Please enter a Supplier ID to delete!", "ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteSupplier", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtSupplierID.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    LoadGridData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ================= MAGIC GRID CLICK =================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    txtSupplierID.Text = row.Cells[0].Value.ToString();
                    txtSupplierName.Text = row.Cells[1].Value.ToString();
                    txtSupplierContact.Text = row.Cells[2].Value.ToString();
                    txtSupplierAddress.Text = row.Cells[3].Value.ToString();
                    txtSupplierEmail.Text = row.Cells[4].Value.ToString();
                    txtSupplierDescription.Text = row.Cells[5].Value.ToString();
                    cmbSupplierCategory.Text = row.Cells[6].Value.ToString();
                }
            }
            catch { }
        }

        // ================= SAFE EXIT =================
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            AddSupplierLogic();
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            DeleteSupplierLogic();
        }

        private void btnViewSupplierList_Click(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            EditSupplierLogic();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Form4 stockScreen = new Form4(); // Form4 (Stock Screen) open hogi
            stockScreen.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
           
            Form2 previousScreen = new Form2();
            previousScreen.Show();
            this.Hide();
        }
    }
    }
