namespace PharmacyManagementSystem
{
    partial class CustomerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerView));
            this.button4 = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnOrderPlace = new System.Windows.Forms.Button();
            this.btnGivenOrders = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightSkyBlue;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(880, 490);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(277, 60);
            this.button4.TabIndex = 7;
            this.button4.Text = "Log Out";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfile.Location = new System.Drawing.Point(880, 370);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(277, 68);
            this.btnProfile.TabIndex = 5;
            this.btnProfile.Text = "Update Profile";
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnOrderPlace
            // 
            this.btnOrderPlace.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOrderPlace.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderPlace.Location = new System.Drawing.Point(880, 138);
            this.btnOrderPlace.Name = "btnOrderPlace";
            this.btnOrderPlace.Size = new System.Drawing.Size(277, 70);
            this.btnOrderPlace.TabIndex = 4;
            this.btnOrderPlace.Text = "Place Order";
            this.btnOrderPlace.UseVisualStyleBackColor = false;
            this.btnOrderPlace.Click += new System.EventHandler(this.btnOrderPlace_Click);
            // 
            // btnGivenOrders
            // 
            this.btnGivenOrders.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnGivenOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGivenOrders.Location = new System.Drawing.Point(880, 263);
            this.btnGivenOrders.Name = "btnGivenOrders";
            this.btnGivenOrders.Size = new System.Drawing.Size(277, 70);
            this.btnGivenOrders.TabIndex = 8;
            this.btnGivenOrders.Text = "Given Orders";
            this.btnGivenOrders.UseVisualStyleBackColor = false;
            this.btnGivenOrders.Click += new System.EventHandler(this.btnGivenOrders_Click);
            // 
            // CustomerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1268, 810);
            this.Controls.Add(this.btnGivenOrders);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnOrderPlace);
            this.Name = "CustomerView";
            this.Text = "Customer View";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CustomerView_FormClosed);
            this.Load += new System.EventHandler(this.CustomerView_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnOrderPlace;
        private System.Windows.Forms.Button btnGivenOrders;
    }
}