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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            using (SqlConnection conn = DatabaseConect.GetConnection())
            {
                conn.Open();

                string query = @"
        SELECT 
            o.OrderID,
            c.CustomerName,
            e.EmployeeName,
            f.FurnitureName,
            od.Quantity,
            f.Price,
            (od.Quantity * f.Price) AS Total,
            p.PaymentMethod,
            p.PaymentStatus,
            o.OrderDate
        FROM [Order] o
        JOIN Customer c ON o.CustomerID = c.CustomerID
        JOIN Employee e ON o.EmployeeID = e.EmployeeID
        JOIN OrderDetail od ON o.OrderID = od.OrderID
        JOIN Furniture f ON od.FurnitureID = f.FurnitureID
        LEFT JOIN Payment p ON o.OrderID = p.OrderID
        ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDashboard.DataSource = dt;
            }
        }
    }
}
