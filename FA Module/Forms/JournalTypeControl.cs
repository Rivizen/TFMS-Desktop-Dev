using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class JournalTypeControl : UserControl
    {
        private enum FormMode
        {
            View,
            New,
            Edit
        }

        private FormMode currentMode = FormMode.View;
        private int selectedJournalTypeId = 0;

        private List<JournalTypeRow> allJournalTypes = new List<JournalTypeRow>();

        private class ApplicationItem
        {
            public int id { get; set; }
            public string DisplayName { get; set; }
            public string application_code { get; set; }
        }

        private class JournalTypeRow
        {
            public int id { get; set; }
            public string type_code { get; set; }
            public string type_name { get; set; }
            public string used_for { get; set; }
            public int? app_id { get; set; }
            public string application_name { get; set; }
        }

        public JournalTypeControl()
        {
            InitializeComponent();

            LoadApplications();
            LoadJournalTypes();
            SetFormMode(FormMode.View);
        }

        private void LoadApplications()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    var applications = db.sys_applications
                        .Where(x => x.installed == true)
                        .OrderBy(x => x.application_name)
                        .Select(x => new ApplicationItem
                        {
                            id = x.id,
                            application_code = x.application_code,
                            DisplayName = x.application_code + " - " + x.application_name
                        })
                        .ToList();

                    cmbApplication.DataSource = applications;
                    cmbApplication.DisplayMember = "DisplayName";
                    cmbApplication.ValueMember = "id";
                    cmbApplication.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading installed applications:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadJournalTypes()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Configuration.LazyLoadingEnabled = false;

                    var applications = db.sys_applications
                        .ToList()
                        .ToDictionary(x => x.id, x => x.application_name);

                    var records = db.sys_journal_type
                        .AsNoTracking()
                        .OrderBy(x => x.type_code)
                        .ToList();

                    allJournalTypes = records.Select(x => new JournalTypeRow
                    {
                        id = x.id,
                        type_code = x.type_code,
                        type_name = x.type_name,
                        used_for = x.used_for,
                        app_id = x.app_id,
                        application_name = x.app_id.HasValue && applications.ContainsKey(x.app_id.Value)
                            ? applications[x.app_id.Value]
                            : (x.app_id.HasValue ? "Application not found" : "All applications")
                    }).ToList();

                    dgvJournalTypes.DataSource = null;
                    dgvJournalTypes.DataSource = allJournalTypes;

                    dgvJournalTypes.Columns["app_id"].HeaderText = "Application ID";
                    dgvJournalTypes.Columns["type_code"].HeaderText = "Type Code";
                    dgvJournalTypes.Columns["type_name"].HeaderText = "Type Name";
                    dgvJournalTypes.Columns["used_for"].HeaderText = "Used For";
                    dgvJournalTypes.Columns["application_name"].HeaderText = "Application";
                    lblRecordCount.Text = "Journal Types (" + allJournalTypes.Count + ")";
                }

                dgvJournalTypes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading journal types:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetFormMode(FormMode mode)
        {
            currentMode = mode;

            bool editable = mode == FormMode.New || mode == FormMode.Edit;

            txtTypeCode.ReadOnly = !editable;
            txtTypeName.ReadOnly = !editable;
            cmbUsedFor.Enabled = editable;
            cmbApplication.Enabled = editable && cmbUsedFor.Text == "APP";

            btnNew.Enabled = mode == FormMode.View;
            btnEdit.Enabled = mode == FormMode.View && selectedJournalTypeId > 0;
            btnCancel.Enabled = editable;
            btnSave.Enabled = editable;

            if (mode == FormMode.View)
            {
                txtTypeCode.ReadOnly = true;
                txtTypeName.ReadOnly = true;
                cmbUsedFor.Enabled = false;
                cmbApplication.Enabled = false;
            }
        }

        private void ClearFields()
        {
            selectedJournalTypeId = 0;

            txtTypeCode.Clear();
            txtTypeName.Clear();

            cmbUsedFor.SelectedIndex = 0;
            cmbApplication.SelectedIndex = -1;

            dgvJournalTypes.ClearSelection();
            UpdateApplicationSelection();
        }

        private void LoadSelectedRecord(JournalTypeRow row)
        {
            if (row == null)
                return;

            selectedJournalTypeId = row.id;

            txtTypeCode.Text = row.type_code;
            txtTypeName.Text = row.type_name;

            cmbUsedFor.SelectedItem = row.used_for;

            if (row.app_id.HasValue)
                cmbApplication.SelectedValue = row.app_id.Value;
            else
                cmbApplication.SelectedIndex = -1;

            UpdateApplicationSelection();
            SetFormMode(FormMode.View);
        }

        private void UpdateApplicationSelection()
        {
            bool isApp = cmbUsedFor.SelectedItem != null && cmbUsedFor.SelectedItem.ToString() == "APP";

            cmbApplication.Enabled = (currentMode == FormMode.New || currentMode == FormMode.Edit) && isApp;

            if (!isApp)
                cmbApplication.SelectedIndex = -1;
        }

        private bool ValidateFields()
        {
            string code = txtTypeCode.Text.Trim();
            string name = txtTypeName.Text.Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Please enter a Journal Type Code.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypeCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a Journal Type Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypeName.Focus();
                return false;
            }

            if (cmbUsedFor.SelectedItem == null)
            {
                MessageBox.Show("Please select Used For.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUsedFor.Focus();
                return false;
            }

            if (cmbUsedFor.SelectedItem.ToString() == "APP" && cmbApplication.SelectedValue == null)
            {
                MessageBox.Show("Please select an Application.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbApplication.Focus();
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

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to save this Journal Type?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (var db = new tfmsEntities())
                {
                    string code = txtTypeCode.Text.Trim();
                    string usedFor = cmbUsedFor.SelectedItem.ToString();

                    int? appId = usedFor == "APP" ? (int?)Convert.ToInt32(cmbApplication.SelectedValue) : null;

                    bool duplicate = db.sys_journal_type.Any(x =>
                        x.type_code.ToLower() == code.ToLower() && x.id != selectedJournalTypeId);

                    if (duplicate)
                    {
                        MessageBox.Show(
                            "This Journal Type Code already exists.",
                            "Duplicate Record",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        txtTypeCode.Focus();
                        return;
                    }

                    sys_journal_type record;

                    if (currentMode == FormMode.New)
                    {
                        record = new sys_journal_type
                        {
                            created_by = RuntimeValues.CurrentUser.id,
                            created_date = DateTime.Now,
                            company_id = RuntimeValues.CurrentCompany.id
                        };

                        db.sys_journal_type.Add(record);
                    }
                    else
                    {
                        record = db.sys_journal_type.FirstOrDefault(x => x.id == selectedJournalTypeId);

                        if (record == null)
                        {
                            MessageBox.Show("Journal Type record was not found.");
                            return;
                        }
                    }

                    record.type_code = code;
                    record.type_name = txtTypeName.Text.Trim();
                    record.used_for = usedFor;
                    record.app_id = appId;

                    record.updated_by = RuntimeValues.CurrentUser.id;
                    record.updated_date = DateTime.Now;

                    db.SaveChanges();
                }

                MessageBox.Show(
                    "Journal Type saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadJournalTypes();
                ClearFields();
                SetFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving Journal Type:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            cmbUsedFor.SelectedItem = "ALL";
            currentMode = FormMode.New;
            SetFormMode(FormMode.New);
            txtTypeCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedJournalTypeId == 0)
            {
                MessageBox.Show("Please select a Journal Type to edit.");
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
            if (selectedJournalTypeId > 0)
            {
                var selected = allJournalTypes.FirstOrDefault(x => x.id == selectedJournalTypeId);

                if (selected != null)
                    LoadSelectedRecord(selected);
                else
                    ClearFields();
            }
            else
            {
                ClearFields();
            }

            SetFormMode(FormMode.View);
        }

        private void cmbUsedFor_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateApplicationSelection();
        }

        private void dgvJournalTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentMode != FormMode.View)
                return;

            var row = dgvJournalTypes.Rows[e.RowIndex].DataBoundItem as JournalTypeRow;
            LoadSelectedRecord(row);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
            LoadJournalTypes();
            ClearFields();
            SetFormMode(FormMode.View);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            var filtered = allJournalTypes.Where(x =>
                    (!string.IsNullOrEmpty(x.type_code) &&
                     x.type_code.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(x.type_name) &&
                     x.type_name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(x.application_name) &&
                     x.application_name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            dgvJournalTypes.DataSource = null;
            dgvJournalTypes.DataSource = filtered;

            if (dgvJournalTypes.Columns["id"] != null)
                dgvJournalTypes.Columns["id"].Visible = false;

            if (dgvJournalTypes.Columns["app_id"] != null)
                dgvJournalTypes.Columns["app_id"].Visible = false;

            dgvJournalTypes.Columns["type_code"].HeaderText = "Type Code";
            dgvJournalTypes.Columns["type_name"].HeaderText = "Type Name";
            dgvJournalTypes.Columns["used_for"].HeaderText = "Used For";
            dgvJournalTypes.Columns["application_name"].HeaderText = "Application";

            lblRecordCount.Text = "Journal Types (" + filtered.Count + ")";
        }
    }
}
