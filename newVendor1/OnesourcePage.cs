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
    public partial class OnesourcePage : Form
    {
        public OnesourcePage()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf");
            //LINK TO THE PDF WEBSITE
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the ReutersPage form
            ReutersPage reutersForm = new ReutersPage();

            // Show the ReutersPage form
            reutersForm.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
