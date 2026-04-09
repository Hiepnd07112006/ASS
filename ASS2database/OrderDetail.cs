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
    public partial class OrderDetail : Form
    {
        private int orderID;
        public OrderDetail(int id)
        {
            InitializeComponent();
            orderID = id;
            LoadOrderDetail();
        }
        private void LoadOrderDetail()
        {
            SqlConnection conn = DatabaseConect.GetConnection();
            conn.Open();

            string query = @"
    SELECT 
        od.OrderDetailID,
        f.FurnitureName,
        od.Quantity,
        f.Price,
        (od.Quantity * f.Price) AS Total
    FROM OrderDetail od
    JOIN Furniture f ON od.FurnitureID = f.FurnitureID
    WHERE od.OrderID = 1";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderID", orderID);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dtgOrderDetail.DataSource = dt;

            conn.Close();

        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            SqlConnection conn = DatabaseConect.GetConnection();
            conn.Open();

            // Update Payment Status
            string update = @"
        UPDATE Payment
        SET PaymentStatus = 'Completed',
            PaymentDate = GETDATE()
        WHERE OrderID = @OrderID";

            SqlCommand cmd = new SqlCommand(update, conn);
            cmd.Parameters.AddWithValue("@OrderID", orderID);
            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Payment Successful!");

            // Show Bill
            ShowBill();
        }
        private void ShowBill()
        {
            SqlConnection conn = DatabaseConect.GetConnection();
            conn.Open();

            string query = @"
        SELECT 
            o.OrderID,
            c.CustomerName,
            e.EmployeeName,
            o.OrderDate,
            o.TotalAmount,
            p.PaymentStatus
        FROM [Order] o
        JOIN Customer c ON o.CustomerID = c.CustomerID
        JOIN Employee e ON o.EmployeeID = e.EmployeeID
        JOIN Payment p ON o.OrderID = p.OrderID
        WHERE o.OrderID = @OrderID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderID", orderID);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string bill = "===== BILL =====\n";
                bill += "Order ID: " + reader["OrderID"] + "\n";
                bill += "Customer: " + reader["CustomerName"] + "\n";
                bill += "Employee: " + reader["EmployeeName"] + "\n";
                bill += "Date: " + reader["OrderDate"] + "\n";
                bill += "Total: " + reader["TotalAmount"] + "\n";
                bill += "Status: " + reader["PaymentStatus"] + "\n";

                MessageBox.Show(bill, "Invoice");
            }

            conn.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgOrderDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
