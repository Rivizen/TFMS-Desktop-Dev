
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace FA_Module.Forms
{
    partial class AssetLedgerControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox grpTransaction;
        private System.Windows.Forms.GroupBox grpLedger;

        private System.Windows.Forms.TableLayoutPanel transactionLayout;
        private System.Windows.Forms.TableLayoutPanel fieldsLayout;
        private System.Windows.Forms.TableLayoutPanel buttonLayout;
        private System.Windows.Forms.TableLayoutPanel filterLayout;

        private System.Windows.Forms.Label lblEntryType;
        private System.Windows.Forms.Label lblAsset;
        private System.Windows.Forms.Label lblTransactionDate;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblJournal;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.Label lblReferenceNo;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblFilterAsset;
        private System.Windows.Forms.Label lblFilterEntryType;

        private System.Windows.Forms.ComboBox cmbEntryType;
        private System.Windows.Forms.ComboBox cmbAsset;
        private System.Windows.Forms.DateTimePicker dtpTransactionDate;
        private System.Windows.Forms.TextBox txtPeriod;
        private System.Windows.Forms.ComboBox cmbJournal;
        private System.Windows.Forms.ComboBox cmbAccount;
        private System.Windows.Forms.TextBox txtReferenceNo;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.TextBox txtNotes;

        private System.Windows.Forms.ComboBox cmbFilterAsset;
        private System.Windows.Forms.ComboBox cmbFilterEntryType;

        private System.Windows.Forms.DataGridView dgvLedger;

        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpTransaction = new System.Windows.Forms.GroupBox();
            this.transactionLayout = new System.Windows.Forms.TableLayoutPanel();
            this.fieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilterAsset = new System.Windows.Forms.Label();
            this.cmbEntryType = new System.Windows.Forms.ComboBox();
            this.lblAsset = new System.Windows.Forms.Label();
            this.cmbAsset = new System.Windows.Forms.ComboBox();
            this.lblTransactionDate = new System.Windows.Forms.Label();
            this.dtpTransactionDate = new System.Windows.Forms.DateTimePicker();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.txtPeriod = new System.Windows.Forms.TextBox();
            this.lblJournal = new System.Windows.Forms.Label();
            this.cmbJournal = new System.Windows.Forms.ComboBox();
            this.lblAccount = new System.Windows.Forms.Label();
            this.cmbAccount = new System.Windows.Forms.ComboBox();
            this.lblReferenceNo = new System.Windows.Forms.Label();
            this.txtReferenceNo = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.buttonLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpLedger = new System.Windows.Forms.GroupBox();
            this.dgvLedger = new System.Windows.Forms.DataGridView();
            this.filterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.cmbFilterAsset = new System.Windows.Forms.ComboBox();
            this.lblFilterEntryType = new System.Windows.Forms.Label();
            this.cmbFilterEntryType = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.mainLayout.SuspendLayout();
            this.grpTransaction.SuspendLayout();
            this.transactionLayout.SuspendLayout();
            this.fieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.buttonLayout.SuspendLayout();
            this.grpLedger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLedger)).BeginInit();
            this.filterLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.grpTransaction, 0, 0);
            this.mainLayout.Controls.Add(this.grpLedger, 0, 1);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(10);
            this.mainLayout.RowCount = 2;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 325F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(1100, 750);
            this.mainLayout.TabIndex = 0;
            // 
            // grpTransaction
            // 
            this.grpTransaction.Controls.Add(this.transactionLayout);
            this.grpTransaction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTransaction.Location = new System.Drawing.Point(13, 13);
            this.grpTransaction.Name = "grpTransaction";
            this.grpTransaction.Padding = new System.Windows.Forms.Padding(10);
            this.grpTransaction.Size = new System.Drawing.Size(1074, 319);
            this.grpTransaction.TabIndex = 0;
            this.grpTransaction.TabStop = false;
            this.grpTransaction.Text = "Transaction Details";
            // 
            // transactionLayout
            // 
            this.transactionLayout.ColumnCount = 1;
            this.transactionLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.transactionLayout.Controls.Add(this.fieldsLayout, 0, 0);
            this.transactionLayout.Controls.Add(this.buttonLayout, 0, 1);
            this.transactionLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.transactionLayout.Location = new System.Drawing.Point(10, 23);
            this.transactionLayout.Name = "transactionLayout";
            this.transactionLayout.RowCount = 2;
            this.transactionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.transactionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.transactionLayout.Size = new System.Drawing.Size(1054, 286);
            this.transactionLayout.TabIndex = 0;
            // 
            // fieldsLayout
            // 
            this.fieldsLayout.ColumnCount = 4;
            this.fieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.fieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.fieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fieldsLayout.Controls.Add(this.label1, 0, 0);
            this.fieldsLayout.Controls.Add(this.cmbEntryType, 1, 0);
            this.fieldsLayout.Controls.Add(this.lblAsset, 2, 0);
            this.fieldsLayout.Controls.Add(this.cmbAsset, 3, 0);
            this.fieldsLayout.Controls.Add(this.lblTransactionDate, 0, 1);
            this.fieldsLayout.Controls.Add(this.dtpTransactionDate, 1, 1);
            this.fieldsLayout.Controls.Add(this.lblPeriod, 2, 1);
            this.fieldsLayout.Controls.Add(this.txtPeriod, 3, 1);
            this.fieldsLayout.Controls.Add(this.lblJournal, 0, 2);
            this.fieldsLayout.Controls.Add(this.cmbJournal, 1, 2);
            this.fieldsLayout.Controls.Add(this.lblAccount, 2, 2);
            this.fieldsLayout.Controls.Add(this.cmbAccount, 3, 2);
            this.fieldsLayout.Controls.Add(this.lblReferenceNo, 0, 3);
            this.fieldsLayout.Controls.Add(this.txtReferenceNo, 1, 3);
            this.fieldsLayout.Controls.Add(this.lblQuantity, 2, 3);
            this.fieldsLayout.Controls.Add(this.numQuantity, 3, 3);
            this.fieldsLayout.Controls.Add(this.lblAmount, 0, 4);
            this.fieldsLayout.Controls.Add(this.numAmount, 1, 4);
            this.fieldsLayout.Controls.Add(this.lblRemarks, 2, 4);
            this.fieldsLayout.Controls.Add(this.txtRemarks, 3, 4);
            this.fieldsLayout.Controls.Add(this.lblNotes, 0, 5);
            this.fieldsLayout.Controls.Add(this.txtNotes, 1, 5);
            this.fieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldsLayout.Location = new System.Drawing.Point(3, 3);
            this.fieldsLayout.Name = "fieldsLayout";
            this.fieldsLayout.RowCount = 6;
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.fieldsLayout.Size = new System.Drawing.Size(1048, 232);
            this.fieldsLayout.TabIndex = 0;
            // 
            // lblFilterAsset
            // 
            this.lblFilterAsset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterAsset.Location = new System.Drawing.Point(3, 0);
            this.lblFilterAsset.Name = "lblFilterAsset";
            this.lblFilterAsset.Size = new System.Drawing.Size(84, 20);
            this.lblFilterAsset.TabIndex = 0;
            this.lblFilterAsset.Text = "Asset";
            this.lblFilterAsset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbEntryType
            // 
            this.cmbEntryType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbEntryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEntryType.Location = new System.Drawing.Point(118, 3);
            this.cmbEntryType.Name = "cmbEntryType";
            this.cmbEntryType.Size = new System.Drawing.Size(403, 21);
            this.cmbEntryType.TabIndex = 1;
            // 
            // lblAsset
            // 
            this.lblAsset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAsset.Location = new System.Drawing.Point(527, 0);
            this.lblAsset.Name = "lblAsset";
            this.lblAsset.Size = new System.Drawing.Size(109, 38);
            this.lblAsset.TabIndex = 2;
            this.lblAsset.Text = "Asset";
            this.lblAsset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbAsset
            // 
            this.cmbAsset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbAsset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAsset.Location = new System.Drawing.Point(642, 3);
            this.cmbAsset.Name = "cmbAsset";
            this.cmbAsset.Size = new System.Drawing.Size(403, 21);
            this.cmbAsset.TabIndex = 3;
            // 
            // lblTransactionDate
            // 
            this.lblTransactionDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTransactionDate.Location = new System.Drawing.Point(3, 38);
            this.lblTransactionDate.Name = "lblTransactionDate";
            this.lblTransactionDate.Size = new System.Drawing.Size(109, 38);
            this.lblTransactionDate.TabIndex = 4;
            this.lblTransactionDate.Text = "Transaction Date";
            this.lblTransactionDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpTransactionDate
            // 
            this.dtpTransactionDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTransactionDate.Location = new System.Drawing.Point(118, 41);
            this.dtpTransactionDate.Name = "dtpTransactionDate";
            this.dtpTransactionDate.Size = new System.Drawing.Size(403, 20);
            this.dtpTransactionDate.TabIndex = 5;
            // 
            // lblPeriod
            // 
            this.lblPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPeriod.Location = new System.Drawing.Point(527, 38);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(109, 38);
            this.lblPeriod.TabIndex = 6;
            this.lblPeriod.Text = "Period";
            this.lblPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPeriod
            // 
            this.txtPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPeriod.Location = new System.Drawing.Point(642, 41);
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.ReadOnly = true;
            this.txtPeriod.Size = new System.Drawing.Size(403, 20);
            this.txtPeriod.TabIndex = 7;
            // 
            // lblJournal
            // 
            this.lblJournal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblJournal.Location = new System.Drawing.Point(3, 76);
            this.lblJournal.Name = "lblJournal";
            this.lblJournal.Size = new System.Drawing.Size(109, 38);
            this.lblJournal.TabIndex = 8;
            this.lblJournal.Text = "Journal";
            this.lblJournal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbJournal
            // 
            this.cmbJournal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbJournal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJournal.Location = new System.Drawing.Point(118, 79);
            this.cmbJournal.Name = "cmbJournal";
            this.cmbJournal.Size = new System.Drawing.Size(403, 21);
            this.cmbJournal.TabIndex = 9;
            // 
            // lblAccount
            // 
            this.lblAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccount.Location = new System.Drawing.Point(527, 76);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(109, 38);
            this.lblAccount.TabIndex = 10;
            this.lblAccount.Text = "Account";
            this.lblAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbAccount
            // 
            this.cmbAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccount.Location = new System.Drawing.Point(642, 79);
            this.cmbAccount.Name = "cmbAccount";
            this.cmbAccount.Size = new System.Drawing.Size(403, 21);
            this.cmbAccount.TabIndex = 11;
            // 
            // lblReferenceNo
            // 
            this.lblReferenceNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReferenceNo.Location = new System.Drawing.Point(3, 114);
            this.lblReferenceNo.Name = "lblReferenceNo";
            this.lblReferenceNo.Size = new System.Drawing.Size(109, 38);
            this.lblReferenceNo.TabIndex = 12;
            this.lblReferenceNo.Text = "Reference No";
            this.lblReferenceNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReferenceNo
            // 
            this.txtReferenceNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReferenceNo.Location = new System.Drawing.Point(118, 117);
            this.txtReferenceNo.Name = "txtReferenceNo";
            this.txtReferenceNo.Size = new System.Drawing.Size(403, 20);
            this.txtReferenceNo.TabIndex = 13;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQuantity.Location = new System.Drawing.Point(527, 114);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(109, 38);
            this.lblQuantity.TabIndex = 14;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numQuantity
            // 
            this.numQuantity.DecimalPlaces = 2;
            this.numQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numQuantity.Location = new System.Drawing.Point(642, 117);
            this.numQuantity.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(403, 20);
            this.numQuantity.TabIndex = 15;
            this.numQuantity.ThousandsSeparator = true;
            // 
            // lblAmount
            // 
            this.lblAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAmount.Location = new System.Drawing.Point(3, 152);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(109, 38);
            this.lblAmount.TabIndex = 16;
            this.lblAmount.Text = "Amount";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numAmount
            // 
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numAmount.Location = new System.Drawing.Point(118, 155);
            this.numAmount.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(403, 20);
            this.numAmount.TabIndex = 17;
            this.numAmount.ThousandsSeparator = true;
            // 
            // lblRemarks
            // 
            this.lblRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemarks.Location = new System.Drawing.Point(527, 152);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(109, 38);
            this.lblRemarks.TabIndex = 18;
            this.lblRemarks.Text = "Remarks";
            this.lblRemarks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemarks.Location = new System.Drawing.Point(642, 155);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(403, 20);
            this.txtRemarks.TabIndex = 19;
            // 
            // lblNotes
            // 
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotes.Location = new System.Drawing.Point(3, 190);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(109, 42);
            this.lblNotes.TabIndex = 20;
            this.lblNotes.Text = "Notes";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.fieldsLayout.SetColumnSpan(this.txtNotes, 3);
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Location = new System.Drawing.Point(118, 193);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(927, 36);
            this.txtNotes.TabIndex = 21;
            // 
            // buttonLayout
            // 
            this.buttonLayout.ColumnCount = 4;
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.buttonLayout.Controls.Add(this.btnNew, 1, 0);
            this.buttonLayout.Controls.Add(this.btnSave, 2, 0);
            this.buttonLayout.Controls.Add(this.btnCancel, 3, 0);
            this.buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonLayout.Location = new System.Drawing.Point(3, 241);
            this.buttonLayout.Name = "buttonLayout";
            this.buttonLayout.RowCount = 1;
            this.buttonLayout.Size = new System.Drawing.Size(1048, 42);
            this.buttonLayout.TabIndex = 1;
            // 
            // btnNew
            // 
            this.btnNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNew.Location = new System.Drawing.Point(752, 4);
            this.btnNew.Margin = new System.Windows.Forms.Padding(4);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(92, 34);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Location = new System.Drawing.Point(852, 4);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(92, 34);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Location = new System.Drawing.Point(952, 4);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(92, 34);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpLedger
            // 
            this.grpLedger.Controls.Add(this.dgvLedger);
            this.grpLedger.Controls.Add(this.filterLayout);
            this.grpLedger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLedger.Location = new System.Drawing.Point(13, 338);
            this.grpLedger.Name = "grpLedger";
            this.grpLedger.Padding = new System.Windows.Forms.Padding(10);
            this.grpLedger.Size = new System.Drawing.Size(1074, 399);
            this.grpLedger.TabIndex = 1;
            this.grpLedger.TabStop = false;
            this.grpLedger.Text = "Ledger Records";
            // 
            // dgvLedger
            // 
            this.dgvLedger.AllowUserToAddRows = false;
            this.dgvLedger.AllowUserToDeleteRows = false;
            this.dgvLedger.AllowUserToResizeRows = false;
            this.dgvLedger.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLedger.BackgroundColor = System.Drawing.Color.White;
            this.dgvLedger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLedger.Location = new System.Drawing.Point(10, 68);
            this.dgvLedger.MultiSelect = false;
            this.dgvLedger.Name = "dgvLedger";
            this.dgvLedger.ReadOnly = true;
            this.dgvLedger.RowHeadersVisible = false;
            this.dgvLedger.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLedger.Size = new System.Drawing.Size(1054, 321);
            this.dgvLedger.TabIndex = 0;
            // 
            // filterLayout
            // 
            this.filterLayout.ColumnCount = 5;
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.filterLayout.Controls.Add(this.lblFilterAsset, 0, 0);
            this.filterLayout.Controls.Add(this.cmbFilterAsset, 1, 0);
            this.filterLayout.Controls.Add(this.lblFilterEntryType, 2, 0);
            this.filterLayout.Controls.Add(this.cmbFilterEntryType, 3, 0);
            this.filterLayout.Controls.Add(this.btnRefresh, 4, 0);
            this.filterLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterLayout.Location = new System.Drawing.Point(10, 23);
            this.filterLayout.Name = "filterLayout";
            this.filterLayout.RowCount = 2;
            this.filterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.filterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.filterLayout.Size = new System.Drawing.Size(1054, 45);
            this.filterLayout.TabIndex = 1;
            // 
            // cmbFilterAsset
            // 
            this.cmbFilterAsset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterAsset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterAsset.Location = new System.Drawing.Point(93, 3);
            this.cmbFilterAsset.Name = "cmbFilterAsset";
            this.cmbFilterAsset.Size = new System.Drawing.Size(376, 21);
            this.cmbFilterAsset.TabIndex = 1;
            // 
            // lblFilterEntryType
            // 
            this.lblFilterEntryType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterEntryType.Location = new System.Drawing.Point(475, 0);
            this.lblFilterEntryType.Name = "lblFilterEntryType";
            this.lblFilterEntryType.Size = new System.Drawing.Size(94, 20);
            this.lblFilterEntryType.TabIndex = 2;
            this.lblFilterEntryType.Text = "Entry Type";
            this.lblFilterEntryType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbFilterEntryType
            // 
            this.cmbFilterEntryType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterEntryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterEntryType.Location = new System.Drawing.Point(575, 3);
            this.cmbFilterEntryType.Name = "cmbFilterEntryType";
            this.cmbFilterEntryType.Size = new System.Drawing.Size(376, 21);
            this.cmbFilterEntryType.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Location = new System.Drawing.Point(958, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefresh.Name = "btnRefresh";
            this.filterLayout.SetRowSpan(this.btnRefresh, 2);
            this.btnRefresh.Size = new System.Drawing.Size(92, 37);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 38);
            this.label1.TabIndex = 22;
            this.label1.Text = "Entry Type";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AssetLedgerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.mainLayout);
            this.MinimumSize = new System.Drawing.Size(850, 600);
            this.Name = "AssetLedgerControl";
            this.Size = new System.Drawing.Size(1100, 750);
            this.mainLayout.ResumeLayout(false);
            this.grpTransaction.ResumeLayout(false);
            this.transactionLayout.ResumeLayout(false);
            this.fieldsLayout.ResumeLayout(false);
            this.fieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.buttonLayout.ResumeLayout(false);
            this.grpLedger.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLedger)).EndInit();
            this.filterLayout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
    }
}
