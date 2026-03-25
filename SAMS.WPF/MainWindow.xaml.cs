using System;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data;
using SAMS.WPF.Data.Repositories;
using SAMS.WPF.Views.Masters;
using SAMS.WPF.Views.Transactions;
using SAMS.WPF.Views.Reports;

namespace SAMS.WPF
{
    public partial class MainWindow : Window
    {
        private readonly SAMSRepository _repo;
        private Button? _activeNavButton;

        public MainWindow()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Load business name
            try
            {
                var biz = _repo.GetBusiness(App.BusinessID);
                if (biz != null)
                {
                    txtBusinessName.Text = biz.BusinessName;
                    App.BusinessName = biz.BusinessName;
                }
            }
            catch { /* DB not connected yet */ }

            // Load config
            LoadAppConfig();

            txtCurrentDate.Text = DateTime.Today.ToString("dd MMM yyyy, dddd");

            // Navigate to dashboard by default
            NavigateTo("Dashboard", btnDashboard);
        }

        private void LoadAppConfig()
        {
            try
            {
                var configs = _repo.GetAllConfigs();
                foreach (var c in configs)
                {
                    switch (c.KeyName?.ToLower())
                    {
                        case "cashledger": App.CashLedger = int.TryParse(c.KeyValue, out int v) ? v : 0; break;
                        case "saleledger": App.SaleLedger = int.TryParse(c.KeyValue, out int v2) ? v2 : 0; break;
                        case "purchaseledger": App.PurchaseLedger = int.TryParse(c.KeyValue, out int v3) ? v3 : 0; break;
                        case "taxledger": App.TaxLedger = int.TryParse(c.KeyValue, out int v4) ? v4 : 0; break;
                        case "discountledger": App.DiscountLedger = int.TryParse(c.KeyValue, out int v5) ? v5 : 0; break;
                        case "swipeledger": App.SwipeLedger = int.TryParse(c.KeyValue, out int v6) ? v6 : 0; break;
                        case "paytm": App.PAYTM = int.TryParse(c.KeyValue, out int v7) ? v7 : 0; break;
                        case "googlepay": App.GOOGLEPAY = int.TryParse(c.KeyValue, out int v8) ? v8 : 0; break;
                        case "phonepe": App.PHONEPE = int.TryParse(c.KeyValue, out int v9) ? v9 : 0; break;
                    }
                }
            }
            catch { /* Config table may not exist */ }
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string? tag = btn.Tag?.ToString();
                if (!string.IsNullOrEmpty(tag))
                    NavigateTo(tag, btn);
            }
        }

        // Public accessor for MainContent (used by child pages to navigate)
        public ContentControl PageContentHost => MainContent;

        internal void NavigateTo(string page, Button? btn = null)
        {
            // Update active nav button style
            if (_activeNavButton != null)
                _activeNavButton.Style = (Style)FindResource("NavButton");

            if (btn != null)
            {
                btn.Style = (Style)FindResource("NavButtonActive");
                _activeNavButton = btn;
            }

            // Set page title
            txtPageTitle.Text = GetPageTitle(page);

            // Load page
            UIElement? content = page switch
            {
                "Dashboard" => new Views.DashboardView(),
                "ProductGroups" => new ProductGroupsPage(),
                "Products" => new ProductsPage(),
                "Ledgers" => new LedgersPage(),
                "PurchaseEntry" => new PurchaseEntryPage(),
                "PurchaseList" => new PurchaseListPage(),
                "SaleEntry" => new SaleEntryPage(),
                "SaleList" => new SaleListPage(),
                "ReturnSaleEntry" => new ReturnSalePage(),
                "Payment" => new VoucherPage(1),
                "Receipt" => new VoucherPage(2),
                "StockReport" => new StockReportPage(),
                "SalesReport" => new SalesReportPage(),
                "LedgerReport" => new LedgerReportPage(),
                "OutstandingReport" => new OutstandingReportPage(),
                _ => new Views.DashboardView()
            };

            MainContent.Content = content;
        }

        private static string GetPageTitle(string page) => page switch
        {
            "Dashboard" => "Dashboard",
            "ProductGroups" => "Masters > Product Groups",
            "Products" => "Masters > Products",
            "Ledgers" => "Masters > Ledgers",
            "PurchaseEntry" => "Transactions > Purchase Entry",
            "PurchaseList" => "Transactions > Purchase List",
            "SaleEntry" => "Transactions > Sale Entry",
            "SaleList" => "Transactions > Sale List",
            "ReturnSaleEntry" => "Transactions > Sale Return",
            "Payment" => "Accounts > Payment Voucher",
            "Receipt" => "Accounts > Receipt Voucher",
            "StockReport" => "Reports > Stock Report",
            "SalesReport" => "Reports > Sales Report",
            "LedgerReport" => "Reports > Ledger Report",
            "OutstandingReport" => "Reports > Outstanding Report",
            _ => page
        };
    }
}
