using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Masters
{
    public partial class LedgersPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<LedgerDisplayItem> _allLedgers = new();
        private int _selectedLedgerID = 0;

        public LedgersPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += LedgersPage_Loaded;
        }

        private void LedgersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDropdowns();
            LoadLedgers();
        }

        private void LoadDropdowns()
        {
            var groups = _repo.GetLedgerGroups();
            cmbLedgerGroup.ItemsSource = groups;
            if (groups.Any()) cmbLedgerGroup.SelectedIndex = 0;

            var filterGroups = new List<LedgerGroup> { new LedgerGroup { LedgerGroupID = 0, GroupName = "All Groups" } };
            filterGroups.AddRange(groups);
            cmbFilterGroup.ItemsSource = filterGroups;
            cmbFilterGroup.SelectedIndex = 0;

            cmbBalanceType.SelectedIndex = 0;
        }

        private void LoadLedgers()
        {
            var ledgers = _repo.GetLedgers(App.BusinessID);
            var groups = _repo.GetLedgerGroups();
            var groupDict = groups.ToDictionary(g => g.LedgerGroupID, g => g.GroupName);

            _allLedgers = ledgers.Select(l =>
            {
                double bal = _repo.GetLedgerBalance(l.LedgerID);
                string balDisplay = bal >= 0 ? $"₹ {Math.Abs(bal):N2} Cr" : $"₹ {Math.Abs(bal):N2} Dr";

                return new LedgerDisplayItem
                {
                    LedgerID = l.LedgerID,
                    LedgerName = l.LedgerName,
                    GroupName = groupDict.ContainsKey(l.LedgerGroupID) ? groupDict[l.LedgerGroupID] : "-",
                    Phone1 = l.Phone1 ?? "",
                    Place = l.Place ?? "",
                    BalanceDisplay = balDisplay,
                    // edit fields
                    LedgerGroupID = l.LedgerGroupID,
                    Address = l.Address ?? "",
                    State = l.State ?? "",
                    Pin = l.Pin ?? "",
                    PAN = l.PAN ?? "",
                    TIN = l.TIN ?? "",
                    Email = l.Email ?? "",
                    OpenningBalance = l.OpenningBalance ?? 0,
                    OpenningBalanceType = l.OpenningBalanceType ?? 1
                };
            }).ToList();

            FilterGrid();
        }

        private void FilterGrid()
        {
            string search = txtSearch.Text?.ToLower() ?? "";
            int? filterGroup = cmbFilterGroup.SelectedValue as int?;

            var filtered = _allLedgers.AsEnumerable();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(l =>
                    l.LedgerName.ToLower().Contains(search) ||
                    (l.Place?.ToLower().Contains(search) ?? false) ||
                    (l.Phone1?.Contains(search) ?? false));
            if (filterGroup.HasValue && filterGroup > 0)
                filtered = filtered.Where(l => l.LedgerGroupID == filterGroup);

            var list = filtered.ToList();
            dgLedgers.ItemsSource = list;
            txtCount.Text = $"{list.Count} ledger(s)";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterGrid();
        private void cmbFilterGroup_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterGrid();

        private void dgLedgers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgLedgers.SelectedItem is LedgerDisplayItem lv)
            {
                _selectedLedgerID = lv.LedgerID;
                txtLedgerName.Text = lv.LedgerName;
                txtAddress.Text = lv.Address;
                txtPlace.Text = lv.Place;
                txtState.Text = lv.State;
                txtPin.Text = lv.Pin;
                txtPhone.Text = lv.Phone1;
                txtPAN.Text = lv.PAN;
                txtTIN.Text = lv.TIN;
                txtEmail.Text = lv.Email;
                txtOpeningBalance.Text = lv.OpenningBalance.ToString("N2");
                cmbBalanceType.SelectedIndex = lv.OpenningBalanceType == 1 ? 0 : 1;

                // Set group
                var groups = cmbLedgerGroup.ItemsSource as List<LedgerGroup>;
                cmbLedgerGroup.SelectedItem = groups?.FirstOrDefault(g => g.LedgerGroupID == lv.LedgerGroupID);

                // Show balance
                double bal = _repo.GetLedgerBalance(lv.LedgerID);
                txtCurrentBalance.Text = bal >= 0
                    ? $"₹ {Math.Abs(bal):N2} Cr"
                    : $"₹ {Math.Abs(bal):N2} Dr";
                balanceInfo.Visibility = Visibility.Visible;

                btnUpdate.IsEnabled = true;
                btnDelete.IsEnabled = true;
                btnSave.IsEnabled = false;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                if (_repo.IsLedgerNameExists(0, App.BusinessID, txtLedgerName.Text.Trim()))
                {
                    MessageBox.Show("Ledger with this name already exists!", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var l = BuildLedger(0);
                _repo.SaveLedger(l);
                MessageBox.Show("Ledger saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm(); LoadLedgers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                if (_repo.IsLedgerNameExists(_selectedLedgerID, App.BusinessID, txtLedgerName.Text.Trim()))
                {
                    MessageBox.Show("Another ledger with this name already exists!", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var l = BuildLedger(_selectedLedgerID);
                _repo.UpdateLedger(l);
                MessageBox.Show("Ledger updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm(); LoadLedgers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLedgerID == 0) return;
            var r = MessageBox.Show("Delete this ledger?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                _repo.DeleteLedger(_selectedLedgerID);
                MessageBox.Show("Ledger deleted!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm(); LoadLedgers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private Ledger BuildLedger(int id)
        {
            double.TryParse(txtOpeningBalance.Text, out double ob);
            int balType = cmbBalanceType.SelectedIndex == 0 ? 1 : 2;
            return new Ledger
            {
                LedgerID = id,
                LedgerGroupID = (int)(cmbLedgerGroup.SelectedValue ?? 1),
                LedgerName = txtLedgerName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Place = txtPlace.Text.Trim(),
                State = txtState.Text.Trim(),
                Pin = txtPin.Text.Trim(),
                Phone1 = txtPhone.Text.Trim(),
                PAN = txtPAN.Text.Trim(),
                TIN = txtTIN.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                OpenningBalance = ob,
                OpenningBalanceType = balType,
                MasterBusinessID = App.BusinessID,
                Status = 1,
                CreatedDate = DateTime.Today
            };
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtLedgerName.Text))
            {
                MessageBox.Show("Ledger name is required.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLedgerName.Focus();
                return false;
            }
            if (cmbLedgerGroup.SelectedValue == null)
            {
                MessageBox.Show("Please select ledger group.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            _selectedLedgerID = 0;
            txtLedgerName.Clear(); txtAddress.Clear(); txtPlace.Clear();
            txtState.Clear(); txtPin.Clear(); txtPhone.Clear();
            txtPAN.Clear(); txtTIN.Clear(); txtEmail.Clear();
            txtOpeningBalance.Text = "0.00";
            cmbBalanceType.SelectedIndex = 0;
            if (cmbLedgerGroup.Items.Count > 0) cmbLedgerGroup.SelectedIndex = 0;
            balanceInfo.Visibility = Visibility.Collapsed;
            btnSave.IsEnabled = true;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;
            dgLedgers.SelectedItem = null;
        }
    }

    public class LedgerDisplayItem
    {
        public int LedgerID { get; set; }
        public string LedgerName { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string Phone1 { get; set; } = "";
        public string Place { get; set; } = "";
        public string BalanceDisplay { get; set; } = "";
        // edit fields
        public int LedgerGroupID { get; set; }
        public string Address { get; set; } = "";
        public string State { get; set; } = "";
        public string Pin { get; set; } = "";
        public string PAN { get; set; } = "";
        public string TIN { get; set; } = "";
        public string Email { get; set; } = "";
        public double OpenningBalance { get; set; }
        public int OpenningBalanceType { get; set; }
    }
}
