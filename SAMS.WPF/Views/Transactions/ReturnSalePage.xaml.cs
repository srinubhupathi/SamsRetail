using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Transactions
{
    public partial class ReturnSalePage : UserControl
    {
        private readonly SAMSRepository _repo;
        private ObservableCollection<ReturnSaleDetailRow> _items = new();

        public ReturnSalePage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += ReturnSalePage_Loaded;
        }

        private void ReturnSalePage_Loaded(object sender, RoutedEventArgs e)
        {
            dgItems.ItemsSource = _items;
            dpReturnDate.SelectedDate = DateTime.Today;
            LoadSections();
            LoadProducts();
        }

        private void LoadSections()
        {
            var sections = _repo.GetBusinessSections(App.BusinessID);
            cmbSection.ItemsSource = sections;
            if (sections.Any()) cmbSection.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var products = _repo.GetProducts();
            cmbProduct.ItemsSource = products;
        }

        private void cmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbProduct.SelectedItem is Product p)
            {
                txtSalePrice.Text = (p.DefaultSalePrice ?? 0).ToString("N2");
                txtMRP.Text = (p.DefaultMRP ?? 0).ToString("N2");
            }
        }

        private void btnAddRow_Click(object sender, RoutedEventArgs e)
        {
            if (cmbProduct.SelectedItem is not Product product)
            {
                MessageBox.Show("Please select a product.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!double.TryParse(txtQty.Text, out double qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid quantity.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double.TryParse(txtSalePrice.Text, out double sp);
            double.TryParse(txtMRP.Text, out double mrp);

            _items.Add(new ReturnSaleDetailRow
            {
                Sno = _items.Count + 1,
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                BatchNumber = txtBatch.Text.Trim(),
                Size = txtSize.Text.Trim(),
                Quantity = qty,
                SalePrice = sp,
                MRP = mrp
            });

            UpdateTotal();

            cmbProduct.SelectedIndex = -1;
            txtBatch.Clear(); txtSize.Clear();
            txtQty.Text = "1";
            txtSalePrice.Text = "0.00";
            txtMRP.Text = "0.00";
            cmbProduct.Focus();
        }

        private void btnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ReturnSaleDetailRow row)
            {
                _items.Remove(row);
                int sno = 1;
                foreach (var item in _items) item.Sno = sno++;
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            double total = _items.Sum(i => i.Amount);
            if (txtReturnTotal != null) txtReturnTotal.Text = $"₹ {total:N2}";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var rs = BuildReturnSale();
                _repo.SaveReturnSale(rs);
                MessageBox.Show($"Return sale saved! ID: {rs.SalesID}", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private ReturnSale BuildReturnSale()
        {
            double netAmount = _items.Sum(i => i.Amount);
            int billType = 1;
            if (cmbBillType.SelectedItem is ComboBoxItem item && item.Tag is string tag)
                int.TryParse(tag, out billType);

            var rs = new ReturnSale
            {
                BusinessID = App.BusinessID,
                SectionID = (int)(cmbSection.SelectedValue ?? 1),
                TransactionDate = dpReturnDate.SelectedDate ?? DateTime.Today,
                CustomerName = txtCustomerName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Place = txtPlace.Text.Trim(),
                BillType = billType,
                BillNumberPrefix = txtBillPrefix.Text.Trim(),
                BillNumber = int.TryParse(txtBillNumber.Text, out int bn) ? bn : 1,
                DiscountAmount = 0,
                TaxAmount = 0,
                BillAmount = netAmount,
                NetAmount = netAmount,
                OtherCharges1 = 0
            };

            foreach (var item in _items)
            {
                rs.ReturnSaleDetails.Add(new ReturnSaleDetail
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    BatchNumber = item.BatchNumber,
                    Size = item.Size,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice,
                    MRP = item.MRP,
                    Amount = item.Amount,
                    NetAmount = item.Amount
                });
            }
            return rs;
        }

        private bool Validate()
        {
            if (cmbSection.SelectedValue == null)
            {
                MessageBox.Show("Select section.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!_items.Any())
            {
                MessageBox.Show("Add at least one product.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            _items.Clear();
            txtCustomerName.Clear(); txtPhone.Clear();
            txtAddress.Clear(); txtPlace.Clear();
            dpReturnDate.SelectedDate = DateTime.Today;
            UpdateTotal();
        }
    }

    public class ReturnSaleDetailRow
    {
        public int Sno { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public string Size { get; set; } = "";
        public double Quantity { get; set; }
        public double SalePrice { get; set; }
        public double MRP { get; set; }
        public double Amount => Quantity * SalePrice;
        public string AmountDisplay => $"₹ {Amount:N2}";
    }
}
