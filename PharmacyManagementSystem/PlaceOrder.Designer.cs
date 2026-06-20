namespace PharmacyManagementSystem
{
    partial class PlaceOrder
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
            this.btnSave = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dtpExp = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtRefNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPricePerUnit = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.rbtnUpay = new System.Windows.Forms.RadioButton();
            this.rbtnRocket = new System.Windows.Forms.RadioButton();
            this.rbtnBikash = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpOrder = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtBatchNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnR = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvMedicineInfo = new System.Windows.Forms.DataGridView();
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
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicineInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(243, 9);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(181, 56);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Place Order";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(425, 15);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 38);
            this.label12.TabIndex = 5;
            this.label12.Text = "list";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(262, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Medicine ";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 745);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(715, 74);
            this.panel3.TabIndex = 4;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnSave);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(724, 745);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(594, 74);
            this.panel4.TabIndex = 5;
            // 
            // dtpExp
            // 
            this.dtpExp.Location = new System.Drawing.Point(186, 628);
            this.dtpExp.Name = "dtpExp";
            this.dtpExp.Size = new System.Drawing.Size(387, 22);
            this.dtpExp.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(45, 628);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(120, 22);
            this.label11.TabIndex = 18;
            this.label11.Text = "Expery Date";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(186, 553);
            this.txtCategory.Multiline = true;
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.ReadOnly = true;
            this.txtCategory.Size = new System.Drawing.Size(387, 49);
            this.txtCategory.TabIndex = 17;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtRefNo);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtPricePerUnit);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.dtpExp);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtCategory);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtCompany);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txtQuantity);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.dtpOrder);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txtBatchNo);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(724, 53);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(594, 686);
            this.panel2.TabIndex = 3;
            // 
            // txtRefNo
            // 
            this.txtRefNo.Location = new System.Drawing.Point(181, 11);
            this.txtRefNo.Multiline = true;
            this.txtRefNo.Name = "txtRefNo";
            this.txtRefNo.ReadOnly = true;
            this.txtRefNo.Size = new System.Drawing.Size(387, 46);
            this.txtRefNo.TabIndex = 25;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(5, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(170, 25);
            this.label8.TabIndex = 24;
            this.label8.Text = "Medicine Ref No";
            // 
            // txtPricePerUnit
            // 
            this.txtPricePerUnit.Location = new System.Drawing.Point(186, 316);
            this.txtPricePerUnit.Multiline = true;
            this.txtPricePerUnit.Name = "txtPricePerUnit";
            this.txtPricePerUnit.ReadOnly = true;
            this.txtPricePerUnit.Size = new System.Drawing.Size(387, 47);
            this.txtPricePerUnit.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(9, 335);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 25);
            this.label7.TabIndex = 22;
            this.label7.Text = "Price Per Unit";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.rbtnUpay);
            this.panel5.Controls.Add(this.rbtnRocket);
            this.panel5.Controls.Add(this.rbtnBikash);
            this.panel5.Location = new System.Drawing.Point(186, 387);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(387, 46);
            this.panel5.TabIndex = 21;
            // 
            // rbtnUpay
            // 
            this.rbtnUpay.AutoSize = true;
            this.rbtnUpay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnUpay.Location = new System.Drawing.Point(287, 13);
            this.rbtnUpay.Name = "rbtnUpay";
            this.rbtnUpay.Size = new System.Drawing.Size(72, 24);
            this.rbtnUpay.TabIndex = 2;
            this.rbtnUpay.TabStop = true;
            this.rbtnUpay.Text = "Upay";
            this.rbtnUpay.UseVisualStyleBackColor = true;
            // 
            // rbtnRocket
            // 
            this.rbtnRocket.AutoSize = true;
            this.rbtnRocket.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnRocket.Location = new System.Drawing.Point(150, 13);
            this.rbtnRocket.Name = "rbtnRocket";
            this.rbtnRocket.Size = new System.Drawing.Size(88, 24);
            this.rbtnRocket.TabIndex = 1;
            this.rbtnRocket.TabStop = true;
            this.rbtnRocket.Text = "Rocket";
            this.rbtnRocket.UseVisualStyleBackColor = true;
            // 
            // rbtnBikash
            // 
            this.rbtnBikash.AutoSize = true;
            this.rbtnBikash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnBikash.Location = new System.Drawing.Point(21, 13);
            this.rbtnBikash.Name = "rbtnBikash";
            this.rbtnBikash.Size = new System.Drawing.Size(82, 24);
            this.rbtnBikash.TabIndex = 0;
            this.rbtnBikash.TabStop = true;
            this.rbtnBikash.Text = "Bkash";
            this.rbtnBikash.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 408);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(174, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = "Payment Method";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(65, 568);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 25);
            this.label10.TabIndex = 16;
            this.label10.Text = "Category";
            // 
            // txtCompany
            // 
            this.txtCompany.Location = new System.Drawing.Point(186, 473);
            this.txtCompany.Multiline = true;
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.ReadOnly = true;
            this.txtCompany.Size = new System.Drawing.Size(387, 42);
            this.txtCompany.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(9, 490);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(166, 25);
            this.label9.TabIndex = 14;
            this.label9.Text = "Company Name";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(186, 245);
            this.txtQuantity.Multiline = true;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(387, 47);
            this.txtQuantity.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(51, 256);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 25);
            this.label6.TabIndex = 8;
            this.label6.Text = "Quantity";
            // 
            // dtpOrder
            // 
            this.dtpOrder.Location = new System.Drawing.Point(186, 207);
            this.dtpOrder.Name = "dtpOrder";
            this.dtpOrder.Size = new System.Drawing.Size(387, 22);
            this.dtpOrder.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(26, 205);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 25);
            this.label5.TabIndex = 6;
            this.label5.Text = "Order Date";
            // 
            // txtBatchNo
            // 
            this.txtBatchNo.Location = new System.Drawing.Point(181, 130);
            this.txtBatchNo.Multiline = true;
            this.txtBatchNo.Name = "txtBatchNo";
            this.txtBatchNo.ReadOnly = true;
            this.txtBatchNo.Size = new System.Drawing.Size(387, 46);
            this.txtBatchNo.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Batch No";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(181, 63);
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(387, 46);
            this.txtName.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(4, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Medicine Name";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.PowderBlue;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 600F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.dgvMedicineInfo, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1321, 842);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.btnSearch, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtSearch, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnR, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(715, 44);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(103, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(94, 38);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search\r\n";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(203, 3);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(509, 38);
            this.txtSearch.TabIndex = 2;
            // 
            // btnR
            // 
            this.btnR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnR.Location = new System.Drawing.Point(3, 3);
            this.btnR.Name = "btnR";
            this.btnR.Size = new System.Drawing.Size(94, 38);
            this.btnR.TabIndex = 0;
            this.btnR.Text = "Refresh";
            this.btnR.UseVisualStyleBackColor = true;
            this.btnR.Click += new System.EventHandler(this.btnR_Click);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(724, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(594, 44);
            this.panel1.TabIndex = 1;
            // 
            // dgvMedicineInfo
            // 
            this.dgvMedicineInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicineInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.dgvMedicineInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMedicineInfo.Location = new System.Drawing.Point(3, 53);
            this.dgvMedicineInfo.Name = "dgvMedicineInfo";
            this.dgvMedicineInfo.RowHeadersWidth = 51;
            this.dgvMedicineInfo.RowTemplate.Height = 24;
            this.dgvMedicineInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicineInfo.Size = new System.Drawing.Size(715, 686);
            this.dgvMedicineInfo.TabIndex = 2;
            this.dgvMedicineInfo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicineInfo_CellDoubleClick);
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
            this.dgvCompany.DataPropertyName = "CompanyTitle";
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
            this.dgvCategory.DataPropertyName = "CategoryTitle";
            this.dgvCategory.HeaderText = "Category";
            this.dgvCategory.MinimumWidth = 6;
            this.dgvCategory.Name = "dgvCategory";
            this.dgvCategory.Width = 140;
            // 
            // PlaceOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1321, 842);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "PlaceOrder";
            this.Text = "Place Order";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PlaceOrder_FormClosed);
            this.Load += new System.EventHandler(this.PlaceOrder_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicineInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DateTimePicker dtpExp;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpOrder;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtBatchNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnR;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvMedicineInfo;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbtnUpay;
        private System.Windows.Forms.RadioButton rbtnRocket;
        private System.Windows.Forms.RadioButton rbtnBikash;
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
        private System.Windows.Forms.TextBox txtPricePerUnit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtRefNo;
        private System.Windows.Forms.Label label8;
    }
}