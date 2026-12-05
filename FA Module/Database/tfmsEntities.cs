using System.Data.Entity;
using tfms12.Models;

namespace TFMS
{
    public class tfmsEntities : DbContext
    {
        public tfmsEntities()
            : base("name=tfmsEntities")
        {
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            modelBuilder.Entity<journal>().ToTable("journal", "public");

        }

        public virtual DbSet<a_asset_setup> a_asset_setup { get; set; }

        public virtual DbSet<a_asset_type_master> a_asset_type_master { get; set; }

        public virtual DbSet<a_asset_master> a_asset_master { get; set; }

        public virtual DbSet<a_asset_ledger> a_asset_ledger { get; set; }

        public virtual DbSet<account_type> account_type { get; set; }

        public virtual DbSet<account_master> account_master { get; set; }

        public virtual DbSet<period_master> period_master { get; set; }

        public virtual DbSet<journal> journal { get; set; }

        public virtual DbSet<sys_journal_type> sys_journal_type { get; set; }

        public virtual DbSet<grn_master> grn_master { get; set; }

        public virtual DbSet<grn_detail> grn_detail { get; set; }

        public virtual DbSet<product_master> product_master { get; set; }

        public virtual DbSet<product_category> product_category { get; set; }

        public virtual DbSet<sys_applications> sys_applications { get; set; }

        //public virtual DbSet<journal_line> journal_line { get; set; }
        //public virtual DbSet<company> company { get; set; }


    }
}