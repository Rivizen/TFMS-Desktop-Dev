using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class AssetMasterControl : UserControl
    {
        private BindingSource assetTypeBindingSource = new BindingSource();
        private List<a_asset_master> allAssets = new List<a_asset_master>();
        private a_asset_master selectedAsset;
        private a_asset_setup setup;
        private bool hasDepreciation = false;
        private bool isLoadingAsset = false;
        private bool isUpdatingUsefulLife = false;
        private bool isCalculatingDepreciation = false;
        private enum FormMode
        {
            New,
            Edit,
            View,
            Delete
        }

        private FormMode currentMode = FormMode.View;
        public AssetMasterControl()
        {
            InitializeComponent();
            btnState();
            LoadAssets();
            LoadCmb();
            clearFields();
        }

        private void LoadCmb()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    var assetTypes = db.a_asset_type_master.Where(j => j.company_id == RuntimeValues.CurrentCompany.id).AsNoTracking().ToList();
                    cmbAssetType.DataSource = assetTypes;
                    cmbAssetType.DisplayMember = "asset_type_name";
                    cmbAssetType.ValueMember = "id";
                    cmbAssetType.SelectedIndex = -1;

                    var grnMasters = db.grn_master.Where(j => j.company_id == RuntimeValues.CurrentCompany.id).AsNoTracking().ToList();
                    
                    cmbGRN.DataSource = grnMasters;
                    cmbGRN.DisplayMember = "grn_no";
                    cmbGRN.ValueMember = "id";
                    cmbGRN.SelectedIndex = -1;

                    //j.category_id == db.product_category.Where(i => i.category_code.Trim() == "PM" && i.company_id == RuntimeValues.CurrentCompany.id
                    var products = db.product_master
                        .Where(j => j.company_id == RuntimeValues.CurrentCompany.id)
                        .Select(j => new
                        {
                            j.id,
                            j.product_name,
                            display = j.id.ToString() + " - " + j.product_name
                        }).AsNoTracking().ToList();
                    cmbProduct.DataSource = products;
                    cmbProduct.DisplayMember = "display";
                    cmbProduct.ValueMember = "id";
                    cmbProduct.SelectedIndex = -1;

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

        private void LoadAssets()
        {
            try
            {
                using (var db = new tfmsEntities())
                {
                    setup = db.a_asset_setup.Where(j => j.company_id == RuntimeValues.CurrentCompany.id).OrderByDescending(x => x.id).AsNoTracking().FirstOrDefault();
                    if (setup == null)
                    {
                        MessageBox.Show("Please configure Fixed Asset Setup first.");
                        return;
                    }

                    db.Configuration.ProxyCreationEnabled = false;
                    db.Configuration.LazyLoadingEnabled = false;

                    allAssets = db.a_asset_master
                        .Where(x => x.company_id == RuntimeValues.CurrentCompany.id)
                        .AsNoTracking()
                        .ToList();

                    assetTypeBindingSource.DataSource = allAssets;
                    dgAssets.DataSource = assetTypeBindingSource;

                    foreach (DataGridViewColumn column in dgAssets.Columns)
                    {
                        column.Visible = false;
                    }

                    dgAssets.Columns["id"].Visible = true;
                    dgAssets.Columns["asset_no"].Visible = true;
                    dgAssets.Columns["asset_name"].Visible = true;
                    dgAssets.Columns["asset_type_id"].Visible = true;
                    dgAssets.Columns["purchased_date"].Visible = true;
                    dgAssets.Columns["purchase_price"].Visible = true;
                    dgAssets.Columns["present_value"].Visible = true;
                    dgAssets.Columns["asset_status"].Visible = true;
                    dgAssets.Columns["disposal_status"].Visible = true;
                    dgAssets.Columns["created_date"].Visible = true;
                    dgAssets.Columns["book_value"].Visible = true;
                    dgAssets.Columns["depreciation_percent"].Visible = true;
                    dgAssets.Columns["depreciation_amount"].Visible = true;
                }

                lblListTitle.Text = "Existing Assets (" + allAssets.Count + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading assets: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void calculateDepreciation()
        {
            if (isCalculatingDepreciation || isLoadingAsset)
                return;

            isCalculatingDepreciation = true;

            try
            {
                decimal purchasePrice = numPurchasePrice.Value;
                decimal bookValue = numBookValue.Value;
                decimal usefulMonths = numUsefulMonths.Value;
                decimal usefulYears = numUsefulYears.Value;
                decimal depreciationPer = numDepreciationPer.Value;

                numAccDepreciation.Value = Math.Max(0, purchasePrice - bookValue);
                //MessageBox.Show("Accumulated Depreciation: " + purchasePrice + " boo " + bookValue);

                if ((usefulYears <= 0 && txtCalculationMethod.Text == "Units of Production") || usefulMonths <= 0 || purchasePrice <= 0 || bookValue <= 0)
                {
                    numDepreciationAmount.Value = 0;
                    return;
                }

                decimal annualDepreciation = 0;

                switch (txtCalculationMethod.Text.Trim())
                {
                    case "Straight-Line":
                        //DateTime purchaseDate = datePurchased.Value;
                        //DateTime expiryDate = purchaseDate.AddMonths(Convert.ToInt32(usefulMonths));

                        //DateTime today = DateTime.Today;

                        //int remainingMonths = ((expiryDate.Year - today.Year) * 12) + expiryDate.Month - today.Month;

                        //if (expiryDate.Day < today.Day)
                        //{
                        //    remainingMonths--;
                        //}

                        //remainingMonths = Math.Max(0, remainingMonths);

                        //if (remainingMonths <= 0)
                        //{
                        //    annualDepreciation = 0;
                        //    break;
                        //}

                        //MessageBox.Show(remainingMonths.ToString());

                        //annualDepreciation = bookValue / (remainingMonths / 12m);
                        annualDepreciation = bookValue / (usefulMonths / 12m);
                        break;

                    case "Declining Balance":

                        annualDepreciation = bookValue * (depreciationPer / 100m);
                        break;

                    case "Double Declining":

                        annualDepreciation = bookValue * (depreciationPer / 100m) * 2m;
                        break;

                    case "Units of Production":

                        decimal depreciationPerUnit = bookValue / usefulYears;
                        numDepreciationAmount.Value = Math.Min(usefulMonths * depreciationPerUnit, bookValue);
                        break;

                    case "Sum of Years\' Digits":
                        
                        decimal syd = ((usefulMonths/12m)*(usefulMonths/12m + 1)) / 2m;
                        annualDepreciation = (bookValue * ((usefulMonths/12m) / syd)) ;
                        break;

                    default:
                        annualDepreciation = 0;
                        break;
                }

                if (txtCalculationMethod.Text.Trim() != "Units of Production" && annualDepreciation != 0)
                {
                    if (setup.period_expenses_gen ?? false)
                    {
                        numDepreciationAmount.Value = Math.Max(0, Math.Round(annualDepreciation / 12m, 2));
                    }
                    if (setup.quartly_expenses_gen ?? false)
                    {
                        numDepreciationAmount.Value = Math.Max(0, Math.Round(annualDepreciation / 4m, 2));
                    }
                    if (setup.yearly_expenses_gen ?? false)
                    {
                        numDepreciationAmount.Value = Math.Max(0, Math.Round(annualDepreciation, 2));
                    }
                }
            }
            finally
            {
                isCalculatingDepreciation = false;
            }
        }

        private void numDepreciationPer_ValueChanged(object sender, EventArgs e)
        {
            if (!isCalculatingDepreciation)
                calculateDepreciation();

        }

        private void numUsefulMonths_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingUsefulLife) return;

            try
            {
                isUpdatingUsefulLife = true;

                if (txtCalculationMethod.Text != "Units of Production")
                { 
                    numUsefulYears.Value = Math.Round(numUsefulMonths.Value / 12m, 2);
                    numDepreciationPer.Value = numUsefulYears.Value > 0 ? Math.Round(100 / numUsefulYears.Value, 2) : 0;
                }
                isUpdatingUsefulLife = false;
            }
            finally
            {
                calculateDepreciation();
            }
        }

        private void numUsefulYears_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingUsefulLife) return;

            try
            {
                isUpdatingUsefulLife = true;
                if (txtCalculationMethod.Text != "Units of Production")
                {
                    numUsefulMonths.Value = Math.Round(numUsefulYears.Value * 12m, 0);
                    numDepreciationPer.Value = numUsefulYears.Value > 0 ? Math.Round(100 / numUsefulYears.Value, 2) : 0;
                }
                isUpdatingUsefulLife = false;
            }
            finally
            {
                calculateDepreciation();
            }
        }

        private string GenerateAssetNo(string mask, int nextNumber)
        {
            int digitCount = mask.Count(c => c == '0');

            if (digitCount == 0)
                throw new Exception("Invalid asset numbering mask.");

            string number = nextNumber.ToString().PadLeft(digitCount, '0');

            return mask.Split('-').First() + "-" + number;
        }

        private void cmbAssetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (isLoadingAsset)
            //    return;

            if (cmbAssetType.SelectedItem is a_asset_type_master selectedAssetType)
            {
                txtAssetAccount.Text = selectedAssetType.asset_account_id.ToString();
                txtDepreciationJournal.Text = selectedAssetType.depreciation_journal_id.ToString() ?? setup.asset_expense_journal.ToString();
                numDepreciationPer.Value = selectedAssetType.depreciation_per ?? 0;
                txtCalculationMethod.Text = selectedAssetType.calculation_method ?? setup.calculation_method;

                if (txtCalculationMethod.Text == "Units of Production")
                {
                    numDepreciationPer.Enabled = false;
                    lblUsefulMonths.Text = "Actual Production";
                    lblUsefulYears.Text = "Estimated Total Production";
                    numUsefulMonths.Value = 0;
                    numUsefulYears.Value = 0;
                }
                else
                {
                    numDepreciationPer.Enabled = currentMode != FormMode.View;
                    lblUsefulMonths.Text = "Useful Life (Months)";
                    lblUsefulYears.Text = "Useful Life (Years)";
                    numUsefulMonths.Value = selectedAssetType.useful_life_months ?? 0;
                    numUsefulYears.Value = selectedAssetType.useful_life_years ?? 0;
                }

                using (var db = new tfmsEntities())
                {
                    var lastAsset = db.a_asset_master
                        .Where(x => x.company_id == RuntimeValues.CurrentCompany.id)
                        .OrderByDescending(x => x.id)
                        .FirstOrDefault();

                    var lastAssetType = db.a_asset_master
                        .Where(x => x.company_id == RuntimeValues.CurrentCompany.id && x.asset_type_id == selectedAssetType.id)
                        .OrderByDescending(x => x.id)
                        .FirstOrDefault();

                    txtLastAssetCode.Text = lastAssetType?.asset_no ?? "";

                    int nextNumber = 1;

                    if (lastAsset != null)
                    {
                        string lastNumber = lastAsset.asset_no
                            .Split('-')
                            .Last();

                        nextNumber = int.Parse(lastNumber) + 1;
                    }

                    txtAssetCode.Text = GenerateAssetNo(setup.asset_no_method,nextNumber);
                }

                calculateDepreciation();

            }
        }

        private void cmbGRN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingAsset)
                return;

            if (cmbGRN.SelectedItem is grn_master selectedGRN)
            {
                using (var db = new tfmsEntities())
                {
                    var lastAsset = (
                        from j in db.grn_detail
                        join p in db.product_master
                            on j.product_id equals p.id
                        where j.company_id == RuntimeValues.CurrentCompany.id && j.grn_id == selectedGRN.id
                        select new
                        {
                            id = j.id,
                            p_id = p.id,
                            date = j.tran_date,
                            price = j.unit_cost,
                            quantity = j.quantity,
                            p_name = p.product_name,
                            display = p.id.ToString() + " - " + p.product_name
                        }
                    ).ToList();

                    cmbGRNDetail.DataSource = lastAsset;
                    cmbGRNDetail.Enabled = true;
                    cmbGRNDetail.DisplayMember = "display";
                    cmbGRNDetail.ValueMember = "id";
 
                }

            }
        }

        private void cmbGRNDetail_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingAsset)
                return;

            if (cmbGRNDetail.SelectedItem != null)
            {
                dynamic selected = cmbGRNDetail.SelectedItem;
                
                cmbProduct.SelectedValue = selected.p_id;
                cmbProduct.Enabled = false;

                txtAssetName.Text = selected.p_name;
                datePurchased.Value = selected.date;
                numPurchasePrice.Value = (decimal)selected.price;
                numPresentValue.Value = (decimal)selected.price;
                numBookValue.Value = (decimal)selected.price;

                datePurchased.Enabled = false;
                calculateDepreciation();
            }
        }

        private void numBookValue_ValueChanged(object sender, EventArgs e)
        {
            calculateDepreciation();
        }

        private void clearFields()
        {
            //txtAssetCode.Text = String.Empty;
            txtAssetName.Text = String.Empty;
            txtBarcode.Text = String.Empty;
            txtDisposalReason.Text = String.Empty;
            txtLastAssetCode.Text = String.Empty;
            txtDepreciationJournal.Text = String.Empty;
            txtAssetAccount.Text = String.Empty;
            txtCalculationMethod.Text = String.Empty;
            txtAssetCode.Text = String.Empty;
            cmbAssetType.SelectedIndex = -1;
            cmbGRN.SelectedIndex = -1;
            cmbGRNDetail.SelectedIndex = -1;
            cmbGRNDetail.Enabled = false;
            //cmbProduct.Enabled = true;
            cmbProduct.SelectedIndex = -1;
            cmbGRNDetail.DataSource = null;
            rbAssetStatus.Checked = true;
            numBookValue.Value = 0;
            numAccDepreciation.Value = 0;
            numDepreciationAmount.Value = 0;
            numDepreciationPer.Value = 0;
            numDisposalValue.Value = 0;
            numPresentValue.Value = 0;
            numPurchasePrice.Value = 0;
            numUsefulMonths.Value = 0;
            numUsefulYears.Value = 0;
            dateDisposal.Value = DateTime.Now;
            //datePurchased.Enabled = true;
            datePurchased.Value = DateTime.Now;

            dgAssets.ClearSelection();

        }

        private void readOnly(bool isReadOnly, bool hasDepreciation = false)
        {
            clearFields();

            txtAssetName.Enabled = !isReadOnly;
            txtBarcode.Enabled = !isReadOnly;

            cmbAssetType.Enabled = !isReadOnly && !hasDepreciation;
            cmbProduct.Enabled = !isReadOnly && !hasDepreciation;

            numBookValue.Enabled = !isReadOnly && !hasDepreciation;
            numDepreciationPer.Enabled = !isReadOnly && !hasDepreciation;
            numPresentValue.Enabled = !isReadOnly && !hasDepreciation;
            numPurchasePrice.Enabled = !isReadOnly && !hasDepreciation;
            numUsefulMonths.Enabled = !isReadOnly && !hasDepreciation;
            numUsefulYears.Enabled = !isReadOnly && !hasDepreciation;
            datePurchased.Enabled = !isReadOnly && !hasDepreciation;

            txtDisposalReason.Enabled = !isReadOnly && rbDisposedStatus.Checked;
            numDisposalValue.Enabled = !isReadOnly && rbDisposedStatus.Checked;
            dateDisposal.Enabled = !isReadOnly && rbDisposedStatus.Checked;
            rbDisposedStatus.Enabled = !isReadOnly;
            rbAssetStatus.Enabled = !isReadOnly;
        }

        private void btnState()
        {
            switch (currentMode)
            {
                case FormMode.New:
                    btnNewSave.Visible = true;
                    btnEditSave.Visible = false;
                    cmbGRN.Enabled = true;
                    readOnly(false);
                    break;

                case FormMode.Edit:
                    btnNewSave.Visible = false;
                    btnEditSave.Visible = true;
                    cmbGRN.Enabled = false;

                    readOnly(false, hasDepreciation);
                    break;

                case FormMode.View:
                    btnNewSave.Visible = false;
                    btnEditSave.Visible = false;
                    cmbGRN.Enabled = false;
                    readOnly(true);
                    break;
            }
        }
        private void rbDisposalStatus_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoadingAsset)
                return;

            bool isDisposed = rbDisposedStatus.Checked;

            dateDisposal.Enabled = isDisposed;
            numDisposalValue.Enabled = isDisposed;
            txtDisposalReason.Enabled = isDisposed;
            rbAssetStatus.Checked = !isDisposed;

            if (isDisposed)
            {
                dateDisposal.Value = DateTime.Today;
            }
            else
            {
                numDisposalValue.Value = 0;
                txtDisposalReason.Clear();
            }
        }

        private void dgAssets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || currentMode == FormMode.New)
                return;

            isLoadingAsset = true;

            try
            {
                var row = dgAssets.Rows[e.RowIndex];
                int assetId = Convert.ToInt32(row.Cells["id"].Value);

                using (var db = new tfmsEntities())
                {
                    selectedAsset = db.a_asset_master.FirstOrDefault(x => x.id == assetId);

                    if (selectedAsset == null)
                    {
                        MessageBox.Show("Asset not found.");
                        return;
                    }

                    hasDepreciation = db.a_asset_ledger.Any(x => x.asset_id == selectedAsset.id);
                }

                cmbAssetType.SelectedValue = row.Cells["asset_type_id"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["asset_type_id"].Value) : -1;
                cmbGRN.SelectedValue = row.Cells["grn_id"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["grn_id"].Value) : -1;
                cmbProduct.SelectedValue = row.Cells["product_id"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["product_id"].Value) : -1;

                txtAssetCode.Text = row.Cells["asset_no"].Value?.ToString();
                txtAssetName.Text = row.Cells["asset_name"].Value?.ToString();
                txtBarcode.Text = row.Cells["bar_code"].Value?.ToString();
                txtDisposalReason.Text = row.Cells["disposed_reason"].Value?.ToString();
                txtLastAssetCode.Text = row.Cells["asset_no"].Value?.ToString();

                datePurchased.Value = selectedAsset.purchased_date ?? DateTime.Now;
                dateDisposal.Value = selectedAsset.disposed_date ?? DateTime.Now;

                numUsefulMonths.Value = row.Cells["useful_life_months"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["useful_life_months"].Value) : 0;
                numUsefulYears.Value = row.Cells["useful_life_years"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["useful_life_years"].Value) : 0;
                numPurchasePrice.Value = row.Cells["purchase_price"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["purchase_price"].Value) : 0;
                numBookValue.Value = row.Cells["book_value"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["book_value"].Value) : 0;
                numDepreciationAmount.Value = row.Cells["depreciation_amount"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["depreciation_amount"].Value) : 0;
                numDepreciationPer.Value = row.Cells["depreciation_percent"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["depreciation_percent"].Value) : 0;
                numDisposalValue.Value = row.Cells["disposed_value"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["disposed_value"].Value) : 0;
                numPresentValue.Value = row.Cells["present_value"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["present_value"].Value) : 0;
                rbAssetStatus.Checked = row.Cells["asset_status"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["asset_status"].Value);
                rbDisposedStatus.Checked = row.Cells["disposal_status"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["disposal_status"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading asset details: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            } finally
            {
                isLoadingAsset = false;
            }

            calculateDepreciation();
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            clearFields();
            LoadAssets();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim();

            var filteredList = allAssets
                .Where(x =>
                    ((!string.IsNullOrEmpty(x.asset_no) &&
                     x.asset_no.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (!string.IsNullOrEmpty(x.asset_name) &&
                     x.asset_name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (x.id.ToString() == search)) && x.company_id == RuntimeValues.CurrentCompany.id
                )
                .ToList();

            assetTypeBindingSource.DataSource = filteredList;

            lblListTitle.Text = "Existing Assets (" + filteredList.Count + ")";
        }

        private int? GetSelectedNullableId(ComboBox combo)
        {
            if (combo.SelectedValue == null || combo.SelectedValue == DBNull.Value)
                return null;

            if (int.TryParse(combo.SelectedValue.ToString(), out int id) && id > 0)
                return id;

            return null;
        }

        private bool ValidateAsset()
        {
            if (string.IsNullOrWhiteSpace(txtAssetCode.Text))
            {
                MessageBox.Show("Asset number is required.");
                txtAssetCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAssetName.Text))
            {
                MessageBox.Show("Asset name is required.");
                txtAssetName.Focus();
                return false;
            }

            if (!(cmbAssetType.SelectedItem is a_asset_type_master))
            {
                MessageBox.Show("Please select an asset type.");
                cmbAssetType.Focus();
                return false;
            }

            if (numPurchasePrice.Value <= 0)
            {
                MessageBox.Show("Purchase price must be greater than zero.");
                numPurchasePrice.Focus();
                return false;
            }

            if (numPresentValue.Value > numBookValue.Value)
            {
                MessageBox.Show("Present value cannot exceed book value.");
                numPresentValue.Focus();
                return false;
            }

            if (numBookValue.Value > numPurchasePrice.Value)
            {
                MessageBox.Show("Book value cannot exceed purchase price.");
                numBookValue.Focus();
                return false;
            }

            if (numDepreciationAmount.Value < 0)
            {
                MessageBox.Show("Invalid depreciation amount.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDisposalReason.Text) && rbDisposedStatus.Checked)
            {
                MessageBox.Show("Invalid disposal reason.");
                return false;
            }

            return true;
        }

        private void SetLedgerValues(a_asset_ledger ledger, string entry_type)
        {
            var selectedType = cmbAssetType.SelectedItem as a_asset_type_master;

            ledger.created_by = RuntimeValues.CurrentUser.id;
            ledger.created_date = DateTime.Now;
            ledger.company_id = RuntimeValues.CurrentCompany.id;
            ledger.period_id = RuntimeValues.LoggedPeriod.id;

            ledger.asset_type_id = selectedType.id;
            ledger.tran_date = datePurchased.Value;

            ledger.journal_id = selectedType.depreciation_journal_id;
            ledger.account_id = selectedType.asset_account_id;

            ledger.ref_no = GetSelectedNullableId(cmbGRN) ?.ToString() ?? txtAssetCode.Text.Trim();
            ledger.quantity = 1;
            ledger.amount = numPurchasePrice.Value;

            ledger.line_status = true;
            ledger.post_status = false;

            ledger.remarks = entry_type == "Addition" ? "Asset Addition" : entry_type == "Disposal"  ? "Asset Disposal" : entry_type;
            ledger.notes = entry_type == "Addition" ? "Initial asset registration" : entry_type == "Disposal"  ? "Asset disposal" : null;
            ledger.entry_type = entry_type;
        }

        private void SetAssetValues(a_asset_master asset)
        {
            var selectedType = cmbAssetType.SelectedItem as a_asset_type_master;

            if (selectedType == null)
                throw new Exception("Please select an asset type.");

            asset.asset_no = txtAssetCode.Text.Trim();
            asset.asset_name = txtAssetName.Text.Trim();

            asset.asset_type_id = selectedType.id;

            asset.asset_account_id = selectedType.asset_account_id;

            asset.depreciation_journal_id = selectedType.depreciation_journal_id ?? setup.asset_expense_journal;

            asset.purchased_date = datePurchased.Value;

            asset.purchase_price = numPurchasePrice.Value;
            asset.present_value = numPresentValue.Value;
            asset.book_value = numBookValue.Value;

            asset.depreciation_percent = numDepreciationPer.Value;
            asset.depreciation_amount = numDepreciationAmount.Value;

            asset.product_id = GetSelectedNullableId(cmbProduct);
            asset.grn_id = GetSelectedNullableId(cmbGRN);

            asset.asset_status = rbAssetStatus.Checked;

            asset.disposal_status = rbDisposedStatus.Checked;
            asset.disposed_reason = txtDisposalReason.Text.Trim();
            asset.disposed_value = numDisposalValue.Value;

            asset.disposed_date = rbDisposedStatus.Checked ? dateDisposal.Value : (DateTime?)null;

            asset.bar_code = txtBarcode.Text.Trim();

            asset.useful_life_months = Convert.ToInt32(numUsefulMonths.Value);
            asset.useful_life_years = Convert.ToInt32(numUsefulYears.Value);
        }

        private void btnNewSave_Click(object sender, EventArgs e)
        {
            if (!ValidateAsset())
                return;

            if (setup == null)
            {
                MessageBox.Show("Please configure Fixed Asset Setup first.");
                return;
            }

            try
            {
                using (var db = new tfmsEntities())
                using (var transaction = db.Database.BeginTransaction())
                {
                    int companyId = RuntimeValues.CurrentCompany.id;

                    string assetNo = txtAssetCode.Text.Trim();

                    bool exists = db.a_asset_master.Any(x => x.company_id == companyId && x.asset_no == assetNo);

                    if (exists)
                    {
                        MessageBox.Show("This asset number already exists.");
                        return;
                    }

                    var asset = new a_asset_master();
                    SetAssetValues(asset);

                    asset.company_id = companyId;
                    asset.created_by = RuntimeValues.CurrentUser.id;
                    asset.created_date = DateTime.Now;

                    db.a_asset_master.Add(asset);
                    db.SaveChanges();

                    var ledger = new a_asset_ledger();
                    SetLedgerValues(ledger, "Addition");
                    db.a_asset_ledger.Add(ledger);

                    ledger.asset_id = asset.id;

                    if (asset.disposal_status ?? rbDisposedStatus.Checked)
                    {
                        var disposalLedger = new a_asset_ledger();

                        SetLedgerValues(disposalLedger, "Disposal");

                        disposalLedger.asset_id = asset.id;
                        disposalLedger.tran_date = asset.disposed_date;
                        disposalLedger.amount = asset.disposed_value;
                        disposalLedger.notes = asset.disposed_reason;

                        db.a_asset_ledger.Add(disposalLedger);
                    }

                    db.SaveChanges();

                    transaction.Commit();

                    MessageBox.Show(
                        "Asset saved successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                currentMode = FormMode.View;
                selectedAsset = null;
                hasDepreciation = false;

                LoadAssets();
                clearFields();
                btnState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving asset:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {
            if (selectedAsset == null)
            {
                MessageBox.Show("Please select an asset first.");
                return;
            }

            if (!ValidateAsset())
                return;

            try
            {
                using (var db = new tfmsEntities())
                using (var transaction = db.Database.BeginTransaction())
                {
                    int assetId = selectedAsset.id;
                    int companyId = RuntimeValues.CurrentCompany.id;

                    var asset = db.a_asset_master.FirstOrDefault(x =>
                        x.id == assetId &&
                        x.company_id == companyId);

                    if (asset == null)
                    {
                        MessageBox.Show("Asset not found.");
                        return;
                    }

                    bool hasTransactions = db.a_asset_ledger.Any(x => x.asset_id == assetId);

                    if (asset.disposal_status == true)
                    {
                        MessageBox.Show("A disposed asset cannot be edited through this form.");
                        return;
                    }

                    string assetNo = txtAssetCode.Text.Trim();

                    bool duplicate = db.a_asset_master.Any(x =>
                        x.company_id == companyId &&
                        x.asset_no == assetNo &&
                        x.id != assetId);

                    if (duplicate)
                    {
                        MessageBox.Show("This asset number already exists.");
                        return;
                    }

                    if (hasTransactions)
                    {
                        asset.asset_name = txtAssetName.Text.Trim();
                        asset.bar_code = txtBarcode.Text.Trim();
                    }
                    else
                    {
                        SetAssetValues(asset);
                    }

                    asset.updated_by = RuntimeValues.CurrentUser.id;
                    asset.updated_date = DateTime.Now;

                    db.SaveChanges();
         
                    if (rbDisposedStatus.Checked)
                    {
                        var disposalLedger = new a_asset_ledger();

                        SetLedgerValues(disposalLedger, "Disposal");

                        disposalLedger.asset_id = asset.id;
                        disposalLedger.tran_date = asset.disposed_date;
                        disposalLedger.amount = asset.disposed_value;
                        disposalLedger.notes = asset.disposed_reason;

                        db.a_asset_ledger.Add(disposalLedger);
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    MessageBox.Show(
                        hasTransactions
                            ? "Asset details updated successfully. Financial information was not changed."
                            : "Asset updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                currentMode = FormMode.View;
                selectedAsset = null;
                hasDepreciation = false;

                LoadAssets();
                clearFields();
                btnState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating asset:\n" + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
