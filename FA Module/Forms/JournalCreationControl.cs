using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Data.Entity;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class JournalCreationControl : UserControl
    {
        private enum FormMode { View, New, Edit }

        private class LookupItem
        {
            public int Id { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string DisplayName { get; set; }
        }

        private class JournalGridRow
        {
            public int id { get; set; }
            public string journal_code { get; set; }
            public string journal_name { get; set; }
            public string journal_type { get; set; }
            public string journal_type_name { get; set; }
            public string debit_account { get; set; }
            public string credit_account { get; set; }
            public string status { get; set; }
            public int? journal_type_id { get; set; }
            public int? debit_account_id { get; set; }
            public int? credit_account_id { get; set; }
        }

        private FormMode currentMode = FormMode.View;
        private int selectedJournalId;
        private int currentApplicationId;
        private string currentApplicationName = "";
        private List<JournalGridRow> allJournalRows = new List<JournalGridRow>();

        public JournalCreationControl()
        {
            InitializeComponent();
            ConfigureGrid();
            LoadLookups();
            LoadJournals();
            SetFormMode(FormMode.View);
        }

        private void ConfigureGrid()
        {
            dgvJournals.AutoGenerateColumns = true;
            dgvJournals.ReadOnly = true;
            dgvJournals.AllowUserToAddRows = false;
            dgvJournals.AllowUserToDeleteRows = false;
            dgvJournals.MultiSelect = false;
            dgvJournals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJournals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJournals.RowHeadersVisible = false;
        }

        private void LoadLookups()
        {
            try
            {
                int companyId = RuntimeValues.CurrentCompany.id;

                using (var db = new tfmsEntities())
                {
                    var application = db.sys_applications.AsNoTracking()
                        .FirstOrDefault(x =>
                            x.application_code == "FA" &&
                            x.installed == true);

                    if (application == null)
                        throw new Exception("The Fixed Asset application (FA) is not registered as installed.");

                    currentApplicationId = application.id;
                    currentApplicationName = application.application_code + " - " + application.application_name;
                    txtApplication.Text = currentApplicationName;

                    var journalTypes = db.sys_journal_type
                        .AsNoTracking()
                        .Where(x =>
                            (x.company_id == null || x.company_id == companyId) &&
                            (x.used_for == "ALL" ||
                             (x.used_for == "APP" && x.app_id == currentApplicationId)))
                        .OrderBy(x => x.type_code)
                        .Select(x => new LookupItem
                        {
                            Id = x.id,
                            Code = x.type_code,
                            Name = x.type_name,
                            DisplayName = x.type_code + " - " + x.type_name
                        })
                        .ToList();

                    cmbJournalType.DataSource = journalTypes;
                    cmbJournalType.DisplayMember = "DisplayName";
                    cmbJournalType.ValueMember = "Id";
                    cmbJournalType.SelectedIndex = -1;

                    var accounts = db.account_master
                        .AsNoTracking()
                        .Where(x =>
                            x.company_id == companyId &&
                            x.status == true &&
                            x.is_posting == "Y" &&
                            x.is_header != true)
                        .OrderBy(x => x.account_code)
                        .Select(x => new LookupItem
                        {
                            Id = x.id,
                            Code = x.account_code,
                            Name = x.description,
                            DisplayName = x.account_code + " - " + x.description
                        })
                        .ToList();

                    cmbDebitAccount.DataSource = accounts.ToList();
                    cmbDebitAccount.DisplayMember = "DisplayName";
                    cmbDebitAccount.ValueMember = "Id";
                    cmbDebitAccount.SelectedIndex = -1;

                    cmbCreditAccount.DataSource = accounts.ToList();
                    cmbCreditAccount.DisplayMember = "DisplayName";
                    cmbCreditAccount.ValueMember = "Id";
                    cmbCreditAccount.SelectedIndex = -1;
                }

                btnNew.Enabled = true;
            }
            catch (Exception ex)
            {
                currentApplicationId = 0;
                MessageBox.Show(
                    "Error loading Journal Creation lookups:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnNew.Enabled = false;
            }
        }

        private void LoadJournals()
        {
            try
            {
                int companyId = RuntimeValues.CurrentCompany.id;

                using (var db = new tfmsEntities())
                {
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Configuration.LazyLoadingEnabled = false;

                    var typeLookup = db.sys_journal_type.AsNoTracking().ToList()
                        .ToDictionary(
                            x => x.id,
                            x => (x.type_code ?? "") + " - " + (x.type_name ?? ""));

                    var accountLookup = db.account_master.AsNoTracking().Where(x => x.company_id == companyId).ToList()
                        .ToDictionary(
                            x => x.id,
                            x => (x.account_code ?? "") + " - " + (x.description ?? ""));

                    var records = db.journal.AsNoTracking()
                        .Where(x =>
                            x.company_id == companyId &&
                            x.app_id == currentApplicationId)
                        .OrderBy(x => x.journal_code).ToList();

                    allJournalRows = records.Select(x => new JournalGridRow
                    {
                        id = x.id,
                        journal_code = x.journal_code,
                        journal_name = x.journal_name,
                        journal_type = x.journal_type,
                        journal_type_name = x.journal_type_id.HasValue && typeLookup.ContainsKey(x.journal_type_id.Value)
                                ? typeLookup[x.journal_type_id.Value]
                                : (x.journal_type ?? ""),
                        debit_account = x.debit_account_id.HasValue && accountLookup.ContainsKey(x.debit_account_id.Value)
                                ? accountLookup[x.debit_account_id.Value]
                                : (x.debit_account ?? ""),
                        credit_account = x.credit_account_id.HasValue && accountLookup.ContainsKey(x.credit_account_id.Value)
                                ? accountLookup[x.credit_account_id.Value]
                                : (x.credit_account ?? ""),
                        status = x.status.ToString() ?? "false",
                        journal_type_id = x.journal_type_id,
                        debit_account_id = x.debit_account_id,
                        credit_account_id = x.credit_account_id
                    }).ToList();

                    BindJournalGrid(allJournalRows);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading journals:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BindJournalGrid(List<JournalGridRow> rows)
        {
            dgvJournals.DataSource = null;
            dgvJournals.DataSource = rows;

            HideColumn("id");
            HideColumn("journal_type_id");
            HideColumn("debit_account_id");
            HideColumn("credit_account_id");

            SetColumnHeader("journal_code", "Journal Code");
            SetColumnHeader("journal_name", "Journal Name");
            SetColumnHeader("journal_type", "Type Code");
            SetColumnHeader("journal_type_name", "Journal Type");
            SetColumnHeader("debit_account", "Debit Account");
            SetColumnHeader("credit_account", "Credit Account");
            SetColumnHeader("status", "Active");

            lblRecordCount.Text = "Journals (" + rows.Count + ")";
            dgvJournals.ClearSelection();
        }

        private void HideColumn(string name)
        {
            if (dgvJournals.Columns[name] != null)
                dgvJournals.Columns[name].Visible = false;
        }

        private void SetColumnHeader(string name, string header)
        {
            if (dgvJournals.Columns[name] != null)
                dgvJournals.Columns[name].HeaderText = header;
        }

        private void SetFormMode(FormMode mode)
        {
            currentMode = mode;
            bool editable = mode == FormMode.New || mode == FormMode.Edit;

            txtJournalName.ReadOnly = !editable;
            txtJournalCode.ReadOnly = !editable;
            cmbJournalType.Enabled = editable;
            cmbDebitAccount.Enabled = editable;
            cmbCreditAccount.Enabled = editable;
            chkStatus.Enabled = editable;
            txtApplication.ReadOnly = true;

            btnNew.Enabled = mode == FormMode.View && currentApplicationId > 0;
            btnEdit.Enabled = mode == FormMode.View && selectedJournalId > 0;
            btnSave.Enabled = editable;
            btnCancel.Enabled = editable;
            dgvJournals.Enabled = mode == FormMode.View;
        }

        private void ClearFields()
        {
            selectedJournalId = 0;
            txtJournalName.Clear();
            txtJournalCode.Clear();
            cmbJournalType.SelectedIndex = -1;
            cmbDebitAccount.SelectedIndex = -1;
            cmbCreditAccount.SelectedIndex = -1;
            txtApplication.Text = currentApplicationName;
            chkStatus.Checked = true;
            dgvJournals.ClearSelection();
        }

        private void LoadSelectedRecord(JournalGridRow row)
        {
            if (row == null)
                return;

            selectedJournalId = row.id;
            txtJournalName.Text = row.journal_name ?? "";
            txtJournalCode.Text = row.journal_code ?? "";

            if (row.journal_type_id.HasValue)
                cmbJournalType.SelectedValue = row.journal_type_id.Value;
            else
                cmbJournalType.SelectedIndex = -1;

            if (row.debit_account_id.HasValue)
                cmbDebitAccount.SelectedValue = row.debit_account_id.Value;
            else
                cmbDebitAccount.SelectedIndex = -1;

            if (row.credit_account_id.HasValue)
                cmbCreditAccount.SelectedValue = row.credit_account_id.Value;
            else
                cmbCreditAccount.SelectedIndex = -1;

            chkStatus.Checked = bool.Parse(row.status);
            txtApplication.Text = currentApplicationName;
            SetFormMode(FormMode.View);
        }

        private bool ValidateFields()
        {
            string name = txtJournalName.Text.Trim();
            string code = txtJournalCode.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name) || name.Length > 20)
            {
                MessageBox.Show("Enter a Journal Name (maximum 20 characters).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJournalName.Focus();
                return false;
            }

            if (code.Length != 3 || !code.All(char.IsLetterOrDigit))
            {
                MessageBox.Show("Journal Code must contain exactly 3 letters or numbers.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJournalCode.Focus();
                return false;
            }

            if (cmbJournalType.SelectedValue == null)
            {
                MessageBox.Show("Please select a Journal Type.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbJournalType.Focus();
                return false;
            }

            if (cmbDebitAccount.SelectedValue == null)
            {
                MessageBox.Show("Please select a Debit Account.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDebitAccount.Focus();
                return false;
            }

            if (cmbCreditAccount.SelectedValue == null)
            {
                MessageBox.Show("Please select a Credit Account.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCreditAccount.Focus();
                return false;
            }

            if (currentApplicationId <= 0)
            {
                MessageBox.Show("The Fixed Asset application could not be identified.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SaveRecord()
        {
            if (currentMode != FormMode.New && currentMode != FormMode.Edit)
                return;

            if (!ValidateFields())
                return;

            if (MessageBox.Show(
                "Are you sure you want to save this Journal?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int companyId = RuntimeValues.CurrentCompany.id;
                int userId = RuntimeValues.CurrentUser.id;
                string code = txtJournalCode.Text.Trim().ToUpperInvariant();

                using (var db = new tfmsEntities())
                {
                    bool duplicateCode = db.journal.Any(x =>
                        x.company_id == companyId &&
                        x.id != selectedJournalId &&
                        x.journal_code != null &&
                        x.journal_code.ToUpper() == code);

                    if (duplicateCode)
                    {
                        MessageBox.Show("This Journal Code already exists for your company.",
                            "Duplicate Journal Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtJournalCode.Focus();
                        return;
                    }

                    var application = db.sys_applications.FirstOrDefault(x =>
                        x.id == currentApplicationId &&
                        x.application_code == "FA" &&
                        x.installed == true);

                    if (application == null)
                        throw new Exception("The Fixed Asset application is not installed.");

                    int typeId = Convert.ToInt32(cmbJournalType.SelectedValue);
                    int debitId = Convert.ToInt32(cmbDebitAccount.SelectedValue);
                    int creditId = Convert.ToInt32(cmbCreditAccount.SelectedValue);

                    var journalType = db.sys_journal_type.FirstOrDefault(x =>
                        x.id == typeId &&
                        (x.company_id == null || x.company_id == companyId) &&
                        (x.used_for == "ALL" || (x.used_for == "APP" && x.app_id == currentApplicationId)));

                    if (journalType == null)
                        throw new Exception("The selected Journal Type is not available to the Fixed Asset application.");

                    var debitAccount = db.account_master.FirstOrDefault(x =>
                        x.id == debitId && x.company_id == companyId && x.status == true && x.is_posting == "Y" && x.is_header != true);

                    if (debitAccount == null)
                        throw new Exception("The selected Debit Account is not an active posting account for this company.");

                    var creditAccount = db.account_master.FirstOrDefault(x =>
                        x.id == creditId && x.company_id == companyId && x.status == true && x.is_posting == "Y" && x.is_header != true);

                    if (creditAccount == null)
                        throw new Exception("The selected Credit Account is not an active posting account for this company.");

                    journal record;

                    if (currentMode == FormMode.New)
                    {
                        record = new journal
                        {
                            company_id = companyId,
                            created_by = userId,
                            created_date = DateTime.Now
                        };
                        db.journal.Add(record);
                    }
                    else
                    {
                        record = db.journal.FirstOrDefault(x =>
                            x.id == selectedJournalId &&
                            x.company_id == companyId &&
                            x.app_id == currentApplicationId);

                        if (record == null)
                            throw new Exception("The selected Journal record could not be found.");
                    }

                    record.journal_name = txtJournalName.Text.Trim();
                    record.journal_type = (journalType.type_code ?? "").Trim();
                    record.journal_code = code;

                    record.debit_account = (debitAccount.account_code ?? "").Trim();
                    record.debit_account_id = debitAccount.id;
                    record.credit_account = (creditAccount.account_code ?? "").Trim();
                    record.credit_account_id = creditAccount.id;

                    record.journal_type_id = journalType.id;
                    record.status = chkStatus.Checked;
                    record.app_id = application.id;

                    if (currentMode == FormMode.Edit)
                    {
                        record.modified_by = userId;
                        record.modified_date = DateTime.Now;
                    }

                    db.SaveChanges();
                }

                MessageBox.Show("Journal saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadJournals();
                ClearFields();
                SetFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving Journal:\n" + ex.ToString(), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetFormMode(FormMode.New);
            txtJournalName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedJournalId <= 0)
            {
                MessageBox.Show("Please select a Journal to edit.");
                return;
            }

            SetFormMode(FormMode.Edit);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveRecord();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetFormMode(FormMode.View);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLookups();
            LoadJournals();
            ClearFields();
            SetFormMode(FormMode.View);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            var filtered = allJournalRows.Where(x =>
                (x.journal_code ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (x.journal_name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (x.journal_type ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (x.journal_type_name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (x.debit_account ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (x.credit_account ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            BindJournalGrid(filtered);
        }

        private void dgvJournals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentMode != FormMode.View)
                return;

            var row = dgvJournals.Rows[e.RowIndex].DataBoundItem as JournalGridRow;
            LoadSelectedRecord(row);
        }
    }
}
