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
    public partial class ImpurtManager : Form
    {
        private int importID = 0;
        public ImpurtManager()
        {
            InitializeComponent();
        }
            
        private void LoadImportData()
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM Import";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dtgImport.DataSource = table;
            }
        }
        private bool ValidateData(string supplier, string employee, string total)
        {
            if (string.IsNullOrEmpty(supplier))
            {
                MessageBox.Show("SupplierID cannot be empty");
                txtSupplier.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(employee))
            {
                MessageBox.Show("EmployeeID cannot be empty");
                txtEmployee.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(total))
            {
                MessageBox.Show("TotalCost cannot be empty");
                txtTotal.Focus();
                return false;
            }

            decimal temp;
            if (!decimal.TryParse(total, out temp))
            {
                MessageBox.Show("TotalCost must be number");
                txtTotal.Focus();
                return false;
            }

            return true;
        }
        private void ChangeButtonStatus(bool status)
        {
            btnUpdate.Enabled = status;
            btnDelete.Enabled = status;
            btnAdd.Enabled = !status;
        }
        private void ClearData()
        {
            importID = 0;
            txtSupplier.Text = "";
            txtEmployee.Text = "";
            txtTotal.Text = "";
            dtpDate.Value = DateTime.Now;
            ChangeButtonStatus(false);
        }
        private void AddImport(int supplierID, int employeeID, decimal total, DateTime date)
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = "INSERT INTO Import (SupplierID, EmployeeID, TotalCost, ImportDate) " +
                             "VALUES (@SupplierID, @EmployeeID, @Total, @Date)";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Date", date);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Add success");
                    LoadImportData();
                    ClearData();
                }
                else
                {
                    MessageBox.Show("Add failed");
                }
            }
        }
        private void UpdateImport(int id, int supplierID, int employeeID, decimal total, DateTime date)
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = "UPDATE Import SET " +
                             "SupplierID=@SupplierID, " +
                             "EmployeeID=@EmployeeID, " +
                             "TotalCost=@Total, " +
                             "ImportDate=@Date " +
                             "WHERE ImportID=@ID";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@ID", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Update success");
                    LoadImportData();
                    ClearData();
                }
                else
                {
                    MessageBox.Show("Update failed");
                }
            }
        }
        private void DeleteImport()
        {
            using (SqlConnection connection = DatabaseConect.GetConnection())
            {
                connection.Open();

                string sql = "DELETE FROM Import WHERE ImportID=@ID";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@ID", importID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Delete success");
                LoadImportData();
                ClearData();
            }
        }

        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateData(txtSupplier.Text, txtEmployee.Text, txtTotal.Text))
            {
                AddImport(
                    Convert.ToInt32(txtSupplier.Text),
                    Convert.ToInt32(txtEmployee.Text),
                    decimal.Parse(txtTotal.Text),
                    dtpDate.Value
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateImport(
        importID,
        Convert.ToInt32(txtSupplier.Text),
        Convert.ToInt32(txtEmployee.Text),
        decimal.Parse(txtTotal.Text),
        dtpDate.Value
        );
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteImport();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgImport_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int index = dtgImport.CurrentCell.RowIndex;

            if (index >= 0)
            {
                importID = Convert.ToInt32(dtgImport.Rows[index].Cells[0].Value);

                txtSupplier.Text = dtgImport.Rows[index].Cells[1].Value.ToString();
                txtEmployee.Text = dtgImport.Rows[index].Cells[2].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dtgImport.Rows[index].Cells[3].Value);
                txtTotal.Text = dtgImport.Rows[index].Cells[4].Value.ToString();

                ChangeButtonStatus(true);
            }
        }

        private void dtgImport_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgImport.CurrentCell.RowIndex;

            if (index >= 0)
            {
                importID = Convert.ToInt32(dtgImport.Rows[index].Cells[0].Value);

                txtSupplier.Text = dtgImport.Rows[index].Cells[1].Value.ToString();
                txtEmployee.Text = dtgImport.Rows[index].Cells[2].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dtgImport.Rows[index].Cells[3].Value);
                txtTotal.Text = dtgImport.Rows[index].Cells[4].Value.ToString();

                ChangeButtonStatus(true);
            }
        }

        private void ImpurtManager_Load(object sender, EventArgs e)
        {
            LoadImportData();
            ChangeButtonStatus(false);
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            if (importID == 0)
            {
                MessageBox.Show("Please select Import first!");
                return;
            }

            ImpurtDetail f = new ImpurtDetail(importID);
            f.ShowDialog();
        }
    }
}
