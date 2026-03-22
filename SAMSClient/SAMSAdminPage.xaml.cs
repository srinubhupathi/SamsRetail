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
    public partial class SAMSAdminPage : Window
    {
        SAMSManager sm = new SAMSManager();
        int businessID = 0;
        public SAMSAdminPage()
        {
            InitializeComponent();
        }

      private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            Business bd = sm.GetBusiness();
            if (bd != null)
            {
                businessID = bd.BusinessID;
                PopulateBusinessData(bd);                
            }
        }

      private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
         
            }
            catch
            {
            }
        }

      private void PopulateBusinessData(Business bdata)
        {            
            txtLedgerName.Text = SAMSSecurity.DecryptString(bdata.BusinessName);
            txtAddress.Text = SAMSSecurity.DecryptString(bdata.Address1);
            txtPlace.Text = SAMSSecurity.DecryptString(bdata.Place);            
            txtPhone.Text = SAMSSecurity.DecryptString(bdata.Phone1);
            txtEmail.Text = SAMSSecurity.DecryptString(bdata.Email);
            txtState.Text =SAMSSecurity.DecryptString(bdata.State);
            txtDescription.Text = SAMSSecurity.DecryptString(bdata.Description);
            txtManager.Text = SAMSSecurity.DecryptString(bdata.ManagerName);
            txtPAN.Text = SAMSSecurity.DecryptString(bdata.PAN);
            txtTIN.Text = SAMSSecurity.DecryptString(bdata.TIN);
            txtStax.Text = SAMSSecurity.DecryptString(bdata.STAX);
            txtCST.Text = SAMSSecurity.DecryptString(bdata.CST);
            txtbc.Text = SAMSSecurity.DecryptString(bdata.Other1);
            
            try
            {
                dtptransDate.SelectedDate = Convert.ToDateTime(SAMSSecurity.DecryptString(bdata.Other2));
            }
            catch
            {
                dtptransDate.SelectedDate = DateTime.Now;
            }
           
            

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtLedgerName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter business name");
            }
            else
            {
                Business bd = GetBusinessData();
                if (bd.BusinessID > 0)
                {
                    sm.UpdateBusiness(bd);
                    MessageBox.Show("Data updated");
                }
                else
                {
                    sm.SaveBusiness(bd);
                    MessageBox.Show("Data saved");
                }
            }

        }

        private Business GetBusinessData()
        {
            Business bdata = new Business();
            if (businessID > 0)
                bdata.BusinessID = businessID;

            bdata.BusinessName = SAMSSecurity.EncryptString(txtLedgerName.Text);
            bdata.Address1 = SAMSSecurity.EncryptString(txtAddress.Text);
            bdata.Place = SAMSSecurity.EncryptString(txtPlace.Text);
            bdata.Phone1 = SAMSSecurity.EncryptString(txtPhone.Text);
            bdata.Email = SAMSSecurity.EncryptString(txtEmail.Text);
            bdata.State = SAMSSecurity.EncryptString(txtState.Text);
            bdata.Description = SAMSSecurity.EncryptString(txtDescription.Text);
            bdata.ManagerName = SAMSSecurity.EncryptString(txtManager.Text);
            bdata.PAN = SAMSSecurity.EncryptString(txtPAN.Text);
            bdata.TIN = SAMSSecurity.EncryptString(txtTIN.Text);
            bdata.STAX = SAMSSecurity.EncryptString(txtStax.Text);
            bdata.CST = SAMSSecurity.EncryptString(txtCST.Text);
            bdata.Other2 = SAMSSecurity.EncryptString(dtptransDate.SelectedDate.ToString());
            bdata.Other1 = SAMSSecurity.EncryptString(txtbc.Text);
            return bdata;
        }


        //private Ledger GetLedgerData()
        //{
        //    Ledger ledData = new Ledger();
        //    ledData.MasterBusinessID = App.BusinessID;
        //    ledData.LedgerID = ledgerID;
        //    ledData.LedgerGroupID = Convert.ToInt32(cmbLedgerGroups.SelectedValue);
        //    ledData.LedgerName = txtLedgerName.Text;
        //    ledData.Address = txtAddress.Text;
        //    ledData.Place = txtPlace.Text;
        //    ledData.State = txtState.Text;
        //    ledData.Pin = txtPin.Text;
        //    ledData.Phone1 = txtPhone.Text;
        //    ledData.Email = txtEmail.Text;
        //    try
        //    {
        //        ledData.CreatedDate = dtptransDate.SelectedDate;
        //    }
        //    catch
        //    {
        //        ledData.CreatedDate = DateTime.Now;
        //    }
        //    ledData.PAN = txtPAN.Text;
        //    ledData.TIN = txtTIN.Text;
        //    ledData.STax = txtStax.Text;
        //    ledData.CST = txtCST.Text;
        //    try
        //    {
        //        ledData.OpenningBalance = Convert.ToDouble(txtOB.Text);
        //    }
        //    catch
        //    {
        //        ledData.OpenningBalance = 0;
        //    }
        //    try
        //    {
        //        ledData.OpenningBalanceType = Convert.ToInt32(cmbOBType.SelectedValue);
        //    }
        //    catch
        //    {
        //        ledData.OpenningBalanceType = 1;
        //    }

        //    try
        //    {
        //        ledData.Status = chkStatus.IsChecked;
        //    }
        //    catch
        //    {
        //        ledData.Status = false;
        //    }

        //    return ledData;
        //}

        private string ValidateLedgerData()
        {
            string errMsg = "";


            return errMsg;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {

        }

       
      
    }
}
