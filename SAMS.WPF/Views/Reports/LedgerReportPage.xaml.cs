using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Reports
{
    public partial class LedgerReportPage : UserControl
    {
        private readonly SAMSRepository _repo;

        public LedgerReportPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += LedgerReportPage_Loaded;
        }

        private void LedgerReportPage_Loaded(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, 4, 1); // Financial year start
            dpTo.SelectedDate = DateTime.Today;
            var ledgers = _repo.GetLedgers(App.BusinessID);
            cmbLedger.ItemsSource = ledgers;
        }

        private void cmbLedger_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbLedger.SelectedItem is Ledger l)
            {
                balanceBar.Visibility = Visibility.Visible;
                txtLedgerName.Text = l.LedgerName;
                txtLedgerGroup.Text = l.LedgerGroup?.GroupName ?? "";
                double bal = _repo.GetLedgerBalance(l.LedgerID);
                txtBalance.Text = bal >= 0 ? $"₹ {Math.Abs(bal):N2} Cr" : $"₹ {Math.Abs(bal):N2} Dr";
            }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (cmbLedger.SelectedValue is not int ledgerID)
            {
                MessageBox.Show("Please select a ledger.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                DateTime from = dpFrom.SelectedDate ?? DateTime.Today.AddMonths(-12);
                DateTime to = (dpTo.SelectedDate ?? DateTime.Today).AddDays(1);

                var journals = _repo.GetLedgerJournals(App.BusinessID, ledgerID, from, to.AddDays(-1));
                var rows = new List<LedgerJournalRow>();
                int sno = 1;
                double running = 0;

                // Opening balance row
                var ledger = _repo.GetLedger(ledgerID);
                if (ledger != null && (ledger.OpenningBalance ?? 0) != 0)
                {
                    double ob = ledger.OpenningBalance ?? 0;
                    bool isCr = ledger.OpenningBalanceType == 1;
                    running += isCr ? ob : -ob;
                    rows.Add(new LedgerJournalRow
                    {
                        Sno = sno++,
                        DateDisplay = "Opening",
                        Narration = "Opening Balance",
                        EntryType = "OB",
                        DrAmount = isCr ? 0 : ob,
                        CrAmount = isCr ? ob : 0,
                        RunningBalance = running
                    });
                }

                foreach (var j in journals)
                {
                    running += j.CrAmount - j.DrAmount;
                    rows.Add(new LedgerJournalRow
                    {
                        Sno = sno++,
                        DateDisplay = j.TransactionDate.ToString("dd/MM/yyyy"),
                        Narration = j.Narration ?? "",
                        EntryType = j.EntryType ?? "",
                        DrAmount = j.DrAmount,
                        CrAmount = j.CrAmount,
                        RunningBalance = running
                    });
                }

                dgJournals.ItemsSource = rows;
                double totalDr = rows.Sum(r => r.DrAmount);
                double totalCr = rows.Sum(r => r.CrAmount);
                txtSummary.Text = $"{rows.Count} entries";
                txtTotalDr.Text = $"₹ {totalDr:N2}";
                txtTotalCr.Text = $"₹ {totalCr:N2}";
                txtBalance.Text = running >= 0
                    ? $"₹ {Math.Abs(running):N2} Cr"
                    : $"₹ {Math.Abs(running):N2} Dr";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class LedgerJournalRow
    {
        public int Sno { get; set; }
        public string DateDisplay { get; set; } = "";
        public string Narration { get; set; } = "";
        public string EntryType { get; set; } = "";
        public double DrAmount { get; set; }
        public double CrAmount { get; set; }
        public double RunningBalance { get; set; }
        public string DrDisplay => DrAmount > 0 ? $"₹ {DrAmount:N2}" : "";
        public string CrDisplay => CrAmount > 0 ? $"₹ {CrAmount:N2}" : "";
        public string RunningBalDisplay => RunningBalance >= 0
            ? $"₹ {Math.Abs(RunningBalance):N2} Cr"
            : $"₹ {Math.Abs(RunningBalance):N2} Dr";
    }
}
