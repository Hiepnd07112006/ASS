using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace ASS2database
{
    public partial class AdminForm : Form
    {
        private Form activeform;
        public AdminForm()
        {
            InitializeComponent();
            TitelGroupBox.Text = " ";
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnEmployee.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnEmployee.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnEmployee.Text;
            OpenChildForm(new EmployeeManagerForm());
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnCustomer.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnCustomer.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnCustomer.Text;
            OpenChildForm(new CustomerManager());
        }

        private void btnFurniture_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnFurniture.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnFurniture.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnFurniture.Text;
            OpenChildForm(new FurnitureManager());
        }

        private void btnOder_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnOder.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnOder.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnOder.Text;
            OpenChildForm(new OderManager());
        }

        private void btnImpurt_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnImpurt.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnImpurt.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnImpurt.Text;
            OpenChildForm(new ImpurtManager());
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnPayment.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnPayment.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnPayment.Text;
            OpenChildForm(new PaymentManager());
        }

        private void btnSuppiler_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnSuppiler.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnSuppiler.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnSuppiler.Text;
            OpenChildForm(new SupplierManager());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnBack.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnBack.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnBack.Text;
            this.Close();
        }
        private void ButtonOff() 
        {
            btnEmployee.FillColor = Color.Transparent;
            btnEmployee.FillColor = Color.Transparent;

            btnCustomer.FillColor = Color.Transparent;
            btnCustomer.FillColor = Color.Transparent;

            btnFurniture.FillColor = Color.Transparent;
            btnFurniture.FillColor = Color.Transparent;

            btnOder.FillColor = Color.Transparent;
            btnOder.FillColor = Color.Transparent;

            btnImpurt.FillColor = Color.Transparent;
            btnImpurt.FillColor = Color.Transparent;

            btnPayment.FillColor = Color.Transparent;
            btnPayment.FillColor = Color.Transparent;

            btnSuppiler.FillColor = Color.Transparent;
            btnSuppiler.FillColor = Color.Transparent;

            btnCatagory.FillColor = Color.Transparent;
            btnCatagory.FillColor = Color.Transparent;

            btnWoodType.FillColor = Color.Transparent;
            btnWoodType.FillColor = Color.Transparent;

            btnDashBoard.FillColor = Color.Transparent;
            btnDashBoard.FillColor = Color.Transparent;

            btnBack.FillColor = Color.Transparent;
            btnBack.FillColor = Color.Transparent;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void btnMin_Click_1(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void OpenChildForm(Form childForm)
        {
            if (activeform != null)
                activeform.Close();

            activeform = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelDesktopPane.Controls.Clear();
            panelDesktopPane.Controls.Add(childForm);

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnCatagory_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnCatagory.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnCatagory.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnCatagory.Text;
            OpenChildForm(new CatagoryManager());
        }

        private void btnWoodType_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnWoodType.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnWoodType.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnWoodType.Text;
            OpenChildForm(new WoodTypeManager());
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnDashBoard.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnDashBoard.FillColor = Color.FromArgb(205, 170, 125); // 
            TitelGroupBox.Text = btnDashBoard.Text;
            OpenChildForm(new Dashboard());
        }
    }
}
