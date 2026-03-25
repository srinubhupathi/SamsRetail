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
    public partial class SaleEntryPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private ObservableCollection<SaleDetailRow> _items = new();
        private int _editSaleID = 0;

        public SaleEntryPage(int editID = 0)
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            _editSaleID = editID;
            Loaded += SaleEntryPage_Loaded;
        }

        private void SaleEntryPage_Loaded(object sender, RoutedEventArgs e)
        {
            dgItems.ItemsSource = _items;
            dpBillDate.SelectedDate = DateTime.Today;
            LoadSections();
            LoadCustomers();
            LoadProducts();

            if (_editSaleID > 0)
                LoadExistingSale();
            else
                SetNextBillNumber();
        }

        private void LoadSections()
        {
            var sections = _repo.GetBusinessSections(App.BusinessID);
            cmbSection.ItemsSource = sections;
            if (sections.Any()) cmbSection.SelectedIndex = 0;
        }

        private void LoadCustomers()
        {
            var ledgers = _repo.GetLedgers(App.BusinessID);
            cmbCustomer.ItemsSource = ledgers;
        }

        private void LoadProducts()
        {
            var products = _repo.GetProducts();
            cmbProduct.ItemsSource = products;
        }

        private void SetNextBillNumber()
        {
            try
            {
                string prefix = txtBillPrefix.Text.Trim();
                if (string.IsNullOrEmpty(prefix)) prefix = "B";
                txtBillPrefix.Text = prefix;
                int next = _repo.GetNextBillNumber(prefix, App.BusinessID);
                txtBillNumber.Text = next.ToString();
            }
            catch { txtBillNumber.Text = "1"; }
        }

        private void cmbSection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SetNextBillNumber();
        }

        private void cmbBillType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int billType = GetSelectedBillType();
            creditCustomerRow.Visibility = billType == 2 ? Visibility.Visible : Visibility.Collapsed;
        }

        private int GetSelectedBillType()
        {
            if (cmbBillType.SelectedItem is ComboBoxItem item && item.Tag is string tag)
                return int.TryParse(tag, out int v) ? v : 1;
            return 1;
        }

        private void txtPhone_LostFocus(object sender, RoutedEventArgs e)
        {
            // Auto-fill customer name from previous sales
            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                try
                {
                    // Try to find customer name from previous sales
                    var lastSale = _repo.GetSaleList(
                        DateTime.Today.AddYears(-5), DateTime.Today,
                        phone: txtPhone.Text.Trim()).FirstOrDefault();
                    if (lastSale != null)
                        txtCustomerName.Text = lastSale.CustomerName ?? "";
                }
                catch { }
            }
        }

        private void cmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbProduct.SelectedItem is Product p)
            {
                txtSalePrice.Text = (p.DefaultSalePrice ?? 0).ToString("N2");
                txtMRP.Text = (p.DefaultMRP ?? 0).ToString("N2");
                RecalcRowTotal(null, null);
            }
        }

        private void RecalcRowTotal(object? sender, TextChangedEventArgs? e)
        {
            double.TryParse(txtQty.Text, out double qty);
            double.TryParse(txtSalePrice.Text, out double sp);
            double.TryParse(txtDiscount.Text, out double disc);
            double amount = qty * sp;
            double discAmt = amount * disc / 100;
            double netAmt = amount - discAmt;
            if (txtRowTotal != null) txtRowTotal.Text = $"₹ {netAmt:N2}";
        }

        private void RecalcBillTotal(object? sender, TextChangedEventArgs? e)
        {
            double subtotal = _items.Sum(i => i.NetAmount);
            double.TryParse(txtBillDiscount?.Text, out double billDisc);
            double.TryParse(txtOtherCharges?.Text, out double otherCharges);
            double discAmt = subtotal * billDisc / 100;
            double netAmount = subtotal - discAmt + otherCharges;

            if (txtSubtotal != null) txtSubtotal.Text = $"₹ {subtotal:N2}";
            if (txtDiscountAmt != null) txtDiscountAmt.Text = $"{discAmt:N2}";
            if (txtTaxAmt != null) txtTaxAmt.Text = "₹ 0.00";
            if (txtNetAmount != null) txtNetAmount.Text = $"₹ {netAmount:N2}";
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
            double.TryParse(txtDiscount.Text, out double disc);
            double.TryParse(txtMRP.Text, out double mrp);

            double amount = qty * sp;
            double discAmt = amount * disc / 100;
            double netAmt = amount - discAmt;

            _items.Add(new SaleDetailRow
            {
                Sno = _items.Count + 1,
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                BatchNumber = txtBatch.Text.Trim(),
                Size = txtSize.Text.Trim(),
                Quantity = qty,
                SalePrice = sp,
                Discount = disc,
                DiscountAmount = discAmt,
                MRP = mrp,
                Amount = amount,
                NetAmount = netAmt
            });

            RecalcBillTotal(null, null);

            // Reset row inputs
            cmbProduct.SelectedIndex = -1;
            txtBatch.Clear(); txtSize.Clear();
            txtQty.Text = "1";
            txtSalePrice.Text = "0.00";
            txtDiscount.Text = "0.00";
            txtMRP.Text = "0.00";
            if (txtRowTotal != null) txtRowTotal.Text = "₹ 0.00";
            cmbProduct.Focus();
        }

        private void btnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SaleDetailRow row)
            {
                _items.Remove(row);
                int sno = 1;
                foreach (var item in _items) item.Sno = sno++;
                RecalcBillTotal(null, null);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var sale = BuildSale(0);
                _repo.SaveSale(sale);
                MessageBox.Show($"Sale saved! Bill: {sale.BillNumberPrefix}/{sale.BillNumber}", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving sale: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var sale = BuildSale(_editSaleID);
                _repo.UpdateSale(sale);
                MessageBox.Show("Sale updated!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e) => ClearForm();

        private Sale BuildSale(int id)
        {
            double subtotal = _items.Sum(i => i.NetAmount);
            double.TryParse(txtBillDiscount.Text, out double billDisc);
            double.TryParse(txtOtherCharges.Text, out double otherCharges);
            double discAmt = subtotal * billDisc / 100;
            double netAmount = subtotal - discAmt + otherCharges;
            int.TryParse(txtBillNumber.Text, out int billNo);
            int billType = GetSelectedBillType();

            var sale = new Sale
            {
                SalesID = id,
                BusinessID = App.BusinessID,
                SectionID = (int)(cmbSection.SelectedValue ?? 1),
                CustomerID = billType == 2 ? (cmbCustomer.SelectedValue as int?) : null,
                TransactionDate = dpBillDate.SelectedDate ?? DateTime.Today,
                CustomerName = txtCustomerName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Place = txtPlace.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                BillType = billType,
                BillNumberPrefix = txtBillPrefix.Text.Trim(),
                BillNumber = billNo,
                ManualBillNumber = txtManualBill.Text.Trim(),
                SaleCategory = txtSaleCategory.Text.Trim(),
                Discount = billDisc,
                DiscountAmount = discAmt,
                TaxAmount = 0,
                BillAmount = subtotal,
                NetAmount = netAmount,
                OtherCharges1 = otherCharges,
                Notes = txtNotes.Text.Trim()
            };

            foreach (var item in _items)
            {
                sale.SaleDetails.Add(new SaleDetail
                {
                    SaleDetailsID = item.SaleDetailsID,
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    BatchNumber = item.BatchNumber,
                    Size = item.Size,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice,
                    Discount = item.Discount,
                    DiscountAmount = item.DiscountAmount,
                    MRP = item.MRP,
                    Amount = item.Amount,
                    NetAmount = item.NetAmount
                });
            }
            return sale;
        }

        private void LoadExistingSale()
        {
            var sale = _repo.GetSale(_editSaleID);
            if (sale == null) return;

            var sections = cmbSection.ItemsSource as List<Section>;
            cmbSection.SelectedItem = sections?.FirstOrDefault(s => s.SectionID == sale.SectionID);

            dpBillDate.SelectedDate = sale.TransactionDate;
            txtBillPrefix.Text = sale.BillNumberPrefix;
            txtBillNumber.Text = sale.BillNumber?.ToString();
            txtManualBill.Text = sale.ManualBillNumber;
            txtCustomerName.Text = sale.CustomerName;
            txtPhone.Text = sale.Phone;
            txtAddress.Text = sale.Address;
            txtPlace.Text = sale.Place;
            txtBillDiscount.Text = (sale.Discount ?? 0).ToString("N2");
            txtOtherCharges.Text = (sale.OtherCharges1 ?? 0).ToString("N2");
            txtSaleCategory.Text = sale.SaleCategory;
            txtNotes.Text = sale.Notes;

            int sno = 1;
            foreach (var d in sale.SaleDetails)
            {
                _items.Add(new SaleDetailRow
                {
                    SaleDetailsID = d.SaleDetailsID,
                    Sno = sno++,
                    ProductID = d.ProductID,
                    ProductName = d.ProductName ?? d.Product?.ProductName ?? "",
                    BatchNumber = d.BatchNumber ?? "",
                    Size = d.Size ?? "",
                    Quantity = d.Quantity ?? 0,
                    SalePrice = d.SalePrice ?? 0,
                    Discount = d.Discount ?? 0,
                    DiscountAmount = d.DiscountAmount ?? 0,
                    MRP = d.MRP ?? 0,
                    Amount = d.Amount ?? 0,
                    NetAmount = d.NetAmount ?? 0
                });
            }
            RecalcBillTotal(null, null);
            btnUpdate.IsEnabled = true;
            btnSave.IsEnabled = false;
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
            _editSaleID = 0;
            txtCustomerName.Clear(); txtPhone.Clear();
            txtAddress.Clear(); txtPlace.Clear();
            txtBillDiscount.Text = "0"; txtOtherCharges.Text = "0.00";
            txtSaleCategory.Clear(); txtNotes.Clear();
            dpBillDate.SelectedDate = DateTime.Today;
            cmbBillType.SelectedIndex = 0;
            creditCustomerRow.Visibility = Visibility.Collapsed;
            RecalcBillTotal(null, null);
            SetNextBillNumber();
            btnSave.IsEnabled = true;
            btnUpdate.IsEnabled = false;
        }
    }

    public class SaleDetailRow
    {
        public int SaleDetailsID { get; set; }
        public int Sno { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public string Size { get; set; } = "";
        public double Quantity { get; set; }
        public double SalePrice { get; set; }
        public double Discount { get; set; }
        public double DiscountAmount { get; set; }
        public double MRP { get; set; }
        public double Amount { get; set; }
        public double NetAmount { get; set; }
        public string AmountDisplay => $"₹ {NetAmount:N2}";
        public string DiscountAmtDisplay => $"₹ {DiscountAmount:N2}";
    }
}
