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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Configuration;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer dispatcherTimer;
        int cnt = 0;
        int imgCnt=5;

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                BusinessBanner.Text = App.businessData.BusinessName;

                if (App.UserLevel<9)
                {
                    Menu_Purchase.Visibility = Visibility.Collapsed;
                    Menu_SaleReturn.Visibility = Visibility.Collapsed;
                    Menu_SaleReturnList.Visibility = Visibility.Collapsed;
                    Menu_Accounts.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                //Debug.WriteLine("CTOR Exception: " + ex.Message);
            }
            this.ApplySkin();

        }



        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MenuItem m = (MenuItem)sender;
                //MessageBox.Show(m.Tag.ToString());
                if (m.Tag != null)
                {
                    switch (m.Tag.ToString())
                    {
                        case "1":
                            {
                                if (App.IsEnabledRetailModule)
                                {
                                    if (App.BillType == 1)
                                    {
                                        SalePageRetail1GST sPage = new SalePageRetail1GST();
                                        sPage.ShowDialog();
                                    }
                                    else
                                    {
                                        SalePageRetail1GST sPage = new SalePageRetail1GST();
                                        sPage.ShowDialog();

                                    }
                                }
                                else
                                {
                                    SalePage sPage = new SalePage();
                                    sPage.ShowDialog();
                                }

                                break;
                            }
                        case "2":
                            {
                                if (App.IsEnabledRetailModule)
                                {
                                    SalePageListRetail sPage = new SalePageListRetail();
                                    sPage.ShowDialog();
                                }
                                else
                                {
                                    SalePageList sPage = new SalePageList();
                                    sPage.ShowDialog();
                                }

                                break;
                            }
                        case "101":
                            {
                                ReturnSalePageRetail1GST sPage = new ReturnSalePageRetail1GST();
                                sPage.ShowDialog();



                                break;
                            }
                        case "201":
                            {
                                ReturnSalePageListRetail sPage = new ReturnSalePageListRetail();
                                sPage.ShowDialog();

                                break;
                            }

                        case "3":
                            {
                                if (App.IsEnabledRetailModule)
                                {
                                    PurchasePageRetailGST purchPage = new PurchasePageRetailGST();
                                    purchPage.ShowDialog();
                                }
                                else
                                {
                                    PurchasePage purchPage = new PurchasePage();
                                    purchPage.ShowDialog();
                                }

                                break;
                            }
                        case "4":
                            {
                                if (App.IsEnabledRetailModule)
                                {
                                    PurchaseListRetail purchList = new PurchaseListRetail();
                                    purchList.ShowDialog();
                                }
                                else
                                {
                                    PurchaseList purchList = new PurchaseList();
                                    purchList.ShowDialog();
                                }

                                break;
                            }
                        case "5":
                            {
                                VourcherPage vPage = new VourcherPage();
                                vPage.voucherType = 1;
                                vPage.ShowInTaskbar = true;
                                vPage.Show();
                                break;
                            }
                        case "6":
                            {
                                VourcherPage vPage = new VourcherPage();
                                vPage.ShowInTaskbar = true;
                                vPage.voucherType = 2;
                                vPage.Show();
                                break;
                            }

                        case "9":
                            {
                                AccountsPage acctPage = new AccountsPage();
                                acctPage.ShowDialog();
                                break;
                            }
                        case "10":
                            {
                                ProductsPage prodPage = new ProductsPage();
                                prodPage.ShowDialog();
                                break;
                            }
                        case "11":
                            {
                                ProductGroupPage prodGroupPage = new ProductGroupPage();
                                prodGroupPage.ShowDialog();
                                break;
                            }

                        case "12":
                            {
                                ReportsPage rpPage = new ReportsPage();
                                rpPage.ShowDialog();
                                break;
                            }
                        case "21":
                            {
                                //ServicePage sPage = new ServicePage();
                                //sPage.ShowDialog();
                                break;
                            }
                        case "22":
                            {
                                //ServicePageList sPage = new ServicePageList();
                                //sPage.ShowDialog();
                                break;
                            }
                        case "GST":
                            {
                                GSTReports sPage = new GSTReports();
                                sPage.ShowInTaskbar = true;
                                sPage.Show();
                                break;
                            }
                        case "51":
                            {
                                VourcherPage1 vPage = new VourcherPage1();
                                vPage.voucherType = 1;
                                vPage.ShowDialog();
                                break;
                            }
                        case "61":
                            {
                                VourcherPage1 vPage1 = new VourcherPage1();
                                vPage1.voucherType = 2;
                                vPage1.ShowDialog();
                                break;
                            }
                            //case "DBEntry":
                            //    {
                            //        DaybookEntryPage sPage = new DaybookEntryPage();
                            //        sPage.ShowInTaskbar = true;
                            //        sPage.Show();
                            //        break;
                            //    }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        
        }

        void ApplySkin()
        {
            var rd = new ResourceDictionary();

            string uriSkin = ".\\Resources\\Skins\\" + System.Configuration.ConfigurationManager.AppSettings["SkinName"].ToString() + ".xaml"; 
            rd.MergedDictionaries.Add(Application.LoadComponent(new Uri(uriSkin, UriKind.Relative)) as ResourceDictionary);
            Application.Current.Resources = rd;
            
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, 2);
            dispatcherTimer.Start();
            
            //setup based on configurations
            if (App.IsEnabledServiceModule)
            {
                Menu_Services.Visibility = Visibility.Visible;
            }

            //if (App.UserLevel < 9)
            //{
            //    Menu_Purchase.Visibility = Visibility.Hidden;
            //    Menu_Purchase.Width = 0;
            //}

        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            string imagepath = "";
            switch (cnt)
            {
                case 0:
                    {
                        imagepath = "Images/Image1.jpg";
                        break;
                    }
                case 1:
                    {
                        imagepath = "Images/Image2.jpg";
                        break;
                    }
                case 2:
                    {
                        imagepath = "Images/Image3.jpg";
                        break;
                    }
                case 3:
                    {
                        imagepath = "Images/Image4.jpg";
                        break;
                    }
                case 4:
                    {
                        imagepath = "Images/Image5.jpg";
                        break;
                    }
            }

            BitmapImage b1 = new BitmapImage();
            b1.BeginInit();
            b1.UriSource = new Uri(imagepath, UriKind.Relative);
            b1.EndInit();
            Img.Stretch = Stretch.None;
            Img.Source = b1;

            cnt = ++cnt % 5;
        }

        private void Img_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {

        }        
    }
}
