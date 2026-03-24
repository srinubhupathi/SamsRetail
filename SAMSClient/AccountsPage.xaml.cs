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
    /// Interaction logic for AccountsPage.xaml
    /// </summary>
    public partial class AccountsPage : Window
    {
        int ledgerID = 0;

        public AccountsPage()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateLedgerGroups();
            PopulateLedgers();
            dtptransDate.SelectedDate = DateTime.Now;
            PopulateOBTypes();
        }

        private void PopulateLedgers()
        {
            SAMSManager sm = new SAMSManager();
            IQueryable<Ledger> ledgerList = sm.GetLedgers(App.BusinessID);
            attGrid.ItemsSource = ledgerList;
            sm = null;
        }

        private void PopulateLedgerGroups()
        {
            SAMSManager sm = new SAMSManager();
            cmbLedgerGroups.ItemsSource = sm.GetLedgerGroups();
            cmbLedgerGroups.SelectedIndex = 0;
            sm = null;
        }
        private void PopulateOBTypes()
        {
            var obTypeList = new[] { new { ID = 1, OBTypeName = "CREDIT" }, new { ID = 2, OBTypeName = "DEBIT" } };
            cmbOBType.ItemsSource = obTypeList;
            cmbOBType.SelectedIndex = 0;
        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ledgerID = Convert.ToInt32(attGrid.SelectedValue);

                SAMSManager sm = new SAMSManager();
                Ledger ledData = sm.GetLedger(ledgerID);
                PopulateLedgerData(ledData);
                sm = null;
            }
            catch
            {
            }
        }

        private void PopulateLedgerData(Ledger ledData)
        {
            cmbLedgerGroups.SelectedValue = ledData.LedgerGroupID;
            txtLedgerName.Text = ledData.LedgerName;
            txtAddress.Text = ledData.Address;
            txtPlace.Text = ledData.Place;
            txtState.Text = ledData.State;
            txtPin.Text = ledData.Pin;
            txtPhone.Text = ledData.Phone1;
            txtEmail.Text = ledData.Email;
            try
            {
                dtptransDate.SelectedDate = ledData.CreatedDate;
            }
            catch
            {
                dtptransDate.SelectedDate = DateTime.Now;
            }
            txtPAN.Text = ledData.PAN;
            txtTIN.Text = ledData.TIN;
            txtStax.Text = ledData.STax;
            txtCST.Text = ledData.CST;
            try
            {
                txtOB.Text = ledData.OpenningBalance.ToString();
            }
            catch
            {
                txtOB.Text = "0";
            }
            try
            {
                cmbOBType.SelectedValue = ledData.OpenningBalanceType;
            }
            catch
            {
                cmbOBType.SelectedValue = 0;
            }

            try
            {
                chkStatus.IsChecked = ledData.Status;
            }
            catch
            {
                chkStatus.IsChecked = false;
            }

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SAMSManager sm = new SAMSManager();
            string validateMsg = ValidateLedgerData();
            if (validateMsg != "")
            {
                MessageBox.Show(validateMsg);
            }
            else
            {
                if (ledgerID > 0)
                {
                    sm.UpdateLedger(GetLedgerData());
                    MessageBox.Show("Account data updated");
                    PopulateLedgers();
                }
                else
                {
                    sm.SaveLedger(GetLedgerData());
                    MessageBox.Show("Account data saved");
                    PopulateLedgers();
                }
            }
        }


        private Ledger GetLedgerData()
        {
            Ledger ledData = new Ledger();
            ledData.MasterBusinessID = App.BusinessID;
            ledData.LedgerID = ledgerID;
            ledData.LedgerGroupID = Convert.ToInt32(cmbLedgerGroups.SelectedValue);
            ledData.LedgerName = txtLedgerName.Text;
            ledData.Address = txtAddress.Text;
            ledData.Place = txtPlace.Text;
            ledData.State = txtState.Text;
            ledData.Pin = txtPin.Text;
            ledData.Phone1 = txtPhone.Text;
            ledData.Email = txtEmail.Text;
            try
            {
                ledData.CreatedDate = dtptransDate.SelectedDate;
            }
            catch
            {
                ledData.CreatedDate = DateTime.Now;
            }
            ledData.PAN = txtPAN.Text;
            ledData.TIN = txtTIN.Text;
            ledData.STax = txtStax.Text;
            ledData.CST = txtCST.Text;
            try
            {
                ledData.OpenningBalance = Convert.ToDouble(txtOB.Text);
            }
            catch
            {
                ledData.OpenningBalance = 0;
            }
            try
            {
                ledData.OpenningBalanceType = Convert.ToInt32(cmbOBType.SelectedValue);
            }
            catch
            {
                ledData.OpenningBalanceType = 1;
            }

            try
            {
                ledData.Status = chkStatus.IsChecked;
            }
            catch
            {
                ledData.Status = false;
            }

            return ledData;
        }

        private string ValidateLedgerData()
        {
            string errMsg = "";

            if (cmbLedgerGroups.SelectedIndex == -1)
                errMsg = "Please select Account Group";
            else
                if (txtLedgerName.Text.Trim() == "")
                    errMsg = "Please enter Account Name";
                else
                {
                    SAMSManager sm = new SAMSManager();
                    if (sm.IsLedgerExists(ledgerID, App.BusinessID, txtLedgerName.Text.Trim()))
                    {
                        errMsg = "Account name already exists";
                    }
                }

            return errMsg;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
             MessageBoxResult cnf = MessageBox.Show("Are you sure to clear data?", "Confirmation", MessageBoxButton.YesNo);

             if (cnf == MessageBoxResult.Yes)
             {
                 ClearProductDetails();
             }
        }

        private void ClearProductDetails()
        {
            ledgerID = 0;
            txtLedgerName.Text = "";
            txtAddress.Text = "";
            txtPlace.Text = "";
            txtState.Text = "";
            txtPin.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";

            dtptransDate.SelectedDate = DateTime.Now;

            txtPAN.Text = "";
            txtTIN.Text = "";
            txtStax.Text = "";
            txtCST.Text = "";
            txtOB.Text = "0";
            cmbOBType.SelectedValue = 1;
            chkStatus.IsChecked = true;

            txtLedgerName.Focus();


        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
