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
using System.Xml.Linq;

namespace ASS2database
{
    public partial class SupplierManager : Form
    {
        private int supplierID = 0;
        public SupplierManager()
        {
            InitializeComponent();
        }

        private void SupplierManager_Load(object sender, EventArgs e)
        {
            LoadSupplierData();
            ChangeButtonStatus(false);
        }
            // ================= LOAD =================
            private void LoadSupplierData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Supplier";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgSupplier.DataSource = table;
                }
            }

            // ================= VALIDATE =================
            private bool ValidateData(string name, string phone, string address)
            {
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Name cannot be empty");
                    txtName.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(phone))
                {
                    MessageBox.Show("Phone cannot be empty");
                    txtPhone.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(address))
                {
                    MessageBox.Show("Address cannot be empty");
                    txtAddress.Focus();
                    return false;
                }

                return true;
            }

            // ================= BUTTON =================
            private void ChangeButtonStatus(bool status)
            {
                btnUpdate.Enabled = status;
                btnDelete.Enabled = status;
                btnAdd.Enabled = !status;
            }

            // ================= CLEAR =================
            private void ClearData()
            {
                supplierID = 0;
                txtName.Text = "";
                txtPhone.Text = "";
                txtAddress.Text = "";
                ChangeButtonStatus(false);
            }

            // ================= ADD =================
            private void AddSupplier(string name, string phone, string address)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "INSERT INTO Supplier (SupplierName, Phone, Address) VALUES (@Name, @Phone, @Address)";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Add success");
                        LoadSupplierData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Add failed");
                    }
                }
            }

            // ================= UPDATE =================
            private void UpdateSupplier(int id, string name, string phone, string address)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "UPDATE Supplier SET SupplierName=@Name, Phone=@Phone, Address=@Address WHERE SupplierID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@ID", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Update success");
                        LoadSupplierData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed");
                    }
                }
            }

            // ================= DELETE =================
            private void DeleteSupplier()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM Supplier WHERE SupplierID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@ID", supplierID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadSupplierData();
                    ClearData();
                }
            }

            // ================= EVENTS =================

            // ================= CLICK GRID =================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateData(txtName.Text, txtPhone.Text, txtAddress.Text))
            {
                AddSupplier(txtName.Text, txtPhone.Text, txtAddress.Text);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateSupplier(supplierID, txtName.Text, txtPhone.Text, txtAddress.Text);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeleteSupplier();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgSupplier_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgSupplier.CurrentCell.RowIndex;

            if (index >= 0)
            {
                supplierID = Convert.ToInt32(dtgSupplier.Rows[index].Cells[0].Value);

                txtName.Text = dtgSupplier.Rows[index].Cells[1].Value.ToString();
                txtPhone.Text = dtgSupplier.Rows[index].Cells[2].Value.ToString();
                txtAddress.Text = dtgSupplier.Rows[index].Cells[3].Value.ToString();

                ChangeButtonStatus(true);
            }
        }
    }
    }

