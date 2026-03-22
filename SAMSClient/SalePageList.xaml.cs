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
using SAMSData;
using System.Net.Mail;

namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for SalePageList.xaml
    /// </summary>
    /// 
    public partial class SalePageList : Window
    {
        SAMSManager sm = new SAMSManager();
        IQueryable<Sale> saleList;
        //List<SaleDetailsView> purchaseItemsList = new List<PurchseDetailsView>();
        public SalePageList()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dtpFromDate.SelectedDate = DateTime.Now.AddDays(-5);
            dtpToDate.SelectedDate = DateTime.Now;
            PopulateSections();
            PopulateBillTypes();
            PopulateSales();
        }

        private void PopulateSales()
        {
            saleList = sm.GetSaleList(dtpFromDate.SelectedDate, dtpToDate.SelectedDate, Convert.ToInt32(cmbProductCategory.SelectedValue), Convert.ToInt32(cmbBillType.SelectedValue));            
            
            attGrid.ItemsSource = saleList;

            try
            {
                if (saleList.Count() > 0)
                    btnExport.IsEnabled = true;
                else
                    btnExport.IsEnabled = false;
            }
            catch
            {
            }
        }

        private void PopulateBillTypes()
        {
                var billTypeList = new[] {new {id=0,BillType="All"}, new { id = 1, BillType = "CASH" }, new { id = 2, BillType = "CREDIT" } };
                cmbBillType.ItemsSource = billTypeList;
                cmbBillType.SelectedIndex = 0;
        }

        private void PopulateSections()
        {
            IQueryable<SAMSData.Section> sectionList = sm.GetSections(App.BusinessID);
            SAMSData.Section sec = new SAMSData.Section();
            sec.SectionID = 0;
            sec.SectionName = "All";

            List<SAMSData.Section> secLlist = sectionList.ToList();
            secLlist.Insert(0, sec);

            cmbProductCategory.ItemsSource = secLlist;
            cmbProductCategory.SelectedIndex = 0;
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            PopulateSales();
        }


        private void OnHyperlinkClick(Object sender, RoutedEventArgs e)
        {
            Sale rowData = ((Hyperlink)e.OriginalSource).DataContext as Sale;

            SalePage sPage = new SalePage();
            sPage.salesID = rowData.SalesID;
            sPage.ShowDialog();

        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnEmail_Click(object sender, RoutedEventArgs e)
        {
            //MailMessage msg = new MailMessage();
            //msg.From = new  MailAddress("test");
            //msg.To.Add( new MailAddress("bhupathi123@gmail.com"));
            //msg.Subject = "Sale details";
            //msg.Body = "body";
            //msg.IsBodyHtml = true;
            //msg.Priority = MailPriority.Normal;
            //SmtpClient smt = new SmtpClient();

            ////smt.Credentials = new NetPipeStyleUriParser.  NetworkCredential("vbcsindent@gmail.com", "vbcs2010");
            //smt.Port = 587;
            //smt.Host = "smtp.gmail.com";



        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            CommonUtilities cu = new CommonUtilities();
            string msg = cu.ExportSaleList(saleList, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            MessageBox.Show(msg);
            cu = null;
        }
       

    }
}
