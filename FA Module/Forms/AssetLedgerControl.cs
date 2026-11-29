
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class AssetLedgerControl : UserControl
    {
        private enum FormMode
        {
            View,
            New
        }

        private FormMode currentMode = FormMode.View;

        private bool isLoading = false;

        private class LookupItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }

        public AssetLedgerControl()
        {
            InitializeComponent();

            Load += AssetLedgerControl_Load;

            dgvLedger.SelectionChanged += dgvLedger_SelectionChanged;

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            btnRefresh.Click += btnRefresh_Click;

            cmbFilterAsset.SelectedIndexChanged += cmbFilterAsset_SelectedIndexChanged;

            cmbFilterEntryType.SelectedIndexChanged += cmbFilterEntryType_SelectedIndexChanged;
        }

        private void AssetLedgerControl_Load(object sender, EventArgs e)
        {
            isLoading = true;

            ConfigureGrid();
            LoadEntryTypes();
            LoadAssets();
            LoadJournals();
            LoadAccounts();
            LoadPeriods();

            LoadLedger();

            SetFormMode(FormMode.View);

            isLoading = false;
        }

        private void ConfigureGrid()
        {
            dgvLedger.AutoGenerateColumns = false;
            dgvLedger.ReadOnly = true;
            dgvLedger.AllowUserToAddRows = false;
            dgvLedger.AllowUserToDeleteRows = false;
            dgvLedger.MultiSelect = false;
            dgvLedger.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLedger.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvLedger.Columns.Clear();

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id",
                HeaderText = "ID",
                DataPropertyName = "id"
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "tran_date",
                HeaderText = "Transaction Date",
                DataPropertyName = "tran_date"
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "asset_no",
                HeaderText = "Asset No",
                DataPropertyName = "asset_no"
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "entry_type",
                HeaderText = "Entry Type",
                DataPropertyName = "entry_type"
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ref_no",
                HeaderText = "Reference",
                DataPropertyName = "ref_no"
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "amount",
                HeaderText = "Amount",
                DataPropertyName = "amount",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvLedger.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "post_status",
                HeaderText = "Posted",
                DataPropertyName = "post_status"
            });
        }

        private void LoadEntryTypes()
        {
            cmbEntryType.Items.Clear();

            cmbEntryType.Items.Add("Re-Value");
            cmbEntryType.Items.Add("Other");

            cmbFilterEntryType.Items.Clear();
            cmbFilterEntryType.Items.Add("All");
            cmbFilterEntryType.Items.Add("Addition");
            cmbFilterEntryType.Items.Add("Depreciation");
            cmbFilterEntryType.Items.Add("Disposal");
            cmbFilterEntryType.Items.Add("Re-Value");
            cmbFilterEntryType.Items.Add("Other");

            cmbFilterEntryType.SelectedIndex = 0;
        }

        private void LoadAssets()
        {
            using (var db = new tfmsEntities())
            {
                var companyId = RuntimeValues.CurrentCompany.id;

                var assets = db.a_asset_master
                    .Where(x => x.company_id == companyId)
                    .Select(x => new LookupItem
                    {
                        Id = x.id,
                        Name = x.asset_no + " - " + x.asset_name
                    })
                    .ToList();

                cmbAsset.DataSource = assets.ToList();
                cmbAsset.DisplayMember = "Name";
                cmbAsset.ValueMember = "Id";

                var filterAssets = assets.ToList();

                filterAssets.Insert(0, new LookupItem
                {
                    Id = 0,
                    Name = "All Assets"
                });

                cmbFilterAsset.DataSource = filterAssets;
                cmbFilterAsset.DisplayMember = "Name";
                cmbFilterAsset.ValueMember = "Id";
            }
        }

        private void LoadJournals()
        {
            using (var db = new tfmsEntities())
            {
                var journals = db.journal
                    .Select(x => new LookupItem
                    {
                        Id = x.id,
                        Name = x.id.ToString() + " - " + x.journal_name
                    })
                    .ToList();

                cmbJournal.DataSource = journals;
                cmbJournal.DisplayMember = "Name";
                cmbJournal.ValueMember = "Id";
            }
        }

        private void LoadAccounts()
        {
            using (var db = new tfmsEntities())
            {
                var accounts = db.account_master
                    .Select(x => new LookupItem
                    {
                        Id = x.id,
                        Name = x.id.ToString() + " - " + x.account_code
                    })
                    .ToList();

                cmbAccount.DataSource = accounts;
                cmbAccount.DisplayMember = "Name";
                cmbAccount.ValueMember = "Id";
            }
        }

        private void LoadPeriods()
        {
            if (RuntimeValues.LoggedPeriod != null)
            {
                txtPeriod.Text = RuntimeValues.LoggedPeriod.id.ToString();
            }
        }

        private void SetFormMode(FormMode mode)
        {
            currentMode = mode;

            bool isNew = mode == FormMode.New;

            cmbEntryType.Enabled = isNew;
            cmbAsset.Enabled = isNew;

            dtpTransactionDate.Enabled = isNew;

            cmbJournal.Enabled = isNew;
            cmbAccount.Enabled = isNew;

            txtReferenceNo.ReadOnly = !isNew;
            numQuantity.ReadOnly = !isNew;
            numAmount.ReadOnly = !isNew;

            txtRemarks.ReadOnly = !isNew;
            txtNotes.ReadOnly = !isNew;

            txtPeriod.ReadOnly = true;

            btnNew.Enabled = !isNew;
            btnSave.Enabled = isNew;
            btnCancel.Enabled = isNew;

            dgvLedger.Enabled = !isNew;
        }

        private void ClearFields()
        {
            cmbEntryType.SelectedIndex = -1;
            cmbAsset.SelectedIndex = -1;

            cmbJournal.SelectedIndex = -1;
            cmbAccount.SelectedIndex = -1;

            dtpTransactionDate.Value = DateTime.Today;

            txtReferenceNo.Clear();
            txtRemarks.Clear();
            txtNotes.Clear();

            numQuantity.Value = 0;
            numAmount.Value = 0;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetFormMode(FormMode.New);
        }

        private void dgvLedger_SelectionChanged(object sender, EventArgs e)
        {

            if (isLoading ||  currentMode == FormMode.New || dgvLedger.CurrentRow == null)
                return;

            var selected = dgvLedger.CurrentRow.DataBoundItem.GetType().GetProperty("Record")?.GetValue(dgvLedger.CurrentRow.DataBoundItem) as a_asset_ledger;

            if (selected == null)
                return;

            DisplayLedgerRecord(selected);
        }

        private void DisplayLedgerRecord(a_asset_ledger record)
        {
            isLoading = true;

            SetFormMode(FormMode.View);

            cmbEntryType.SelectedItem = record.entry_type;

            SelectComboValue(cmbAsset, record.asset_id);
            SelectComboValue(cmbJournal, record.journal_id);
            SelectComboValue(cmbAccount, record.account_id);

            dtpTransactionDate.Value = record.tran_date ?? DateTime.Today;

            txtReferenceNo.Text = record.ref_no ?? "";

            numQuantity.Value = Math.Min(numQuantity.Maximum, Math.Max(numQuantity.Minimum, Convert.ToDecimal(record.quantity)));

            numAmount.Value = Math.Min(numAmount.Maximum, Math.Max(numAmount.Minimum, Convert.ToDecimal(record.amount)));

            txtRemarks.Text = record.remarks ?? "";
            txtNotes.Text = record.notes ?? "";

            isLoading = false;
        }

        private void SelectComboValue(ComboBox combo, object value)
        {
            if (value == null)
            {
                combo.SelectedIndex = -1;
                return;
            }

            combo.SelectedValue = Convert.ToInt32(value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentMode != FormMode.New)
                return;

            if (!ValidateFields())
                return;

            try
            {
                using (var db = new tfmsEntities())
                using (var transaction = db.Database.BeginTransaction())
                {
                    var selectedAssetId =
                        Convert.ToInt32(cmbAsset.SelectedValue);

                    var asset = db.a_asset_master.FirstOrDefault(
                        x => x.id == selectedAssetId &&
                             x.company_id == RuntimeValues.CurrentCompany.id);

                    if (asset == null)
                    {
                        MessageBox.Show("Selected asset was not found.");
                        return;
                    }

                    var period = RuntimeValues.LoggedPeriod;

                    if (period == null)
                    {
                        MessageBox.Show("Current accounting period is not available.");
                        return;
                    }

                    var record = new a_asset_ledger
                    {
                        created_by = RuntimeValues.CurrentUser.id,
                        created_date = DateTime.Now,

                        company_id = RuntimeValues.CurrentCompany.id,

                        entry_type = cmbEntryType.SelectedItem.ToString(),

                        asset_type_id = asset.asset_type_id,
                        asset_id = asset.id,

                        tran_date = dtpTransactionDate.Value.Date,

                        journal_id = Convert.ToInt32(cmbJournal.SelectedValue),

                        period_id = period.id,

                        account_id = Convert.ToInt32(cmbAccount.SelectedValue),

                        ref_no = txtReferenceNo.Text.Trim(),

                        quantity = numQuantity.Value,
                        amount = numAmount.Value,

                        line_status = true,
                        post_status = false,

                        remarks = txtRemarks.Text.Trim(),
                        notes = txtNotes.Text.Trim()
                    };

                    db.a_asset_ledger.Add(record);

                    db.SaveChanges();

                    transaction.Commit();
                }

                MessageBox.Show(
                    "Ledger transaction saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                SetFormMode(FormMode.View);

                LoadLedger();

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving ledger transaction:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (cmbEntryType.SelectedIndex == -1)
            {
                MessageBox.Show("Select an entry type.");
                cmbEntryType.Focus();
                return false;
            }

            if (cmbAsset.SelectedIndex == -1 || cmbAsset.SelectedValue == null)
            {
                MessageBox.Show("Select an asset.");
                cmbAsset.Focus();
                return false;
            }

            if (cmbJournal.SelectedValue == null || cmbAccount.SelectedValue == null)
            {
                MessageBox.Show("Select a journal and account.");
                return false;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Enter a valid amount.");
                numAmount.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReferenceNo.Text))
            {
                MessageBox.Show("Enter a reference number.");
                txtReferenceNo.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetFormMode(FormMode.View);

            ClearFields();

            if (dgvLedger.Rows.Count > 0)
                DisplayCurrentGridRecord();
        }

        private void DisplayCurrentGridRecord()
        {
            if (dgvLedger.CurrentRow == null)
                return;

            var record = dgvLedger.CurrentRow.DataBoundItem as a_asset_ledger;

            if (record != null)
                DisplayLedgerRecord(record);
        }

        private void LoadLedger()
        {
            int companyId = RuntimeValues.CurrentCompany.id;

            int selectedAssetId = 0;

            if (cmbFilterAsset.SelectedValue != null)
                int.TryParse( cmbFilterAsset.SelectedValue.ToString(), out selectedAssetId);

            string entryType = cmbFilterEntryType.SelectedItem?.ToString() ?? "All";

            using (var db = new tfmsEntities())
            {
                var query = db.a_asset_ledger.Where(x => x.company_id == companyId);

                if (selectedAssetId > 0)
                {
                    query = query.Where(x => x.asset_id == selectedAssetId);
                }

                if (entryType != "All")
                {
                    query = query.Where(x => x.entry_type == entryType);
                }

                var records = query.OrderByDescending(x => x.tran_date).ToList();

                var assetLookup = db.a_asset_master
                    .Where(x => x.company_id == companyId)
                    .ToDictionary(x => x.id, x => x.asset_no);

                var displayRecords = records.Select(x => new
                {
                    id = x.id,
                    tran_date = x.tran_date,
                    asset_no = assetLookup.ContainsKey(x.asset_id ?? 0) ? assetLookup[x.asset_id ?? 0] : "",
                    entry_type = x.entry_type,
                    ref_no = x.ref_no,
                    amount = x.amount,
                    post_status = x.post_status,
                    Record = x
                }).ToList();

                dgvLedger.DataSource = displayRecords;
            }
        }

        private void cmbFilterAsset_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!isLoading)
                LoadLedger();
        }

        private void cmbFilterEntryType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!isLoading)
                LoadLedger();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLedger();
        }
    }
}
