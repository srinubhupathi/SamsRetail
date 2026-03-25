using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Reports
{
    public partial class OutstandingReportPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<OutstandingRow> _allRows = new();

        public OutstandingReportPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += OutstandingReportPage_Loaded;
        }

        private void OutstandingReportPage_Loaded(object sender, RoutedEventArgs e)
        {
            var groups = new List<LedgerGroup> { new LedgerGroup { LedgerGroupID = 0, GroupName = "All Groups" } };
            groups.AddRange(_repo.GetLedgerGroups());
            cmbGroup.ItemsSource = groups;
            cmbGroup.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var outstanding = _repo.GetOutstandingReport(App.BusinessID);
                _allRows = outstanding.Select((o, i) => new OutstandingRow
                {
                    Sno = i + 1,
                    LedgerID = o.LedgerID,
                    LedgerName = o.LedgerName,
                    Place = o.Place,
                    Balance = o.Balance,
                    BalanceType = o.BalanceType,
                    BalanceDisplay = $"₹ {o.Balance:N2}",
                    IsCrVisible = o.BalanceType == "Cr" ? Visibility.Visible : Visibility.Collapsed
                }).ToList();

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
                : _allRows.Where(r => r.LedgerName.ToLower().Contains(search) ||
                                      (r.Place?.ToLower().Contains(search) ?? false)).ToList();

            dgOutstanding.ItemsSource = filtered;

            double totalDr = filtered.Where(r => r.BalanceType == "Dr").Sum(r => r.Balance);
            double totalCr = filtered.Where(r => r.BalanceType == "Cr").Sum(r => r.Balance);
            txtTotalDr.Text = $"₹ {totalDr:N2}";
            txtTotalCr.Text = $"₹ {totalCr:N2}";
            txtSummary.Text = $"{filtered.Count} ledger(s) with outstanding balance";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterGrid();
    }

    public class OutstandingRow
    {
        public int Sno { get; set; }
        public int LedgerID { get; set; }
        public string LedgerName { get; set; } = "";
        public string Place { get; set; } = "";
        public double Balance { get; set; }
        public string BalanceType { get; set; } = "";
        public string BalanceDisplay { get; set; } = "";
        public Visibility IsCrVisible { get; set; }
    }
}
