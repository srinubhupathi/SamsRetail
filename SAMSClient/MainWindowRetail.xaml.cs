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
    public partial class MainWindowRetail : Window
    {
        private DispatcherTimer dispatcherTimer;
        int cnt = 0;
        int imgCnt=5;

        public MainWindowRetail()
        {
            try
            {
                InitializeComponent();

                BusinessBanner.Text = App.businessData.BusinessName;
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
                switch (m.Tag.ToString())
                {
                    case "1":
                        {
                            //SalePage sPage = new SalePage();
                            //sPage.ShowDialog();

                            SalePageRetail sPage = new SalePageRetail();
                            sPage.ShowDialog();
                            
                            break;
                        }
                    case "2":
                        {
                            SalePageList sPage = new SalePageList();
                            sPage.ShowDialog();
                            break;
                        }
                
                    case "3":
                        {
                            //PurchasePage purchPage = new PurchasePage();
                            //purchPage.ShowDialog();
                            PurchasePageRetail purchPage = new PurchasePageRetail();
                            purchPage.ShowDialog();
                            break;
                        }
                    case "4":
                        {
                            PurchaseList purchList = new PurchaseList();
                            purchList.ShowDialog();
                            break;
                        }
                    case "5":
                        {
                            VourcherPage vPage = new VourcherPage();
                            vPage.voucherType  = 1;
                            vPage.ShowDialog();
                            break;
                        }
                    case "6":
                        {
                            VourcherPage vPage1 = new VourcherPage();
                            vPage1.voucherType = 2;
                            vPage1.ShowDialog();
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
                       //     sPage.ShowDialog();
                            break;
                        }
           




                }
            }
            catch(Exception ex)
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
            //dispatcherTimer = new DispatcherTimer();
            //dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            //dispatcherTimer.Interval = new TimeSpan(0, 0, 2);
            //dispatcherTimer.Start();
            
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

            //BitmapImage b1 = new BitmapImage();
            //b1.BeginInit();
            //b1.UriSource = new Uri(imagepath, UriKind.Relative);
            //b1.EndInit();
           // Img.Stretch = Stretch.Fill;
           // Img.Source = b1;

            //cnt = ++cnt % 5;
        }

        private void button1_Click_1(object sender, RoutedEventArgs e)
        {
            SalePageRetail sPage = new SalePageRetail();
            sPage.ShowDialog();
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            SalePageList sPage = new SalePageList();
            sPage.ShowDialog();
        }        
    }
}
