using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SAMSClient
{
    public partial class MainWindowRetail : Window
    {
        private DispatcherTimer _clock;

        public MainWindowRetail()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Set business name in sidebar
            try
            {
                if (App.businessData != null)
                {
                    BusinessBanner.Text = App.businessData.BusinessName;
                }
            }
            catch { }

            // Set user display name
            try
            {
                string user = App.UserName ?? "User";
                lblUserName.Text = user;
                UserInitials.Text = user.Length > 0 ? user[0].ToString().ToUpper() : "U";
                TopBarInitials.Text = UserInitials.Text;
            }
            catch { }

            // Start clock
            _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _clock.Tick += (s, a) => lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
            _clock.Start();
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");

            // Navigate to dashboard as home page
            NavigateToDashboard();
        }

        // ── Sidebar: Dashboard button ──────────────────────────────────
        private void NavDashboard_Click(object sender, RoutedEventArgs e)
        {
            NavigateToDashboard();
        }

        private void NavigateToDashboard()
        {
            lblPageTitle.Text = "Dashboard";
            HighlightNav(btnNavDashboard);
            var dashboard = new DashboardPage();
            MainFrame.Navigate(dashboard);
        }

        // ── Sidebar: Generic menu navigation ──────────────────────────
        private void NavMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string tag = ((Button)sender).Tag?.ToString() ?? "";

                switch (tag)
                {
                    case "1":
                        lblPageTitle.Text = "New Sale";
                        OpenDialog(() => new SalePageRetail());
                        break;

                    case "2":
                        lblPageTitle.Text = "Sale List";
                        OpenDialog(() => new SalePageListRetail());
                        break;

                    case "3":
                        lblPageTitle.Text = "New Purchase";
                        OpenDialog(() => new PurchasePageRetail());
                        break;

                    case "4":
                        lblPageTitle.Text = "Purchase List";
                        OpenDialog(() => new PurchaseListRetail());
                        break;

                    case "RTN1":
                        lblPageTitle.Text = "Return Sale";
                        OpenDialog(() => new ReturnSalePageListRetail());
                        break;

                    case "5":
                        lblPageTitle.Text = "Receipt Voucher";
                        OpenDialog(() => { var v = new VourcherPage(); v.voucherType = 1; return v; });
                        break;

                    case "6":
                        lblPageTitle.Text = "Payment Voucher";
                        OpenDialog(() => { var v = new VourcherPage(); v.voucherType = 2; return v; });
                        break;

                    case "9":
                        lblPageTitle.Text = "Accounts";
                        OpenDialog(() => new AccountsPage());
                        break;

                    case "10":
                        lblPageTitle.Text = "Products";
                        OpenDialog(() => new ProductsPage());
                        break;

                    case "11":
                        lblPageTitle.Text = "Product Groups";
                        OpenDialog(() => new ProductGroupPage());
                        break;

                    case "12":
                        lblPageTitle.Text = "Reports";
                        OpenDialog(() => new ReportsPage());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenDialog(Func<Window> factory)
        {
            try
            {
                var win = factory();
                win.Owner = this;
                win.ShowDialog();
                // Refresh dashboard KPIs after any transaction window closes
                if (MainFrame.Content is DashboardPage dp)
                {
                    dp.RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Sign out of SAMS Retail?", "Confirm Sign Out",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _clock?.Stop();
                var login = new SAMSLogin();
                login.Show();
                this.Close();
            }
        }

        // ── Helper: highlight active nav button ───────────────────────
        private Button _activeNav;

        private void HighlightNav(Button btn)
        {
            if (_activeNav != null)
                _activeNav.Style = (Style)FindResource("SidebarNavButton");

            btn.Style = (Style)FindResource("SidebarNavButtonActive");
            _activeNav = btn;
        }
    }
}
