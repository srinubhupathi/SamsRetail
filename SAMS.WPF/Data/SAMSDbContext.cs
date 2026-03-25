using Microsoft.EntityFrameworkCore;
using SAMS.WPF.Data.Entities;

namespace SAMS.WPF.Data
{
    public class SAMSDbContext : DbContext
    {
        public SAMSDbContext() { }

        public SAMSDbContext(DbContextOptions<SAMSDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Business> Businesses { get; set; }
        public DbSet<BusinessSection> BusinessSections { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<LedgerGroup> LedgerGroups { get; set; }
        public DbSet<Ledger> Ledgers { get; set; }
        public DbSet<LedgerJournal> LedgerJournals { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<ProductGroup> ProductGroups { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<ProductTaxMapping> ProductTaxMappings { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<ReturnSale> ReturnSales { get; set; }
        public DbSet<ReturnSaleDetail> ReturnSaleDetails { get; set; }
        public DbSet<SaleDetailTracking> SaleDetailTrackings { get; set; }
        public DbSet<OBStockItem> OBStockItems { get; set; }
        public DbSet<SAMSConfiguration> SAMSConfigurations { get; set; }
        public DbSet<SAMSUser> SAMSUsers { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connStr = App.ConnectionString;
                if (string.IsNullOrEmpty(connStr))
                {
                    // Try reading directly from config file
                    try
                    {
                        connStr = System.Configuration.ConfigurationManager
                            .ConnectionStrings["SAMSEntities"]?.ConnectionString ?? "";
                    }
                    catch { }
                }
                if (string.IsNullOrEmpty(connStr))
                {
                    // Default fallback – update in App.config
                    connStr = "Server=(localdb)\\MSSQLLocalDB;Database=SAMSDb;Trusted_Connection=True;TrustServerCertificate=True;";
                }
                optionsBuilder.UseSqlServer(connStr);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Business
            modelBuilder.Entity<Business>(e =>
            {
                e.HasMany(b => b.Sections).WithMany().UsingEntity<BusinessSection>(
                    j => j.HasOne(bs => bs.Section).WithMany(s => s.BusinessSections).HasForeignKey(bs => bs.SectionID),
                    j => j.HasOne(bs => bs.Business).WithMany(b => b.BusinessSections).HasForeignKey(bs => bs.BusinessID)
                );
            });

            // LedgerGroup -> Ledger
            modelBuilder.Entity<Ledger>(e =>
            {
                e.HasOne(l => l.LedgerGroup).WithMany(g => g.Ledgers)
                    .HasForeignKey(l => l.LedgerGroupID);
            });

            // LedgerJournal
            modelBuilder.Entity<LedgerJournal>(e =>
            {
                e.HasOne(lj => lj.Business).WithMany(b => b.LedgerJournals)
                    .HasForeignKey(lj => lj.BusinessID);
                e.HasOne(lj => lj.Ledger).WithMany(l => l.LedgerJournals)
                    .HasForeignKey(lj => lj.LedgerID);
            });

            // ProductGroup -> Product
            modelBuilder.Entity<Product>(e =>
            {
                e.HasOne(p => p.ProductGroup).WithMany(pg => pg.Products)
                    .HasForeignKey(p => p.ProductGroupID);
                e.HasOne(p => p.Section).WithMany(s => s.Products)
                    .HasForeignKey(p => p.SectionID);
                e.HasOne(p => p.Measurement).WithMany(m => m.Products)
                    .HasForeignKey(p => p.MeasurementID);
            });

            // ProductTaxMapping
            modelBuilder.Entity<ProductTaxMapping>(e =>
            {
                e.HasOne(ptm => ptm.Product).WithMany(p => p.ProductTaxMappings)
                    .HasForeignKey(ptm => ptm.ProductID);
                e.HasOne(ptm => ptm.Tax).WithMany(t => t.ProductTaxMappings)
                    .HasForeignKey(ptm => ptm.TaxID);
            });

            // Purchase
            modelBuilder.Entity<Purchase>(e =>
            {
                e.HasOne(p => p.Business).WithMany(b => b.Purchases)
                    .HasForeignKey(p => p.BusinessID);
                e.HasOne(p => p.Section).WithMany(s => s.Purchases)
                    .HasForeignKey(p => p.SectionID);
                e.HasOne(p => p.Ledger).WithMany(l => l.Purchases)
                    .HasForeignKey(p => p.VendorID).IsRequired(false);
            });

            // PurchaseDetail
            modelBuilder.Entity<PurchaseDetail>(e =>
            {
                e.HasOne(pd => pd.Purchase).WithMany(p => p.PurchaseDetails)
                    .HasForeignKey(pd => pd.PurchaseID);
                e.HasOne(pd => pd.Product).WithMany(p => p.PurchaseDetails)
                    .HasForeignKey(pd => pd.ProductID);
            });

            // Sale
            modelBuilder.Entity<Sale>(e =>
            {
                e.HasOne(s => s.Business).WithMany(b => b.Sales)
                    .HasForeignKey(s => s.BusinessID);
                e.HasOne(s => s.Section).WithMany(sec => sec.Sales)
                    .HasForeignKey(s => s.SectionID);
                e.HasOne(s => s.Ledger).WithMany(l => l.Sales)
                    .HasForeignKey(s => s.CustomerID).IsRequired(false);
            });

            // SaleDetail
            modelBuilder.Entity<SaleDetail>(e =>
            {
                e.HasOne(sd => sd.Sale).WithMany(s => s.SaleDetails)
                    .HasForeignKey(sd => sd.SaleID);
                e.HasOne(sd => sd.Product).WithMany(p => p.SaleDetails)
                    .HasForeignKey(sd => sd.ProductID);
            });

            // ReturnSale
            modelBuilder.Entity<ReturnSale>(e =>
            {
                e.HasOne(rs => rs.Business).WithMany(b => b.ReturnSales)
                    .HasForeignKey(rs => rs.BusinessID);
                e.HasOne(rs => rs.Section).WithMany(s => s.ReturnSales)
                    .HasForeignKey(rs => rs.SectionID);
                e.HasOne(rs => rs.Ledger).WithMany(l => l.ReturnSales)
                    .HasForeignKey(rs => rs.CustomerID).IsRequired(false);
            });

            // ReturnSaleDetail
            modelBuilder.Entity<ReturnSaleDetail>(e =>
            {
                e.HasOne(rd => rd.ReturnSale).WithMany(rs => rs.ReturnSaleDetails)
                    .HasForeignKey(rd => rd.SaleID);
                e.HasOne(rd => rd.Product).WithMany(p => p.ReturnSaleDetails)
                    .HasForeignKey(rd => rd.ProductID);
            });

            // SaleDetailTracking
            modelBuilder.Entity<SaleDetailTracking>(e =>
            {
                e.HasOne(sdt => sdt.PurchaseDetail).WithMany(pd => pd.SaleDetailTrackings)
                    .HasForeignKey(sdt => sdt.PurchaseDetailsID);
                e.HasOne(sdt => sdt.SaleDetail).WithMany(sd => sd.SaleDetailTrackings)
                    .HasForeignKey(sdt => sdt.SaleDetailsID);
            });

            // Voucher - two FK to Ledger
            modelBuilder.Entity<Voucher>(e =>
            {
                e.HasOne(v => v.Ledger).WithMany(l => l.Vouchers)
                    .HasForeignKey(v => v.FromLedger).IsRequired(false);
                e.HasOne(v => v.Ledger1).WithMany(l => l.Vouchers1)
                    .HasForeignKey(v => v.ToLedger).IsRequired(false);
            });

            // OBStockItem
            modelBuilder.Entity<OBStockItem>(e =>
            {
                e.HasOne(o => o.Business).WithMany(b => b.OBStockItems)
                    .HasForeignKey(o => o.BusinessID);
                e.HasOne(o => o.Product).WithMany(p => p.OBStockItems)
                    .HasForeignKey(o => o.ProductID);
            });

            // ProductGroup -> Section
            modelBuilder.Entity<ProductGroup>(e =>
            {
                e.HasOne(pg => pg.Section).WithMany(s => s.ProductGroups)
                    .HasForeignKey(pg => pg.SectionID).IsRequired(false);
            });
        }
    }
}
