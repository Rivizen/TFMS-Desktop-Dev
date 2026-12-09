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

namespace FA_Module.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            label2.Text = RuntimeValues.CurrentUser.user_name + " | " + RuntimeValues.UserRole.role_name;
            txtCompany.Text = RuntimeValues.CurrentCompany.company_name;
            txtDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            this.Text = "FA Module";
        }

        private void LoadAssetSetup()
        {
            pnlContent.Controls.Clear();

            AssetSetupControl assetSetup = new AssetSetupControl();

            assetSetup.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(assetSetup);
        }

        private void LoadAssetType()
        {
            pnlContent.Controls.Clear();

            AssetTypeControl assetType = new AssetTypeControl();

            assetType.Dock = DockStyle.Fill;

            this.Text = "FA Module - Asset Type";

            pnlContent.Controls.Add(assetType);
        }

        private void LoadAssetMaster()
        {
            pnlContent.Controls.Clear();

            AssetMasterControl assetMaster = new AssetMasterControl();

            assetMaster.Dock = DockStyle.Fill;

            this.Text = "FA Module - Asset Master";

            pnlContent.Controls.Add(assetMaster);
        }

        private void LoadAssetLedger()
        {
            pnlContent.Controls.Clear();

            AssetLedgerControl assetLedger = new AssetLedgerControl();

            assetLedger.Dock = DockStyle.Fill;

            this.Text = "FA Module - Asset Ledger";

            pnlContent.Controls.Add(assetLedger);
        }

        private void LoadDepreciation()
        {
            pnlContent.Controls.Clear();

            DepreciationGenerationControl depGen = new DepreciationGenerationControl();

            depGen.Dock = DockStyle.Fill;

            this.Text = "FA Module - Depreciation Generation";

            pnlContent.Controls.Add(depGen);
        }

        private void LoadJournalType()
        {
            pnlContent.Controls.Clear();

            JournalTypeControl jnlType = new JournalTypeControl();

            jnlType.Dock = DockStyle.Fill;

            this.Text = "FA Module - Journal Type";

            pnlContent.Controls.Add(jnlType);
        }

        private void LoadJournalCreation()
        {
            pnlContent.Controls.Clear();

            JournalCreationControl jnlCreation = new JournalCreationControl();

            jnlCreation.Dock = DockStyle.Fill;

            this.Text = "FA Module - Journal Creation";

            pnlContent.Controls.Add(jnlCreation);
        }

        private void btnAssetSetup_Click(object sender, EventArgs e)
        {
            LoadAssetSetup();
        }

        private void btnAssetCategories_Click(object sender, EventArgs e)
        {
            LoadAssetType();
        }

        private void btnAssetMaster_Click(object sender, EventArgs e)
        {
            LoadAssetMaster();
        }

        private void btnAssetLedger_Click(object sender, EventArgs e)
        {
            LoadAssetLedger();
        }

        private void btnDepreciation_Click(object sender, EventArgs e)
        {
            LoadDepreciation();
        }

        private void btnJnlType_Click(object sender, EventArgs e)
        {
            LoadJournalType();
        }

        private void btnJournalCreation_Click(object sender, EventArgs e)
        {
            LoadJournalCreation();
        }
    }
}
