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
    public partial class ImpurtDetail : Form
    {
        private int importID;
        private SqlConnection conn;
        public ImpurtDetail(int id)
        {
            InitializeComponent();
            importID = id;
            conn = DatabaseConect.GetConnection();
        }
        private void LoadImportDetail()
        {
            using (SqlConnection conn = DatabaseConect.GetConnection())
            {
                conn.Open();

                MessageBox.Show("ImportID = " + importID); // debug

                string query = @"
        SELECT 
            d.ImportDetailID,
            ISNULL(f.FurnitureName, 'Unknown') AS FurnitureName,
            d.Quantity,
            d.Cost,
            (d.Quantity * d.Cost) AS Total
        FROM ImportDetail d
        LEFT JOIN Furniture f ON d.FurnitureID = f.FurnitureID
        WHERE d.ImportID = @ImportID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ImportID", importID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvImportDetail.DataSource = dt;

                MessageBox.Show("Rows = " + dt.Rows.Count); // debug
            }
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            ShowBillImport();        // bảng bên phải + message
            LoadImportDetailBill();
        } // bảng chi tiết
        private void ShowBillImport()
        {
            SqlConnection conn = DatabaseConect.GetConnection();
            conn.Open();

            string query = @"
    SELECT 
        i.ImportID,
        s.SupplierName,
        e.EmployeeName,
        i.ImportDate,
        i.TotalCost
    FROM Import i
    JOIN Supplier s ON i.SupplierID = s.SupplierID
    JOIN Employee e ON i.EmployeeID = e.EmployeeID
    WHERE i.ImportID = @ImportID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ImportID", importID);

            // 👉 ĐỔ DATA vào DataGridView bên phải
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDetail.DataSource = dt; // ⚠️ bảng bên phải

            // 👉 HIỆN MESSAGE BOX
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                string bill = "===== IMPORT BILL =====\n";
                bill += "Import ID: " + row["ImportID"] + "\n";
                bill += "Supplier: " + row["SupplierName"] + "\n";
                bill += "Employee: " + row["EmployeeName"] + "\n";
                bill += "Date: " + row["ImportDate"] + "\n";
                bill += "Total: " + row["TotalCost"] + "\n";

                MessageBox.Show(bill, "Import Invoice");
            }

            conn.Close();
        }
        private void LoadImportDetailBill()
        {
            SqlConnection conn = DatabaseConect.GetConnection();
            conn.Open();

            string query = @"
        SELECT 
            f.FurnitureName,
            d.Quantity,
            d.Cost,
            (d.Quantity * d.Cost) AS Total
        FROM ImportDetail d
        JOIN Furniture f ON d.FurnitureID = f.FurnitureID
        WHERE d.ImportID = @ImportID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ImportID", importID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvImportDetail.DataSource = dt; // bảng còn lại

            conn.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ImpurtDetail_Load(object sender, EventArgs e)
        {
            LoadImportDetail();
        }
    }
}
