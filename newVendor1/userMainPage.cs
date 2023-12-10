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
    
    public partial class userMainPage : Form
    {
        private AutoCompleteStringCollection autoCompleteSuggestions;


        public userMainPage()
        {
            InitializeComponent();

            InitializeAutoCompleteSuggestions();

            InitializeAutoCompleteSuggestions1();


        }


        private void InitializeAutoCompleteSuggestions()
        {
            autoCompleteSuggestions = new AutoCompleteStringCollection();

            autoCompleteSuggestions.AddRange(new string[]
            {
                "Assets",
                "Taxes",
                "Portfolio Management",
                "Operational Insights",
                "Regulatory"
                // Add more suggestions as needed
            });

            // Assign the custom AutoCompleteStringCollection to the TextBox
            searchTextBox.AutoCompleteCustomSource = autoCompleteSuggestions;
            searchTextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
            searchTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }



        private void searchButton_Click(object sender, EventArgs e)
        {
            // Get the entered search text
            string searchText = searchTextBox.Text.Trim();

            // Check if the search text is not empty
            if (!string.IsNullOrEmpty(searchText))
            {
                // Determine the category form name based on the search text
                string categoryFormName = GetCategoryFormName(searchText);

                if (!string.IsNullOrEmpty(categoryFormName))
                {
                    // Create an instance of the category form based on the search text
                    Form categoryForm = GetCategoryFormInstance(categoryFormName);

                    // Show the category form
                    categoryForm.Show();
                }
                else
                {
                    // Handle the case when the category is not found.

                    MessageBox.Show("Category not found!");
                }
            }
            else
            {
                // Display a message if the search text is empty
                MessageBox.Show("Please enter a search term.");
            }
        }

        private string GetCategoryFormName(string searchText)
        {
            switch (searchText.ToLower())
            {
                case "assets":
                    return "AssetsPage";
                case "taxes":
                    return "TaxesPage";
                case "portfolio management":
                    return "PortfolioManagementPage";
                case "operational insights":
                    return "OperationalInsightsPage";
                case "regulatory":
                    return "RegulatoryPage";
                default:
                    return null; // Category not found
            }
        }

        private Form GetCategoryFormInstance(string categoryFormName)
        {
            switch (categoryFormName)
            {
                case "AssetsPage":
                    return new assetsPage();
                case "TaxesPage":
                    return new taxesPage();
                case "PortfolioManagementPage":
                    return new portfolioManagementPage();
                case "OperationalInsightsPage":
                    return new operationalInsightsPage();
                case "RegulatoryPage":
                    return new regulatoryPage();
                default:
                    return null; // Category not found
            }
       
       }

        private void InitializeAutoCompleteSuggestions1()
        {
            autoCompleteSuggestions = new AutoCompleteStringCollection();

            autoCompleteSuggestions.AddRange(new string[]
            {
                "Assets",
                "Taxes",
                "Portfolio Management",
                "Operational Insights",
                "Regulatory"
                // Add more suggestions as needed
            });

            // Assign the custom AutoCompleteStringCollection to the TextBox
            searchTextBox.AutoCompleteCustomSource = autoCompleteSuggestions;
            searchTextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
            searchTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void UpdateAutoCompleteSuggestions(string currentText)
        {


            searchTextBox.AutoCompleteCustomSource = autoCompleteSuggestions;
        }

        private void categoriesButton_Click(object sender, EventArgs e)
        {
            userCategoriesPage categoriesPage = new userCategoriesPage();

            // Show the userCategoriesPage form
            categoriesPage.Show();
        }
    }
}
