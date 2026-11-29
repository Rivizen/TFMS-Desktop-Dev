using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class AssetTypeControl : UserControl
    {
        private BindingSource assetTypeBindingSource = new BindingSource();
        private List<a_asset_type_master> allAssetTypes = new List<a_asset_type_master>();
        private int selectedAssetTypeId = 0;
        private enum FormMode
        {
            New,
            Edit,
            View,
            Delete
        }

        private FormMode currentMode = FormMode.View;
        public AssetTypeControl()
        {
            InitializeComponent();
            btnState();
            LoadAssetTypes();
            LoadCmb();
        }

        private void LoadCmb()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    int jid = db.sys_journal_type.Where(t => t.type_code == "FA").FirstOrDefault().id;
                    int aid = db.account_type.Where(t => t.account_type1.Trim() == "FIXED ASSET").FirstOrDefault().id;
                    int did = db.account_type.Where(t => t.account_type1.Trim() == "DEPRECIATION").FirstOrDefault().id;

                    var FAaccounts = db.account_master.Where(j => j.type_id == aid).Select(j => new
                    {
                        j.id,
                        DisplayName = j.account_code + " - " + j.description
                    }).ToList();

                    cmbAssetAccount.DataSource = FAaccounts;
                    cmbAssetAccount.DisplayMember = "DisplayName";
                    cmbAssetAccount.ValueMember = "id";
                    cmbAssetAccount.SelectedIndex = -1;

                    cmbDepreciationAssetAccount.DataSource = FAaccounts;
                    cmbDepreciationAssetAccount.DisplayMember = "DisplayName";
                    cmbDepreciationAssetAccount.ValueMember = "id";
                    cmbDepreciationAssetAccount.SelectedIndex = -1;

                    cmbDepreciationCostAccount.DataSource = db.account_master.Where(j => j.type_id == did).Select(j => new
                    {
                        j.id,
                        DisplayName = j.account_code + " - " + j.description
                    }).ToList();
                    cmbDepreciationCostAccount.DisplayMember = "DisplayName";
                    cmbDepreciationCostAccount.ValueMember = "id";
                    cmbDepreciationCostAccount.SelectedIndex = -1;

                    cmbDepreciationJournal.DataSource = db.journal.Where(j => j.journal_type_id == jid).Select(j => new
                    {
                        j.id,
                        DisplayName = j.journal_code + " - " + j.journal_name
                    }).ToList();
                    cmbDepreciationJournal.DisplayMember = "DisplayName";
                    cmbDepreciationJournal.ValueMember = "id";
                    cmbDepreciationJournal.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading asset types: " + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadAssetTypes()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Configuration.LazyLoadingEnabled = false;

                    allAssetTypes = db.a_asset_type_master
                        .Where(x => x.company_id == RuntimeValues.CurrentCompany.id)
                        .AsNoTracking()
                        .ToList();

                    assetTypeBindingSource.DataSource = allAssetTypes;
                    dgAssetTypes.DataSource = assetTypeBindingSource;

                    if (dgAssetTypes.Columns["journal"] != null)
                    {
                        dgAssetTypes.Columns["journal"].Visible = false;
                    }
                }

                lblListTitle.Text = "Existing Asset Types (" + allAssetTypes.Count + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading asset types: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgAssetTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (currentMode == FormMode.New)
            {
                return;
            }

            selectedAssetTypeId = Convert.ToInt32(dgAssetTypes.Rows[e.RowIndex].Cells["id"].Value);

            txtAssetTypeCode.Text = dgAssetTypes.Rows[e.RowIndex].Cells["asset_type_code"].Value.ToString();
            txtAssetTypeName.Text = dgAssetTypes.Rows[e.RowIndex].Cells["asset_type_name"].Value.ToString();

            cmbAssetAccount.SelectedValue = dgAssetTypes.Rows[e.RowIndex].Cells["asset_account_id"].Value ?? -1;
            cmbDepreciationAssetAccount.SelectedValue = dgAssetTypes.Rows[e.RowIndex].Cells["depreciation_asset_account_id"].Value ?? -1;
            cmbDepreciationCostAccount.SelectedValue = dgAssetTypes.Rows[e.RowIndex].Cells["depreciation_cost_account_id"].Value ?? -1;
            cmbDepreciationJournal.SelectedValue = dgAssetTypes.Rows[e.RowIndex].Cells["depreciation_journal_id"].Value ?? -1;

            cmbCalculationMethod.Text = dgAssetTypes.Rows[e.RowIndex].Cells["calculation_method"].Value.ToString();

            numDepreciation.Value = Convert.ToInt32(dgAssetTypes.Rows[e.RowIndex].Cells["depreciation_per"].Value);
            numUsefulLifeYears.Value = Convert.ToInt32(dgAssetTypes.Rows[e.RowIndex].Cells["useful_life_years"].Value);
            numUsefulLifeMonths.Value = Convert.ToInt32(dgAssetTypes.Rows[e.RowIndex].Cells["useful_life_months"].Value);
        }

        private void clearFields()
        {
            txtAssetTypeCode.Text = string.Empty;
            txtAssetTypeName.Text = string.Empty;
            cmbAssetAccount.SelectedIndex = -1;
            cmbCalculationMethod.SelectedIndex = -1;
            cmbDepreciationAssetAccount.SelectedIndex = -1;
            cmbDepreciationCostAccount.SelectedIndex = -1;
            cmbDepreciationJournal.SelectedIndex = -1;
            numDepreciation.Value = 0;
            numUsefulLifeMonths.Value = 0;
            numUsefulLifeYears.Value = 0;
            dgAssetTypes.ClearSelection();
            selectedAssetTypeId = 0;
        }

        private void readOnly(bool isReadOnly)
        {
            clearFields();
            txtAssetTypeCode.Enabled = !isReadOnly;
            txtAssetTypeName.Enabled = !isReadOnly;
            cmbAssetAccount.Enabled = !isReadOnly;
            cmbCalculationMethod.Enabled = !isReadOnly;
            cmbDepreciationAssetAccount.Enabled = !isReadOnly;
            cmbDepreciationCostAccount.Enabled = !isReadOnly;
            cmbDepreciationJournal.Enabled = !isReadOnly;
            numDepreciation.Enabled = !isReadOnly;
            numUsefulLifeMonths.Enabled = !isReadOnly;
            numUsefulLifeYears.Enabled = !isReadOnly;
        }

        private void btnState()
        {
            switch (currentMode)
            {
                case FormMode.New:
                    btnNewSave.Visible = true;
                    btnEditSave.Visible = false;
                    btnDeleteSave.Visible = false;
                    readOnly(false);
                    break;
                case FormMode.Edit:
                    btnNewSave.Visible = false;
                    btnEditSave.Visible = true;
                    btnDeleteSave.Visible = false;
                    readOnly(false);
                    break;
                case FormMode.View:
                    btnNewSave.Visible = false;
                    btnEditSave.Visible = false;
                    btnDeleteSave.Visible = false;
                    readOnly(true);
                    break;
                case FormMode.Delete:
                    btnNewSave.Visible = false;
                    btnEditSave.Visible = false;
                    btnDeleteSave.Visible = true;
                    readOnly(true);
                    break;
                default:
                    break;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            currentMode = FormMode.New;
            btnState();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            currentMode = FormMode.View;
            btnState();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            currentMode = FormMode.Edit;
            btnState();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            currentMode = FormMode.Delete;
            btnState();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadAssetTypes();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim();

            var filteredList = allAssetTypes
                .Where(x =>
                    (!string.IsNullOrEmpty(x.asset_type_code) &&
                     x.asset_type_code.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (!string.IsNullOrEmpty(x.asset_type_name) &&
                     x.asset_type_name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                )
                .ToList();

            assetTypeBindingSource.DataSource = filteredList;

            lblListTitle.Text = "Existing Asset Types (" + filteredList.Count + ")";
        }

        private void btnDeleteSave_Click(object sender, EventArgs e)
        {
            if (selectedAssetTypeId == 0)
            {
                MessageBox.Show("Please select an Asset Type to delete.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this asset type?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (var db = new tfmsEntities())
                {
                    var assetType = db.a_asset_type_master.FirstOrDefault(x =>
                        x.id == selectedAssetTypeId &&
                        x.company_id == RuntimeValues.CurrentCompany.id);

                    if (assetType == null)
                    {
                        MessageBox.Show("Asset Type record not found.");
                        return;
                    }

                    db.a_asset_type_master.Remove(assetType);
                    db.SaveChanges();
                }

                MessageBox.Show(
                    "Asset Type deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                textBox1.Clear();
                currentMode = FormMode.View;
                btnState();
                LoadAssetTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving Asset Type:\n" + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        
        private void btnEditSave_Click(object sender, EventArgs e)
        {
            string code = txtAssetTypeCode.Text.Trim();
            string name = txtAssetTypeName.Text.Trim();

            if (selectedAssetTypeId == 0)
            {
                MessageBox.Show("Please select an Asset Type to edit.");
                return;
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Please enter an Asset Type Code.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetTypeCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter an Asset Type Name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetTypeName.Focus();
                return;
            }

            if (code.Length > 10)
            {
                MessageBox.Show("Asset Type Code cannot exceed 10 characters.");
                txtAssetTypeCode.Focus();
                return;
            }

            if (name.Length > 30)
            {
                MessageBox.Show("Asset Type Name cannot exceed 30 characters.");
                txtAssetTypeName.Focus();
                return;
            }

            if (cmbAssetAccount.SelectedIndex == -1 ||
                cmbDepreciationAssetAccount.SelectedIndex == -1 ||
                cmbDepreciationCostAccount.SelectedIndex == -1 ||
                cmbDepreciationJournal.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select all required account and journal fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (numUsefulLifeYears.Value == 0 && numUsefulLifeMonths.Value == 0)
            {
                MessageBox.Show(
                    "Please enter the useful life in years or months.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (numDepreciation.Value <= 0 || numDepreciation.Value > 100)
            {
                MessageBox.Show(
                    "Depreciation percentage must be between 0 and 100.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                numDepreciation.Focus();
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to save this asset type?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (var db = new tfmsEntities())
                {
                    var assetType = db.a_asset_type_master.FirstOrDefault(x => x.id == selectedAssetTypeId && x.company_id == RuntimeValues.CurrentCompany.id);

                    bool exists = db.a_asset_type_master.Any(x =>
                        x.company_id == RuntimeValues.CurrentCompany.id &&
                        x.asset_type_code.ToLower() == code.ToLower() && x.id != selectedAssetTypeId);

                    if (exists)
                    {
                        MessageBox.Show(
                            "This Asset Type Code already exists.",
                            "Duplicate Record",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtAssetTypeCode.Focus();
                        return;
                    }

                    assetType.asset_type_code = txtAssetTypeCode.Text.Trim();
                    assetType.asset_type_name = txtAssetTypeName.Text.Trim();

                    assetType.asset_account_id = Convert.ToInt32(cmbAssetAccount.SelectedValue);
                    assetType.depreciation_asset_account_id = Convert.ToInt32(cmbDepreciationAssetAccount.SelectedValue);
                    assetType.depreciation_cost_account_id = Convert.ToInt32(cmbDepreciationCostAccount.SelectedValue);
                    assetType.depreciation_journal_id = Convert.ToInt32(cmbDepreciationJournal.SelectedValue);

                    assetType.calculation_method = cmbCalculationMethod.Text ?? "Sum-of-the-Years'-Digits (SYD)";

                    assetType.depreciation_per = numDepreciation.Value;
                    assetType.useful_life_years = Convert.ToInt32(numUsefulLifeYears.Value);
                    assetType.useful_life_months = Convert.ToInt32(numUsefulLifeMonths.Value);

                    assetType.updated_by = RuntimeValues.CurrentUser.id;
                    assetType.updated_date = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show(
                    "Asset Type edited successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                    selectedAssetTypeId = 0;
                    textBox1.Clear();
                    currentMode = FormMode.View;
                    btnState();
                    LoadAssetTypes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving Asset Type:\n" + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnNewSave_Click(object sender, EventArgs e)
        {
            string code = txtAssetTypeCode.Text.Trim();
            string name = txtAssetTypeName.Text.Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Please enter an Asset Type Code.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetTypeCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter an Asset Type Name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetTypeName.Focus();
                return;
            }

            if (code.Length > 10)
            {
                MessageBox.Show("Asset Type Code cannot exceed 10 characters.");
                txtAssetTypeCode.Focus();
                return;
            }

            if (name.Length > 30)
            {
                MessageBox.Show("Asset Type Name cannot exceed 30 characters.");
                txtAssetTypeName.Focus();
                return;
            }

            if (cmbAssetAccount.SelectedIndex == -1 ||
                cmbDepreciationAssetAccount.SelectedIndex == -1 ||
                cmbDepreciationCostAccount.SelectedIndex == -1 ||
                cmbDepreciationJournal.SelectedIndex == -1 ||
                cmbCalculationMethod.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select all required account, journal and calculation method fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (numUsefulLifeYears.Value == 0 && numUsefulLifeMonths.Value == 0)
            {
                MessageBox.Show(
                    "Please enter the useful life in years or months.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (numDepreciation.Value <= 0 || numDepreciation.Value > 100)
            {
                MessageBox.Show(
                    "Depreciation percentage must be between 0 and 100.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                numDepreciation.Focus();
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to save this asset type?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (var db = new tfmsEntities())
                {
                    int companyId = RuntimeValues.CurrentCompany.id;

                    bool exists = db.a_asset_type_master.Any(x =>
                        x.company_id == companyId &&
                        x.asset_type_code.ToLower() == code.ToLower());

                    if (exists)
                    {
                        MessageBox.Show(
                            "This Asset Type Code already exists.",
                            "Duplicate Record",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    a_asset_type_master newAssetType = new a_asset_type_master
                    {
                        created_by = RuntimeValues.CurrentUser.id,
                        created_date = DateTime.Now,
                        updated_by = RuntimeValues.CurrentUser.id,
                        updated_date = DateTime.Now,

                        company_id = companyId,

                        asset_type_code = code,
                        asset_type_name = name,

                        asset_account_id = Convert.ToInt32(cmbAssetAccount.SelectedValue),

                        depreciation_asset_account_id = Convert.ToInt32(cmbDepreciationAssetAccount.SelectedValue),

                        depreciation_cost_account_id = Convert.ToInt32(cmbDepreciationCostAccount.SelectedValue),

                        depreciation_journal_id = Convert.ToInt32(cmbDepreciationJournal.SelectedValue),

                        depreciation_per = numDepreciation.Value, useful_life_years = Convert.ToInt32(numUsefulLifeYears.Value),

                        useful_life_months = Convert.ToInt32(numUsefulLifeMonths.Value),

                        calculation_method = cmbCalculationMethod.Text.Trim()
                    };

                    db.a_asset_type_master.Add(newAssetType);
                    db.SaveChanges();
                }

                MessageBox.Show(
                    "Asset Type created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                textBox1.Clear();
                currentMode = FormMode.View;
                btnState();
                LoadAssetTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving Asset Type:\n" + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
