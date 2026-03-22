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
    public partial class OutStandingReport : Window
    {
        private bool _firstActivated = true;

        public List<Ledger> ledgerList;
        public DateTime toDate;
        public DateTime fromDate;
        public string ReportHeading;
        public int ReportType = 0;

        public OutStandingReport()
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

                StreamReader reader = new StreamReader(new FileStream(@"Templates\OutStandingReport.xaml", FileMode.Open, FileAccess.Read));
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
                data.ReportDocumentValues.Add("ReportName", ReportHeading);
                data.ReportDocumentValues.Add("BusinessDescription", App.businessData.Description);
                data.ReportDocumentValues.Add("Address1", App.businessData.Address1);
                data.ReportDocumentValues.Add("Place", App.businessData.Place);
                data.ReportDocumentValues.Add("Phone", App.businessData.Phone1);
                data.ReportDocumentValues.Add("TIN", App.businessData.TIN);




                //// sample table "Ean"
                DataTable table = new DataTable("LedgerData");

                table.Columns.Add("LedgerName", typeof(string));
                table.Columns.Add("Place", typeof(string));
                table.Columns.Add("Debit", typeof(string));
                table.Columns.Add("Credit", typeof(string));
                table.Columns.Add("LedgerGroup", typeof(string));

                //if (ReportType == 3) //trail balance
                //{
                //    SAMSManager sm = new SAMSManager();
                //   double ob = sm.GetDaybookOB(App.BusinessID, toDate.AddDays(1));
                //    Ledger lg = new Ledger();
                //    lg.LedgerName = "Daybook closing balance:";
                //    lg.OpenningBalanceType = 2;
                //    lg.OpenningBalance = ob;
                //    ledgerList.Add(lg);
                //}


                foreach (Ledger lj in ledgerList)
                {
                    string Debit = "", Credit = "", tdate = "";

                    if (lj.OpenningBalanceType == 2)
                        Debit =  Convert.ToDouble ( lj.OpenningBalance).ToString(App.specifier, App.CurrencyFormat);

                    if (lj.OpenningBalanceType == 1)
                        Credit = Convert.ToDouble ( lj.OpenningBalance).ToString(App.specifier, App.CurrencyFormat);

                    table.Rows.Add(new object[] { lj.LedgerName, lj.Place, Debit, Credit,""});

                }

                data.DataTables.Add(table);

                double totDebitAmount = 0;
                double totCreditAmount = 0;
             
                try
                {
                    totDebitAmount = Convert.ToDouble((from a in ledgerList
                                                       where a.OpenningBalanceType == 2
                                                       select a.OpenningBalance).Sum());

                    totCreditAmount = Convert.ToDouble((from a in ledgerList
                                                        where a.OpenningBalanceType == 1
                                                        select a.OpenningBalance).Sum());
                }
                catch
                {
                }

                data.ReportDocumentValues.Add("TotalDebit", totDebitAmount.ToString(App.specifier, App.CurrencyFormat));
                data.ReportDocumentValues.Add("TotalCredit", totCreditAmount.ToString(App.specifier, App.CurrencyFormat));

                double totBalance = totCreditAmount - totDebitAmount;
                string totBalanceStr = totBalance > 0 ?  totBalance.ToString(App.specifier, App.CurrencyFormat) + " Cr" :  Math.Abs(totBalance).ToString(App.specifier, App.CurrencyFormat) + " Dr";
                data.ReportDocumentValues.Add("TotalBalance", totBalanceStr);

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
