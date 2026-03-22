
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
    /// Interaction logic for BarcodeReportPage.xaml
    /// </summary>
    public partial class BarcodeReportPage : Window
    {
        internal List<BarCodeItem> bcList;

        public int startCount = 0;


        private bool _firstActivated = true;

        public BarcodeReportPage()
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
                    reader = new StreamReader(new FileStream(@"Templates\BarcodeReport111.xaml", FileMode.Open, FileAccess.Read));
                else
                    reader = new StreamReader(new FileStream(@"Templates\BarcodeReport.xaml", FileMode.Open, FileAccess.Read));

                reportDocument.XamlData = reader.ReadToEnd();
                reportDocument.XamlImagePath = System.IO.Path.Combine(Environment.CurrentDirectory, @"Templates\");
                reader.Close();

                ReportData data = new ReportData();

                // set constant document values
                data.ReportDocumentValues.Add("BusinessName", App.businessData.BusinessName);
                data.ReportDocumentValues.Add("BusinessPhone", " C.C.No.: " + App.businessData.Phone1);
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
                table.Columns.Add("Column1Text1", typeof(string));
                table.Columns.Add("Column2Text1", typeof(string));
                table.Columns.Add("Column3Text1", typeof(string));
                table.Columns.Add("Column4Text1", typeof(string));
                table.Columns.Add("Column5Text1", typeof(string));      

                SAMSManager sm = new SAMSManager();
                int sno = 1;
                int subCnt = 0;

                string column1 = "", column2 = "", column3 = "", column4 = "", column5 = "";
                string column1Text = "", column2Text = "", column3Text = "", column4Text = "", column5Text = "";
                string column1Text1 = "", column2Text1 = "", column3Text1 = "", column4Text1 = "", column5Text1 = "";
                //string column1Header = "", column2Header = "", column3Header = "", column5Header = "", column6Header = "";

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
                                    column1Text1 = bc.Line2;
                                    break;
                                }
                            case 1:
                                {
                                    column2 = bc.CodeName;
                                    column2Text = bc.CodeText;
                                    column2Text1 = bc.Line2;
                                    break;
                                }
                            case 2:
                                {
                                    column3 = bc.CodeName;
                                    column3Text = bc.CodeText;
                                    column3Text1 = bc.Line2;
                                    break;
                                }
                            case 3:
                                {
                                    column4 = bc.CodeName;
                                    column4Text = bc.CodeText;
                                    column4Text1 = bc.Line2;
                                    break;
                                }
                            case 4:
                                {
                                    column5 = bc.CodeName;
                                    column5Text = bc.CodeText;
                                    column5Text1 = bc.Line2;
                                    break;
                                }
                        }

                        subCnt = (subCnt + 1) % 5;
                        if (subCnt == 0)
                        {
                            table.Rows.Add(new object[] { column1, column2, column3, column4, column5, column1Text, column2Text, column3Text, column4Text, column5Text, column1Text1, column2Text1, column3Text1, column4Text1, column5Text1 });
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
                            column1Text1 = "";
                            column2Text1 = "";
                            column3Text1 = "";
                            column4Text1 = "";
                            column5Text1 = "";
                        }
                    }
                }

                if (subCnt != 0)
                {
                    table.Rows.Add(new object[] { column1, column2, column3, column4, column5, column1Text, column2Text, column3Text, column4Text, column5Text, column1Text1, column2Text1, column3Text1, column4Text1, column5Text1 });
                }

                int totCnt = 0;
                try
                {
                    totCnt = Convert.ToInt32(bcList.Sum(m => m.PrintCount));
                    totCnt = totCnt + startCount;
                    App.LastPrintCount = totCnt % 65;
                }
                catch
                {

                    App.LastPrintCount = 0;
                }

                

                data.DataTables.Add(table);

                //DateTime dateTimeStart = DateTime.Now; // start time measure here

                XpsDocument xps = reportDocument.CreateXpsDocument(data);
                documentViewer.Document = xps.GetFixedDocumentSequence();

                //documentViewer.Print();

                // show the elapsed time in window title
                //Title += " - generated in " + (DateTime.Now - dateTimeStart).TotalMilliseconds + "ms";
            }
            catch (Exception ex)
            {
                // show exception
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.GetType() + "\r\n" + ex.StackTrace, ex.GetType().ToString(), MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }

        private void documentViewer_PageViewsChanged(object sender, EventArgs e)
        {

        }

        //protected override void OnPrintCommand()
        //{
        //    PrintDialog printDialog = new PrintDialog();

        //    // set up initial values for printDialog
        //    printDialog.UserPageRangeEnabled = true;
        //    printDialog.PrintTicket = printDialog.PrintQueue.UserPrintTicket;
        //    printDialog.PrintTicket.PageOrientation = PageOrientation.Portrait;
        //    printDialog.PrintQueue = LocalPrintServer.GetDefaultPrintQueue();
        //    if (printDialog.ShowDialog() == true)
        //    {
        //        this.PerformPrintRun(printDialog);
        //    }
        //}
    }
}
