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
    public partial class ReturnSalePageListRetail : Window
    {
        SAMSManager sm = new SAMSManager();
        List<ReturnSaleView> saleList;
        IQueryable<ReturnSale> saleList1;
        //List<SaleDetailsView> purchaseItemsList = new List<PurchseDetailsView>();
        public ReturnSalePageListRetail()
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
                btnDelSaleDetails.IsEnabled = false;             
            }
        }

        private void PopulateSales()
        {
           //saleList1 =    sm.GetSaleList(dtpFromDate.SelectedDate,  dtpToDate.SelectedDate, Convert.ToInt32(cmbProductCategory.SelectedValue), Convert.ToInt32(cmbBillType.SelectedValue));
            saleList1 = sm.GetReturnSaleList(dtpFromDate.SelectedDate, Convert.ToDateTime(dtpToDate.SelectedDate).AddHours(23.90), Convert.ToInt32(cmbProductCategory.SelectedValue), Convert.ToInt32(cmbBillType.SelectedValue), txtphone.Text.Trim());

            saleList = new List<ReturnSaleView>();

           foreach (ReturnSale x in saleList1)
           {
                ReturnSaleView s = new ReturnSaleView();

               s.TransactionDate = x.TransactionDate;
               s.BillNumber = x.BillNumber;
               s.BillNumberPrefix = x.BillNumberPrefix;
               s.SalesID = x.SalesID;
               s.SaleCategory = x.SaleCategory;
               s.CustomerID = x.CustomerID;
               s.CustomerName = x.CustomerName;
               s.BillType = x.BillType;
               s.Phone = x.Phone;
               s.Address = x.Address;
               s.BillAmount = x.BillAmount;
               s.Discount = x.Discount;
               s.DiscountAmount = x.DiscountAmount;
               s.NetAmount = x.NetAmount;
               s.MarkSelect = false;
               saleList.Add(s);
           }

           saleList = (from a in saleList
                       orderby a.SalesID descending
                       select a).ToList();


            attGrid.ItemsSource = saleList;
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
            ReturnSale rowData = ((Hyperlink)e.OriginalSource).DataContext as ReturnSale;
                ReturnSalePageRetail1GST sPage = new ReturnSalePageRetail1GST();
                sPage.salesID = rowData.SalesID;
                sPage.ShowDialog();
           

        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnGetCustomers_Click(object sender, RoutedEventArgs e)
        {
//            CommonUtilities cu = new CommonUtilities();
  //          string msg = cu.ExportCustomerList(saleList1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

    //        MessageBox.Show(msg);

      //      cu = null;
        }

        private void btnGetSaleDetails_Click(object sender, RoutedEventArgs e)
        {
            //IQueryable<ReturnSaleDetailsView> saleList = sm.GetSaleDetails(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate).AddHours(23.90));

            
            ////Get Purcahse
            //IQueryable<StockSaleDetails> salelist1 = from p in saleList                           
            //               group p by new { p.ProductName, p.BatchNumber, p.Size, p.MRP,p.SalePrice }
            //                   into pgrp
            //            select new StockSaleDetails 
            //                   {
            //                       ProductName=pgrp.Key.ProductName,
            //                       Size=pgrp.Key.Size,
            //                       MRP =pgrp.Key.MRP,
            //                       SalePrice= pgrp.Key.SalePrice,
            //                       Quantity =pgrp.Sum(x=>x.Quantity),
            //                       Amount =pgrp.Sum(x=>x.Amount),
            //                       Discount =pgrp.Sum(x=>x.DiscountAmount),
            //                       Netamount =pgrp.Sum(x=>x.NetAmount)
            //                   };

            //CommonUtilities cu = new CommonUtilities();
            //string msg = cu.ExportSaleDetailsList(salelist1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            //MessageBox.Show(msg);
            //cu=null;
        }

      
        private void btnExportData_Click(object sender, RoutedEventArgs e)
        {

            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportReturnSaleList(saleList1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
            cu = null;
        }

        private void btnDelSaleDetails_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult cnf = MessageBox.Show("Are you sure to delete return sale details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {
                foreach (ReturnSaleView s in attGrid.Items)
                {
                    if (s.MarkSelect == true)
                    {
                        sm.DeleteReturnSale(s);
                    }
                }

                MessageBox.Show("Selected bills deleted");
                PopulateSales();

            }
        }
    }
}
