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
    public partial class VoucherPrint  : Window
    {
        public Voucher  saleData;        

        private bool _firstActivated = true;
        public VoucherPrint()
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
                
                reader = new StreamReader(new FileStream(@"Templates\VoucherReport.xaml", FileMode.Open, FileAccess.Read));
                
                reportDocument.XamlData = reader.ReadToEnd();
                reportDocument.XamlImagePath = System.IO.Path.Combine(Environment.CurrentDirectory, @"Templates\");
                reader.Close();

                ReportData data = new ReportData();

                // set constant document values
                data.ReportDocumentValues.Add("BusinessName", App.businessData.BusinessName ); 
                data.ReportDocumentValues.Add("BillNo", saleData.VoucherNo  ); 
                data.ReportDocumentValues.Add("BillDate",  Convert.ToDateTime(saleData.VoucherDate).ToString("dd-MMM-yyyy"));
                string billtype = "";

                if (saleData.VoucherType  == 1)
                    billtype = "PAYMENT SLIP";
                else 
                    if (saleData.VoucherType==2)
                    billtype = "RECEIPT SLIP";
                
                else
                    billtype = "TRANSACTION SLIP (" + saleData.ManualVoucherNo.ToUpper()  + ")" ;
                //string specifier = "G";
                string specifier = "#,0#.00#;(#,0#.00#)";
                data.ReportDocumentValues.Add("BillType", billtype);
                data.ReportDocumentValues.Add("BusinessDescription",  App.businessData.Description );
                data.ReportDocumentValues.Add("Address1",  App.businessData.Address1 );
                data.ReportDocumentValues.Add("Place",  App.businessData.Place );
                data.ReportDocumentValues.Add("Phone", App.businessData.Phone1 );
                data.ReportDocumentValues.Add("TIN", App.businessData.TIN );
                data.ReportDocumentValues.Add("CustName", saleData.Ledger.LedgerName );
                data.ReportDocumentValues.Add("CustAddress", saleData.Ledger.Address  );
                data.ReportDocumentValues.Add("CustPlace", saleData.Ledger.Place);
                data.ReportDocumentValues.Add("CustPhone", saleData.Ledger.Phone1);
                data.ReportDocumentValues.Add("BillAmount",Convert.ToDouble(saleData.Amount).ToString(specifier));
                data.ReportDocumentValues.Add("Description", saleData.Narration);

                if (saleData.VoucherType ==3)
                    data.ReportDocumentValues.Add("AmtDesc", "Weight(gms)");
                else
                    data.ReportDocumentValues.Add("AmtDesc", "Amount");
         
             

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
