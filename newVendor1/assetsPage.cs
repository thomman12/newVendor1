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
    public partial class assetsPage : Form
    {
        private Form previousPage;

        public assetsPage()
        {
        }

        public assetsPage(Form prevPage)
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

        private void ibmButton_Click(object sender, EventArgs e)
        {
            ibmPage ibmForm = new ibmPage(); // Create an instance of ibmPage
            ibmForm.Show(); // Display the ibmPage
            this.Hide();
        }

       
    }
}
