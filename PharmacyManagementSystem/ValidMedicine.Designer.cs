namespace PharmacyManagementSystem
{
    partial class ValidMedicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ValidMedicine));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvValidMedicine = new System.Windows.Forms.DataGridView();
            this.dgvMedId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMediName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBatchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMenuDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvExpDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPricePerUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCompany = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPricePerUnitBuying = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidMedicine)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.dgvValidMedicine, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1463, 853);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvValidMedicine
            // 
            this.dgvValidMedicine.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvValidMedicine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvMedId,
            this.dgvMediName,
            this.dgvBatchNo,
            this.dgvMenuDate,
            this.dgvExpDate,
            this.dgvQuantity,
            this.dgvPricePerUnit,
            this.dgvCompany,
            this.dgvPricePerUnitBuying,
            this.dgvCategory});
            this.dgvValidMedicine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvValidMedicine.Location = new System.Drawing.Point(734, 3);
            this.dgvValidMedicine.Name = "dgvValidMedicine";
            this.dgvValidMedicine.RowHeadersWidth = 51;
            this.dgvValidMedicine.RowTemplate.Height = 24;
            this.dgvValidMedicine.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvValidMedicine.Size = new System.Drawing.Size(726, 847);
            this.dgvValidMedicine.TabIndex = 3;
            // 
            // dgvMedId
            // 
            this.dgvMedId.DataPropertyName = "MedicineId";
            this.dgvMedId.HeaderText = "Medicine Reference No";
            this.dgvMedId.MinimumWidth = 6;
            this.dgvMedId.Name = "dgvMedId";
            this.dgvMedId.Width = 125;
            // 
            // dgvMediName
            // 
            this.dgvMediName.DataPropertyName = "Name";
            this.dgvMediName.HeaderText = "Medicine Name";
            this.dgvMediName.MinimumWidth = 6;
            this.dgvMediName.Name = "dgvMediName";
            this.dgvMediName.Width = 125;
            // 
            // dgvBatchNo
            // 
            this.dgvBatchNo.DataPropertyName = "BatchNumber";
            this.dgvBatchNo.HeaderText = "Medicine Batch No";
            this.dgvBatchNo.MinimumWidth = 6;
            this.dgvBatchNo.Name = "dgvBatchNo";
            this.dgvBatchNo.Width = 125;
            // 
            // dgvMenuDate
            // 
            this.dgvMenuDate.DataPropertyName = "mfDate";
            this.dgvMenuDate.HeaderText = "Menufactured Date";
            this.dgvMenuDate.MinimumWidth = 6;
            this.dgvMenuDate.Name = "dgvMenuDate";
            this.dgvMenuDate.Width = 125;
            // 
            // dgvExpDate
            // 
            this.dgvExpDate.DataPropertyName = "ExpDate";
            this.dgvExpDate.HeaderText = "Expiry Date";
            this.dgvExpDate.MinimumWidth = 6;
            this.dgvExpDate.Name = "dgvExpDate";
            this.dgvExpDate.Width = 125;
            // 
            // dgvQuantity
            // 
            this.dgvQuantity.DataPropertyName = "Quantity";
            this.dgvQuantity.HeaderText = "Quantity";
            this.dgvQuantity.MinimumWidth = 6;
            this.dgvQuantity.Name = "dgvQuantity";
            this.dgvQuantity.Width = 125;
            // 
            // dgvPricePerUnit
            // 
            this.dgvPricePerUnit.DataPropertyName = "PricePerUnit";
            this.dgvPricePerUnit.HeaderText = "Price Per Unit";
            this.dgvPricePerUnit.MinimumWidth = 6;
            this.dgvPricePerUnit.Name = "dgvPricePerUnit";
            this.dgvPricePerUnit.Width = 125;
            // 
            // dgvCompany
            // 
            this.dgvCompany.DataPropertyName = "CompanyId";
            this.dgvCompany.HeaderText = "Company Name";
            this.dgvCompany.MinimumWidth = 6;
            this.dgvCompany.Name = "dgvCompany";
            this.dgvCompany.Width = 140;
            // 
            // dgvPricePerUnitBuying
            // 
            this.dgvPricePerUnitBuying.DataPropertyName = "PricePerUnitBuying";
            this.dgvPricePerUnitBuying.HeaderText = "Price Per Unit Buying";
            this.dgvPricePerUnitBuying.MinimumWidth = 6;
            this.dgvPricePerUnitBuying.Name = "dgvPricePerUnitBuying";
            this.dgvPricePerUnitBuying.Width = 125;
            // 
            // dgvCategory
            // 
            this.dgvCategory.HeaderText = "Category";
            this.dgvCategory.MinimumWidth = 6;
            this.dgvCategory.Name = "dgvCategory";
            this.dgvCategory.Width = 150;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(725, 847);
            this.panel1.TabIndex = 0;
            // 
            // ValidMedicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1463, 853);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ValidMedicine";
            this.Text = "Valid Medicine";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ValidMedicine_FormClosed);
            this.Load += new System.EventHandler(this.ValidMedicine_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidMedicine)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvValidMedicine;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMedId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMediName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBatchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMenuDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvExpDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPricePerUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCompany;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPricePerUnitBuying;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCategory;
    }
}