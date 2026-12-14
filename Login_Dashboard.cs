using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reclaim_MiniCapstone
{
    public partial class Login_Dashboard : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True";
        public Login_Dashboard()
        {
            InitializeComponent();
            panelRegister.Visible = false;

            //LOGIN 
            btnLogin.Click += btnLogin_Click;
        }

        private void btnRegisterHere_Click(object sender, EventArgs e)
        {
            panelRegister.Visible = true;
            panelRegister.BringToFront();
        }

        private void btnLoginHere_Click(object sender, EventArgs e)
        {
            panelRegister.Visible = false;
        }

        //REGISTER CLICK.REGISTER CLICK.REGISTER CLICK.REGISTER CLICK.REGISTER CLICK.REGISTER CLICK.REGISTER CLICK.
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegisterFullName.Text) ||
                comboRegisterUserCategory.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtRegisterEmailAddress.Text))
            {
                MessageBox.Show("Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.RegisterUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FullName",
                        txtRegisterFullName.Text.Trim());

                    cmd.Parameters.AddWithValue("@UserType",
                        comboRegisterUserCategory.SelectedItem.ToString());

                    cmd.Parameters.AddWithValue("@ContactNumber",
                        string.IsNullOrWhiteSpace(txtRegisterContactNumber.Text)
                            ? (object)DBNull.Value
                            : txtRegisterContactNumber.Text.Trim());

                    cmd.Parameters.AddWithValue("@Email",
                        txtRegisterEmailAddress.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Account registered successfully!",
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.LOGIN CLICK.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtLoginEmailAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.LoginUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userID = Convert.ToInt32(reader["UserID"]);
                            string userCode = reader["UserCode"].ToString();
                            string fullName = reader["FullName"].ToString();
                            string userType = reader["UserType"].ToString();
                            string contactNumber = reader["ContactNumber"].ToString();
                            string userEmail = reader["Email"].ToString();

                            MessageBox.Show("Welcome, " + fullName + "!",
                                "Login Successful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            if (userType.Equals("Admin",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                Admin_Dashboard adminDashboard = new Admin_Dashboard(fullName);
                                adminDashboard.Show();
                            }
                            else
                            {
                                User_Dashboard userDashboard = new User_Dashboard(
                                    userID,
                                    fullName,
                                    contactNumber,
                                    userEmail,
                                    userType
                                );

                                userDashboard.Show();
                            }

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("No account found with that email address.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
