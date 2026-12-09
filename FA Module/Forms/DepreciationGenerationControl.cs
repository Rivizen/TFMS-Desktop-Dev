
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

using TFMS;
using tfms12.Models;

namespace FA_Module.Forms
{
    public partial class DepreciationGenerationControl : UserControl
    {
        private List<DepreciationPreviewRow> previewRows = new List<DepreciationPreviewRow>();

        public DepreciationGenerationControl()
        {
            InitializeComponent();

            LoadPeriodDetails();
            LoadAssetTypes();
        }

        private class DepreciationPreviewRow
        {
            public int AssetId { get; set; }
            public string AssetNo { get; set; }
            public string AssetName { get; set; }
            public string AssetType { get; set; }
            public decimal PurchasePrice { get; set; }
            public decimal BookValue { get; set; }
            public decimal PresentValue { get; set; }
            public decimal DepreciationAmount { get; set; }
            public decimal NewBookValue { get; set; }
        }

        private void LoadPeriodDetails()
        {
            if (RuntimeValues.LoggedPeriod == null)
            {
                MessageBox.Show(
                    "No accounting period is currently logged in.",
                    "Depreciation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                btnGenerate.Enabled = false;
                btnLoadAssets.Enabled = false;
                return;
            }

            txtPeriod.Text = RuntimeValues.LoggedPeriod.id.ToString();
            txtStartDate.Text = RuntimeValues.LoggedPeriod.start_date.ToString();
            txtEndDate.Text = RuntimeValues.LoggedPeriod.end_date.ToString();
        }
   
        private void LoadAssetTypes()
        {
            using (var db = new tfmsEntities())
            {
                var types = db.a_asset_type_master
                    .Where(x =>
                        x.company_id == RuntimeValues.CurrentCompany.id)
                    .OrderBy(x => x.asset_type_name)
                    .ToList();

                cmbAssetType.Items.Clear();
                cmbAssetType.Items.Add(new KeyValuePair<int, string>(0, "All Asset Types"));

                foreach (var type in types)
                {
                    cmbAssetType.Items.Add(
                        new KeyValuePair<int, string>(type.id, type.asset_type_name));
                }

                cmbAssetType.DisplayMember = "Value";
                cmbAssetType.ValueMember = "Key";
                cmbAssetType.SelectedIndex = 0;
            }
        }

        private void btnLoadAssets_Click(
            object sender, EventArgs e)
        {
            LoadDepreciationPreview();
        }


        private void LoadDepreciationPreview()
        {
            if (RuntimeValues.LoggedPeriod == null)
                return;

            try
            {
                previewRows.Clear();

                int companyId = RuntimeValues.CurrentCompany.id;
                int periodId = RuntimeValues.LoggedPeriod.id;
                int selectedTypeId = 0;

                if (cmbAssetType.SelectedItem != null)
                {
                    var selected = (KeyValuePair<int, string>) cmbAssetType.SelectedItem;
                    selectedTypeId = selected.Key;
                }

                using (var db = new tfmsEntities())
                {
                    var assets = db.a_asset_master
                        .Where(x =>
                            x.company_id == companyId &&
                            x.asset_status == true &&
                            x.disposal_status == false)
                        .ToList();

                    foreach (var asset in assets)
                    {
                        if (selectedTypeId != 0 && asset.asset_type_id != selectedTypeId)
                            continue;

                        bool alreadyGenerated =
                            db.a_asset_ledger.Any(x =>
                                x.asset_id == asset.id &&
                                x.period_id == periodId &&
                                x.entry_type == "Depreciation");

                        if (alreadyGenerated)
                            continue;

                        decimal bookValue = Convert.ToDecimal(asset.book_value);

                        decimal presentValue = Convert.ToDecimal(asset.present_value);

                        decimal monthlyDepreciation = Convert.ToDecimal(asset.depreciation_amount);

                        decimal remainingValue = bookValue;

                        if (remainingValue <= 0 || monthlyDepreciation <= 0)
                            continue;

                        decimal depreciationAmount = Math.Min(monthlyDepreciation, remainingValue);

                        decimal newBookValue = bookValue - depreciationAmount;

                        var assetType = db.a_asset_type_master.Find(asset.asset_type_id);

                        previewRows.Add(
                            new DepreciationPreviewRow
                            {
                                AssetId = asset.id,
                                AssetNo = asset.asset_no,
                                AssetName = asset.asset_name,
                                AssetType = assetType != null ? assetType.asset_type_name : "Unknown",

                                PurchasePrice = Convert.ToDecimal(asset.purchase_price),
                                BookValue = bookValue,
                                PresentValue = presentValue,
                                DepreciationAmount = depreciationAmount,
                                NewBookValue = newBookValue
                            });
                    }
                }

                dgvDepreciation.DataSource = null;
                dgvDepreciation.DataSource = previewRows;

                dgvDepreciation.Columns["AssetId"].Visible = false;
                dgvDepreciation.Columns["AssetNo"].HeaderText = "Asset No";
                dgvDepreciation.Columns["AssetName"].HeaderText = "Asset Name";
                dgvDepreciation.Columns["AssetType"].HeaderText = "Asset Type";
                dgvDepreciation.Columns["PurchasePrice"].HeaderText = "Purchase Value";
                dgvDepreciation.Columns["BookValue"].HeaderText = "Book Value";
                dgvDepreciation.Columns["PresentValue"].HeaderText = "Present Value";
                dgvDepreciation.Columns["DepreciationAmount"].HeaderText = "Depreciation Amount";
                dgvDepreciation.Columns["NewBookValue"].HeaderText = "New Book Value";

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading depreciation preview:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            lblTotalAssets.Text = "Total Assets: " + previewRows.Count;
            lblTotalDepreciation.Text = "Total Depreciation: " + previewRows.Sum(x => x.DepreciationAmount).ToString("N2");
            lblTotalAfter.Text = "New Book Value: " + previewRows.Sum(x => x.NewBookValue).ToString("N2");
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (previewRows.Count == 0)
            {
                MessageBox.Show(
                    "There are no assets available for depreciation.",
                    "Depreciation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to generate depreciation " + "for " + previewRows.Count + " assets?",
                "Confirm Depreciation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            GenerateDepreciation();
        }

        private void GenerateDepreciation()
        {
            int companyId = RuntimeValues.CurrentCompany.id;
            int userId = RuntimeValues.CurrentUser.id;
            int periodId = RuntimeValues.LoggedPeriod.id;
            period_master period = RuntimeValues.LoggedPeriod;
            DateTime transactionDate = RuntimeValues.LoggedPeriod.end_date ?? DateTime.Now;

            int generatedCount = 0;

            using (var db = new tfmsEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var setup = db.a_asset_setup.FirstOrDefault(x => x.company_id == companyId);

                    foreach (var row in previewRows)
                    {
                        var asset = db.a_asset_master.Find(row.AssetId);

                        if (asset == null)
                            continue;

                        if (asset.asset_status == false || asset.disposal_status == true)
                            continue;

                        bool alreadyGenerated = db.a_asset_ledger.Any(x =>
                                x.asset_id == asset.id &&
                                x.period_id == periodId &&
                                x.entry_type == "Depreciation");

                        if (alreadyGenerated)
                            continue;

                        decimal bookValue = Convert.ToDecimal(asset.book_value);
                        decimal presentValue = Convert.ToDecimal(asset.present_value);
                        decimal Depreciation = Convert.ToDecimal(asset.depreciation_amount);

                        if (bookValue <= 0 || Depreciation <= 0 || presentValue <= 0)
                            continue;

                        decimal amount = Math.Min(Depreciation, bookValue);
                        decimal newBookValue = bookValue - amount;
                        decimal newPresentValue = presentValue - amount;

                        var assetType = db.a_asset_type_master.Find(asset.asset_type_id);

                        //MessageBox.Show(asset.asset_type_id.ToString());

                        if (assetType == null)
                            throw new Exception("Asset type not found for " + asset.asset_no);

                        int journalId = asset.depreciation_journal_id ?? assetType.depreciation_journal_id ?? 0;

                        if (journalId <= 0)
                            throw new Exception("Depreciation journal is missing for " + asset.asset_no);

                        int accountId = assetType.depreciation_cost_account_id ?? 0;

                        if (accountId <= 0)
                            throw new Exception("Depreciation expense account is missing for " + asset.asset_no);

                        var ledger = new a_asset_ledger
                        {
                            created_by = userId,
                            created_date = DateTime.Now,
                            updated_by = userId,
                            updated_date = DateTime.Now,
                            company_id = companyId,

                            entry_type = "Depreciation",
                            asset_type_id = asset.asset_type_id,
                            asset_id = asset.id,
                            tran_date = transactionDate,
                            journal_id = journalId,
                            period_id = periodId,
                            account_id = accountId,
                            ref_no = "DEP-" + periodId,
                            quantity = 1,
                            amount = amount,
                            line_status = true,
                            post_status = false,
                            remarks = "Monthly Depreciation",
                            notes = "Automatically generated " + "for accounting period " + periodId
                        };

                        db.a_asset_ledger.Add(ledger);

                        asset.book_value = newBookValue;
                        asset.present_value = newPresentValue;
                        asset.updated_by = userId;
                        asset.updated_date = DateTime.Now;

                        generatedCount++;
                    }

                    //Update asset setup

                    setup.updated_by = userId;
                    setup.updated_date = DateTime.Now;

                    setup.cur_period_id = periodId;
                    setup.cur_period_start = period.start_date.Value;
                    setup.cur_period_end = period.end_date.Value;

                    db.SaveChanges();

                    transaction.Commit();

                    MessageBox.Show(
                        generatedCount +
                        " depreciation ledger entries generated successfully.",
                        "Depreciation Generated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadDepreciationPreview();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Depreciation generation failed:\n\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            previewRows.Clear();
            dgvDepreciation.DataSource = null;
            cmbAssetType.SelectedIndex = 0;

            UpdateSummary();
        }
    }
}
