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

namespace ASS2database
{
    public partial class LoginForm : Form
    {
        private bool isDragging = false;
        private Point startPoint = new Point(0, 0);
        public LoginForm()
        {
            InitializeComponent();
            InitializeCombobox();
            guna2Panel5.MouseDown += guna2Panel5_MouseDown;
            guna2Panel5.MouseMove += guna2Panel5_MouseMove;
            guna2Panel5.MouseUp += guna2Panel5_MouseUp;
        }
        public void InitializeCombobox()
        {
            cbbRole.Items.Add("Admin");
            cbbRole.Items.Add("Manager");
            cbbRole.Items.Add("Sale");
            cbbRole.SelectedIndex = 0;
        }
        private bool Validatedata(string username, string password, string role)
        {
            bool isValid = true;

            if (username == null || username == string.Empty)
            {
                MessageBox.Show(
                    "Username cannot be blank",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                isValid = false;
                txtUsername.Focus();
            }
            else if (password == null || password == string.Empty)
            {
                MessageBox.Show(
                    "Password cannot be blank",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                isValid = false;
                txtPassword.Focus();
            }
            else if (role == null || role == string.Empty)
            {
                MessageBox.Show(
                    "No role selected",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                isValid = false;
                cbbRole.Focus();
            }
            return isValid;
        }
        private void RedirectPage(string selectedRole, int employeeId)
        {
            if (selectedRole != null)
            {
                this.Hide();
                // Redirect user based on role
                if (selectedRole == "Admin")
                {
                    AdminForm adminForm = new AdminForm();
                    this.Hide();
                    adminForm.ShowDialog();
                }
                else if (selectedRole == "Manager")
                {
                    ManagerForm ManagerForm = new ManagerForm();
                    this.Hide();
                    ManagerForm.ShowDialog();
                }
                else if (selectedRole == "Sale")
                {
                    SaleForm saleForm = new SaleForm();
                    this.Hide();
                    saleForm.ShowDialog();
                }
                Application.Restart();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string selectedRole = cbbRole.SelectedItem.ToString();
            bool isValid = Validatedata(username, password, selectedRole);
            if (isValid)
            {
                SqlConnection connection = DatabaseConect.GetConnection();
                if (connection != null)
                {
                    connection.Open();
                    string query = "SELECT EmployeeId, PasswordChanged FROM Employee WHERE Username = @username AND Password = @password AND AuthorityLevel = @role";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("Username", username);
                    command.Parameters.AddWithValue("Password", password);
                    command.Parameters.AddWithValue("Role", selectedRole);
                    SqlDataReader reader = command.ExecuteReader();
                    int employeeId = 0;
                    while (reader.Read())
                    {
                        employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                    }
                    if (employeeId > 0)
                    {
                        MessageBox.Show(
                            "Login successful",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        RedirectPage(selectedRole, employeeId);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid username, password, or role",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        ClearData();
                    }
                    connection.Close();
                }
            }

        }
        private void ClearData()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            cbbRole.SelectedIndex = 0;
            txtUsername.Focus();
        }

        private void LinkSingUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.ShowDialog();
            this.Hide();
        }

        private void cbShowpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowpassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string selectedRole = cbbRole.SelectedItem.ToString();
            bool isValid = Validatedata(username, password, selectedRole);
            if (isValid)
            {
                SqlConnection connection = DatabaseConect.GetConnection();
                if (connection != null)
                {
                    connection.Open();
                    string query = "SELECT EmployeeId FROM Employee WHERE Username = @username AND Password = @password AND AuthorityLevel = @role";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("Username", username);
                    command.Parameters.AddWithValue("Password", password);
                    command.Parameters.AddWithValue("Role", selectedRole);
                    SqlDataReader reader = command.ExecuteReader();
                    int employeeId = 0;
                    while (reader.Read())
                    {
                        employeeId = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                    }
                    if (employeeId > 0)
                    {
                        MessageBox.Show(
                            "Login successful",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        RedirectPage(selectedRole, employeeId);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid username, password, or role",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        ClearData();
                    }
                    connection.Close();
                }
            }
            }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel5_MouseUp(object sender, MouseEventArgs e)
        {
            
        }

        private void guna2Panel5_MouseDown(object sender, MouseEventArgs e)
        {
            
        }

        private void guna2Panel5_MouseMove(object sender, MouseEventArgs e)
        {
            
        }
    }
}
