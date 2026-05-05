using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryManangementSystem
{
    public partial class LoginForm : Form
    {
        // Database ka rasta
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GroceryInventoryDB;Integrated Security=True";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form load hone par password chupana (default setting)
            txtPassword.PasswordChar = '*';
        }

        // YEH WOH FUNCTION HAI JISKI WAJAH SE ERROR AA RAHA THA (Isko khali hi rehne dein)
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        // 1. LOGIN BUTTON
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter both Username and Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_VerifyLogin", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Form2 (Main Screen) open karne ka code
                        Form2 nextForm = new Form2();
                        nextForm.Show();

                        this.Hide(); // Login screen ko chupa dega
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message);
            }
        }

        // 2. CLEAR BUTTON
        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        // 3. EXIT BUTTON
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 4. SHOW PASSWORD CHECKBOX 
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                // Check hone par Password dikhao (\0 ka matlab hai normal text dikhao)
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                // Un-check hone par Password wapas stars (*) bana do
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '*';
            }
        }

        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
            {
                // Tick lagne par password show karega (\0 ka matlab normal text)
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                // Tick hatne par wapas stars (*) aa jayenge
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '*';
            }
        }
    }
}