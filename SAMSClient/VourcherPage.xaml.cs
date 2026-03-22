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
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for VourcherPage.xaml
    /// </summary>
    public partial class VourcherPage : Window
    {
        public int voucherType = 1;
        public int VoucherID = 0;
        public bool IsDirectEntry = true;

        public VourcherPage()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string valMsg = ValidateEntry(GetVoucherData());
            if (valMsg != "")
            {
                MessageBox.Show(valMsg);
            }
            else
            {
                if (VoucherID > 0)
                {
                    SAMSManager sm = new SAMSManager();
                    Voucher vdata = sm.UpdateVoucher(GetVoucherData());

                    if (vdata.VoucherID > 0)
                    {
                        MessageBox.Show("Data updated successfully.");
                        ClearData();
                        PopulateVouchers();
                    }
                }
                else
                {
                    SAMSManager sm = new SAMSManager();
                    Voucher vdata = sm.SaveVoucher(GetVoucherData());

                    if (vdata.VoucherID > 0)
                    {
                        MessageBox.Show("Data saved successfully.");
                        ClearData();
                        PopulateVouchers();
                    }
                }
            }

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult cnf = MessageBox.Show("Are you sure to clear details?", "Confirmation", MessageBoxButton.YesNo);

            if (cnf == MessageBoxResult.Yes)
            {
                ClearData();

                btnSave.IsEnabled = true;
                btnPrint.IsEnabled = false;
            }
        }

        private void ClearData()
        {
            VoucherID = 0;
            dtptransDate.SelectedDate = DateTime.Now;
            txtAmount.Text = "";
            cmbFromLeder.SelectedIndex = -1;
            cmbToLeder.SelectedValue = App.CashLedger;
            txtchqNo.Text = "";
            txtNarration.Text = "";
            lblFromLedgerPlace.Text = "";
            lblToLedgerPlace.Text = "";
            txtManualENo.Text = "";
            GetVoucherNumber();
            cmbFromLeder.Focus();
        }

        private Voucher GetVoucherData()
        {
            Voucher vData = new Voucher();
            vData.BusinessID = App.BusinessID;
            vData.VoucherNo = Convert.ToInt32(txtVoucherNo.Text);
            vData.VoucherID = VoucherID;
            vData.VoucherType = voucherType;
            vData.VoucherDate = Convert.ToDateTime(Convert.ToDateTime(dtptransDate.SelectedDate).ToShortDateString());
            vData.Amount = Convert.ToDouble(txtAmount.Text);
            vData.FromLedger = Convert.ToInt32(cmbFromLeder.SelectedValue);
            vData.ToLedger = Convert.ToInt32(cmbToLeder.SelectedValue);
            vData.ChqNo = txtchqNo.Text;
            vData.Narration = txtNarration.Text;
            vData.ManualVoucherNo = txtManualENo.Text;
            return vData;
        }

        private void SetVoucherData(Voucher vData)
        {
            VoucherID = vData.VoucherID;
            txtVoucherNo.Text = vData.VoucherNo.ToString();
            dtptransDate.SelectedDate = vData.VoucherDate;
            txtAmount.Text = vData.Amount.ToString();
            cmbFromLeder.SelectedValue = vData.FromLedger;
            cmbToLeder.SelectedValue = vData.ToLedger;
            txtchqNo.Text = vData.ChqNo;
            txtNarration.Text = vData.Narration;
            txtManualENo.Text = vData.ManualVoucherNo;
            btnPrint.IsEnabled = true;
            btnLedger.IsEnabled = true;
        }

        private string ValidateEntry(Voucher vData)
        {
            string errMsg = "";

            if (dtptransDate.SelectedDate == null)
                errMsg = "Please select date";
            else
                if (cmbFromLeder.SelectedIndex == -1 || cmbToLeder.SelectedIndex == -1)
                errMsg = "Please select ledger accounts";
            else
                    if (Convert.ToInt32(cmbFromLeder.SelectedValue) == Convert.ToInt32(cmbToLeder.SelectedValue))
                errMsg = "Please select differnt ledger accounts.";
            else

                        if (Convert.ToDouble(txtAmount.Text) == 0)
                errMsg = "Please enter amount";

            SAMSManager sm = new SAMSManager();
            if (!(vData.VoucherID > 0))
                if (sm.ValidateDuplicateVoucherEntry(vData))
                    errMsg = "Receipt/Payment already exists";

            return errMsg;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateLedgers();
            dtptransDate.SelectedDate = DateTime.Now;
            GetVoucherNumber();
            PopulateVouchers();
            cmbToLeder.SelectedValue = App.CashLedger;

            if (voucherType == 1)
            {
                lblPageHeader.Text = "Payments";
                lblFromLedger.Text = "To Account:";
                lblToLedger.Text = "From Account:";
            }
            else
                if (voucherType == 2)
            {
                lblPageHeader.Text = "Receipts";
                lblFromLedger.Text = "From Account:";
                lblToLedger.Text = "To Account:";
            }
            else
            {
                //new types
            }

            ConfigureRoleActions();

        }

        private void ConfigureRoleActions()
        {
            if (App.UserLevel < 9)
            {
                btnDelete.IsEnabled = false;
                if (VoucherID > 0)
                {
                    btnSave.IsEnabled = false;
                }
            }
        }

        private void GetVoucherNumber()
        {
            SAMSManager sm = new SAMSManager();
            txtVoucherNo.Text = sm.GetNextVoucherNumber(voucherType, App.BusinessID).ToString();
        }

        private void PopulateLedgers()
        {
            SAMSManager sm = new SAMSManager();
            IQueryable<Ledger> ledgerList = sm.GetLedgers(App.VoucherLedgerGroup, App.BusinessID);
            cmbFromLeder.ItemsSource = ledgerList;
            cmbToLeder.ItemsSource = ledgerList;
            cmbFromLeder.SelectedIndex = -1;
            cmbToLeder.SelectedIndex = -1;
            sm = null;
        }

        private void PopulateVouchers()
        {
            SAMSManager sm = new SAMSManager();
            IQueryable<Voucher> voucherList = sm.GetVouchersList(voucherType, App.BusinessID);
            attGrid.ItemsSource = voucherList;
        }



        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                VoucherID = Convert.ToInt32(attGrid.SelectedValue);

                SAMSManager sm = new SAMSManager();
                Voucher vData = sm.GetVoucher(VoucherID);
                SetVoucherData(vData);
                ConfigureRoleActions();
                sm = null;
            }
            catch
            {
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (VoucherID > 0)
            {
                MessageBoxResult cnf = MessageBox.Show("Are you sure to delete selected item?", "Delete confirmation", MessageBoxButton.YesNo);

                if (cnf == MessageBoxResult.Yes)
                {
                    SAMSManager sm = new SAMSManager();
                    sm.DeleteVoucher(GetVoucherData());

                    if (cmbFromLeder.SelectedIndex == -1)
                        PopulateVouchers();
                    else
                        GetVouchers(Convert.ToInt32(cmbFromLeder.SelectedValue));
                }
            }
            else
                MessageBox.Show("Please select an itemm to delete");
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFromLeder.SelectedIndex == -1)
                PopulateVouchers();
            else
                GetVouchers(Convert.ToInt32(cmbFromLeder.SelectedValue));
        }

        private void GetVouchers(int ledgerid)
        {
            SAMSManager sm = new SAMSManager();
            IQueryable<Voucher> voucherList = sm.GetVouchersList(voucherType, App.BusinessID, ledgerid);
            attGrid.ItemsSource = voucherList;
        }

        private void btnLedger_Click(object sender, RoutedEventArgs e)
        {
            // Ledger rowData = ((Hyperlink)e.OriginalSource).DataContext as Ledger;

            try
            {
                SAMSManager sm = new SAMSManager();
                Ledger rowData = sm.GetLedger(Convert.ToInt32(cmbFromLeder.SelectedValue));

                DateTime? fdate = sm.GetCustomerLedgerStartDate(rowData.LedgerID);
                if (fdate == null)
                {
                    fdate = Convert.ToDateTime(DateTime.Now.AddDays(-15));
                }



                LedgerReport sPage = new LedgerReport();
                sPage.ledData = rowData;
                sPage.fromDate = Convert.ToDateTime(fdate);
                sPage.toDate = Convert.ToDateTime(DateTime.Now);
                sPage.ShowDialog();
            }
            catch
            {
                MessageBox.Show("Please select ledger");
            }
        }

        private void cmbFromLeder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(cmbFromLeder.SelectedValue) > 0)
                    btnLedger.IsEnabled = true;
                else
                    btnLedger.IsEnabled = false;

                lblFromLedgerPlace.Text = ((Ledger)cmbFromLeder.SelectedItem).Place;
                lblBalance.Text = CommonUtilities.GetLedgerBalance(Convert.ToInt32(cmbFromLeder.SelectedValue));
            }
            catch { }
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                VoucherPrint sPage = new VoucherPrint();
                Voucher vdata = GetVoucherData();
                SAMSManager sm = new SAMSManager();
                vdata.Ledger = sm.GetLedger(Convert.ToInt32(vdata.FromLedger));
                sPage.saleData = vdata;

                sPage.ShowDialog();
            }
            catch { }
        }

        private void cmbToLeder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                lblToLedgerPlace.Text = ((Ledger)cmbToLeder.SelectedItem).Place;
            }
            catch { }
        }
    }
}
