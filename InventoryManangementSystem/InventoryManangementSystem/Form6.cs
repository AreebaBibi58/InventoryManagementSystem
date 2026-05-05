using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryManangementSystem
{
    public partial class Form6 : Form
    {
        // Apna Database Connection String
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Form load hotay hi default Categories waghera agar load karni hon toh yahan aayengi
        }

        // 1. "Inventory Reports" (Green Button) ka logic
        private void btnInventoryReports_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Aapka banaya hua Stored Procedure yahan call ho raha hai
                    SqlCommand cmd = new SqlCommand("sp_GenerateInventoryReport", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Safed dabbe (DataGridView) mein data dalna
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Inventory Report: \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. "Supplier Reports" (Blue Button) ka logic
        private void btnSupplierReports_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Filhal main Suppliers table ka data laa raha hoon
                    string query = "SELECT * FROM Suppliers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Supplier Report: \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. "Product Movement" (Orange Button) ka logic
        private void btnProductMovementReports_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Filhal main Orders table ka data show karwa raha hoon ke kon sa order kab move hua
                    string query = "SELECT * FROM Orders";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Product Movement Report: \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= BACK & EXIT BUTTONS LOGIC =================

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Back Button Logic: Wapas pichli screen (Form5) par jane ke liye
            Form5 previousScreen = new Form5();
            previousScreen.Show();
            this.Hide(); // Mojooda screen (Form6) chup jayegi
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Exit Button Logic: Poore program ko band karne ke liye
            Application.Exit();
        }

        // ================= SAFE EXIT (X button daba kar band karne par) =================
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}