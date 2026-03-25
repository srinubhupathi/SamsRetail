using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Reports
{
    public partial class SalesReportPage : UserControl
    {
        private readonly SAMSRepository _repo;

        public SalesReportPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += SalesReportPage_Loaded;
        }

        private void SalesReportPage_Loaded(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dpTo.SelectedDate = DateTime.Today;

            var sections = new List<Section> { new Section { SectionID = 0, SectionName = "All Sections" } };
            sections.AddRange(_repo.GetAllSections());
            cmbSection.ItemsSource = sections;
            cmbSection.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime from = dpFrom.SelectedDate ?? DateTime.Today.AddMonths(-1);
                DateTime to = (dpTo.SelectedDate ?? DateTime.Today).AddDays(1);

                var sales = _repo.GetSaleList(from, to);
                var rows = new List<SalesReportRow>();
                int sno = 1;

                foreach (var s in sales)
                {
                    var sale = _repo.GetSale(s.SalesID);
                    if (sale == null) continue;

                    foreach (var d in sale.SaleDetails)
                    {
                        rows.Add(new SalesReportRow
                        {
                            Sno = sno++,
                            DateDisplay = s.TransactionDate?.ToString("dd/MM/yyyy") ?? "",
                            ProductName = d.ProductName ?? d.Product?.ProductName ?? "",
                            BatchNumber = d.BatchNumber ?? "",
                            Size = d.Size ?? "",
                            Qty = d.Quantity ?? 0,
                            Price = d.SalePrice ?? 0,
                            Amount = (d.Quantity ?? 0) * (d.SalePrice ?? 0),
                            DiscountAmount = d.DiscountAmount ?? 0,
                            NetAmount = d.NetAmount ?? (d.Amount ?? 0)
                        });
                    }
                }

                dgSales.ItemsSource = rows;
                double grandNet = rows.Sum(r => r.NetAmount);
                txtSummary.Text = $"{rows.Count} line(s) from {sales.Count} bills";
                txtGrandTotal.Text = $"Grand Total: ₹ {grandNet:N2}";
                txtTotal.Text = $"Net: ₹ {grandNet:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class SalesReportRow
    {
        public int Sno { get; set; }
        public string DateDisplay { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public string Size { get; set; } = "";
        public double Qty { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public double DiscountAmount { get; set; }
        public double NetAmount { get; set; }
        public string PriceDisplay => $"₹ {Price:N2}";
        public string AmountDisplay => $"₹ {Amount:N2}";
        public string DiscDisplay => $"₹ {DiscountAmount:N2}";
        public string NetDisplay => $"₹ {NetAmount:N2}";
    }
}
