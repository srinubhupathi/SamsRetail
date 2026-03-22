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
using System.Collections;
using System.Globalization;
using SAMSData;
using System.Threading;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for VATReports.xaml
    /// </summary>
    public partial class GSTReports : Window
    {
        SAMSManager sm = new SAMSManager();
        public GSTReports()
        {
            InitializeComponent();
            this.Title = "GST Reports ";// +CommonUtilities.GetBusinessTitle();
        }


  
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var monthList = new[] {new {id="01",Month="JAN"},new {id="02",Month="FEB"},new {id="03",Month="MAR"},
                                    new {id="04",Month="APR"},new {id="05",Month="MAY"}, new {id="06",Month="JUN"},
                                    new {id="07",Month="JUL"},new {id="08",Month="AUG"},new {id="09",Month="SEPT"},
                                    new {id="10",Month="OCT"},new {id="11",Month="NOV"},new {id="12",Month="DEC"}};

            ArrayList yearList = new ArrayList();
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear + 5; i++)
            {
                yearList.Add(i);
            }

            cmbMonth.ItemsSource = monthList;
            cmbYear.ItemsSource = yearList;

            cmbMonth.SelectedIndex= 0;
            cmbYear.SelectedValue = currentYear;


        }

   
        private void btnGSTR1_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnGSTR2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnGST3b_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnPurchases_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB");
                DateTime fromDate = DateTime.Parse("01/" + cmbMonth.SelectedValue.ToString() + "/" + cmbYear.SelectedValue.ToString());
                DateTime toDate = fromDate.AddMonths(1).AddDays(-1);
                SAMSManager sm = new SAMSManager();
                IQueryable<Purchase> pList = sm.GetPurchaseList(fromDate, toDate);
                string retMsg = CommonUtilities.ExportGSTPurchases(cmbMonth.Text, Convert.ToInt32(cmbYear.SelectedValue), pList.Where(x => x.Ledger.TIN.Length > 0).ToList());
                MessageBox.Show(retMsg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "  " + ex.StackTrace);
            }

        }

        private void btnSales_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB");
                DateTime fromDate = DateTime.Parse("01/" + cmbMonth.SelectedValue.ToString() + "/" + cmbYear.SelectedValue.ToString());
                DateTime toDate = fromDate.AddMonths(1).AddDays(-1);
                SAMSManager sm = new SAMSManager();

                List<Sale> sList = sm.GetSaleList(fromDate, toDate);
                string retMsg = CommonUtilities.ExportGSTSalesB2B(cmbMonth.Text, Convert.ToInt32(cmbYear.SelectedValue), sList);
                MessageBox.Show(retMsg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "  " + ex.StackTrace);
            }
        }

        private void btnSales1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB");
                DateTime fromDate = DateTime.Parse("01/" + cmbMonth.SelectedValue.ToString() + "/" + cmbYear.SelectedValue.ToString());
                DateTime toDate = fromDate.AddMonths(1).AddDays(-1);
                SAMSManager sm = new SAMSManager();

                List<Sale> sList = sm.GetSaleListBtoC(fromDate, toDate);
                string retMsg = CommonUtilities.ExportGSTSalesB2C(cmbMonth.Text, Convert.ToInt32(cmbYear.SelectedValue), sList);
                MessageBox.Show(retMsg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "  " + ex.StackTrace);
            }
        }
    }
}
