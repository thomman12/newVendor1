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
            assetsPage assetsForm = new assetsPage(this);

            // Show the assetsPage form
            assetsForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void taxesButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the taxesPage form
            taxesPage taxesForm = new taxesPage(this);

            // Show the taxesPage form
            taxesForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void portfolioManagementButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the PortfolioManagementPage form
            portfolioManagementPage portfolioForm = new portfolioManagementPage(this);

            // Show the PortfolioManagementPage form
            portfolioForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void regulatoryButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the RegulatoryPage form
            regulatoryPage regulatoryForm = new regulatoryPage(this);

            // Show the RegulatoryPage form
            regulatoryForm.Show();

            // Optionally, you can close the current form if needed
             this.Hide();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming you're in a different form and want to go back to userMainPage
            userMainPage mainPage = new userMainPage();

            // Show the userMainPage form
            mainPage.Show();

            // Close the current form (optional, if needed)
            this.Hide();
        }

        private void userCategoriesPage_Load(object sender, EventArgs e)
        {

        }
    }
}
