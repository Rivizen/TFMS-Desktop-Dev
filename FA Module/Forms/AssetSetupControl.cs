using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class AssetSetupControl : UserControl
    {
        private enum FormMode
        {
            View,
            New,
            Edit
        }

        private FormMode currentMode = FormMode.View;
        private int? currentSetupId = null;
        private bool hasAssets = false;
        public AssetSetupControl()
        {
            InitializeComponent();
            period_load();
            loadCmb();
            LoadSetup();
            SetFormMode(FormMode.View);
        }

        private void period_load()
        {
            var curPeriod = RuntimeValues.LoggedPeriod;

            txtPeriodStart.Text = curPeriod?.start_date?.ToString("dd/MM/yyyy") ?? "";
            txtPeriodEnd.Text = curPeriod?.end_date?.ToString("dd/MM/yyyy") ?? "";
        }

        private void LoadSetup()
        {
            using (var db = new tfmsEntities())
            {
                var setup = db.a_asset_setup.FirstOrDefault(x => x.company_id == RuntimeValues.CurrentCompany.id);

                if (setup == null)
                {
                    currentSetupId = null;
                    hasAssets = false;
                    return;
                }

                currentSetupId = setup.id;
                txtPeriodStart.Text = setup.cur_period_start.ToString("dd/MM/yyyy");
                txtPeriodEnd.Text = setup.cur_period_end.ToString("dd/MM/yyyy");

                hasAssets = db.a_asset_master.Any(x => x.company_id == RuntimeValues.CurrentCompany.id);

                rdoPeriodWise.Checked = setup.period_expenses_gen == true;
                rdoQuarterly.Checked = setup.quartly_expenses_gen == true;
                rdoYearly.Checked = setup.yearly_expenses_gen == true;

                cmbCalculationMethod.SelectedItem = setup.calculation_method;
                cmbExpenseJournal.SelectedValue = setup.asset_expense_journal;
                txtAssetNoFormat.Text = setup.asset_no_method;
            }
        }

        private void SetFormMode(FormMode mode)
        {
            currentMode = mode;

            bool editable = mode == FormMode.New || mode == FormMode.Edit;

            cmbCalculationMethod.Enabled = editable;
            cmbExpenseJournal.Enabled = editable;
            rdoPeriodWise.Enabled = editable;
            rdoQuarterly.Enabled = editable;
            rdoYearly.Enabled = editable;
            txtAssetNoFormat.Enabled = editable;
            btnSave.Enabled = editable;
            btnClear.Enabled = editable;
            btnNew.Enabled = mode == FormMode.View && currentSetupId == null;
            btnEdit.Enabled = mode == FormMode.View && currentSetupId != null;

            if (mode == FormMode.Edit && hasAssets)
            {
                txtAssetNoFormat.Enabled = false;

                rdoPeriodWise.Enabled = false;
                rdoQuarterly.Enabled = false;
                rdoYearly.Enabled = false;
            }
        }

        private void loadCmb()
        {
            int id = 0;
            using (var db = new tfmsEntities())
            {
                sys_journal_type FaType = db.sys_journal_type.FirstOrDefault(t => t.type_code == "FA");
                if (FaType != null)
                {
                    id = FaType.id;
                }

                var journals = db.journal
                    .Where(j => j.journal_type_id == id && j.company_id == RuntimeValues.CurrentCompany.id)
                    .Select(j => new
                    {
                        j.id,
                        DisplayName = j.journal_code + " - " + j.journal_name
                    })
                    .ToList();
                cmbExpenseJournal.DataSource = journals;
                cmbExpenseJournal.DisplayMember = "DisplayName";
                cmbExpenseJournal.ValueMember = "id";

                hasAssets = db.a_asset_master.Any(x => x.company_id == RuntimeValues.CurrentCompany.id);
            }
            cmbExpenseJournal.SelectedIndex = -1;
        }

        private void ClearForm()
        {
            rdoPeriodWise.Checked = false;
            rdoQuarterly.Checked = false;
            rdoYearly.Checked = false;

            cmbCalculationMethod.SelectedIndex = -1;
            cmbExpenseJournal.SelectedIndex = -1;

            txtAssetNoFormat.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();

            currentSetupId = null;
            hasAssets = false;

            SetFormMode(FormMode.New);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentSetupId == null)
            {
                MessageBox.Show("No Asset Setup record selected.");
                return;
            }

            SetFormMode(FormMode.Edit);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (currentMode == FormMode.New || currentMode == FormMode.Edit)
            {
                LoadSetup();
                SetFormMode(FormMode.View);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbExpenseJournal.SelectedValue == null)
            {
                MessageBox.Show("Please select an Asset Expense Journal.");
                return;
            }

            if (cmbCalculationMethod.SelectedItem == null)
            {
                MessageBox.Show("Please select a Calculation Method.");
                return;
            }

            if (!rdoPeriodWise.Checked && !rdoQuarterly.Checked && !rdoYearly.Checked)
            {
                MessageBox.Show("Please select a Depreciation Method.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAssetNoFormat.Text))
            {
                MessageBox.Show("Please enter an Asset Number Format.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to save the Asset Setup?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var db = new tfmsEntities())
                {
                    int companyId = RuntimeValues.CurrentCompany.id;
                    int userId = RuntimeValues.CurrentUser.id;

                    bool duplicate = db.a_asset_setup.Any(x =>
                        x.company_id == companyId &&
                        x.asset_no_method == txtAssetNoFormat.Text.Trim() &&
                        x.id != (currentSetupId ?? 0));

                    if (duplicate)
                    {
                        MessageBox.Show("Asset Number Format already exists. Please enter a different format.");
                        return;
                    }

                    a_asset_setup setup;

                    if (currentMode == FormMode.New)
                    {
                        var currentPeriod = RuntimeValues.LoggedPeriod;

                        if (currentPeriod == null || !currentPeriod.start_date.HasValue || !currentPeriod.end_date.HasValue)
                        {
                            MessageBox.Show(
                                "Current accounting period is not available.",
                                "Validation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        setup = new a_asset_setup();

                        setup.created_by = userId;
                        setup.created_date = DateTime.Now;
                        setup.company_id = companyId;

                        setup.cur_period_id = currentPeriod.id;
                        setup.cur_period_start = currentPeriod.start_date.Value;
                        setup.cur_period_end = currentPeriod.end_date.Value;

                        db.a_asset_setup.Add(setup);
                    }
                    else if (currentMode == FormMode.Edit)
                    {
                        setup = db.a_asset_setup.FirstOrDefault(x => x.id == currentSetupId && x.company_id == companyId);

                        if (setup == null)
                        {
                            MessageBox.Show("Asset Setup record not found.");
                            return;
                        }

                        hasAssets = db.a_asset_master.Any(x => x.company_id == companyId);

                        if (hasAssets)
                        {
                            txtAssetNoFormat.Text = setup.asset_no_method;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select New or Edit first.");
                        return;
                    }

                    setup.updated_by = userId;
                    setup.updated_date = DateTime.Now;

                    setup.calculation_method = cmbCalculationMethod.SelectedItem.ToString();
                    setup.asset_expense_journal = Convert.ToInt32(cmbExpenseJournal.SelectedValue);

                    if (!hasAssets)
                    {
                        setup.asset_no_method = txtAssetNoFormat.Text.Trim();
                        setup.period_expenses_gen = rdoPeriodWise.Checked;
                        setup.yearly_expenses_gen = rdoYearly.Checked;
                        setup.quartly_expenses_gen = rdoQuarterly.Checked;
                    }

                    db.SaveChanges();
                    MessageBox.Show("Asset Setup saved successfully!");

                }

                LoadSetup();
                SetFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving Asset Setup: " + ex.Message);
            }
        }

    }
}
