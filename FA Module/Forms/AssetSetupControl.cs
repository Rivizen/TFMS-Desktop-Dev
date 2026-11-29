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
        public AssetSetupControl()
        {
            InitializeComponent();
            period_load();
            CmbExpenseJournal_load();

        }

        private void period_load()
        {
            period_master curPeriod = RuntimeValues.LoggedPeriod;
            txtPeriodStart.Text = curPeriod.start_date.ToString();
            txtPeriodEnd.Text = curPeriod.end_date.ToString();
        }

        private void CmbExpenseJournal_load()
        {
            using (var db = new tfmsEntities())
            {
                int id = db.sys_journal_type.Where(t => t.type_code == "FA").FirstOrDefault().id;
                var journals = db.journal
                    .Where(j => j.journal_type_id == id)
                    .Select(j => new
                    {
                        j.id,
                        DisplayName = j.journal_code + " - " + j.journal_name
                    })
                    .ToList();
                cmbExpenseJournal.DataSource = journals;
                cmbExpenseJournal.DisplayMember = "DisplayName";
                cmbExpenseJournal.ValueMember = "id";
            }
            cmbExpenseJournal.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rdoPeriodWise.Checked = false;
            rdoQuarterly.Checked = false;
            rdoYearly.Checked = false;
            cmbCalculationMethod.SelectedIndex = -1;
            cmbExpenseJournal.SelectedIndex = -1;
            txtAssetNoFormat.Clear();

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

            if (rdoPeriodWise.Checked == false && rdoQuarterly.Checked == false && rdoYearly.Checked == false)
            {
                MessageBox.Show("Please select a Depreciation Method.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAssetNoFormat.Text))
            {
                MessageBox.Show("Please enter an Asset Number Format.");
                return;
            }

            try
            {
                using (var db = new tfmsEntities())
                {
                    if (db.a_asset_setup.Where(j => j.asset_no_method == txtAssetNoFormat.Text.Trim()).Any())
                    {
                        MessageBox.Show("Asset Number Format already exists. Please enter a different format.");
                        return;
                    }

                    DialogResult result = MessageBox.Show("Are you sure you want to save the Asset Setup?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }

                    //MessageBox.Show(cmbExpenseJournal.SelectedValue.ToString());

                    a_asset_setup setup = new a_asset_setup
                    {
                        created_by = RuntimeValues.CurrentUser.id,
                        created_date = DateTime.Now,
                        updated_by = RuntimeValues.CurrentUser.id,
                        updated_date = DateTime.Now,
                        company_id = RuntimeValues.CurrentCompany.id,
                        cur_period_id = RuntimeValues.LoggedPeriod.id,
                        cur_period_start = RuntimeValues.LoggedPeriod.start_date ?? DateTime.Now,
                        cur_period_end = RuntimeValues.LoggedPeriod.end_date ?? DateTime.Now,
                        period_expenses_gen = rdoPeriodWise.Checked,
                        yearly_expenses_gen = rdoYearly.Checked,
                        quartly_expenses_gen = rdoQuarterly.Checked,
                        calculation_method = cmbCalculationMethod.SelectedItem.ToString(),
                        asset_expense_journal = Convert.ToInt32(cmbExpenseJournal.SelectedValue),
                        asset_no_method = txtAssetNoFormat.Text.Trim()
                    };

                   
                    db.a_asset_setup.Add(setup);
                    db.SaveChanges();

                    MessageBox.Show("Asset Setup saved successfully!");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the Asset Setup: " + ex.ToString());



            }
        }
    }
}
