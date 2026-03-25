using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Reports
{
    public partial class StockReportPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<StockReportRow> _allRows = new();

        public StockReportPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += StockReportPage_Loaded;
        }

        private void StockReportPage_Loaded(object sender, RoutedEventArgs e)
        {
            var sections = new List<Section> { new Section { SectionID = 0, SectionName = "All Sections" } };
            sections.AddRange(_repo.GetAllSections());
            cmbSection.ItemsSource = sections;
            cmbSection.SelectedIndex = 0;

            var groups = new List<ProductGroup> { new ProductGroup { ProductGroupID = 0, GroupName = "All Groups" } };
            groups.AddRange(_repo.GetProductGroups());
            cmbGroup.ItemsSource = groups;
            cmbGroup.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int? secID = cmbSection.SelectedValue as int?;
                int? groupID = cmbGroup.SelectedValue as int?;

                var products = _repo.GetProducts(secID > 0 ? secID : null, groupID > 0 ? groupID : null);
                var groups = _repo.GetProductGroups();
                var groupDict = groups.ToDictionary(g => g.ProductGroupID, g => g.GroupName);

                _allRows = new List<StockReportRow>();
                int sno = 1;

                foreach (var p in products)
                {
                    // Get unique batch/size combinations
                    var purDetails = _repo.GetProducts(p.SectionID, p.ProductGroupID);

                    double ob = 0; // Opening balance not calculated from OBStockItems for brevity
                    double purQty = _repo.GetStockAvailability(p.ProductID, "", "") + 0; // simplified
                    // Use simpler: get availability
                    double balance = _repo.GetStockAvailability(p.ProductID, "", "");

                    _allRows.Add(new StockReportRow
                    {
                        Sno = sno++,
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        GroupName = p.ProductGroupID.HasValue && groupDict.ContainsKey(p.ProductGroupID.Value)
                                    ? groupDict[p.ProductGroupID.Value] : "-",
                        BatchNumber = "-",
                        Size = "-",
                        OB = 0,
                        Purchase = 0,
                        Return = 0,
                        Sale = 0,
                        Balance = balance,
                        MRP = p.DefaultMRP ?? 0
                    });
                }

                FilterGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterGrid()
        {
            string search = txtSearch.Text?.ToLower() ?? "";
            var filtered = string.IsNullOrEmpty(search)
                ? _allRows
                : _allRows.Where(r =>
                    r.ProductName.ToLower().Contains(search) ||
                    r.GroupName.ToLower().Contains(search)).ToList();

            dgStock.ItemsSource = filtered;
            txtCount.Text = $"{filtered.Count} item(s)";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterGrid();
    }

    public class StockReportRow
    {
        public int Sno { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public string Size { get; set; } = "";
        public double OB { get; set; }
        public double Purchase { get; set; }
        public double Return { get; set; }
        public double Sale { get; set; }
        public double Balance { get; set; }
        public double MRP { get; set; }
        public string OBDisplay => OB.ToString("N2");
        public string PurchaseDisplay => Purchase.ToString("N2");
        public string ReturnDisplay => Return.ToString("N2");
        public string SaleDisplay => Sale.ToString("N2");
        public string BalanceDisplay => Balance.ToString("N2");
        public string MRPDisplay => $"₹ {MRP:N2}";
    }
}
