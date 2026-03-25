using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Transactions
{
    public partial class PurchaseListPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<PurchaseListItem> _purchases = new();

        public PurchaseListPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += PurchaseListPage_Loaded;
        }

        private void PurchaseListPage_Loaded(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dpTo.SelectedDate = DateTime.Today;

            // Load sections
            var sections = new List<Section> { new Section { SectionID = 0, SectionName = "All Sections" } };
            sections.AddRange(_repo.GetAllSections());
            cmbSection.ItemsSource = sections;
            cmbSection.SelectedIndex = 0;

            // Load vendors
            var vendors = new List<Ledger> { new Ledger { LedgerID = 0, LedgerName = "All Vendors" } };
            vendors.AddRange(_repo.GetLedgers(App.BusinessID));
            cmbVendor.ItemsSource = vendors;
            cmbVendor.SelectedIndex = 0;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DateTime from = dpFrom.SelectedDate ?? DateTime.Today.AddMonths(-1);
                DateTime to = dpTo.SelectedDate ?? DateTime.Today;
                int? secID = cmbSection.SelectedValue as int?;
                int? vendorID = cmbVendor.SelectedValue as int?;

                var purchases = _repo.GetPurchaseList(from, to,
                    secID > 0 ? secID : null,
                    vendorID > 0 ? vendorID : null);

                _purchases = purchases.Select(p => new PurchaseListItem
                {
                    PurchaseID = p.PurchaseID,
                    DateDisplay = p.TransactionDate.ToString("dd/MM/yyyy"),
                    InvoiceNumber = p.InvoiceNumber ?? "",
                    InvoiceDateDisplay = p.InvoiceDate?.ToString("dd/MM/yyyy") ?? "",
                    VendorName = p.Ledger?.LedgerName ?? p.VendorName ?? "",
                    SectionName = p.Section?.SectionName ?? "",
                    InvoiceAmount = p.InvoiceAmount ?? 0,
                    AmountDisplay = $"₹ {p.InvoiceAmount ?? 0:N2}"
                }).ToList();

                dgPurchases.ItemsSource = _purchases;

                double total = _purchases.Sum(p => p.InvoiceAmount);
                txtSummary.Text = $"{_purchases.Count} purchase(s)";
                txtGrandTotal.Text = $"Total: ₹ {total:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e) => LoadData();

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is PurchaseListItem item)
            {
                var page = new PurchaseEntryPage(item.PurchaseID);
                if (Window.GetWindow(this) is MainWindow mw)
                    mw.GetType().GetProperty("MainContent")?
                        .GetValue(mw)?.GetType()
                        .GetProperty("Content")?
                        .SetValue(mw.GetType().GetProperty("MainContent")?.GetValue(mw), page);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is PurchaseListItem item)
            {
                var r = MessageBox.Show($"Delete Purchase #{item.PurchaseID}?", "Confirm",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (r == MessageBoxResult.Yes)
                {
                    try
                    {
                        _repo.DeletePurchase(item.PurchaseID);
                        MessageBox.Show("Purchase deleted!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }

    public class PurchaseListItem
    {
        public int PurchaseID { get; set; }
        public string DateDisplay { get; set; } = "";
        public string InvoiceNumber { get; set; } = "";
        public string InvoiceDateDisplay { get; set; } = "";
        public string VendorName { get; set; } = "";
        public string SectionName { get; set; } = "";
        public double InvoiceAmount { get; set; }
        public string AmountDisplay { get; set; } = "";
    }
}
