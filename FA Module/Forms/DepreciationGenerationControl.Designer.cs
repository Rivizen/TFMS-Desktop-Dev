
namespace FA_Module.Forms
{
    partial class DepreciationGenerationControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpPeriod;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblAssetType;
        private System.Windows.Forms.TextBox txtPeriod;
        private System.Windows.Forms.TextBox txtStartDate;
        private System.Windows.Forms.TextBox txtEndDate;
        private System.Windows.Forms.ComboBox cmbAssetType;

        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.DataGridView dgvDepreciation;

        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnLoadAssets;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Label lblTotalAssets;
        private System.Windows.Forms.Label lblTotalDepreciation;
        private System.Windows.Forms.Label lblTotalAfter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPeriod = new System.Windows.Forms.GroupBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblAssetType = new System.Windows.Forms.Label();
            this.txtPeriod = new System.Windows.Forms.TextBox();
            this.txtStartDate = new System.Windows.Forms.TextBox();
            this.txtEndDate = new System.Windows.Forms.TextBox();
            this.cmbAssetType = new System.Windows.Forms.ComboBox();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.dgvDepreciation = new System.Windows.Forms.DataGridView();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnLoadAssets = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTotalAssets = new System.Windows.Forms.Label();
            this.lblTotalDepreciation = new System.Windows.Forms.Label();
            this.lblTotalAfter = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.grpPeriod.SuspendLayout();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepreciation)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPeriod
            // 
            this.grpPeriod.AutoSize = true;
            this.grpPeriod.Controls.Add(this.lblPeriod);
            this.grpPeriod.Controls.Add(this.lblStartDate);
            this.grpPeriod.Controls.Add(this.lblEndDate);
            this.grpPeriod.Controls.Add(this.lblAssetType);
            this.grpPeriod.Controls.Add(this.txtPeriod);
            this.grpPeriod.Controls.Add(this.txtStartDate);
            this.grpPeriod.Controls.Add(this.txtEndDate);
            this.grpPeriod.Controls.Add(this.cmbAssetType);
            this.grpPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPeriod.Location = new System.Drawing.Point(15, 15);
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.Size = new System.Drawing.Size(813, 102);
            this.grpPeriod.TabIndex = 0;
            this.grpPeriod.TabStop = false;
            this.grpPeriod.Text = "Depreciation Period";
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(17, 26);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(74, 13);
            this.lblPeriod.TabIndex = 0;
            this.lblPeriod.Text = "Current Period";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(300, 26);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(55, 13);
            this.lblStartDate.TabIndex = 1;
            this.lblStartDate.Text = "Start Date";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(531, 26);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(52, 13);
            this.lblEndDate.TabIndex = 2;
            this.lblEndDate.Text = "End Date";
            // 
            // lblAssetType
            // 
            this.lblAssetType.AutoSize = true;
            this.lblAssetType.Location = new System.Drawing.Point(17, 65);
            this.lblAssetType.Name = "lblAssetType";
            this.lblAssetType.Size = new System.Drawing.Size(60, 13);
            this.lblAssetType.TabIndex = 3;
            this.lblAssetType.Text = "Asset Type";
            // 
            // txtPeriod
            // 
            this.txtPeriod.Location = new System.Drawing.Point(120, 23);
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.ReadOnly = true;
            this.txtPeriod.Size = new System.Drawing.Size(155, 20);
            this.txtPeriod.TabIndex = 4;
            // 
            // txtStartDate
            // 
            this.txtStartDate.Location = new System.Drawing.Point(377, 23);
            this.txtStartDate.Name = "txtStartDate";
            this.txtStartDate.ReadOnly = true;
            this.txtStartDate.Size = new System.Drawing.Size(129, 20);
            this.txtStartDate.TabIndex = 5;
            // 
            // txtEndDate
            // 
            this.txtEndDate.Location = new System.Drawing.Point(600, 23);
            this.txtEndDate.Name = "txtEndDate";
            this.txtEndDate.ReadOnly = true;
            this.txtEndDate.Size = new System.Drawing.Size(129, 20);
            this.txtEndDate.TabIndex = 6;
            // 
            // cmbAssetType
            // 
            this.cmbAssetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssetType.Location = new System.Drawing.Point(120, 62);
            this.cmbAssetType.Name = "cmbAssetType";
            this.cmbAssetType.Size = new System.Drawing.Size(258, 21);
            this.cmbAssetType.TabIndex = 7;
            // 
            // grpPreview
            // 
            this.grpPreview.AutoSize = true;
            this.grpPreview.Controls.Add(this.dgvDepreciation);
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPreview.Location = new System.Drawing.Point(15, 0);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(813, 341);
            this.grpPreview.TabIndex = 1;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Depreciation Preview";
            // 
            // dgvDepreciation
            // 
            this.dgvDepreciation.AllowUserToAddRows = false;
            this.dgvDepreciation.AllowUserToDeleteRows = false;
            this.dgvDepreciation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDepreciation.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDepreciation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDepreciation.Location = new System.Drawing.Point(3, 16);
            this.dgvDepreciation.MultiSelect = false;
            this.dgvDepreciation.Name = "dgvDepreciation";
            this.dgvDepreciation.ReadOnly = true;
            this.dgvDepreciation.RowHeadersVisible = false;
            this.dgvDepreciation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDepreciation.Size = new System.Drawing.Size(807, 322);
            this.dgvDepreciation.TabIndex = 0;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnLoadAssets);
            this.pnlButtons.Controls.Add(this.btnGenerate);
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Location = new System.Drawing.Point(11, 3);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(814, 48);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnLoadAssets
            // 
            this.btnLoadAssets.Location = new System.Drawing.Point(9, 9);
            this.btnLoadAssets.Name = "btnLoadAssets";
            this.btnLoadAssets.Size = new System.Drawing.Size(120, 30);
            this.btnLoadAssets.TabIndex = 0;
            this.btnLoadAssets.Text = "Load Assets";
            this.btnLoadAssets.UseVisualStyleBackColor = true;
            this.btnLoadAssets.Click += new System.EventHandler(this.btnLoadAssets_Click);
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(141, 9);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(154, 30);
            this.btnGenerate.TabIndex = 1;
            this.btnGenerate.Text = "Generate Depreciation";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(309, 9);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(94, 30);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblTotalAssets
            // 
            this.lblTotalAssets.AutoSize = true;
            this.lblTotalAssets.Location = new System.Drawing.Point(176, 63);
            this.lblTotalAssets.Name = "lblTotalAssets";
            this.lblTotalAssets.Size = new System.Drawing.Size(77, 13);
            this.lblTotalAssets.TabIndex = 3;
            this.lblTotalAssets.Text = "Total Assets: 0";
            // 
            // lblTotalDepreciation
            // 
            this.lblTotalDepreciation.AutoSize = true;
            this.lblTotalDepreciation.Location = new System.Drawing.Point(317, 63);
            this.lblTotalDepreciation.Name = "lblTotalDepreciation";
            this.lblTotalDepreciation.Size = new System.Drawing.Size(121, 13);
            this.lblTotalDepreciation.TabIndex = 4;
            this.lblTotalDepreciation.Text = "Total Depreciation: 0.00";
            // 
            // lblTotalAfter
            // 
            this.lblTotalAfter.AutoSize = true;
            this.lblTotalAfter.Location = new System.Drawing.Point(21, 63);
            this.lblTotalAfter.Name = "lblTotalAfter";
            this.lblTotalAfter.Size = new System.Drawing.Size(114, 13);
            this.lblTotalAfter.TabIndex = 5;
            this.lblTotalAfter.Text = "New Book Value: 0.00";
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.Controls.Add(this.grpPeriod);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(15);
            this.panel1.Size = new System.Drawing.Size(843, 132);
            this.panel1.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.grpPreview);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 132);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.panel2.Size = new System.Drawing.Size(843, 341);
            this.panel2.TabIndex = 9;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblTotalAfter);
            this.panel4.Controls.Add(this.lblTotalDepreciation);
            this.panel4.Controls.Add(this.lblTotalAssets);
            this.panel4.Controls.Add(this.pnlButtons);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 473);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(843, 100);
            this.panel4.TabIndex = 11;
            // 
            // DepreciationGenerationControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel4);
            this.Name = "DepreciationGenerationControl";
            this.Size = new System.Drawing.Size(843, 573);
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.grpPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepreciation)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
    }
}
