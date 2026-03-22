using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SAMSData;
using System.Data;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Window 
    {
        SAMSManager sm = new SAMSManager();

        public ReportsPage()
        {
            InitializeComponent();
        }

        private void btnLedgerReport_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(cmbLedgers.SelectedValue) > 0)
            {
                LedgerReport w = new LedgerReport();                
                w.ledData = sm.GetLedger(Convert.ToInt32(cmbLedgers.SelectedValue));
                w.fromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
                w.toDate = Convert.ToDateTime(dtpToDate.SelectedDate);
                w.Show();
            }
            else
                MessageBox.Show("Please select ledger");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dtpFromDate.SelectedDate = DateTime.Now.AddDays(-1);
            dtpToDate.SelectedDate = DateTime.Now;
            PopulateLedgerGroups();
            //PopulateLedgers();

            PopulateSections();
           // PopulateProducts();
        }

        private void PopulateLedgers()
        {
            
            int ledgerGroupID = Convert.ToInt32(cmbLedgerGroup.SelectedValue);
            IQueryable<Ledger> ledgerList = sm.GetLedgers(new List<int>() {ledgerGroupID}, App.BusinessID);
            cmbLedgers.ItemsSource = ledgerList;
            cmbLedgers.SelectedIndex = 0;
            
        }

        private void PopulateLedgerGroups()
        {
            
            Ledger lg = new Ledger();
            cmbLedgerGroup.ItemsSource = sm.GetLedgerGroups();
            cmbLedgerGroup.SelectedIndex = 0;
            
        }

        private void cmbLedgerGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PopulateLedgers();
        }

        private void PopulateSections()
        {
            
            cmbProductCategory.ItemsSource = sm.GetSections(App.BusinessID);
            cmbProductCategory.SelectedIndex = 0;
        }

        private void PopulateProductGroups(int sectionID)
        {
            List<ProdcutGroupView> pgList = new List<ProdcutGroupView>();
            SAMSManager sm = new SAMSManager();
            IQueryable<ProductGroup> pList = sm.GetProductGroups(sectionID);
            foreach (ProductGroup p in pList)
            {
                ProdcutGroupView pitem = new ProdcutGroupView();
                pitem.ProductGroupID = p.ProductGroupID;
                pitem.GroupName = p.GroupName;

                pgList.Add(pitem);
            }

            ProdcutGroupView pdv = new ProdcutGroupView();
            pdv.GroupName = "All";
            pdv.ProductGroupID = 0;
            pgList.Insert(0, pdv);

            cmbProductGroup.ItemsSource = pgList;
            cmbProductGroup.SelectedIndex = 0;
        }

        private void PopulateProducts(int groupID)
        {
            List<Product> productList = new List<Product>();
            try
            {
                if (groupID != 0)
                    productList = sm.GetProductsByGroup(Convert.ToInt32(groupID)).ToList();
                else
                    productList = sm.GetProducts(Convert.ToInt32(cmbProductCategory.SelectedValue)).ToList(); ;
            }
            catch
            { }

            Product pd = new Product();
            pd.ProductID = 0;
            pd.ProductName = "All";
            productList.Insert(0, pd);

            cmbProducts.ItemsSource = productList;
            cmbProducts.SelectedIndex = 0;
        }

        private void cmbProductCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                PopulateProductGroups(Convert.ToInt32(cmbProductCategory.SelectedValue));
            }
            catch { }
        }

        private void btnStockReport_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(cmbProducts.SelectedValue) == 0)
            {
                List<Product> productList;
                int groupId = Convert.ToInt32(cmbProductGroup.SelectedValue);
                if (groupId != 0)
                    productList = sm.GetProductsByGroup(Convert.ToInt32(groupId)).ToList();
                else
                    productList = sm.GetProducts(Convert.ToInt32(cmbProductCategory.SelectedValue)).ToList(); ;

                //List<Product> productList = sm.GetProductsByGroup(Convert.ToInt32(cmbProductGroup.SelectedValue)).ToList();
                GetStockReport(productList);
            }
            else
            {
                List<Product> productList = new List<Product>();
                Product prod = sm.GetProduct(Convert.ToInt32(cmbProducts.SelectedValue));
                productList.Add(prod);
                GetStockReport(productList);
            }
        }

        private void GetStockReport(List<Product> productList, int type=0)
        {
            List<ProductStockDetails> stockList = new List<ProductStockDetails>();
            foreach (Product pd in productList)
            {
                List<ProductStockDetails> stockList1 = type==1? GetTotalStockData(pd): GetStockData(pd);
                if (stockList1 != null)
                {
                    List<ProductStockDetails> finalList;
                    if (txtsize.Text.ToString().Trim().Length > 0)
                        finalList = stockList1.Where(x => x.Size.ToLower() == txtsize.Text.ToLower()).ToList();
                    else
                        finalList = stockList1;

                    stockList.AddRange(finalList);                    
                }
            }

            if (stockList.Count > 0)
            {
                StockReport sr = new StockReport();
                sr.fromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
                sr.toDate = Convert.ToDateTime(dtpToDate.SelectedDate);
                sr.category = cmbProductCategory.Text;
                sr.ProdStockList = stockList;
                sr.Show();
            }
            else
            {
                MessageBox.Show("No stock data found");
            }
        }


        private List<ProductStockDetails> GetStockData(Product pd)
        {
            List<ProductStockDetails> stockList = new List<ProductStockDetails>();

          //  Double actOB = 0, OB = 0, purchase = 0, sale = 0, balance = 0;

            IQueryable<PurchseDetailsView> purList = sm.GetStockPurcahseDetails(pd.ProductID);
            IQueryable<SaleDetailsView> saleList = sm.GetStockSaleDetails(pd.ProductID);
            IQueryable<ReturnSaleDetailsView> returnSaleList = sm.GetReturnStockSaleDetails(pd.ProductID);

            var pdGroupList = from p in purList
                           group p by new  {p.ProductID,pd.ProductName, p.BatchNumber,p.Size,p.MRP}
                           into pgrp
                           select new ProductStockDetails {
                               ProductID=pgrp.Key.ProductID,
                               ProdcutName =pgrp.Key.ProductName,
                               Model=pgrp.Key.BatchNumber,
                               Size=pgrp.Key.Size,
                               MRP=pgrp.Key.MRP
                           };

            

            foreach (ProductStockDetails ps in pdGroupList)
            {
                
                double? obQty = 0, dobQty = 0, purQty = 0, obSaleQty=0, SaleQty = 0, BalanceQty = 0, obRetQty=0, retQty=0; 
                //Get actual OB

                //Get OB on Date
                DateTime? fromDate=dtpFromDate.SelectedDate ;
                DateTime? toDate=dtpToDate.SelectedDate ;
                var oblist1 = from p in purList
                              where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                                && p.TransactionDate < fromDate
                                  group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size,p.MRP }
                                      into pgrp
                                      select new ProductStockDetails
                                      {                                          
                                          OB= pgrp.Select(x=>x.Quantity).Sum()
                                      };

                try
                {
                    dobQty = (oblist1.Sum(x => x.OB)==null?0:oblist1.Sum(x => x.OB));
                }
                catch
                {
                    dobQty = 0;
                }

                //Get Purcahse
                var purlist1 = from p in purList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                              && p.TransactionDate >=fromDate && p.TransactionDate <=toDate 
                              group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size,p.MRP }
                                  into pgrp
                                  select new ProductStockDetails
                                  {
                                      Purchase = pgrp.Select(x => x.Quantity).Sum()
                                  };

                try
                {
                    purQty = (purlist1.Sum(x => x.Purchase)==null?0:purlist1.Sum(x => x.Purchase));
                }
                catch
                {
                    purQty = 0;
                }


                var sallistob = from p in saleList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                               && p.TransactionDate < fromDate 
                               group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                   into pgrp
                               select new ProductStockDetails
                               {
                                   Sale = pgrp.Select(x => x.Quantity).Sum()
                               };

                try
                {
                    obSaleQty = (sallistob.Sum(x => x.Sale) == null ? 0 : sallistob.Sum(x => x.Sale));
                }
                catch
                {
                    obSaleQty = 0;
                }


                //Get Sales
                //Get Purcahse
                var sallist1 = from p in saleList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                               && p.TransactionDate >= fromDate && p.TransactionDate <= toDate
                               group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size,p.MRP }
                                   into pgrp
                                   select new ProductStockDetails
                                   {
                                       Sale  = pgrp.Select(x => x.Quantity).Sum()
                                   };

                try
                {
                    SaleQty = (sallist1.Sum(x => x.Sale)==null?0:sallist1.Sum(x => x.Sale));
                }
                catch
                {
                    SaleQty = 0;
                }



                var retsallistob = from p in returnSaleList
                                where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                                && p.TransactionDate < fromDate
                                group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                   into pgrp
                                select new ProductStockDetails
                                {
                                    Sale = pgrp.Select(x => x.Quantity).Sum()
                                };

                try
                {
                    obRetQty = (retsallistob.Sum(x => x.Sale) == null ? 0 : retsallistob.Sum(x => x.Sale));
                }
                catch
                {
                    obRetQty = 0;
                }


                //Get Sales
                //Get Purcahse
                var retsallist1 = from p in returnSaleList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                               && p.TransactionDate >= fromDate && p.TransactionDate <= toDate
                               group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                   into pgrp
                               select new ProductStockDetails
                               {
                                   Sale = pgrp.Select(x => x.Quantity).Sum()
                               };

                try
                {
                    retQty = (retsallist1.Sum(x => x.Sale) == null ? 0 : retsallist1.Sum(x => x.Sale));
                }
                catch
                {
                    retQty = 0;
                }
                //Calculate Balance
                BalanceQty = obQty + dobQty + purQty + obRetQty + retQty - obSaleQty - SaleQty;

                ps.OB = obQty+dobQty +obRetQty - obSaleQty;
                ps.Purchase = purQty + retQty ;
                //ps.Return = retQty;
                ps.Sale = SaleQty;
                ps.Balance = BalanceQty;

                var purPriceList = from p in purList
                                   where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size
                                   orderby p.TransactionDate descending
                                   select p;

                double? tQty = BalanceQty;
                double? purValue = 0;

                List<Double?> prList = new List<double?>();

                foreach (PurchaseDetail pd1 in purPriceList)
                {
                    if (tQty <= pd1.Quantity)
                    {
                        purValue += tQty * pd1.PurchasePrice;
                        break;
                    }
                    else
                    {
                        purValue += pd1.Quantity * pd1.PurchasePrice;
                        tQty -= pd1.Quantity;
                    }
                }

                try
                {
                    ps.StockValue = purValue;
                    ps.PurchasePrice = ps.StockValue / ps.Balance;
                }
                catch
                {
                    ps.StockValue = 0;
                    ps.PurchasePrice = 0;
                }


                stockList.Add(ps);
            }

            return stockList;
        }

        private List<ProductStockDetails> GetTotalStockData(Product pd)
        {
            List<ProductStockDetails> stockList = new List<ProductStockDetails>();

            //  Double actOB = 0, OB = 0, purchase = 0, sale = 0, balance = 0;

            IQueryable<PurchseDetailsView> purList = sm.GetStockPurcahseDetails(pd.ProductID);
            IQueryable<SaleDetailsView> saleList = sm.GetStockSaleDetails(pd.ProductID);
            IQueryable<ReturnSaleDetailsView> returnSaleList = sm.GetReturnStockSaleDetails(pd.ProductID);

            var pdGroupList = from p in purList
                              group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                           into pgrp
                              select new ProductStockDetails
                              {
                                  ProductID = pgrp.Key.ProductID,
                                  ProdcutName = pgrp.Key.ProductName,
                                  Model = pgrp.Key.BatchNumber,
                                  Size = pgrp.Key.Size,
                                  MRP = pgrp.Key.MRP
                              };



            foreach (ProductStockDetails ps in pdGroupList)
            {

                double?  purQty = 0, SaleQty = 0, BalanceQty = 0, retQty = 0;

                //Get Purcahse
                var purlist1 = from p in purList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                                group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                  into pgrp
                               select new ProductStockDetails
                               {
                                   Purchase = pgrp.Select(x => x.Quantity).Sum()
                               };

                try
                {
                    purQty = (purlist1.Sum(x => x.Purchase) == null ? 0 : purlist1.Sum(x => x.Purchase));
                }
                catch
                {
                    purQty = 0;
                }

                

                //Get Sales
                //Get Purcahse
                var sallist1 = from p in saleList
                               where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                
                               group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                   into pgrp
                               select new ProductStockDetails
                               {
                                   Sale = pgrp.Select(x => x.Quantity).Sum()
                               };

                try
                {
                    SaleQty = (sallist1.Sum(x => x.Sale) == null ? 0 : sallist1.Sum(x => x.Sale));
                }
                catch
                {
                    SaleQty = 0;
                }


                //Get Sales
                //Get Purcahse
                var retsallist1 = from p in returnSaleList
                                  where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size && p.MRP == ps.MRP
                                  group p by new { p.ProductID, pd.ProductName, p.BatchNumber, p.Size, p.MRP }
                                   into pgrp
                                  select new ProductStockDetails
                                  {
                                      Sale = pgrp.Select(x => x.Quantity).Sum()
                                  };

                try
                {
                    retQty = (retsallist1.Sum(x => x.Sale) == null ? 0 : retsallist1.Sum(x => x.Sale));
                }
                catch
                {
                    retQty = 0;
                }
                //Calculate Balance
                BalanceQty = purQty + retQty - SaleQty;

                ps.OB = 0;
                ps.Purchase = purQty + retQty;
                //ps.Return = retQty;
                ps.Sale = SaleQty;


                ps.Balance = BalanceQty;

                var purPriceList = from p in purList
                                   where p.ProductID == ps.ProductID && p.BatchNumber == ps.Model && p.Size == ps.Size
                                   orderby p.TransactionDate descending
                                   select p;

                double? tQty = BalanceQty;
                double? purValue = 0;

                List<Double?> prList = new List<double?>();

                foreach (PurchaseDetail pd1 in purPriceList)
                {
                    if (tQty <= pd1.Quantity)
                    {
                        purValue += tQty * pd1.PurchasePrice;
                        break;
                    }
                    else
                    {
                        purValue += pd1.Quantity * pd1.PurchasePrice;
                        tQty -= pd1.Quantity;
                    }
                }

                try
                {
                    ps.StockValue = purValue;
                    ps.PurchasePrice = ps.StockValue / ps.Balance;
                }
                catch
                {
                    ps.StockValue = 0;
                    ps.PurchasePrice = 0;
                }

                if (ps.Balance > 0)
                {
                    stockList.Add(ps);
                }
            }

            return stockList;
        }

        private void btnDBOutReport_Click(object sender, RoutedEventArgs e)
        {

            List<Ledger> legList = sm.GetOustandingReport(App.BusinessID, Convert.ToDateTime(dtpToDate.SelectedDate), App.CustomerLedgerGroup, 2);


            OutStandingReport w = new OutStandingReport();
            w.ledgerList = (from a in legList where a.OpenningBalanceType == 2 select a).ToList();
            w.ReportHeading = "Debit Outstanding Report";
            w.fromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            w.toDate = Convert.ToDateTime(dtpToDate.SelectedDate);
            w.Show();
        }

        private void btnCRReport_Click(object sender, RoutedEventArgs e)
        {

            List<Ledger> legList = sm.GetOustandingReport(App.BusinessID, Convert.ToDateTime(dtpToDate.SelectedDate), App.CustomerLedgerGroup, 1);

            OutStandingReport w = new OutStandingReport();
            w.ledgerList = (from a in legList where a.OpenningBalanceType == 1 select a).ToList();
            w.ReportHeading = "Credit Outstanding Report";
            w.fromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            w.toDate = Convert.ToDateTime(dtpToDate.SelectedDate);
            w.Show();
        }


        private void btnDaybookReport_Click(object sender, RoutedEventArgs e)
        {
                DaybookReport w = new DaybookReport();
                
                w.fromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
                w.toDate = Convert.ToDateTime(dtpToDate.SelectedDate);
                w.Show();
            
        }

        private void cmbProductGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                PopulateProducts(Convert.ToInt32(cmbProductGroup.SelectedValue));
            }
            catch { }
        }

        private void cmbProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btntallytest_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void btnStockReportAll_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(cmbProducts.SelectedValue) == 0)
            {
                List<Product> productList;
                int groupId = Convert.ToInt32(cmbProductGroup.SelectedValue);
                if (groupId != 0)
                    productList = sm.GetProductsByGroup(Convert.ToInt32(groupId)).ToList();
                else
                    productList = sm.GetProducts(Convert.ToInt32(cmbProductCategory.SelectedValue)).ToList(); ;

                //List<Product> productList = sm.GetProductsByGroup(Convert.ToInt32(cmbProductGroup.SelectedValue)).ToList();
                GetStockReport(productList,1);
            }
            else
            {
                List<Product> productList = new List<Product>();
                Product prod = sm.GetProduct(Convert.ToInt32(cmbProducts.SelectedValue));
                productList.Add(prod);
                GetStockReport(productList,1);
            }
        }
    }
}
