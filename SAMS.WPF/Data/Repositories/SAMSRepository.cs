using Microsoft.EntityFrameworkCore;
using SAMS.WPF.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SAMS.WPF.Data.Repositories
{
    /// <summary>
    /// Central data-access repository mirroring SAMSManager functionality.
    /// Uses EF Core with the existing SQL Server schema.
    /// </summary>
    public class SAMSRepository
    {
        private readonly SAMSDbContext _db;

        public SAMSRepository()
        {
            _db = new SAMSDbContext();
        }

        public SAMSRepository(SAMSDbContext db)
        {
            _db = db;
        }

        // ================================================================
        // CONFIGURATION & AUTH
        // ================================================================
        public SAMSConfiguration? GetConfig(string key)
            => _db.SAMSConfigurations.FirstOrDefault(c => c.KeyName == key);

        public List<SAMSConfiguration> GetAllConfigs()
            => _db.SAMSConfigurations.ToList();

        public SAMSUser? GetUser(string loginID, string password)
            => _db.SAMSUsers.FirstOrDefault(u => u.UserName == loginID && u.Password == password && u.IsActive == true);

        public List<SAMSUser> GetUsers()
            => _db.SAMSUsers.ToList();

        // ================================================================
        // BUSINESS
        // ================================================================
        public Business? GetBusiness(int id)
            => _db.Businesses.FirstOrDefault(b => b.BusinessID == id);

        public List<Business> GetAllBusinesses()
            => _db.Businesses.ToList();

        public void SaveBusiness(Business b)
        {
            _db.Businesses.Add(b);
            _db.SaveChanges();
        }

        public void UpdateBusiness(Business b)
        {
            _db.Businesses.Update(b);
            _db.SaveChanges();
        }

        // ================================================================
        // SECTIONS
        // ================================================================
        public List<Section> GetAllSections()
            => _db.Sections.OrderBy(s => s.SectionName).ToList();

        public List<Section> GetBusinessSections(int businessID)
            => _db.BusinessSections
                  .Include(bs => bs.Section)
                  .Where(bs => bs.BusinessID == businessID)
                  .Select(bs => bs.Section!)
                  .OrderBy(s => s.SectionName)
                  .ToList();

        // ================================================================
        // PRODUCT GROUPS
        // ================================================================
        public List<ProductGroup> GetProductGroups(int? sectionID = null)
        {
            var q = _db.ProductGroups.AsQueryable();
            if (sectionID.HasValue)
                q = q.Where(pg => pg.SectionID == sectionID);
            return q.OrderBy(pg => pg.GroupName).ToList();
        }

        public ProductGroup? GetProductGroup(int id)
            => _db.ProductGroups.Find(id);

        public ProductGroup SaveProductGroup(ProductGroup pg)
        {
            _db.ProductGroups.Add(pg);
            _db.SaveChanges();
            return pg;
        }

        public ProductGroup UpdateProductGroup(ProductGroup pg)
        {
            var existing = _db.ProductGroups.Find(pg.ProductGroupID);
            if (existing != null)
            {
                existing.GroupName = pg.GroupName;
                existing.SectionID = pg.SectionID;
                existing.ParentGroupID = pg.ParentGroupID;
                existing.Description = pg.Description;
                _db.SaveChanges();
            }
            return existing ?? pg;
        }

        public bool DeleteProductGroup(int id)
        {
            var pg = _db.ProductGroups.Find(id);
            if (pg == null) return false;
            _db.ProductGroups.Remove(pg);
            _db.SaveChanges();
            return true;
        }

        // ================================================================
        // PRODUCTS
        // ================================================================
        public List<Product> GetProducts(int? sectionID = null, int? groupID = null)
        {
            var q = _db.Products
                       .Include(p => p.ProductGroup)
                       .Include(p => p.Measurement)
                       .AsQueryable();
            if (sectionID.HasValue)
                q = q.Where(p => p.SectionID == sectionID);
            if (groupID.HasValue)
                q = q.Where(p => p.ProductGroupID == groupID);
            return q.OrderBy(p => p.ProductName).ToList();
        }

        public Product? GetProduct(int id)
            => _db.Products
                  .Include(p => p.ProductGroup)
                  .Include(p => p.Measurement)
                  .Include(p => p.ProductTaxMappings).ThenInclude(ptm => ptm.Tax)
                  .FirstOrDefault(p => p.ProductID == id);

        public Product? GetProductByName(int sectionID, string name)
            => _db.Products.FirstOrDefault(p => p.SectionID == sectionID && p.ProductName == name);

        public Product SaveProduct(Product item)
        {
            _db.Products.Add(item);
            _db.SaveChanges();
            return item;
        }

        public Product UpdateProduct(Product item)
        {
            var existing = _db.Products.Find(item.ProductID);
            if (existing != null)
            {
                existing.ProductName = item.ProductName;
                existing.ProductGroupID = item.ProductGroupID;
                existing.SectionID = item.SectionID;
                existing.MeasurementID = item.MeasurementID;
                existing.Description = item.Description;
                existing.HSN = item.HSN;
                existing.DefaultPurchasePrice = item.DefaultPurchasePrice;
                existing.DefaultSalePrice = item.DefaultSalePrice;
                existing.DefaultMRP = item.DefaultMRP;
                existing.ReorderLevel = item.ReorderLevel;
                existing.Status = item.Status;
                existing.BarCodeActive = item.BarCodeActive;
                existing.BarCode = item.BarCode;
                _db.SaveChanges();
            }
            return existing ?? item;
        }

        public bool DeleteProduct(int id)
        {
            var p = _db.Products.Find(id);
            if (p == null) return false;
            _db.Products.Remove(p);
            _db.SaveChanges();
            return true;
        }

        public List<Measurement> GetMeasurements()
            => _db.Measurements.OrderBy(m => m.MeasurementName).ToList();

        public List<Tax> GetTaxes()
            => _db.Taxes.OrderBy(t => t.TaxName).ToList();

        // ================================================================
        // LEDGERS & GROUPS
        // ================================================================
        public List<LedgerGroup> GetLedgerGroups()
            => _db.LedgerGroups.OrderBy(g => g.GroupName).ToList();

        public LedgerGroup? GetLedgerGroup(int id)
            => _db.LedgerGroups.Find(id);

        public List<Ledger> GetLedgers(int businessID, int? groupID = null)
        {
            var q = _db.Ledgers
                       .Include(l => l.LedgerGroup)
                       .Where(l => l.MasterBusinessID == businessID)
                       .AsQueryable();
            if (groupID.HasValue)
                q = q.Where(l => l.LedgerGroupID == groupID);
            return q.OrderBy(l => l.LedgerName).ToList();
        }

        public Ledger? GetLedger(int id)
            => _db.Ledgers.Include(l => l.LedgerGroup).FirstOrDefault(l => l.LedgerID == id);

        public bool IsLedgerNameExists(int excludeID, int businessID, string name)
            => _db.Ledgers.Any(l => l.LedgerID != excludeID && l.LedgerName == name && l.MasterBusinessID == businessID);

        public Ledger SaveLedger(Ledger item)
        {
            _db.Ledgers.Add(item);
            _db.SaveChanges();
            return item;
        }

        public Ledger UpdateLedger(Ledger item)
        {
            var existing = _db.Ledgers.Find(item.LedgerID);
            if (existing != null)
            {
                existing.LedgerGroupID = item.LedgerGroupID;
                existing.LedgerName = item.LedgerName;
                existing.Address = item.Address;
                existing.Place = item.Place;
                existing.State = item.State;
                existing.Pin = item.Pin;
                existing.Phone1 = item.Phone1;
                existing.Email = item.Email;
                existing.PAN = item.PAN;
                existing.TIN = item.TIN;
                existing.STax = item.STax;
                existing.CST = item.CST;
                existing.OpenningBalance = item.OpenningBalance;
                existing.OpenningBalanceType = item.OpenningBalanceType;
                existing.Status = item.Status;
                _db.SaveChanges();
            }
            return existing ?? item;
        }

        public bool DeleteLedger(int id)
        {
            var l = _db.Ledgers.Find(id);
            if (l == null) return false;
            _db.Ledgers.Remove(l);
            _db.SaveChanges();
            return true;
        }

        // ================================================================
        // LEDGER JOURNALS / ACCOUNTS
        // ================================================================
        public double GetLedgerBalance(int ledgerID)
        {
            var lg = _db.Ledgers.FirstOrDefault(l => l.LedgerID == ledgerID);
            if (lg == null) return 0;

            double crAmt = _db.LedgerJournals.Where(lj => lj.LedgerID == ledgerID).Sum(lj => (double?)lj.CrAmount) ?? 0;
            double drAmt = _db.LedgerJournals.Where(lj => lj.LedgerID == ledgerID).Sum(lj => (double?)lj.DrAmount) ?? 0;

            if (lg.OpenningBalance.HasValue)
            {
                if (lg.OpenningBalanceType == 1) crAmt += lg.OpenningBalance.Value;
                else drAmt += lg.OpenningBalance.Value;
            }

            return crAmt - drAmt;
        }

        public List<LedgerJournal> GetLedgerJournals(int businessID, DateTime from, DateTime to)
            => _db.LedgerJournals
                  .Include(lj => lj.Ledger)
                  .Where(lj => lj.BusinessID == businessID && lj.TransactionDate >= from && lj.TransactionDate <= to)
                  .OrderBy(lj => lj.TransactionDate)
                  .ToList();

        public List<LedgerJournal> GetLedgerJournals(int businessID, int ledgerID, DateTime from, DateTime to)
            => _db.LedgerJournals
                  .Where(lj => lj.BusinessID == businessID && lj.LedgerID == ledgerID
                              && lj.TransactionDate >= from && lj.TransactionDate <= to)
                  .OrderBy(lj => lj.TransactionDate)
                  .ToList();

        // ================================================================
        // PURCHASES
        // ================================================================
        public List<Purchase> GetPurchaseList(DateTime from, DateTime to, int? sectionID = null, int? vendorID = null)
        {
            var q = _db.Purchases
                       .Include(p => p.Ledger)
                       .Include(p => p.Section)
                       .Where(p => p.TransactionDate >= from && p.TransactionDate <= to)
                       .AsQueryable();
            if (sectionID.HasValue && sectionID > 0)
                q = q.Where(p => p.SectionID == sectionID);
            if (vendorID.HasValue && vendorID > 0)
                q = q.Where(p => p.VendorID == vendorID);
            return q.OrderByDescending(p => p.PurchaseID).ToList();
        }

        public Purchase? GetPurchase(int id)
            => _db.Purchases
                  .Include(p => p.Ledger)
                  .Include(p => p.Section)
                  .Include(p => p.PurchaseDetails).ThenInclude(pd => pd.Product)
                  .FirstOrDefault(p => p.PurchaseID == id);

        public void SavePurchase(Purchase purchaseData)
        {
            _db.Purchases.Add(purchaseData);
            _db.SaveChanges();

            if (purchaseData.PurchaseID > 0 && purchaseData.OtherCharges2 != 1)
            {
                var journals = BuildPurchaseLedgerJournals(purchaseData);
                _db.LedgerJournals.AddRange(journals);
                _db.SaveChanges();
            }
        }

        public void UpdatePurchase(Purchase purchaseData)
        {
            using var ctx = new SAMSDbContext();
            var existing = ctx.Purchases
                              .Include(p => p.PurchaseDetails)
                              .FirstOrDefault(p => p.PurchaseID == purchaseData.PurchaseID);
            if (existing == null) return;

            // Update header
            existing.BusinessID = App.BusinessID;
            existing.SectionID = purchaseData.SectionID;
            existing.VendorID = purchaseData.VendorID;
            existing.TransactionDate = purchaseData.TransactionDate;
            existing.InvoiceNumber = purchaseData.InvoiceNumber;
            existing.InvoiceDate = purchaseData.InvoiceDate;
            existing.OtherCharges2 = purchaseData.OtherCharges2;
            existing.TaxAmount = purchaseData.TaxAmount ?? 0;
            existing.CGSTValue = purchaseData.CGSTValue;
            existing.SGSTValue = purchaseData.SGSTValue;
            existing.InvoiceAmount = purchaseData.InvoiceAmount ?? 0;
            existing.FreightandHamali = purchaseData.FreightandHamali;
            existing.VendorName = purchaseData.VendorName;
            ctx.SaveChanges();

            // Sync details
            SyncPurchaseDetails(ctx, existing, purchaseData.PurchaseDetails.ToList());

            // Rebuild journals
            var ljOld = ctx.LedgerJournals.Where(l => l.ReferenceID == purchaseData.PurchaseID && l.EntryType == "Purchase").ToList();
            ctx.LedgerJournals.RemoveRange(ljOld);
            ctx.SaveChanges();

            if (purchaseData.OtherCharges2 != 1)
            {
                var journals = BuildPurchaseLedgerJournals(purchaseData);
                ctx.LedgerJournals.AddRange(journals);
                ctx.SaveChanges();
            }
        }

        public bool DeletePurchase(int purchaseID)
        {
            using var ctx = new SAMSDbContext();
            var pur = ctx.Purchases.Include(p => p.PurchaseDetails)
                          .FirstOrDefault(p => p.PurchaseID == purchaseID);
            if (pur == null) return false;

            var lj = ctx.LedgerJournals.Where(l => l.ReferenceID == purchaseID && l.EntryType == "Purchase").ToList();
            ctx.LedgerJournals.RemoveRange(lj);
            ctx.SaveChanges();

            ctx.PurchaseDetails.RemoveRange(pur.PurchaseDetails);
            ctx.SaveChanges();
            ctx.Purchases.Remove(pur);
            ctx.SaveChanges();
            return true;
        }

        private void SyncPurchaseDetails(SAMSDbContext ctx, Purchase existing, List<PurchaseDetail> newDetails)
        {
            // Remove deleted
            foreach (var old in existing.PurchaseDetails.ToList())
            {
                if (!newDetails.Any(d => d.PurchaseDetailsID == old.PurchaseDetailsID))
                {
                    ctx.PurchaseDetails.Remove(old);
                    ctx.SaveChanges();
                }
            }
            // Update / Add
            foreach (var d in newDetails)
            {
                var attached = ctx.PurchaseDetails.Find(d.PurchaseDetailsID);
                if (attached != null)
                {
                    attached.ProductID = d.ProductID;
                    attached.BatchNumber = d.BatchNumber;
                    attached.PurchasePrice = d.PurchasePrice;
                    attached.Quantity = d.Quantity;
                    attached.SalePrice = d.SalePrice;
                    attached.Size = d.Size;
                    attached.Tax = d.Tax;
                    attached.TaxAmount = d.TaxAmount;
                    attached.CGST = d.CGST; attached.CGSTValue = d.CGSTValue;
                    attached.SGST = d.SGST; attached.SGSTValue = d.SGSTValue;
                    attached.BarCode = d.BarCode;
                    attached.MRP = d.MRP;
                    ctx.SaveChanges();
                }
                else
                {
                    var n = new PurchaseDetail
                    {
                        PurchaseID = existing.PurchaseID,
                        ProductID = d.ProductID,
                        BatchNumber = d.BatchNumber,
                        PurchasePrice = d.PurchasePrice,
                        Quantity = d.Quantity,
                        SalePrice = d.SalePrice,
                        Size = d.Size,
                        Tax = d.Tax,
                        TaxAmount = d.TaxAmount,
                        CGST = d.CGST, CGSTValue = d.CGSTValue,
                        SGST = d.SGST, SGSTValue = d.SGSTValue,
                        BarCode = d.BarCode,
                        MRP = d.MRP
                    };
                    ctx.PurchaseDetails.Add(n);
                    ctx.SaveChanges();
                }
            }
        }

        private List<LedgerJournal> BuildPurchaseLedgerJournals(Purchase purchaseData)
        {
            var list = new List<LedgerJournal>();
            var lj1 = new LedgerJournal
            {
                ReferenceID = purchaseData.PurchaseID,
                BusinessID = App.BusinessID,
                TransactionDate = purchaseData.TransactionDate,
                LedgerID = purchaseData.VendorID ?? App.CashLedger,
                Narration = $"Purchase, Vendor: {purchaseData.VendorName} Inv.No.{purchaseData.InvoiceNumber}",
                EntryType = "Purchase",
                CrAmount = purchaseData.InvoiceAmount ?? 0
            };
            var lj2 = new LedgerJournal
            {
                ReferenceID = purchaseData.PurchaseID,
                BusinessID = App.BusinessID,
                TransactionDate = purchaseData.TransactionDate,
                LedgerID = App.PurchaseLedger,
                Narration = $"Purchase, Vendor: {purchaseData.VendorName} Inv.No.{purchaseData.InvoiceNumber}",
                EntryType = "Purchase",
                DrAmount = (purchaseData.InvoiceAmount ?? 0) - (purchaseData.TaxAmount ?? 0)
            };
            list.Add(lj1); list.Add(lj2);
            if ((purchaseData.TaxAmount ?? 0) > 0)
            {
                list.Add(new LedgerJournal
                {
                    ReferenceID = purchaseData.PurchaseID,
                    BusinessID = App.BusinessID,
                    TransactionDate = purchaseData.TransactionDate,
                    LedgerID = App.TaxLedger,
                    Narration = $"Purchase, Vendor: {purchaseData.VendorName} Inv.No.{purchaseData.InvoiceNumber}",
                    EntryType = "Purchase",
                    DrAmount = purchaseData.TaxAmount ?? 0
                });
            }
            return list;
        }

        // ================================================================
        // SALES
        // ================================================================
        public List<Sale> GetSaleList(DateTime from, DateTime to, int? sectionID = null, int? billType = null, string phone = "")
        {
            var q = _db.Sales
                       .Include(s => s.Section)
                       .Include(s => s.SaleDetails)
                       .Where(s => s.TransactionDate >= from && s.TransactionDate <= to)
                       .AsQueryable();
            if (sectionID.HasValue && sectionID > 0) q = q.Where(s => s.SectionID == sectionID);
            if (billType.HasValue && billType > 0) q = q.Where(s => s.BillType == billType);
            if (!string.IsNullOrWhiteSpace(phone)) q = q.Where(s => s.Phone!.Contains(phone));
            return q.OrderByDescending(s => s.SalesID).ToList();
        }

        public Sale? GetSale(int id)
            => _db.Sales
                  .Include(s => s.Section)
                  .Include(s => s.Ledger)
                  .Include(s => s.SaleDetails).ThenInclude(sd => sd.Product)
                  .FirstOrDefault(s => s.SalesID == id);

        public void SaveSale(Sale saleData)
        {
            _db.Sales.Add(saleData);
            _db.SaveChanges();
            if (saleData.SalesID > 0)
            {
                _db.LedgerJournals.AddRange(BuildSaleLedgerJournals(saleData));
                _db.SaveChanges();
            }
        }

        public void UpdateSale(Sale saleData)
        {
            using var ctx = new SAMSDbContext();
            var existing = ctx.Sales.Include(s => s.SaleDetails)
                               .FirstOrDefault(s => s.SalesID == saleData.SalesID);
            if (existing == null) return;

            // Copy header fields
            existing.BusinessID = App.BusinessID;
            existing.SectionID = saleData.SectionID;
            existing.CustomerID = saleData.CustomerID;
            existing.TransactionDate = saleData.TransactionDate;
            existing.CustomerName = saleData.CustomerName;
            existing.Address = saleData.Address;
            existing.Place = saleData.Place;
            existing.Phone = saleData.Phone;
            existing.BillType = saleData.BillType;
            existing.BillNumberPrefix = saleData.BillNumberPrefix;
            existing.BillNumber = saleData.BillNumber;
            existing.ManualBillNumber = saleData.ManualBillNumber;
            existing.SaleCategory = saleData.SaleCategory;
            existing.Discount = saleData.Discount ?? 0;
            existing.DiscountAmount = saleData.DiscountAmount ?? 0;
            existing.TaxAmount = saleData.TaxAmount ?? 0;
            existing.CGSTValue = saleData.CGSTValue;
            existing.SGSTValue = saleData.SGSTValue;
            existing.BillAmount = saleData.BillAmount;
            existing.NetAmount = saleData.NetAmount;
            existing.OtherCharges1 = saleData.OtherCharges1;
            ctx.SaveChanges();

            SyncSaleDetails(ctx, existing, saleData.SaleDetails.ToList());

            // Rebuild journals
            var ljOld = ctx.LedgerJournals.Where(l => l.ReferenceID == saleData.SalesID && l.EntryType == "Sale").ToList();
            ctx.LedgerJournals.RemoveRange(ljOld);
            ctx.SaveChanges();
            ctx.LedgerJournals.AddRange(BuildSaleLedgerJournals(saleData));
            ctx.SaveChanges();
        }

        public void DeleteSale(int saleID)
        {
            using var ctx = new SAMSDbContext();
            var sale = ctx.Sales.Include(s => s.SaleDetails)
                             .FirstOrDefault(s => s.SalesID == saleID);
            if (sale == null) return;
            var lj = ctx.LedgerJournals.Where(l => l.ReferenceID == saleID && l.EntryType == "Sale").ToList();
            ctx.LedgerJournals.RemoveRange(lj);
            ctx.SaveChanges();
            ctx.SaleDetails.RemoveRange(sale.SaleDetails);
            ctx.SaveChanges();
            ctx.Sales.Remove(sale);
            ctx.SaveChanges();
        }

        private void SyncSaleDetails(SAMSDbContext ctx, Sale existing, List<SaleDetail> newDetails)
        {
            foreach (var old in existing.SaleDetails.ToList())
            {
                if (!newDetails.Any(d => d.SaleDetailsID == old.SaleDetailsID))
                {
                    ctx.SaleDetails.Remove(old);
                    ctx.SaveChanges();
                }
            }
            foreach (var d in newDetails)
            {
                var att = ctx.SaleDetails.Find(d.SaleDetailsID);
                if (att != null)
                {
                    att.ProductID = d.ProductID; att.ProductName = d.ProductName;
                    att.BatchNumber = d.BatchNumber; att.Quantity = d.Quantity;
                    att.SalePrice = d.SalePrice; att.Size = d.Size;
                    att.Tax = d.Tax; att.TaxAmount = d.TaxAmount;
                    att.CGST = d.CGST; att.CGSTValue = d.CGSTValue;
                    att.SGST = d.SGST; att.SGSTValue = d.SGSTValue;
                    att.Amount = d.Amount; att.NetAmount = d.NetAmount;
                    att.Discount = d.Discount; att.DiscountAmount = d.DiscountAmount;
                    att.MRP = d.MRP; att.SerialNumber = d.SerialNumber;
                    att.IDNumber = d.IDNumber; att.PurchasePrice = d.PurchasePrice;
                    ctx.SaveChanges();
                }
                else
                {
                    var n = new SaleDetail
                    {
                        SaleID = existing.SalesID,
                        ProductID = d.ProductID, ProductName = d.ProductName,
                        BatchNumber = d.BatchNumber, Quantity = d.Quantity,
                        SalePrice = d.SalePrice, Size = d.Size,
                        Tax = d.Tax, TaxAmount = d.TaxAmount,
                        CGST = d.CGST, CGSTValue = d.CGSTValue,
                        SGST = d.SGST, SGSTValue = d.SGSTValue,
                        Amount = d.Amount, NetAmount = d.NetAmount,
                        Discount = d.Discount, DiscountAmount = d.DiscountAmount,
                        MRP = d.MRP, SerialNumber = d.SerialNumber,
                        IDNumber = d.IDNumber, PurchasePrice = d.PurchasePrice
                    };
                    ctx.SaleDetails.Add(n);
                    ctx.SaveChanges();
                }
            }
        }

        private List<LedgerJournal> BuildSaleLedgerJournals(Sale saleData)
        {
            var list = new List<LedgerJournal>();
            int custLedger = saleData.BillType switch
            {
                2 => saleData.CustomerID ?? App.CashLedger,
                3 => App.SwipeLedger,
                4 => App.PAYTM,
                5 => App.GOOGLEPAY,
                6 => App.PHONEPE,
                _ => App.CashLedger
            };
            string narr = $"Customer: {saleData.CustomerName} Bill.No.{saleData.BillNumberPrefix}/{saleData.BillNumber}";
            list.Add(new LedgerJournal
            {
                ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                LedgerID = custLedger, Narration = narr,
                ChequeNo = $"{saleData.BillNumberPrefix}/{saleData.BillNumber}",
                EntryType = "Sale", DrAmount = saleData.NetAmount ?? 0
            });
            list.Add(new LedgerJournal
            {
                ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                LedgerID = App.SaleLedger, Narration = narr,
                ChequeNo = $"{saleData.BillNumberPrefix}/{saleData.BillNumber}",
                EntryType = "Sale",
                CrAmount = (saleData.NetAmount ?? 0) - (saleData.TaxAmount ?? 0) + (saleData.OtherCharges1 ?? 0) + (saleData.DiscountAmount ?? 0)
            });
            if ((saleData.TaxAmount ?? 0) > 0)
                list.Add(new LedgerJournal
                {
                    ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                    TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                    LedgerID = App.TaxLedger, Narration = narr, EntryType = "Sale",
                    CrAmount = saleData.TaxAmount ?? 0
                });
            if (((saleData.DiscountAmount ?? 0) + (saleData.OtherCharges1 ?? 0)) > 0)
                list.Add(new LedgerJournal
                {
                    ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                    TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                    LedgerID = App.DiscountLedger, Narration = narr, EntryType = "Sale",
                    DrAmount = (saleData.DiscountAmount ?? 0) + (saleData.OtherCharges1 ?? 0)
                });
            return list;
        }

        // ================================================================
        // RETURN SALES
        // ================================================================
        public List<ReturnSale> GetReturnSaleList(DateTime from, DateTime to, int? sectionID = null)
        {
            var q = _db.ReturnSales
                       .Include(rs => rs.Section)
                       .Where(rs => rs.TransactionDate >= from && rs.TransactionDate <= to)
                       .AsQueryable();
            if (sectionID.HasValue && sectionID > 0)
                q = q.Where(rs => rs.SectionID == sectionID);
            return q.OrderByDescending(rs => rs.SalesID).ToList();
        }

        public ReturnSale? GetReturnSale(int id)
            => _db.ReturnSales
                  .Include(rs => rs.ReturnSaleDetails).ThenInclude(rd => rd.Product)
                  .FirstOrDefault(rs => rs.SalesID == id);

        public void SaveReturnSale(ReturnSale saleData)
        {
            _db.ReturnSales.Add(saleData);
            _db.SaveChanges();
            if (saleData.SalesID > 0)
            {
                _db.LedgerJournals.AddRange(BuildReturnSaleLedgerJournals(saleData));
                _db.SaveChanges();
            }
        }

        public void DeleteReturnSale(int saleID)
        {
            using var ctx = new SAMSDbContext();
            var rs = ctx.ReturnSales.Include(r => r.ReturnSaleDetails)
                          .FirstOrDefault(r => r.SalesID == saleID);
            if (rs == null) return;
            var lj = ctx.LedgerJournals.Where(l => l.ReferenceID == saleID && l.EntryType == "Sale Return").ToList();
            ctx.LedgerJournals.RemoveRange(lj);
            ctx.SaveChanges();
            ctx.ReturnSaleDetails.RemoveRange(rs.ReturnSaleDetails);
            ctx.SaveChanges();
            ctx.ReturnSales.Remove(rs);
            ctx.SaveChanges();
        }

        private List<LedgerJournal> BuildReturnSaleLedgerJournals(ReturnSale saleData)
        {
            var list = new List<LedgerJournal>();
            int custLedger = saleData.BillType switch
            {
                2 => saleData.CustomerID ?? App.CashLedger,
                3 => App.SwipeLedger,
                4 => App.PAYTM,
                5 => App.GOOGLEPAY,
                6 => App.PHONEPE,
                _ => App.CashLedger
            };
            string narr = $"Customer: {saleData.CustomerName} Bill.No.{saleData.BillNumberPrefix}/{saleData.BillNumber}";
            list.Add(new LedgerJournal
            {
                ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                LedgerID = custLedger, Narration = narr, EntryType = "Sale Return",
                CrAmount = saleData.NetAmount ?? 0
            });
            list.Add(new LedgerJournal
            {
                ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                LedgerID = App.SaleLedger, Narration = narr, EntryType = "Sale Return",
                DrAmount = (saleData.NetAmount ?? 0) - (saleData.TaxAmount ?? 0) + (saleData.OtherCharges1 ?? 0) + (saleData.DiscountAmount ?? 0)
            });
            if ((saleData.TaxAmount ?? 0) > 0)
                list.Add(new LedgerJournal
                {
                    ReferenceID = saleData.SalesID, BusinessID = App.BusinessID,
                    TransactionDate = saleData.TransactionDate ?? DateTime.Today,
                    LedgerID = App.TaxLedger, Narration = narr, EntryType = "Sale Return",
                    DrAmount = saleData.TaxAmount ?? 0
                });
            return list;
        }

        // ================================================================
        // BILL NUMBERS
        // ================================================================
        public int GetNextBillNumber(string prefix, int businessID)
        {
            int max = _db.Sales
                         .Where(s => s.BillNumberPrefix == prefix && s.BusinessID == businessID && s.BillNumber.HasValue)
                         .Max(s => (int?)s.BillNumber) ?? 0;
            return max + 1;
        }

        // ================================================================
        // VOUCHERS (PAYMENT / RECEIPT)
        // ================================================================
        public List<Voucher> GetVoucherList(int voucherType, int businessID)
            => _db.Vouchers
                  .Include(v => v.Ledger)
                  .Include(v => v.Ledger1)
                  .Where(v => v.VoucherType == voucherType && v.BusinessID == businessID)
                  .OrderByDescending(v => v.VoucherID)
                  .ToList();

        public int GetNextVoucherNumber(int voucherType, int businessID)
        {
            int max = _db.Vouchers
                         .Where(v => v.VoucherType == voucherType && v.BusinessID == businessID && v.VoucherNo.HasValue)
                         .Max(v => (int?)v.VoucherNo) ?? 0;
            return max + 1;
        }

        public Voucher SaveVoucher(Voucher vData)
        {
            _db.Vouchers.Add(vData);
            _db.SaveChanges();
            if (vData.VoucherID > 0)
            {
                _db.LedgerJournals.AddRange(BuildVoucherLedgerJournals(vData));
                _db.SaveChanges();
            }
            return vData;
        }

        public void DeleteVoucher(int voucherID)
        {
            using var ctx = new SAMSDbContext();
            var v = ctx.Vouchers.Find(voucherID);
            if (v == null) return;
            string etype = v.VoucherType == 1 ? "PMT" : "RCP";
            var lj = ctx.LedgerJournals.Where(l => l.ReferenceID == voucherID && l.EntryType == etype).ToList();
            ctx.LedgerJournals.RemoveRange(lj);
            ctx.Vouchers.Remove(v);
            ctx.SaveChanges();
        }

        private List<LedgerJournal> BuildVoucherLedgerJournals(Voucher vData)
        {
            string etype = vData.VoucherType == 1 ? "PMT" : "RCP";
            var lj1 = new LedgerJournal
            {
                ReferenceID = vData.VoucherID,
                BusinessID = vData.BusinessID ?? App.BusinessID,
                TransactionDate = vData.VoucherDate ?? DateTime.Today,
                LedgerID = vData.FromLedger ?? App.CashLedger,
                Narration = vData.Narration,
                ChequeNo = vData.ChqNo,
                EntryType = etype
            };
            var lj2 = new LedgerJournal
            {
                ReferenceID = vData.VoucherID,
                BusinessID = vData.BusinessID ?? App.BusinessID,
                TransactionDate = vData.VoucherDate ?? DateTime.Today,
                LedgerID = vData.ToLedger ?? App.CashLedger,
                Narration = vData.Narration,
                ChequeNo = vData.ChqNo,
                EntryType = etype
            };
            if (vData.VoucherType == 1) { lj1.DrAmount = vData.Amount ?? 0; lj2.CrAmount = vData.Amount ?? 0; }
            else { lj1.CrAmount = vData.Amount ?? 0; lj2.DrAmount = vData.Amount ?? 0; }
            return new List<LedgerJournal> { lj1, lj2 };
        }

        // ================================================================
        // STOCK / DASHBOARD
        // ================================================================
        public double GetStockAvailability(int productID, string model, string size)
        {
            double purQty = _db.PurchaseDetails
                               .Where(p => p.ProductID == productID && p.BatchNumber == model && p.Size == size)
                               .Sum(p => (double?)p.Quantity) ?? 0;
            double saleQty = _db.SaleDetails
                                .Where(s => s.ProductID == productID && s.BatchNumber == model && s.Size == size)
                                .Sum(s => (double?)s.Quantity) ?? 0;
            double retQty = _db.ReturnSaleDetails
                               .Where(r => r.ProductID == productID && r.BatchNumber == model && r.Size == size)
                               .Sum(r => (double?)r.Quantity) ?? 0;
            return purQty + retQty - saleQty;
        }

        public DashboardStats GetDashboardStats(int businessID, DateTime today)
        {
            var todayStart = today.Date;
            var todayEnd = todayStart.AddDays(1);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            return new DashboardStats
            {
                TodaySales = _db.Sales
                    .Where(s => s.BusinessID == businessID && s.TransactionDate >= todayStart && s.TransactionDate < todayEnd)
                    .Sum(s => (double?)s.NetAmount) ?? 0,
                TodayPurchases = _db.Purchases
                    .Where(p => p.BusinessID == businessID && p.TransactionDate >= todayStart && p.TransactionDate < todayEnd)
                    .Sum(p => (double?)p.InvoiceAmount) ?? 0,
                MonthSales = _db.Sales
                    .Where(s => s.BusinessID == businessID && s.TransactionDate >= monthStart && s.TransactionDate < todayEnd)
                    .Sum(s => (double?)s.NetAmount) ?? 0,
                MonthPurchases = _db.Purchases
                    .Where(p => p.BusinessID == businessID && p.TransactionDate >= monthStart && p.TransactionDate < todayEnd)
                    .Sum(p => (double?)p.InvoiceAmount) ?? 0,
                TotalProducts = _db.Products.Count(),
                TotalCustomers = _db.Ledgers.Count(l => l.MasterBusinessID == businessID)
            };
        }

        public List<MonthlySalesSummary> GetMonthlySales(int businessID, int year)
        {
            return _db.Sales
                      .Where(s => s.BusinessID == businessID && s.TransactionDate.HasValue && s.TransactionDate.Value.Year == year)
                      .GroupBy(s => s.TransactionDate!.Value.Month)
                      .Select(g => new MonthlySalesSummary { Month = g.Key, Amount = g.Sum(s => s.NetAmount ?? 0) })
                      .OrderBy(m => m.Month)
                      .ToList();
        }

        public List<OutstandingLedger> GetOutstandingReport(int businessID)
        {
            var ledgers = _db.Ledgers
                             .Where(l => l.MasterBusinessID == businessID)
                             .ToList();

            var journals = _db.LedgerJournals
                              .Where(lj => lj.BusinessID == businessID)
                              .GroupBy(lj => lj.LedgerID)
                              .Select(g => new { LedgerID = g.Key, Dr = g.Sum(x => x.DrAmount), Cr = g.Sum(x => x.CrAmount) })
                              .ToList();

            var result = new List<OutstandingLedger>();
            foreach (var l in ledgers)
            {
                double crAmt = l.OpenningBalanceType == 1 ? (l.OpenningBalance ?? 0) : 0;
                double drAmt = l.OpenningBalanceType == 2 ? (l.OpenningBalance ?? 0) : 0;
                var j = journals.FirstOrDefault(x => x.LedgerID == l.LedgerID);
                if (j != null) { drAmt += j.Dr; crAmt += j.Cr; }
                double bal = drAmt - crAmt;
                if (bal != 0)
                    result.Add(new OutstandingLedger
                    {
                        LedgerID = l.LedgerID, LedgerName = l.LedgerName ?? "",
                        Place = l.Place ?? "",
                        Balance = Math.Abs(bal),
                        BalanceType = bal > 0 ? "Dr" : "Cr"
                    });
            }
            return result.OrderBy(r => r.LedgerName).ToList();
        }
    }

    // ================================================================
    // DTO Classes
    // ================================================================
    public class DashboardStats
    {
        public double TodaySales { get; set; }
        public double TodayPurchases { get; set; }
        public double MonthSales { get; set; }
        public double MonthPurchases { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
    }

    public class MonthlySalesSummary
    {
        public int Month { get; set; }
        public double Amount { get; set; }
        public string MonthName => new DateTime(2000, Month, 1).ToString("MMM");
    }

    public class OutstandingLedger
    {
        public int LedgerID { get; set; }
        public string LedgerName { get; set; } = "";
        public string Place { get; set; } = "";
        public double Balance { get; set; }
        public string BalanceType { get; set; } = ""; // Dr or Cr
    }

    public class ProductStockView
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string? GroupName { get; set; }
        public string? BatchNumber { get; set; }
        public string? Size { get; set; }
        public double OB { get; set; }
        public double Purchase { get; set; }
        public double Return { get; set; }
        public double Sale { get; set; }
        public double Balance { get; set; }
        public double? MRP { get; set; }
        public double? PurchasePrice { get; set; }
    }
}
