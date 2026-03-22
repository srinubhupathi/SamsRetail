using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Data;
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
using System.Windows.Xps.Packaging;
using CodeReason.Reports;
using SAMSData;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for PurchasePage.xaml
    /// </summary>
    public partial class PurchasePage : Window
    {
        
        List<PurchseDetailsView> purchaseItemsList = new List<PurchseDetailsView>();
        public int purchaseID = 0;

        internal List<BarCodeItem> bcList;

        public int startCount = 0;


        public PurchasePage()
        {
            InitializeComponent();
           

            //if (purchaseID > 0)
            //{
            //    PopulatePurchaseDetails(purchaseID);
            //}
        }
        

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult cnf = MessageBox.Show("Are you sure to clear purchase details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {
                ClearPurchaseDetails();
                btnSave.IsEnabled = true;

            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SAMSManager sm = new SAMSManager();
            string validateMsg = ValidatePurchaseEntry();
            if (validateMsg != "")
            {
                MessageBox.Show(validateMsg);
            }
            else
            {
                Purchase pur = new Purchase();
                //SAMSData.Section sec = new SAMSData.Section();
                //Ledger vendor = new Ledger();
                //pur.Section = sec;
                pur.BusinessID = App.BusinessID;
                pur.SectionID = Convert.ToInt32(cmbProductCategory.SelectedValue);
             

                pur.VendorID = Convert.ToInt32(cmbVendors.SelectedValue);              
                pur.TransactionDate = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                pur.InvoiceNumber = txtInvoiceNumber.Text;
                pur.InvoiceDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate);
                try
                {
                    pur.FreightandHamali = Convert.ToDouble(txtFH.Text);
                }
                catch
                {
                    pur.FreightandHamali = 0;
                }

                try
                {
                    pur.TaxAmount = Convert.ToDouble(txtTotTaxAmount.Text);
                }
                catch
                {
                    pur.TaxAmount = 0;
                }

                try
                {
                    pur.InvoiceAmount = Convert.ToDouble(txtInvoiceAmount.Text);
                }
                catch
                {
                    pur.InvoiceAmount = 0;
                }

                if (chkOB.IsChecked == true)
                {
                    pur.OtherCharges2 = 1;
                    pur.InvoiceAmount = 0;
                    pur.TaxAmount = 0;
                    pur.VendorID = null;
                }
                

                var pdList = new EntityCollection<PurchaseDetail>();

                foreach (PurchseDetailsView p in purchaseItemsList)
                {
                    PurchaseDetail pitem = new PurchaseDetail();
                    pitem.PurchaseDetailsID = p.PurchaseDetailsID;
                    pitem.ProductID = p.ProductID;
                    pitem.BatchNumber = p.BatchNumber;
                    pitem.PurchasePrice = p.PurchasePrice;
                    pitem.Quantity = p.Quantity;
                    pitem.SalePrice = p.SalePrice;
                    pitem.Size = p.Size;
                    pitem.Tax = p.Tax;
                    pitem.TaxAmount = p.TaxAmount;
                    pitem.BarCode = p.BarCode;
                    pdList.Add(pitem);
                    
                }
                pur.PurchaseDetails = pdList;

                if (purchaseID > 0)
                {
                        pur.PurchaseID = purchaseID;
                        sm.UpdatePurchase(pur);
                        MessageBox.Show("Purchase data updated");
                        PopulatePurchaseDetails(purchaseID);

                        
                }
                else
                {
                    sm.SavePurchase(pur);

                    if (pur.PurchaseID > 0)
                    {

                        MessageBox.Show("Purchase saved");
                        purchaseID = pur.PurchaseID;
                        PopulatePurchaseDetails(purchaseID);
                        //btnSave.IsEnabled = false;
                    }
                }
            }
            sm = null;
            
        }


        public void PopulatePurchaseDetails(int purchaseID)
        {
            SAMSManager sm = new SAMSManager();
            Purchase pur = sm.GetPurchase(purchaseID);

            cmbProductCategory.SelectedValue = pur.SectionID;
            if (pur.OtherCharges2 != 1)
                cmbVendors.SelectedValue = pur.VendorID;
            else
            {
                chkOB.IsChecked = true;
            }
            dtpTransactionDate.SelectedDate = pur.TransactionDate;
            txtInvoiceNumber.Text = pur.InvoiceNumber;
            dtpInvoiceDate.SelectedDate = pur.InvoiceDate;
            Populateproducts(pur.SectionID);
            try
            {
                txtFH.Text = pur.FreightandHamali.ToString();
            }
            catch
            {
                txtFH.Text = "0";
            }

            try
            {
                txtTotTaxAmount.Text = pur.TaxAmount.ToString(); 
            }
            catch
            {
                txtTotTaxAmount.Text = "0";
            }

            try
            {
                txtInvoiceAmount.Text = pur.InvoiceAmount.ToString();
            }
            catch
            {
                txtInvoiceAmount.Text = "0";
            }



            //var pdList = new EntityCollection<PurchaseDetail>();
            purchaseItemsList = new List<PurchseDetailsView>();
            int sno = 1;
            foreach (PurchaseDetail pitem in pur.PurchaseDetails)
            {
                PurchseDetailsView p = new PurchseDetailsView();
                p.Sno = sno++;
                
                p.ProductID = pitem.ProductID;
                Product pd = sm.GetProduct(p.ProductID);
                p.PurchaseDetailsID = pitem.PurchaseDetailsID;
                p.ProductName = pd.ProductName;
                p.GroupName = pd.ProductGroup.GroupName;
                p.BatchNumber = pitem.BatchNumber;
                p.PurchasePrice = pitem.PurchasePrice;
                p.Quantity = pitem.Quantity;
                p.SalePrice = pitem.SalePrice;
                p.Size = pitem.Size;
                try
                {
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
                p.BarCode = pitem.BarCode;
                p.Amount = Convert.ToDouble((p.Quantity * p.PurchasePrice) + p.TaxAmount);
                purchaseItemsList.Add(p);
            }

            attGrid.ItemsSource = purchaseItemsList;
            sm = null;
        }

        private void  ClearPurchaseDetails()
        {
            cmbVendors.SelectedIndex = -1;
            txtInvoiceNumber.Text = "";
            txtTotTaxAmount.Text = "0";
            txtFH.Text = "0";
            txtInvoiceAmount.Text = "0";
            purchaseItemsList = new List<PurchseDetailsView>();
            purchaseID = 0;
            attGrid.ItemsSource = purchaseItemsList;
            ClearProducEntry();
            cmbProduct.Focus();

        }

        private string ValidatePurchaseEntry()
        {
            SAMSManager sm = new SAMSManager();
            string msg = "";

            if (cmbVendors.SelectedIndex ==-1)
                    msg="Please select vendor";            
            else
                if (txtInvoiceNumber.Text.Trim() == "")
                    msg = "Please enter invoice number";    
            else
                if (purchaseItemsList.Count() == 0)
                    msg = "Product details not entered, please add products to the list";

                else
                {
                    if (purchaseID == 0)
                    {
                        Purchase pur = sm.GetPurchase(txtInvoiceNumber.Text, Convert.ToInt32(cmbVendors.SelectedValue));
                        if (pur != null)
                        {
                            msg = "Purchase details already exists for selected vendor and Invoice number";
                        }
                    }
                    
                }

            sm = null;

            return msg;
        }


        #region Private Methods

        private void PopulateSections()
        {
            SAMSManager sm = new SAMSManager();
            cmbProductCategory.ItemsSource = sm.GetSections(App.BusinessID);
            cmbProductCategory.SelectedIndex = 0;
            sm = null;
        }

        private void PopulateVendors()
        {
            SAMSManager sm = new SAMSManager();
            cmbVendors.ItemsSource = sm.GetLedgers(App.VendorsLedgerGroup, App.BusinessID);
            cmbVendors.SelectedIndex = -1;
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

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            GenerateBarCode();
            string valMessage = ValidatePurchaseItemEntry();

            if (valMessage == "")
            {

                PurchseDetailsView pdv = GetProductItemDetails();
                AddProductItem(pdv);
                ClearProducEntry();
                
            }
            else
            {
                MessageBox.Show(valMessage);
                cmbProduct.Focus();
            }
        }

        private void AddProductItem(PurchseDetailsView pdv)
        {
            int cnt = (from p in purchaseItemsList
                       where p.ProductID == pdv.ProductID && p.BatchNumber == pdv.BatchNumber && p.Size == pdv.Size
                       select p).Count();

            if (cnt > 0)
            {
                MessageBoxResult cnf = MessageBox.Show("Item details already added to the list, do you want to overwrite enty?", "Update confirmation", MessageBoxButton.YesNo);

                if (cnf == MessageBoxResult.Yes)
                {

                    List<PurchseDetailsView> tempList = purchaseItemsList;

                    purchaseItemsList = new List<PurchseDetailsView>();


                    foreach (PurchseDetailsView p in tempList)
                    {
                        if (p.ProductID == pdv.ProductID && p.BatchNumber == pdv.BatchNumber && p.Size == pdv.Size)
                        {
                            pdv.Sno = p.Sno;
                            purchaseItemsList.Add(pdv);
                        }
                        else
                            purchaseItemsList.Add(p);
                    }
                    attGrid.ItemsSource = purchaseItemsList;

                    //Product category disabling, in singel purchase 
                    //should not allow differnt products from differnt categories
                    cmbProductCategory.IsEnabled = false;

                    CalculateInvoiceDetails();
                    ClearProducEntry();
                 
                }
            }
            else
            {

                List<PurchseDetailsView> tempList = purchaseItemsList;

                purchaseItemsList = new List<PurchseDetailsView>();

                int Snocnt = 1;
                foreach (PurchseDetailsView p in tempList)
                {
                    pdv.Sno = Snocnt;
                    purchaseItemsList.Add(p);
                    Snocnt++;
                }
                pdv.Sno = Snocnt;
                purchaseItemsList.Add(pdv);
                attGrid.ItemsSource = purchaseItemsList;

                //Product category disabling, in singel purchase 
                //should not allow differnt products from differnt categories
                cmbProductCategory.IsEnabled = false;

                CalculateInvoiceDetails();
                ClearProducEntry();
                
            }
        }


        private PurchseDetailsView GetProductItemDetails()
        {
            PurchseDetailsView pdv = new PurchseDetailsView();


            pdv.ProductID = Convert.ToInt32(cmbProduct.SelectedValue);
            pdv.ProductName = cmbProduct.Text;
            pdv.BatchNumber = txtModel.Text;
            pdv.PurchasePrice = Convert.ToDouble(txtPrucahsePrice.Text);
            pdv.Quantity = Convert.ToDouble(txtQuantity.Text);
            try
            {
                pdv.SalePrice = Convert.ToDouble(txtSalePrice.Text);
            }
            catch
            {
                pdv.SalePrice = 0;
            }
            pdv.Size = txtSize.Text;
            try
            {
                pdv.Tax = Convert.ToDouble(txtTax.Text);
            }
            catch
            {
                pdv.Tax = 0;
            }
            try
            {
                //Calculate tax 1. is it included in the item price 2. extra apply from item price
                if (App.PurchaseTaxType == 1)
                {
                    pdv.TaxAmount = Math.Round(Convert.ToDouble((pdv.PurchasePrice * pdv.Quantity) * pdv.Tax / (100+pdv.Tax)),0);
                }
                else
                {
                    pdv.TaxAmount = Math.Round(Convert.ToDouble((pdv.PurchasePrice * pdv.Quantity) * pdv.Tax / 100),0);
                }

            }
            catch
            {
                pdv.TaxAmount = 0;
            }

            try
            {
                pdv.PurchaseDetailsID =Convert.ToInt32(txtPurchaseDetailsID.Text);
            }
            catch
            {
            }

            pdv.BarCode = txtBarcode.Text;
            if (App.PurchaseTaxType == 2)
            {
                pdv.Amount = Convert.ToDouble((pdv.Quantity * pdv.PurchasePrice) + pdv.TaxAmount);
            }
            else
            {
                 pdv.Amount = Convert.ToDouble((pdv.Quantity * pdv.PurchasePrice)) ;
            }
            return pdv;
        }


        private void DeleteProductItem(int sno)
        {

            List<PurchseDetailsView> tempList = purchaseItemsList;

            purchaseItemsList = new List<PurchseDetailsView>();

            int cnt = 1;
            foreach (PurchseDetailsView p in tempList)
            {
                if (p.Sno!= sno)
                {
                    p.Sno = cnt;
                    purchaseItemsList.Add(p);
                    cnt++;
                }                
                    
            }
            attGrid.ItemsSource = purchaseItemsList;

            //Product category disabling, in singel purchase 
            //should not allow differnt products from differnt categories
            
            CalculateInvoiceDetails();
            ClearProducEntry();
            btnDelete.IsEnabled = false;

            int itemscnt = purchaseItemsList.Count();
            if (itemscnt ==0)
                cmbProductCategory.IsEnabled = true;
        }


        private void ClearProducEntry()
        {
            cmbProduct.SelectedIndex = -1;
            txtModel.Text = "";
            txtPrucahsePrice.Text = "";
            txtQuantity.Text = "";
            txtSalePrice.Text = "";
            txtSize.Text = "";
            //txtTax.Text = "";
            txtBarcode.Text = "";
            txtPurchaseDetailsID.Text = "0";
            btnDelete.IsEnabled = false;
            cmbProduct.Focus();
        }

        private string ValidatePurchaseItemEntry()
        {
            string errMsg = "";

            //Verfiy mandatory validation, product select, purchase price, quantity
            try
            {
                if (cmbProduct.SelectedIndex == -1 || Convert.ToDouble(txtPrucahsePrice.Text) == 0 || Convert.ToDouble(txtQuantity.Text) == 0)
                {
                    errMsg = "Please select/enter valid values";
                }
                else
                {
                    //Verify product already added (productname, model, size)


                }
            }
            catch
            {
                errMsg = "Please select/enter valid values";
            }
            
            return errMsg;
        }



        private void CalculateInvoiceDetails()
        {
            double fh = 0;
            try
            {
                fh = Convert.ToDouble(txtFH.Text);
            }
            catch
            {
                fh = 0;
            }

            double totTaxAmount = 0, totAmount = 0;
               
            try
            {
                totTaxAmount= Convert.ToDouble(purchaseItemsList.Sum(m => m.TaxAmount));
            }
            catch
            {
                totTaxAmount=0;
            }

            try
            {
                totAmount = purchaseItemsList.Sum(m => m.Amount);
            }
            catch
            {
                totAmount = 0;
            }

            txtTotTaxAmount.Text = totTaxAmount.ToString();
            txtInvoiceAmount.Text  = (totAmount + fh).ToString();


        }

        private void txtFH_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateInvoiceDetails();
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

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                int sno = Convert.ToInt32(attGrid.SelectedValue);

                //PurchseDetailsView pdv = (from p in purchaseItemsList
                //                         where p.Sno == sno
                //                         select p).FirstOrDefault();

                PurchseDetailsView pdv = purchaseItemsList.Find(m => m.Sno == sno);

                SetProductItemData(pdv);
                btnDelete.IsEnabled = true;

            }
            catch
            {
            }
        }


        private void SetProductItemData(PurchseDetailsView pdv)
        {

            cmbProduct.SelectedValue=pdv.ProductID ;
            //cmbProduct.Text=pdv.ProductName = ;
            txtModel.Text = pdv.BatchNumber;
            txtPrucahsePrice.Text = pdv.PurchasePrice.ToString();
            txtQuantity.Text=pdv.Quantity.ToString() ;
            txtSalePrice.Text = pdv.SalePrice.ToString();
            txtTax.Text = pdv.Tax.ToString();
            txtBarcode.Text = pdv.BarCode;
            txtSize.Text = pdv.Size;
            try
            {
                txtPurchaseDetailsID.Text = pdv.PurchaseDetailsID.ToString();
            }
            catch
            {
                txtPurchaseDetailsID.Text = "0";
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSections();
            PopulateVendors();
            dtpTransactionDate.SelectedDate = DateTime.Now;
            dtpInvoiceDate.SelectedDate = DateTime.Now;
            btnDelete.IsEnabled = false;

            txtCount.Text = App.ItemCopiesCount.ToString();
            txtLastCount.Text = App.LastPrintCount.ToString();
            //txtTax.Text = App.Tax.ToString();

            if (purchaseID > 0)
            {
                PopulatePurchaseDetails(purchaseID);
                  
            }
        }

        private void txtSalePrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void GenerateBarCode()
        {
            string barcode = "";
            try
            {
                string purprice, saleprice, color1="Z",color2="Z";
                try
                {
                    if (App.CodeType == 1)
                    {
                        int n = Convert.ToInt32(txtPrucahsePrice.Text.Substring(0, 1));
                        int p = 9 - n;
                        purprice = txtPrucahsePrice.Text.Substring(1, txtPrucahsePrice.Text.Count() - 1);
                        purprice = p + purprice + n;
                    }
                    else
                        if (App.CodeType == 2)
                        {
                            int n = Convert.ToInt32(txtPrucahsePrice.Text.Substring(0, 1));
                            int p = 9 - n;
                            purprice = txtPrucahsePrice.Text.Substring(1, txtPrucahsePrice.Text.Count() - 1);
                            purprice = "0" + p + n + "0";
                        }
                        else
                        {
                            purprice = (App.businessData.Other1==null?"A00Z":App.businessData.Other1);
                        }                    
                }
                catch
                {
                    purprice = "0000";
                }

                try
                {
                    string s1 = txtSalePrice.Text.Substring(0, 1);
                    string s2 = txtSalePrice.Text.Substring(1,1);
                    saleprice = s2 + s1 + txtSalePrice.Text.Substring(2, txtSalePrice.Text.Count() - 2)+s2;

                }
                catch
                {
                    saleprice = "0000";
                }

                try
                {
                    color1 = txtSize.Text.Substring(0, 1);
                    color2 = txtSize.Text.Substring(1, 1);
                }
                catch
                {
                    
                }
                barcode = txtQuantity.Text + color1+ purprice + color2 + saleprice;
                txtBarcode.Text = barcode;
                
            }
            catch
            {
                txtBarcode.Text = "";
            }           
        }

        private void txtPrucahsePrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }
        
        private void txtPrucahsePrice_LostFocus(object sender, RoutedEventArgs e)
        {
            //GenerateBarCode();
        }

        private void txtSalePrice_LostFocus(object sender, RoutedEventArgs e)
        {
            GenerateBarCode();
        }

        private void btnBarcode_Click(object sender, RoutedEventArgs e)
        {
            List<BarCodeItem> codeList = new List<BarCodeItem>();

            foreach (PurchseDetailsView pd in purchaseItemsList)
            {
                BarCodeItem bc = new BarCodeItem();
                bc.CodeName= pd.BarCode;
                bc.CodeText = pd.BatchNumber + " " + pd.Size;
                try
                {
                bc.PrintCount= Convert.ToDouble(  pd.Quantity * Convert.ToInt32(txtCount.Text));
                }catch
                {
                    bc.PrintCount=0;
                }

                codeList.Add(bc);
            }


            BarcodeReportPage bcpage=new BarcodeReportPage();
            try
            {
                bcpage.startCount = Convert.ToInt32(txtLastCount.Text);
            }catch 
            {
                bcpage.startCount =0;
            }
            bcpage.bcList=codeList;
            bcpage.Show();
            

            //try
            //{
            //    startCount = Convert.ToInt32(txtLastCount.Text);
            //}
            //catch
            //{
            //    startCount = 0;
            //}
            //bcList = codeList;
            //printDocument();
        }


        private void printDocument()
        {
            try
            {
                DocumentViewer documentViewer = new DocumentViewer();
                ReportDocument reportDocument = new ReportDocument();

                StreamReader reader = new StreamReader(new FileStream(@"Templates\BarcodeReport.xaml", FileMode.Open, FileAccess.Read));
                reportDocument.XamlData = reader.ReadToEnd();
                reportDocument.XamlImagePath = System.IO.Path.Combine(Environment.CurrentDirectory, @"Templates\");
                reader.Close();

                ReportData data = new ReportData();

                // set constant document values
                //   data.ReportDocumentValues.Add("BusinessName", App.businessData.BusinessName);
                //// sample table "Ean"

                DataTable table = new DataTable("BCData");
                table.Columns.Add("Column1", typeof(string));
                table.Columns.Add("Column2", typeof(string));
                table.Columns.Add("Column3", typeof(string));
                table.Columns.Add("Column4", typeof(string));
                table.Columns.Add("Column5", typeof(string));
                table.Columns.Add("Column1Text", typeof(string));
                table.Columns.Add("Column2Text", typeof(string));
                table.Columns.Add("Column3Text", typeof(string));
                table.Columns.Add("Column4Text", typeof(string));
                table.Columns.Add("Column5Text", typeof(string));

                SAMSManager sm = new SAMSManager();
                int sno = 1;
                int subCnt = 0;

                string column1 = "", column2 = "", column3 = "", column4 = "", column5 = "";
                string column1Text = "", column2Text = "", column3Text = "", column4Text = "", column5Text = "";

                for (int j = 1; j <= startCount; j++)
                {
                    switch (subCnt)
                    {
                        case 0:
                            {
                                column1 = "";

                                break;
                            }
                        case 1:
                            {
                                column2 = "";

                                break;
                            }
                        case 2:
                            {
                                column3 = "";

                                break;
                            }
                        case 3:
                            {
                                column4 = "";

                                break;
                            }
                        case 4:
                            {
                                column5 = "";

                                break;
                            }
                    }

                    subCnt = (subCnt + 1) % 5;
                    if (subCnt == 0)
                    {
                        table.Rows.Add(new object[] { column1, column2, column3, column4, column5, column1Text, column2Text, column3Text, column4Text, column5Text });
                    }
                }


                foreach (BarCodeItem bc in bcList)
                {

                    for (int i = 1; i <= bc.PrintCount; i++)
                    {
                        switch (subCnt)
                        {
                            case 0:
                                {
                                    column1 = bc.CodeName;
                                    column1Text = bc.CodeText;
                                    break;
                                }
                            case 1:
                                {
                                    column2 = bc.CodeName;
                                    column2Text = bc.CodeText;
                                    break;
                                }
                            case 2:
                                {
                                    column3 = bc.CodeName;
                                    column3Text = bc.CodeText;
                                    break;
                                }
                            case 3:
                                {
                                    column4 = bc.CodeName;
                                    column4Text = bc.CodeText;
                                    break;
                                }
                            case 4:
                                {
                                    column5 = bc.CodeName;
                                    column5Text = bc.CodeText;
                                    break;
                                }
                        }

                        subCnt = (subCnt + 1) % 5;
                        if (subCnt == 0)
                        {
                            table.Rows.Add(new object[] { column1, column2, column3, column4, column5, column1Text, column2Text, column3Text, column4Text, column5Text });
                            column1 = "";
                            column2 = "";
                            column3 = "";
                            column4 = "";
                            column5 = "";
                            column1Text = "";
                            column2Text = "";
                            column3Text = "";
                            column4Text = "";
                            column5Text = "";
                        }
                    }
                }

                if (subCnt != 0)
                {
                    table.Rows.Add(new object[] { column1, column2, column3, column4, column5, column1Text, column2Text, column3Text, column4Text, column5Text });
                }



                data.DataTables.Add(table);

                //DateTime dateTimeStart = DateTime.Now; // start time measure here

                XpsDocument xps = reportDocument.CreateXpsDocument(data);
                documentViewer.Document = xps.GetFixedDocumentSequence();

                documentViewer.Print();

                int  totCnt = 0;
                try
                {
                    totCnt =Convert.ToInt32(bcList.Sum(m => m.PrintCount));

                    App.LastPrintCount = totCnt % 65;                    
                }
                catch
                {
                    
                    App.LastPrintCount = 0;
                }
                txtLastCount.Text = App.LastPrintCount.ToString(); 

                // show the elapsed time in window title
                //Title += " - generated in " + (DateTime.Now - dateTimeStart).TotalMilliseconds + "ms";
            }
            catch (Exception ex)
            {
                // show exception
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.GetType() + "\r\n" + ex.StackTrace, ex.GetType().ToString(), MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }

        private void cmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                GetProdutTax();
            }
            catch
            {
            }
        }

        private void GetProdutTax()
        {
            SAMSManager sm = new SAMSManager();
            Product pd = sm.GetProduct(Convert.ToInt32(cmbProduct.SelectedValue));
            txtTax.Text = pd.ProductTax.ToString();
        }
    }
}
