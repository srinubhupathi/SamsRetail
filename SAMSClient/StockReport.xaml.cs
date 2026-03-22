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
    /// Interaction logic for LedgerReport.xaml
    /// </summary>
    public partial class StockReport : Window
    {
        private bool _firstActivated = true;
        
        public string category;
        public DateTime toDate;
        public DateTime fromDate;
        internal List<ProductStockDetails> ProdStockList;

        public StockReport()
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
                if (App.IsEnabledRetailModule)
                    reader = new StreamReader(new FileStream(@"Templates\StockReportRetail.xaml", FileMode.Open, FileAccess.Read));
                else
                    reader = new StreamReader(new FileStream(@"Templates\StockReport.xaml", FileMode.Open, FileAccess.Read));

                reportDocument.XamlData = reader.ReadToEnd();
                reportDocument.XamlImagePath = System.IO.Path.Combine(Environment.CurrentDirectory, @"Templates\");
                reader.Close();

                ReportData data = new ReportData();

                // set constant document values
                data.ReportDocumentValues.Add("BusinessName", App.businessData.BusinessName);
                data.ReportDocumentValues.Add("FromDate", fromDate.ToString("dd-MMM-yyyy"));
                data.ReportDocumentValues.Add("ToDate", toDate.ToString("dd-MMM-yyyy"));
                //string specifier = "G";
                string specifier = "#,0#.00#;(#,0#.00#)";
                data.ReportDocumentValues.Add("ReportName", "Stock Report");
                data.ReportDocumentValues.Add("BusinessDescription", App.businessData.Description);
                data.ReportDocumentValues.Add("Address1", App.businessData.Address1);
                data.ReportDocumentValues.Add("Place", App.businessData.Place);
                data.ReportDocumentValues.Add("Phone", App.businessData.Phone1);
                data.ReportDocumentValues.Add("TIN", App.businessData.TIN);
                data.ReportDocumentValues.Add("ProductCategory", category);

                double? stockValue = ProdStockList.Sum(m => m.StockValue);
                data.ReportDocumentValues.Add("StockValue", Convert.ToDouble(stockValue).ToString(specifier));

                //// sample table "Ean"
                DataTable table = new DataTable("StockData");
                table.Columns.Add("ProductName", typeof(string));
                table.Columns.Add("Model", typeof(string));
                table.Columns.Add("Color", typeof(string));
                table.Columns.Add("OB", typeof(string));
                table.Columns.Add("Purchase", typeof(string));
                table.Columns.Add("Sale", typeof(string));
                table.Columns.Add("Balance", typeof(string));
                table.Columns.Add("MRP", typeof(string));
                table.Columns.Add("PurchasePrice", typeof(string));
                table.Columns.Add("StockValue", typeof(string));
                //SAMSManager sm = new SAMSManager();
                //List<LedgerJournal> ljlist = sm.GetLedgerJournalswithOB(App.BusinessID, ledData.LedgerID, fromDate, toDate);
                //Double ob=sm.GetLedgerOB(App.BusinessID, ledData.LedgerID, fromDate);

                //if (ob > 0)
                //{

                //    table.Rows.Add(new object[] { "", "", "", "Openning Balance", ob, ""});
                //}
                //else
                //{
                //    table.Rows.Add(new object[] { "", "", "", "Openning Balance", "", abs( });
                //}

                foreach (ProductStockDetails psd in ProdStockList)
                {
                    //string ob="", purchase="", sale="", balance="";
                    //if (psd.OB > 0)
                    //    ob = psd.OB;

                    //if (psd.Purchase > 0)
                    //    purchase = psd.OB;
                    //if (psd.OB > 0)
                    //    ob = psd.OB;
                    //if (psd.OB > 0)
                    //    ob = psd.OB;

                    //if (psd.OB > 0)
                    //    ob = psd.OB;


                    table.Rows.Add(new object[] { psd.ProdcutName, psd.Model, psd.Size, psd.OB, psd.Purchase, psd.Sale, psd.Balance, psd.MRP, Convert.ToDouble(psd.PurchasePrice).ToString(specifier), Convert.ToDouble(psd.StockValue).ToString(specifier) });

                }
                try
                {
                    int ob = 0, purchase = 0, sale = 0, balance = 0;
                    ob = (int)ProdStockList.Sum(x => x.OB);
                    purchase = (int)ProdStockList.Sum(x => x.Purchase);
                    sale = (int)ProdStockList.Sum(x => x.Sale);
                    balance = ob + purchase - sale;
                    table.Rows.Add(new object[] { "", "", "", "", "", "", "", "" ,"", ""});
                    table.Rows.Add(new object[] { "      TOTAL", "", "", ob, purchase, sale, balance, "","", stockValue });
                }
                catch { }

                data.DataTables.Add(table);

                
                //DateTime dateTimeStart = DateTime.Now; // start time measure here

                XpsDocument xps = reportDocument.CreateXpsDocument(data);
                documentViewer.Document = xps.GetFixedDocumentSequence();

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
