using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects.DataClasses;
using System.Data.EntityModel;
using SAMSData;
using System.Data;

namespace SAMSClient
{
    class SAMSManager
    {

        SAMSEntities se = new SAMSEntities();
        public SAMSManager()
        {
        }


        #region Services

        //public IQueryable<ServiceStatusCode> GetServiceStatusCodes()
        //{
        //    var codes = from s in se.ServiceStatusCodes
        //                where s.ServiceStatus.ToLower() !="all"
        //                orderby s.ServiceStatusID 
        //                select s;

        //    return codes;
        //}

        //public IQueryable<ServiceStatusCode> GetAllServiceStatusCodes()
        //{
        //    var codes = from s in se.ServiceStatusCodes                        
        //                orderby s.ServiceStatus
        //                select s;

        //    return codes;
        //}

        //public void SaveJobCard(JobCard jc)
        //{
        //    se.AddToJobCards(jc);
        //    se.SaveChanges();
        //}

        //public void UpdateJobCard(JobCard jc)
        //{
        //    SAMSEntities se1 = new SAMSEntities();
        //    JobCard jcd = (from j in se1.JobCards
        //                   where j.JobCardID == jc.JobCardID
        //                   select j).FirstOrDefault();

        //    jcd.BusinessID = jc.BusinessID;
        //    jcd.ServiceNumber = jc.ServiceNumber;
        //    jcd.TransactionDate = jc.TransactionDate;
        //    jcd.ManualJobCardNo = jc.ManualJobCardNo;
        //    jcd.ActualAmount = jc.ActualAmount;
        //    jcd.AdvanceAmount = jc.AdvanceAmount;
        //    jcd.ServiceCode = jc.ServiceCode;
        //    jcd.Status = jc.Status;
        //    jcd.CreatedBy = jc.CreatedBy;
        //    jcd.CustomerName = jc.CustomerName;
        //    jcd.Address = jc.Address;
        //    jcd.Place = jc.Place;
        //    jcd.Phone = jc.Phone;
        //    jcd.ItemName = jc.ItemName;
        //    jcd.ItemDetails = jc.ItemDetails;
        //    jcd.ComplaintDescription = jc.ComplaintDescription;
        //    jcd.ModifiedDate = DateTime.Now;
        //    jcd.IDNumber = jc.IDNumber;
        //    jcd.Accessories = jc.Accessories;

        //    se1.SaveChanges();
        //    se1 = null;
        //}

        //public void SaveJobCardDetail(JobCardDetail jcd)
        //{
        //    SAMSEntities se1 = new SAMSEntities();
        //    se1.AddToJobCardDetails(jcd);
        //    se1.SaveChanges();

        //    se1 = null;
        //}

        //public JobCard GetJobCard(int jobCardID)
        //{
        //    JobCard jc = (from j in se.JobCards                          
        //                  where j.JobCardID == jobCardID
        //                  select j).FirstOrDefault();

        //    return jc;
        //}

        //public JobCard GetJobCard(string code)
        //{
        //    JobCard jc = (from j in se.JobCards
        //                  where j.ServiceCode == code
        //                  select j).FirstOrDefault();

        //    return jc;
        //}

        //public IQueryable<JobCard> GetJobList(DateTime fromDate, DateTime toDate, string status)
        //{
        //    IQueryable<JobCard> jobList;
        //    if (status != "" && status.ToLower()!="all")
        //    {
        //         jobList = from j in se.JobCards
        //                  orderby j.JobCardID descending
        //                  where j.TransactionDate >= fromDate && j.TransactionDate <= toDate && j.Status == status
        //                  select j;                
        //    }
        //    else
        //        jobList = from j in se.JobCards
        //                  orderby j.JobCardID descending
        //                  where j.TransactionDate >= fromDate && j.TransactionDate <= toDate
        //                  select j;

        //    return jobList;
        //}

        //public IQueryable<JobCard> GetJobList(string custName, string phone)
        //{
        //    IQueryable<JobCard> jobList;
        //    if (custName.Trim()!="" && phone.Trim()!="")
        //        jobList = from j in se.JobCards
        //                  orderby j.JobCardID descending
        //                  where j.CustomerName.Contains(custName) || j.Phone.Contains(phone)
        //                  select j;
        //    else
        //        if (custName.Trim()!="" )
        //            jobList = from j in se.JobCards
        //                      orderby j.JobCardID descending
        //                      where j.CustomerName.Contains(custName) 
        //                      select j;
        //    else
        //            jobList = from j in se.JobCards
        //                      orderby j.JobCardID descending
        //                      where j.Phone.Contains(phone)
        //                      select j;


        //    return jobList;
        //}


        //public IQueryable<JobCardDetail> GetJobCardDetails(int jobCardID)
        //{
        //    IQueryable<JobCardDetail> jcList = (from j in se.JobCardDetails
        //                                        orderby j.DetailsEntryDate descending
        //                                        where j.JobCardID == jobCardID
        //                                        select j);

        //    return jcList;
        //}

        //public int? GetNextServiceNumber(int businessID)
        //{
        //    int? billNumber = 0;
        //    try
        //    {
        //        billNumber = (from s in se.JobCards
        //                      where s.BusinessID == businessID 
        //                      select s.ServiceNumber).Max();


        //        billNumber = billNumber + 1;
        //    }
        //    catch
        //    {
        //        billNumber = 1;
        //    }

        //    billNumber = (billNumber == null ? 1 : billNumber);

        //    return billNumber;
        //}

        #endregion


        #region userManagement

        public IQueryable<SAMSConfiguration> GetConfigurationData()
        {
            IQueryable<SAMSConfiguration> configList = from c in se.SAMSConfigurations
                                                       select c;

            return configList;
        }

        public SAMSUser GetUser(string loginID, string password)
        {
            SAMSUser su = (from s in se.SAMSUsers
                           where s.UserName == loginID && s.Password == password && s.Status == true
                           select s).FirstOrDefault();

            return su;
        }

        public SAMSUser GetUser(int userid)
        {
            SAMSUser su = (from s in se.SAMSUsers
                           where s.UserID == userid
                           select s).FirstOrDefault();

            return su;
        }

        public IQueryable<SAMSUser> GetUserList()
        {
            IQueryable<SAMSUser> su = (from s in se.SAMSUsers
                                       select s);
            return su;
        }


        public Business GetBusiness()
        {
            Business bm = (from b in se.Businesses
                           where b.Status == true
                           select b).FirstOrDefault();

            return bm;
        }

        public void SaveBusiness(Business bd)
        {
            se.AddToBusinesses(bd);
            se.SaveChanges();
        }

        public void UpdateBusiness(Business bd)
        {
            SAMSEntities se1 = new SAMSEntities();

            Business bdata = (from b in se1.Businesses
                              where b.BusinessID == bd.BusinessID
                              select b).FirstOrDefault();

            bdata.BusinessName = bd.BusinessName;
            bdata.Description = bd.Description;
            bdata.ManagerName = bd.ManagerName;
            bdata.Address1 = bd.Address1;
            bdata.Address2 = bd.Address2;
            bdata.Place = bd.Place;
            bdata.Phone1 = bd.Phone1;
            bdata.Phone2 = bd.Phone2;
            bdata.Email = bd.Email;
            bdata.State = bd.State;
            bdata.TAN = bd.TAN;
            bdata.TIN = bd.TIN;
            bdata.PAN = bd.PAN;
            bdata.STAX = bd.STAX;
            bdata.Other2 = bd.Other2;
            bdata.Other1 = bd.Other1;
            se1.SaveChanges();
            se1 = null;
        }

        #endregion

        #region Products

        public IQueryable<Tax> GetTaxes()
        {
            IQueryable<Tax> taxList = from t in se.Taxes
                                      orderby t.Priority
                                      select t;

            return taxList;
        }

        public IQueryable<Product> GetProducts()
        {

            IQueryable<Product> productList = from p in se.Products
                                              orderby p.ProductName
                                              select p;

            return productList;
        }




        public IQueryable<Product> GetProducts(int sectionID)
        {

            IQueryable<Product> productList = from p in se.Products
                                              where p.Section.SectionID == sectionID
                                              orderby p.ProductName
                                              select p;

            return productList;
        }


        public IQueryable<Product> GetProductsByGroup(int groupID)
        {
            var groupList = from g in se.ProductGroups
                            where g.ParentID == groupID || g.ProductGroupID == groupID
                            select g;

            IQueryable<Product> productList = from p in se.Products
                                              join g in groupList on p.ProductGroupID equals g.ProductGroupID
                                              orderby p.ProductName
                                              select p;



            return productList;
        }

        public IQueryable<PurchaseDetail> GetProductData(string barcode)
        {

            IQueryable<PurchaseDetail> pdData = from p in se.PurchaseDetails
                                                        .Include("Product")
                                                where p.BarCode == barcode
                                                orderby p.PurchaseDetailsID descending
                                                select p;

            return pdData;
        }

        public List<PurchaseDetail> GetProductDataNew(string barcode)
        {

            IQueryable<PurchaseDetail> pdData = from p in se.PurchaseDetails
                                                        .Include("Product")
                                                        where p.BarCode == barcode
                                                        orderby p.PurchaseDetailsID descending
                                                        select  p;

            return pdData.ToList();
        }


        public double? GetPurchasePrice(int productID, string pmodel, string psize, string idNumber = "")
        {
            double? purPrice = 0;
            if (idNumber != "")
            {
                try
                {
                    var pur = (from p in se.PurchaseDetails
                               where p.ProductID == productID && p.Size == psize && p.BarCode == idNumber
                               orderby p.PurchaseDetailsID descending
                               select p).FirstOrDefault();
                    if (pur != null)
                    {
                        if (pur.TaxAmount == null)
                            purPrice = pur.PurchasePrice;
                        else
                            purPrice = pur.PurchasePrice + (pur.TaxAmount / pur.Quantity);

                    }
                    else
                        purPrice = 0;
                    //purPrice = (from p in se.PurchaseDetails
                    //          where p.ProductID == productID && p.BatchNumber == pmodel && p.Size == psize && p.BarCode == idNumber
                    //          select p.PurchasePrice).Max();
                }
                catch
                {
                    purPrice = 0;
                }
            }
            else
            {
                try
                {
                    var pur = (from p in se.PurchaseDetails
                               where p.ProductID == productID && p.Size == psize
                               orderby p.PurchaseDetailsID descending
                               select p).FirstOrDefault();
                    if (pur != null)
                    {
                        if (pur.TaxAmount == null)
                            purPrice = pur.PurchasePrice;
                        else
                            purPrice = pur.PurchasePrice + (pur.TaxAmount / pur.Quantity);

                    }
                    else
                        purPrice = 0;
                }
                catch (Exception ex)
                {
                    purPrice = 0;
                }
            }

            return purPrice;
        }


        public Product GetProduct(int id)
        {

            Product item = (from p in se.Products
                            .Include("ProductGroup")
                            .Include("Measurement")
                            .Include("Section")
                            where p.ProductID == id
                            select p).FirstOrDefault();


            return item;
        }

        public Product GetProduct(int sectionID, string productName)
        {

            Product item = (from p in se.Products
                            where p.SectionID == sectionID && p.ProductName == productName
                            select p).FirstOrDefault();


            return item;
        }


        public IQueryable<PurchaseDetail> GetProductDetails(int ProductID)
        {
            IQueryable<PurchaseDetail> itemList = from p in se.PurchaseDetails
                                                  where p.ProductID == ProductID
                                                  select p;

            return itemList;
        }

        public IQueryable GetRecentProducts()
        {

            IQueryable productList = from p in se.Products
                                     orderby p.ProductID descending
                                     select new
                                     {
                                         ProductID = p.ProductID,
                                         ProductName = p.ProductName,
                                         SectionName = p.Section.SectionName,
                                         GroupName = p.ProductGroup.GroupName,
                                         Units = p.Measurement.MeasurementName,
                                         ProductCode = p.ProductCode,
                                         Active = p.Status,
                                         Description = p.Description,
                                         Accessorices = p.Accessories
                                     };


            return productList;
        }

        public IQueryable GetRecentProducts(int sectionID)
        {
            se.Refresh(System.Data.Objects.RefreshMode.StoreWins, se.Products);
            IQueryable productList = from p in se.Products
                                     where p.SectionID == sectionID
                                     orderby p.ProductName
                                     select new
                                     {
                                         ProductID = p.ProductID,
                                         ProductName = p.ProductName,
                                         SectionName = p.Section.SectionName,
                                         GroupName = p.ProductGroup.GroupName,
                                         Units = p.Measurement.MeasurementName,
                                         ProductCode = p.ProductCode,
                                         Active = p.Status,
                                         IGST = p.IGST,
                                         CGST = p.CGST,
                                         SGST = p.SGST,
                                         HSN = p.HSN,
                                         Description = p.Description,
                                         Accessorices = p.Accessories
                                     };


            return productList;
        }

        public IQueryable<ProductGroup> GetProductGroups(int sectionID)
        {
            IQueryable<ProductGroup> pgList = from p in se.ProductGroups
                                              where p.SectionID == sectionID
                                              select p;
            return pgList;
        }

        public ProductGroup SaveProductGroup(ProductGroup pg)
        {
            SAMSEntities se = new SAMSEntities();
            se.AddToProductGroups(pg);
            se.SaveChanges();
            return pg;
        }

        public ProductGroup UpdateProductGroup(ProductGroup pg)
        {
            SAMSEntities se = new SAMSEntities();
            ProductGroup pgItem = (from p in se.ProductGroups
                                   where p.ProductGroupID == pg.ProductGroupID
                                   select p).FirstOrDefault();

            pgItem.GroupName = pg.GroupName;

            se.SaveChanges();
            return pgItem;
        }


        public Product SaveProuct(Product item)
        {
            SAMSEntities se = new SAMSEntities();

            ProductGroup pg = (from p in se.ProductGroups
                               where p.ProductGroupID == item.ProductGroup.ProductGroupID
                               select p).FirstOrDefault();
            Section sc = (from s in se.Sections
                          where s.SectionID == item.Section.SectionID
                          select s).FirstOrDefault();



            Product item1 = new Product();
            item1.ProductName = item.ProductName;
            item1.Description = item.Description;
            item1.ProductCode = item.ProductCode;
            item1.ProductGroup = pg;
            item1.Section = sc;
            item1.Status = item.Status;
            item1.ProductTax = item.ProductTax;
            item1.HSN = item.HSN;
            item1.IGST = item.IGST;
            item1.CGST = item.CGST;
            item1.SGST = item.SGST;
            se.AddObject("Products", item1);
            se.SaveChanges();
            se = null;
            return item1;
        }

        public Product UpdateProduct(Product item)
        {

            SAMSEntities se = new SAMSEntities();
            //EntityKey key = new EntityKey("SAMSEntities.Products", "ProductID", item.ProductID );

            //Product item1 = (Product)se.GetObjectByKey(key);

            Product item1 = (from a in se.Products
                             where a.ProductID == item.ProductID
                             select a).FirstOrDefault();
            ProductGroup pg = (from p in se.ProductGroups
                               where p.ProductGroupID == item.ProductGroup.ProductGroupID
                               select p).FirstOrDefault();
            Section sc = (from s in se.Sections
                          where s.SectionID == item.Section.SectionID
                          select s).FirstOrDefault();



            item1.ProductName = item.ProductName;
            item1.Description = item.Description;
            item1.ProductCode = item.ProductCode;
            item1.ProductGroup = pg;
            item1.Section = sc;
            item1.Status = item.Status;
            item1.ProductTax = item.ProductTax;
            item1.HSN = item.HSN;
            item1.IGST = item.IGST;
            item1.CGST = item.CGST;
            item1.SGST = item.SGST;

            se.SaveChanges();
            se = null;
            return item1;
        }



        public IQueryable<Measurement> GetMeasurements()
        {

            IQueryable<Measurement> itemList = (from m in se.Measurements
                                                select m);

            return itemList;
        }

        public Measurement GetMeasurement(int id)
        {

            Measurement item = (from m in se.Measurements
                                where m.MeasurementID == id
                                select m).FirstOrDefault();

            return item;
        }

        public ProductGroup GetProductGroup(int id)
        {

            ProductGroup item = (from m in se.ProductGroups
                                 where m.ProductGroupID == id
                                 select m).FirstOrDefault();

            return item;
        }

        public IQueryable<Section> GetAllSections()
        {

            IQueryable<Section> sectionList = from s in se.Sections
                                              select s;

            return sectionList;
        }

        public IQueryable<Section> GetSections(int businessID)
        {

            IQueryable<Section> sectionList = from s in se.Sections
                                              join b in se.BusinessSections on
                                              s.SectionID equals b.Section.SectionID
                                              select s;

            return sectionList;
        }


        public Section GetSection(int id)
        {
            Section item = (from s in se.Sections
                            where s.SectionID == id
                            select s).FirstOrDefault();

            return item;

        }

        #endregion
        #region Sales
        public void DeleteSale(Sale saleData)
        {

            using (SAMSEntities se1 = new SAMSEntities())
            {
                //Delete ledger journals
                string etype = "Sale";


                IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                   where l.ReferenceID == saleData.SalesID && l.EntryType == etype
                                                   select l;
                foreach (LedgerJournal l in ljList)
                {
                    se1.DeleteObject(l);
                }
                se1.SaveChanges();


                //Delete Sale Details

                if (!App.DeleteRetain)
                {
                    IQueryable<SaleDetail> saledet = from s in se1.SaleDetails
                                                     where s.SaleID == saleData.SalesID
                                                     select s;

                    foreach (SaleDetail sd in saledet)
                    {
                        se1.DeleteObject(sd);
                    }
                    se1.SaveChanges();

                    //Delete Sale

                    Sale pur = (from p in se1.Sales
                                where p.SalesID == saleData.SalesID
                                select p).FirstOrDefault();

                    se1.DeleteObject(pur);
                    se1.SaveChanges();


                }
                else
                {
                    Sale pur = (from p in se1.Sales
                                where p.SalesID == saleData.SalesID
                                select p).FirstOrDefault();

                    pur.BillNumberPrefix = "D-" + pur.BillNumberPrefix;
                    se1.SaveChanges();

                }

            }


        }


        public void DeleteReturnSale(ReturnSale saleData)
        {

            using (SAMSEntities se1 = new SAMSEntities())
            {
                //Delete ledger journals
                string etype = "Sale Return";


                IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                   where l.ReferenceID == saleData.SalesID && l.EntryType == etype
                                                   select l;
                foreach (LedgerJournal l in ljList)
                {
                    se1.DeleteObject(l);
                }
                se1.SaveChanges();


                //Delete Return Sale Details

                IQueryable<ReturnSaleDetail> saledet = from s in se1.ReturnSaleDetails
                                                       where s.SaleID == saleData.SalesID
                                                       select s;

                foreach (ReturnSaleDetail sd in saledet)
                {
                    se1.DeleteObject(sd);
                }
                se1.SaveChanges();

                //Delete return Sale

                ReturnSale pur = (from p in se1.ReturnSales
                                  where p.SalesID == saleData.SalesID
                                  select p).FirstOrDefault();

                se1.DeleteObject(pur);
                se1.SaveChanges();
            }
        }

        public int GetNextBillNumber(string prefix, int businessID)
        {
            var billNumber = 0;
            try
            {
                billNumber = (from s in se.Sales
                              where s.BusinessID == businessID && s.BillNumberPrefix == prefix
                              select s.BillNumber).Max();


                billNumber = billNumber + 1;
            }
            catch
            {
                billNumber = 1;
            }

            billNumber = (billNumber == null ? 1 : billNumber);

            return billNumber;
        }

        public void ResetBillNumbers(string prefix, int businessId, int startBillNumber = 1)
        {

            try
            {
                var listSales = (from s in se.Sales
                                 where s.BusinessID == businessId && s.BillNumberPrefix == prefix && s.BillNumber >=startBillNumber
                                 orderby s.BillNumber
                                 select s).ToList();

                int currentNumber = startBillNumber;
                foreach (var item in listSales)
                {
                    if (currentNumber == item.BillNumber)
                    {
                        currentNumber++;
                    }
                    else
                    {
                        if (currentNumber < item.BillNumber)
                        {
                            UpdateBillNumber(item, currentNumber);
                            currentNumber++;
                        }
                    }
                }
            }
            catch
            {
            }
        }


        public void UpdateBillNumber(Sale sale, int billNumber)
        {
            var saleData = GetSale(sale.SalesID);
            if(saleData.BillType==1)
            {
                saleData.CustomerName.Replace(sale.BillNumber.ToString(), billNumber.ToString());
            }
            saleData.BillNumber = billNumber;
            UpdateSale(saleData);
        }

        public bool ValidateDuplicateVoucherEntry(Voucher Vdata)
        {
            var voucher = (from v in se.Vouchers
                           where
                               v.VoucherType == Vdata.VoucherType && v.FromLedger == Vdata.FromLedger && v.ToLedger == Vdata.ToLedger
                               && v.VoucherDate == Vdata.VoucherDate && v.ManualVoucherNo == Vdata.ManualVoucherNo && v.Amount == Vdata.Amount
                               && v.BusinessID == Vdata.BusinessID
                           select v).FirstOrDefault();

            if (voucher != null)
                return true;
            else
                return false;
        }


        public void DeleteVoucher(Voucher vData)
        {
            SAMSEntities se1 = new SAMSEntities();

            Voucher vItem = (from v in se1.Vouchers
                             where v.VoucherID == vData.VoucherID
                             select v).FirstOrDefault();

            if (vItem != null)
            {

                if (vData.VoucherID > 0)
                {
                    string etype = "";
                    if (vData.VoucherType == 1)
                    {
                        etype = "PMT";
                    }
                    else if (vData.VoucherType == 2)
                    {
                        etype = "RCP";
                    }

                    IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                       where l.ReferenceID == vData.VoucherID && l.EntryType == etype
                                                       select l;
                    foreach (LedgerJournal l in ljList)
                    {
                        se1.DeleteObject(l);
                    }

                }

                se1.DeleteObject(vItem);

                se1.SaveChanges();
            }

        }
        public IQueryable<Voucher> GetVouchersList(int voucherType, int businessID, int ledgerID)
        {
            IQueryable<Voucher> voucherList = from v in se.Vouchers
                                              .Include("Ledger")
                                              .Include("Ledger1")
                                              where v.VoucherType == voucherType && v.BusinessID == businessID && v.FromLedger == ledgerID
                                              orderby v.VoucherID descending
                                              select v;

            return voucherList;
        }

        public DateTime? GetCustomerLedgerStartDate(int ledgerID)
        {
            DateTime? fdate = null;
            try
            {
                fdate = (from a in se.LedgerJournals
                         where a.LedgerID == ledgerID
                         select a.TransactionDate).Min();

            }
            catch
            {
                fdate = null;
            }
            return fdate;
        }


        public DateTime? GetCustomerLedgerStartDate()
        {
            DateTime? fdate = (from a in se.LedgerJournals
                               select a.TransactionDate).Min();
            return fdate;
        }

        public double? GetStockAvailability(int productID, string pmodel, string psize)
        {
            double? purQty = 0;
            try
            {
                purQty = (from p in se.PurchaseDetails
                          where p.ProductID == productID && p.BatchNumber == pmodel && p.Size == psize
                          select p.Quantity).Sum();
            }
            catch
            {
                purQty = 0;
            }

            double? saleQty = 0;
            try
            {
                saleQty = (from s in se.SaleDetails
                           where s.ProductID == productID && s.BatchNumber == pmodel && s.Size == psize
                           select s.Quantity).Sum();
            }
            catch {
                saleQty = 0;
            }

            double? retQty = 0;
            try
            {
                retQty = (from s in se.ReturnSaleDetails
                          where s.ProductID == productID && s.BatchNumber == pmodel && s.Size == psize
                          select s.Quantity).Sum();
            }
            catch
            {
                retQty = 0;
            }

            purQty = (purQty == null ? 0 : purQty);

            saleQty = (saleQty == null ? 0 : saleQty);

            retQty = (retQty == null ? 0 : retQty);

            return purQty + retQty - saleQty;
        }

        public IQueryable<PurchseDetailsView> GetStockPurcahseDetails(int productID)
        {
            var purDetails = (from p in se.PurchaseDetails
                              join pu in se.Purchases on p.PurchaseID equals pu.PurchaseID
                              where p.ProductID == productID
                              select new PurchseDetailsView
                              {
                                  ProductID = p.ProductID,
                                  ProductName = p.Product.ProductName,
                                  TransactionDate = pu.TransactionDate,
                                  //BatchNumber = p.BatchNumber ,
                                  BatchNumber = (p.BatchNumber == null ? "NA" : p.BatchNumber),
                                  Size = p.Size,
                                  Quantity = p.Quantity,
                                  PurchasePrice = p.PurchasePrice,
                                  SalePrice = p.SalePrice,
                                  MfgDate = p.MfgDate,
                                  ExpDate = p.ExpDate,
                                  MRP = (p.MRP == null ? 0 : p.MRP)
                              }
                              );

            return purDetails;

        }

        public IQueryable<SaleDetailsView> GetStockSaleDetails(int productID)
        {
            var saleDetails = (from p in se.SaleDetails
                               join su in se.Sales on p.SaleID equals su.SalesID
                               where p.ProductID == productID
                               select new SaleDetailsView
                               {
                                   ProductID = p.ProductID,
                                   //ProductName = p.Product.ProductName,
                                   ProductName = (p.ProductName == null ? p.Product.ProductName : p.ProductName),
                                   TransactionDate = su.TransactionDate,
                                   //BatchNumber = p.BatchNumber ,
                                   BatchNumber = (p.BatchNumber == null ? "NA" : p.BatchNumber),
                                   Size = p.Size,
                                   Quantity = p.Quantity,
                                   SalePrice = p.SalePrice,
                                   MfgDate = p.MfgDate,
                                   ExpDate = p.ExpDate,
                                   MRP = (p.MRP == null ? 0 : p.MRP)
                               });

            return saleDetails;

        }

        public IQueryable<ReturnSaleDetailsView> GetReturnStockSaleDetails(int productID)
        {
            var saleDetails = (from p in se.ReturnSaleDetails
                               join su in se.ReturnSales on p.SaleID equals su.SalesID
                               where p.ProductID == productID
                               select new ReturnSaleDetailsView
                               {
                                   ProductID = p.ProductID,
                                   //ProductName = p.Product.ProductName,
                                   ProductName = (p.ProductName == null ? p.Product.ProductName : p.ProductName),
                                   TransactionDate = su.TransactionDate,
                                   //BatchNumber = p.BatchNumber ,
                                   BatchNumber = (p.BatchNumber == null ? "NA" : p.BatchNumber),
                                   Size = p.Size,
                                   Quantity = p.Quantity,
                                   SalePrice = p.SalePrice,
                                   MfgDate = p.MfgDate,
                                   ExpDate = p.ExpDate,
                                   MRP = (p.MRP == null ? 0 : p.MRP)
                               });

            return saleDetails;

        }

        public Sale GetSale(int saleID)
        {
            Sale saleData = (from s in se.Sales
                             .Include("SaleDetails")
                             where s.SalesID == saleID
                             select s).FirstOrDefault();

            return saleData;
        }

        public ReturnSale GetReturnSale(int saleID)
        {
            ReturnSale saleData = (from s in se.ReturnSales
                             .Include("ReturnSaleDetails")
                                   where s.SalesID == saleID
                                   select s).FirstOrDefault();

            return saleData;
        }


        public void SaveSale(Sale saleData)
        {
            se.AddToSales(saleData);
            se.SaveChanges();
            if (saleData.SalesID > 0)
            {
                foreach (LedgerJournal lj in GetSaleLedgerJournals(saleData))
                {
                    se.AddToLedgerJournals(lj);
                }
                se.SaveChanges();
            }
            //return purchaseData;
        }

        private List<LedgerJournal> GetSaleLedgerJournals(Sale saleData)
        {
            List<LedgerJournal> ljList = new List<LedgerJournal>();

            if (saleData.SalesID > 0)
            {
                LedgerJournal lj1 = new LedgerJournal();
                lj1.ReferenceID = saleData.SalesID;
                lj1.BusinessID = Convert.ToInt32(saleData.BusinessID);
                lj1.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                if (saleData.BillType == 2)
                {
                    lj1.LedgerID = Convert.ToInt32(saleData.CustomerID);
                }
                else if (saleData.BillType == 3)
                {
                    lj1.LedgerID = App.SwipeLedger;
                }
                else if (saleData.BillType == 4)
                {
                    lj1.LedgerID = App.PAYTM;
                }
                else if (saleData.BillType == 5)
                {
                    lj1.LedgerID = App.GOOGLEPAY;
                }
                else if (saleData.BillType == 6)
                {
                    lj1.LedgerID = App.PHONEPE;
                }
                else
                {
                    lj1.LedgerID = App.CashLedger;
                }

                lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj1.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj1.EntryType = "Sale";
                lj1.DrAmount = Convert.ToDouble(saleData.NetAmount);  // Convert.ToDouble(saleData.BillAmount-saleData.DiscountAmount);

                LedgerJournal lj2 = new LedgerJournal();
                lj2.ReferenceID = saleData.SalesID;
                lj2.BusinessID = Convert.ToInt32(saleData.BusinessID);
                lj2.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                lj2.LedgerID = Convert.ToInt32(App.SaleLedger);
                lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj2.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj2.EntryType = "Sale";
                lj2.CrAmount = Convert.ToDouble(saleData.NetAmount - saleData.TaxAmount + saleData.OtherCharges1 + saleData.DiscountAmount);

                LedgerJournal lj3 = new LedgerJournal();
                if (saleData.TaxAmount > 0)
                {
                    lj3.ReferenceID = saleData.SalesID;
                    lj3.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj3.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    lj3.LedgerID = Convert.ToInt32(App.TaxLedger);
                    lj3.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj3.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj3.EntryType = "Sale";
                    lj3.CrAmount = Convert.ToDouble(saleData.TaxAmount);
                }

                //Discounts
                //  LedgerJournal lj4 = new LedgerJournal();
                LedgerJournal lj5 = new LedgerJournal();
                if (saleData.DiscountAmount + saleData.OtherCharges1 > 0)
                {

                    //lj4.ReferenceID = saleData.SalesID;
                    //lj4.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    //lj4.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    //if (saleData.BillType == 2)
                    //{
                    //    lj4.LedgerID = Convert.ToInt32(saleData.CustomerID);
                    //}
                    //else
                    //{
                    //    lj4.LedgerID = App.CashLedger;
                    //}
                    //lj4.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    //lj4.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    //lj4.EntryType = "Sale";
                    //lj4.CrAmount = Convert.ToDouble(saleData.DiscountAmount);


                    lj5.ReferenceID = saleData.SalesID;
                    lj5.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj5.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    lj5.LedgerID = App.DiscountLedger;
                    lj5.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj5.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj5.EntryType = "Sale";
                    lj5.DrAmount = Convert.ToDouble(saleData.DiscountAmount + saleData.OtherCharges1);
                }

                ljList.Add(lj1);
                ljList.Add(lj2);
                if (saleData.TaxAmount > 0)
                {
                    ljList.Add(lj3);
                }

                if ((saleData.DiscountAmount + saleData.OtherCharges1) > 0)
                {
                    //   se.AddToLedgerJournals(lj4);
                    ljList.Add(lj5);
                }

            }


            return ljList;
        }


        public void UpdateSale(Sale saleData)
        {

            using (SAMSEntities se1 = new SAMSEntities())
            {

                Sale pur = (from p in se1.Sales
                                .Include("SaleDetails")
                            where p.SalesID == saleData.SalesID
                            select p).FirstOrDefault();


                pur.BusinessID = App.BusinessID;
                pur.SectionID = saleData.SectionID;
                pur.CustomerID = saleData.CustomerID;
                pur.TransactionDate = saleData.TransactionDate;
                pur.CustomerName = saleData.CustomerName;
                pur.Address = saleData.Address;
                pur.Place = saleData.Place;
                pur.Phone = saleData.Phone;


                pur.BillType = saleData.BillType;
                pur.BillNumberPrefix = saleData.BillNumberPrefix;
                pur.BillNumber = saleData.BillNumber;
                pur.ManualBillNumber = saleData.ManualBillNumber;
                pur.SaleCategory = saleData.SaleCategory;

                try
                {
                    pur.Discount = saleData.Discount;
                }
                catch
                {
                    pur.Discount = 0;
                }

                try
                {
                    pur.CGSTValue = saleData.CGSTValue;
                    pur.SGSTValue = saleData.SGSTValue;
                    pur.TaxAmount = saleData.TaxAmount;
                }
                catch
                {
                    pur.TaxAmount = 0;
                }

                try
                {
                    pur.DiscountAmount = saleData.DiscountAmount;
                }
                catch
                {
                    pur.DiscountAmount = 0;
                }

                pur.BillAmount = saleData.BillAmount;
                pur.NetAmount = saleData.NetAmount;
                pur.OtherCharges1 = saleData.OtherCharges1;
                se1.SaveChanges();

                //var pdList = new EntityCollection<PurchaseDetail>();

                var pdlist = (from p in pur.SaleDetails
                              select p).ToList();

                foreach (SaleDetail p in pdlist)
                {

                    var attachedChild = (from c in saleData.SaleDetails
                                         where c.SaleDetailsID == p.SaleDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild == null)
                    {
                        se1.DeleteObject(p);
                        se1.SaveChanges();
                    }
                }

                foreach (SaleDetail p in saleData.SaleDetails)
                {
                    var attachedChild = (from c in se1.SaleDetails
                                         where c.SaleDetailsID == p.SaleDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild != null)
                    {
                        // Existing child - apply new values
                        //attachedChild.ProductID = p.ProductID;
                        //attachedChild.BatchNumber = p.BatchNumber;                        
                        //attachedChild.Quantity = p.Quantity;
                        //attachedChild.SalePrice = p.SalePrice;
                        //attachedChild.Size = p.Size;
                        //attachedChild.Tax = p.Tax;
                        //attachedChild.TaxAmount = p.TaxAmount;
                        //attachedChild.SaleDetailsID = p.SaleDetailsID;                        
                        attachedChild.ProductID = p.ProductID;
                        attachedChild.BatchNumber = p.BatchNumber;
                        attachedChild.Quantity = p.Quantity;
                        attachedChild.SalePrice = p.SalePrice;
                        attachedChild.Size = p.Size;
                        attachedChild.Tax = p.Tax;
                        attachedChild.TaxAmount = p.TaxAmount;
                        attachedChild.CGST = p.CGST;
                        attachedChild.CGSTValue = p.CGSTValue;
                        attachedChild.SGST = p.SGST;
                        attachedChild.SGSTValue = p.SGSTValue;
                        attachedChild.Amount = p.Amount;
                        attachedChild.NetAmount = p.NetAmount;
                        attachedChild.SerialNumber = p.SerialNumber;
                        attachedChild.Discount = p.Discount;
                        attachedChild.DiscountAmount = p.DiscountAmount;
                        attachedChild.MRP = p.MRP;
                        attachedChild.IDNumber = p.IDNumber;
                        attachedChild.PurchasePrice = p.PurchasePrice;

                        se1.SaveChanges();

                    }
                    else
                    {
                        // New child
                        // Don't insert original object. It will attach whole detached graph
                        SaleDetail pitem = new SaleDetail();
                        pitem.SaleID = pur.SalesID;
                        pitem.ProductID = p.ProductID;
                        pitem.BatchNumber = p.BatchNumber;
                        pitem.Quantity = p.Quantity;
                        pitem.SalePrice = p.SalePrice;
                        pitem.Size = p.Size;
                        pitem.Tax = p.Tax;
                        pitem.TaxAmount = p.TaxAmount;
                        pitem.CGST = p.CGST;
                        pitem.CGSTValue = p.CGSTValue;
                        pitem.SGST = p.SGST;
                        pitem.SGSTValue = p.SGSTValue;
                        pitem.Amount = p.Amount;
                        pitem.NetAmount = p.NetAmount;
                        pitem.SerialNumber = p.SerialNumber;
                        pitem.Discount = p.Discount;
                        pitem.DiscountAmount = p.DiscountAmount;
                        pitem.MRP = p.MRP;
                        pitem.IDNumber = p.IDNumber;
                        pitem.PurchasePrice = p.PurchasePrice;
                        se1.AddToSaleDetails(pitem);
                        se1.SaveChanges();
                    }

                }

                string etype = "Sale";


                IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                   where l.ReferenceID == saleData.SalesID && l.EntryType == etype
                                                   select l;
                foreach (LedgerJournal l in ljList)
                {
                    se1.DeleteObject(l);
                }
                se1.SaveChanges();

                if (saleData.SalesID > 0)
                {
                    foreach (LedgerJournal lj in GetSaleLedgerJournals(saleData))
                    {
                        se1.AddToLedgerJournals(lj);
                    }
                    se1.SaveChanges();

                }
            }

            ////pur.PurchaseDetails.Clear();
            ////pur.PurchaseDetails.Concat(purchaseData.PurchaseDetails);
            //se1.Refresh(System.Data.Objects.RefreshMode.ClientWins ,"PurchaseDetails");
            //se1.Refresh(System.Data.Objects.RefreshMode.ClientWins, "Purchase");
            //se1 = null;
            ///return purchaseData;
        }
    
        public void SaveReturnSale(ReturnSale saleData)
        {
            se.AddToReturnSales(saleData);
            se.SaveChanges();
            if (saleData.SalesID > 0)
            {
                LedgerJournal lj1 = new LedgerJournal();
                lj1.ReferenceID = saleData.SalesID;
                lj1.BusinessID = Convert.ToInt32(saleData.BusinessID);
                lj1.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                if (saleData.BillType == 2)
                {
                    lj1.LedgerID = Convert.ToInt32(saleData.CustomerID);
                }
                else if (saleData.BillType == 3)
                {
                    lj1.LedgerID = App.SwipeLedger;
                }
                else if (saleData.BillType == 4)
                {
                    lj1.LedgerID = App.PAYTM;
                }
                else if (saleData.BillType == 5)
                {
                    lj1.LedgerID = App.GOOGLEPAY;
                }
                else if (saleData.BillType == 6)
                {
                    lj1.LedgerID = App.PHONEPE;
                }
                else
                {
                    lj1.LedgerID = App.CashLedger;
                }

                lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj1.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj1.EntryType = "Sale Return";
                lj1.CrAmount = Convert.ToDouble(saleData.NetAmount);  // Convert.ToDouble(saleData.BillAmount-saleData.DiscountAmount);

                LedgerJournal lj2 = new LedgerJournal();
                lj2.ReferenceID = saleData.SalesID;
                lj2.BusinessID = Convert.ToInt32(saleData.BusinessID);
                lj2.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                lj2.LedgerID = Convert.ToInt32(App.SaleLedger);
                lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj2.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                lj2.EntryType = "Sale Return";
                lj2.DrAmount = Convert.ToDouble(saleData.NetAmount - saleData.TaxAmount + saleData.OtherCharges1 + saleData.DiscountAmount);

                LedgerJournal lj3 = new LedgerJournal();
                if (saleData.TaxAmount > 0)
                {
                    lj3.ReferenceID = saleData.SalesID;
                    lj3.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj3.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    lj3.LedgerID = Convert.ToInt32(App.TaxLedger);
                    lj3.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj3.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj3.EntryType = "Sale Return";
                    lj3.DrAmount = Convert.ToDouble(saleData.TaxAmount);
                }

                //Discounts
                //  LedgerJournal lj4 = new LedgerJournal();
                LedgerJournal lj5 = new LedgerJournal();
                if (saleData.DiscountAmount + saleData.OtherCharges1 > 0)
                {

                    //lj4.ReferenceID = saleData.SalesID;
                    //lj4.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    //lj4.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    //if (saleData.BillType == 2)
                    //{
                    //    lj4.LedgerID = Convert.ToInt32(saleData.CustomerID);
                    //}
                    //else
                    //{
                    //    lj4.LedgerID = App.CashLedger;
                    //}
                    //lj4.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    //lj4.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    //lj4.EntryType = "Sale";
                    //lj4.CrAmount = Convert.ToDouble(saleData.DiscountAmount);


                    lj5.ReferenceID = saleData.SalesID;
                    lj5.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj5.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    lj5.LedgerID = App.DiscountLedger;
                    lj5.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj5.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj5.EntryType = "Sale Return";
                    lj5.CrAmount = Convert.ToDouble(saleData.DiscountAmount + saleData.OtherCharges1);
                }

                se.AddToLedgerJournals(lj1);
                se.AddToLedgerJournals(lj2);
                if (saleData.TaxAmount > 0)
                {
                    se.AddToLedgerJournals(lj3);
                }

                if ((saleData.DiscountAmount + saleData.OtherCharges1) > 0)
                {
                    //   se.AddToLedgerJournals(lj4);
                    se.AddToLedgerJournals(lj5);
                }
                se.SaveChanges();

            }

            //return purchaseData;
        }


        public void UpdateReturnSale(ReturnSale saleData)
        {

            using (SAMSEntities se1 = new SAMSEntities())
            {

                ReturnSale pur = (from p in se1.ReturnSales
                                .Include("ReturnSaleDetails")
                            where p.SalesID == saleData.SalesID
                            select p).FirstOrDefault();


                pur.BusinessID = App.BusinessID;
                pur.SectionID = saleData.SectionID;
                pur.CustomerID = saleData.CustomerID;
                pur.TransactionDate = saleData.TransactionDate;
                pur.CustomerName = saleData.CustomerName;
                pur.Address = saleData.Address;
                pur.Place = saleData.Place;
                pur.Phone = saleData.Phone;


                pur.BillType = saleData.BillType;
                pur.BillNumberPrefix = saleData.BillNumberPrefix;
                pur.BillNumber = saleData.BillNumber;
                pur.ManualBillNumber = saleData.ManualBillNumber;

                try
                {
                    pur.Discount = saleData.Discount;
                }
                catch
                {
                    pur.Discount = 0;
                }

                try
                {
                    pur.CGSTValue = saleData.CGSTValue;
                    pur.SGSTValue = saleData.SGSTValue;
                    pur.TaxAmount = saleData.TaxAmount;
                }
                catch
                {
                    pur.TaxAmount = 0;
                }

                try
                {
                    pur.DiscountAmount = saleData.DiscountAmount;
                }
                catch
                {
                    pur.DiscountAmount = 0;
                }

                pur.BillAmount = saleData.BillAmount;
                pur.NetAmount = saleData.NetAmount;
                pur.OtherCharges1 = saleData.OtherCharges1;
                se1.SaveChanges();

                //var pdList = new EntityCollection<PurchaseDetail>();

                var pdlist = (from p in pur.ReturnSaleDetails
                              select p).ToList();

                foreach (ReturnSaleDetail p in pdlist)
                {

                    var attachedChild = (from c in saleData.ReturnSaleDetails
                                         where c.SaleDetailsID == p.SaleDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild == null)
                    {
                        se1.DeleteObject(p);
                        se1.SaveChanges();
                    }
                }

                foreach (ReturnSaleDetail p in saleData.ReturnSaleDetails)
                {
                    var attachedChild = (from c in se1.ReturnSaleDetails
                                         where c.SaleDetailsID == p.SaleDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild != null)
                    {
                        // Existing child - apply new values
                        //attachedChild.ProductID = p.ProductID;
                        //attachedChild.BatchNumber = p.BatchNumber;                        
                        //attachedChild.Quantity = p.Quantity;
                        //attachedChild.SalePrice = p.SalePrice;
                        //attachedChild.Size = p.Size;
                        //attachedChild.Tax = p.Tax;
                        //attachedChild.TaxAmount = p.TaxAmount;
                        //attachedChild.SaleDetailsID = p.SaleDetailsID;                        
                        attachedChild.ProductID = p.ProductID;
                        attachedChild.BatchNumber = p.BatchNumber;
                        attachedChild.Quantity = p.Quantity;
                        attachedChild.SalePrice = p.SalePrice;
                        attachedChild.Size = p.Size;
                        attachedChild.Tax = p.Tax;
                        attachedChild.TaxAmount = p.TaxAmount;
                        attachedChild.CGST = p.CGST;
                        attachedChild.CGSTValue = p.CGSTValue;
                        attachedChild.SGST = p.SGST;
                        attachedChild.SGSTValue = p.SGSTValue;
                        attachedChild.Amount = p.Amount;
                        attachedChild.NetAmount = p.NetAmount;
                        attachedChild.SerialNumber = p.SerialNumber;
                        attachedChild.Discount = p.Discount;
                        attachedChild.DiscountAmount = p.DiscountAmount;
                        attachedChild.MRP = p.MRP;
                        //attachedChild.BarCode = p.BarCode;
                        se1.SaveChanges();

                    }
                    else
                    {
                        // New child
                        // Don't insert original object. It will attach whole detached graph
                        ReturnSaleDetail pitem = new ReturnSaleDetail();
                        pitem.SaleID = pur.SalesID;
                        pitem.ProductID = p.ProductID;
                        pitem.BatchNumber = p.BatchNumber;
                        pitem.Quantity = p.Quantity;
                        pitem.SalePrice = p.SalePrice;
                        pitem.Size = p.Size;
                        pitem.Tax = p.Tax;
                        pitem.TaxAmount = p.TaxAmount;
                        pitem.CGST = p.CGST;
                        pitem.CGSTValue = p.CGSTValue;
                        pitem.SGST = p.SGST;
                        pitem.SGSTValue = p.SGSTValue;
                        pitem.Amount = p.Amount;
                        pitem.NetAmount = p.NetAmount;
                        pitem.SerialNumber = p.SerialNumber;
                        pitem.Discount = p.Discount;
                        pitem.DiscountAmount = p.DiscountAmount;
                        pitem.MRP = p.MRP;

                        se1.AddToReturnSaleDetails(pitem);
                        se1.SaveChanges();
                    }

                }

                string etype = "Sale Return";


                IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                   where l.ReferenceID == saleData.SalesID && l.EntryType == etype
                                                   select l;
                foreach (LedgerJournal l in ljList)
                {
                    se1.DeleteObject(l);
                }
                se1.SaveChanges();

                if (saleData.SalesID > 0)
                {
                    LedgerJournal lj1 = new LedgerJournal();
                    lj1.ReferenceID = saleData.SalesID;
                    lj1.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj1.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    if (saleData.BillType == 2)
                    {
                        lj1.LedgerID = Convert.ToInt32(saleData.CustomerID);
                    }
                    else if (saleData.BillType == 3)
                    {
                        lj1.LedgerID = App.SwipeLedger;
                    }
                    else if (saleData.BillType == 4)
                    {
                        lj1.LedgerID = App.PAYTM;
                    }
                    else if (saleData.BillType == 5)
                    {
                        lj1.LedgerID = App.GOOGLEPAY;
                    }
                    else if (saleData.BillType == 6)
                    {
                        lj1.LedgerID = App.PHONEPE;
                    }
                    else
                    {
                        lj1.LedgerID = App.CashLedger;
                    }

                    lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj1.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj1.EntryType = "Sale Return";
                    lj1.CrAmount = Convert.ToDouble(saleData.NetAmount);  // Convert.ToDouble(saleData.BillAmount-saleData.DiscountAmount);

                    LedgerJournal lj2 = new LedgerJournal();
                    lj2.ReferenceID = saleData.SalesID;
                    lj2.BusinessID = Convert.ToInt32(saleData.BusinessID);
                    lj2.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                    lj2.LedgerID = Convert.ToInt32(App.SaleLedger);
                    lj1.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj2.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                    lj2.EntryType = "Sale Return";
                    lj2.DrAmount = Convert.ToDouble(saleData.NetAmount - saleData.TaxAmount + saleData.DiscountAmount + saleData.OtherCharges1);

                    LedgerJournal lj3 = new LedgerJournal();
                    if (saleData.TaxAmount > 0)
                    {
                        lj3.ReferenceID = saleData.SalesID;
                        lj3.BusinessID = Convert.ToInt32(saleData.BusinessID);
                        lj3.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                        lj3.LedgerID = Convert.ToInt32(App.TaxLedger);
                        lj3.Narration = "Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        lj3.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        lj3.EntryType = "Sale Return";
                        lj3.DrAmount = Convert.ToDouble(saleData.TaxAmount);
                    }

                    //Discounts
                    //   LedgerJournal lj4 = new LedgerJournal();
                    LedgerJournal lj5 = new LedgerJournal();
                    if ((saleData.DiscountAmount + saleData.OtherCharges1) > 0)
                    {

                        //lj4.ReferenceID = saleData.SalesID;
                        //lj4.BusinessID = Convert.ToInt32(saleData.BusinessID);
                        //lj4.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                        //if (saleData.BillType == 2)
                        //{
                        //    lj4.LedgerID = Convert.ToInt32(saleData.CustomerID);
                        //}
                        //else
                        //{
                        //    lj4.LedgerID = App.CashLedger;
                        //}
                        //lj4.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        //lj4.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        //lj4.EntryType = "Sale";
                        //lj4.CrAmount= Convert.ToDouble(saleData.DiscountAmount);


                        lj5.ReferenceID = saleData.SalesID;
                        lj5.BusinessID = Convert.ToInt32(saleData.BusinessID);
                        lj5.TransactionDate = Convert.ToDateTime(saleData.TransactionDate);
                        lj5.LedgerID = App.DiscountLedger;
                        lj5.Narration = "Discount Customer: " + saleData.CustomerName + " Bill.No." + saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        lj5.ChequeNo = saleData.BillNumberPrefix + "/" + saleData.BillNumber;
                        lj5.EntryType = "Sale Return";
                        lj5.CrAmount = Convert.ToDouble(saleData.DiscountAmount + saleData.OtherCharges1);
                    }

                    se1.AddToLedgerJournals(lj1);
                    se1.AddToLedgerJournals(lj2);
                    if (saleData.TaxAmount > 0)
                    {
                        se1.AddToLedgerJournals(lj3);
                    }

                    if ((saleData.DiscountAmount + saleData.OtherCharges1) > 0)
                    {
                        //           se1.AddToLedgerJournals(lj4);
                        se1.AddToLedgerJournals(lj5);
                    }

                    se1.SaveChanges();
                }

            }

            ////pur.PurchaseDetails.Clear();
            ////pur.PurchaseDetails.Concat(purchaseData.PurchaseDetails);
            //se1.Refresh(System.Data.Objects.RefreshMode.ClientWins ,"PurchaseDetails");
            //se1.Refresh(System.Data.Objects.RefreshMode.ClientWins, "Purchase");
            //se1 = null;
            ///return purchaseData;
        }


        public IQueryable<Sale> GetSaleList(DateTime? fromDate, DateTime? toDate, int sectionid, int billTypeID, string phone = "", string code = "")
        {

            IQueryable<Sale> pList;
            IQueryable<Sale> filteredList;
            if (sectionid != 0 && billTypeID != 0)
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid && p.BillType == billTypeID
                        orderby p.SalesID descending
                        select p;
            }
            else
         if (sectionid != 0)
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid
                        orderby p.SalesID descending
                        select p;
            }
            else
             if (billTypeID != 0)
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == billTypeID
                        orderby p.SalesID descending
                        select p;
            }
            else
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate
                        orderby p.SalesID descending
                        select p;
            }


            if (phone.Trim().Length > 0)
                filteredList = pList.Where(x => x.Phone.Contains(phone));
            else
                filteredList = pList;

            if (code.Trim().Length > 0)
                filteredList = filteredList.Where(x => x.SaleCategory.Contains(code));


            return filteredList;
        }





        public IQueryable<Sale> GetSaleList(string phone ="", string name="")
        {
            IQueryable<Sale> pList = null; ;
            
            if (phone != "" && name != "")
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.Phone.Contains(phone) || p.CustomerName.Contains(name)
                        orderby p.SalesID descending
                        select p;
            }
            else
         if (phone != "")
            {
                pList = from p in se.Sales
                       .Include("Section")
                       .Include("SaleDetails")
                        where p.Phone.Contains(phone)
                        orderby p.SalesID descending
                        select p;
            }
            else
             if (name != "")
            {
                pList = from p in se.Sales
                        .Include("Section")
                        .Include("SaleDetails")
                        where p.CustomerName.Contains(name)
                        orderby p.SalesID descending
                        select p;
            }

            return pList;
        }

        public IQueryable<ReturnSale> GetReturnSaleList(DateTime? fromDate, DateTime? toDate, int sectionid, int billTypeID, string phone = "")
        {

            IQueryable<ReturnSale> pList;
            IQueryable<ReturnSale> filteredList;
            if (sectionid != 0 && billTypeID != 0)
            {
                pList = from p in se.ReturnSales
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid && p.BillType == billTypeID
                        orderby p.SalesID descending
                        select p;
            }
            else
         if (sectionid != 0)
            {
                pList = from p in se.ReturnSales
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid
                        orderby p.SalesID descending
                        select p;
            }
            else
             if (billTypeID != 0)
            {
                pList = from p in se.ReturnSales
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == billTypeID
                        orderby p.SalesID descending
                        select p;
            }
            else
            {
                pList = from p in se.ReturnSales
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate
                        orderby p.SalesID descending
                        select p;
            }


            if (phone.Trim().Length > 0)
                filteredList = pList.Where(x => x.Phone.Contains(phone));
            else
                filteredList = pList;

            return filteredList;
        }

        public string GetCustomerName(string phone)
        {
            var sale = (from s in se.Sales
                        where s.Phone == phone
                        select s).FirstOrDefault();

            if (sale != null && sale.CustomerName.ToString().Trim().Length > 0)
                return sale.CustomerName;
            else
                return "";


        }

        public IQueryable<SaleDetailsView> GetSaleDetails(DateTime fromDate, DateTime todate)
        {
            var saleDetails = (from p in se.SaleDetails
                               join su in se.Sales on p.SaleID equals su.SalesID
                               where su.TransactionDate >=fromDate && su.TransactionDate <=todate 
                               select new SaleDetailsView
                               {
                                   ProductID = p.ProductID,
                                   ProductName = (p.ProductName==null? p.Product.ProductName:p.ProductName),
                                   TransactionDate = su.TransactionDate,
                                   //BatchNumber = p.BatchNumber ,
                                   BatchNumber = (p.BatchNumber == null ? "NA" : p.BatchNumber),
                                   Size = p.Size,
                                   Quantity = p.Quantity,
                                   SalePrice = p.SalePrice,
                                   MfgDate = p.MfgDate,
                                   ExpDate = p.ExpDate,
                                   MRP = (p.MRP == null ? 0 : p.MRP),
                                   Amount=p.Quantity * p.SalePrice,
                                   DiscountAmount = p.DiscountAmount,
                                   NetAmount =(p.NetAmount ==null? ((p.Quantity * p.SalePrice)-p.DiscountAmount):p.NetAmount),
                                   SaleCategory = su.SaleCategory
                               });

            return saleDetails;
        }

    

        public List<Sale> GetSaleList(DateTime? fromDate, DateTime? toDate, bool PurchaseRetrun = false)
        {

            IQueryable<Sale> pList;

            pList = from p in se.Sales
                   .Include("Section")
                   .Include("Ledger")
                    where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == 2
                    orderby p.TransactionDate, p.SalesID
                    select p;

            //List<Sale> cList = pList.Where(x => x.Ledger.TIN.Length > 0).ToList();

            //IQueryable<Sale> pList1;

            //pList1 = from p in se.Sales
            //       .Include("Section")
            //         where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == 1 && p.DCNo.Length > 0 && p.PurchaseReturn == PurchaseRetrun
            //         orderby p.TransactionDate, p.SalesID
            //         select p;

            //List<Sale> mergeList = cList.Union(pList1.ToList()).ToList().OrderBy(x => x.TransactionDate).ThenBy(x => x.SalesID).ToList();

            return pList.ToList();
        }




        public List<Sale> GetSaleListBtoC(DateTime? fromDate, DateTime? toDate, bool PurchaseRetrun = false)
        {

            IQueryable<Sale> pList;

            pList = from p in se.Sales
                   .Include("Section")
                   .Include("Ledger")
                    where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == 2
                    orderby p.TransactionDate, p.SalesID
                    select p;

            List<Sale> cList = pList.Where(x => x.Ledger.TIN.Length == 0).ToList();

            IQueryable<Sale> pList1;

            pList1 = from p in se.Sales
                   .Include("Section")
                     where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.BillType == 1
                     orderby p.TransactionDate, p.SalesID
                     select p;

            List<Sale> mergeList = cList.Union(pList1.ToList()).ToList().OrderBy(x => x.TransactionDate).ThenBy(x => x.SalesID).ToList();

            return mergeList;
        }

        public List<SaleDetail> GetSaleDetails(int saleId)
        {
            var saleDetailsList = from p in se.SaleDetails
                                  .Include("Product")
                                  where p.SaleID == saleId
                                  select p;

            return saleDetailsList.ToList();
        }

        public IQueryable<Purchase> GetPurchaseList(DateTime? fromDate, DateTime? toDate)
        {
            IQueryable<Purchase> pList;

            {
                pList = from p in se.Purchases
                       .Include("Ledger")
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate // && p.BillType != 3
                        orderby p.InvoiceDate, p.PurchaseID
                        select p;
            }

            return pList;
        }


        public IQueryable<PurchaseDetail> GetPurchaseDetails(int purchaseId)
        {
            var purchaseDetails = (from pd in se.PurchaseDetails
                                   .Include("Product")
                                   where pd.PurchaseID == purchaseId
                                   select pd);

            return purchaseDetails;
        }


    
        #endregion

        #region Purchases

        public void SavePurchase(Purchase purchaseData)
        {
            se.AddToPurchases(purchaseData);
            se.SaveChanges();

            if (purchaseData.PurchaseID > 0 && purchaseData.OtherCharges2!=1)
            {
                LedgerJournal lj1 = new LedgerJournal();
                lj1.ReferenceID = purchaseData.PurchaseID;
                lj1.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                lj1.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                lj1.LedgerID = Convert.ToInt32(purchaseData.VendorID);
                lj1.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                lj1.ChequeNo = "";
                lj1.EntryType = "Purchase";
                lj1.CrAmount = Convert.ToDouble(purchaseData.InvoiceAmount);

                LedgerJournal lj2 = new LedgerJournal();
                lj2.ReferenceID = purchaseData.PurchaseID;
                lj2.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                lj2.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                lj2.LedgerID = Convert.ToInt32(App.PurchaseLedger);
                lj2.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                lj2.ChequeNo = "";
                lj2.EntryType = "Purchase";
                lj2.DrAmount = Convert.ToDouble(purchaseData.InvoiceAmount-purchaseData.TaxAmount);
                
                LedgerJournal lj3 = new LedgerJournal();
                if (purchaseData.TaxAmount > 0)
                {
                    lj3.ReferenceID = purchaseData.PurchaseID;
                    lj3.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                    lj3.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                    lj3.LedgerID = Convert.ToInt32(App.TaxLedger);
                    lj3.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                    lj3.ChequeNo = "";
                    lj3.EntryType = "Purchase";
                    lj3.DrAmount = Convert.ToDouble(purchaseData.TaxAmount);
                }
                se.AddToLedgerJournals(lj1);
                se.AddToLedgerJournals(lj2);
                if (purchaseData.TaxAmount > 0)
                {
                    se.AddToLedgerJournals(lj3);
                }
                se.SaveChanges();
            }

            //return purchaseData;
        }


        public void UpdatePurchase( Purchase purchaseData)
        {

            using (SAMSEntities se1 = new SAMSEntities())
            {

                Purchase pur = (from p in se1.Purchases
                                .Include("PurchaseDetails")
                                where p.PurchaseID == purchaseData.PurchaseID
                                select p).FirstOrDefault();

                pur.BusinessID = App.BusinessID;
                pur.SectionID = purchaseData.SectionID;
                pur.VendorID = purchaseData.VendorID;
                pur.TransactionDate = purchaseData.TransactionDate;
                pur.InvoiceNumber = purchaseData.InvoiceNumber;
                pur.InvoiceDate = purchaseData.InvoiceDate;
                pur.OtherCharges2 = purchaseData.OtherCharges2;
                try
                {
                    pur.FreightandHamali = purchaseData.FreightandHamali;
                }
                catch
                {
                    pur.FreightandHamali = 0;
                }

                try
                {

                    pur.TaxAmount = purchaseData.TaxAmount;
                    pur.CGSTValue = purchaseData.CGSTValue;
                    pur.SGSTValue = purchaseData.SGSTValue;
                }
                catch
                {
                    pur.TaxAmount = 0;
                }

                try
                {
                    pur.InvoiceAmount = purchaseData.InvoiceAmount;
                }
                catch
                {
                    pur.InvoiceAmount = 0;
                }

                se1.SaveChanges();

                //var pdList = new EntityCollection<PurchaseDetail>();

                var pdlist = (from p in pur.PurchaseDetails
                              select p).ToList();

                foreach (PurchaseDetail p in pdlist)
                {

                    var attachedChild = (from c in purchaseData.PurchaseDetails
                                         where c.PurchaseDetailsID == p.PurchaseDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild == null)
                    {
                        se1.DeleteObject(p);
                        se1.SaveChanges();
                    }
                }

                foreach (PurchaseDetail p in purchaseData.PurchaseDetails)
                {
                    var attachedChild = (from c in se1.PurchaseDetails
                                         where c.PurchaseDetailsID == p.PurchaseDetailsID
                                         select c).FirstOrDefault();

                    if (attachedChild != null)
                    {
                        // Existing child - apply new values
                        attachedChild.ProductID = p.ProductID;
                        attachedChild.BatchNumber = p.BatchNumber;
                        attachedChild.PurchasePrice = p.PurchasePrice;
                        attachedChild.Quantity = p.Quantity;
                        attachedChild.SalePrice = p.SalePrice;
                        attachedChild.Size = p.Size;
                        attachedChild.Tax = p.Tax;
                        attachedChild.TaxAmount = p.TaxAmount;
                        attachedChild.CGST = p.CGST;
                        attachedChild.CGSTValue = p.CGSTValue;
                        attachedChild.SGST = p.SGST;
                        attachedChild.SGSTValue = p.SGSTValue;
                        attachedChild.BarCode = p.BarCode;
                        attachedChild.MRP = p.MRP;

                        se1.SaveChanges();

                    }
                    else
                    {
                        // New child
                        // Don't insert original object. It will attach whole detached graph
                        PurchaseDetail pitem = new PurchaseDetail();
                        pitem.PurchaseID = pur.PurchaseID;
                        pitem.ProductID = p.ProductID;
                        pitem.BatchNumber = p.BatchNumber;
                        pitem.PurchasePrice = p.PurchasePrice;
                        pitem.Quantity = p.Quantity;
                        pitem.SalePrice = p.SalePrice;
                        pitem.Size = p.Size;
                        pitem.Tax = p.Tax;
                        pitem.TaxAmount = p.TaxAmount;
                        pitem.CGST = p.CGST;
                        pitem.CGSTValue = p.CGSTValue;
                        pitem.SGST = p.SGST;
                        pitem.SGSTValue = p.SGSTValue;
                        pitem.BarCode = p.BarCode;
                        pitem.MRP = p.MRP;
                        se1.AddToPurchaseDetails(pitem);
                        se1.SaveChanges();
                    }

                }

                string etype = "Purchase";
                

                IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                   where l.ReferenceID == purchaseData.PurchaseID && l.EntryType == etype
                                                   select l;
                foreach (LedgerJournal l in ljList)
                {
                    se1.DeleteObject(l);
                }
                se1.SaveChanges();

                if (purchaseData.PurchaseID > 0 && purchaseData.OtherCharges2 !=1)
                {
                    LedgerJournal lj1 = new LedgerJournal();
                    lj1.ReferenceID = purchaseData.PurchaseID;
                    lj1.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                    lj1.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                    lj1.LedgerID = Convert.ToInt32(purchaseData.VendorID);
                    lj1.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                    lj1.ChequeNo = "";
                    lj1.EntryType = "Purchase";
                    lj1.CrAmount = Convert.ToDouble(purchaseData.InvoiceAmount);

                    LedgerJournal lj2 = new LedgerJournal();
                    lj2.ReferenceID = purchaseData.PurchaseID;
                    lj2.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                    lj2.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                    lj2.LedgerID = Convert.ToInt32(App.PurchaseLedger);
                    lj2.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                    lj2.ChequeNo = "";
                    lj2.EntryType = "Purchase";
                    lj2.DrAmount = Convert.ToDouble(purchaseData.InvoiceAmount - purchaseData.TaxAmount);

                    LedgerJournal lj3 = new LedgerJournal();
                    if (purchaseData.TaxAmount > 0)
                    {
                        lj3.ReferenceID = purchaseData.PurchaseID;
                        lj3.BusinessID = Convert.ToInt32(purchaseData.BusinessID);
                        lj3.TransactionDate = Convert.ToDateTime(purchaseData.TransactionDate);
                        lj3.LedgerID = Convert.ToInt32(App.TaxLedger);
                        lj3.Narration = "Purchase, Vendor: " + purchaseData.VendorName + " Inv.No." + purchaseData.InvoiceNumber;
                        lj3.ChequeNo = "";
                        lj3.EntryType = "Purchase";
                        lj3.DrAmount = Convert.ToDouble(purchaseData.TaxAmount);
                    }

                    se1.AddToLedgerJournals(lj1);
                    se1.AddToLedgerJournals(lj2);
                    if (purchaseData.TaxAmount > 0)
                    {
                        se1.AddToLedgerJournals(lj3);
                    }
                    se1.SaveChanges();
                }


             
            }

            
        }

        public bool DeletePurchase(int purchaseId)
        {
            bool successFlag = false;
            using (SAMSEntities se1 = new SAMSEntities())
            {

                Purchase pur = (from p in se1.Purchases
                                .Include("PurchaseDetails")
                                where p.PurchaseID == purchaseId
                                select p).FirstOrDefault();


                if (pur != null)
                {
                    string etype = "Purchase";


                    IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals
                                                       where l.ReferenceID == purchaseId && l.EntryType == etype
                                                       select l;
                    foreach (LedgerJournal l in ljList)
                    {
                        se1.DeleteObject(l);
                    }
                    se1.SaveChanges();

                          

                    var pdlist = (from p in pur.PurchaseDetails
                                  select p).ToList();

                    foreach (PurchaseDetail p in pdlist)
                    {

                        se1.DeleteObject(p);
                        se1.SaveChanges();

                    }

                    se1.DeleteObject(pur);
                    se1.SaveChanges();
                    successFlag = true;
                }

            }
            return successFlag;
        }


        public Purchase GetPurchase(string invoiceNo, int vendorID)
        {
            Purchase pur;
            using (SAMSEntities se1 = new SAMSEntities())
            {
                pur = (from p in se1.Purchases
                                where p.VendorID == vendorID && p.InvoiceNumber == invoiceNo
                                select p).FirstOrDefault();
            }
            return pur;
        }

        public Purchase GetPurchase(int purchaseID)
        {
            Purchase pur;
            using (SAMSEntities se = new SAMSEntities())
            {

                se.Purchases.MergeOption = System.Data.Objects.MergeOption.NoTracking;


                pur = (from p in se.Purchases
                                 .Include("Ledger")
                                 .Include("Section")
                                 .Include("PurchaseDetails")
                       where p.PurchaseID == purchaseID

                       select p).FirstOrDefault();
            }
            return pur;
        }


        public IQueryable<Purchase> GetPurchaseList()
        {
            IQueryable<Purchase> pList;
            using (SAMSEntities se = new SAMSEntities())
            {

                se.Purchases.MergeOption = System.Data.Objects.MergeOption.NoTracking;

                pList = from p in se.Purchases
                                             .Include("Ledger")
                                             .Include("Section")
                                             orderby p.PurchaseID descending
                                             select p;
            }

            return pList;
        }


        public IQueryable<Purchase> GetPurchaseList(DateTime? fromDate, DateTime? toDate,int sectionid, int vendorID)
        {

            IQueryable<Purchase> pList ;
            if (sectionid != 0 && vendorID != 0)
            {
                pList = from p in se.Purchases
                        .Include("Ledger")
                        .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid && p.VendorID == vendorID
                        orderby p.PurchaseID descending
                        select p;
            }
            else if (sectionid != 0)
            {
                pList = from p in se.Purchases
                       .Include("Ledger")
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate && p.SectionID == sectionid 
                        orderby p.PurchaseID descending
                        select p;
            }
            else if (vendorID != 0)
            {
                pList = from p in se.Purchases
                       .Include("Ledger")
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate &&  p.VendorID == vendorID
                        orderby p.PurchaseID descending
                        select p;

            }
            else
            {
                pList = from p in se.Purchases
                       .Include("Ledger")
                       .Include("Section")
                        where p.TransactionDate >= fromDate && p.TransactionDate <= toDate 
                        orderby p.PurchaseID descending
                        select p;
            }



            return pList;
        }


        #endregion

        #region Accounts

        //public IQueryable<Ledger> GetLedgers(int ledgerGroupID)
        //{
        //    IQueryable<Ledger> ledgerList = from l in se.Ledgers
        //                                    where l.LedgerGroup.LedgerGroupID == ledgerGroupID
        //                                    orderby l.LedgerName 
        //                                    select l;

        //    return ledgerList;
        //}

        public List<Ledger> GetOustandingReport(int businessID, DateTime toDate, List<int> ledgerGroupIDs, int type = 0)
        {

            List<Ledger> ledgerList = new List<Ledger>();
            IQueryable<Ledger> legList;

            //var ledgerGroupList =  ledgerGroupIDs.Split(',').Select(Int32.Parse).ToList();

            if (ledgerGroupIDs.Count == 0)
            {
                legList = (from l in se.Ledgers
                           where l.MasterBusinessID == businessID && l.LedgerID != App.CashLedger
                           orderby l.Place, l.LedgerName
                           select l);
            }
            else
            {
                legList = (from l in se.Ledgers
                           where l.MasterBusinessID == businessID && ledgerGroupIDs.Contains(l.LedgerGroupID)
                           orderby l.Place, l.LedgerName
                           select l);
            }

            var ledgerOutStandings = (from lj in se.LedgerJournals
                                      where lj.TransactionDate <= toDate
                                      group lj by new { lj.LedgerID }
                                         into grp
                                      select new
                                      {
                                          LedgerID = grp.Key.LedgerID,
                                          DrAmount = grp.Sum(x => x.DrAmount),
                                          CrAmount = grp.Sum(x => x.CrAmount)
                                      }).ToList();

            //var ledgerOutStandings = (from lj in se.LedgerJournals
            //                          join l in legList on lj.LedgerID equals l.LedgerID
            //                          where lj.TransactionDate <= toDate
            //                          group lj by new { l.LedgerID, l.LedgerName, l.Place, l.OpenningBalanceType, l.OpenningBalance }
            //                              into grp
            //                              select new
            //                              {
            //                                  LedgerID = grp.Key.LedgerID,
            //                                  LedgerName = grp.Key.LedgerName,
            //                                  Place = grp.Key.Place,
            //                                  OBType = grp.Key.OpenningBalanceType,
            //                                  OB = grp.Key.OpenningBalance,
            //                                  DrAmount = grp.Sum(x => x.DrAmount),
            //                                  CrAmount = grp.Sum(x => x.CrAmount)
            //                              }).ToList();




            foreach (var lg in legList)
            {
                double CrAmount = 0, DrAmount = 0;
                //double CrAmount = Convert.ToDouble(lg.CrAmount), DrAmount = Convert.ToDouble(lg.DrAmount); 
                try
                {
                    if (lg.OpenningBalanceType == 1)
                        CrAmount += Convert.ToDouble(lg.OpenningBalance);
                    else
                        DrAmount += Convert.ToDouble(lg.OpenningBalance);

                    // CrAmount = Convert.ToDouble(lg.CrAmount); //+ Convert.ToDouble(lg.OB);
                    //else
                    //   DrAmount = Convert.ToDouble(lg.DrAmount); //+ Convert.ToDouble( lg.OB);

                    var lgDet = ledgerOutStandings.FirstOrDefault(x => x.LedgerID == lg.LedgerID);
                    if (lgDet != null)
                    {
                        CrAmount += lgDet.CrAmount;
                        DrAmount += lgDet.DrAmount;
                    }


                }
                catch
                {
                }

                double ledBalance = DrAmount - CrAmount;
                if (ledBalance != 0)
                {
                    Ledger lg1 = new Ledger();
                    lg1.LedgerID = lg.LedgerID;
                    lg1.LedgerName = lg.LedgerName;
                    lg1.Place = lg.Place;

                    if (ledBalance > 0)
                    {
                        lg1.OpenningBalance = ledBalance;
                        lg1.OpenningBalanceType = 2;
                    }
                    else if (ledBalance < 0)
                    {
                        lg1.OpenningBalance = Math.Abs(ledBalance);
                        lg1.OpenningBalanceType = 1;
                    }

                    if (type == 0 || lg1.OpenningBalanceType == type)
                        ledgerList.Add(lg1);
                }
            }

            return ledgerList;
        }



        public double  GetLedgerOB(int businessID, int ledgerID, DateTime fromDate)
        {            
            IQueryable<LedgerJournal> ledjrList = (from l in se.LedgerJournals
                                                   where l.BusinessID == businessID && l.LedgerID == ledgerID
                                                   && l.TransactionDate < fromDate 
                                                   orderby l.TransactionDate
                                                   select l);
            double ob = 0,obCrAmt=0, obDrAmt=0;

            Ledger lg = (from a in se.Ledgers
                         where a.LedgerID == ledgerID
                         select a).FirstOrDefault();

            if (lg.OpenningBalanceType == 1)
            {
                try
                {
                    obCrAmt = Convert.ToDouble(lg.OpenningBalance);
                }
                catch
                {
                    obCrAmt = 0;
                }
            }
            else
            {
                try
                {
                    obDrAmt = Convert.ToDouble(lg.OpenningBalance);
                }
                catch
                {
                    obDrAmt = 0;
                }
            }


            if (ledjrList != null)
            {

                double DrAmount = ledjrList.Sum(m => m.DrAmount);
                double CrAmount = ledjrList.Sum(m => m.CrAmount);
                DrAmount += obDrAmt;
                CrAmount += obCrAmt;
                ob = DrAmount - CrAmount;
            }


            return ob;
        }

        public double GetLedgerBalance(int ledID)
        {
            double amt = 0;

            IQueryable<LedgerJournal> ledList = from a in se.LedgerJournals
                                                where a.LedgerID == ledID
                                                select a;
            double crAmt = 0;
            try
            {
                crAmt = ledList.Select(x => x.CrAmount).Sum();
            }
            catch
            {
                crAmt = 0;
            }
            double drAmt = 0;
            try
            {
                drAmt = ledList.Select(x => x.DrAmount).Sum();
            }
            catch
            {
                drAmt = 0;
            }

            Ledger lgr = se.Ledgers.First(x => x.LedgerID == ledID);

            if (lgr.OpenningBalance != null && lgr.OpenningBalanceType != null)
            {
                if (lgr.OpenningBalanceType == 1)
                    crAmt += Convert.ToDouble(lgr.OpenningBalance);
                else
                    drAmt += Convert.ToDouble(lgr.OpenningBalance);
            }

            amt = crAmt - drAmt;

            return amt;
        }


        public List<LedgerJournal> GetLedgerJournalswithOB(int businessID, int ledgerID, DateTime fromDate, DateTime toDate)
        {

            IQueryable<LedgerJournal> ledjrListOB = (from l in se.LedgerJournals
                                                     where l.BusinessID == businessID && l.LedgerID == ledgerID
                                                     && l.TransactionDate < fromDate
                                                     orderby l.TransactionDate
                                                     select l);
            double ob = 0, obCrAmt = 0, obDrAmt = 0;

            Ledger lg = (from a in se.Ledgers
                         where a.LedgerID == ledgerID
                         select a).FirstOrDefault();

            if (lg.OpenningBalanceType == 1)
            {
                try
                {
                    obCrAmt = Convert.ToDouble(lg.OpenningBalance);
                }
                catch
                {
                    obCrAmt = 0;
                }
            }
            else
            {
                try
                {
                    obDrAmt = Convert.ToDouble(lg.OpenningBalance);
                }
                catch
                {
                    obDrAmt = 0;
                }
            }

            double DrAmount = 0, CrAmount = 0;
            try
            {

                DrAmount = ledjrListOB.Sum(m => m.DrAmount);
            }
            catch
            {
                DrAmount = 0;
            }
            try
            {
                CrAmount = ledjrListOB.Sum(m => m.CrAmount);
            }
            catch
            {
                CrAmount = 0;
            }
            DrAmount += obDrAmt;
            CrAmount += obCrAmt;
            ob = DrAmount - CrAmount;



            List<LedgerJournal> ledjrList = (from l in se.LedgerJournals
                                             where l.BusinessID == businessID && l.LedgerID == ledgerID
                                             && l.TransactionDate >= fromDate && l.TransactionDate <= toDate
                                             orderby l.TransactionDate
                                             select l).ToList();
            LedgerJournal lj = new LedgerJournal();
            lj.Narration = "Openning Balance";

            if (ob >= 0)
                lj.DrAmount = ob;
            else
                lj.CrAmount = Math.Abs(ob);

            ledjrList.Add(lj);

            return ledjrList.OrderBy(m => m.TransactionDate).ToList();
        }


        public IQueryable<LedgerJournal> GetLedgerJournals(int businessID, DateTime fromDate, DateTime toDate)
        {
            IQueryable<LedgerJournal> ledjrList = (from l in se.LedgerJournals
                                                   .Include("Ledger")
                                                   where l.BusinessID == businessID 
                                                   && l.TransactionDate >= fromDate && l.TransactionDate <= toDate
                                                   orderby l.TransactionDate,l.LedgerJournalID
                                                   select l);
            return ledjrList;
        }

        public IQueryable<LedgerJournal> GetLedgerJournals(int businessID,int ledgerID, DateTime fromDate, DateTime toDate)
        {
            IQueryable<LedgerJournal> ledjrList = (from l in se.LedgerJournals
                                                   where l.BusinessID == businessID && l.LedgerID == ledgerID
                                                   && l.TransactionDate >=fromDate && l.TransactionDate <=toDate
                                                   orderby l.TransactionDate 
                                                   select l);
            return ledjrList;
        }

        public IQueryable<Ledger> GetLedgers(int businessID)
        {
            IQueryable<Ledger> ledgerList = from l in se.Ledgers                                            
                                            .Include("LedgerGroup")
                                            where l.MasterBusinessID==businessID 
                                            orderby l.LedgerID descending 
                                            select l;

            return ledgerList;
        }


        public IQueryable<Ledger> GetLedgers(List<int> ledgerGroupID, int businessID)
        {
            IQueryable<Ledger> ledgerList;
            if (ledgerGroupID.Count > 0)
                ledgerList = from l in se.Ledgers
                             where ledgerGroupID.Contains(l.LedgerGroup.LedgerGroupID) && l.MasterBusinessID == businessID
                             orderby l.LedgerName
                             select l;
            else
                ledgerList = from l in se.Ledgers
                             where l.MasterBusinessID == businessID
                             orderby l.LedgerName
                             select l;

            return ledgerList;
        }

        public Ledger GetLedger(int ledgerID)
        {
            Ledger ledgerItem= (from l in se.Ledgers
                                where l.LedgerID == ledgerID
                                select l).FirstOrDefault(); ;

            return ledgerItem;
        }

        public IQueryable<LedgerGroup> GetLedgerGroups()
        {
            IQueryable<LedgerGroup> grpList = from g in se.LedgerGroups                                              
                                              orderby g.GroupName
                                              select g;
            return grpList;
        }


        public bool IsLedgerExists(int ledgerID, int businessID,string ledgerName)
        {
            Ledger led = (from s in se.Ledgers
                          where s.LedgerID != ledgerID && s.LedgerName == ledgerName && s.MasterBusinessID == businessID
                          select s).FirstOrDefault();

            if (led != null)
                return true;
            else
                return false;
        }

        public Ledger SaveLedger(Ledger item)
        {

            se.AddObject("Ledgers", item);
            se.SaveChanges();

            return item;
        }

        public Ledger UpdateLedger(Ledger item)
        {
            SAMSEntities se1 = new SAMSEntities() ;

            Ledger ledData = (from l in se1.Ledgers 
                            where l.LedgerID==item.LedgerID
                             select l).FirstOrDefault();


            ledData.LedgerGroupID = item.LedgerGroupID;
            ledData.LedgerName = item.LedgerName;
            ledData.Address = item.Address;
            ledData.Place = item.Place;
            ledData.State = item.State;
            ledData.Pin = item.Pin;
            ledData.Phone1 = item.Phone1;
            ledData.Email = item.Email;
            ledData.CreatedDate = item.CreatedDate;
            ledData.PAN = item.PAN;
            ledData.TIN = item.TIN;
            ledData.STax = item.STax;
            ledData.CST = item.CST;
            ledData.OpenningBalance = item.OpenningBalance;
            ledData.OpenningBalanceType = item.OpenningBalanceType;
            ledData.Status = item.Status;
            
            se1.SaveChanges();

            return ledData ;
        }


        public int GetNextVoucherNumber(int voucherType, int businessID)
        {
             var nextNo = 0;
             try
             {
                 nextNo = (from a in se.Vouchers
                           where a.VoucherType == voucherType && a.BusinessID == businessID
                           select a.VoucherNo).Max();
                 nextNo++;
             }
             catch
             {
                 nextNo = 1;
             }
             nextNo = (nextNo == null ? 1 : nextNo);

             return nextNo;
        }


        public IQueryable<Voucher> GetVouchersList(int voucherType, int businessID)
        {
            IQueryable<Voucher> voucherList = from v in se.Vouchers
                                              .Include("Ledger")
                                              .Include("Ledger1")
                                           where v.VoucherType == voucherType && v.BusinessID == businessID
                                           orderby v.VoucherID descending 
                                           select v;

            return voucherList;
        }

        public Voucher GetVoucher(int voucherID)
        {
            Voucher vItem = (from v in se.Vouchers
                                              .Include("Ledger")
                                              .Include("Ledger1")
                            where v.VoucherID == voucherID
                            orderby v.VoucherID descending
                            select v).FirstOrDefault();

            return vItem;
        }
        
        public Voucher SaveVoucher(Voucher vData)
        {

            se.AddToVouchers(vData);
            se.SaveChanges();

            if (vData.VoucherID > 0)
            {
                LedgerJournal lj1 = new LedgerJournal();
                lj1.ReferenceID =vData.VoucherID ;
                lj1.BusinessID = Convert.ToInt32( vData.BusinessID);
                lj1.TransactionDate = Convert.ToDateTime(vData.VoucherDate);
                lj1.LedgerID = Convert.ToInt32(vData.FromLedger);
                lj1.Narration = vData.Narration;
                lj1.ChequeNo = vData.ChqNo;
                if (vData.VoucherType == 1)
                {
                    lj1.EntryType = "PMT";
                    lj1.DrAmount = Convert.ToDouble( vData.Amount);
                }
                else if (vData.VoucherType ==2)
                {
                    lj1.EntryType = "RCP";
                    lj1.CrAmount = Convert.ToDouble(vData.Amount);
                }

                LedgerJournal lj2 = new LedgerJournal();
                lj2.ReferenceID = vData.VoucherID;
                lj2.BusinessID = Convert.ToInt32(vData.BusinessID);
                lj2.TransactionDate = Convert.ToDateTime(vData.VoucherDate);
                lj2.LedgerID = Convert.ToInt32(vData.ToLedger);
                lj2.Narration = vData.Narration;
                lj2.ChequeNo = vData.ChqNo;
                if (vData.VoucherType == 1)
                {
                    lj2.EntryType = "PMT";
                    lj2.CrAmount  = Convert.ToDouble(vData.Amount);
                }
                else if (vData.VoucherType == 2)
                {
                    lj2.EntryType = "RCP";
                    lj2.DrAmount  = Convert.ToDouble(vData.Amount);
                }
                se.AddToLedgerJournals(lj1);
                se.AddToLedgerJournals(lj2);
                se.SaveChanges();
            }

            return vData;
        }

        public Voucher UpdateVoucher(Voucher vData)
        {
            SAMSEntities se1 = new SAMSEntities();

            Voucher vItem = (from v in se1.Vouchers
                             where v.VoucherID == vData.VoucherID
                             select v).FirstOrDefault();

            if (vItem != null)
            {
                vItem.BusinessID = vData.BusinessID;
                vItem.VoucherNo = vData.VoucherNo;
                vItem.VoucherID = vData.VoucherID;
                vItem.VoucherType = vData.VoucherType;
                vItem.VoucherDate = vData.VoucherDate;
                vItem.Amount = vData.Amount;
                vItem.FromLedger = vData.FromLedger;
                vItem.ToLedger = vData.ToLedger;
                vItem.ChqNo = vData.ChqNo;
                vItem.Narration = vData.Narration;
                vItem.ManualVoucherNo = vData.ManualVoucherNo;
                
                se1.SaveChanges();

                if (vData.VoucherID > 0)
                {
                    string etype="";
                     if (vData.VoucherType == 1)
                    {
                        etype = "PMT";                        
                    }
                    else if (vData.VoucherType == 2)
                    {
                        etype = "RCP";                        
                    }

                    IQueryable<LedgerJournal> ljList = from l in se1.LedgerJournals 
                                         where l.ReferenceID==vData.VoucherID  && l.EntryType==etype
                                         select l;
                    foreach (LedgerJournal l in ljList)
                    {
                        se1.DeleteObject(l);                        
                    }
                    se1.SaveChanges();

                    LedgerJournal lj1 = new LedgerJournal();
                    lj1.ReferenceID = vData.VoucherID;
                    lj1.BusinessID = Convert.ToInt32(vData.BusinessID);
                    lj1.TransactionDate = Convert.ToDateTime(vData.VoucherDate);
                    lj1.LedgerID = Convert.ToInt32(vData.FromLedger);
                    lj1.Narration = vData.Narration;
                    lj1.ChequeNo = vData.ChqNo;
                    if (vData.VoucherType == 1)
                    {
                        lj1.EntryType = "PMT";
                        lj1.DrAmount = Convert.ToDouble(vData.Amount);
                    }
                    else if (vData.VoucherType == 2)
                    {
                        lj1.EntryType = "RCP";
                        lj1.CrAmount = Convert.ToDouble(vData.Amount);
                    }

                    LedgerJournal lj2 = new LedgerJournal();
                    lj2.ReferenceID = vData.VoucherID;
                    lj2.BusinessID = Convert.ToInt32(vData.BusinessID);
                    lj2.TransactionDate = Convert.ToDateTime(vData.VoucherDate);
                    lj2.LedgerID = Convert.ToInt32(vData.ToLedger);
                    lj2.Narration = vData.Narration;
                    lj2.ChequeNo = vData.ChqNo;
                    if (vData.VoucherType == 1)
                    {
                        lj2.EntryType = "PMT";
                        lj2.CrAmount = Convert.ToDouble(vData.Amount);
                    }
                    else if (vData.VoucherType == 2)
                    {
                        lj2.EntryType = "RCP";
                        lj2.DrAmount = Convert.ToDouble(vData.Amount);
                    }

                    se1.AddToLedgerJournals(lj1);
                    se1.AddToLedgerJournals(lj2);
                    se1.SaveChanges();
                }
            }
            return vData;
        }

        #endregion

    }

}
