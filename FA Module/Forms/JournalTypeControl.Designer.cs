namespace FA_Module.Forms
{
    partial class JournalTypeControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.lblTypeCode = new System.Windows.Forms.Label();
            this.txtTypeCode = new System.Windows.Forms.TextBox();
            this.lblTypeName = new System.Windows.Forms.Label();
            this.txtTypeName = new System.Windows.Forms.TextBox();
            this.lblUsedFor = new System.Windows.Forms.Label();
            this.cmbUsedFor = new System.Windows.Forms.ComboBox();
            this.lblApplication = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelList = new System.Windows.Forms.Panel();
            this.dgvJournalTypes = new System.Windows.Forms.DataGridView();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelDetails.SuspendLayout();
            this.panelList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalTypes)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.btnNew);
            this.panelHeader.Controls.Add(this.btnEdit);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.panelHeader.Size = new System.Drawing.Size(1114, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitle.Location = new System.Drawing.Point(16, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(239, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Journal Type Creation";
            // 
            // panelDetails
            // 
            this.panelDetails.AutoScroll = true;
            this.panelDetails.BackColor = System.Drawing.Color.White;
            this.panelDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetails.Controls.Add(this.lblTypeCode);
            this.panelDetails.Controls.Add(this.txtTypeCode);
            this.panelDetails.Controls.Add(this.lblTypeName);
            this.panelDetails.Controls.Add(this.txtTypeName);
            this.panelDetails.Controls.Add(this.lblUsedFor);
            this.panelDetails.Controls.Add(this.cmbUsedFor);
            this.panelDetails.Controls.Add(this.lblApplication);
            this.panelDetails.Controls.Add(this.cmbApplication);
            this.panelDetails.Controls.Add(this.btnSave);
            this.panelDetails.Controls.Add(this.btnCancel);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDetails.Location = new System.Drawing.Point(0, 50);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(360, 581);
            this.panelDetails.TabIndex = 1;
            // 
            // lblTypeCode
            // 
            this.lblTypeCode.AutoSize = true;
            this.lblTypeCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTypeCode.Location = new System.Drawing.Point(20, 25);
            this.lblTypeCode.Name = "lblTypeCode";
            this.lblTypeCode.Size = new System.Drawing.Size(63, 15);
            this.lblTypeCode.TabIndex = 0;
            this.lblTypeCode.Text = "Type Code";
            // 
            // txtTypeCode
            // 
            this.txtTypeCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTypeCode.Location = new System.Drawing.Point(20, 48);
            this.txtTypeCode.MaxLength = 10;
            this.txtTypeCode.Name = "txtTypeCode";
            this.txtTypeCode.Size = new System.Drawing.Size(310, 23);
            this.txtTypeCode.TabIndex = 1;
            // 
            // lblTypeName
            // 
            this.lblTypeName.AutoSize = true;
            this.lblTypeName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTypeName.Location = new System.Drawing.Point(20, 90);
            this.lblTypeName.Name = "lblTypeName";
            this.lblTypeName.Size = new System.Drawing.Size(67, 15);
            this.lblTypeName.TabIndex = 2;
            this.lblTypeName.Text = "Type Name";
            // 
            // txtTypeName
            // 
            this.txtTypeName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTypeName.Location = new System.Drawing.Point(20, 113);
            this.txtTypeName.MaxLength = 100;
            this.txtTypeName.Name = "txtTypeName";
            this.txtTypeName.Size = new System.Drawing.Size(310, 23);
            this.txtTypeName.TabIndex = 3;
            // 
            // lblUsedFor
            // 
            this.lblUsedFor.AutoSize = true;
            this.lblUsedFor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsedFor.Location = new System.Drawing.Point(20, 155);
            this.lblUsedFor.Name = "lblUsedFor";
            this.lblUsedFor.Size = new System.Drawing.Size(53, 15);
            this.lblUsedFor.TabIndex = 4;
            this.lblUsedFor.Text = "Used For";
            // 
            // cmbUsedFor
            // 
            this.cmbUsedFor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsedFor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbUsedFor.FormattingEnabled = true;
            this.cmbUsedFor.Items.AddRange(new object[] {
            "ALL",
            "APP"});
            this.cmbUsedFor.Location = new System.Drawing.Point(20, 178);
            this.cmbUsedFor.Name = "cmbUsedFor";
            this.cmbUsedFor.Size = new System.Drawing.Size(310, 23);
            this.cmbUsedFor.TabIndex = 5;
            this.cmbUsedFor.SelectedIndexChanged += new System.EventHandler(this.cmbUsedFor_SelectedIndexChanged);
            // 
            // lblApplication
            // 
            this.lblApplication.AutoSize = true;
            this.lblApplication.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApplication.Location = new System.Drawing.Point(20, 220);
            this.lblApplication.Name = "lblApplication";
            this.lblApplication.Size = new System.Drawing.Size(68, 15);
            this.lblApplication.TabIndex = 6;
            this.lblApplication.Text = "Application";
            // 
            // cmbApplication
            // 
            this.cmbApplication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApplication.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(20, 243);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(310, 23);
            this.cmbApplication.TabIndex = 7;
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnNew.Location = new System.Drawing.Point(287, 9);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(73, 28);
            this.btnNew.TabIndex = 8;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(371, 9);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(73, 28);
            this.btnEdit.TabIndex = 9;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.Location = new System.Drawing.Point(134, 293);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 32);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(235, 293);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(95, 32);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panelList
            // 
            this.panelList.BackColor = System.Drawing.Color.White;
            this.panelList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelList.Controls.Add(this.dgvJournalTypes);
            this.panelList.Controls.Add(this.panelSearch);
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Location = new System.Drawing.Point(360, 50);
            this.panelList.Name = "panelList";
            this.panelList.Padding = new System.Windows.Forms.Padding(10);
            this.panelList.Size = new System.Drawing.Size(754, 581);
            this.panelList.TabIndex = 2;
            // 
            // dgvJournalTypes
            // 
            this.dgvJournalTypes.AllowUserToAddRows = false;
            this.dgvJournalTypes.AllowUserToDeleteRows = false;
            this.dgvJournalTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJournalTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgvJournalTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJournalTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJournalTypes.Location = new System.Drawing.Point(10, 50);
            this.dgvJournalTypes.MultiSelect = false;
            this.dgvJournalTypes.Name = "dgvJournalTypes";
            this.dgvJournalTypes.ReadOnly = true;
            this.dgvJournalTypes.RowHeadersVisible = false;
            this.dgvJournalTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJournalTypes.Size = new System.Drawing.Size(732, 519);
            this.dgvJournalTypes.TabIndex = 1;
            this.dgvJournalTypes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJournalTypes_CellClick);
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Controls.Add(this.lblRecordCount);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(10, 10);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(732, 40);
            this.panelSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(5, 7);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 23);
            this.txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(235, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 27);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(459, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(73, 28);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Location = new System.Drawing.Point(420, 12);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(73, 13);
            this.lblRecordCount.TabIndex = 3;
            this.lblRecordCount.Text = "Journal Types";
            // 
            // JournalTypeControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelList);
            this.Controls.Add(this.panelDetails);
            this.Controls.Add(this.panelHeader);
            this.Name = "JournalTypeControl";
            this.Size = new System.Drawing.Size(1114, 631);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelDetails.ResumeLayout(false);
            this.panelDetails.PerformLayout();
            this.panelList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalTypes)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.Label lblTypeCode;
        private System.Windows.Forms.TextBox txtTypeCode;
        private System.Windows.Forms.Label lblTypeName;
        private System.Windows.Forms.TextBox txtTypeName;
        private System.Windows.Forms.Label lblUsedFor;
        private System.Windows.Forms.ComboBox cmbUsedFor;
        private System.Windows.Forms.Label lblApplication;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.DataGridView dgvJournalTypes;
    }
}
