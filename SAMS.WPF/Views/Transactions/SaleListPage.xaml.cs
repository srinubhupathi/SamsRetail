using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Transactions
{
    public partial class SaleListPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<SaleListItem> _sales = new();

        public SaleListPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += SaleListPage_Loaded;
        }

        private void SaleListPage_Loaded(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dpTo.SelectedDate = DateTime.Today;

            var sections = new List<Section> { new Section { SectionID = 0, SectionName = "All Sections" } };
            sections.AddRange(_repo.GetAllSections());
            cmbSection.ItemsSource = sections;
            cmbSection.SelectedIndex = 0;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DateTime from = dpFrom.SelectedDate ?? DateTime.Today.AddMonths(-1);
                DateTime to = (dpTo.SelectedDate ?? DateTime.Today).AddDays(1);
                int? secID = cmbSection.SelectedValue as int?;

                int billType = 0;
                if (cmbBillType.SelectedItem is ComboBoxItem item && item.Tag is string t)
                    int.TryParse(t, out billType);

                string phone = txtSearch.Text.Trim();

                var sales = _repo.GetSaleList(from, to, secID > 0 ? secID : null,
                    billType > 0 ? billType : null, phone);

                _sales = sales.Select(s => new SaleListItem
                {
                    SalesID = s.SalesID,
                    BillDisplay = $"{s.BillNumberPrefix}/{s.BillNumber}",
                    DateDisplay = s.TransactionDate?.ToString("dd/MM/yyyy") ?? "",
                    CustomerName = s.CustomerName ?? "",
                    Phone = s.Phone ?? "",
                    SectionName = s.Section?.SectionName ?? "",
                    BillTypeName = GetBillTypeName(s.BillType ?? 1),
                    NetAmount = s.NetAmount ?? 0,
                    AmountDisplay = $"₹ {s.NetAmount ?? 0:N2}"
                }).ToList();

                dgSales.ItemsSource = _sales;

                double total = _sales.Sum(s => s.NetAmount);
                txtSummary.Text = $"{_sales.Count} sale(s)";
                txtGrandTotal.Text = $"Total: ₹ {total:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e) => LoadData();

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SaleListItem item)
            {
                if (Window.GetWindow(this) is MainWindow mw)
                {
                    var page = new SaleEntryPage(item.SalesID);
                    mw.PageContentHost.Content = page;
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SaleListItem item)
            {
                var r = MessageBox.Show($"Delete Sale #{item.SalesID}?", "Confirm",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (r == MessageBoxResult.Yes)
                {
                    try
                    {
                        _repo.DeleteSale(item.SalesID);
                        MessageBox.Show("Sale deleted!", "Success",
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

        private static string GetBillTypeName(int t) => t switch
        {
            1 => "Cash", 2 => "Credit", 3 => "Swipe",
            4 => "Paytm", 5 => "GPay", 6 => "PhonePe", _ => "Cash"
        };
    }

    public class SaleListItem
    {
        public int SalesID { get; set; }
        public string BillDisplay { get; set; } = "";
        public string DateDisplay { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string SectionName { get; set; } = "";
        public string BillTypeName { get; set; } = "";
        public double NetAmount { get; set; }
        public string AmountDisplay { get; set; } = "";
    }
}
