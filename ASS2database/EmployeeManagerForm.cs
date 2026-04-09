using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASS2database
{
    public partial class EmployeeManagerForm : Form
    {
        private int employeeID;
        string employeePosition;
        public EmployeeManagerForm()
        {
            employeeID = 0;
            InitializeComponent();
            this.employeePosition = employeePosition;
        }

        private void EmployeeManagerForm_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();
            ChangeButtonStatus(false);
            InitializeComboBox();
        }
        public void InitializeComboBox()
        {
            cbAuthorityLevel.Items.Clear();
            cbAuthorityLevel.Items.AddRange(new object[]
            {
        "Admin",
        "Manager",
        "Sale"
            });
            cbAuthorityLevel.SelectedIndex = 0;
        }
        private void LoadEmployeeData()
        {
            SqlConnection connection = DatabaseConect.GetConnection();
            if (connection != null)
            {
                connection.Open();
                string sql = "SELECT * FROM Employee";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dtgEmployee.DataSource = table;
                connection.Close();
            }
        }
        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                MessageBox.Show("Employee Code cannot be empty");
                return false;
            }
            if (string.IsNullOrEmpty(txtEmployeeName.Text))
            {
                MessageBox.Show("Employee Name cannot be empty");
                return false;
            }
            if (string.IsNullOrEmpty(txtEmployeePosition.Text))
            {
                MessageBox.Show("Position cannot be empty");
                return false;
            }
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Username cannot be empty");
                return false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Password cannot be empty");
                return false;
            }

            return true;
        }
        private void ChangeButtonStatus(bool buttonStatus)

        {
            btnUpdate.Enabled = buttonStatus;
            btnDelete.Enabled = buttonStatus;
            btnClear.Enabled = buttonStatus;
            btnAdd.Enabled = !buttonStatus;
        }
        private void FlushEmployeeId()
        {
            //employeeID = 0;
            ChangeButtonStatus(false);
        }
        private void ClearData()
        {
            employeeID = 0;

            txtEmployeeCode.Text = "";
            txtEmployeeName.Text = "";
            txtEmployeePosition.Text = "";
            cbAuthorityLevel.SelectedIndex = 0;
            txtUsername.Text = "";
            txtPassword.Text = "";

            ChangeButtonStatus(false);
        }
        private void AddUser()
        {
            using (SqlConnection conn = DatabaseConect.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Employee
            (EmployeeCode, EmployeeName, Position, AuthorityLevel, Username, Password)
            VALUES (@Code, @Name, @Position, @Role, @User, @Pass)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Code", txtEmployeeCode.Text);
                cmd.Parameters.AddWithValue("@Name", txtEmployeeName.Text);
                cmd.Parameters.AddWithValue("@Position", txtEmployeePosition.Text);
                cmd.Parameters.AddWithValue("@Role", cbAuthorityLevel.Text);
                cmd.Parameters.AddWithValue("@User", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Add success");
                LoadEmployeeData();
                ClearData();
            }
        }
        private void ButtonOff()
        {
            btnAdd.FillColor = Color.Transparent;
            btnAdd.FillColor = Color.Transparent;
            
            btnUpdate.FillColor = Color.Transparent;
            btnUpdate.FillColor = Color.Transparent;

            btnDelete.FillColor = Color.Transparent;
            btnDelete.FillColor = Color.Transparent;

            btnClear.FillColor = Color.Transparent;
            btnClear.FillColor = Color.Transparent;

            btnBack.FillColor = Color.Transparent;
            btnBack.FillColor = Color.Transparent;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            // Get user input data
            if (ValidateData())
                AddUser();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnBack.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnBack.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            Close();
        }
        private void UpdateUser()
        {
            using (SqlConnection conn = DatabaseConect.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE Employee SET
                EmployeeCode=@Code,
                EmployeeName=@Name,
                Position=@Position,
                AuthorityLevel=@Role,
                Username=@User,
                Password=@Pass
                WHERE EmployeeID=@ID";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Code", txtEmployeeCode.Text);
                cmd.Parameters.AddWithValue("@Name", txtEmployeeName.Text);
                cmd.Parameters.AddWithValue("@Position", txtEmployeePosition.Text);
                cmd.Parameters.AddWithValue("@Role", cbAuthorityLevel.Text);
                cmd.Parameters.AddWithValue("@User", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);
                cmd.Parameters.AddWithValue("@ID", employeeID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Update success");
                LoadEmployeeData();
                ClearData();
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            if (ValidateData())
                UpdateUser();
        }
        private void DeleteUser(int employeeId)
        {
            DialogResult result = MessageBox.Show(
            "Do you want to delete this employee?",
            "Warning",
            MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseConect.GetConnection())
                {
                    conn.Open();

                    string sql = "DELETE FROM Employee WHERE EmployeeID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", employeeID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadEmployeeData();
                    ClearData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Do you want to delete this user",
                "Warning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeleteUser(employeeID);
            }
        }
        private void SearchUser(string search)
        {
            using (SqlConnection conn = DatabaseConect.GetConnection())
            {
                conn.Open();

                string query = @"SELECT * FROM Employee
            WHERE EmployeeName LIKE @search
            OR EmployeeCode LIKE @search
            OR Username LIKE @search";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dtgEmployee.DataSource = dt;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text;
            SearchUser(search);
        }

        private void dtgEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Get row index based on current cell
            int index = dtgEmployee.CurrentCell.RowIndex;

            // Check index (Must be >= 0 to be a valid data row)
            if (index != -1)
            {
                // Get the employeeID (index 0)
                employeeID = Convert.ToInt32(dtgEmployee.Rows[index].Cells[0].Value);

                // Enable update, delete buttons
                ChangeButtonStatus(true);

                // Fill data to textboxes
                txtEmployeeCode.Text = dtgEmployee.Rows[index].Cells[1].Value.ToString();
                txtEmployeeName.Text = dtgEmployee.Rows[index].Cells[2].Value.ToString();
                txtEmployeePosition.Text = dtgEmployee.Rows[index].Cells[3].Value.ToString();

                // Handle Role ComboBox
                string authorityLevel = dtgEmployee.Rows[index].Cells[4].Value.ToString();
                if (authorityLevel == "Admin")
                {
                    cbAuthorityLevel.SelectedIndex = 0;
                }
                else if (authorityLevel == "Warehouse Manager")
                {
                    cbAuthorityLevel.SelectedIndex = 1;
                }
                else if (authorityLevel == "Sale")
                {
                    cbAuthorityLevel.SelectedIndex = 2;
                }

                txtUsername.Text = dtgEmployee.Rows[index].Cells[5].Value.ToString();
                txtPassword.Text = dtgEmployee.Rows[index].Cells[6].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnClear.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnClear.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            ClearData();
        }
    }
    }

