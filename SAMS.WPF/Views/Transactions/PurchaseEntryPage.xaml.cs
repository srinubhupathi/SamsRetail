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
    public partial class PurchaseEntryPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private ObservableCollection<PurchaseDetailRow> _items = new();
        private int _editPurchaseID = 0;

        public PurchaseEntryPage(int editID = 0)
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            _editPurchaseID = editID;
            Loaded += PurchaseEntryPage_Loaded;
        }

        private void PurchaseEntryPage_Loaded(object sender, RoutedEventArgs e)
        {
            dgItems.ItemsSource = _items;
            dpPurchaseDate.SelectedDate = DateTime.Today;
            dpInvoiceDate.SelectedDate = DateTime.Today;

            LoadSections();
            LoadVendors();
            LoadProducts();

            if (_editPurchaseID > 0)
                LoadExistingPurchase();
        }

        private void LoadSections()
        {
            var sections = _repo.GetBusinessSections(App.BusinessID);
            cmbSection.ItemsSource = sections;
            if (sections.Any()) cmbSection.SelectedIndex = 0;
        }

        private void LoadVendors()
        {
            var ledgers = _repo.GetLedgers(App.BusinessID);
            cmbVendor.ItemsSource = ledgers;
        }

        private void LoadProducts()
        {
            var products = _repo.GetProducts();
            cmbProduct.ItemsSource = products;
        }

        private void LoadExistingPurchase()
        {
            var purchase = _repo.GetPurchase(_editPurchaseID);
            if (purchase == null) return;

            var sections = cmbSection.ItemsSource as List<Section>;
            cmbSection.SelectedItem = sections?.FirstOrDefault(s => s.SectionID == purchase.SectionID);

            var vendors = cmbVendor.ItemsSource as List<Ledger>;
            cmbVendor.SelectedItem = vendors?.FirstOrDefault(l => l.LedgerID == purchase.VendorID);

            txtInvoiceNo.Text = purchase.InvoiceNumber;
            dpInvoiceDate.SelectedDate = purchase.InvoiceDate;
            dpPurchaseDate.SelectedDate = purchase.TransactionDate;
            txtFreight.Text = (purchase.FreightandHamali ?? 0).ToString("N2");
            txtNotes.Text = purchase.Notes;

            int sno = 1;
            foreach (var d in purchase.PurchaseDetails)
            {
                _items.Add(new PurchaseDetailRow
                {
                    PurchaseDetailsID = d.PurchaseDetailsID,
                    Sno = sno++,
                    ProductID = d.ProductID,
                    ProductName = d.Product?.ProductName ?? "",
                    BatchNumber = d.BatchNumber ?? "",
                    Size = d.Size ?? "",
                    Quantity = d.Quantity ?? 0,
                    PurchasePrice = d.PurchasePrice ?? 0,
                    SalePrice = d.SalePrice ?? 0,
                    MRP = d.MRP ?? 0
                });
            }
            RecalcTotals(null, null);
            btnUpdate.IsEnabled = true;
            btnSave.IsEnabled = false;
        }

        private void cmbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbProduct.SelectedItem is Product p)
            {
                txtPurchasePrice.Text = (p.DefaultPurchasePrice ?? 0).ToString("N2");
                txtSalePrice.Text = (p.DefaultSalePrice ?? 0).ToString("N2");
                txtMRP.Text = (p.DefaultMRP ?? 0).ToString("N2");
            }
        }

        private void RecalcRow(object? sender, TextChangedEventArgs? e) { }

        private void RecalcTotals(object? sender, TextChangedEventArgs? e)
        {
            double subtotal = _items.Sum(i => i.Amount);
            double freight = 0;
            double.TryParse(txtFreight?.Text, out freight);
            double total = subtotal + freight;

            if (txtSubtotal != null) txtSubtotal.Text = $"₹ {subtotal:N2}";
            if (txtTaxAmt != null) txtTaxAmt.Text = "₹ 0.00";
            if (txtInvoiceTotal != null) txtInvoiceTotal.Text = $"₹ {total:N2}";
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

            double.TryParse(txtPurchasePrice.Text, out double pp);
            double.TryParse(txtSalePrice.Text, out double sp);
            double.TryParse(txtMRP.Text, out double mrp);

            _items.Add(new PurchaseDetailRow
            {
                Sno = _items.Count + 1,
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                BatchNumber = txtBatch.Text.Trim(),
                Size = txtSize.Text.Trim(),
                Quantity = qty,
                PurchasePrice = pp,
                SalePrice = sp,
                MRP = mrp
            });

            RecalcTotals(null, null);

            // Clear row inputs
            cmbProduct.SelectedIndex = -1;
            txtBatch.Clear(); txtSize.Clear();
            txtQty.Text = "1";
            txtPurchasePrice.Text = "0.00";
            txtSalePrice.Text = "0.00";
            txtMRP.Text = "0.00";
            cmbProduct.Focus();
        }

        private void btnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is PurchaseDetailRow row)
            {
                _items.Remove(row);
                int sno = 1;
                foreach (var item in _items) item.Sno = sno++;
                RecalcTotals(null, null);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var purchase = BuildPurchase(0);
                _repo.SavePurchase(purchase);
                MessageBox.Show($"Purchase saved! ID: {purchase.PurchaseID}", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving purchase: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                var purchase = BuildPurchase(_editPurchaseID);
                _repo.UpdatePurchase(purchase);
                MessageBox.Show("Purchase updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating purchase: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e) => ClearForm();

        private Purchase BuildPurchase(int id)
        {
            double.TryParse(txtFreight.Text, out double freight);
            double subtotal = _items.Sum(i => i.Amount);
            double total = subtotal + freight;

            var purchase = new Purchase
            {
                PurchaseID = id,
                BusinessID = App.BusinessID,
                SectionID = (int)(cmbSection.SelectedValue ?? 1),
                VendorID = cmbVendor.SelectedValue as int?,
                VendorName = (cmbVendor.SelectedItem as Ledger)?.LedgerName ?? "",
                TransactionDate = dpPurchaseDate.SelectedDate ?? DateTime.Today,
                InvoiceNumber = txtInvoiceNo.Text.Trim(),
                InvoiceDate = dpInvoiceDate.SelectedDate,
                InvoiceAmount = total,
                TaxAmount = 0,
                FreightandHamali = freight,
                Notes = txtNotes.Text.Trim()
            };

            foreach (var item in _items)
            {
                purchase.PurchaseDetails.Add(new PurchaseDetail
                {
                    PurchaseDetailsID = item.PurchaseDetailsID,
                    ProductID = item.ProductID,
                    BatchNumber = item.BatchNumber,
                    Size = item.Size,
                    Quantity = item.Quantity,
                    PurchasePrice = item.PurchasePrice,
                    SalePrice = item.SalePrice,
                    MRP = item.MRP
                });
            }
            return purchase;
        }

        private bool Validate()
        {
            if (cmbSection.SelectedValue == null)
            {
                MessageBox.Show("Please select section.", "Validation",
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
            _editPurchaseID = 0;
            txtInvoiceNo.Clear();
            dpPurchaseDate.SelectedDate = DateTime.Today;
            dpInvoiceDate.SelectedDate = DateTime.Today;
            cmbVendor.SelectedIndex = -1;
            txtFreight.Text = "0.00";
            txtNotes.Clear();
            RecalcTotals(null, null);
            btnSave.IsEnabled = true;
            btnUpdate.IsEnabled = false;
        }
    }

    public class PurchaseDetailRow
    {
        public int PurchaseDetailsID { get; set; }
        public int Sno { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public string Size { get; set; } = "";
        public double Quantity { get; set; }
        public double PurchasePrice { get; set; }
        public double SalePrice { get; set; }
        public double MRP { get; set; }
        public double Amount => Quantity * PurchasePrice;
        public string AmountDisplay => $"₹ {Amount:N2}";
    }
}
