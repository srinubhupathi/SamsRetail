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
    /// Interaction logic for ProductGroupPage.xaml
    /// </summary>
    public partial class ProductGroupPage : Window
    {
        int mGroupID = 0;
        int subGroupID = 0;
        SAMSManager sm = new SAMSManager();
        public ProductGroupPage()
        {
            InitializeComponent();
        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

                //MessageBox.Show(productsView.SelectedValue.ToString());                    
                mGroupID  = Convert.ToInt32(attGrid.SelectedValue);
                SetGroupDetails(1, mGroupID);
                PopulateSubGroups();
            }
            catch
            {
            }
        }

        private void SetGroupDetails(int type,int pgroupID)
        {
            ProductGroup pg = sm.GetProductGroup(pgroupID);

            if (type == 1)
            {
                txtMGroup.Text = pg.GroupName;                
            }
            else
            {
                txtSubGroup.Text = pg.GroupName;
            }

        }

        private void PopulateSections()
        {
            cmbProductCategory.ItemsSource = sm.GetSections(App.BusinessID);
            cmbProductCategory.SelectedIndex = 0;
        }


        private void PopulateMainGroups()
        {
            IQueryable<ProductGroup> pgList = sm.GetProductGroups(Convert.ToInt32(cmbProductCategory.SelectedValue));
            var pgMainGroups = (from p in pgList
                                where p.ParentID == 0 || p.ParentID == null
                                orderby p.GroupName
                                select p);
            attGrid.ItemsSource = null;
            attGrid.ItemsSource = pgMainGroups;            
            mGroupID = 0;
            attGrid1.ItemsSource = null;
        }
        private void PopulateSubGroups()
        {
            IQueryable<ProductGroup> pgList = sm.GetProductGroups(Convert.ToInt32(cmbProductCategory.SelectedValue));
            var pgMainGroups = (from p in pgList
                                where p.ParentID == mGroupID 
                                orderby p.GroupName
                                select p);
            attGrid1.ItemsSource = pgMainGroups;
            subGroupID = 0;
        }

        private void btnMGSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtMGroup.Text.Trim() == "")
                MessageBox.Show("Please enter value");
            else
            {
                ProductGroup pg;
                if (mGroupID ==0)
                    pg= sm.SaveProductGroup(GetProductGroupData(1));                
                else
                    pg= sm.UpdateProductGroup(GetProductGroupData(1));                

                txtMGroup.Text = "";                
                PopulateMainGroups();
            }
        }

        private ProductGroup GetProductGroupData(int type)
        {
            ProductGroup pg = new ProductGroup();
            pg.SectionID = Convert.ToInt32(cmbProductCategory.SelectedValue);
            if (type == 1)
            {
                pg.GroupName = txtMGroup.Text;
                pg.ParentID = 0;
                if (mGroupID > 0)
                    pg.ProductGroupID = mGroupID;
            }
            else
            {
                pg.GroupName = txtSubGroup.Text;
                pg.ParentID = mGroupID;
                if (subGroupID  > 0)
                    pg.ProductGroupID = subGroupID ;
            }

            return pg;
        }

        private void btnSGSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtSubGroup.Text.Trim() == "")
                MessageBox.Show("Please enter value");
            else
            {
                ProductGroup pg;
                if (subGroupID == 0)
                    pg = sm.SaveProductGroup(GetProductGroupData(2));
                else
                    pg = sm.UpdateProductGroup(GetProductGroupData(2));

                txtSubGroup.Text = "";
                PopulateSubGroups();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSections();
            PopulateMainGroups();
        }

        private void cmbProductCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                PopulateMainGroups();                
            }
            catch
            {
            }
        }

        private void attGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

                //MessageBox.Show(productsView.SelectedValue.ToString());                    
                subGroupID = Convert.ToInt32(attGrid1.SelectedValue);
                SetGroupDetails(2, subGroupID);
                
            }
            catch
            {
            }
        }
    }
}
