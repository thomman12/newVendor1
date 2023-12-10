namespace newVendor1
{
    partial class userCategoriesPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.assetsButton = new System.Windows.Forms.Button();
            this.taxesButton = new System.Windows.Forms.Button();
            this.portfolioManagementButton = new System.Windows.Forms.Button();
            this.regulatoryButton = new System.Windows.Forms.Button();
            this.operationalInsightsButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(278, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(288, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "CITSOFT";
            // 
            // assetsButton
            // 
            this.assetsButton.Location = new System.Drawing.Point(127, 206);
            this.assetsButton.Name = "assetsButton";
            this.assetsButton.Size = new System.Drawing.Size(87, 42);
            this.assetsButton.TabIndex = 1;
            this.assetsButton.Text = "Assets";
            this.assetsButton.UseVisualStyleBackColor = true;
            this.assetsButton.Click += new System.EventHandler(this.assetsButton_Click);
            // 
            // taxesButton
            // 
            this.taxesButton.Location = new System.Drawing.Point(292, 206);
            this.taxesButton.Name = "taxesButton";
            this.taxesButton.Size = new System.Drawing.Size(87, 42);
            this.taxesButton.TabIndex = 2;
            this.taxesButton.Text = "Taxes";
            this.taxesButton.UseVisualStyleBackColor = true;
            this.taxesButton.Click += new System.EventHandler(this.taxesButton_Click);
            // 
            // portfolioManagementButton
            // 
            this.portfolioManagementButton.Location = new System.Drawing.Point(447, 206);
            this.portfolioManagementButton.Name = "portfolioManagementButton";
            this.portfolioManagementButton.Size = new System.Drawing.Size(107, 42);
            this.portfolioManagementButton.TabIndex = 3;
            this.portfolioManagementButton.Text = "Portfolio Management";
            this.portfolioManagementButton.UseVisualStyleBackColor = true;
            this.portfolioManagementButton.Click += new System.EventHandler(this.portfolioManagementButton_Click);
            // 
            // regulatoryButton
            // 
            this.regulatoryButton.Location = new System.Drawing.Point(616, 197);
            this.regulatoryButton.Name = "regulatoryButton";
            this.regulatoryButton.Size = new System.Drawing.Size(96, 42);
            this.regulatoryButton.TabIndex = 4;
            this.regulatoryButton.Text = "Regulatory";
            this.regulatoryButton.UseVisualStyleBackColor = true;
            this.regulatoryButton.Click += new System.EventHandler(this.regulatoryButton_Click);
            // 
            // operationalInsightsButton
            // 
            this.operationalInsightsButton.Location = new System.Drawing.Point(359, 320);
            this.operationalInsightsButton.Name = "operationalInsightsButton";
            this.operationalInsightsButton.Size = new System.Drawing.Size(118, 44);
            this.operationalInsightsButton.TabIndex = 5;
            this.operationalInsightsButton.Text = "Operational insights";
            this.operationalInsightsButton.UseVisualStyleBackColor = true;
            this.operationalInsightsButton.Click += new System.EventHandler(this.operationalInsightsButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(13, 13);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(75, 23);
            this.backButton.TabIndex = 6;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            // 
            // userCategoriesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.operationalInsightsButton);
            this.Controls.Add(this.regulatoryButton);
            this.Controls.Add(this.portfolioManagementButton);
            this.Controls.Add(this.taxesButton);
            this.Controls.Add(this.assetsButton);
            this.Controls.Add(this.label1);
            this.Name = "userCategoriesPage";
            this.Text = "userCategoriesPage";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button assetsButton;
        private System.Windows.Forms.Button taxesButton;
        private System.Windows.Forms.Button portfolioManagementButton;
        private System.Windows.Forms.Button regulatoryButton;
        private System.Windows.Forms.Button operationalInsightsButton;
        private System.Windows.Forms.Button backButton;
    }
}