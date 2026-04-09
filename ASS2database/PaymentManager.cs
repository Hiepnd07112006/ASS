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
    public partial class PaymentManager : Form
    {
        private int paymentID = 0;
        public PaymentManager()
        {
            InitializeComponent();
        }

        private void PaymentManager_Load(object sender, EventArgs e)
        {
            LoadPaymentData();
            ChangeButtonStatus(false);

            // ComboBox Status
            cbStatus.Items.Add("Pending");
            cbStatus.Items.Add("Completed");
            cbStatus.Items.Add("Failed");
        }
            // ================= LOAD DATA =================
            private void LoadPaymentData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Payment";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgPayment.DataSource = table;
                }
            }

            // ================= VALIDATE =================
            private bool ValidateData(string orderID, string method, string status)
            {
                if (string.IsNullOrEmpty(orderID))
                {
                    MessageBox.Show("OrderID cannot be empty");
                    txtOrderID.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(method))
                {
                    MessageBox.Show("Payment Method cannot be empty");
                    txtMethod.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(status))
                {
                    MessageBox.Show("Status cannot be empty");
                    cbStatus.Focus();
                    return false;
                }

                int temp;
                if (!int.TryParse(orderID, out temp))
                {
                    MessageBox.Show("OrderID must be number");
                    return false;
                }

                return true;
            }

            // ================= BUTTON STATE =================
            private void ChangeButtonStatus(bool status)
            {
                btnUpdate.Enabled = status;
                btnDelete.Enabled = status;
            }

            // ================= CLEAR =================
            private void ClearData()
            {
                paymentID = 0;
                txtOrderID.Text = "";
                txtMethod.Text = "";
                cbStatus.Text = "";
                dtpDate.Value = DateTime.Now;
                ChangeButtonStatus(false);
            }

            // ================= ADD =================
            //private void AddPayment(int orderID, string method, string status, DateTime date)
            //{
            //    using (SqlConnection connection = DatabaseConect.GetConnection())
            //    {
            //        connection.Open();

            //        string sql = "INSERT INTO Payment (OrderID, PaymentDate, PaymentMethod, PaymentStatus) " +
            //                     "VALUES (@OrderID, @Date, @Method, @Status)";

            //        SqlCommand cmd = new SqlCommand(sql, connection);

            //        cmd.Parameters.AddWithValue("@OrderID", orderID);
            //        cmd.Parameters.AddWithValue("@Date", date);
            //        cmd.Parameters.AddWithValue("@Method", method);
            //        cmd.Parameters.AddWithValue("@Status", status);

            //        int result = cmd.ExecuteNonQuery();

            //        if (result > 0)
            //        {
            //            MessageBox.Show("Add success");
            //            LoadPaymentData();
            //            ClearData();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Add failed");
            //        }
            //    }
            //}

            // ================= UPDATE =================
            private void UpdatePayment(int id, int orderID, string method, string status, DateTime date)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "UPDATE Payment SET " +
                                 "OrderID=@OrderID, " +
                                 "PaymentDate=@Date, " +
                                 "PaymentMethod=@Method, " +
                                 "PaymentStatus=@Status " +
                                 "WHERE PaymentID=@ID";

                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@OrderID", orderID);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Method", method);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ID", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Update success");
                        LoadPaymentData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed");
                    }
                }
            }

            // ================= DELETE =================
            private void DeletePayment()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM Payment WHERE PaymentID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@ID", paymentID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadPaymentData();
                    ClearData();
                }
            }

            // ================= EVENTS =================




            // ================= CLICK GRID =================

        //private void btnAdd_Click_1(object sender, EventArgs e)
        //{
        //    if (ValidateData(txtOrderID.Text, txtMethod.Text, cbStatus.Text))
        //    {
        //        AddPayment(
        //            Convert.ToInt32(txtOrderID.Text),
        //            txtMethod.Text,
        //            cbStatus.Text,
        //            dtpDate.Value
        //        );
        //    }
        //}

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            UpdatePayment(
                    paymentID,
                    Convert.ToInt32(txtOrderID.Text),
                    txtMethod.Text,
                    cbStatus.Text,
                    dtpDate.Value
                );
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeletePayment();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgPayment_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgPayment.CurrentCell.RowIndex;

            if (index >= 0)
            {
                paymentID = Convert.ToInt32(dtgPayment.Rows[index].Cells[0].Value);

                txtOrderID.Text = dtgPayment.Rows[index].Cells[1].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dtgPayment.Rows[index].Cells[2].Value);
                txtMethod.Text = dtgPayment.Rows[index].Cells[3].Value.ToString();
                cbStatus.Text = dtgPayment.Rows[index].Cells[4].Value.ToString();

                ChangeButtonStatus(true);
            }
        }
    }
    }

