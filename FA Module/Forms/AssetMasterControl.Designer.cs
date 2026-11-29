
namespace FA_Module.Forms
{
    partial class AssetMasterControl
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
        private System.Windows.Forms.DataGridView dgAssets;

        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnNewSave;

        private System.Windows.Forms.Label lblTitle;

        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gbDepreciationInformation = new System.Windows.Forms.GroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.numAccDepreciation = new System.Windows.Forms.NumericUpDown();
            this.label21 = new System.Windows.Forms.Label();
            this.txtCalculationMethod = new System.Windows.Forms.TextBox();
            this.txtDepreciationJournal = new System.Windows.Forms.TextBox();
            this.numDepreciationAmount = new System.Windows.Forms.NumericUpDown();
            this.label20 = new System.Windows.Forms.Label();
            this.numUsefulMonths = new System.Windows.Forms.NumericUpDown();
            this.numUsefulYears = new System.Windows.Forms.NumericUpDown();
            this.lblUsefulMonths = new System.Windows.Forms.Label();
            this.lblUsefulYears = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.numDepreciationPer = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.gbDisposalInformation = new System.Windows.Forms.GroupBox();
            this.rbDisposedStatus = new System.Windows.Forms.RadioButton();
            this.rbAssetStatus = new System.Windows.Forms.RadioButton();
            this.txtDisposalReason = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.numDisposalValue = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.dateDisposal = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.gbPurchaseInformation = new System.Windows.Forms.GroupBox();
            this.cmbGRNDetail = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.numBookValue = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.numPresentValue = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.numPurchasePrice = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbGRN = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.datePurchased = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.gbGeneralInformation = new System.Windows.Forms.GroupBox();
            this.txtAssetAccount = new System.Windows.Forms.TextBox();
            this.txtLastAssetCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAssetName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbAssetType = new System.Windows.Forms.ComboBox();
            this.lblAssetType = new System.Windows.Forms.Label();
            this.txtAssetCode = new System.Windows.Forms.TextBox();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.btnNewSave = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgAssets = new System.Windows.Forms.DataGridView();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gbDepreciationInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDepreciation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciationAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulMonths)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulYears)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciationPer)).BeginInit();
            this.gbDisposalInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDisposalValue)).BeginInit();
            this.gbPurchaseInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBookValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPresentValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).BeginInit();
            this.gbGeneralInformation.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgAssets)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(274, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Asset Master Management";
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnNew.Location = new System.Drawing.Point(312, 11);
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
            this.btnView.Location = new System.Drawing.Point(393, 11);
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
            this.btnEdit.Location = new System.Drawing.Point(474, 11);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 28);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnRefresh.Location = new System.Drawing.Point(555, 11);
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
            this.panel1.Controls.Add(this.gbDepreciationInformation);
            this.panel1.Controls.Add(this.gbDisposalInformation);
            this.panel1.Controls.Add(this.gbPurchaseInformation);
            this.panel1.Controls.Add(this.gbGeneralInformation);
            this.panel1.Controls.Add(this.btnEditSave);
            this.panel1.Controls.Add(this.btnNewSave);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(700, 581);
            this.panel1.TabIndex = 1;
            // 
            // gbDepreciationInformation
            // 
            this.gbDepreciationInformation.Controls.Add(this.label22);
            this.gbDepreciationInformation.Controls.Add(this.numAccDepreciation);
            this.gbDepreciationInformation.Controls.Add(this.label21);
            this.gbDepreciationInformation.Controls.Add(this.txtCalculationMethod);
            this.gbDepreciationInformation.Controls.Add(this.txtDepreciationJournal);
            this.gbDepreciationInformation.Controls.Add(this.numDepreciationAmount);
            this.gbDepreciationInformation.Controls.Add(this.label20);
            this.gbDepreciationInformation.Controls.Add(this.numUsefulMonths);
            this.gbDepreciationInformation.Controls.Add(this.numUsefulYears);
            this.gbDepreciationInformation.Controls.Add(this.lblUsefulMonths);
            this.gbDepreciationInformation.Controls.Add(this.lblUsefulYears);
            this.gbDepreciationInformation.Controls.Add(this.label16);
            this.gbDepreciationInformation.Controls.Add(this.numDepreciationPer);
            this.gbDepreciationInformation.Controls.Add(this.label15);
            this.gbDepreciationInformation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDepreciationInformation.Location = new System.Drawing.Point(352, 273);
            this.gbDepreciationInformation.Name = "gbDepreciationInformation";
            this.gbDepreciationInformation.Size = new System.Drawing.Size(326, 271);
            this.gbDepreciationInformation.TabIndex = 26;
            this.gbDepreciationInformation.TabStop = false;
            this.gbDepreciationInformation.Text = "Depreciation Information";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(6, 207);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(191, 15);
            this.label22.TabIndex = 43;
            this.label22.Text = "Accumulated Depreciated Amount";
            // 
            // numAccDepreciation
            // 
            this.numAccDepreciation.DecimalPlaces = 2;
            this.numAccDepreciation.Enabled = false;
            this.numAccDepreciation.InterceptArrowKeys = false;
            this.numAccDepreciation.Location = new System.Drawing.Point(9, 225);
            this.numAccDepreciation.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numAccDepreciation.Name = "numAccDepreciation";
            this.numAccDepreciation.Size = new System.Drawing.Size(308, 25);
            this.numAccDepreciation.TabIndex = 42;
            this.numAccDepreciation.ThousandsSeparator = true;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(176, 28);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(112, 15);
            this.label21.TabIndex = 41;
            this.label21.Text = "Calculation Method";
            // 
            // txtCalculationMethod
            // 
            this.txtCalculationMethod.Enabled = false;
            this.txtCalculationMethod.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtCalculationMethod.Location = new System.Drawing.Point(179, 46);
            this.txtCalculationMethod.MaxLength = 30;
            this.txtCalculationMethod.Name = "txtCalculationMethod";
            this.txtCalculationMethod.Size = new System.Drawing.Size(138, 22);
            this.txtCalculationMethod.TabIndex = 40;
            // 
            // txtDepreciationJournal
            // 
            this.txtDepreciationJournal.Enabled = false;
            this.txtDepreciationJournal.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtDepreciationJournal.Location = new System.Drawing.Point(9, 90);
            this.txtDepreciationJournal.MaxLength = 30;
            this.txtDepreciationJournal.Name = "txtDepreciationJournal";
            this.txtDepreciationJournal.Size = new System.Drawing.Size(308, 22);
            this.txtDepreciationJournal.TabIndex = 19;
            // 
            // numDepreciationAmount
            // 
            this.numDepreciationAmount.DecimalPlaces = 2;
            this.numDepreciationAmount.Enabled = false;
            this.numDepreciationAmount.InterceptArrowKeys = false;
            this.numDepreciationAmount.Location = new System.Drawing.Point(9, 179);
            this.numDepreciationAmount.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numDepreciationAmount.Name = "numDepreciationAmount";
            this.numDepreciationAmount.Size = new System.Drawing.Size(308, 25);
            this.numDepreciationAmount.TabIndex = 39;
            this.numDepreciationAmount.ThousandsSeparator = true;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(6, 161);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(121, 15);
            this.label20.TabIndex = 38;
            this.label20.Text = "Depreciation Amount";
            // 
            // numUsefulMonths
            // 
            this.numUsefulMonths.DecimalPlaces = 2;
            this.numUsefulMonths.Location = new System.Drawing.Point(179, 133);
            this.numUsefulMonths.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numUsefulMonths.Name = "numUsefulMonths";
            this.numUsefulMonths.Size = new System.Drawing.Size(138, 25);
            this.numUsefulMonths.TabIndex = 35;
            this.numUsefulMonths.ValueChanged += new System.EventHandler(this.numUsefulMonths_ValueChanged);
            // 
            // numUsefulYears
            // 
            this.numUsefulYears.DecimalPlaces = 2;
            this.numUsefulYears.Location = new System.Drawing.Point(9, 133);
            this.numUsefulYears.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numUsefulYears.Name = "numUsefulYears";
            this.numUsefulYears.Size = new System.Drawing.Size(138, 25);
            this.numUsefulYears.TabIndex = 34;
            this.numUsefulYears.ValueChanged += new System.EventHandler(this.numUsefulYears_ValueChanged);
            // 
            // lblUsefulMonths
            // 
            this.lblUsefulMonths.AutoSize = true;
            this.lblUsefulMonths.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsefulMonths.Location = new System.Drawing.Point(176, 115);
            this.lblUsefulMonths.Name = "lblUsefulMonths";
            this.lblUsefulMonths.Size = new System.Drawing.Size(114, 15);
            this.lblUsefulMonths.TabIndex = 33;
            this.lblUsefulMonths.Text = "Useful Life (Months)";
            // 
            // lblUsefulYears
            // 
            this.lblUsefulYears.AutoSize = true;
            this.lblUsefulYears.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsefulYears.Location = new System.Drawing.Point(6, 115);
            this.lblUsefulYears.Name = "lblUsefulYears";
            this.lblUsefulYears.Size = new System.Drawing.Size(100, 15);
            this.lblUsefulYears.TabIndex = 32;
            this.lblUsefulYears.Text = "Useful Life (Years)";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(6, 73);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(115, 15);
            this.label16.TabIndex = 31;
            this.label16.Text = "Depreciation Journal";
            // 
            // numDepreciationPer
            // 
            this.numDepreciationPer.DecimalPlaces = 2;
            this.numDepreciationPer.Location = new System.Drawing.Point(9, 46);
            this.numDepreciationPer.Name = "numDepreciationPer";
            this.numDepreciationPer.Size = new System.Drawing.Size(138, 25);
            this.numDepreciationPer.TabIndex = 27;
            this.numDepreciationPer.ValueChanged += new System.EventHandler(this.numDepreciationPer_ValueChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(6, 28);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(136, 15);
            this.label15.TabIndex = 30;
            this.label15.Text = "Depreciation Percentage";
            // 
            // gbDisposalInformation
            // 
            this.gbDisposalInformation.Controls.Add(this.rbDisposedStatus);
            this.gbDisposalInformation.Controls.Add(this.rbAssetStatus);
            this.gbDisposalInformation.Controls.Add(this.txtDisposalReason);
            this.gbDisposalInformation.Controls.Add(this.label14);
            this.gbDisposalInformation.Controls.Add(this.numDisposalValue);
            this.gbDisposalInformation.Controls.Add(this.label13);
            this.gbDisposalInformation.Controls.Add(this.dateDisposal);
            this.gbDisposalInformation.Controls.Add(this.label12);
            this.gbDisposalInformation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDisposalInformation.Location = new System.Drawing.Point(14, 355);
            this.gbDisposalInformation.Name = "gbDisposalInformation";
            this.gbDisposalInformation.Size = new System.Drawing.Size(332, 189);
            this.gbDisposalInformation.TabIndex = 25;
            this.gbDisposalInformation.TabStop = false;
            this.gbDisposalInformation.Text = "Disposal Information";
            // 
            // rbDisposedStatus
            // 
            this.rbDisposedStatus.AutoSize = true;
            this.rbDisposedStatus.Location = new System.Drawing.Point(132, 20);
            this.rbDisposedStatus.Name = "rbDisposedStatus";
            this.rbDisposedStatus.Size = new System.Drawing.Size(116, 21);
            this.rbDisposedStatus.TabIndex = 32;
            this.rbDisposedStatus.Text = "Asset Disposed";
            this.rbDisposedStatus.UseVisualStyleBackColor = true;
            this.rbDisposedStatus.CheckedChanged += new System.EventHandler(this.rbDisposalStatus_CheckedChanged);
            // 
            // rbAssetStatus
            // 
            this.rbAssetStatus.AutoSize = true;
            this.rbAssetStatus.Checked = true;
            this.rbAssetStatus.Location = new System.Drawing.Point(10, 20);
            this.rbAssetStatus.Name = "rbAssetStatus";
            this.rbAssetStatus.Size = new System.Drawing.Size(95, 21);
            this.rbAssetStatus.TabIndex = 31;
            this.rbAssetStatus.TabStop = true;
            this.rbAssetStatus.Text = "Asset Active";
            this.rbAssetStatus.UseVisualStyleBackColor = true;
            // 
            // txtDisposalReason
            // 
            this.txtDisposalReason.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtDisposalReason.Location = new System.Drawing.Point(9, 154);
            this.txtDisposalReason.MaxLength = 30;
            this.txtDisposalReason.Name = "txtDisposalReason";
            this.txtDisposalReason.Size = new System.Drawing.Size(317, 22);
            this.txtDisposalReason.TabIndex = 18;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(7, 136);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(92, 15);
            this.label14.TabIndex = 29;
            this.label14.Text = "Disposal Reason";
            // 
            // numDisposalValue
            // 
            this.numDisposalValue.DecimalPlaces = 2;
            this.numDisposalValue.Location = new System.Drawing.Point(10, 108);
            this.numDisposalValue.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numDisposalValue.Name = "numDisposalValue";
            this.numDisposalValue.Size = new System.Drawing.Size(315, 25);
            this.numDisposalValue.TabIndex = 27;
            this.numDisposalValue.ThousandsSeparator = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(7, 90);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(82, 15);
            this.label13.TabIndex = 28;
            this.label13.Text = "Disposal Value";
            // 
            // dateDisposal
            // 
            this.dateDisposal.CalendarFont = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateDisposal.Location = new System.Drawing.Point(9, 62);
            this.dateDisposal.Name = "dateDisposal";
            this.dateDisposal.Size = new System.Drawing.Size(315, 25);
            this.dateDisposal.TabIndex = 27;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(7, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(78, 15);
            this.label12.TabIndex = 27;
            this.label12.Text = "Disposal Date";
            // 
            // gbPurchaseInformation
            // 
            this.gbPurchaseInformation.Controls.Add(this.cmbGRNDetail);
            this.gbPurchaseInformation.Controls.Add(this.label19);
            this.gbPurchaseInformation.Controls.Add(this.numBookValue);
            this.gbPurchaseInformation.Controls.Add(this.label11);
            this.gbPurchaseInformation.Controls.Add(this.numPresentValue);
            this.gbPurchaseInformation.Controls.Add(this.label10);
            this.gbPurchaseInformation.Controls.Add(this.numPurchasePrice);
            this.gbPurchaseInformation.Controls.Add(this.label9);
            this.gbPurchaseInformation.Controls.Add(this.cmbGRN);
            this.gbPurchaseInformation.Controls.Add(this.label8);
            this.gbPurchaseInformation.Controls.Add(this.datePurchased);
            this.gbPurchaseInformation.Controls.Add(this.label7);
            this.gbPurchaseInformation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPurchaseInformation.Location = new System.Drawing.Point(352, 15);
            this.gbPurchaseInformation.Name = "gbPurchaseInformation";
            this.gbPurchaseInformation.Size = new System.Drawing.Size(326, 252);
            this.gbPurchaseInformation.TabIndex = 24;
            this.gbPurchaseInformation.TabStop = false;
            this.gbPurchaseInformation.Text = "Purchase Information";
            // 
            // cmbGRNDetail
            // 
            this.cmbGRNDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGRNDetail.Enabled = false;
            this.cmbGRNDetail.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbGRNDetail.Location = new System.Drawing.Point(9, 131);
            this.cmbGRNDetail.Name = "cmbGRNDetail";
            this.cmbGRNDetail.Size = new System.Drawing.Size(311, 21);
            this.cmbGRNDetail.TabIndex = 28;
            this.cmbGRNDetail.SelectedIndexChanged += new System.EventHandler(this.cmbGRNDetail_SelectedIndexChanged);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(6, 113);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(119, 15);
            this.label19.TabIndex = 27;
            this.label19.Text = "GRN Reference Detail";
            // 
            // numBookValue
            // 
            this.numBookValue.DecimalPlaces = 2;
            this.numBookValue.Location = new System.Drawing.Point(179, 219);
            this.numBookValue.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numBookValue.Name = "numBookValue";
            this.numBookValue.Size = new System.Drawing.Size(141, 25);
            this.numBookValue.TabIndex = 26;
            this.numBookValue.ThousandsSeparator = true;
            this.numBookValue.ValueChanged += new System.EventHandler(this.numBookValue_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(176, 201);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 15);
            this.label11.TabIndex = 25;
            this.label11.Text = "Book Value";
            // 
            // numPresentValue
            // 
            this.numPresentValue.DecimalPlaces = 2;
            this.numPresentValue.Location = new System.Drawing.Point(9, 219);
            this.numPresentValue.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numPresentValue.Name = "numPresentValue";
            this.numPresentValue.Size = new System.Drawing.Size(138, 25);
            this.numPresentValue.TabIndex = 24;
            this.numPresentValue.ThousandsSeparator = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 201);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 15);
            this.label10.TabIndex = 23;
            this.label10.Text = "Present Value";
            // 
            // numPurchasePrice
            // 
            this.numPurchasePrice.DecimalPlaces = 2;
            this.numPurchasePrice.Location = new System.Drawing.Point(9, 173);
            this.numPurchasePrice.Maximum = new decimal(new int[] {
            268435455,
            1042612833,
            542101086,
            0});
            this.numPurchasePrice.Name = "numPurchasePrice";
            this.numPurchasePrice.Size = new System.Drawing.Size(311, 25);
            this.numPurchasePrice.TabIndex = 22;
            this.numPurchasePrice.ThousandsSeparator = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 155);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 15);
            this.label9.TabIndex = 21;
            this.label9.Text = "Purchase Price";
            // 
            // cmbGRN
            // 
            this.cmbGRN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGRN.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbGRN.Location = new System.Drawing.Point(9, 89);
            this.cmbGRN.Name = "cmbGRN";
            this.cmbGRN.Size = new System.Drawing.Size(311, 21);
            this.cmbGRN.TabIndex = 18;
            this.cmbGRN.SelectedIndexChanged += new System.EventHandler(this.cmbGRN_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 71);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 15);
            this.label8.TabIndex = 20;
            this.label8.Text = "GRN Reference";
            // 
            // datePurchased
            // 
            this.datePurchased.CalendarFont = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datePurchased.Enabled = false;
            this.datePurchased.Location = new System.Drawing.Point(9, 43);
            this.datePurchased.Name = "datePurchased";
            this.datePurchased.Size = new System.Drawing.Size(311, 25);
            this.datePurchased.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 15);
            this.label7.TabIndex = 18;
            this.label7.Text = "Purchased Date";
            // 
            // gbGeneralInformation
            // 
            this.gbGeneralInformation.Controls.Add(this.txtAssetAccount);
            this.gbGeneralInformation.Controls.Add(this.txtLastAssetCode);
            this.gbGeneralInformation.Controls.Add(this.label6);
            this.gbGeneralInformation.Controls.Add(this.txtBarcode);
            this.gbGeneralInformation.Controls.Add(this.label5);
            this.gbGeneralInformation.Controls.Add(this.cmbProduct);
            this.gbGeneralInformation.Controls.Add(this.label4);
            this.gbGeneralInformation.Controls.Add(this.label3);
            this.gbGeneralInformation.Controls.Add(this.txtAssetName);
            this.gbGeneralInformation.Controls.Add(this.label2);
            this.gbGeneralInformation.Controls.Add(this.label1);
            this.gbGeneralInformation.Controls.Add(this.cmbAssetType);
            this.gbGeneralInformation.Controls.Add(this.lblAssetType);
            this.gbGeneralInformation.Controls.Add(this.txtAssetCode);
            this.gbGeneralInformation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGeneralInformation.Location = new System.Drawing.Point(14, 15);
            this.gbGeneralInformation.Name = "gbGeneralInformation";
            this.gbGeneralInformation.Size = new System.Drawing.Size(332, 334);
            this.gbGeneralInformation.TabIndex = 23;
            this.gbGeneralInformation.TabStop = false;
            this.gbGeneralInformation.Text = "General Information";
            // 
            // txtAssetAccount
            // 
            this.txtAssetAccount.Enabled = false;
            this.txtAssetAccount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtAssetAccount.Location = new System.Drawing.Point(9, 170);
            this.txtAssetAccount.MaxLength = 30;
            this.txtAssetAccount.Name = "txtAssetAccount";
            this.txtAssetAccount.Size = new System.Drawing.Size(317, 22);
            this.txtAssetAccount.TabIndex = 18;
            // 
            // txtLastAssetCode
            // 
            this.txtLastAssetCode.Enabled = false;
            this.txtLastAssetCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtLastAssetCode.Location = new System.Drawing.Point(9, 298);
            this.txtLastAssetCode.MaxLength = 30;
            this.txtLastAssetCode.Name = "txtLastAssetCode";
            this.txtLastAssetCode.Size = new System.Drawing.Size(317, 22);
            this.txtLastAssetCode.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 15);
            this.label6.TabIndex = 16;
            this.label6.Text = "Last Asset Code";
            // 
            // txtBarcode
            // 
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtBarcode.Location = new System.Drawing.Point(9, 255);
            this.txtBarcode.MaxLength = 30;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(317, 22);
            this.txtBarcode.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 237);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 15);
            this.label5.TabIndex = 14;
            this.label5.Text = "Barcode";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Enabled = false;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbProduct.Location = new System.Drawing.Point(9, 213);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(317, 21);
            this.cmbProduct.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 195);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Product";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "Asset Account";
            // 
            // txtAssetName
            // 
            this.txtAssetName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtAssetName.Location = new System.Drawing.Point(9, 128);
            this.txtAssetName.MaxLength = 30;
            this.txtAssetName.Name = "txtAssetName";
            this.txtAssetName.Size = new System.Drawing.Size(317, 22);
            this.txtAssetName.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "Asset Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "Asset Code";
            // 
            // cmbAssetType
            // 
            this.cmbAssetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssetType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbAssetType.Location = new System.Drawing.Point(9, 43);
            this.cmbAssetType.Name = "cmbAssetType";
            this.cmbAssetType.Size = new System.Drawing.Size(317, 21);
            this.cmbAssetType.TabIndex = 6;
            this.cmbAssetType.SelectedIndexChanged += new System.EventHandler(this.cmbAssetType_SelectedIndexChanged);
            // 
            // lblAssetType
            // 
            this.lblAssetType.AutoSize = true;
            this.lblAssetType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssetType.Location = new System.Drawing.Point(6, 25);
            this.lblAssetType.Name = "lblAssetType";
            this.lblAssetType.Size = new System.Drawing.Size(63, 15);
            this.lblAssetType.TabIndex = 5;
            this.lblAssetType.Text = "Asset Type";
            // 
            // txtAssetCode
            // 
            this.txtAssetCode.Enabled = false;
            this.txtAssetCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtAssetCode.Location = new System.Drawing.Point(9, 85);
            this.txtAssetCode.MaxLength = 30;
            this.txtAssetCode.Name = "txtAssetCode";
            this.txtAssetCode.Size = new System.Drawing.Size(317, 22);
            this.txtAssetCode.TabIndex = 4;
            // 
            // btnEditSave
            // 
            this.btnEditSave.Location = new System.Drawing.Point(598, 546);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(80, 30);
            this.btnEditSave.TabIndex = 21;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = true;
            this.btnEditSave.Visible = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // btnNewSave
            // 
            this.btnNewSave.Location = new System.Drawing.Point(598, 546);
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
            this.panel2.Controls.Add(this.dgAssets);
            this.panel2.Controls.Add(this.panelSearch);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(700, 50);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(10);
            this.panel2.Size = new System.Drawing.Size(414, 581);
            this.panel2.TabIndex = 0;
            // 
            // dgAssets
            // 
            this.dgAssets.AllowUserToAddRows = false;
            this.dgAssets.AllowUserToDeleteRows = false;
            this.dgAssets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgAssets.BackgroundColor = System.Drawing.Color.White;
            this.dgAssets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAssets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgAssets.Location = new System.Drawing.Point(10, 57);
            this.dgAssets.MultiSelect = false;
            this.dgAssets.Name = "dgAssets";
            this.dgAssets.ReadOnly = true;
            this.dgAssets.RowHeadersVisible = false;
            this.dgAssets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgAssets.Size = new System.Drawing.Size(392, 512);
            this.dgAssets.TabIndex = 0;
            this.dgAssets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgAssets_CellClick);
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
            this.panelSearch.Size = new System.Drawing.Size(392, 47);
            this.panelSearch.TabIndex = 1;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListTitle.Location = new System.Drawing.Point(-3, 29);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(31, 13);
            this.lblListTitle.TabIndex = 3;
            this.lblListTitle.Text = "Total";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.textBox1.Location = new System.Drawing.Point(0, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(250, 22);
            this.textBox1.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnSearch.Location = new System.Drawing.Point(256, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 26);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // AssetMasterControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "AssetMasterControl";
            this.Size = new System.Drawing.Size(1114, 631);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.gbDepreciationInformation.ResumeLayout(false);
            this.gbDepreciationInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDepreciation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciationAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulMonths)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUsefulYears)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepreciationPer)).EndInit();
            this.gbDisposalInformation.ResumeLayout(false);
            this.gbDisposalInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDisposalValue)).EndInit();
            this.gbPurchaseInformation.ResumeLayout(false);
            this.gbPurchaseInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBookValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPresentValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).EndInit();
            this.gbGeneralInformation.ResumeLayout(false);
            this.gbGeneralInformation.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgAssets)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.GroupBox gbPurchaseInformation;
        private System.Windows.Forms.GroupBox gbGeneralInformation;
        private System.Windows.Forms.GroupBox gbDepreciationInformation;
        private System.Windows.Forms.GroupBox gbDisposalInformation;
        private System.Windows.Forms.Label lblAssetType;
        private System.Windows.Forms.TextBox txtAssetCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAssetName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbAssetType;
        private System.Windows.Forms.TextBox txtLastAssetCode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbGRN;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker datePurchased;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numBookValue;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numPresentValue;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numPurchasePrice;
        private System.Windows.Forms.TextBox txtDisposalReason;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numDisposalValue;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dateDisposal;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown numUsefulMonths;
        private System.Windows.Forms.NumericUpDown numUsefulYears;
        private System.Windows.Forms.Label lblUsefulMonths;
        private System.Windows.Forms.Label lblUsefulYears;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown numDepreciationPer;
        private System.Windows.Forms.NumericUpDown numDepreciationAmount;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ComboBox cmbGRNDetail;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAssetAccount;
        private System.Windows.Forms.TextBox txtDepreciationJournal;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtCalculationMethod;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.NumericUpDown numAccDepreciation;
        private System.Windows.Forms.RadioButton rbAssetStatus;
        private System.Windows.Forms.RadioButton rbDisposedStatus;
    }
}
