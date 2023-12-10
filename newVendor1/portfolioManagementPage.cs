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
    public partial class portfolioManagementPage : Form
    {
        private Form previousPage;

        public portfolioManagementPage()
        {
        }

        public portfolioManagementPage(Form prevPage)
        {
            InitializeComponent();
            previousPage = prevPage;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            if (previousPage is userMainPage)
            {
                userMainPage mainPage = (userMainPage)previousPage;
                mainPage.Show();
            }
            else if (previousPage is userCategoriesPage)
            {
                userCategoriesPage categoriesPage = (userCategoriesPage)previousPage;
                categoriesPage.Show();
            }

            this.Hide();
            // Close the current page after navigating backif (previousPage is userMainPage)
            if (previousPage is userMainPage)
            {
                userMainPage mainPage = (userMainPage)previousPage;
                mainPage.Show();
            }

            else if (previousPage is userCategoriesPage)
            {
                userCategoriesPage categoriesPage = (userCategoriesPage)previousPage;
                categoriesPage.Show();
            }

            this.Hide();
        }

        

        private void orionButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the OrionPage form
            orionPage orionForm = new orionPage();

            // Show the OrionPage form
            orionForm.Show();
        }
    }
}
