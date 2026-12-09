namespace FA_Module.Forms
{
    partial class JournalCreationControl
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
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.lblJournalName = new System.Windows.Forms.Label();
            this.txtJournalName = new System.Windows.Forms.TextBox();
            this.lblJournalCode = new System.Windows.Forms.Label();
            this.txtJournalCode = new System.Windows.Forms.TextBox();
            this.lblJournalType = new System.Windows.Forms.Label();
            this.cmbJournalType = new System.Windows.Forms.ComboBox();
            this.lblDebitAccount = new System.Windows.Forms.Label();
            this.cmbDebitAccount = new System.Windows.Forms.ComboBox();
            this.lblCreditAccount = new System.Windows.Forms.Label();
            this.cmbCreditAccount = new System.Windows.Forms.ComboBox();
            this.lblApplication = new System.Windows.Forms.Label();
            this.txtApplication = new System.Windows.Forms.TextBox();
            this.chkStatus = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelList = new System.Windows.Forms.Panel();
            this.dgvJournals = new System.Windows.Forms.DataGridView();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelDetails.SuspendLayout();
            this.panelList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournals)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnNew);
            this.panelHeader.Controls.Add(this.btnEdit);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(10);
            this.panelHeader.Size = new System.Drawing.Size(1114, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(175, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Journal Creation";
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnNew.Location = new System.Drawing.Point(205, 10);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(75, 28);
            this.btnNew.TabIndex = 1;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnEdit.Location = new System.Drawing.Point(286, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 28);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnRefresh.Location = new System.Drawing.Point(367, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 28);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelDetails
            // 
            this.panelDetails.AutoScroll = true;
            this.panelDetails.BackColor = System.Drawing.Color.White;
            this.panelDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetails.Controls.Add(this.lblJournalName);
            this.panelDetails.Controls.Add(this.txtJournalName);
            this.panelDetails.Controls.Add(this.lblJournalCode);
            this.panelDetails.Controls.Add(this.txtJournalCode);
            this.panelDetails.Controls.Add(this.lblJournalType);
            this.panelDetails.Controls.Add(this.cmbJournalType);
            this.panelDetails.Controls.Add(this.lblDebitAccount);
            this.panelDetails.Controls.Add(this.cmbDebitAccount);
            this.panelDetails.Controls.Add(this.lblCreditAccount);
            this.panelDetails.Controls.Add(this.cmbCreditAccount);
            this.panelDetails.Controls.Add(this.lblApplication);
            this.panelDetails.Controls.Add(this.txtApplication);
            this.panelDetails.Controls.Add(this.chkStatus);
            this.panelDetails.Controls.Add(this.btnSave);
            this.panelDetails.Controls.Add(this.btnCancel);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDetails.Location = new System.Drawing.Point(0, 50);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(390, 581);
            this.panelDetails.TabIndex = 1;
            // 
            // lblJournalName
            // 
            this.lblJournalName.AutoSize = true;
            this.lblJournalName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJournalName.Location = new System.Drawing.Point(20, 20);
            this.lblJournalName.Name = "lblJournalName";
            this.lblJournalName.Size = new System.Drawing.Size(80, 15);
            this.lblJournalName.TabIndex = 0;
            this.lblJournalName.Text = "Journal Name";
            // 
            // txtJournalName
            // 
            this.txtJournalName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtJournalName.Location = new System.Drawing.Point(20, 43);
            this.txtJournalName.MaxLength = 20;
            this.txtJournalName.Name = "txtJournalName";
            this.txtJournalName.Size = new System.Drawing.Size(340, 23);
            this.txtJournalName.TabIndex = 1;
            // 
            // lblJournalCode
            // 
            this.lblJournalCode.AutoSize = true;
            this.lblJournalCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJournalCode.Location = new System.Drawing.Point(20, 82);
            this.lblJournalCode.Name = "lblJournalCode";
            this.lblJournalCode.Size = new System.Drawing.Size(76, 15);
            this.lblJournalCode.TabIndex = 2;
            this.lblJournalCode.Text = "Journal Code";
            // 
            // txtJournalCode
            // 
            this.txtJournalCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtJournalCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtJournalCode.Location = new System.Drawing.Point(20, 105);
            this.txtJournalCode.MaxLength = 3;
            this.txtJournalCode.Name = "txtJournalCode";
            this.txtJournalCode.Size = new System.Drawing.Size(340, 23);
            this.txtJournalCode.TabIndex = 3;
            // 
            // lblJournalType
            // 
            this.lblJournalType.AutoSize = true;
            this.lblJournalType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJournalType.Location = new System.Drawing.Point(20, 144);
            this.lblJournalType.Name = "lblJournalType";
            this.lblJournalType.Size = new System.Drawing.Size(73, 15);
            this.lblJournalType.TabIndex = 4;
            this.lblJournalType.Text = "Journal Type";
            // 
            // cmbJournalType
            // 
            this.cmbJournalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJournalType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbJournalType.FormattingEnabled = true;
            this.cmbJournalType.Location = new System.Drawing.Point(20, 167);
            this.cmbJournalType.Name = "cmbJournalType";
            this.cmbJournalType.Size = new System.Drawing.Size(340, 23);
            this.cmbJournalType.TabIndex = 5;
            // 
            // lblDebitAccount
            // 
            this.lblDebitAccount.AutoSize = true;
            this.lblDebitAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDebitAccount.Location = new System.Drawing.Point(20, 206);
            this.lblDebitAccount.Name = "lblDebitAccount";
            this.lblDebitAccount.Size = new System.Drawing.Size(83, 15);
            this.lblDebitAccount.TabIndex = 6;
            this.lblDebitAccount.Text = "Debit Account";
            // 
            // cmbDebitAccount
            // 
            this.cmbDebitAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDebitAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDebitAccount.FormattingEnabled = true;
            this.cmbDebitAccount.Location = new System.Drawing.Point(20, 229);
            this.cmbDebitAccount.Name = "cmbDebitAccount";
            this.cmbDebitAccount.Size = new System.Drawing.Size(340, 23);
            this.cmbDebitAccount.TabIndex = 7;
            // 
            // lblCreditAccount
            // 
            this.lblCreditAccount.AutoSize = true;
            this.lblCreditAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCreditAccount.Location = new System.Drawing.Point(20, 268);
            this.lblCreditAccount.Name = "lblCreditAccount";
            this.lblCreditAccount.Size = new System.Drawing.Size(87, 15);
            this.lblCreditAccount.TabIndex = 8;
            this.lblCreditAccount.Text = "Credit Account";
            // 
            // cmbCreditAccount
            // 
            this.cmbCreditAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCreditAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCreditAccount.FormattingEnabled = true;
            this.cmbCreditAccount.Location = new System.Drawing.Point(20, 291);
            this.cmbCreditAccount.Name = "cmbCreditAccount";
            this.cmbCreditAccount.Size = new System.Drawing.Size(340, 23);
            this.cmbCreditAccount.TabIndex = 9;
            // 
            // lblApplication
            // 
            this.lblApplication.AutoSize = true;
            this.lblApplication.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApplication.Location = new System.Drawing.Point(20, 330);
            this.lblApplication.Name = "lblApplication";
            this.lblApplication.Size = new System.Drawing.Size(68, 15);
            this.lblApplication.TabIndex = 10;
            this.lblApplication.Text = "Application";
            // 
            // txtApplication
            // 
            this.txtApplication.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtApplication.Location = new System.Drawing.Point(20, 353);
            this.txtApplication.Name = "txtApplication";
            this.txtApplication.ReadOnly = true;
            this.txtApplication.Size = new System.Drawing.Size(340, 23);
            this.txtApplication.TabIndex = 11;
            // 
            // chkStatus
            // 
            this.chkStatus.AutoSize = true;
            this.chkStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkStatus.Location = new System.Drawing.Point(20, 395);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(59, 19);
            this.chkStatus.TabIndex = 12;
            this.chkStatus.Text = "Active";
            this.chkStatus.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.Location = new System.Drawing.Point(20, 445);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(105, 34);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(135, 445);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(105, 34);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panelList
            // 
            this.panelList.BackColor = System.Drawing.Color.White;
            this.panelList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelList.Controls.Add(this.dgvJournals);
            this.panelList.Controls.Add(this.panelSearch);
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Location = new System.Drawing.Point(390, 50);
            this.panelList.Name = "panelList";
            this.panelList.Padding = new System.Windows.Forms.Padding(10);
            this.panelList.Size = new System.Drawing.Size(724, 581);
            this.panelList.TabIndex = 2;
            // 
            // dgvJournals
            // 
            this.dgvJournals.AllowUserToAddRows = false;
            this.dgvJournals.AllowUserToDeleteRows = false;
            this.dgvJournals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJournals.BackgroundColor = System.Drawing.Color.White;
            this.dgvJournals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJournals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJournals.Location = new System.Drawing.Point(10, 50);
            this.dgvJournals.MultiSelect = false;
            this.dgvJournals.Name = "dgvJournals";
            this.dgvJournals.ReadOnly = true;
            this.dgvJournals.RowHeadersVisible = false;
            this.dgvJournals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJournals.Size = new System.Drawing.Size(702, 519);
            this.dgvJournals.TabIndex = 1;
            this.dgvJournals.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJournals_CellClick);
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Controls.Add(this.lblRecordCount);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(10, 10);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(702, 40);
            this.panelSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(5, 7);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 23);
            this.txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(245, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 27);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Location = new System.Drawing.Point(345, 12);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(46, 13);
            this.lblRecordCount.TabIndex = 2;
            this.lblRecordCount.Text = "Journals";
            // 
            // JournalCreationControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelList);
            this.Controls.Add(this.panelDetails);
            this.Controls.Add(this.panelHeader);
            this.Name = "JournalCreationControl";
            this.Size = new System.Drawing.Size(1114, 631);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelDetails.ResumeLayout(false);
            this.panelDetails.PerformLayout();
            this.panelList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournals)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.Label lblJournalName;
        private System.Windows.Forms.TextBox txtJournalName;
        private System.Windows.Forms.Label lblJournalCode;
        private System.Windows.Forms.TextBox txtJournalCode;
        private System.Windows.Forms.Label lblJournalType;
        private System.Windows.Forms.ComboBox cmbJournalType;
        private System.Windows.Forms.Label lblDebitAccount;
        private System.Windows.Forms.ComboBox cmbDebitAccount;
        private System.Windows.Forms.Label lblCreditAccount;
        private System.Windows.Forms.ComboBox cmbCreditAccount;
        private System.Windows.Forms.Label lblApplication;
        private System.Windows.Forms.TextBox txtApplication;
        private System.Windows.Forms.CheckBox chkStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.DataGridView dgvJournals;
    }
}
