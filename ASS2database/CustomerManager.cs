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
    public partial class CustomerManager : Form
    {
        private int CustomerID;
        public CustomerManager()
        {
            CustomerID=0;
            InitializeComponent();
        }
        private void LoadCustomerData()
        {
            SqlConnection connection = DatabaseConect.GetConnection();
            if (connection != null)
            {
                connection.Open();
                string sql = "SELECT * FROM Customer";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dtgCustomer.DataSource = table;
                connection.Close();
            }
        }
        private bool ValidateData(string name, string phone, string email, string address)
        {
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Customer Name cannot be empty");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Customer Phone cannot be empty");
                txtCustomerPhone.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Customer Email cannot be empty");
                txtCustomerEmail.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Customer Address cannot be empty");
                txtCustomerAddress.Focus();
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
        private void FlushCustomerId()
        {
            CustomerID = 0;
            ChangeButtonStatus(false);
        }

        private void CustomerManager_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
            ChangeButtonStatus(false);
            dtpDate.Value = DateTime.Now;
        }
        private void ClearData()
        {
            CustomerID = 0;

            txtCustomerName.Text = "";
            txtCustomerPhone.Text = "";
            txtCustomerEmail.Text = "";
            txtCustomerAddress.Text = "";
            dtpDate.Value = DateTime.Now;

            ChangeButtonStatus(false);
        }
        private void AddCustomer()
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO Customer 
                (CustomerName, CustomerPhone, CustomerEmail, CustomerAddress, CreatedDate)
                VALUES (@Name, @Phone, @Email, @Address, @Date)";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtCustomerEmail.Text);
                cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Add success");

                LoadCustomerData();
                ClearData();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateData(
                txtCustomerName.Text,
                txtCustomerPhone.Text,
                txtCustomerEmail.Text,
                txtCustomerAddress.Text))
            {
                AddCustomer();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void UpdateCustomer()
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Customer SET 
                CustomerName=@Name,
                CustomerPhone=@Phone,
                CustomerEmail=@Email,
                CustomerAddress=@Address,
                CreatedDate=@Date
                WHERE CustomerID=@ID";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtCustomerEmail.Text);
                cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value);
                cmd.Parameters.AddWithValue("@ID", CustomerID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Update success");

                LoadCustomerData();
                ClearData();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateCustomer();
        }
        private void DeleteCustomer()
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = "DELETE FROM Customer WHERE CustomerID=@ID";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@ID", CustomerID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Delete success");

                LoadCustomerData();
                ClearData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to delete?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                DeleteCustomer();
            }
        }
        private void SearchCustomer(string search)
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string query = @"SELECT * FROM Customer 
                WHERE CustomerName LIKE @search 
                OR CustomerPhone LIKE @search
                OR CustomerEmail LIKE @search
                OR CustomerAddress LIKE @search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");

                DataTable table = new DataTable();
                adapter.Fill(table);

                dtgCustomer.DataSource = table;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchCustomer(txtSearch.Text);
        }

        private void dtgCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgCustomer.CurrentCell.RowIndex;

            if (index >= 0)
            {
                CustomerID = Convert.ToInt32(dtgCustomer.Rows[index].Cells[0].Value);

                txtCustomerName.Text = dtgCustomer.Rows[index].Cells[1].Value.ToString();
                txtCustomerPhone.Text = dtgCustomer.Rows[index].Cells[2].Value.ToString();
                txtCustomerEmail.Text = dtgCustomer.Rows[index].Cells[3].Value.ToString();
                txtCustomerAddress.Text = dtgCustomer.Rows[index].Cells[4].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dtgCustomer.Rows[index].Cells[5].Value);

                ChangeButtonStatus(true);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
    }
}



