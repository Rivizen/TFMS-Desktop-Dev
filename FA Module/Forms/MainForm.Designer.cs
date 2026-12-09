namespace FA_Module.Forms
{
    partial class MainForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.txtDate = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnJnlType = new System.Windows.Forms.Button();
            this.btnAssetLedger = new System.Windows.Forms.Button();
            this.btnDepreciation = new System.Windows.Forms.Button();
            this.btnAssetMaster = new System.Windows.Forms.Button();
            this.btnAssetCategories = new System.Windows.Forms.Button();
            this.btnAssetSetup = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnJournalCreation = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(153)))));
            this.pnlHeader.Controls.Add(this.txtDate);
            this.pnlHeader.Controls.Add(this.txtCompany);
            this.pnlHeader.Controls.Add(this.label2);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1264, 50);
            this.pnlHeader.TabIndex = 0;
            // 
            // txtDate
            // 
            this.txtDate.AutoSize = true;
            this.txtDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.txtDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDate.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtDate.Location = new System.Drawing.Point(1061, 0);
            this.txtDate.Name = "txtDate";
            this.txtDate.Padding = new System.Windows.Forms.Padding(0, 15, 20, 0);
            this.txtDate.Size = new System.Drawing.Size(55, 32);
            this.txtDate.TabIndex = 3;
            this.txtDate.Text = "Date";
            // 
            // txtCompany
            // 
            this.txtCompany.AutoSize = true;
            this.txtCompany.Dock = System.Windows.Forms.DockStyle.Right;
            this.txtCompany.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompany.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtCompany.Location = new System.Drawing.Point(1116, 0);
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Padding = new System.Windows.Forms.Padding(0, 15, 20, 0);
            this.txtCompany.Size = new System.Drawing.Size(83, 32);
            this.txtCompany.TabIndex = 2;
            this.txtCompany.Text = "Company";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(1199, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 15, 20, 0);
            this.label2.Size = new System.Drawing.Size(65, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Admin";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(260, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fixed Asset Management";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(64)))), ((int)(((byte)(153)))));
            this.pnlSidebar.Controls.Add(this.btnJournalCreation);
            this.pnlSidebar.Controls.Add(this.btnJnlType);
            this.pnlSidebar.Controls.Add(this.btnAssetLedger);
            this.pnlSidebar.Controls.Add(this.btnDepreciation);
            this.pnlSidebar.Controls.Add(this.btnAssetMaster);
            this.pnlSidebar.Controls.Add(this.btnAssetCategories);
            this.pnlSidebar.Controls.Add(this.btnAssetSetup);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 50);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(150, 631);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnJnlType
            // 
            this.btnJnlType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJnlType.FlatAppearance.BorderSize = 0;
            this.btnJnlType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJnlType.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJnlType.ForeColor = System.Drawing.SystemColors.Control;
            this.btnJnlType.Location = new System.Drawing.Point(0, 45);
            this.btnJnlType.Name = "btnJnlType";
            this.btnJnlType.Size = new System.Drawing.Size(150, 45);
            this.btnJnlType.TabIndex = 7;
            this.btnJnlType.Text = "Journal Type";
            this.btnJnlType.UseVisualStyleBackColor = true;
            this.btnJnlType.Click += new System.EventHandler(this.btnJnlType_Click);
            // 
            // btnAssetLedger
            // 
            this.btnAssetLedger.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssetLedger.FlatAppearance.BorderSize = 0;
            this.btnAssetLedger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssetLedger.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssetLedger.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAssetLedger.Location = new System.Drawing.Point(0, 270);
            this.btnAssetLedger.Name = "btnAssetLedger";
            this.btnAssetLedger.Size = new System.Drawing.Size(150, 45);
            this.btnAssetLedger.TabIndex = 6;
            this.btnAssetLedger.Text = "Asset Ledger";
            this.btnAssetLedger.UseVisualStyleBackColor = true;
            this.btnAssetLedger.Click += new System.EventHandler(this.btnAssetLedger_Click);
            // 
            // btnDepreciation
            // 
            this.btnDepreciation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDepreciation.FlatAppearance.BorderSize = 0;
            this.btnDepreciation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepreciation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDepreciation.ForeColor = System.Drawing.SystemColors.Control;
            this.btnDepreciation.Location = new System.Drawing.Point(0, 225);
            this.btnDepreciation.Name = "btnDepreciation";
            this.btnDepreciation.Size = new System.Drawing.Size(150, 45);
            this.btnDepreciation.TabIndex = 5;
            this.btnDepreciation.Text = "Depreciation";
            this.btnDepreciation.UseVisualStyleBackColor = true;
            this.btnDepreciation.Click += new System.EventHandler(this.btnDepreciation_Click);
            // 
            // btnAssetMaster
            // 
            this.btnAssetMaster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssetMaster.FlatAppearance.BorderSize = 0;
            this.btnAssetMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssetMaster.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssetMaster.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAssetMaster.Location = new System.Drawing.Point(0, 180);
            this.btnAssetMaster.Name = "btnAssetMaster";
            this.btnAssetMaster.Size = new System.Drawing.Size(150, 45);
            this.btnAssetMaster.TabIndex = 4;
            this.btnAssetMaster.Text = "Asset Master";
            this.btnAssetMaster.UseVisualStyleBackColor = true;
            this.btnAssetMaster.Click += new System.EventHandler(this.btnAssetMaster_Click);
            // 
            // btnAssetCategories
            // 
            this.btnAssetCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssetCategories.FlatAppearance.BorderSize = 0;
            this.btnAssetCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssetCategories.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssetCategories.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAssetCategories.Location = new System.Drawing.Point(0, 135);
            this.btnAssetCategories.Name = "btnAssetCategories";
            this.btnAssetCategories.Size = new System.Drawing.Size(150, 45);
            this.btnAssetCategories.TabIndex = 3;
            this.btnAssetCategories.Text = "Asset Categories";
            this.btnAssetCategories.UseVisualStyleBackColor = true;
            this.btnAssetCategories.Click += new System.EventHandler(this.btnAssetCategories_Click);
            // 
            // btnAssetSetup
            // 
            this.btnAssetSetup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssetSetup.FlatAppearance.BorderSize = 0;
            this.btnAssetSetup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssetSetup.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssetSetup.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAssetSetup.Location = new System.Drawing.Point(0, 315);
            this.btnAssetSetup.Name = "btnAssetSetup";
            this.btnAssetSetup.Size = new System.Drawing.Size(150, 45);
            this.btnAssetSetup.TabIndex = 2;
            this.btnAssetSetup.Text = "Asset Setup";
            this.btnAssetSetup.UseVisualStyleBackColor = true;
            this.btnAssetSetup.Click += new System.EventHandler(this.btnAssetSetup_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.Control;
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(150, 45);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(150, 50);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1114, 631);
            this.pnlContent.TabIndex = 2;
            // 
            // btnJournalCreation
            // 
            this.btnJournalCreation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJournalCreation.FlatAppearance.BorderSize = 0;
            this.btnJournalCreation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJournalCreation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJournalCreation.ForeColor = System.Drawing.SystemColors.Control;
            this.btnJournalCreation.Location = new System.Drawing.Point(0, 90);
            this.btnJournalCreation.Name = "btnJournalCreation";
            this.btnJournalCreation.Size = new System.Drawing.Size(150, 45);
            this.btnJournalCreation.TabIndex = 8;
            this.btnJournalCreation.Text = "Journal Creation";
            this.btnJournalCreation.UseVisualStyleBackColor = true;
            this.btnJournalCreation.Click += new System.EventHandler(this.btnJournalCreation_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnAssetCategories;
        private System.Windows.Forms.Button btnAssetSetup;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnAssetLedger;
        private System.Windows.Forms.Button btnDepreciation;
        private System.Windows.Forms.Button btnAssetMaster;
        private System.Windows.Forms.Panel pnlContent;
        private AssetSetupControl userControl11;
        private AssetSetupControl assetSetupControl1;
        private System.Windows.Forms.Label txtDate;
        private System.Windows.Forms.Label txtCompany;
        private System.Windows.Forms.Button btnJnlType;
        private System.Windows.Forms.Button btnJournalCreation;
    }
}

