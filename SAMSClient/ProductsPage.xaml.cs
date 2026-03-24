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
    /// Interaction logic for ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Window
    {
        SAMSManager sm = new SAMSManager();

        public ProductsPage()
        {
            InitializeComponent();
            this.Title = "Products ";

        }



        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string valMsg = ValidateProduct();
                if (valMsg == "")
                {
                    Product item = GetProductData();
                    if (item.ProductID > 0)
                    {
                        item = sm.UpdateProduct(item);
                        MessageBox.Show("Product detailes updated");
                        //int lastIndex = productsView.SelectedIndex ;

                        PopulateProducts();
                        //productsView.SelectedIndex = lastIndex;
                    }
                    else
                    {
                        item = sm.SaveProuct(item);
                        if (item.ProductID > 0)
                            MessageBox.Show("Product Saved");
                        else
                            MessageBox.Show("Product details not saved, try again...");


                        PopulateProducts();
                    }
                }
                else
                    MessageBox.Show(valMsg);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private string ValidateProduct()
        {
            string errMsg = "";
            int productID = 0;
            if (txtProductID.Text != "")
                productID = Convert.ToInt32(txtProductID.Text);

            if (txtProductName.Text.Trim() == "")
                errMsg = "Please enter product";
            else
                if (cmbProductGroup.SelectedIndex == -1)
                    errMsg = "Please select Product Group";
                else if (productID == 0)
                {
                    SAMSManager sm = new SAMSManager();
                    Product p = sm.GetProduct(Convert.ToInt32(cmbProductCategory.SelectedValue), txtProductName.Text);
                    if (p != null)
                        errMsg = "Product name already exists";
                }


            return errMsg;
        }


        private void button2_Click(object sender, RoutedEventArgs e)
        {
            Product p = sm.GetProduct(1);

            MessageBox.Show(p.ProductGroup.GroupName);

        }


        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearProductDetails();
        }

        #region Private Methods

        private void ClearProductDetails()
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            txtDescription.Text = "";
            //    txtAccessories.Text = "";
            chkStatus.IsChecked = true;
            txtProductCode.Text = "";
            //  cmbMeasurements.SelectedIndex = 0;
            cmbProductGroup.SelectedIndex = -1;
            //productsView.SelectedIndex = -1;
            attGrid.SelectedIndex = -1;
            //   txtCGST.Text = "";
            //   txtSGST.Text = "";
            txtHSN.Text = "";
            txtProductName.Focus();
            //cmbProductCategory.SelectedIndex = 0;            
        }

        private void PopulateProducts()
        {
            attGrid.ItemsSource = sm.GetRecentProducts(Convert.ToInt32(cmbProductCategory.SelectedValue));
            //productsView.ItemsSource = sm.GetRecentProducts();
            //productsView.SelectedIndex = -1;
        }

        private void PopulateMeasurements()
        {
            // cmbMeasurements.ItemsSource = sm.GetMeasurements();
            //cmbMeasurements.SelectedIndex = 0;
        }

        private void PopulateSections()
        {
            cmbProductCategory.ItemsSource = sm.GetSections(App.BusinessID);
            cmbProductCategory.SelectedIndex = 0;
        }

        private void PopulateProductGroups(int sectionID)
        {
            List<ProdcutGroupView> pgList = new List<ProdcutGroupView>();
            SAMSManager sm = new SAMSManager();
            IQueryable<ProductGroup> pList = sm.GetProductGroups(sectionID);
            foreach (ProductGroup p in pList)
            {
                ProdcutGroupView pitem = new ProdcutGroupView();
                pitem.ProductGroupID = p.ProductGroupID;
                pitem.GroupName = p.GroupName;

                pgList.Add(pitem);
            }

            cmbProductGroup.ItemsSource = pgList;
        }


        private Product GetProductData()
        {
            Product item = new Product();
            if (txtProductID.Text != "")
                item.ProductID = Convert.ToInt32(txtProductID.Text);
            item.ProductName = txtProductName.Text;
            item.Description = txtDescription.Text;

            item.Status = true;
            item.ProductCode = txtProductCode.Text;
            item.HSN = txtHSN.Text;

            if (Convert.ToInt32(cmbProductGroup.SelectedValue) > 0)
                item.ProductGroup = sm.GetProductGroup(Convert.ToInt32(cmbProductGroup.SelectedValue));


            if (cmbProductCategory.SelectedIndex >= 0)
                item.Section = sm.GetSection(Convert.ToInt32(cmbProductCategory.SelectedValue));

            try
            {
                item.ProductTax = Convert.ToDouble(cmbTaxes.SelectedValue);
                item.IGST = Convert.ToDouble(cmbTaxes.SelectedValue);
                item.CGST = Convert.ToDouble(txtCGST.Text);
                item.SGST = Convert.ToDouble(txtSGST.Text);
            }
            catch
            {
                item.ProductTax = 0;
            }
            item.ImagePath = "";

            return item;
        }


        private void SetProductData(Product item)
        {
            txtProductID.Text = item.ProductID.ToString();
            txtProductName.Text = item.ProductName;
            txtDescription.Text = item.Description;
            //  txtAccessories.Text = item.Accessories;
            if (item.Status == true)
                chkStatus.IsChecked = true;
            else
                chkStatus.IsChecked = false;

            txtProductCode.Text = item.ProductCode;
            //         cmbMeasurements.SelectedValue = item.Measurement.MeasurementID;
            cmbProductCategory.SelectedValue = item.Section.SectionID;
            //PopulateProductGroups(item.Section.SectionID);
            cmbProductGroup.SelectedValue = item.ProductGroup.ProductGroupID;
            txtHSN.Text = item.HSN;
            try
            {
                cmbTaxes.SelectedValue = item.ProductTax;
                txtCGST.Text = item.CGST.ToString();
                txtSGST.Text = item.SGST.ToString();

            }
            catch
            {
                cmbTaxes.SelectedValue = "0";
            }


        }


        #endregion

        private void cmbProductCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                PopulateProductGroups(Convert.ToInt32(cmbProductCategory.SelectedValue));
                PopulateProducts();
            }
            catch
            {
            }
        }

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

                //MessageBox.Show(productsView.SelectedValue.ToString());                    
                Product item = sm.GetProduct(Convert.ToInt32(attGrid.SelectedValue));
                SetProductData(item);

            }
            catch
            {
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSections();
            PopulateMeasurements();
            PopulateTaxes();
            PopulateProductGroups(Convert.ToInt32(cmbProductCategory.SelectedValue));
            PopulateProducts();
            cmbProductCategory.Focus();
        }


        private void PopulateTaxes()
        {
            try
            {
                SAMSManager sm = new SAMSManager();
                cmbTaxes.ItemsSource = sm.GetTaxes();
                cmbTaxes.SelectedIndex = 0;
            }
            catch
            {
            }

        }

        private void cmbTaxes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                double IGST = Convert.ToDouble(cmbTaxes.SelectedValue);

                //  if (txtCGST.Text.Trim() == "" || txtSGST.Text.Trim() == "")
                {
                    txtCGST.Text = (IGST / 2).ToString();
                    txtSGST.Text = (IGST / 2).ToString();
                }
            }
            catch { }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
