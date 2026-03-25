using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Masters
{
    public partial class ProductsPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<ProductDisplayItem> _allProducts = new();
        private int _selectedProductID = 0;

        public ProductsPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += ProductsPage_Loaded;
        }

        private void ProductsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDropdowns();
            LoadProducts();
        }

        private void LoadDropdowns()
        {
            // Sections
            var sections = _repo.GetAllSections();
            cmbSection.ItemsSource = sections;
            if (sections.Any()) cmbSection.SelectedIndex = 0;

            // Filter sections
            var filterSections = new List<Section> { new Section { SectionID = 0, SectionName = "All Sections" } };
            filterSections.AddRange(sections);
            cmbFilterSection.ItemsSource = filterSections;
            cmbFilterSection.SelectedIndex = 0;

            // Measurements
            var units = new List<Measurement> { new Measurement { MeasurementID = 0, MeasurementName = "(None)" } };
            units.AddRange(_repo.GetMeasurements());
            cmbUnit.ItemsSource = units;
            cmbUnit.SelectedIndex = 0;

            // Taxes
            var taxes = new List<Tax> { new Tax { TaxID = 0, TaxName = "(None)" } };
            taxes.AddRange(_repo.GetTaxes());
            cmbTax.ItemsSource = taxes;
            cmbTax.SelectedIndex = 0;
        }

        private void cmbSection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadGroupsForSection();
        }

        private void LoadGroupsForSection()
        {
            int? sectionID = cmbSection.SelectedValue as int?;
            var groups = new List<ProductGroup> { new ProductGroup { ProductGroupID = 0, GroupName = "(None)" } };
            groups.AddRange(_repo.GetProductGroups(sectionID > 0 ? sectionID : null));
            cmbGroup.ItemsSource = groups;
            cmbGroup.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var products = _repo.GetProducts();
            var groups = _repo.GetProductGroups();
            var groupDict = groups.ToDictionary(g => g.ProductGroupID, g => g.GroupName);
            var units = _repo.GetMeasurements();
            var unitDict = units.ToDictionary(u => u.MeasurementID, u => u.MeasurementName);

            _allProducts = products.Select(p => new ProductDisplayItem
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                GroupName = p.ProductGroupID.HasValue && groupDict.ContainsKey(p.ProductGroupID.Value)
                            ? groupDict[p.ProductGroupID.Value] : "-",
                HSN = p.HSN ?? "",
                UnitName = p.MeasurementID.HasValue && unitDict.ContainsKey(p.MeasurementID.Value)
                           ? unitDict[p.MeasurementID.Value] : "-",
                MRPDisplay = $"₹ {p.DefaultMRP ?? 0:N2}",
                SalePriceDisplay = $"₹ {p.DefaultSalePrice ?? 0:N2}",
                // raw fields for editing
                ProductGroupID = p.ProductGroupID,
                SectionID = p.SectionID,
                MeasurementID = p.MeasurementID,
                Description = p.Description ?? "",
                DefaultPurchasePrice = p.DefaultPurchasePrice ?? 0,
                DefaultSalePrice = p.DefaultSalePrice ?? 0,
                DefaultMRP = p.DefaultMRP ?? 0,
                ReorderLevel = p.ReorderLevel ?? 0,
                BarCode = p.BarCode ?? ""
            }).ToList();

            FilterGrid();
        }

        private void FilterGrid()
        {
            string search = txtSearch.Text?.ToLower() ?? "";
            int? filterSec = cmbFilterSection.SelectedValue as int?;

            var filtered = _allProducts.AsEnumerable();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(p =>
                    p.ProductName.ToLower().Contains(search) ||
                    p.GroupName.ToLower().Contains(search) ||
                    (p.HSN?.ToLower().Contains(search) ?? false));
            if (filterSec.HasValue && filterSec > 0)
                filtered = filtered.Where(p => p.SectionID == filterSec);

            var list = filtered.ToList();
            dgProducts.ItemsSource = list;
            txtCount.Text = $"{list.Count} product(s)";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterGrid();
        private void cmbFilterSection_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterGrid();

        private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem is ProductDisplayItem pv)
            {
                _selectedProductID = pv.ProductID;
                txtProductName.Text = pv.ProductName;
                txtHSN.Text = pv.HSN;
                txtDescription.Text = pv.Description;
                txtPurchasePrice.Text = pv.DefaultPurchasePrice.ToString("N2");
                txtSalePrice.Text = pv.DefaultSalePrice.ToString("N2");
                txtMRP.Text = pv.DefaultMRP.ToString("N2");
                txtReorder.Text = pv.ReorderLevel.ToString("N0");
                txtBarCode.Text = pv.BarCode;

                // Set section
                if (pv.SectionID.HasValue)
                {
                    var secs = cmbSection.ItemsSource as List<Section>;
                    cmbSection.SelectedItem = secs?.FirstOrDefault(s => s.SectionID == pv.SectionID.Value);
                }

                // Set group
                if (pv.ProductGroupID.HasValue)
                {
                    var grps = cmbGroup.ItemsSource as List<ProductGroup>;
                    cmbGroup.SelectedItem = grps?.FirstOrDefault(g => g.ProductGroupID == pv.ProductGroupID.Value);
                }

                // Set unit
                if (pv.MeasurementID.HasValue)
                {
                    var units = cmbUnit.ItemsSource as List<Measurement>;
                    cmbUnit.SelectedItem = units?.FirstOrDefault(u => u.MeasurementID == pv.MeasurementID.Value);
                }

                btnUpdate.IsEnabled = true;
                btnDelete.IsEnabled = true;
                btnSave.IsEnabled = false;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var p = BuildProduct(0);
                _repo.SaveProduct(p);
                MessageBox.Show("Product saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var p = BuildProduct(_selectedProductID);
                _repo.UpdateProduct(p);
                MessageBox.Show("Product updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProductID == 0) return;
            var r = MessageBox.Show("Delete this product?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                _repo.DeleteProduct(_selectedProductID);
                MessageBox.Show("Product deleted!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private Product BuildProduct(int id)
        {
            double.TryParse(txtPurchasePrice.Text, out double pp);
            double.TryParse(txtSalePrice.Text, out double sp);
            double.TryParse(txtMRP.Text, out double mrp);
            double.TryParse(txtReorder.Text, out double reorder);

            return new Product
            {
                ProductID = id,
                ProductName = txtProductName.Text.Trim(),
                ProductGroupID = (cmbGroup.SelectedValue as int?) > 0 ? (int?)cmbGroup.SelectedValue : null,
                SectionID = (cmbSection.SelectedValue as int?) > 0 ? (int?)cmbSection.SelectedValue : null,
                MeasurementID = (cmbUnit.SelectedValue as int?) > 0 ? (int?)cmbUnit.SelectedValue : null,
                HSN = txtHSN.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                DefaultPurchasePrice = pp,
                DefaultSalePrice = sp,
                DefaultMRP = mrp,
                ReorderLevel = reorder,
                BarCode = txtBarCode.Text.Trim(),
                Status = 1
            };
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProductName.Focus();
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            _selectedProductID = 0;
            txtProductName.Clear(); txtHSN.Clear();
            txtDescription.Clear(); txtBarCode.Clear();
            txtPurchasePrice.Text = "0.00";
            txtSalePrice.Text = "0.00";
            txtMRP.Text = "0.00";
            txtReorder.Text = "0";
            cmbUnit.SelectedIndex = 0;
            cmbGroup.SelectedIndex = 0;
            cmbTax.SelectedIndex = 0;
            btnSave.IsEnabled = true;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;
            dgProducts.SelectedItem = null;
        }
    }

    public class ProductDisplayItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string HSN { get; set; } = "";
        public string UnitName { get; set; } = "";
        public string MRPDisplay { get; set; } = "";
        public string SalePriceDisplay { get; set; } = "";
        // Edit fields
        public int? ProductGroupID { get; set; }
        public int? SectionID { get; set; }
        public int? MeasurementID { get; set; }
        public string Description { get; set; } = "";
        public double DefaultPurchasePrice { get; set; }
        public double DefaultSalePrice { get; set; }
        public double DefaultMRP { get; set; }
        public double ReorderLevel { get; set; }
        public string BarCode { get; set; } = "";
    }
}
