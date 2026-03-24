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
using System.Windows.Shapes;
using SAMSData;

namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for SalePageList.xaml
    /// </summary>
    public partial class SalePageListRetail : Window
    {
        SAMSManager sm = new SAMSManager();
        List<SaleView> saleList;
        IQueryable<Sale> saleList1;
        List<SaleDetailsView> saleDetViewList = null;

        //List<SaleDetailsView> purchaseItemsList = new List<PurchseDetailsView>();
        public SalePageListRetail()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dtpFromDate.SelectedDate = DateTime.Now.AddDays(-2);
            dtpToDate.SelectedDate = DateTime.Now;
            PopulateSections();
            PopulateBillTypes();
            PopulateSales();


            if (App.UserLevel < 9)
            {
                btnDelSaleDetails.Visibility = Visibility.Hidden;
                btnPL.IsEnabled = false;
                btnReset.Visibility = Visibility.Hidden;
                btnGetDelete.Visibility= Visibility.Hidden;
            }
        }

        private void PopulateSales(bool showDeleted=false)
        {
           //saleList1 =    sm.GetSaleList(dtpFromDate.SelectedDate,  dtpToDate.SelectedDate, Convert.ToInt32(cmbProductCategory.SelectedValue), Convert.ToInt32(cmbBillType.SelectedValue));
            saleList1 = sm.GetSaleList(dtpFromDate.SelectedDate, Convert.ToDateTime(dtpToDate.SelectedDate).AddHours(23.90), Convert.ToInt32(cmbProductCategory.SelectedValue), Convert.ToInt32(cmbBillType.SelectedValue), txtphone.Text.Trim(),txtCode.Text.Trim());

            List<Sale> saleList1Temp;

            if (showDeleted)
                saleList1Temp = saleList1.Where(x => x.BillNumberPrefix.Contains("D-")).ToList();
            else
                saleList1Temp = saleList1.Where(x => !x.BillNumberPrefix.Contains("D-")).ToList();

            saleList = new List<SaleView>();

            //foreach (Sale x in saleList1)
            //{
            //    SaleView s = new SaleView();

            //    s.TransactionDate = x.TransactionDate;
            //    s.BillNumber = x.BillNumber;
            //    s.BillNumberPrefix = x.BillNumberPrefix;
            //    s.SalesID = x.SalesID;
            //    s.SaleCategory = x.SaleCategory;
            //    s.CustomerID = x.CustomerID;
            //    s.CustomerName = x.CustomerName;
            //    s.BillType = x.BillType;
            //    s.Phone = x.Phone;
            //    s.Address = x.Address;
            //    s.BillAmount = x.BillAmount;
            //    s.Discount = x.Discount;
            //    s.DiscountAmount = x.DiscountAmount;
            //    s.NetAmount = x.NetAmount;
            //    s.MarkSelect = false;
            //    saleList.Add(s);
            //}

            

            saleDetViewList = new List<SaleDetailsView>();
            foreach (Sale x in saleList1Temp)
            {
                SaleView s = new SaleView();

                s.TransactionDate = x.TransactionDate;
                s.BillNumber = x.BillNumber;
                s.BillNumberPrefix = x.BillNumberPrefix;
                s.SalesID = x.SalesID;
                s.SaleCategory = x.SaleCategory;
                s.CustomerID = x.CustomerID;
                s.CustomerName = x.CustomerName;
                s.BillType = x.BillType;
                s.Phone = x.Phone;
                string sdet = "";
                foreach (SaleDetail sd in x.SaleDetails)
                {
                    SaleDetailsView sv = new SaleDetailsView();
                    Product prd = sm.GetProduct(sd.ProductID);
                    sd.ProductName = prd.ProductName;
                    sv.ProductName = sd.ProductName;
                    sv.BatchNumber = sd.BatchNumber;
                    sv.IDNumber = sd.IDNumber;
                    sv.Quantity = sd.Quantity;
                    sv.SalePrice = sd.SalePrice;
                    sdet = sdet + sd.ProductName + "-" + sd.BatchNumber + "-" + sd.IDNumber + "-" + sd.Quantity + ",";

                    sv.Amount = sd.Amount != null ? (double)sd.Amount : 0;
                    sv.NetAmount = sd.NetAmount != null ? (double)sd.NetAmount : 0;

                    //   sv.DiscountAmount = sd.DiscountAmount ;
                    sv.SGST = sd.SGST;
                    sv.SGSTValue = sd.SGSTValue;
                    sv.CGST = sd.CGST;
                    sv.CGSTValue = sd.SGSTValue;
                    sv.TransactionDate = s.TransactionDate;
                    sv.billNo = s.BillNumber;
                    try
                    {
                        if (sd.PurchasePrice > 0)
                            sv.PurchasePrice = sd.PurchasePrice;
                        else
                            sv.PurchasePrice = sm.GetPurchasePrice(sd.ProductID, sd.BatchNumber, sd.Size, sd.IDNumber);
                    }
                    catch
                    {
                        sv.PurchasePrice = 0;
                    }

                    try
                    {
                        sv.DiscountAmount = sd.DiscountAmount;

                            //if (x.DiscountAmount > 0)
                            //{
                            //    double disPercentage = Convert.ToDouble(sv.Amount * 100 / x.BillAmount);
                            //    sv.DiscountAmount = Math.Round(Convert.ToDouble(x.DiscountAmount * disPercentage / 100), 0);
                            //}
                            //else
                            //    sv.DiscountAmount = 0;
                            
                    }
                    catch { sv.DiscountAmount = 0; }
                    //try
                    //{
                    //    s
                    //    //sv.Tax = sd.Product.ProductTax;
                    //    //if (App.SaleTaxType == 1)
                    //    //{

                    //    //    sv.TaxAmount = Math.Round(Convert.ToDouble((sv.Amount - sv.DiscountAmount)* sv.Tax / (100 + sv.Tax)));
                    //    //    sv.Amount = Convert.ToDouble( sv.Amount-sv.DiscountAmount);
                    //    //}
                    //    //else
                    //    //{
                    //    //    sv.TaxAmount = Math.Round(Convert.ToDouble((sv.Amount-sv.DiscountAmount) * sv.Tax / 100));
                    //    //    sv.Amount = Convert.ToDouble(sv.Amount-sv.DiscountAmount + sv.TaxAmount);
                    //    //}
                    //}
                    //catch { }


                    saleDetViewList.Add(sv);
                }

                s.Address = sdet.TrimEnd(',');
                s.BillAmount = x.BillAmount;
                s.Discount = x.Discount;
                s.DiscountAmount = x.DiscountAmount;
                s.OtherCharges1 = x.OtherCharges1;
                s.NetAmount = x.NetAmount;
                s.MarkSelect = false;
                saleList.Add(s);
            }



            saleList = (from a in saleList
                       orderby a.SalesID descending
                       select a).ToList();



            attGrid.ItemsSource = saleList;

            var totalSales = saleList.Sum(x => x.NetAmount);

           var codeList = from p in saleDetViewList
                                                   group p by new { p.IDNumber }
                            into pgrp
                                                   select new SaleDetailsView
                                                   {
                                                       SaleCategory = pgrp.Key.IDNumber,
                                                       NetAmount = pgrp.Sum(x => x.NetAmount)
                                                   };

            string message = "Total Sales: " + totalSales + "\nSales By Sales Code \n";
            foreach(var item in codeList)
            {
                message += "  " + item.SaleCategory + " : " + item.NetAmount + ", ";
            }
            lblSales.Text = message.TrimEnd(' ').TrimEnd(',');
        }

        private void PopulateBillTypes()
        {
                var billTypeList = new[] {new {id=0,BillType="All"}, new { id = 1, BillType = "CASH" }, new { id = 2, BillType = "CREDIT" },   new { id = 3, BillType = "SWIPE" }, new { id = 4, BillType = "PAYTM" }, new { id = 5, BillType = "GOOGLEPAY" }, new { id = 6, BillType = "PHONEPE" } };
                cmbBillType.ItemsSource = billTypeList;
                cmbBillType.SelectedIndex = 0;
        }

        private void PopulateSections()
        {
            IQueryable<SAMSData.Section> sectionList = sm.GetSections(App.BusinessID);
            SAMSData.Section sec = new SAMSData.Section();
            sec.SectionID = 0;
            sec.SectionName = "All";

            List<SAMSData.Section> secLlist = sectionList.ToList();
            secLlist.Insert(0, sec);

            cmbProductCategory.ItemsSource = secLlist;
            cmbProductCategory.SelectedIndex = 0;
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            PopulateSales();
        }


        private void OnHyperlinkClick(Object sender, RoutedEventArgs e)
        {
            Sale rowData = ((Hyperlink)e.OriginalSource).DataContext as Sale;
            if (App.BillType == 1)
            {
                SalePageRetail1GST sPage = new SalePageRetail1GST();
                sPage.salesID = rowData.SalesID;
                sPage.ShowDialog();
            }
            else
            {
                SalePageRetail1GST sPage = new SalePageRetail1GST();
                sPage.salesID = rowData.SalesID;
                sPage.ShowDialog();
            }

        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnGetCustomers_Click(object sender, RoutedEventArgs e)
        {
            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportCustomerList(saleList1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);

            cu = null;
        }

        private void btnGetSaleDetails_Click(object sender, RoutedEventArgs e)
        {
            IQueryable<SaleDetailsView> saleList = sm.GetSaleDetails(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate).AddHours(23.90));

            
            //Get Purcahse
            IQueryable<StockSaleDetails> salelist1 = from p in saleList                           
                           group p by new { p.ProductName, p.BatchNumber, p.Size, p.MRP,p.SalePrice }
                               into pgrp
                        select new StockSaleDetails 
                               {
                                   ProductName=pgrp.Key.ProductName,
                                   Size=pgrp.Key.Size,
                                   MRP =pgrp.Key.MRP,
                                   SalePrice= pgrp.Key.SalePrice,
                                   Quantity =pgrp.Sum(x=>x.Quantity),
                                   Amount =pgrp.Sum(x=>x.Amount),
                                   Discount =pgrp.Sum(x=>x.DiscountAmount),
                                   Netamount =pgrp.Sum(x=>x.NetAmount)
                               };

            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportSaleDetailsList(salelist1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
            cu=null;
        }

        private void btnDelSaleDetails_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult cnf = MessageBox.Show("Are you sure to delete sale details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {
                foreach (SaleView s in attGrid.Items)
                {
                    if (s.MarkSelect == true)
                    {
                        sm.DeleteSale(s);
                    }
                }

                MessageBox.Show("Selected bills deleted");
                PopulateSales(); 

            }
        }

        private void btnExportData_Click(object sender, RoutedEventArgs e)
        {

            CommonUtilities cu = new CommonUtilities();
            var saleexport = saleList1.Where(x => !x.BillNumberPrefix.Contains("D-"));
            string msg = cu.ExportSaleList(saleexport, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
            cu = null;
        }

        private void btnPL_Click(object sender, RoutedEventArgs e)
        {
            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportPL(saleDetViewList, saleList, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult cnf = MessageBox.Show("Are you sure to reset sale details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {

                SAMSManager sm = new SAMSManager();
                SAMSData.Section s = sm.GetSection(Convert.ToInt32(cmbProductCategory.SelectedValue));
                try
                {
                    int billNo = 1;

                    try
                    {
                        billNo = Convert.ToInt32(txtBillNo.Text);
                    }
                    catch {
                        billNo = 1;
                    }
                    string prefix = s.BillPrefix;
                    sm.ResetBillNumbers(prefix, App.BusinessID,billNo);
                }
                catch
                {
                }
                sm = null;
            }
        }
        
        private void btnGetDelete_Click(object sender, RoutedEventArgs e)
        {
            PopulateSales(true);
        }

        private void btnGetSaleDetails1_Click(object sender, RoutedEventArgs e)
        {
            SalesReport w = new SalesReport();
            SAMSManager sm = new SAMSManager();

            w.saleData = saleDetViewList;
            w.Show();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
