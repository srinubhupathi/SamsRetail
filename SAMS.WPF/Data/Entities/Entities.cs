// ============================================================
// SAMS Entity Classes - Matching existing SQL Server schema
// These are plain C# classes matching the existing tables.
// ============================================================
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMS.WPF.Data.Entities
{
    [Table("Businesses")]
    public class Business
    {
        [Key] public int BusinessID { get; set; }
        [Required] public string BusinessName { get; set; } = "";
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? State { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? TIN { get; set; }
        public string? PAN { get; set; }
        public string? BankName { get; set; }
        public string? AccountNo { get; set; }
        public string? IFSCCode { get; set; }
        public string? GST { get; set; }
        public string? HeaderNote { get; set; }

        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<ReturnSale> ReturnSales { get; set; } = new List<ReturnSale>();
        public ICollection<LedgerJournal> LedgerJournals { get; set; } = new List<LedgerJournal>();
        public ICollection<OBStockItem> OBStockItems { get; set; } = new List<OBStockItem>();
    }

    [Table("BusinessSections")]
    public class BusinessSection
    {
        [Key] public int BusinessSectionID { get; set; }
        public int BusinessID { get; set; }
        public int SectionID { get; set; }
        public Business? Business { get; set; }
        public Section? Section { get; set; }
    }

    [Table("Sections")]
    public class Section
    {
        [Key] public int SectionID { get; set; }
        [Required] public string SectionName { get; set; } = "";
        public string? Prefix { get; set; }
        public ICollection<BusinessSection> BusinessSections { get; set; } = new List<BusinessSection>();
        public ICollection<ProductGroup> ProductGroups { get; set; } = new List<ProductGroup>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<ReturnSale> ReturnSales { get; set; } = new List<ReturnSale>();
    }

    [Table("LedgerGroups")]
    public class LedgerGroup
    {
        [Key] public int LedgerGroupID { get; set; }
        [Required] public string GroupName { get; set; } = "";
        public ICollection<Ledger> Ledgers { get; set; } = new List<Ledger>();
    }

    [Table("Ledgers")]
    public class Ledger
    {
        [Key] public int LedgerID { get; set; }
        public int LedgerGroupID { get; set; }
        [Required] public string LedgerName { get; set; } = "";
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? State { get; set; }
        public string? Pin { get; set; }
        public string? Phone1 { get; set; }
        public string? Email { get; set; }
        public string? PAN { get; set; }
        public string? TIN { get; set; }
        public string? STax { get; set; }
        public string? CST { get; set; }
        public double? OpenningBalance { get; set; }
        public int? OpenningBalanceType { get; set; } // 1=Cr, 2=Dr
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? MasterBusinessID { get; set; }

        public LedgerGroup? LedgerGroup { get; set; }
        public ICollection<LedgerJournal> LedgerJournals { get; set; } = new List<LedgerJournal>();
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<ReturnSale> ReturnSales { get; set; } = new List<ReturnSale>();
        public ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
        public ICollection<Voucher> Vouchers1 { get; set; } = new List<Voucher>();
    }

    [Table("LedgerJournals")]
    public class LedgerJournal
    {
        [Key] public int LedgerJournalID { get; set; }
        public int BusinessID { get; set; }
        public DateTime TransactionDate { get; set; }
        public int LedgerID { get; set; }
        public double DrAmount { get; set; }
        public double CrAmount { get; set; }
        public string? Narration { get; set; }
        public string? ChequeNo { get; set; }
        public string? EntryType { get; set; }
        public int? ReferenceID { get; set; }
        public Business? Business { get; set; }
        public Ledger? Ledger { get; set; }
    }

    [Table("Measurements")]
    public class Measurement
    {
        [Key] public int MeasurementID { get; set; }
        [Required] public string MeasurementName { get; set; } = "";
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    [Table("ProductGroups")]
    public class ProductGroup
    {
        [Key] public int ProductGroupID { get; set; }
        public int? SectionID { get; set; }
        public int? ParentGroupID { get; set; }
        [Required] public string GroupName { get; set; } = "";
        public string? Description { get; set; }
        public Section? Section { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    [Table("Taxes")]
    public class Tax
    {
        [Key] public int TaxID { get; set; }
        [Required] public string TaxName { get; set; } = "";
        public double? TaxPercentage { get; set; }
        public double? CGST { get; set; }
        public double? SGST { get; set; }
        public ICollection<ProductTaxMapping> ProductTaxMappings { get; set; } = new List<ProductTaxMapping>();
    }

    [Table("Products")]
    public class Product
    {
        [Key] public int ProductID { get; set; }
        public int? ProductGroupID { get; set; }
        public int? SectionID { get; set; }
        public int? MeasurementID { get; set; }
        [Required] public string ProductName { get; set; } = "";
        public string? Description { get; set; }
        public string? HSN { get; set; }
        public double? DefaultPurchasePrice { get; set; }
        public double? DefaultSalePrice { get; set; }
        public double? DefaultMRP { get; set; }
        public double? ReorderLevel { get; set; }
        public int? Status { get; set; }
        public bool? BarCodeActive { get; set; }
        public string? BarCode { get; set; }

        public ProductGroup? ProductGroup { get; set; }
        public Section? Section { get; set; }
        public Measurement? Measurement { get; set; }
        public ICollection<ProductTaxMapping> ProductTaxMappings { get; set; } = new List<ProductTaxMapping>();
        public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
        public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
        public ICollection<ReturnSaleDetail> ReturnSaleDetails { get; set; } = new List<ReturnSaleDetail>();
        public ICollection<OBStockItem> OBStockItems { get; set; } = new List<OBStockItem>();
    }

    [Table("ProductTaxMappings")]
    public class ProductTaxMapping
    {
        [Key] public int ProductTaxMappingID { get; set; }
        public int ProductID { get; set; }
        public int TaxID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Product? Product { get; set; }
        public Tax? Tax { get; set; }
    }

    [Table("Purchases")]
    public class Purchase
    {
        [Key] public int PurchaseID { get; set; }
        public int BusinessID { get; set; }
        public int SectionID { get; set; }
        public int? VendorID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? VendorName { get; set; }
        public double? InvoiceAmount { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGSTValue { get; set; }
        public double? FreightandHamali { get; set; }
        public int? OtherCharges2 { get; set; }
        public string? Notes { get; set; }

        public Business? Business { get; set; }
        public Section? Section { get; set; }
        public Ledger? Ledger { get; set; }
        public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    }

    [Table("PurchaseDetails")]
    public class PurchaseDetail
    {
        [Key] public int PurchaseDetailsID { get; set; }
        public int PurchaseID { get; set; }
        public int ProductID { get; set; }
        public string? BatchNumber { get; set; }
        public string? Size { get; set; }
        public double? Quantity { get; set; }
        public double? PurchasePrice { get; set; }
        public double? SalePrice { get; set; }
        public double? MRP { get; set; }
        public double? Tax { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGST { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGST { get; set; }
        public double? SGSTValue { get; set; }
        public string? BarCode { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }
        public string? IDNumber { get; set; }

        public Purchase? Purchase { get; set; }
        public Product? Product { get; set; }
        public ICollection<SaleDetailTracking> SaleDetailTrackings { get; set; } = new List<SaleDetailTracking>();
    }

    [Table("Sales")]
    public class Sale
    {
        [Key] public int SalesID { get; set; }
        public int BusinessID { get; set; }
        public int SectionID { get; set; }
        public int? CustomerID { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? Phone { get; set; }
        public int? BillType { get; set; }  // 1=Cash, 2=Credit, 3=Swipe, 4=Paytm, 5=GooglePay, 6=PhonePe
        public string? BillNumberPrefix { get; set; }
        public int? BillNumber { get; set; }
        public string? ManualBillNumber { get; set; }
        public string? SaleCategory { get; set; }
        public double? Discount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGSTValue { get; set; }
        public double? BillAmount { get; set; }
        public double? NetAmount { get; set; }
        public double? OtherCharges1 { get; set; }
        public string? DCNo { get; set; }
        public string? Notes { get; set; }

        public Business? Business { get; set; }
        public Section? Section { get; set; }
        public Ledger? Ledger { get; set; }
        public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    }

    [Table("SaleDetails")]
    public class SaleDetail
    {
        [Key] public int SaleDetailsID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? BatchNumber { get; set; }
        public string? Size { get; set; }
        public double? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? MRP { get; set; }
        public double? Tax { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGST { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGST { get; set; }
        public double? SGSTValue { get; set; }
        public double? Amount { get; set; }
        public double? NetAmount { get; set; }
        public double? Discount { get; set; }
        public double? DiscountAmount { get; set; }
        public string? SerialNumber { get; set; }
        public string? IDNumber { get; set; }
        public double? PurchasePrice { get; set; }
        public string? BarCode { get; set; }
        public string? HSN { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }

        public Sale? Sale { get; set; }
        public Product? Product { get; set; }
        public ICollection<SaleDetailTracking> SaleDetailTrackings { get; set; } = new List<SaleDetailTracking>();
    }

    [Table("ReturnSales")]
    public class ReturnSale
    {
        [Key] public int SalesID { get; set; }
        public int BusinessID { get; set; }
        public int SectionID { get; set; }
        public int? CustomerID { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? Phone { get; set; }
        public int? BillType { get; set; }
        public string? BillNumberPrefix { get; set; }
        public int? BillNumber { get; set; }
        public string? ManualBillNumber { get; set; }
        public double? Discount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGSTValue { get; set; }
        public double? BillAmount { get; set; }
        public double? NetAmount { get; set; }
        public double? OtherCharges1 { get; set; }

        public Business? Business { get; set; }
        public Section? Section { get; set; }
        public Ledger? Ledger { get; set; }
        public ICollection<ReturnSaleDetail> ReturnSaleDetails { get; set; } = new List<ReturnSaleDetail>();
    }

    [Table("ReturnSaleDetails")]
    public class ReturnSaleDetail
    {
        [Key] public int SaleDetailsID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? BatchNumber { get; set; }
        public string? Size { get; set; }
        public double? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? MRP { get; set; }
        public double? Tax { get; set; }
        public double? TaxAmount { get; set; }
        public double? CGST { get; set; }
        public double? CGSTValue { get; set; }
        public double? SGST { get; set; }
        public double? SGSTValue { get; set; }
        public double? Amount { get; set; }
        public double? NetAmount { get; set; }
        public double? Discount { get; set; }
        public double? DiscountAmount { get; set; }
        public string? SerialNumber { get; set; }
        public string? BarCode { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }

        public ReturnSale? ReturnSale { get; set; }
        public Product? Product { get; set; }
    }

    [Table("SaleDetailTrackings")]
    public class SaleDetailTracking
    {
        [Key] public int SaleDetailTrackingID { get; set; }
        public int PurchaseDetailsID { get; set; }
        public int SaleDetailsID { get; set; }
        public PurchaseDetail? PurchaseDetail { get; set; }
        public SaleDetail? SaleDetail { get; set; }
    }

    [Table("OBStockItems")]
    public class OBStockItem
    {
        [Key] public int OBStockItemID { get; set; }
        public int BusinessID { get; set; }
        public int ProductID { get; set; }
        public string? BatchNumber { get; set; }
        public string? Size { get; set; }
        public double? Quantity { get; set; }
        public double? PurchasePrice { get; set; }
        public double? SalePrice { get; set; }
        public double? MRP { get; set; }
        public DateTime? TransactionDate { get; set; }
        public Business? Business { get; set; }
        public Product? Product { get; set; }
    }

    [Table("SAMSConfigurations")]
    public class SAMSConfiguration
    {
        [Key] public int ConfigID { get; set; }
        public string? KeyName { get; set; }
        public string? KeyValue { get; set; }
    }

    [Table("SAMSUsers")]
    public class SAMSUser
    {
        [Key] public int UserID { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? UserRole { get; set; }
        public bool? IsActive { get; set; }
        public int? BusinessID { get; set; }
    }

    [Table("Vouchers")]
    public class Voucher
    {
        [Key] public int VoucherID { get; set; }
        public int? BusinessID { get; set; }
        public int? VoucherNo { get; set; }
        public string? ManualVoucherNo { get; set; }
        public int? VoucherType { get; set; } // 1=Payment, 2=Receipt
        public DateTime? VoucherDate { get; set; }
        public double? Amount { get; set; }
        public int? FromLedger { get; set; }
        public int? ToLedger { get; set; }
        public string? ChqNo { get; set; }
        public string? Narration { get; set; }
        public Ledger? Ledger { get; set; }
        public Ledger? Ledger1 { get; set; }
    }
}
