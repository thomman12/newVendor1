namespace newVendor1
{
    partial class portfolioManagementPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(portfolioManagementPage));
            this.label1 = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.orionButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(247, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 80);
            this.label1.TabIndex = 3;
            this.label1.Text = "CITISOFT";
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(26, 28);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(75, 23);
            this.backButton.TabIndex = 4;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // orionButton
            // 
            this.orionButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("orionButton.BackgroundImage")));
            this.orionButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.orionButton.Location = new System.Drawing.Point(365, 199);
            this.orionButton.Name = "orionButton";
            this.orionButton.Size = new System.Drawing.Size(93, 65);
            this.orionButton.TabIndex = 5;
            this.orionButton.UseVisualStyleBackColor = true;
            this.orionButton.Click += new System.EventHandler(this.orionButton_Click);
            // 
            // portfolioManagementPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.orionButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "portfolioManagementPage";
            this.Text = "portfolioManagementPage";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button orionButton;
    }
}