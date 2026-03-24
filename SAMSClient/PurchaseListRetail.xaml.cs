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

namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for PurchaseList.xaml
    /// </summary>
    public partial class PurchaseListRetail : Window
    {
        SAMSManager sm = new SAMSManager();
        List<PurchseDetailsView> purchaseItemsList = new List<PurchseDetailsView>();
        IQueryable<Purchase> purList;
        public PurchaseListRetail()
        {
            InitializeComponent();

            dtpFromDate.SelectedDate = DateTime.Now.AddDays(-15);
            dtpToDate.SelectedDate = DateTime.Now;
            PopulateSections();
            PopulateVendors();

            PopulatePurchaes();
        }

        private void PopulatePurchaes()
        {
            purList = sm.GetPurchaseList(dtpFromDate.SelectedDate, dtpToDate.SelectedDate ,Convert.ToInt32(cmbProductCategory.SelectedValue),Convert.ToInt32(cmbVendors.SelectedValue));

            attGrid.ItemsSource = purList;
        }


        private void PopulateSections()
        {
            IQueryable<SAMSData.Section> sectionList = sm.GetSections(App.BusinessID);
            SAMSData.Section sec = new SAMSData.Section();
            sec.SectionID = 0;
            sec.SectionName ="All";

            List<SAMSData.Section> secLlist = sectionList.ToList();
            secLlist.Insert(0,sec);

            cmbProductCategory.ItemsSource = secLlist;            
            cmbProductCategory.SelectedIndex = 0;
        }

        private void PopulateVendors()
        {
            IQueryable<Ledger> vendorList= sm.GetLedgers(App.VendorsLedgerGroup,App.BusinessID );
            Ledger AllVendor = new Ledger();
            AllVendor.LedgerID = 0;
            AllVendor.LedgerName = "All";

            List<Ledger> ledgerList = vendorList.ToList();
            ledgerList.Insert(0, AllVendor);

            cmbVendors.ItemsSource = ledgerList;
            cmbVendors.SelectedIndex = 0;
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            PopulatePurchaes();
        }

        private void OnHyperlinkClick(Object sender, RoutedEventArgs e)
        {
            Purchase  rowData = ((Hyperlink)e.OriginalSource).DataContext as Purchase ;

            PurchasePageRetailGST purchPage = new PurchasePageRetailGST();
            purchPage.purchaseID = rowData.PurchaseID;
            purchPage.ShowDialog();

        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportPurchaseList(purList.ToList(), Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
            cu = null;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
