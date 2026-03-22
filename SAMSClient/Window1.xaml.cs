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
using System.Diagnostics;
using System.IO;

namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private CollectionViewSource productsSource;
        public Window1()
        {
            InitializeComponent();
            //PopulateProducts();
        }


        private void PopulateProducts()
        {
            productsSource = ((CollectionViewSource)(this.FindResource("ProductSource")));

            SAMSManager sm = new SAMSManager();
            IQueryable <Product> productList=   sm.GetProducts();
            //productsSource.Source  = (CollectionViewSource) productList;
            //productsView.ItemsSource = productList;
            

            //elist = new EmployeeCollection(result, jd);

            //employeeSource.Source = this.elist;

            ////eview = (BindingListCollectionView) employeeSource.View;

            ////employeesGrid.DataContext = ((ObjectQuery)result).Execute(MergeOption.AppendOnly);
            ////employeeSource.Source = jd.Employees.Execute(System.Data.Objects.MergeOption.AppendOnly);

            //// ClearData();



        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            // Process.Start(@"E:\Srinu\SAMS WPF Application\SAMSClient\bin\Debug\prt.bat", "FBILL.TXT");

            string path = Environment.CurrentDirectory + @"\Prints\fbill.txt";
            //if (!File.Exists(path))
            //{
            //    // Create a file to write to. 
            //    using (StreamWriter sw = File.CreateText(path))
            //    {
            //        sw.WriteLine("Hello");
            //        sw.WriteLine("And");
            //        sw.WriteLine("Welcome");
            //    }
            //}


            // Create a file to write to.

            using (FileStream f = File.Create(path))
            {
                StreamWriter sw = new StreamWriter(f, System.Text.Encoding.ASCII);


                sw.WriteLine((char)18 + "Hello");
                sw.WriteLine((char)27 + "G" + "TEST" + (char)27 + "H");
                sw.WriteLine((char)27 + "j" + "New Test");
                sw.WriteLine("new");
                sw.Close();
                sw = null;

            }
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {

            Process.Start(Environment.CurrentDirectory + @"\prt.bat", "FBILL.TXT");
        }
    }
}
