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
    /// Interaction logic for SaleProducts.xaml
    /// </summary>
    public partial class SaleProducts : Window
    {
        public IQueryable<PurchaseDetail> PdList;
        public SaleProducts()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            

            attGrid.ItemsSource = PdList;
        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void attGrid_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                
            }
        }
    }
}
