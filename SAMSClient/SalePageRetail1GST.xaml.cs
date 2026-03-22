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
using System.Data.Objects.DataClasses;
using SAMSData;
using System.Diagnostics;
using System.IO;

namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for SalePage.xaml
    /// </summary>
    public partial class SalePageRetail1GST : Window
    {
        public int salesID = 0;
        int sno = 0;
        List<SaleDetailsView> saleItemsList = new List<SaleDetailsView>();
        List<PurchaseDetail> pdList ;
        public SalePageRetail1GST()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSections();
            PopulateCustomers();
            dtpTransactionDate.SelectedDate = DateTime.Now;
            PopulateBillNumber();
            PopulateBillTypes();
            SetBillType();
            btnPrint.IsEnabled = false;

            if (App.SizeLabel != "")
            {
                lblSize.Text = App.SizeLabel;
                attGrid.Columns[5].Header = App.SizeLabel;
            }
            if (salesID > 0)
            {
                PopulateSaleDetails(salesID);

                if (App.UserLevel < 9)
                {
                    btnSave.IsEnabled = false;
                    btnAdd.IsEnabled = false;
                }
                
            }

            if (App.UserLevel < 9)
            {
                PPPanel.Visibility = Visibility.Hidden;
            }
            else
            {
                PPPanel.Visibility = Visibility.Visible;
            }
            txtBarcode.Focus();
        }

        #region Private Methods
       

        private void PopulateBillTypes()
        {
            var billTypeList = new[] { new { id = 1, BillType = "CASH" }, new { id = 2, BillType = "CREDIT" }, new { id = 3, BillType = "SWIPE" }, new { id = 4, BillType = "PAYTM" }, new { id = 5, BillType = "GOOGLEPAY" }, new { id = 6, BillType = "PHONEPE" } };
            cmbBillType.ItemsSource = billTypeList;
            cmbBillType.SelectedIndex = 0;
        }

        private void SetBillType()
        {
            if (Convert.ToInt32(cmbBillType.SelectedValue)  !=2)
            {
                cmbCustomers.Visibility = Visibility.Hidden;
                txtCustomer.Visibility = Visibility.Visible;
            }
            else
            {
                txtCustomer.Visibility = Visibility.Hidden;
                cmbCustomers.Visibility = Visibility.Visible;
            }

        }

        private void PopulateBillNumber()
        {
            SAMSManager sm = new SAMSManager();
            SAMSData.Section s = sm.GetSection(Convert.ToInt32( cmbProductCategory.SelectedValue));
            try
            {
                 txtbillPrefix.Text = s.BillPrefix;
                //txtbillPrefix.Text = "TP19";
                txtbillNo.Text = sm.GetNextBillNumber(txtbillPrefix.Text, App.BusinessID).ToString();
            }
            catch
            {
            }
            sm = null;
        }

        private void PopulateSections()
        {
            SAMSManager sm = new SAMSManager();
            cmbProductCategory.ItemsSource = sm.GetSections(App.BusinessID);
            cmbProductCategory.SelectedIndex = 0;
            sm = null;
        }

        private void PopulateCustomers()
        {
            SAMSManager sm = new SAMSManager();
            cmbCustomers.ItemsSource = sm.GetLedgers(App.CustomerLedgerGroup,App.BusinessID );
            cmbCustomers.SelectedIndex = -1;
            sm = null;
        }

        private void Populateproducts(int sectionID)
        {
            SAMSManager sm = new SAMSManager();
            cmbProduct.ItemsSource = sm.GetProducts(sectionID);
            cmbProduct.SelectedIndex = -1;
            sm = null;
        }

        #endregion

        private void cmbProductCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (salesID == 0)
            {
                PopulateBillNumber();

                try
                {
                    if (cmbProductCategory.SelectedIndex > -1)
                    {
                        Populateproducts(Convert.ToInt32(cmbProductCategory.SelectedValue));
                    }
                }
                catch
                {
                }
            }
        }

        private void cmbBillType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SetBillType();
            
        }

        private void cmbCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                SAMSManager sm = new SAMSManager();
                Ledger item = sm.GetLedger(Convert.ToInt32(cmbCustomers.SelectedValue));

                txtCustomer.Text = item.LedgerName;
                txtAddress.Text = item.Address;
                txtplace.Text = item.Place;
                txtphone.Text = item.Phone1;

                sm = null;
            }
            catch
            {
            }
        }

        private void txtBarcode_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }



        private void cmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (txtBarcode.Text == "")
                {
                    SAMSManager sm = new SAMSManager();
                    IQueryable<PurchaseDetail> itemList = sm.GetProductDetails(Convert.ToInt32(cmbProduct.SelectedValue));
                    int productID = Convert.ToInt32(cmbProduct.SelectedValue);

                    var sizeList = (from m in itemList
                                    where m.ProductID == productID
                                    select new { SizeName = m.Size }).Distinct();



                    cmbSize.ItemsSource = sizeList;

                    cmbSize.SelectedIndex = 0;
                    if (txtQuantity.Text == "")
                        txtQuantity.Text = "1";

                    Product pd = sm.GetProduct(productID);

                    try
                    {
                      //  txtItemTax.Text = pd.ProductTax.ToString();
                       // txtItemCGSTTax.Text = pd.CGST.ToString();
                       // txtItemSGSTTax.Text = pd.SGST.ToString();
                        //txtItemHSN.Text = pd.HSN;
                        GetProductTax(pd, 0);
                    }
                    catch
                    {
                        txtItemTax.Text = "0";
                    }

                    if (productID == 0)
                    {
                        cmbModel.Text = "";
                        cmbSalePrice.Text = "";
                    }

                    //GetAvailableStockQuantity();
                    sm = null;
                }
            }
            catch
            {
            }

        }

        private void cmbModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (txtBarcode.Text == "")
                {

                    SAMSManager sm = new SAMSManager();
                    IQueryable<PurchaseDetail> itemList = sm.GetProductDetails(Convert.ToInt32(cmbProduct.SelectedValue));
                    int productID = Convert.ToInt32(cmbProduct.SelectedValue);
                    double MRP = Convert.ToDouble(cmbModel.SelectedValue);
                    string size = cmbSize.SelectedValue.ToString();
                    var saleList = (from m in itemList
                                    where m.ProductID == productID && m.MRP == MRP && m.Size == size
                                    select new { SalePrice = m.SalePrice }).Distinct();

                    cmbSalePrice.ItemsSource = saleList;
                    cmbSalePrice.SelectedIndex = 0;
                    //GetAvailableStockQuantity();
                    sm = null;
                }
            }
            catch
            {
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddProduct();

        }

        private void AddProduct()
        {
            string valMessage = ValidateSaleItemEntry();

            if (valMessage == "")
            {

                SaleDetailsView sdv = GetProductItemDetails();
                AddProductItem(sdv);
                ClearProducEntry();

            }
            else
            {
                MessageBox.Show(valMessage);
                txtBarcode.Focus();
            }
        }

        private void GetAvailableStockQuantity()
        {
            SAMSManager sm = new SAMSManager();
            try
            {
                double? availableQty = sm.GetStockAvailability(Convert.ToInt32(cmbProduct.SelectedValue), cmbModel.Text, cmbSize.Text);
                int productID=Convert.ToInt32(cmbProduct.SelectedValue);
                string pmodel=cmbModel.Text;
                string psize = cmbSize.Text;
                 double? saleQty1 =0;
                try
                {
                    saleQty1 = (from s in saleItemsList
                                        where s.ProductID == productID && s.BatchNumber == pmodel && s.Size == psize
                                        select s.Quantity).Sum();
                }catch
                {
                    saleQty1 = 0;
                }

                availableQty -= saleQty1;
                txtStockAvailable.Text = availableQty.ToString();
            }
            catch
            {
                txtStockAvailable.Text = "0";
            }
            sm = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int sno = Convert.ToInt32(attGrid.SelectedValue);

                if (sno > 0)
                {
                    MessageBoxResult cnf = MessageBox.Show("Are you sure to delete selected item?", "Delete confirmation", MessageBoxButton.YesNo);

                    if (cnf == MessageBoxResult.Yes)
                    {
                        DeleteProductItem(sno);

                    }
                }
                else
                    MessageBox.Show("Please select item to delete");
            }
            catch
            {
            }
        }

        private void DeleteProductItem(int sno)
        {

            List<SaleDetailsView> tempList = saleItemsList;

            saleItemsList = new List<SaleDetailsView>();

            int cnt = 1;
            foreach (SaleDetailsView p in tempList)
            {
                if (p.Sno != sno)
                {
                    p.Sno = cnt;
                    saleItemsList.Add(p);
                    cnt++;
                }

            }
            attGrid.ItemsSource = saleItemsList;

            //Product category disabling, in singel purchase 
            //should not allow differnt products from differnt categories

            CalculateInvoiceDetails();
            ClearProducEntry();
            btnDelete.IsEnabled = false;

            int itemscnt = saleItemsList.Count();
            if (itemscnt == 0)
                cmbProductCategory.IsEnabled = true;
        }

        private void CalculateInvoiceDetails()
        {

            double totTaxAmount = 0, totAmount = 0, discountAmount = 0, cgstValue = 0, sgstValue = 0, billDiscount=0;

            try
            {
                totTaxAmount = Convert.ToDouble(saleItemsList.Sum(m => m.TaxAmount));
                txtTotTaxAmount.Text = totTaxAmount.ToString();
                cgstValue = Convert.ToDouble(saleItemsList.Sum(m => m.CGSTValue));
                txtTotCGSTAmount.Text = cgstValue.ToString();
                sgstValue = Convert.ToDouble(saleItemsList.Sum(m => m.SGSTValue));
                txtTotSGSTAmount.Text = sgstValue.ToString();  
            }
            catch
            {
                totTaxAmount = 0;
            }

            try
            {
                txtTotDiscount.Text = saleItemsList.Sum(m => m.DiscountAmount).ToString();
                discountAmount = Convert.ToDouble(txtTotDiscount.Text);
                billDiscount = Convert.ToDouble(txtTotBillDiscount.Text);
            }
            catch
            {
                discountAmount = 0;
                billDiscount = 0;
            }

            try
            {
                txtTotalAmount.Text = saleItemsList.Sum(m => m.Amount).ToString();
                totAmount =Convert.ToDouble( saleItemsList.Sum(m => m.NetAmount));
                
                txtNetAmount.Text = (totAmount - billDiscount).ToString();
            }
            catch
            {
                totAmount = 0;
            }
            
            //if (App.SaleTaxType == 2)
            //{
            //    totTaxAmount = Math.Round(Convert.ToDouble(totAmount * App.Tax / (100 + App.Tax)));
            //    txtTotTaxAmount.Text = totTaxAmount.ToString();
            //    txtNetAmount.Text = totAmount.ToString();
            //}
            //else
            //{
            //    totTaxAmount = Math.Round(Convert.ToDouble(totAmount * App.Tax / 100));
            //    txtTotTaxAmount.Text = totTaxAmount.ToString();
            //    txtNetAmount.Text = (totAmount+ totTaxAmount).ToString();
            //}
            
        }


        private void ClearProducEntry()
        {
            sno = 0;
            cmbProduct.SelectedIndex = -1;
            cmbModel.Text = "";
            txtQuantity.Text = "";
            cmbSalePrice.Text = "";
            txtSalePrice.Text = "";
            cmbSize.Text = "";            
            txtBarcode.Text = "";
            txtSaleDetailsID.Text = "0";
            txtDesc.Text ="";
            txtIME.Text = "";
            txtItemTax.Text = "0";
            txtDiscount.Text = "";
            txtDiscountAmount.Text = "";
            
            
            btnDelete.IsEnabled = false;
            txtBarcode.Focus();
        }

        private void AddProductItem(SaleDetailsView pdv)
        {
            if (sno != 0)
            {
                SaleDetailsView sd = (from p in saleItemsList
                           where p.Sno == sno 
                           select p).FirstOrDefault();

                if (pdv.ProductName != sd.ProductName || pdv.Size!=sd.Size)
                    sno = 0;
            }


            if (sno == 0)
            {
                int cnt = (from p in saleItemsList
                           where p.ProductID == pdv.ProductID && p.MRP == pdv.MRP && p.Size == pdv.Size && p.SalePrice==pdv.SalePrice
                           select p).Count();

                if (cnt > 0)
                {
                    //MessageBoxResult cnf = MessageBox.Show("Item details already added to the list, do you want to overwrite enty?", "Update confirmation", MessageBoxButton.YesNo);

                    if (true) //(cnf == MessageBoxResult.Yes)
                    {
                        List<SaleDetailsView> tempList = saleItemsList;

                        saleItemsList = new List<SaleDetailsView>();
                        bool isupdated = false;
                        foreach (SaleDetailsView p in tempList)
                        {
                            if (p.ProductID == pdv.ProductID && p.MRP == pdv.MRP && p.Size == pdv.Size && p.SalePrice == pdv.SalePrice && isupdated == false)
                            {
                                pdv.Sno = p.Sno;
                                pdv.Quantity = pdv.Quantity + p.Quantity;
                                pdv.Amount = pdv.Amount + p.Amount;
                                pdv.NetAmount += p.NetAmount;
                                pdv.TaxAmount += p.TaxAmount;
                                pdv.CGSTValue += p.CGSTValue;
                                pdv.SGSTValue += p.SGSTValue;
                                pdv.DiscountAmount += p.DiscountAmount;

                                saleItemsList.Add(pdv);
                                isupdated = true;
                            }
                            else
                                saleItemsList.Add(p);
                        }
                        attGrid.ItemsSource = saleItemsList;

                        //Product category disabling, in singel purchase 
                        //should not allow differnt products from differnt categories
                        cmbProductCategory.IsEnabled = false;

                        CalculateInvoiceDetails();
                        ClearProducEntry();

                    }
                    else
                    {
                        List<SaleDetailsView> tempList = saleItemsList;

                        saleItemsList = new List<SaleDetailsView>();

                        int Snocnt = 1;
                        foreach (SaleDetailsView p in tempList)
                        {
                            pdv.Sno = Snocnt;
                            saleItemsList.Add(p);
                            Snocnt++;
                        }
                        pdv.Sno = Snocnt;
                        saleItemsList.Add(pdv);
                        attGrid.ItemsSource = saleItemsList;

                        //Product category disabling, in singel purchase 
                        //should not allow differnt products from differnt categories
                        cmbProductCategory.IsEnabled = false;

                        CalculateInvoiceDetails();
                        ClearProducEntry();
                    }
                }
                else
                {

                    List<SaleDetailsView> tempList = saleItemsList;

                    saleItemsList = new List<SaleDetailsView>();

                    int Snocnt = 1;
                    foreach (SaleDetailsView p in tempList)
                    {
                        pdv.Sno = Snocnt;
                        saleItemsList.Add(p);
                        Snocnt++;
                    }
                    pdv.Sno = Snocnt;
                    saleItemsList.Add(pdv);
                    attGrid.ItemsSource = saleItemsList;

                    //Product category disabling, in singel purchase 
                    //should not allow differnt products from differnt categories
                    cmbProductCategory.IsEnabled = false;

                    CalculateInvoiceDetails();
                    ClearProducEntry();

                }
            }
            else
            {
                List<SaleDetailsView> tempList = saleItemsList;

                saleItemsList = new List<SaleDetailsView>();

                foreach (SaleDetailsView p in tempList)
                {
                    if (p.Sno== sno)
                    {
                        pdv.Sno = p.Sno;
                        saleItemsList.Add(pdv);
                    }
                    else
                        saleItemsList.Add(p);
                }
                attGrid.ItemsSource = saleItemsList;

                //Product category disabling, in singel purchase 
                //should not allow differnt products from differnt categories
                cmbProductCategory.IsEnabled = false;

                CalculateInvoiceDetails();
                ClearProducEntry();

            }
        }


        private SaleDetailsView GetProductItemDetails()
        {
            SaleDetailsView pdv = new SaleDetailsView();
            try
            {
                pdv.ProductID = Convert.ToInt32(cmbProduct.SelectedValue);
            }
            catch { }
            pdv.ProductName = cmbProduct.Text;
            try
            {
                pdv.MRP = Convert.ToDouble(cmbModel.Text);
            }
            catch
            {
                pdv.MRP = 0;
            }
            pdv.Quantity = Convert.ToDouble(txtQuantity.Text);
            pdv.BarCode = txtBarcode.Text; 
            try
            {
                pdv.SalePrice = Convert.ToDouble(cmbSalePrice.Text);
            }
            catch
            {
                pdv.SalePrice = 0;
            }
            pdv.Size = cmbSize.Text ;
            pdv.HSN = txtItemHSN.Text;
            pdv.SalePrice = Convert.ToDouble(cmbSalePrice.Text);
            pdv.Amount = Convert.ToDouble((pdv.Quantity * pdv.SalePrice));

            try
            {
                if (txtDiscount.Text != "")
                {
                    double perVal = 0;
                    if (txtDesc.Text.Contains('%'))
                    {
                        try
                        {
                            perVal = Convert.ToDouble(txtDesc.Text.Replace('%', ' '));

                            pdv.Discount = perVal;
                            pdv.DiscountAmount = Convert.ToDouble(txtDiscount.Text);
                        }
                        catch
                        {
                            pdv.Discount = 0;
                            pdv.DiscountAmount = 0;
                        }


                    }
                    else
                    {
                        try
                        {
                            pdv.Discount = perVal;
                            pdv.DiscountAmount = Convert.ToDouble(txtDiscount.Text);
                        }
                        catch
                        {
                            pdv.Discount = 0;
                            pdv.DiscountAmount = 0;
                        }

                    }
                }
                else
                {
                    pdv.Discount = 0;
                    pdv.DiscountAmount = 0;
                }
            }
            catch
            {
                pdv.Discount = 0;
                pdv.DiscountAmount = 0;
            }


         

            try
            {
                //if (!App.UseAmountPricing)
                //{
                //    pdv.CGST = Convert.ToDouble(txtItemCGSTTax.Text);
                //    pdv.SGST = Convert.ToDouble(txtItemSGSTTax.Text);                  
                //}
                //else
                //{
                //    //if (pdv.SalePrice >= App.TaxAmountLimitValue)
                //    //{
                //    //    pdv.CGST = App.AmountLimitMaxTax;
                //    //    pdv.SGST = Convert.ToDouble(txtItemSGSTTax.Text);
                //    //}
                //    //else
                //    //{

                //    //}
                //}

                pdv.CGST = Convert.ToDouble(txtItemCGSTTax.Text);
                pdv.SGST = Convert.ToDouble(txtItemSGSTTax.Text);     
                pdv.Tax = pdv.CGST + pdv.SGST;

            }
            catch
            {
                pdv.Tax = 0;
            }

            try
            {
                //Calculate tax 1. is it included in the item price 2. extra apply from item price                

                double saleAmt = Convert.ToDouble(pdv.Amount - pdv.DiscountAmount);


                if (App.SaleTaxType == 1)
                {
                    if (pdv.Tax != 0)
                    {
                        pdv.TaxAmount = Math.Round(Convert.ToDouble(saleAmt * pdv.Tax / (100 + pdv.Tax)), 2);
                        pdv.CGSTValue = Math.Round(Convert.ToDouble(((pdv.TaxAmount / pdv.Tax) * pdv.CGST)), 2);
                        pdv.SGSTValue = Math.Round(Convert.ToDouble(((pdv.TaxAmount / pdv.Tax) * pdv.SGST)), 2);
                    }
                    else
                    {
                        pdv.TaxAmount = 0;
                        pdv.CGSTValue = 0;
                        pdv.SGSTValue = 0;
                    }
                    double totalSaleValue = Convert.ToDouble(pdv.Amount  - pdv.TaxAmount);
                    pdv.SalePrice = Math.Round(totalSaleValue / pdv.Quantity , 2);
                    pdv.NetAmount = pdv.Amount - pdv.DiscountAmount;
                    pdv.Amount =  Convert.ToDouble(saleAmt - pdv.TaxAmount);
                }
                else
                {
                    if (pdv.Tax !=0)
                    { 
                    pdv.TaxAmount = Math.Round(Convert.ToDouble(saleAmt * pdv.Tax / 100), 2);
                   // pdv.Amount = Convert.ToDouble(pdv.Amount + pdv.TaxAmount);
                    pdv.CGSTValue = Math.Round(Convert.ToDouble(((pdv.TaxAmount / pdv.Tax) * pdv.CGST)), 2);
                    pdv.SGSTValue = Math.Round(Convert.ToDouble(((pdv.TaxAmount / pdv.Tax) * pdv.SGST)), 2);
                    }
                    else
                    {
                        pdv.TaxAmount = 0;
                        pdv.CGSTValue = 0;
                        pdv.SGSTValue = 0;
                    }

                    pdv.NetAmount = pdv.Amount - pdv.DiscountAmount;
                
                }

            }
            catch
            {
                pdv.TaxAmount = 0;
                pdv.CGSTValue = 0;
                pdv.SGSTValue = 0;
            }

            try
            {
                pdv.SaleDetailsID = Convert.ToInt32(txtSaleDetailsID.Text);
            }
            catch
            {
            }
            pdv.SerialNumber = txtDesc.Text;
            pdv.IDNumber = txtBarcode.Text;
            try
            {
                pdv.PurchasePrice = Convert.ToDouble(lblPurPriceValue.Text);
            }
            catch
            {
            }
           
            //pdv. = txtBarcode.Text;

            
            return pdv;
        }


        private string ValidateSaleItemEntry()
        {
            string errMsg = "";

            //Verfiy mandatory validation, product select, purchase price, quantity
            try
            {
                if ( Convert.ToDouble(txtQuantity.Text) == 0)
                {
                    errMsg = "Please select/enter valid values";
                }
                else
                {
                    //double availQty = 0, saleQty=0;
                    //try
                    //{
                    //    availQty = Convert.ToDouble(txtStockAvailable.Text);
                    //}
                    //catch
                    //{
                    //    availQty = 0;
                    //}

                    //try
                    //{
                    //    saleQty =Convert.ToDouble(txtQuantity.Text) ;
                    //}
                    //catch 
                    //{
                    //    saleQty=0;
                    //}

                    //if (saleQty > availQty)
                    //    errMsg = "Stock not availble";                    
                }
            }
            catch
            {
                errMsg = "Please select/enter valid values";
            }

            return errMsg;
        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                int sno = Convert.ToInt32(attGrid.SelectedValue);

                //PurchseDetailsView pdv = (from p in purchaseItemsList
                //                         where p.Sno == sno
                //                         select p).FirstOrDefault();

                SaleDetailsView pdv = saleItemsList.Find(m => m.Sno == sno);

                SetProductItemData(pdv);
                btnDelete.IsEnabled = true;

            }
            catch
            {
            }
        }

        private void GetProductAllData()
        {
            try
            {
                SAMSManager sm = new SAMSManager();
                IQueryable<PurchaseDetail> itemList = sm.GetProductDetails(Convert.ToInt32(cmbProduct.SelectedValue));
                int productID = Convert.ToInt32(cmbProduct.SelectedValue);

                var sizeList = (from m in itemList
                                where m.ProductID == productID
                                select new { SizeName = m.Size }).Distinct();

                cmbSize.ItemsSource = sizeList;

                //cmbSize.SelectedIndex = 0;

                var MRPList = (from m in itemList
                                where m.ProductID == productID
                                select new { MRP = m.MRP }).Distinct();

                cmbModel.ItemsSource = sizeList;

                //cmbSize.SelectedIndex = 0;

                var saleList = (from m in itemList
                                where m.ProductID == productID
                                select new { SalePrice = m.SalePrice }).Distinct();

                cmbSalePrice.ItemsSource = sizeList;

                //cmbSize.SelectedIndex = 0;


                //Product pd = sm.GetProduct(productID);
                //txtItemTax.Text = pd.ProductTax.ToString();

                //GetAvailableStockQuantity();
                sm = null;
            }
            catch
            {
            }
        }

        private void SetProductItemData(SaleDetailsView pdv)
        {
            sno = pdv.Sno;
            txtBarcode.Text = pdv.BarCode;
            cmbProduct.SelectedValue = pdv.ProductID;

            if (txtBarcode.Text != "")
                GetProductData();
            else
            {
                GetProductAllData();
                GetProductAllData();
            }
            
            //cmbProduct.Text=pdv.ProductName = ;
            cmbModel.Text = pdv.MRP.ToString();            
            txtQuantity.Text = pdv.Quantity.ToString();
            if (App.SaleTaxType == 1)
            {
                double taxAmt = Convert.ToDouble( pdv.TaxAmount / pdv.Quantity);

                cmbSalePrice.Text = Math.Round( pdv.SalePrice+ taxAmt).ToString();
                txtSalePrice.Text = Math.Round(pdv.SalePrice + taxAmt).ToString();
            }
            else
            {
                cmbSalePrice.Text = pdv.SalePrice.ToString();
                txtSalePrice.Text = pdv.SalePrice.ToString();
            }
            cmbSize.Text = pdv.Size;
            txtDiscount.Text = pdv.DiscountAmount.ToString();
            txtIME.Text = pdv.IDNumber;
            //txtDesc.Text = pdv.SerialNumber;
            try
            {
                txtSaleDetailsID.Text = pdv.SaleDetailsID.ToString();
            }
            catch
            {
                txtSaleDetailsID.Text = "0";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SAMSManager sm = new SAMSManager();
            string validateMsg = ValidateSaleEntry();
            if (validateMsg != "")
            {
                MessageBox.Show(validateMsg);
            }
            else
            {
                Sale saleData = GetSalesData();

                if (salesID > 0)
                {
                    saleData.SalesID = salesID;
                    sm.UpdateSale (saleData);
                    MessageBox.Show("Sale entry data updated");
                    PopulateSaleDetails(salesID);
                    
                }
                else
                {
                    try
                    {

                        sm.SaveSale(saleData);
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    if (saleData.SalesID  > 0)
                    {
                        MessageBox.Show("Sales entry data saved");
                        salesID = saleData.SalesID ;
                        PopulateSaleDetails(salesID);
                        //btnSave.IsEnabled = false;
                    }
                }
            }
            sm = null;
        }

        private Sale GetSalesData()
        {
            Sale saleData = new Sale();
            //SAMSData.Section sec = new SAMSData.Section();
            //Ledger vendor = new Ledger();
            //pur.Section = sec;
            saleData.BusinessID = App.BusinessID;
            saleData.SectionID = Convert.ToInt32(cmbProductCategory.SelectedValue);
            try
            {
                saleData.CustomerID = Convert.ToInt32(cmbCustomers.SelectedValue);
            }
            catch
            {
                //   saleData.CustomerID = null;
            }


            saleData.CustomerName = txtCustomer.Text;
            saleData.Address = txtAddress.Text;
            saleData.Place = txtplace.Text;
            saleData.Phone = txtphone.Text;

            saleData.BillType = Convert.ToInt32(cmbBillType.SelectedValue);
            if (saleData.BillType !=2)
            {
                saleData.CustomerID = null;
            }
            else
            {
                saleData.CustomerName = cmbCustomers.Text;
            }
            saleData.BillNumberPrefix = txtbillPrefix.Text;
            saleData.BillNumber = Convert.ToInt32(txtbillNo.Text);
            saleData.TransactionDate = Convert.ToDateTime(dtpTransactionDate.SelectedDate );
            saleData.ManualBillNumber = txtManulaBillNo.Text;

            //try
            //{
                
            //    saleData.DiscountAmount = Convert.ToDouble(txtDiscount.Text);
            //}
            //catch
            //{
            //    saleData.DiscountAmount = 0;
            //}


            try
            {
                saleData.CGSTValue = Convert.ToDouble(txtTotCGSTAmount.Text);
                saleData.SGSTValue = Convert.ToDouble(txtTotSGSTAmount.Text);
                saleData.TaxAmount = Convert.ToDouble(txtTotTaxAmount.Text);
            }
            catch
            {
                saleData.TaxAmount = 0;
                saleData.CGSTValue = 0;
                saleData.SGSTValue = 0;
            }


            try
            {
                saleData.DiscountAmount = Convert.ToDouble(txtTotDiscount.Text);
            }
            catch
            {
                saleData.DiscountAmount = 0;
            }

            saleData.BillAmount = Convert.ToDouble(txtTotalAmount.Text);
            saleData.NetAmount = Convert.ToDouble(txtNetAmount.Text);
            try
            {
                saleData.OtherCharges1 = Convert.ToDouble(txtTotBillDiscount.Text);
            }
            catch
            {
                saleData.OtherCharges1 = 0;
            }
                saleData.SaleCategory = txtSaleCode.Text;

            var pdList = new EntityCollection<SaleDetail>();

            foreach (SaleDetailsView p in saleItemsList)
            {
                SaleDetail pitem = new SaleDetail();
                pitem.SaleDetailsID = p.SaleDetailsID;
                if (p.ProductID != 0)
                    pitem.ProductID = p.ProductID;
                
                pitem.BatchNumber = p.BatchNumber;
                pitem.MRP = p.MRP;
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

                //                    pitem.BarCode = p.BarCode;
                pitem.SerialNumber = p.SerialNumber;
                pitem.IDNumber = p.IDNumber;
                pitem.Discount = p.Discount;
                pitem.DiscountAmount = p.DiscountAmount;
                pitem.ProductName = p.ProductName;
                pitem.PurchasePrice = p.PurchasePrice;

                pdList.Add(pitem);
            }

            saleData.SaleDetails = pdList;
            return saleData;
        }

        private string ValidateSaleEntry()
        {
            SAMSManager sm = new SAMSManager();
            string msg = "";
            if (txtCustomer.Text.Trim()=="")
              txtCustomer.Text = txtbillPrefix.Text +"/"+ txtbillNo.Text;
            if (txtCustomer.Text.Trim()  == "")
                msg = "Please enter customer details";
            else
                if (saleItemsList.Count() == 0)
                        msg = "Sales details not entered, please add products to the list";

                    else
                    {
                        //if (salesID  == 0)
                        //{
                        //    Purchase pur = sm.GetPurchase(txtInvoiceNumber.Text, Convert.ToInt32(cmbVendors.SelectedValue));
                        //    if (pur != null)
                        //    {
                        //        msg = "Purchase details already exists for selected vendor and Invoice number";
                        //    }
                        //}

                    }

            sm = null;

            return msg;
        }


        private void btnClear_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult cnf = MessageBox.Show("Are you sure to clear sale details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {
                ClearSaleDetails();
                btnSave.IsEnabled = true;
                btnAdd.IsEnabled = true;
            }
        }

        private void ClearSaleDetails()
        {
            cmbCustomers.SelectedIndex = -1;            
            txtTotTaxAmount.Text = "0";
            txtDiscount.Text = "0";
            txtTotalAmount.Text = "0";
            txtNetAmount.Text = "0";
            saleItemsList = new List<SaleDetailsView>();
            salesID  = 0;
            attGrid.ItemsSource = saleItemsList;
            txtCustomer.Text = "";
            txtAddress.Text = "";
            txtplace.Text = "";
            txtphone.Text = "";
            txtTotCGSTAmount.Text = "0";
            txtTotSGSTAmount.Text = "0";
            txtTotBillDiscount.Text = "0";
            txtTotDiscount.Text = "0";
            btnPrint.IsEnabled = false;

            PopulateBillNumber();            
            if (Convert.ToInt32(cmbBillType.SelectedValue) == 1)
            {
                txtCustomer.Text = txtbillNo.Text;
                txtBarcode.Focus();
            }
        }


        public void PopulateSaleDetails(int saleID)
        {
            SAMSManager sm = new SAMSManager();
            Sale pur = sm.GetSale(saleID);

            cmbProductCategory.SelectedValue = pur.SectionID;
            cmbBillType.SelectedValue = pur.BillType;
            if (pur.BillType == 2)
            {                
                cmbCustomers.SelectedValue = pur.CustomerID;
                cmbCustomers.Visibility = Visibility.Visible;
                txtCustomer.Visibility = Visibility.Hidden;
            }
            else
            {
                cmbCustomers.Visibility = Visibility.Hidden;
                txtCustomer.Visibility = Visibility.Visible;                
            }
            txtSaleCode.Text = pur.SaleCategory;
            txtCustomer.Text = pur.CustomerName;
            txtAddress.Text = pur.Address;
            txtphone.Text = pur.Phone;
            txtplace.Text = pur.Place;
            dtpTransactionDate.SelectedDate = pur.TransactionDate;
            txtbillNo.Text = pur.BillNumber.ToString();
            txtbillPrefix.Text = pur.BillNumberPrefix;
            txtManulaBillNo.Text = pur.ManualBillNumber;
            Populateproducts(pur.SectionID);
            
            try
            {
                txtTotDiscount.Text = pur.DiscountAmount.ToString();
            }
            catch
            {
                txtTotDiscount.Text = "0";
            }

            try
            {
                txtTotCGSTAmount.Text = pur.CGSTValue.ToString();
                txtTotSGSTAmount.Text = pur.SGSTValue.ToString();
                txtTotTaxAmount.Text = pur.TaxAmount.ToString();
            }
            catch
            {
                txtTotTaxAmount.Text = "0";
            }

            try
            {
                txtTotalAmount.Text = pur.BillAmount.ToString();
            }
            catch
            {
                txtTotalAmount.Text = "0";
            }

            try
            {
                txtNetAmount.Text = pur.NetAmount.ToString();
            }
            catch
            {
                txtNetAmount.Text = "0";
            }
            try
            {
                txtTotBillDiscount.Text = pur.OtherCharges1.ToString();
            }
            catch
            {
                txtTotBillDiscount.Text = "0";
            }

            //var pdList = new EntityCollection<PurchaseDetail>();
            saleItemsList = new List<SaleDetailsView>();
            int sno = 1;
            foreach (SaleDetail  pitem in pur.SaleDetails)
            {
                SaleDetailsView p = new SaleDetailsView();
                p.Sno = sno++;
                p.ProductID = pitem.ProductID;
                Product pd = sm.GetProduct(p.ProductID);
                p.SaleDetailsID = pitem.SaleDetailsID;
                if (pitem.ProductName != null)
                    p.ProductName = pitem.ProductName;
                else
                    p.ProductName = pd.ProductName;
                p.MRP = pitem.MRP;
                p.BatchNumber = pitem.BatchNumber;                
                p.Quantity = pitem.Quantity;
                p.SalePrice = pitem.SalePrice;
              
                p.Size = pitem.Size;
                p.SerialNumber = pitem.SerialNumber;
                p.IDNumber = pitem.IDNumber;
                p.HSN = pd.HSN;
                
                try
                {
                    p.Amount = Convert.ToDouble( pitem.Amount);
                    p.NetAmount = pitem.NetAmount;
                    p.CGST = pitem.SGST;
                    p.CGSTValue = pitem.CGSTValue;
                    p.SGST = pitem.SGST;
                    p.SGSTValue = pitem.SGSTValue;
                    p.Tax = pitem.Tax;
                }
                catch
                {
                    p.Tax = 0;
                }
                try
                {
                    p.TaxAmount = pitem.TaxAmount;
                }
                catch
                {
                    p.TaxAmount = 0;
                }
                try
                {
                    p.Discount  = pitem.Discount ;
                }
                catch
                {
                    p.Discount = 0;
                }
                try
                {
                    p.Discount = pitem.Discount;
                    p.DiscountAmount = pitem.DiscountAmount;
                }
                catch
                {
                    p.DiscountAmount = 0;
                }

                try
                {
                    p.PurchasePrice= pitem.PurchasePrice;
                  
                }
                catch
                {
                    p.PurchasePrice = 0;
                }


                //p.BarCode = pitem.BarCode;

                p.Amount = p.Amount;

                p.NetAmount = p.NetAmount;

                
                    // Convert.ToDouble((p.Quantity * p.SalePrice) + p.TaxAmount);
                saleItemsList.Add(p);
            }

            attGrid.ItemsSource = saleItemsList;
            sm = null;
            btnPrint.IsEnabled = true;
        }

        private void cmbSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                SAMSManager sm = new SAMSManager();
                IQueryable<PurchaseDetail> itemList = sm.GetProductDetails(Convert.ToInt32(cmbProduct.SelectedValue));
                int productID = Convert.ToInt32(cmbProduct.SelectedValue);

                string size= cmbSize.SelectedValue.ToString();

                var MRPList = (from m in itemList
                                where m.ProductID == productID && m.Size==size
                                select new { MRP = m.MRP}).Distinct();



                cmbModel.ItemsSource = MRPList;

                cmbModel.SelectedIndex = 0;

            }catch
            {
            }

            //GetAvailableStockQuantity();
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (App.BillType == 100)
            {
                GeneratePrintFile();
                Process.Start(Environment.CurrentDirectory + @"\prt.bat", "FBILL.TXT");
            }
            //else
            //    if (App.BillType == 2)
            //{
            //    GeneratePrintFile1();
            //    Process.Start(Environment.CurrentDirectory + @"\prt.bat", "FBILL.TXT");
            //}
            else
            if (App.BillType == 2)
            {
                if (salesID > 0)
                {
                    BillPrint w = new BillPrint();
                    SAMSManager sm = new SAMSManager();
                    if (Convert.ToBoolean(chkPrintSummary.IsChecked))
                    {
                        w.printSummary = true;
                    }

                    w.saleData = GetSalesData();
                    w.Show();
                }
            }
            else
            {
                if (salesID > 0)
                {
                    BillPrint w = new BillPrint();
                    w.PrintDP = true;
                    w.AutoPrint = App.AutoPrint;
                    SAMSManager sm = new SAMSManager();
                    if (Convert.ToBoolean(chkPrintSummary.IsChecked))
                    {
                        w.printSummary = true;
                    }

                    w.saleData = GetSalesData();
                    w.Show();
                  if (App.AutoPrint)
                    {
                        w.Close();
                    }
                }
            }

            
            //if (salesID>0)
            //{
            //    BillPrint w = new BillPrint();
            //SAMSManager sm = new SAMSManager();
            //    w.saleData = GetSalesData();
            //w.Show();                
            //}
        }

        private void btnclearProduct_Click(object sender, RoutedEventArgs e)
        {
            ClearProducEntry();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (txtBarcode.Text.Trim() != "")
                {
                    GetProductData();
                    if(App.AutoEntry)
                    {
                        if (!pdPopup.IsOpen)
                        {
                            AddProduct();
                        }
                    }
                }
                else
                {
                    cmbProduct.Focus();
                }
            }
        }


        private void GetProductData()
        {
            SAMSManager sm = new SAMSManager();

            pdList = sm.GetProductDataNew(txtBarcode.Text);

            try
            {

                if (pdList.Count() > 1)
                {
                    List<PurchaseDetail> filterList = new List<PurchaseDetail>();
                    foreach (PurchaseDetail pd in pdList)
                    {
                        var cnt = filterList.Where(x => x.ProductID == pd.ProductID && x.MRP == pd.MRP && x.SalePrice == pd.SalePrice && x.Size.ToLower() == pd.Size.ToLower()).Count();

                        if (cnt == 0)
                        {
                            filterList.Add(pd);
                        }
                    }

                    pdList = filterList;
                }
            }
            catch { }
            
            if ( pdList != null && pdList.Count()>0)
            {
                if (!App.ShowMRPPopup)
                {
                    PurchaseDetail pd = pdList.FirstOrDefault();
                    if (pd.Product.SectionID == Convert.ToInt32(cmbProductCategory.SelectedValue))
                    {
                        LoadProductData(pdList, pd);
                        txtSalePrice.Focus();
                    }
                    else
                        MessageBox.Show("Invalid Product Category");
                }
                else
                if ( pdList.Count() > 1)
                {
                    //SaleProducts sp = new SaleProducts();
                    //sp.PdList = pdList;
                    //sp.ShowDialog();

                    attGrid1.ItemsSource = pdList;
                    try
                    {
                        attGrid1.SelectedIndex = 0;                        
                    }
                    catch
                    { }
                    
                    pdPopup.IsOpen = true;

                    //MessageBox.Show(attGrid1.SelectedValue.ToString());
                                  
                }
                else
                {
                    PurchaseDetail pd = pdList.FirstOrDefault();
                    if (pd.Product.SectionID == Convert.ToInt32(cmbProductCategory.SelectedValue))
                    {
                        LoadProductData(pdList, pd);
                        txtSalePrice.Focus();
                    }
                    else
                        MessageBox.Show("Invalid Product Category");
                }
            }
            else
            {
                MessageBox.Show("Invalid Code");
            }

        }

        private void LoadProductData(List<PurchaseDetail> pdList, PurchaseDetail pd)
        {
            cmbProduct.SelectedValue = pd.ProductID;


            var sizeList = (from m in pdList
                            select new { SizeName = m.Size }).Distinct();
            cmbSize.ItemsSource = sizeList;
            try
            {
                cmbSize.SelectedValue = pd.Size;
            }
            catch { }

            var mrpList = (from m in pdList
                           select new { MRP = m.MRP }).Distinct();
            cmbModel.ItemsSource = mrpList;
            try
            {
                cmbModel.SelectedValue = Convert.ToDouble(pd.MRP);
            }
            catch { }

            var salepriceList = (from m in pdList
                            select new { SalePrice = m.SalePrice }).Distinct();
            cmbSalePrice.ItemsSource = salepriceList;
            cmbSalePrice.SelectedValue = Convert.ToDouble(pd.SalePrice);
            try
            {
                if (pd.TaxAmount == null)
                    lblPurPriceValue.Text = pd.PurchasePrice.ToString();
                else
                    lblPurPriceValue.Text =  (pd.PurchasePrice + (pd.TaxAmount / pd.Quantity)).ToString();
                //lblPurPriceValue.Text = pd.PurchasePrice.ToString();
            }
            catch {
                lblPurPriceValue.Text = "";
            }
            //txtSalePrice.Text = pd.SalePrice.ToString();
            txtQuantity.Text = "1";
            txtQuantity.Focus();
            //GetAvailableStockQuantity();

            try
            {
               // txtItemTax.Text = pd.Product.ProductTax.ToString();
             
                //txtItemCGSTTax.Text =  pd.Product.CGST.ToString();
                //txtItemSGSTTax.Text =  pd.Product.SGST.ToString();
                //txtItemHSN.Text =  pd.Product.HSN;
                GetProductTax(pd.Product, Convert.ToDouble(pd.SalePrice));
            }
            catch
            {
            }

        }


        private void GetProductTax(Product pd, double price)
        {
            SAMSManager sm = new SAMSManager();
            //  Product pd = sm.GetProduct(Convert.ToInt32(cmbProduct.SelectedValue));
            // txtProdCode.Text = pd.ProductCode;

            double discount = 0;

            try
            {
                discount = Convert.ToDouble(txtDiscount.Text);
            }
            catch
            {
                discount = 0;
            }

            if (App.UseAmountTax && pd.ProductTax > 0 &&  App.AmountTaxGroups.Contains(pd.ProductGroupID.ToString()))
            {
                price = price - discount;

                if (price > 0)
                {
                    if (price >= App.TaxAmountLimitValue)
                    {
                        txtItemTax.Text = App.AmountLimitMaxTax.ToString();
                        txtItemCGSTTax.Text = (App.AmountLimitMaxTax / 2).ToString();
                        txtItemSGSTTax.Text = (App.AmountLimitMaxTax / 2).ToString();
                    }
                    else
                    {
                        txtItemTax.Text = App.AmountLimitMinTax.ToString();
                        txtItemCGSTTax.Text = (App.AmountLimitMinTax / 2).ToString();
                        txtItemSGSTTax.Text = (App.AmountLimitMinTax / 2).ToString();
                    }
                }
                else
                {
                    txtItemTax.Text = "0";
                    txtItemCGSTTax.Text = "0";
                    txtItemSGSTTax.Text = "0";
                }
            }
            else
            {
                txtItemTax.Text = pd.ProductTax.ToString();
                txtItemCGSTTax.Text = pd.CGST.ToString();
                txtItemSGSTTax.Text = pd.SGST.ToString();
            }
        }



        private void cmbProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                cmbModel.Focus();
            }
        }

        private void cmbSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                txtSalePrice.Focus();
            }
        }

        private void txtSalePrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                txtQuantity.Focus();
            }
        }

        private void txtQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                //txtDesc.Focus();
                AddProduct();
            }
        }

        private void txtIME_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddProduct();
            }
        }

        private void txtDesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
           
                if (txtDesc.Text.Trim() != "")
                {
                    double perVal = 0;
                    if (txtDesc.Text.Contains('%'))
                    {
                        try
                        {
                            perVal = Convert.ToDouble(txtDesc.Text.Replace('%', ' '));

                            if (perVal >0)
                                txtDiscount.Text = (perVal * (Convert.ToDouble(txtQuantity.Text) * Convert.ToDouble(cmbSalePrice.Text))/100).ToString();

                        }
                        catch
                        {
                            perVal = 0;
                            txtDiscount.Text ="0";
                        }

                        
                    }
                    else
                    {
                        try{
                            txtDiscount.Text = Convert.ToDouble(txtDesc.Text ).ToString();
                        }
                        catch 
                        {
                            txtDiscount.Text ="0";
                        }

                    }
                }
            }

        private void txtDesc_TextChanged(object sender, TextChangedEventArgs e)
        {
        
        }
        

        private void Grid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var uie = e.OriginalSource as UIElement;            

            if (e.Key == Key.Enter)
            {                
                e.Handled = true;
                uie.MoveFocus(
                new TraversalRequest(
                FocusNavigationDirection.Next));
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            pdPopup.IsOpen = false;

            //PurchaseDetail pd1  = (PurchaseDetail) attGrid1.SelectedItem;
            int pdid = Convert.ToInt32(attGrid1.SelectedValue);
            var pdList1 = (from p in pdList
                           where p.PurchaseDetailsID == pdid
                           select p);
            PurchaseDetail pd = pdList1.FirstOrDefault();
            

            if (pd.Product.SectionID == Convert.ToInt32(cmbProductCategory.SelectedValue))
            {
                LoadProductData(pdList1.ToList(), pd);
              
                if (App.AutoEntry)
                {
                    AddProduct();
                }
                else
                {
                    txtSalePrice.Focus();
                }
            }
            else
                MessageBox.Show("Invalid Product Category");     
        }

        private void attGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                //MessageBox.Show(attGrid1.SelectedValue.ToString());
            }
            catch
            {
            }
        }

        private void attGrid1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                pdPopup.IsOpen = false;

                //PurchaseDetail pd1  = (PurchaseDetail) attGrid1.SelectedItem;
                int pdid = Convert.ToInt32(attGrid1.SelectedValue);
                var pdList1 = (from p in pdList
                               where p.PurchaseDetailsID == pdid
                               select p);
                PurchaseDetail pd = pdList1.FirstOrDefault();


                if (pd.Product.SectionID == Convert.ToInt32(cmbProductCategory.SelectedValue))
                {
                    LoadProductData(pdList1.ToList(), pd);
                    txtSalePrice.Focus();
                }
                else
                    MessageBox.Show("Invalid Product Category");     
            }
        }

        private void txtTotDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            //CalculateInvoiceDetails();
        }

        private void btnPrint1_Click(object sender, RoutedEventArgs e)
        {
            GeneratePrintFile();
           

        }

        private void GeneratePrintFile()
        {

            string path = Environment.CurrentDirectory + @"\fbill.txt";


            // Create a file to write to.

            using (FileStream f = File.Create(path))
            {
                StreamWriter sw = new StreamWriter(f, System.Text.Encoding.ASCII);
                //Print #fn, Chr(27) + "j" + Chr(250);                
                sw.WriteLine((char)27 + "j" + (char)50);                
                sw.WriteLine((char)27 + "j" + (char)250);

                sw.WriteLine((char)18);
                int titlelen = 0;
                try
                {
                    titlelen = 40 - App.businessData.BusinessName.Length;
                    titlelen = Convert.ToInt32(titlelen / 2);
                }
                catch
                {
                    titlelen = 1;
                }

                int placelen = 0;
                try
                {
                    placelen = 40 - App.businessData.Place.Length;
                    placelen = Convert.ToInt32(placelen / 2);
                }
                catch
                {
                    placelen = 1;
                }


                sw.WriteLine(new string(' ', titlelen) + App.businessData.BusinessName);
                sw.WriteLine(new string(' ', titlelen) + new string('-', App.businessData.BusinessName.Length));
                sw.WriteLine(new string(' ', placelen) + App.businessData.Place);
                DateTime dt = Convert.ToDateTime( dtpTransactionDate.SelectedDate);

                sw.WriteLine((char)15);
                sw.WriteLine("{0,-30} {1,-30}", "TIN:" + App.businessData.TIN, "Phone: " + App.businessData.Phone1);
                sw.WriteLine("{0,-30} {1,-30}", "Date:" + dt.ToString("dd-MMM-yyyy"), "BillNo.: " + txtbillPrefix.Text + "/" + txtbillNo.Text);

                sw.WriteLine(new string('-', 60));
                sw.WriteLine("{0,-5} {1,-23} {2,7} {3,7} {4,-3} {5,9} ", "S.No.", "PARTICULARS", "MRP", "RATE", "QTY", "AMOUNT");
                sw.WriteLine(new string('-', 60));
                foreach (SaleDetailsView p in saleItemsList)
                {
                    sw.WriteLine("{0,-5} {1,-23} {2,7:F} {3,7:F} {4,3} {5,9:F} ", p.Sno, p.ProductName + "-" + p.Size, p.MRP, p.SalePrice, p.Quantity, p.Amount);
                }

                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "1", "test-100gm", "50.00", "45.00", "2", "90.00");
                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "2", "test-150gm", "50.00", "45.00", "2", "90.00");
                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "3", "test-1500gm", "50.00", "45.00", "2", "90.00");
                
                sw.WriteLine(new string('-', 60));

                try
                {
                    int NoItems = saleItemsList.Count();
                    double  totQty = saleItemsList.Sum(m => m.Quantity);
                    sw.WriteLine("{0,-15} {1,-25}", "Items:" + NoItems.ToString(), "Total Quantity: " + totQty);
                }
                catch
                {
                }

                
                sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Total Amount:", Convert.ToDouble(txtTotalAmount.Text));
                if (txtTotDiscount.Text.Trim() != "" )
                {
                    try
                    {
                        double disAmt = Convert.ToDouble(txtTotDiscount.Text);
                        if (disAmt > 0)
                        {
                            sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Discount:", Convert.ToDouble(txtTotDiscount.Text));
                            sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Net Amount:", Convert.ToDouble(txtNetAmount.Text));
                        }
                    }
                    catch
                    {
                    }                   
                }

                try
                {
                    double? mrpvalue = 0,salevalue=0,diffvalue=0;
                    mrpvalue = saleItemsList.Sum(x => ( x.MRP * x.Quantity));
                    salevalue = saleItemsList.Sum(x => (x.SalePrice * x.Quantity));
                    diffvalue = mrpvalue - salevalue + Convert.ToDouble(txtTotDiscount.Text);
                    if (diffvalue > 0)
                    {
                        sw.WriteLine(" ");
                        sw.WriteLine("{0,-15}{1,9:F}", "Your savings on this bill:" , diffvalue);
                    }
                }
                catch { }


                sw.WriteLine(" ");
                sw.WriteLine(new string(' ', 15) + "Thank You..Please Visit Again");
                sw.WriteLine((char)27 + "J" + (char)250);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)50);
                sw.Close();
                sw = null;

            }
        }

        private void GeneratePrintFile1()
        {

            string path = Environment.CurrentDirectory + @"\fbill.txt";

            // Create a file to write to.

            using (FileStream f = File.Create(path))
            {
                StreamWriter sw = new StreamWriter(f, System.Text.Encoding.ASCII);
                //Print #fn, Chr(27) + "j" + Chr(250);                
                sw.WriteLine((char)27 + "j" + (char)50);
                sw.WriteLine((char)27 + "j" + (char)250);

                sw.WriteLine((char)18);
                int titlelen = 0;
                try
                {
                    titlelen = 40 - App.businessData.BusinessName.Length;
                    titlelen = Convert.ToInt32(titlelen / 2);
                }
                catch
                {
                    titlelen = 1;
                }

                int placelen = 0;
                try
                {
                    placelen = 40 - App.businessData.Place.Length;
                    placelen = Convert.ToInt32(placelen / 2);
                }
                catch
                {
                    placelen = 1;
                }


                sw.WriteLine(new string(' ', titlelen) + App.businessData.BusinessName);
                sw.WriteLine(new string(' ', titlelen) + new string('-', App.businessData.BusinessName.Length));
                sw.WriteLine(new string(' ', placelen) + App.businessData.Place);
                DateTime dt = Convert.ToDateTime(dtpTransactionDate.SelectedDate);

                sw.WriteLine((char)15);
                sw.WriteLine("{0,-30} {1,-30}", "TIN:" + App.businessData.TIN, "Phone: " + App.businessData.Phone1);
                sw.WriteLine("{0,-30} {1,-30}", "Date:" + dt.ToString("dd-MMM-yyyy"), "BillNo.: " + txtbillPrefix.Text + "/" + txtbillNo.Text);
                sw.WriteLine(" ");
                sw.WriteLine("{0,-30} {1,-30}", txtCustomer.Text , "Phone.: " + txtphone.Text );
                sw.WriteLine(new string('-', 60));
                sw.WriteLine("{0,-5} {1,-23} {2,7} {3,7} {4,-3} {5,9} ", "S.No.", "PARTICULARS", "", "RATE", "QTY", "AMOUNT");
                sw.WriteLine(new string('-', 60));
                foreach (SaleDetailsView p in saleItemsList)
                {
                    sw.WriteLine("{0,-5} {1,-23} {2,7:F} {3,7:F} {4,3} {5,9:F} ", p.Sno, p.ProductName + "-" + p.Size,"", p.SalePrice, p.Quantity, p.Amount);
                }

                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "1", "test-100gm", "50.00", "45.00", "2", "90.00");
                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "2", "test-150gm", "50.00", "45.00", "2", "90.00");
                //sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "3", "test-1500gm", "50.00", "45.00", "2", "90.00");

                sw.WriteLine(new string('-', 60));

                try
                {
                    int NoItems = saleItemsList.Count();
                    double totQty = saleItemsList.Sum(m => m.Quantity);
                    sw.WriteLine("{0,-15} {1,-25}", "Items:" + NoItems.ToString(), "Total Quantity: " + totQty);
                }
                catch
                {
                }


                sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Total Amount:", Convert.ToDouble(txtTotalAmount.Text));
                if (txtTotDiscount.Text.Trim() != "")
                {
                    try
                    {
                        double disAmt = Convert.ToDouble(txtTotDiscount.Text);
                        if (disAmt > 0)
                        {
                            sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Discount:", Convert.ToDouble(txtTotDiscount.Text));
                            sw.WriteLine("{0,-30}{1,-20}{2,9:F}", " ", "Net Amount:", Convert.ToDouble(txtNetAmount.Text));
                        }
                    }
                    catch
                    {
                    }
                }

                try
                {
                    double? mrpvalue = 0, salevalue = 0, diffvalue = 0;
                    mrpvalue = saleItemsList.Sum(x => (x.MRP * x.Quantity));
                    salevalue = saleItemsList.Sum(x => (x.SalePrice * x.Quantity));
                    diffvalue = mrpvalue - salevalue + Convert.ToDouble(txtTotDiscount.Text);
                    if (diffvalue > 0)
                    {
                       // sw.WriteLine(" ");
                        //sw.WriteLine("{0,-15}{1,9:F}", "Your savings on this bill:", diffvalue);
                    }
                }
                catch { }


                sw.WriteLine(" ");
                sw.WriteLine(new string(' ', 15) + "Thank You..Please Visit Again");
                sw.WriteLine((char)27 + "J" + (char)250);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)50);
                sw.Close();
                sw = null;

            }
        }

        private void printsample()
        {
            string path = Environment.CurrentDirectory + @"\fbill.txt";


            // Create a file to write to.

            using (FileStream f = File.Create(path))
            {
                StreamWriter sw = new StreamWriter(f, System.Text.Encoding.ASCII);
                //Print #fn, Chr(27) + "j" + Chr(250);
                sw.WriteLine((char)27 + "j" + (char)150);
                sw.WriteLine((char)27 + "j" + (char)250);

                sw.WriteLine((char)18);
                sw.WriteLine(App.businessData.BusinessName);
                sw.WriteLine(new string('-', 40));
                sw.WriteLine(App.businessData.Place);
                sw.WriteLine((char)15);
                sw.WriteLine("TIN:" + App.businessData.TIN + "  Ph: " + App.businessData.Phone1);
                sw.WriteLine("Date:", " ", DateTime.Now.ToShortDateString(), "   BillNo.:", txtbillNo.Text);
                sw.WriteLine(new string('-', 60));

                sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "S.No.", "PARTICULARS", " MRP", " RATE", "QTY", "  AMOUNT");
                sw.WriteLine(new string('-', 60));
                sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "1", "test-100gm", "50.00", "45.00", "2", "90.00");
                sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "2", "test-150gm", "50.00", "45.00", "2", "90.00");
                sw.WriteLine("{0,-6}{1,-25}{2,-8}{3,-8}{4,-4}{5,-9} ", "3", "test-1500gm", "50.00", "45.00", "2", "90.00");
                sw.WriteLine(new string('-', 60));
                sw.WriteLine((char)27 + "J" + (char)250);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)150);
                sw.WriteLine((char)27 + "J" + (char)50);
                sw.Close();
                sw = null;

            }
        }

        

        private void txtQuantity_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtDesc_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtDesc.Text.Trim() != "")
            {
                double perVal = 0;
                if (txtDesc.Text.Contains('%'))
                {
                    try
                    {
                        perVal = Convert.ToDouble(txtDesc.Text.Replace('%', ' '));

                        if (perVal > 0)
                            txtDiscount.Text = (perVal * (Convert.ToDouble(txtQuantity.Text) * Convert.ToDouble(cmbSalePrice.Text)) / 100).ToString();

                    }
                    catch
                    {
                        perVal = 0;
                        txtDiscount.Text = "0";
                    }


                }
                else
                {
                    try
                    {
                        txtDiscount.Text = Convert.ToDouble(txtDesc.Text).ToString();
                    }
                    catch
                    {
                        txtDiscount.Text = "0";
                    }

                }
            }


            int productID = Convert.ToInt32(cmbProduct.SelectedValue);
            SAMSManager sm = new SAMSManager();
            Product pd = sm.GetProduct(productID);

            try
            {
                //  txtItemTax.Text = pd.ProductTax.ToString();
                // txtItemCGSTTax.Text = pd.CGST.ToString();
                // txtItemSGSTTax.Text = pd.SGST.ToString();
                //txtItemHSN.Text = pd.HSN;
                GetProductTax(pd, Convert.ToDouble(cmbSalePrice.Text));
            }
            catch
            {
                txtItemTax.Text = "0";
            }
        }

        private void cmbModel_LostFocus(object sender, RoutedEventArgs e)
        {
            if (cmbSalePrice.Text == "")
            {
                cmbSalePrice.Text = cmbModel.Text;
            }

        }

        private void cmbSalePrice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void cmbSalePrice_LostFocus(object sender, RoutedEventArgs e)
        {
            int productID = Convert.ToInt32(cmbProduct.SelectedValue);
            SAMSManager sm = new SAMSManager();
            Product pd = sm.GetProduct(productID);

            //try
            //{
            //    double mrp = Convert.ToDouble(cmbModel.SelectedValue);
            //    double salePrice = Convert.ToDouble(cmbSalePrice.SelectedValue);
            //    double discount = mrp - salePrice;
            //    if (discount >0)
            //    {
            //        txtDesc.Text = discount.ToString();
            //    }
            //}
            //catch { }
            try
            {
                //  txtItemTax.Text = pd.ProductTax.ToString();
                // txtItemCGSTTax.Text = pd.CGST.ToString();
                // txtItemSGSTTax.Text = pd.SGST.ToString();
                //txtItemHSN.Text = pd.HSN;
                
                //txtDesc.Text = Convert.ToDouble(cmb)


                GetProductTax(pd, Convert.ToDouble(cmbSalePrice.SelectedValue));
            }
            catch
            {
                txtItemTax.Text = "0";
            }
        }

        private void txtphone_TextChanged(object sender, TextChangedEventArgs e)
        {


        }

        private void txtphone_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtCustomer.Text.Trim() == "")
            {
                SAMSManager sm = new SAMSManager();
                txtCustomer.Text = sm.GetCustomerName(txtphone.Text);
            }
        }

        private void txtTotBillDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            //CalculateInvoiceDetails();

        }

        private void txtTotBillDiscount_LostFocus(object sender, RoutedEventArgs e)
        {

            CalculateInvoiceDetails();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            SAMSManager sm = new SAMSManager();
            if (sm.IsLedgerExists(0, App.BusinessID, txtCustomer.Text.Trim()))
            {
                MessageBox.Show("Account name already exists");
                return;
            }

            Ledger ledData = new Ledger();
            ledData.MasterBusinessID = App.BusinessID;
            ledData.LedgerGroupID = 4;
            ledData.LedgerName = txtCustomer.Text;
            ledData.Phone1 = txtphone.Text;
            ledData.CreatedDate = DateTime.Now;
            ledData.Status = true;
            sm.SaveLedger(ledData);
            MessageBox.Show("Account Created");
            PopulateCustomers();
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            SAMSManager sm = new SAMSManager();
            string phone = "", name = "";
            try
            {
                if (Convert.ToInt32(cmbBillType.SelectedValue) != 2)
                {
                    name = txtCustomer.Text;
                }
                else
                {
                    name = cmbCustomers.Text;
                }

                phone = txtphone.Text;

                var saleList = sm.GetSaleList(phone, name);
                if (saleList != null)
                {
                    string msg = "";
                    foreach(Sale item in saleList)
                    {
                        msg += "Date:  "  + item.TransactionDate +  " Bill Number: " + item.BillNumber + "  Bill Amount: " + item.NetAmount + "\n";
                    }

                    MessageBox.Show(msg);
                }
                else
                    MessageBox.Show("No data found");
            }
            catch { }
        }

        private void txtQuantity_GotFocus(object sender, RoutedEventArgs e)
        {
            
        }

        private void txtQuantity_LostFocus(object sender, RoutedEventArgs e)
        {
            int productID = Convert.ToInt32(cmbProduct.SelectedValue);
            SAMSManager sm = new SAMSManager();
            Product pd = sm.GetProduct(productID);

            try
            {
                //  txtItemTax.Text = pd.ProductTax.ToString();
                // txtItemCGSTTax.Text = pd.CGST.ToString();
                // txtItemSGSTTax.Text = pd.SGST.ToString();
                //txtItemHSN.Text = pd.HSN;
                GetProductTax(pd, Convert.ToDouble(cmbSalePrice.Text));
            }
            catch
            {
                txtItemTax.Text = "0";
            }

            //try
            //{
            //    double mrp = Convert.ToDouble(cmbModel.Text);
            //    double salePrice = Convert.ToDouble(cmbSalePrice.Text);
            //    int qty = Convert.ToInt32(txtQuantity.Text);
            //    double discount = (mrp - salePrice) * qty;
            //    if (discount > 0)
            //    {
            //        txtDesc.Text = discount.ToString();
            //    }
            //}
            //catch { }
        }

        private void txtDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
