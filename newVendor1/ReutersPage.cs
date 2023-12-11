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
    public partial class ReutersPage : Form
    {
        public ReutersPage()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            System.Diagnostics.Process.Start("https://tax.thomsonreuters.com/en");
             //LINK TO THE WEBSITE
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the taxesPage form
            taxesPage taxesForm = new taxesPage(this);

            // Show the taxesPage form
            taxesForm.Show();

            // Optionally, you can close the current form if needed
            this.Hide();
        }

        private void OnesourceButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the OnesourcePage form
            OnesourcePage onesourceForm = new OnesourcePage();

            // Show the OnesourcePage form
            onesourceForm.Show();
        }
    }
}
