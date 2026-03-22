using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Xps.Packaging;
using CodeReason.Reports;
using System.Data;
using SAMSData;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class BillPrint  : Window
    {
        public Sale saleData;
        public bool printSummary = false;
        public bool PrintDP = false;
        public bool AutoPrint = false;
        private bool _firstActivated = true;
        double disAmt = 0;
        public BillPrint()
        {
            InitializeComponent();
        }

        private void Window_Activated(object sender, EventArgs e)
        {

            if (!_firstActivated) return;

            _firstActivated = false;

            try
            {
                ReportDocument reportDocument = new ReportDocument();
                StreamReader reader;
                if (App.BillType == 5)
                {
                    reader = new StreamReader(new FileStream(@"Templates\BillReportDP5.xaml", FileMode.Open, FileAccess.Read));
                }
                else
                if (App.BillType ==4 )
                {                    
                    try
                    {
                        disAmt = saleData.SaleDetails.Sum(x => x.DiscountAmount).Value;
                    }
                    catch { }
                    if ((saleData.OtherCharges1 + disAmt)>0)
                        reader = new StreamReader(new FileStream(@"Templates\BillReportDP1.xaml", FileMode.Open, FileAccess.Read));
                    else
                    reader = new StreamReader(new FileStream(@"Templates\BillReportDP.xaml", FileMode.Open, FileAccess.Read));
                }
                else   if (App.BillType ==1)
                reader = new StreamReader(new FileStream(@"Templates\BillReport.xaml", FileMode.Open, FileAccess.Read));
                else
                    if (printSummary)
                        reader = new StreamReader(new FileStream(@"Templates\RetailBillReportSummary.xaml", FileMode.Open, FileAccess.Read));
                else
                    reader = new StreamReader(new FileStream(@"Templates\RetailBillReport.xaml", FileMode.Open, FileAccess.Read));

                reportDocument.XamlData = reader.ReadToEnd();
                reportDocument.XamlImagePath = System.IO.Path.Combine(Environment.CurrentDirectory, @"Templates\");
                reader.Close();

                ReportData data = new ReportData();

                // set constant document values
                data.ReportDocumentValues.Add("BusinessName", App.businessData.BusinessName ); 
                data.ReportDocumentValues.Add("BillNo", saleData.BillNumberPrefix + "/" + saleData.BillNumber ); 
                data.ReportDocumentValues.Add("BillDate", Convert.ToDateTime( saleData.TransactionDate).ToString("dd-MMM-yyyy HH:mm"));
                string billtype = "";

                if (saleData.BillType == 1)
                    billtype = "CASH BILL";
                else if (saleData.BillType == 2)
                    billtype = "CREDIT BILL";
                else
                    billtype = "SWIPE BILL";

                //string specifier = "G";
                string specifier = "#,0#.00#;(#,0#.00#)";
                data.ReportDocumentValues.Add("BillType", billtype);
                data.ReportDocumentValues.Add("BusinessDescription",  App.businessData.Description );
                data.ReportDocumentValues.Add("Address1",  App.businessData.Address1 );
                data.ReportDocumentValues.Add("Place",  App.businessData.Place );
                data.ReportDocumentValues.Add("Phone", App.businessData.Phone1 );
                data.ReportDocumentValues.Add("TIN", App.businessData.TIN );
                data.ReportDocumentValues.Add("CustName", saleData.CustomerName );
                data.ReportDocumentValues.Add("CustAddress", saleData.Address );
                data.ReportDocumentValues.Add("CustPlace", saleData.Place);
                data.ReportDocumentValues.Add("CustPhone", saleData.Phone);
                data.ReportDocumentValues.Add("BillAmount",Convert.ToDouble(saleData.BillAmount + saleData.TaxAmount +saleData.DiscountAmount).ToString(specifier));
                data.ReportDocumentValues.Add("DisAmount", Convert.ToDouble(saleData.DiscountAmount + saleData.OtherCharges1).ToString(specifier));
                data.ReportDocumentValues.Add("TaxAmount", Convert.ToDouble(saleData.TaxAmount).ToString(specifier));
                data.ReportDocumentValues.Add("NetAmount", Convert.ToDouble(saleData.NetAmount).ToString(specifier));
                data.ReportDocumentValues.Add("CGSTValue", Convert.ToDouble(saleData.CGSTValue).ToString(App.specifier, App.CurrencyFormat));
                data.ReportDocumentValues.Add("SGSTValue", Convert.ToDouble(saleData.SGSTValue).ToString(App.specifier, App.CurrencyFormat));
                data.ReportDocumentValues.Add("TotItems", saleData.SaleDetails.Sum(x=>x.Quantity));
                data.ReportDocumentValues.Add("TotMRP", saleData.SaleDetails.Sum(x => x.MRP));
                data.ReportDocumentValues.Add("BillDiscount", Convert.ToDouble(saleData.OtherCharges1+disAmt).ToString(specifier));


                //// sample table "Ean"
                DataTable table = new DataTable("BillData");
                table.Columns.Add("Sno", typeof(string));
                table.Columns.Add("ProductName", typeof(string));
                table.Columns.Add("Details", typeof(string));                
                table.Columns.Add("Qty", typeof(string));
                table.Columns.Add("Price", typeof(string));
                table.Columns.Add("Amount", typeof(string));
                table.Columns.Add("Discount", typeof(string));
                table.Columns.Add("NetAmount", typeof(string));
                table.Columns.Add("CGST", typeof(string));
                table.Columns.Add("CGSTValue", typeof(string));
                table.Columns.Add("SGST", typeof(string));
                table.Columns.Add("SGSTValue", typeof(string));
                table.Columns.Add("MRP", typeof(string));



                SAMSManager sm = new SAMSManager();
                int sno = 1;
                foreach (SaleDetail sd in saleData.SaleDetails )
                {
                    string details = "";




                    double price = 0;
                    double Amount=0;
                    double sp = 0;
                    string itemAmount="";
                    string saleprice = "";
                    string DisAmount = "";
                    string NetAmount = "";       
                    string cgstValue="";
                    string mrp = "";
                    string sgstValue="";
                    try
                    {
                        //if (App.SaleTaxType == 1)
                        //    Amount = Convert.ToDouble((sd.Quantity * sd.SalePrice) );
                        //else
                        //    Amount = Convert.ToDouble((sd.Quantity * sd.SalePrice) + sd.TaxAmount);
                      
                        itemAmount =  Convert.ToDouble (sd.NetAmount).ToString(specifier);
                        saleprice = sd.SalePrice.ToString(specifier);
                        sp = Math.Round(Convert.ToDouble(sd.SalePrice + (sd.TaxAmount / sd.Quantity)));
                        saleprice =  sp.ToString();
                        mrp = Convert.ToDouble(sd.MRP).ToString();

                        if (sd.DiscountAmount > 0)
                            DisAmount = Convert.ToDouble(sd.DiscountAmount).ToString(specifier);
                        else
                            DisAmount = "";

                        if(App.BillType == 5)
                        {
                            if (DisAmount == "")
                            {
                                if ((sd.MRP - sp) > 0)
                                {
                                    DisAmount = Convert.ToDouble(sd.MRP - sp).ToString();
                                    mrp = sd.MRP.ToString();
                                }                                
                            }
                        }


                        NetAmount = Convert.ToDouble(sd.NetAmount).ToString(specifier);

                        if (sd.CGSTValue > 0)
                        {
                            cgstValue = string.Format("{0}% {1}", sd.CGST, Convert.ToDouble(sd.CGSTValue).ToString(specifier));
                        }
                        if (sd.SGSTValue > 0)
                        {
                            sgstValue = string.Format("{0}% {1}", sd.SGST, Convert.ToDouble(sd.SGSTValue).ToString(specifier));
                        }


                    }
                    catch 
                    {
                    }

                    Product pd = sm.GetProduct(sd.ProductID);

                    string prodName = pd.ProductName;

                    if (App.ShowSize)
                    {
                     prodName +=    "-" + sd.Size;
                    }

                    if (pd.HSN!=null && pd.HSN.Length > 0)
                        details += "HSN: " + pd.HSN;
                    if (pd.ProductTax.ToString().Length > 0)
                    {
                        price = sd.SalePrice - Convert.ToDouble(sd.DiscountAmount);
                        if (App.UseAmountTax && pd.ProductTax > 0 && App.AmountTaxGroups.Contains(pd.ProductGroupID.ToString()) && price >= App.TaxAmountLimitValue)
                            details += " GST:" + App.AmountLimitMaxTax + "%";
                        else
                            details += " GST:" + pd.ProductTax + "%";
                    }

                    if (App.BillType ==1)
                        table.Rows.Add(new object[] { sno, prodName, details, sd.Quantity, saleprice, itemAmount ,mrp});
                    else
                        table.Rows.Add(new object[] { sno, prodName, details, sd.Quantity, saleprice, itemAmount, DisAmount, NetAmount, sd.CGST, cgstValue , sd.SGST, sgstValue ,mrp });
                    sno++;
                }

                if (App.BillType != 4)
                {
                    if (App.BillType == 1)
                    {
                        if (sno <= 4)
                        {
                            for (; sno <= 5; sno++)
                                table.Rows.Add(new object[] { "", "", "", "", "", "" });
                        }
                    }
                    else
                    {
                        if (sno <= 5)
                        {
                            for (; sno <= 6; sno++)
                                table.Rows.Add(new object[] { "", "", "", "", "", "" });
                        }
                    }
                }
                
                data.DataTables.Add(table);

                //DateTime dateTimeStart = DateTime.Now; // start time measure here

                XpsDocument xps = reportDocument.CreateXpsDocument(data);
                documentViewer.Document = xps.GetFixedDocumentSequence();


                if (AutoPrint)
                {
                    PrintDialog printDlg = new PrintDialog();
                    //  PageMediaSize pageMediaSize = new PageMediaSize(doc.PageWidth, doc.PageHeight);
                    IDocumentPaginatorSource idpSource = documentViewer.Document;
                    
                    printDlg.PrintDocument(idpSource.DocumentPaginator, "Bill Report");
                }
                // show the elapsed time in window title
                //Title += " - generated in " + (DateTime.Now - dateTimeStart).TotalMilliseconds + "ms";
            }
            catch (Exception ex)
            {
                // show exception
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.GetType() + "\r\n" + ex.StackTrace, ex.GetType().ToString(), MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }
    }
}
