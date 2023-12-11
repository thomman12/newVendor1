using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace newVendor1
{
    public partial class orionPage : Form
    {
        public orionPage()
        {
            InitializeComponent();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the PortfolioManagementPage form
            portfolioManagementPage portfolioForm = new portfolioManagementPage(this);

            // Show the PortfolioManagementPage form
            portfolioForm.Show();

            // Optionally, you can close the current form if needed
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://orion.com/advisor-tech");
            //LINK TO THE WEBSITE
        }

        private void OrionConnectButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the OrionConnectPage form
            OrionConnectPage orionConnectPageForm = new OrionConnectPage();

            // Show the OrionConnectPage form
            orionConnectPageForm.Show();
        }
    }
}
