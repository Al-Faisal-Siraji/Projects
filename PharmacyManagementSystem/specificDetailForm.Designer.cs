namespace PharmacyManagementSystem
{
    partial class specificDetailForm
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
            this.dgvSpecificDetails = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecificDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSpecificDetails
            // 
            this.dgvSpecificDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpecificDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSpecificDetails.Location = new System.Drawing.Point(0, 0);
            this.dgvSpecificDetails.Name = "dgvSpecificDetails";
            this.dgvSpecificDetails.RowHeadersWidth = 51;
            this.dgvSpecificDetails.RowTemplate.Height = 24;
            this.dgvSpecificDetails.Size = new System.Drawing.Size(1306, 854);
            this.dgvSpecificDetails.TabIndex = 0;
            // 
            // specificDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1306, 854);
            this.Controls.Add(this.dgvSpecificDetails);
            this.Name = "specificDetailForm";
            this.Text = "specificDetailForm";
            this.Load += new System.EventHandler(this.specificDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecificDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSpecificDetails;
    }
}