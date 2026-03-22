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
    public partial class DaybookReport : Window
    {
        private bool _firstActivated = true;
        
        public Ledger ledData;
        public DateTime toDate;
        public DateTime fromDate;


        public DaybookReport()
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

                StreamReader reader = new StreamReader(new FileStream(@"Templates\DaybookReport.xaml", FileMode.Open, FileAccess.Read));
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
                data.ReportDocumentValues.Add("ReportName", "Daybook Report");
                data.ReportDocumentValues.Add("BusinessDescription", App.businessData.Description);
                data.ReportDocumentValues.Add("Address1", App.businessData.Address1);
                data.ReportDocumentValues.Add("Place", App.businessData.Place);
                data.ReportDocumentValues.Add("Phone", App.businessData.Phone1);
                data.ReportDocumentValues.Add("TIN", App.businessData.TIN);
               
                
                //// sample table "Ean"
                DataTable table = new DataTable("LedgerData");
                table.Columns.Add("Date", typeof(string));
                table.Columns.Add("RecType", typeof(string));
                table.Columns.Add("Ledger", typeof(string));
                table.Columns.Add("ChqNo", typeof(string));
                table.Columns.Add("Narration", typeof(string));
                table.Columns.Add("Debit", typeof(string));
                table.Columns.Add("Credit", typeof(string));

                SAMSManager sm = new SAMSManager();
                List<LedgerJournal> ljlist = sm.GetLedgerJournals(App.BusinessID, fromDate, toDate).ToList();
                

                foreach (LedgerJournal lj in ljlist)
                {
                    string Debit="", Credit="", tdate="";
                    if (lj.DrAmount >0)
                     Debit = lj.DrAmount.ToString(specifier);

                    if (lj.CrAmount>0)
                     Credit = lj.CrAmount.ToString(specifier);
                    if (lj.TransactionDate !=DateTime.MinValue)
                    {
                        tdate = lj.TransactionDate.ToString("dd-MMM-yyyy");
                    }
                    

                    table.Rows.Add(new object[] {tdate, lj.EntryType,lj.Ledger.LedgerName,  lj.ChequeNo, lj.Narration, Debit, Credit });
                    
                }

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
