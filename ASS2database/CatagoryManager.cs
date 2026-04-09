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
    public partial class CatagoryManager : Form
    {
        private int categoryID = 0;
        public CatagoryManager()
        {
            InitializeComponent();
        }

        private void CatagoryManager_Load(object sender, EventArgs e)
        {
            LoadCategoryData();
            ChangeButtonStatus(false);
        }
            // ================= LOAD =================
            private void LoadCategoryData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Category";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgCategory.DataSource = table;
                }
            }

            // ================= VALIDATE =================
            private bool ValidateData(string name)
            {
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Category Name cannot be empty");
                    txtName.Focus();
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
                categoryID = 0;
                txtName.Text = "";
                ChangeButtonStatus(false);
            }

            // ================= ADD =================
            private void AddCategory(string name)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "INSERT INTO Category (CategoryName) VALUES (@Name)";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Add success");
                        LoadCategoryData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Add failed");
                    }
                }
            }

            // ================= UPDATE =================
            private void UpdateCategory(int id, string name)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "UPDATE Category SET CategoryName=@Name WHERE CategoryID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@ID", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Update success");
                        LoadCategoryData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed");
                    }
                }
            }

            // ================= DELETE =================
            private void DeleteCategory()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM Category WHERE CategoryID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@ID", categoryID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadCategoryData();
                    ClearData();
                }
            }

            // ================= EVENTS =================

            // ================= CLICK GRID =================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateData(txtName.Text))
            {
                AddCategory(txtName.Text);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateCategory(categoryID, txtName.Text);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeleteCategory();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgCatagory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgCategory.CurrentCell.RowIndex;

            if (index >= 0)
            {
                categoryID = Convert.ToInt32(dtgCategory.Rows[index].Cells[0].Value);
                txtName.Text = dtgCategory.Rows[index].Cells[1].Value.ToString();

                ChangeButtonStatus(true);
            }
        }
    }
    }

