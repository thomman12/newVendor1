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
    public partial class ibmPage : Form
    {
        public ibmPage()
        {
            InitializeComponent();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming 'categoriesPage' is the name of your categories page class
            userCategoriesPage categoriesForm = new userCategoriesPage(); // Create an instance of the categories page
            categoriesForm.Show(); // Show the categories page
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.ibm.com/uk-en");
        }
    }
}
