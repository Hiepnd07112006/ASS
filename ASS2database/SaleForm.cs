using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASS2database
{
    public partial class SaleForm : Form
    {
        private Form activeform;
        public SaleForm()
        {
            InitializeComponent();
        }
        private void ButtonOff()
        {
            btnCustomer.FillColor = Color.Transparent;
            btnCustomer.FillColor = Color.Transparent;

            btnFurniture.FillColor = Color.Transparent;
            btnFurniture.FillColor = Color.Transparent;

            btnOder.FillColor = Color.Transparent;
            btnOder.FillColor = Color.Transparent;

            btnBack.FillColor = Color.Transparent;
            btnBack.FillColor = Color.Transparent;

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

        private void btnMin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ButtonOff();
            btnBack.FillColor = Color.FromArgb(139, 94, 60);   // nâu đậm
            btnBack.FillColor = Color.FromArgb(205, 170, 125); // nâu sáng
            TitelGroupBox.Text = btnBack.Text;
            this.Close();
        }
    }
}
