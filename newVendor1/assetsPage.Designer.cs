namespace newVendor1
{
    partial class assetsPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(assetsPage));
            this.backButton = new System.Windows.Forms.Button();
            this.ibmButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(24, 25);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(75, 23);
            this.backButton.TabIndex = 0;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // ibmButton
            // 
            this.ibmButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ibmButton.BackgroundImage")));
            this.ibmButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ibmButton.Location = new System.Drawing.Point(315, 192);
            this.ibmButton.Name = "ibmButton";
            this.ibmButton.Size = new System.Drawing.Size(128, 61);
            this.ibmButton.TabIndex = 1;
            this.ibmButton.UseVisualStyleBackColor = true;
            this.ibmButton.Click += new System.EventHandler(this.ibmButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(226, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 80);
            this.label1.TabIndex = 5;
            this.label1.Text = "CITISOFT";
            // 
            // assetsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ibmButton);
            this.Controls.Add(this.backButton);
            this.Name = "assetsPage";
            this.Text = "assetsPage";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button ibmButton;
        private System.Windows.Forms.Label label1;
    }
}