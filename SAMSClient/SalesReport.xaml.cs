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
    public partial class SalesReport : Window
    {
        private bool _firstActivated = true;
        
        public List<SaleDetailsView> saleData;
        public DateTime toDate;
        public DateTime fromDate;


        public SalesReport()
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

                StreamReader reader = new StreamReader(new FileStream(@"Templates\Salereportbycode.xaml", FileMode.Open, FileAccess.Read));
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
                data.ReportDocumentValues.Add("ReportName", "Sales Report By Sales Code");
                data.ReportDocumentValues.Add("BusinessDescription", App.businessData.Description);

               
               

                //// sample table "Ean"
                DataTable table = new DataTable("LedgerData");
                table.Columns.Add("SalesCode", typeof(string));
                table.Columns.Add("Date", typeof(string));
                table.Columns.Add("BillNo", typeof(string));
                table.Columns.Add("Product", typeof(string));               
                table.Columns.Add("Amount", typeof(string));

                SAMSManager sm = new SAMSManager();              

                foreach (SaleDetailsView lj in saleData)
                {
                    string Debit="", Credit="", tdate="";
                    if (lj.NetAmount >0)
                     Debit = Convert.ToDouble( lj.NetAmount).ToString(specifier);
                                    
                    if (lj.TransactionDate !=DateTime.MinValue)
                    {
                        tdate = Convert.ToDateTime( lj.TransactionDate).ToString("dd-MMM-yyyy");
                    }
                    

                    table.Rows.Add(new object[] {lj.IDNumber, tdate, lj.billNo, lj.ProductName, Debit});
                    
                }

                data.DataTables.Add(table);

                var codeList = from p in saleData
                               group p by new { p.IDNumber }
                                into pgrp
                               select new SaleDetailsView
                               {
                                   SaleCategory = pgrp.Key.IDNumber,
                                   NetAmount = pgrp.Sum(x => x.NetAmount)
                               };
                //// sample table "Ean"
                DataTable table1 = new DataTable("SummaryData");
                table1.Columns.Add("SalesCode", typeof(string));
                table1.Columns.Add("Amount", typeof(string));

                
                foreach (var  lj in codeList)
                {
                    string Debit = "", Credit = "", tdate = "";
                    if (lj.NetAmount > 0)
                        Debit = Convert.ToDouble(lj.NetAmount).ToString(specifier);                  

                    table1.Rows.Add(new object[] { lj.SaleCategory, Debit });

                }
                

                data.DataTables.Add(table1);

                double totDebitAmount = 0;


                try
                {
                    totDebitAmount = Convert.ToDouble(saleData.Sum(m => m.NetAmount));
                }
                catch
                {
                }

                data.ReportDocumentValues.Add("TotalDebit", totDebitAmount.ToString(specifier));

                             
                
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
