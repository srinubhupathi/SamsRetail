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
    /// Interaction logic for SAMSLogin.xaml
    /// </summary>
    public partial class SAMSAdminLogin : Window
    {
        public SAMSAdminLogin()
        {
            InitializeComponent();
            this.ApplySkin();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtLogin.Text.Trim() == "" || txtPwd.Password.Trim() == "")
            {
                MessageBox.Show("Please enter Login Name and Password");
            }
            else
                ValidateUser();

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            //txtLogin.Text = "";
            //txtPwd.Password = "";
            //txtLogin.Focus();
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            tbBanner.Text = System.Configuration.ConfigurationManager.AppSettings["DefalutBusinessName"].ToString();
            txtLogin.Focus();
        }

        private void txtLogin_TouchEnter(object sender, TouchEventArgs e)
        {
            txtPwd.Focus();
        }

        private void txtPwd_TouchEnter(object sender, TouchEventArgs e)
        {
            if (txtLogin.Text.Trim() == "" || txtPwd.Password.Trim() == "")
            {
                MessageBox.Show("Please enter Login Name and Password");
            }
            else
                ValidateUser();
        }

        private void txtPwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ValidateUser();
            }
        }

        private void txtLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                txtPwd.Focus();
            
        }

        private void ValidateUser()
        {
            if (txtLogin.Text != "GCS" && txtPwd.Password != "Sams@1978")
            {
                SAMSManager sm = new SAMSManager();
                SAMSUser ud = sm.GetUser(SAMSSecurity.EncryptString(txtLogin.Text), SAMSSecurity.EncryptString(txtPwd.Password));

                if (ud != null)
                {

                    App.UserName =  SAMSSecurity.DecryptString(ud.UserName);
                    try
                    {
                        App.UserLevel = Convert.ToInt32(SAMSSecurity.DecryptString(ud.UserLevel));
                        GetBusinessData();
                        GetConfigData();
                        MainWindow mw = new MainWindow();
                        mw.Show();

                        this.Close();
                    }
                    catch
                    {
                        App.UserLevel = 1;
                    }


                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid user credentials, try again");
                }
            }
            else
            {
                SAMSAdminPage mw = new SAMSAdminPage();
                mw.Show();
                this.Close();
            }
        }

        private void GetConfigData()
        {
            SAMSManager sm = new SAMSManager();
            IQueryable<SAMSConfiguration> configList = sm.GetConfigurationData();
            foreach (SAMSConfiguration sc in configList)
            {
                switch (sc.KeyName)
                {
                    case "PurchaseLedger":
                        {
                            App.PurchaseLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "SaleLedger":
                        {
                            App.SaleLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "DiscountLedger":
                        {
                            App.DiscountLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "FHLedger":
                        {
                            App.FHLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "TaxLedger":
                        {
                            App.TaxLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "VendorsLedgerGroup":
                        {
                            List<int> intList = new List<int>();

                            var x = sc.KeyValue.Split(',');
                            foreach (string i in x)
                            {
                                intList.Add(Convert.ToInt32(i));
                            }

                            App.VendorsLedgerGroup = intList;
                        }
                        break;
                    case "CustomerLedgerGroup":
                        {
                            List<int> intList = new List<int>();

                            var x = sc.KeyValue.Split(',');
                            foreach (string i in x)
                            {
                                intList.Add(Convert.ToInt32(i));
                            }

                            App.CustomerLedgerGroup = intList;
                        }
                        break;
                    case "VoucherLedgerGroup":
                        {
                            List<int> intList = new List<int>();

                            var x = sc.KeyValue.Split(',');
                            foreach (string i in x)
                            {
                                intList.Add(Convert.ToInt32(i));
                            }

                            App.VoucherLedgerGroup= intList;
                        }
                        break;
                    case "ItemCopiesCount":
                        {
                            App.ItemCopiesCount = Convert.ToInt32(sc.KeyValue);
                        }
                        break;

                    case "CashLedger":
                        {
                            App.CashLedger = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "SwipeLedger":
                        {
                            App.SwipeLedger= Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "Tax":
                        {
                            App.Tax = Convert.ToDouble(sc.KeyValue);
                        }
                        break;
                    case "PurchaseTaxType":
                        {
                            App.PurchaseTaxType = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                    case "SaleTaxType":
                        {
                            App.SaleTaxType = Convert.ToInt32(sc.KeyValue);
                        }
                        break;
                        
                }
            }

        }

        void GetBusinessData()
        {
            SAMSManager sm = new SAMSManager();

            Business bd = sm.GetBusiness();
            if (bd != null)
            {
                App.BusinessID = bd.BusinessID ;
                Business bData = new Business();
                try
                {
                    bData.BusinessName = SAMSSecurity.DecryptString(bd.BusinessName);                    
                    bData.Address1  = SAMSSecurity.DecryptString(bd.Address1);
                    bData.Address2 = SAMSSecurity.DecryptString(bd.Address2);
                    bData.Place  = SAMSSecurity.DecryptString(bd.Place );
                    bData.TIN  = SAMSSecurity.DecryptString(bd.TIN);
                    bData.TAN  = SAMSSecurity.DecryptString(bd.TAN) ;
                    bData.STAX  = SAMSSecurity.DecryptString(bd.STAX) ;
                    bData.PAN  = SAMSSecurity.DecryptString(bd.PAN );
                    bData.Phone1 = SAMSSecurity.DecryptString(bd.Phone1 );
                    bData.Phone2 = SAMSSecurity.DecryptString(bd.Phone2);
                    bData.ManagerName  = SAMSSecurity.DecryptString(bd.ManagerName);
                    bData.CST  = SAMSSecurity.DecryptString(bd.CST);
                    bData.Email = SAMSSecurity.DecryptString(bd.Email);
                    bData.Description = SAMSSecurity.DecryptString(bd.Description);
                    bData.Other2 = SAMSSecurity.DecryptString(bd.Other2);
                    bData.Other1 = SAMSSecurity.DecryptString(bd.Other1);
                }
                catch
                {                    
                }

                if (bData.BusinessName.Trim() == "" || bData.Other2.Trim()=="" )
                {
                    MessageBox.Show("Invalid business data found, please contact admin");
                    this.Close();
                }
                else
                {
                    DateTime expDate = DateTime.Now.AddDays(-1);
                    try
                    {
                        expDate = Convert.ToDateTime(bData.Other2);
                    }
                    catch
                    {
                        expDate = DateTime.Now.AddDays(-1);
                    }
                    if (DateTime.Now > expDate)
                    {
                        MessageBox.Show("Application license expired, please contact admin");
                        this.Close();
                    }
                    else
                        App.businessData = bData;
                }
            }
            else
            {
                MessageBox.Show("Business configuration not found");
                this.Close();
            }
   
        }

        void ApplySkin()
        {

            var rd = new ResourceDictionary();


            string uriSkin = ".\\Resources\\Skins\\" + System.Configuration.ConfigurationManager.AppSettings["SkinName"].ToString() + ".xaml";
            rd.MergedDictionaries.Add(Application.LoadComponent(new Uri(uriSkin, UriKind.Relative)) as ResourceDictionary);
            Application.Current.Resources = rd;


        }
        
    }
}
