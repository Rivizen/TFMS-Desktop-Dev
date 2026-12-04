
namespace FA_Module.Forms
{
    partial class AssetSetupControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpPeriod = new System.Windows.Forms.GroupBox();
            this.lblPeriodStart = new System.Windows.Forms.Label();
            this.lblPeriodEnd = new System.Windows.Forms.Label();
            this.txtPeriodStart = new System.Windows.Forms.TextBox();
            this.txtPeriodEnd = new System.Windows.Forms.TextBox();
            this.grpFrequency = new System.Windows.Forms.GroupBox();
            this.rdoPeriodWise = new System.Windows.Forms.RadioButton();
            this.rdoYearly = new System.Windows.Forms.RadioButton();
            this.rdoQuarterly = new System.Windows.Forms.RadioButton();
            this.grpCalculation = new System.Windows.Forms.GroupBox();
            this.lblCalculationMethod = new System.Windows.Forms.Label();
            this.cmbCalculationMethod = new System.Windows.Forms.ComboBox();
            this.grpNumbering = new System.Windows.Forms.GroupBox();
            this.lblAssetNoFormat = new System.Windows.Forms.Label();
            this.txtAssetNoFormat = new System.Windows.Forms.TextBox();
            this.grpJournal = new System.Windows.Forms.GroupBox();
            this.lblExpenseJournal = new System.Windows.Forms.Label();
            this.cmbExpenseJournal = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.grpPeriod.SuspendLayout();
            this.grpFrequency.SuspendLayout();
            this.grpCalculation.SuspendLayout();
            this.grpNumbering.SuspendLayout();
            this.grpJournal.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Location = new System.Drawing.Point(21, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(135, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Asset Setup";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Silver;
            this.lblSubtitle.Location = new System.Drawing.Point(23, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(256, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Configure fixed asset and depreciation settings.";
            // 
            // grpPeriod
            // 
            this.grpPeriod.Controls.Add(this.lblPeriodStart);
            this.grpPeriod.Controls.Add(this.lblPeriodEnd);
            this.grpPeriod.Controls.Add(this.txtPeriodStart);
            this.grpPeriod.Controls.Add(this.txtPeriodEnd);
            this.grpPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPeriod.Location = new System.Drawing.Point(24, 78);
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.Size = new System.Drawing.Size(557, 91);
            this.grpPeriod.TabIndex = 2;
            this.grpPeriod.TabStop = false;
            this.grpPeriod.Text = "Current Accounting Period";
            // 
            // lblPeriodStart
            // 
            this.lblPeriodStart.AutoSize = true;
            this.lblPeriodStart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPeriodStart.Location = new System.Drawing.Point(17, 30);
            this.lblPeriodStart.Name = "lblPeriodStart";
            this.lblPeriodStart.Size = new System.Drawing.Size(68, 15);
            this.lblPeriodStart.TabIndex = 0;
            this.lblPeriodStart.Text = "Period Start";
            // 
            // lblPeriodEnd
            // 
            this.lblPeriodEnd.AutoSize = true;
            this.lblPeriodEnd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPeriodEnd.Location = new System.Drawing.Point(283, 30);
            this.lblPeriodEnd.Name = "lblPeriodEnd";
            this.lblPeriodEnd.Size = new System.Drawing.Size(64, 15);
            this.lblPeriodEnd.TabIndex = 2;
            this.lblPeriodEnd.Text = "Period End";
            // 
            // txtPeriodStart
            // 
            this.txtPeriodStart.BackColor = System.Drawing.SystemColors.Control;
            this.txtPeriodStart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPeriodStart.Location = new System.Drawing.Point(20, 50);
            this.txtPeriodStart.Name = "txtPeriodStart";
            this.txtPeriodStart.ReadOnly = true;
            this.txtPeriodStart.Size = new System.Drawing.Size(232, 23);
            this.txtPeriodStart.TabIndex = 1;
            // 
            // txtPeriodEnd
            // 
            this.txtPeriodEnd.BackColor = System.Drawing.SystemColors.Control;
            this.txtPeriodEnd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPeriodEnd.Location = new System.Drawing.Point(285, 50);
            this.txtPeriodEnd.Name = "txtPeriodEnd";
            this.txtPeriodEnd.ReadOnly = true;
            this.txtPeriodEnd.Size = new System.Drawing.Size(232, 23);
            this.txtPeriodEnd.TabIndex = 3;
            // 
            // grpFrequency
            // 
            this.grpFrequency.Controls.Add(this.rdoPeriodWise);
            this.grpFrequency.Controls.Add(this.rdoYearly);
            this.grpFrequency.Controls.Add(this.rdoQuarterly);
            this.grpFrequency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpFrequency.Location = new System.Drawing.Point(24, 182);
            this.grpFrequency.Name = "grpFrequency";
            this.grpFrequency.Size = new System.Drawing.Size(557, 87);
            this.grpFrequency.TabIndex = 3;
            this.grpFrequency.TabStop = false;
            this.grpFrequency.Text = "Depreciation Generation Frequency";
            // 
            // rdoPeriodWise
            // 
            this.rdoPeriodWise.AutoSize = true;
            this.rdoPeriodWise.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoPeriodWise.Location = new System.Drawing.Point(20, 37);
            this.rdoPeriodWise.Name = "rdoPeriodWise";
            this.rdoPeriodWise.Size = new System.Drawing.Size(87, 19);
            this.rdoPeriodWise.TabIndex = 0;
            this.rdoPeriodWise.TabStop = true;
            this.rdoPeriodWise.Text = "Period-wise";
            this.rdoPeriodWise.UseVisualStyleBackColor = true;
            // 
            // rdoYearly
            // 
            this.rdoYearly.AutoSize = true;
            this.rdoYearly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoYearly.Location = new System.Drawing.Point(163, 37);
            this.rdoYearly.Name = "rdoYearly";
            this.rdoYearly.Size = new System.Drawing.Size(56, 19);
            this.rdoYearly.TabIndex = 1;
            this.rdoYearly.Text = "Yearly";
            this.rdoYearly.UseVisualStyleBackColor = true;
            // 
            // rdoQuarterly
            // 
            this.rdoQuarterly.AutoSize = true;
            this.rdoQuarterly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoQuarterly.Location = new System.Drawing.Point(300, 37);
            this.rdoQuarterly.Name = "rdoQuarterly";
            this.rdoQuarterly.Size = new System.Drawing.Size(74, 19);
            this.rdoQuarterly.TabIndex = 2;
            this.rdoQuarterly.Text = "Quarterly";
            this.rdoQuarterly.UseVisualStyleBackColor = true;
            // 
            // grpCalculation
            // 
            this.grpCalculation.Controls.Add(this.lblCalculationMethod);
            this.grpCalculation.Controls.Add(this.cmbCalculationMethod);
            this.grpCalculation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpCalculation.Location = new System.Drawing.Point(24, 282);
            this.grpCalculation.Name = "grpCalculation";
            this.grpCalculation.Size = new System.Drawing.Size(557, 74);
            this.grpCalculation.TabIndex = 4;
            this.grpCalculation.TabStop = false;
            this.grpCalculation.Text = "Depreciation Calculation";
            // 
            // lblCalculationMethod
            // 
            this.lblCalculationMethod.AutoSize = true;
            this.lblCalculationMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCalculationMethod.Location = new System.Drawing.Point(17, 30);
            this.lblCalculationMethod.Name = "lblCalculationMethod";
            this.lblCalculationMethod.Size = new System.Drawing.Size(112, 15);
            this.lblCalculationMethod.TabIndex = 0;
            this.lblCalculationMethod.Text = "Calculation Method";
            // 
            // cmbCalculationMethod
            // 
            this.cmbCalculationMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalculationMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCalculationMethod.FormattingEnabled = true;
            this.cmbCalculationMethod.Items.AddRange(new object[] {
            "Straight-Line",
            "Declining Balance",
            "Double Declining",
            "Units of Production",
            "Sum of Years\' Digits"});
            this.cmbCalculationMethod.Location = new System.Drawing.Point(140, 28);
            this.cmbCalculationMethod.Name = "cmbCalculationMethod";
            this.cmbCalculationMethod.Size = new System.Drawing.Size(258, 23);
            this.cmbCalculationMethod.TabIndex = 1;
            // 
            // grpNumbering
            // 
            this.grpNumbering.Controls.Add(this.lblAssetNoFormat);
            this.grpNumbering.Controls.Add(this.txtAssetNoFormat);
            this.grpNumbering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpNumbering.Location = new System.Drawing.Point(24, 368);
            this.grpNumbering.Name = "grpNumbering";
            this.grpNumbering.Size = new System.Drawing.Size(557, 74);
            this.grpNumbering.TabIndex = 5;
            this.grpNumbering.TabStop = false;
            this.grpNumbering.Text = "Asset Numbering";
            // 
            // lblAssetNoFormat
            // 
            this.lblAssetNoFormat.AutoSize = true;
            this.lblAssetNoFormat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAssetNoFormat.Location = new System.Drawing.Point(17, 30);
            this.lblAssetNoFormat.Name = "lblAssetNoFormat";
            this.lblAssetNoFormat.Size = new System.Drawing.Size(123, 15);
            this.lblAssetNoFormat.TabIndex = 0;
            this.lblAssetNoFormat.Text = "Asset Number Format";
            // 
            // txtAssetNoFormat
            // 
            this.txtAssetNoFormat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAssetNoFormat.Location = new System.Drawing.Point(140, 28);
            this.txtAssetNoFormat.MaxLength = 10;
            this.txtAssetNoFormat.Name = "txtAssetNoFormat";
            this.txtAssetNoFormat.Size = new System.Drawing.Size(258, 23);
            this.txtAssetNoFormat.TabIndex = 1;
            this.txtAssetNoFormat.Text = "FA-0000";
            // 
            // grpJournal
            // 
            this.grpJournal.Controls.Add(this.lblExpenseJournal);
            this.grpJournal.Controls.Add(this.cmbExpenseJournal);
            this.grpJournal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpJournal.Location = new System.Drawing.Point(24, 455);
            this.grpJournal.Name = "grpJournal";
            this.grpJournal.Size = new System.Drawing.Size(557, 74);
            this.grpJournal.TabIndex = 6;
            this.grpJournal.TabStop = false;
            this.grpJournal.Text = "Journal Configuration";
            // 
            // lblExpenseJournal
            // 
            this.lblExpenseJournal.AutoSize = true;
            this.lblExpenseJournal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExpenseJournal.Location = new System.Drawing.Point(17, 30);
            this.lblExpenseJournal.Name = "lblExpenseJournal";
            this.lblExpenseJournal.Size = new System.Drawing.Size(121, 15);
            this.lblExpenseJournal.TabIndex = 0;
            this.lblExpenseJournal.Text = "Asset Expense Journal";
            // 
            // cmbExpenseJournal
            // 
            this.cmbExpenseJournal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseJournal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbExpenseJournal.FormattingEnabled = true;
            this.cmbExpenseJournal.Location = new System.Drawing.Point(140, 28);
            this.cmbExpenseJournal.Name = "cmbExpenseJournal";
            this.cmbExpenseJournal.Size = new System.Drawing.Size(258, 23);
            this.cmbExpenseJournal.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.Location = new System.Drawing.Point(427, 546);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(73, 28);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.Location = new System.Drawing.Point(508, 546);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(73, 28);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNew.Location = new System.Drawing.Point(441, 15);
            this.btnNew.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(73, 28);
            this.btnNew.TabIndex = 10;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(95)))));
            this.flowLayoutPanel1.Controls.Add(this.btnEdit);
            this.flowLayoutPanel1.Controls.Add(this.btnNew);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(617, 61);
            this.flowLayoutPanel1.TabIndex = 9;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEdit.Location = new System.Drawing.Point(524, 15);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(10, 15, 20, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(73, 28);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // 
            // AssetSetupControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpPeriod);
            this.Controls.Add(this.grpFrequency);
            this.Controls.Add(this.grpCalculation);
            this.Controls.Add(this.grpNumbering);
            this.Controls.Add(this.grpJournal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "AssetSetupControl";
            this.Size = new System.Drawing.Size(617, 598);
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.grpFrequency.ResumeLayout(false);
            this.grpFrequency.PerformLayout();
            this.grpCalculation.ResumeLayout(false);
            this.grpCalculation.PerformLayout();
            this.grpNumbering.ResumeLayout(false);
            this.grpNumbering.PerformLayout();
            this.grpJournal.ResumeLayout(false);
            this.grpJournal.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpPeriod;
        private System.Windows.Forms.Label lblPeriodStart;
        private System.Windows.Forms.Label lblPeriodEnd;
        private System.Windows.Forms.TextBox txtPeriodStart;
        private System.Windows.Forms.TextBox txtPeriodEnd;
        private System.Windows.Forms.GroupBox grpFrequency;
        private System.Windows.Forms.RadioButton rdoPeriodWise;
        private System.Windows.Forms.RadioButton rdoYearly;
        private System.Windows.Forms.RadioButton rdoQuarterly;
        private System.Windows.Forms.GroupBox grpCalculation;
        private System.Windows.Forms.Label lblCalculationMethod;
        private System.Windows.Forms.ComboBox cmbCalculationMethod;
        private System.Windows.Forms.GroupBox grpNumbering;
        private System.Windows.Forms.Label lblAssetNoFormat;
        private System.Windows.Forms.TextBox txtAssetNoFormat;
        private System.Windows.Forms.GroupBox grpJournal;
        private System.Windows.Forms.Label lblExpenseJournal;
        private System.Windows.Forms.ComboBox cmbExpenseJournal;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnEdit;
    }
}
