using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using SAMSData;

namespace SAMSClient
{
    // ── View-model records ────────────────────────────────────────────
    public class RecentSaleRow
    {
        public string TransactionDateStr { get; set; }
        public string BillNo             { get; set; }
        public string Customer           { get; set; }
        public string Amount             { get; set; }
        public string PayMode            { get; set; }
    }

    public class TopProductRow
    {
        public string ProductName { get; set; }
        public string AmountStr  { get; set; }
        public double BarWidth   { get; set; }
    }

    public partial class DashboardPage : Page
    {
        // ── Injected / hard-coded progress bar max width ──────────────
        private const double BarMaxWidth = 140;

        public DashboardPage()
        {
            InitializeComponent();
            dtpFrom.SelectedDate = DateTime.Today.AddDays(-30);
            dtpTo.SelectedDate   = DateTime.Today;
            Loaded += (s, e) => RefreshData();
        }

        // ── Public refresh (called by MainWindow after dialogs close) ─
        public void RefreshData()
        {
            try
            {
                var from = dtpFrom.SelectedDate ?? DateTime.Today.AddDays(-30);
                var to   = (dtpTo.SelectedDate ?? DateTime.Today).AddDays(1).AddSeconds(-1);
                LoadKpis(from, to);
                LoadRecentSales(from, to);
                LoadPaymentBreakdown(from, to);
                LoadTopProducts(from, to);
                LoadWeekChart();
                lblLastRefresh.Text = $"Last refresh: {DateTime.Now:hh:mm tt}";
            }
            catch (Exception ex)
            {
                // Silently absorb data errors – show placeholder zeros
                System.Diagnostics.Debug.WriteLine("Dashboard refresh error: " + ex.Message);
            }
        }

        // ═════════════════════════════════════════════════════════════
        //   KPI CARDS
        // ═════════════════════════════════════════════════════════════
        private void LoadKpis(DateTime from, DateTime to)
        {
            try
            {
                var sm    = new SAMSManager();
                var today = DateTime.Today;
                var todayEnd = today.AddDays(1).AddSeconds(-1);

                // Today's sales
                var todaySales = sm.GetSaleList(today, todayEnd);
                double todayAmt   = todaySales?.Sum(s => s.NetAmount ?? 0) ?? 0;
                int    todayCount = todaySales?.Count ?? 0;
                lblTodaySales.Text      = "₹" + todayAmt.ToString("N2");
                lblTodaySalesCount.Text = $"{todayCount} bill{(todayCount == 1 ? "" : "s")}";

                // Period sales
                var periodSales = sm.GetSaleList(from, to);
                double periodAmt   = periodSales?.Sum(s => s.NetAmount ?? 0) ?? 0;
                int    periodCount = periodSales?.Count ?? 0;
                lblPeriodSales.Text      = "₹" + periodAmt.ToString("N2");
                lblPeriodSalesCount.Text = $"{periodCount} bill{(periodCount == 1 ? "" : "s")}";

                // Period purchases
                var periodPurch = sm.GetPurchaseList(from, to);
                double purchAmt   = periodPurch?.Sum(p => p.InvoiceAmount ?? 0) ?? 0;
                int    purchCount = periodPurch?.Count ?? 0;
                lblPeriodPurchases.Text = "₹" + purchAmt.ToString("N2");
                lblPurchaseCount.Text   = $"{purchCount} order{(purchCount == 1 ? "" : "s")}";

                // Cash on hand
                if (App.CashLedger > 0)
                {
                    double cashBal = sm.GetLedgerBalance(App.CashLedger);
                    lblCashBalance.Text = "₹" + cashBal.ToString("N2");
                }
                else
                {
                    lblCashBalance.Text = "₹0.00";
                }

                // Card / swipe balance
                if (App.SwipeLedger > 0)
                {
                    double cardBal = sm.GetLedgerBalance(App.SwipeLedger);
                    lblCardAmount.Text = "Card: ₹" + cardBal.ToString("N2");
                }
                else
                {
                    lblCardAmount.Text = "Card: ₹0.00";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("KPI error: " + ex.Message);
            }
        }

        // ═════════════════════════════════════════════════════════════
        //   RECENT SALES
        // ═════════════════════════════════════════════════════════════
        private void LoadRecentSales(DateTime from, DateTime to)
        {
            try
            {
                var sm   = new SAMSManager();
                var list = sm.GetSaleList(from, to);
                if (list == null) return;

                var rows = list
                    .OrderByDescending(s => s.TransactionDate)
                    .Take(20)
                    .Select(s =>
                    {
                        string payMode = "Cash";
                        if (s.Ledger != null)
                        {
                            int lid = s.Ledger.LedgerID;
                            if (lid == App.SwipeLedger)   payMode = "Card";
                            else if (lid != App.CashLedger) payMode = "Credit";
                        }

                        return new RecentSaleRow
                        {
                            TransactionDateStr = s.TransactionDate.HasValue
                                ? s.TransactionDate.Value.ToString("dd/MM/yy") : "-",
                            BillNo   = s.BillNumber.ToString(),
                            Customer = s.CustomerName ?? "-",
                            Amount   = "₹" + (s.NetAmount ?? 0).ToString("N2"),
                            PayMode  = payMode
                        };
                    }).ToList();

                gridRecentSales.ItemsSource = rows;
                lblRecentSalesTotal.Text = $"{rows.Count} records";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RecentSales error: " + ex.Message);
            }
        }

        // ═════════════════════════════════════════════════════════════
        //   PAYMENT BREAKDOWN
        // ═════════════════════════════════════════════════════════════
        private void LoadPaymentBreakdown(DateTime from, DateTime to)
        {
            try
            {
                var sm   = new SAMSManager();
                var list = sm.GetSaleList(from, to);
                if (list == null) return;

                double cashTotal   = 0;
                double cardTotal   = 0;
                double creditTotal = 0;

                foreach (var s in list)
                {
                    double amt = s.NetAmount ?? 0;
                    if (s.Ledger == null) { cashTotal += amt; continue; }

                    int lid = s.Ledger.LedgerID;
                    if (lid == App.CashLedger)        cashTotal   += amt;
                    else if (lid == App.SwipeLedger)  cardTotal   += amt;
                    else                               creditTotal += amt;
                }

                double grand = cashTotal + cardTotal + creditTotal;
                if (grand <= 0) grand = 1;   // avoid divide-by-zero

                double cashPct   = cashTotal   / grand;
                double cardPct   = cardTotal   / grand;
                double creditPct = creditTotal / grand;

                lblCashPct.Text   = (cashPct   * 100).ToString("0") + "%";
                lblCardPct.Text   = (cardPct   * 100).ToString("0") + "%";
                lblCreditPct.Text = (creditPct * 100).ToString("0") + "%";

                lblCashAmt.Text   = "₹" + cashTotal.ToString("N2");
                lblCardAmt.Text   = "₹" + cardTotal.ToString("N2");
                lblCreditAmt.Text = "₹" + creditTotal.ToString("N2");

                // Animate width of progress bars using ActualWidth of parent
                SetBarWidth(barCash,   cashPct);
                SetBarWidth(barCard,   cardPct);
                SetBarWidth(barCredit, creditPct);

                lblSummaryTotal.Text = "₹" + (grand == 1 ? 0 : grand).ToString("N2");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("PayBreakdown error: " + ex.Message);
            }
        }

        private void SetBarWidth(Border bar, double pct)
        {
            // Parent Border.ActualWidth not reliable before render; use fixed 200px max
            bar.Width = Math.Max(2, pct * 200);
        }

        // ═════════════════════════════════════════════════════════════
        //   TOP PRODUCTS
        // ═════════════════════════════════════════════════════════════
        private void LoadTopProducts(DateTime from, DateTime to)
        {
            try
            {
                var sm      = new SAMSManager();
                var details = sm.GetSaleDetails(from, to);
                if (details == null) return;

                var grouped = details
                    .GroupBy(d => d.ProductName ?? "Unknown")
                    .Select(g => new { Name = g.Key, Total = g.Sum(x => x.Amount) })
                    .OrderByDescending(x => x.Total)
                    .Take(8)
                    .ToList();

                double max = grouped.Any() ? grouped.Max(x => x.Total) : 1;
                if (max <= 0) max = 1;

                lstTopProducts.ItemsSource = grouped.Select(x => new TopProductRow
                {
                    ProductName = x.Name,
                    AmountStr   = "₹" + x.Total.ToString("N0"),
                    BarWidth    = (x.Total / max) * BarMaxWidth
                }).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("TopProducts error: " + ex.Message);
            }
        }

        // ═════════════════════════════════════════════════════════════
        //   7-DAY BAR CHART
        // ═════════════════════════════════════════════════════════════
        private void LoadWeekChart()
        {
            try
            {
                chartGrid.Children.Clear();

                var sm   = new SAMSManager();
                var days = Enumerable.Range(0, 7)
                    .Select(i => DateTime.Today.AddDays(-6 + i))
                    .ToList();

                var allSales = sm.GetSaleList(days[0], days[6].AddDays(1).AddSeconds(-1));
                var dailyAmt = days.Select(d =>
                {
                    double amt = allSales?
                        .Where(s => s.TransactionDate.HasValue &&
                                    s.TransactionDate.Value.Date == d.Date)
                        .Sum(s => s.NetAmount ?? 0) ?? 0;
                    return new { Day = d, Amount = amt };
                }).ToList();

                double maxAmt = dailyAmt.Max(x => x.Amount);
                if (maxAmt <= 0) maxAmt = 1;

                // Build chart grid
                int cols = days.Count;
                var grid = new Grid { HorizontalAlignment = HorizontalAlignment.Stretch };
                for (int i = 0; i < cols; i++)
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });

                var gradBrush = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint   = new Point(0, 1)
                };
                gradBrush.GradientStops.Add(new GradientStop(Color.FromRgb(37, 99, 235), 0));
                gradBrush.GradientStops.Add(new GradientStop(Color.FromArgb(80, 37, 99, 235), 1));

                for (int i = 0; i < cols; i++)
                {
                    double pct = dailyAmt[i].Amount / maxAmt;

                    // Bar
                    var bar = new Border
                    {
                        Background    = gradBrush.Clone(),
                        CornerRadius  = new CornerRadius(4, 4, 0, 0),
                        VerticalAlignment = VerticalAlignment.Bottom,
                        Height        = Math.Max(4, pct * 120),
                        Margin        = new Thickness(4, 0, 4, 0),
                        ToolTip       = $"{dailyAmt[i].Day:ddd dd/MM}\n₹{dailyAmt[i].Amount:N0}"
                    };
                    Grid.SetColumn(bar, i);
                    Grid.SetRow(bar, 0);
                    grid.Children.Add(bar);

                    // Day label
                    var lbl = new TextBlock
                    {
                        Text              = dailyAmt[i].Day.ToString("ddd"),
                        FontSize          = 10,
                        Foreground        = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetColumn(lbl, i);
                    Grid.SetRow(lbl, 1);
                    grid.Children.Add(lbl);
                }

                chartGrid.Children.Add(grid);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WeekChart error: " + ex.Message);
            }
        }

        // ── Button handlers ───────────────────────────────────────────
        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => RefreshData();

        private void BtnToday_Click(object sender, RoutedEventArgs e)
        {
            dtpFrom.SelectedDate = DateTime.Today;
            dtpTo.SelectedDate   = DateTime.Today;
            RefreshData();
        }
    }
}
