
namespace FA_Module.Forms
{
    partial class AssetTypeControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelSearch;

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dgAssetTypes;

        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnNewSave;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAssetAccount;
        private System.Windows.Forms.Label lblDepAssetAccount;
        private System.Windows.Forms.Label lblDepCostAccount;
        private System.Windows.Forms.Label lblJournal;
        private System.Windows.Forms.Label lblDepPercent;
        private System.Windows.Forms.Label lblLifeMonths;
        private System.Windows.Forms.Label lblLifeYears;
        private System.Windows.Forms.Label lblMethod;

        private System.Windows.Forms.TextBox txtAssetTypeCode;
        private System.Windows.Forms.TextBox txtAssetTypeName;

        private System.Windows.Forms.ComboBox cmbAssetAccount;
        private System.Windows.Forms.ComboBox cmbDepreciationAssetAccount;
        private System.Windows.Forms.ComboBox cmbDepreciationCostAccount;
        private System.Windows.Forms.ComboBox cmbDepreciationJournal;
        private System.Windows.Forms.ComboBox cmbCalculationMethod;

        private System.Windows.Forms.NumericUpDown numDepreciation;
        private System.Windows.Forms.NumericUpDown numUsefulLifeMonths;
        private System.Windows.Forms.NumericUpDown numUsefulLifeYears;

        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteSave = new System.Windows.Forms.Button();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtAssetTypeCode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtAssetTypeName = new System.Windows.Forms.TextBox();
            this.lblAssetAccount = new System.Windows.Forms.Label();
            this.cmbAssetAccount = new System.Windows.Forms.ComboBox();
            this.lblDepAssetAccount = new System.Windows.Forms.Label();
            this.cmbDepreciationAssetAccount = new System.Windows.Forms.ComboBox();
            this.lblDepCostAccount = new System.Windows.Forms.Label();
            this.cmbDepreciationCostAccount = new System.Windows.Forms.ComboBox();
            this.lblJournal = new System.Windows.Forms.Label();
            this.cmbDepreciationJournal = new System.Windows.Forms.ComboBox();
            this.lblDepPercent = new System.Windows.Forms.Label();
            this.numDepreciation = new System.Windows.Forms.NumericUpDown();
            this.lblLifeMonths = new System.Windows.Forms.Label();
            this.numUsefulLifeMonths = new System.Windows.Forms.NumericUpDown();
            this.lblLifeYears = new System.Windows.Forms.Label();
            this.numUsefulLifeYears = new System.Windows.Forms.NumericUpDown();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbCalculationMethod = new System.Windows.Forms.ComboBox();
            this.btnNewSave = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgAssetTypes = new System.Windows.Forms.DataGridView();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulLifeMonths)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulLifeYears)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgAssetTypes)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.flowLayoutPanel1.Controls.Add(this.lblTitle);
            this.flowLayoutPanel1.Controls.Add(this.btnNew);
            this.flowLayoutPanel1.Controls.Add(this.btnView);
            this.flowLayoutPanel1.Controls.Add(this.btnEdit);
            this.flowLayoutPanel1.Controls.Add(this.btnDelete);
            this.flowLayoutPanel1.Controls.Add(this.btnRefresh);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10, 8, 5, 5);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1114, 50);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 2, 25, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(253, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Asset Type Management";
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnNew.Location = new System.Drawing.Point(291, 11);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(75, 28);
            this.btnNew.TabIndex = 1;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnView.Location = new System.Drawing.Point(372, 11);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 28);
            this.btnView.TabIndex = 2;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnEdit.Location = new System.Drawing.Point(453, 11);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 28);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnDelete.Location = new System.Drawing.Point(534, 11);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 28);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnRefresh.Location = new System.Drawing.Point(615, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 28);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnDeleteSave);
            this.panel1.Controls.Add(this.btnEditSave);
            this.panel1.Controls.Add(this.lblCode);
            this.panel1.Controls.Add(this.txtAssetTypeCode);
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Controls.Add(this.txtAssetTypeName);
            this.panel1.Controls.Add(this.lblAssetAccount);
            this.panel1.Controls.Add(this.cmbAssetAccount);
            this.panel1.Controls.Add(this.lblDepAssetAccount);
            this.panel1.Controls.Add(this.cmbDepreciationAssetAccount);
            this.panel1.Controls.Add(this.lblDepCostAccount);
            this.panel1.Controls.Add(this.cmbDepreciationCostAccount);
            this.panel1.Controls.Add(this.lblJournal);
            this.panel1.Controls.Add(this.cmbDepreciationJournal);
            this.panel1.Controls.Add(this.lblDepPercent);
            this.panel1.Controls.Add(this.numDepreciation);
            this.panel1.Controls.Add(this.lblLifeMonths);
            this.panel1.Controls.Add(this.numUsefulLifeMonths);
            this.panel1.Controls.Add(this.lblLifeYears);
            this.panel1.Controls.Add(this.numUsefulLifeYears);
            this.panel1.Controls.Add(this.lblMethod);
            this.panel1.Controls.Add(this.cmbCalculationMethod);
            this.panel1.Controls.Add(this.btnNewSave);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(420, 581);
            this.panel1.TabIndex = 1;
            // 
            // btnDeleteSave
            // 
            this.btnDeleteSave.Location = new System.Drawing.Point(310, 539);
            this.btnDeleteSave.Name = "btnDeleteSave";
            this.btnDeleteSave.Size = new System.Drawing.Size(80, 30);
            this.btnDeleteSave.TabIndex = 22;
            this.btnDeleteSave.Text = "Delete";
            this.btnDeleteSave.UseVisualStyleBackColor = true;
            this.btnDeleteSave.Visible = false;
            this.btnDeleteSave.Click += new System.EventHandler(this.btnDeleteSave_Click);
            // 
            // btnEditSave
            // 
            this.btnEditSave.Location = new System.Drawing.Point(310, 539);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(80, 30);
            this.btnEditSave.TabIndex = 21;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = true;
            this.btnEditSave.Visible = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(20, 20);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(150, 20);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Asset Type Code";
            // 
            // txtAssetTypeCode
            // 
            this.txtAssetTypeCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtAssetTypeCode.Location = new System.Drawing.Point(20, 42);
            this.txtAssetTypeCode.MaxLength = 10;
            this.txtAssetTypeCode.Name = "txtAssetTypeCode";
            this.txtAssetTypeCode.Size = new System.Drawing.Size(370, 22);
            this.txtAssetTypeCode.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblName.Location = new System.Drawing.Point(20, 75);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Asset Type Name";
            // 
            // txtAssetTypeName
            // 
            this.txtAssetTypeName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtAssetTypeName.Location = new System.Drawing.Point(20, 97);
            this.txtAssetTypeName.MaxLength = 30;
            this.txtAssetTypeName.Name = "txtAssetTypeName";
            this.txtAssetTypeName.Size = new System.Drawing.Size(370, 22);
            this.txtAssetTypeName.TabIndex = 3;
            // 
            // lblAssetAccount
            // 
            this.lblAssetAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAssetAccount.Location = new System.Drawing.Point(20, 130);
            this.lblAssetAccount.Name = "lblAssetAccount";
            this.lblAssetAccount.Size = new System.Drawing.Size(150, 20);
            this.lblAssetAccount.TabIndex = 4;
            this.lblAssetAccount.Text = "Asset Account";
            // 
            // cmbAssetAccount
            // 
            this.cmbAssetAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssetAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbAssetAccount.Location = new System.Drawing.Point(20, 152);
            this.cmbAssetAccount.Name = "cmbAssetAccount";
            this.cmbAssetAccount.Size = new System.Drawing.Size(370, 21);
            this.cmbAssetAccount.TabIndex = 5;
            // 
            // lblDepAssetAccount
            // 
            this.lblDepAssetAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDepAssetAccount.Location = new System.Drawing.Point(20, 185);
            this.lblDepAssetAccount.Name = "lblDepAssetAccount";
            this.lblDepAssetAccount.Size = new System.Drawing.Size(200, 20);
            this.lblDepAssetAccount.TabIndex = 6;
            this.lblDepAssetAccount.Text = "Depreciation Asset Account";
            // 
            // cmbDepreciationAssetAccount
            // 
            this.cmbDepreciationAssetAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepreciationAssetAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbDepreciationAssetAccount.Location = new System.Drawing.Point(20, 207);
            this.cmbDepreciationAssetAccount.Name = "cmbDepreciationAssetAccount";
            this.cmbDepreciationAssetAccount.Size = new System.Drawing.Size(370, 21);
            this.cmbDepreciationAssetAccount.TabIndex = 7;
            // 
            // lblDepCostAccount
            // 
            this.lblDepCostAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDepCostAccount.Location = new System.Drawing.Point(20, 240);
            this.lblDepCostAccount.Name = "lblDepCostAccount";
            this.lblDepCostAccount.Size = new System.Drawing.Size(200, 20);
            this.lblDepCostAccount.TabIndex = 8;
            this.lblDepCostAccount.Text = "Depreciation Cost Account";
            // 
            // cmbDepreciationCostAccount
            // 
            this.cmbDepreciationCostAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepreciationCostAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbDepreciationCostAccount.Location = new System.Drawing.Point(20, 262);
            this.cmbDepreciationCostAccount.Name = "cmbDepreciationCostAccount";
            this.cmbDepreciationCostAccount.Size = new System.Drawing.Size(370, 21);
            this.cmbDepreciationCostAccount.TabIndex = 9;
            // 
            // lblJournal
            // 
            this.lblJournal.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblJournal.Location = new System.Drawing.Point(20, 295);
            this.lblJournal.Name = "lblJournal";
            this.lblJournal.Size = new System.Drawing.Size(200, 20);
            this.lblJournal.TabIndex = 10;
            this.lblJournal.Text = "Depreciation Journal";
            // 
            // cmbDepreciationJournal
            // 
            this.cmbDepreciationJournal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepreciationJournal.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbDepreciationJournal.Location = new System.Drawing.Point(20, 317);
            this.cmbDepreciationJournal.Name = "cmbDepreciationJournal";
            this.cmbDepreciationJournal.Size = new System.Drawing.Size(370, 21);
            this.cmbDepreciationJournal.TabIndex = 11;
            // 
            // lblDepPercent
            // 
            this.lblDepPercent.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDepPercent.Location = new System.Drawing.Point(20, 350);
            this.lblDepPercent.Name = "lblDepPercent";
            this.lblDepPercent.Size = new System.Drawing.Size(200, 20);
            this.lblDepPercent.TabIndex = 12;
            this.lblDepPercent.Text = "Depreciation Percentage (%)";
            // 
            // numDepreciation
            // 
            this.numDepreciation.DecimalPlaces = 2;
            this.numDepreciation.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.numDepreciation.Location = new System.Drawing.Point(20, 372);
            this.numDepreciation.Name = "numDepreciation";
            this.numDepreciation.Size = new System.Drawing.Size(370, 22);
            this.numDepreciation.TabIndex = 13;
            // 
            // lblLifeMonths
            // 
            this.lblLifeMonths.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblLifeMonths.Location = new System.Drawing.Point(20, 405);
            this.lblLifeMonths.Name = "lblLifeMonths";
            this.lblLifeMonths.Size = new System.Drawing.Size(175, 20);
            this.lblLifeMonths.TabIndex = 14;
            this.lblLifeMonths.Text = "Useful Life (Months)";
            // 
            // numUsefulLifeMonths
            // 
            this.numUsefulLifeMonths.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.numUsefulLifeMonths.Location = new System.Drawing.Point(20, 427);
            this.numUsefulLifeMonths.Maximum = new decimal(new int[] {
            1200,
            0,
            0,
            0});
            this.numUsefulLifeMonths.Name = "numUsefulLifeMonths";
            this.numUsefulLifeMonths.Size = new System.Drawing.Size(175, 22);
            this.numUsefulLifeMonths.TabIndex = 15;
            // 
            // lblLifeYears
            // 
            this.lblLifeYears.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblLifeYears.Location = new System.Drawing.Point(215, 405);
            this.lblLifeYears.Name = "lblLifeYears";
            this.lblLifeYears.Size = new System.Drawing.Size(175, 20);
            this.lblLifeYears.TabIndex = 16;
            this.lblLifeYears.Text = "Useful Life (Years)";
            // 
            // numUsefulLifeYears
            // 
            this.numUsefulLifeYears.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.numUsefulLifeYears.Location = new System.Drawing.Point(215, 427);
            this.numUsefulLifeYears.Name = "numUsefulLifeYears";
            this.numUsefulLifeYears.Size = new System.Drawing.Size(175, 22);
            this.numUsefulLifeYears.TabIndex = 17;
            // 
            // lblMethod
            // 
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMethod.Location = new System.Drawing.Point(20, 460);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(200, 20);
            this.lblMethod.TabIndex = 18;
            this.lblMethod.Text = "Calculation Method";
            // 
            // cmbCalculationMethod
            // 
            this.cmbCalculationMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalculationMethod.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbCalculationMethod.Items.AddRange(new object[] {
            "Straight-Line",
            "Declining Balance",
            "Double Declining",
            "Units of Production",
            "Sum of Years\' Digits"});
            this.cmbCalculationMethod.Location = new System.Drawing.Point(20, 482);
            this.cmbCalculationMethod.Name = "cmbCalculationMethod";
            this.cmbCalculationMethod.Size = new System.Drawing.Size(370, 21);
            this.cmbCalculationMethod.TabIndex = 19;
            // 
            // btnNewSave
            // 
            this.btnNewSave.Location = new System.Drawing.Point(310, 539);
            this.btnNewSave.Name = "btnNewSave";
            this.btnNewSave.Size = new System.Drawing.Size(80, 30);
            this.btnNewSave.TabIndex = 20;
            this.btnNewSave.Text = "Save";
            this.btnNewSave.UseVisualStyleBackColor = true;
            this.btnNewSave.Visible = false;
            this.btnNewSave.Click += new System.EventHandler(this.btnNewSave_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dgAssetTypes);
            this.panel2.Controls.Add(this.panelSearch);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(420, 50);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(10);
            this.panel2.Size = new System.Drawing.Size(694, 581);
            this.panel2.TabIndex = 0;
            // 
            // dgAssetTypes
            // 
            this.dgAssetTypes.AllowUserToAddRows = false;
            this.dgAssetTypes.AllowUserToDeleteRows = false;
            this.dgAssetTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgAssetTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgAssetTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAssetTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgAssetTypes.Location = new System.Drawing.Point(10, 45);
            this.dgAssetTypes.MultiSelect = false;
            this.dgAssetTypes.Name = "dgAssetTypes";
            this.dgAssetTypes.ReadOnly = true;
            this.dgAssetTypes.RowHeadersVisible = false;
            this.dgAssetTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgAssetTypes.Size = new System.Drawing.Size(672, 524);
            this.dgAssetTypes.TabIndex = 0;
            this.dgAssetTypes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgAssetTypes_CellClick);
            // 
            // panelSearch
            // 
            this.panelSearch.BackColor = System.Drawing.Color.White;
            this.panelSearch.Controls.Add(this.lblListTitle);
            this.panelSearch.Controls.Add(this.textBox1);
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(10, 10);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(672, 35);
            this.panelSearch.TabIndex = 1;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListTitle.Location = new System.Drawing.Point(366, 10);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(31, 13);
            this.lblListTitle.TabIndex = 3;
            this.lblListTitle.Text = "Total";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.textBox1.Location = new System.Drawing.Point(10, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(250, 22);
            this.textBox1.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnSearch.Location = new System.Drawing.Point(270, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 26);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // AssetTypeControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "AssetTypeControl";
            this.Size = new System.Drawing.Size(1114, 631);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulLifeMonths)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulLifeYears)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgAssetTypes)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDeleteSave;
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.Label lblListTitle;
    }
}
