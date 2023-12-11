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
    public partial class navexGlobalPage : Form
    {
        public navexGlobalPage()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.navex.com/en-gb/");
            // LINK TO THE WEBSITE
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Create an instance of the RegulatoryPage form
            regulatoryPage regulatoryForm = new regulatoryPage(this);

            // Show the RegulatoryPage form
            regulatoryForm.Show();

            // Optionally, you can close the current form if needed
            this.Hide();
        }

        private void PolicyTechButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the PolicyTechPage form
            PolicyTechPage policyTechForm = new PolicyTechPage();

            // Show the PolicyTechPage form
            policyTechForm.Show();
        }
    }
}
