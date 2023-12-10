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
    public partial class userCategoriesPage : Form
    {
        public userCategoriesPage()
        {
            InitializeComponent();
        }

        private void assetsButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the assetsPage form
            assetsPage assetsForm = new assetsPage();

            // Show the assetsPage form
            assetsForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void taxesButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the taxesPage form
            taxesPage taxesForm = new taxesPage();

            // Show the taxesPage form
            taxesForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void portfolioManagementButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the PortfolioManagementPage form
            portfolioManagementPage portfolioForm = new portfolioManagementPage();

            // Show the PortfolioManagementPage form
            portfolioForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void regulatoryButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the RegulatoryPage form
            regulatoryPage regulatoryForm = new regulatoryPage();

            // Show the RegulatoryPage form
            regulatoryForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void operationalInsightsButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the OperationalInsightsPage form
            operationalInsightsPage insightsForm = new operationalInsightsPage();

            // Show the OperationalInsightsPage form
            insightsForm.Show();

            // Optionally, you can close the current form if needed
            this.Hide();
        }
    }
}
