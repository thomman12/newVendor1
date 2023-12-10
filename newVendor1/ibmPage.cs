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

            assetsPage assetsForm = new assetsPage(this);

            // Show the assetsPage form
            assetsForm.Show();

            // Optionally, you can close the current form if needed
            this.Hide();


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.ibm.com/uk-en");
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void IbmMaximoButton_Click(object sender, EventArgs e)
        {
            // Hide the current form
            this.Hide();

            // Create an instance of the IbmMaximoPage form
            IbmMaximoPage ibmMaximoForm = new IbmMaximoPage();

            // Show the IbmMaximoPage form
            ibmMaximoForm.Show();
        }
    }
}
