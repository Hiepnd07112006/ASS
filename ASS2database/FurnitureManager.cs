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
    public partial class FurnitureManager : Form
    {
        private int furnitureID = 0;
        public FurnitureManager()
        {
            InitializeComponent();
        }


        private void FurnitureManager_Load(object sender, EventArgs e)
        {
            LoadFurnitureData();
            ChangeButtonStatus(false);
        }
        private void LoadFurnitureData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM Furniture";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgFurniture.DataSource = table;
                }
            }

            // VALIDATE
            private bool ValidateData(
                string name, string price, string quantity)
            {
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Name cannot be empty");
                    return false;
                }
                if (!decimal.TryParse(price, out _))
                {
                    MessageBox.Show("Price must be number");
                    return false;
                }
                if (!int.TryParse(quantity, out _))
                {
                    MessageBox.Show("Quantity must be number");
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
                furnitureID = 0;
                txtFurnitureName.Text = "";
                txtFurniturePrice.Text = "";
                numStock.Value = 0;
                txtDescription.Text = "";
                ChangeButtonStatus(false);
            }

            // ADD
            private void AddFurniture()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "INSERT INTO Furniture " +
                        "(CategoryID, WoodTypeID, FurnitureName, Price, StockQuantity, Description) " +
                        "VALUES (@CategoryID, @WoodTypeID, @Name, @Price, @Stock, @Description)";

                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@CategoryID", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@WoodTypeID", txtWoodType.Text);
                    cmd.Parameters.AddWithValue("@Name", txtFurnitureName.Text);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtFurniturePrice.Text));
                    cmd.Parameters.AddWithValue("@Stock", (int)numStock.Value);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Add success");
                    LoadFurnitureData();
                    ClearData();
                }
            }

            // UPDATE
            private void UpdateFurniture()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "UPDATE Furniture SET " +
                        "CategoryID=@CategoryID, " +
                        "WoodTypeID=@WoodTypeID, " +
                        "FurnitureName=@Name, " +
                        "Price=@Price, " +
                        "StockQuantity=@Stock, " +
                        "Description=@Description " +
                        "WHERE FurnitureID=@ID";

                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@CategoryID", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@WoodTypeID", txtWoodType.Text);
                    cmd.Parameters.AddWithValue("@Name", txtFurnitureName.Text);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtFurniturePrice.Text));
                    cmd.Parameters.AddWithValue("@Stock", (int)numStock.Value);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@ID", furnitureID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Update success");
                    LoadFurnitureData();
                    ClearData();
                }
            }

            // DELETE
            private void DeleteFurniture()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM Furniture WHERE FurnitureID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@ID", furnitureID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadFurnitureData();
                    ClearData();
                }
            }

            // CLICK GRID

            // BUTTON EVENTS

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (ValidateData(txtFurnitureName.Text, txtFurniturePrice.Text, numStock.Value.ToString()))
            {
                AddFurniture();
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            UpdateFurniture();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeleteFurniture();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgFurniture_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgFurniture.CurrentCell.RowIndex;

            if (index >= 0)
            {
                furnitureID = Convert.ToInt32(dtgFurniture.Rows[index].Cells[0].Value);

                txtCategory.Text = dtgFurniture.Rows[index].Cells[1].Value.ToString();
                txtWoodType.Text = dtgFurniture.Rows[index].Cells[2].Value.ToString();
                txtFurnitureName.Text = dtgFurniture.Rows[index].Cells[3].Value.ToString();
                txtFurniturePrice.Text = dtgFurniture.Rows[index].Cells[4].Value.ToString();
                numStock.Value = Convert.ToInt32(dtgFurniture.Rows[index].Cells[5].Value);
                txtDescription.Text = dtgFurniture.Rows[index].Cells[6].Value.ToString();

                ChangeButtonStatus(true);
            }
        }
    }
    }
    
