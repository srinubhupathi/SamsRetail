using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly SAMSRepository _repo;

        public DashboardView()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += DashboardView_Loaded;
        }

        private void DashboardView_Loaded(object sender, RoutedEventArgs e)
        {
            // Greeting
            int hour = DateTime.Now.Hour;
            txtWelcome.Text = hour < 12 ? "Good Morning! 🌅" 
                            : hour < 17 ? "Good Afternoon! ☀️" 
                            : "Good Evening! 🌙";

            txtMonthName.Text = DateTime.Today.ToString("MMMM yyyy");
            txtChartYear.Text = DateTime.Today.Year.ToString();

            LoadStats();
            LoadRecentSales();
            LoadChart();
        }

        private void LoadStats()
        {
            try
            {
                var stats = _repo.GetDashboardStats(App.BusinessID, DateTime.Today);
                txtTodaySales.Text = FormatCurrency(stats.TodaySales);
                txtTodayPurchase.Text = FormatCurrency(stats.TodayPurchases);
                txtMonthSales.Text = FormatCurrency(stats.MonthSales);
                txtMonthPurchase.Text = FormatCurrency(stats.MonthPurchases);
                txtTotalProducts.Text = stats.TotalProducts.ToString("N0");
                txtTotalCustomers.Text = stats.TotalCustomers.ToString("N0");
            }
            catch { }
        }

        private void LoadRecentSales()
        {
            try
            {
                var from = DateTime.Today.AddDays(-30);
                var to = DateTime.Today.AddDays(1);
                var sales = _repo.GetSaleList(from, to).Take(15).ToList();
                dgRecentSales.ItemsSource = sales.Select(s => new
                {
                    s.SalesID,
                    BillDisplay = $"{s.BillNumberPrefix}/{s.BillNumber}",
                    TransDate = s.TransactionDate?.ToString("dd/MM/yyyy"),
                    s.CustomerName,
                    s.Phone,
                    AmountDisplay = FormatCurrency(s.NetAmount ?? 0),
                    BillTypeDisplay = GetBillTypeName(s.BillType ?? 1)
                }).ToList();
            }
            catch { }
        }

        private void LoadChart()
        {
            try
            {
                var monthly = _repo.GetMonthlySales(App.BusinessID, DateTime.Today.Year);
                double maxAmt = monthly.Count > 0 ? monthly.Max(m => m.Amount) : 1;
                if (maxAmt == 0) maxAmt = 1;

                var chartData = new List<object>();
                for (int m = 1; m <= 12; m++)
                {
                    var found = monthly.FirstOrDefault(x => x.Month == m);
                    double amt = found?.Amount ?? 0;
                    double barH = Math.Max(4, (amt / maxAmt) * 140);
                    chartData.Add(new
                    {
                        MonthName = new DateTime(2000, m, 1).ToString("MMM"),
                        Amount = amt,
                        BarHeight = barH,
                        FormattedAmount = amt > 0 ? FormatShort(amt) : ""
                    });
                }
                salesChartItems.ItemsSource = chartData;
            }
            catch { }
        }

        private static string FormatCurrency(double amount) => $"₹ {amount:N2}";
        private static string FormatShort(double amount)
        {
            if (amount >= 100000) return $"₹{amount / 100000:N1}L";
            if (amount >= 1000) return $"₹{amount / 1000:N1}K";
            return $"₹{amount:N0}";
        }

        private static string GetBillTypeName(int t) => t switch
        {
            1 => "Cash",
            2 => "Credit",
            3 => "Swipe",
            4 => "Paytm",
            5 => "GPay",
            6 => "PhonePe",
            _ => "Cash"
        };

        private void QuickNewSale_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage("SaleEntry");
        }

        private void QuickNewPurchase_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage("PurchaseEntry");
        }

        private void QuickNewReturn_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage("ReturnSaleEntry");
        }

        private void QuickStockReport_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage("StockReport");
        }

        private void ViewAllSales_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage("SaleList");
        }

        private void dgRecentSales_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void NavigateToPage(string page)
        {
            if (Window.GetWindow(this) is MainWindow mw)
            {
                mw.NavigateTo(page, null);
            }
        }
    }
}
