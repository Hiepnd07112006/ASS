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
    public partial class OderManager : Form
    {
        private int orderID = 0;
        public OderManager()
        {
            InitializeComponent();
        }

        private void OderManager_Load(object sender, EventArgs e)
        {
            LoadOrderData();
            ChangeButtonStatus(false);
            InitializeComboBox();
        }
        public void InitializeComboBox()
        {
            cbbStatus.Items.Clear();
            cbbStatus.Items.AddRange(new object[]
            {
        "Pending",
        "Completed",
        "Cancelled"
            });
            cbbStatus.SelectedIndex = 0;
        }
        private void LoadOrderData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM [Order]";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgOder.DataSource = table;
                }
            }

            // VALIDATE
            private bool ValidateData(string totalAmount)
            {
            if (string.IsNullOrEmpty(totalAmount))
            {
                MessageBox.Show("TotalAmount cannot be empty");
                txtTotalAmount.Focus();
                return false;
            }

            decimal temp;
            if (!decimal.TryParse(totalAmount, out temp))
            {
                MessageBox.Show("TotalAmount must be number");
                txtTotalAmount.Focus();
                return false;
            }

            return true;
        }

            // BUTTON STATUS
            private void ChangeButtonStatus(bool status)
            {
                btnUpdate.Enabled = status;
                btnDelete.Enabled = status;
                btnAdd.Enabled = !status;
            }

            // CLEAR
            private void ClearData()
            {
                orderID = 0;
                txtTotalAmount.Text = "";
                txtCustomer.Text = string.Empty;
            txtEmployee.Text = string.Empty;
            cbbStatus.SelectedIndex = 0;
                dtpDate.Value = DateTime.Now;
                ChangeButtonStatus(false);
            }

        // ADD
        private void AddOrder(int customerID, int employeeID, string status, decimal total, DateTime date)
        {
            SqlConnection connection = DatabaseConect.GetConnection();

            if (connection != null)
            {
                connection.Open();

                string sql = "INSERT INTO [Order] (CustomerID, EmployeeID, OrderStatus, TotalAmount, OrderDate) " +
              "VALUES (@CustomerID, @EmployeeID, @OrderStatus, @Total, @Date)";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@OrderStatus", status);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Date", date);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Add success");
                    LoadOrderData();
                    ClearData();
                }
                else
                {
                    MessageBox.Show("Add failed");
                }

                connection.Close();
            }
        }

        // UPDATE
        private void UpdateOrder(int orderID, int customerID, int employeeID, string status, decimal total, DateTime date)
        {
            SqlConnection connection = DatabaseConect.GetConnection();

            if (connection != null)
            {
                connection.Open();

                string sql = "UPDATE [Order] SET " +
                 "CustomerID=@CustomerID, " +
                 "EmployeeID=@EmployeeID, " +
                 "OrderStatus=@OrderStatus, " +
                 "TotalAmount=@Total, " +
                 "OrderDate=@Date " +
                 "WHERE OrderID=@ID";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@OrderStatus", status);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@ID", orderID);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Update success");
                    LoadOrderData();
                    ClearData();
                }
                else
                {
                    MessageBox.Show("Update failed");
                }

                connection.Close();
            }
        }

        // DELETE
        private void DeleteOrder()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM [Order] WHERE OrderID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@ID", orderID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadOrderData();
                    ClearData();
                }
            }

            // CLICK GRID


            // BUTTON EVENTS


        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (ValidateData(txtTotalAmount.Text))
            {
                AddOrder(
                    Convert.ToInt32(txtCustomer.Text),
                    Convert.ToInt32(txtEmployee.Text),
                    cbbStatus.SelectedItem.ToString(),
                    decimal.Parse(txtTotalAmount.Text),
                    dtpDate.Value
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateOrder(
                orderID,
                Convert.ToInt32(txtCustomer.Text),
                Convert.ToInt32(txtEmployee.Text),
                cbbStatus.SelectedItem.ToString(),
                decimal.Parse(txtTotalAmount.Text),
                dtpDate.Value
            );
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeleteOrder();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgOder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgOder.CurrentCell.RowIndex;

            if (index >= 0)
            {
                orderID = Convert.ToInt32(dtgOder.Rows[index].Cells[0].Value);

                txtCustomer.Text = dtgOder.Rows[index].Cells[1].Value.ToString();
                txtEmployee.Text = dtgOder.Rows[index].Cells[2].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dtgOder.Rows[index].Cells[3].Value);
                cbbStatus.SelectedItem = dtgOder.Rows[index].Cells[4].Value.ToString();
                txtTotalAmount.Text = dtgOder.Rows[index].Cells[5].Value.ToString();
               

                ChangeButtonStatus(true);
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            if (orderID == 0)
            {
                MessageBox.Show("Please select an order!");
                return;
            }

            OrderDetail f = new OrderDetail(orderID);
            f.ShowDialog();
        }
    }
    }

