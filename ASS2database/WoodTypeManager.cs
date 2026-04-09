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
    public partial class WoodTypeManager : Form
    {
        private int woodTypeID = 0;
        public WoodTypeManager()
        {
            InitializeComponent();
        }
            // ================= LOAD =================
            private void LoadWoodTypeData()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT * FROM WoodType";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgWoodType.DataSource = table;
                }
            }

            // ================= LOAD COMBOBOX =================
            private void LoadComboBox()
            {
                // Origin
                cbbOrigin.Items.Clear();
                cbbOrigin.Items.Add("Vietnam");
                cbbOrigin.Items.Add("USA");
                cbbOrigin.Items.Add("Laos");
                cbbOrigin.Items.Add("Thailand");

                // Cert
                cbbCert.Items.Clear();
                cbbCert.Items.Add("FSC");
                cbbCert.Items.Add("PEFC");
                cbbCert.Items.Add("None");

                cbbOrigin.DropDownStyle = ComboBoxStyle.DropDownList;
                cbbCert.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            // ================= VALIDATE =================
            private bool ValidateData(string name)
            {
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Wood name cannot be empty");
                    txtName.Focus();
                    return false;
                }

                if (cbbOrigin.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Origin");
                    return false;
                }

                if (cbbCert.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Certificate");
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
                woodTypeID = 0;
                txtName.Text = "";
                cbbOrigin.SelectedIndex = -1;
                cbbCert.SelectedIndex = -1;
                ChangeButtonStatus(false);
            }

            // ================= ADD =================
            private void AddWoodType(string name, string origin, string cert)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "INSERT INTO WoodType (WoodName, Origin, SustainabilityCert) VALUES (@Name, @Origin, @Cert)";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Origin", origin);
                    cmd.Parameters.AddWithValue("@Cert", cert);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Add success");
                        LoadWoodTypeData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Add failed");
                    }
                }
            }

            // ================= UPDATE =================
            private void UpdateWoodType(int id, string name, string origin, string cert)
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "UPDATE WoodType SET WoodName=@Name, Origin=@Origin, SustainabilityCert=@Cert WHERE WoodTypeID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Origin", origin);
                    cmd.Parameters.AddWithValue("@Cert", cert);
                    cmd.Parameters.AddWithValue("@ID", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Update success");
                        LoadWoodTypeData();
                        ClearData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed");
                    }
                }
            }

            // ================= DELETE =================
            private void DeleteWoodType()
            {
                using (SqlConnection connection = DatabaseConect.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM WoodType WHERE WoodTypeID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@ID", woodTypeID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Delete success");
                    LoadWoodTypeData();
                    ClearData();
                }
            }

            // ================= EVENTS =================

            private void btnDelete_Click(object sender, EventArgs e)
            {
                DeleteWoodType();
            }

            private void btnClear_Click(object sender, EventArgs e)
            {
                ClearData();
            }

            private void btnBack_Click(object sender, EventArgs e)
            {
                this.Close();
            }

            // ================= CLICK GRID =================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateData(txtName.Text))
            {
                AddWoodType(
                    txtName.Text,
                    cbbOrigin.SelectedItem.ToString(),
                    cbbCert.SelectedItem.ToString()
                );
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            UpdateWoodType(
                    woodTypeID,
                    txtName.Text,
                    cbbOrigin.SelectedItem.ToString(),
                    cbbCert.SelectedItem.ToString()
                );
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DeleteWoodType();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgWoodType_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = dtgWoodType.CurrentCell.RowIndex;

            if (index >= 0)
            {
                woodTypeID = Convert.ToInt32(dtgWoodType.Rows[index].Cells[0].Value);

                txtName.Text = dtgWoodType.Rows[index].Cells[1].Value.ToString();
                cbbOrigin.Text = dtgWoodType.Rows[index].Cells[2].Value.ToString();
                cbbCert.Text = dtgWoodType.Rows[index].Cells[3].Value.ToString();

                ChangeButtonStatus(true);
            }
        }

        private void WoodTypeManager_Load_1(object sender, EventArgs e)
        {
            LoadWoodTypeData();
            LoadComboBox();
            ChangeButtonStatus(false);
        }
    }
    }

