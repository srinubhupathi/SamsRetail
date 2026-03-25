using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Transactions
{
    public partial class VoucherPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private readonly int _voucherType; // 1=Payment, 2=Receipt

        public VoucherPage(int voucherType)
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            _voucherType = voucherType;
            Loaded += VoucherPage_Loaded;
        }

        private void VoucherPage_Loaded(object sender, RoutedEventArgs e)
        {
            bool isPayment = _voucherType == 1;
            txtVoucherTitle.Text = isPayment ? "Payment Voucher" : "Receipt Voucher";
            txtListTitle.Text = isPayment ? "Recent Payments" : "Recent Receipts";
            txtFromLabel.Text = isPayment ? "FROM LEDGER (Cash/Bank) *" : "FROM LEDGER (Customer) *";
            txtToLabel.Text = isPayment ? "TO LEDGER (Payee/Vendor) *" : "TO LEDGER (Cash/Bank) *";

            dpVoucherDate.SelectedDate = DateTime.Today;
            LoadLedgers();
            SetNextVoucherNo();
            LoadVouchers();
        }

        private void LoadLedgers()
        {
            var ledgers = _repo.GetLedgers(App.BusinessID);
            cmbFromLedger.ItemsSource = ledgers;
            cmbToLedger.ItemsSource = ledgers;
        }

        private void SetNextVoucherNo()
        {
            try
            {
                int next = _repo.GetNextVoucherNumber(_voucherType, App.BusinessID);
                txtVoucherNo.Text = next.ToString();
            }
            catch { txtVoucherNo.Text = "1"; }
        }

        private void LoadVouchers()
        {
            try
            {
                var vouchers = _repo.GetVoucherList(_voucherType, App.BusinessID);
                var items = vouchers.Select(v => new VoucherItem
                {
                    VoucherID = v.VoucherID,
                    VoucherNo = v.VoucherNo ?? 0,
                    DateDisplay = v.VoucherDate?.ToString("dd/MM/yyyy") ?? "",
                    FromLedgerName = v.Ledger?.LedgerName ?? "",
                    ToLedgerName = v.Ledger1?.LedgerName ?? "",
                    Amount = v.Amount ?? 0,
                    AmountDisplay = $"₹ {v.Amount ?? 0:N2}",
                    Narration = v.Narration ?? ""
                }).ToList();
                dgVouchers.ItemsSource = items;
            }
            catch { }
        }

        private void cmbFromLedger_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowLedgerBalance(cmbFromLedger, txtFromBalance);
        }

        private void cmbToLedger_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowLedgerBalance(cmbToLedger, txtToBalance);
        }

        private void ShowLedgerBalance(ComboBox cmb, System.Windows.Controls.TextBlock txt)
        {
            try
            {
                if (cmb.SelectedValue is int ledgerID && ledgerID > 0)
                {
                    double bal = _repo.GetLedgerBalance(ledgerID);
                    txt.Text = $"Balance: {(bal >= 0 ? $"₹ {Math.Abs(bal):N2} Cr" : $"₹ {Math.Abs(bal):N2} Dr")}";
                }
                else
                {
                    txt.Text = "Balance: --";
                }
            }
            catch { }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            try
            {
                double.TryParse(txtAmount.Text, out double amount);
                int.TryParse(txtVoucherNo.Text, out int vno);

                var voucher = new Voucher
                {
                    BusinessID = App.BusinessID,
                    VoucherType = _voucherType,
                    VoucherNo = vno,
                    ManualVoucherNo = txtManualNo.Text.Trim(),
                    VoucherDate = dpVoucherDate.SelectedDate ?? DateTime.Today,
                    FromLedger = cmbFromLedger.SelectedValue as int?,
                    ToLedger = cmbToLedger.SelectedValue as int?,
                    Amount = amount,
                    ChqNo = txtChequeNo.Text.Trim(),
                    Narration = txtNarration.Text.Trim()
                };

                _repo.SaveVoucher(voucher);
                MessageBox.Show("Voucher saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadVouchers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadVouchers();

        private void btnDeleteVoucher_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is VoucherItem item)
            {
                var r = MessageBox.Show($"Delete Voucher #{item.VoucherNo}?", "Confirm",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (r == MessageBoxResult.Yes)
                {
                    try
                    {
                        _repo.DeleteVoucher(item.VoucherID);
                        MessageBox.Show("Voucher deleted!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadVouchers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private bool Validate()
        {
            if (cmbFromLedger.SelectedValue == null)
            {
                MessageBox.Show("Select From Ledger.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cmbToLedger.SelectedValue == null)
            {
                MessageBox.Show("Select To Ledger.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!double.TryParse(txtAmount.Text, out double amt) || amt <= 0)
            {
                MessageBox.Show("Enter valid amount.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            cmbFromLedger.SelectedIndex = -1;
            cmbToLedger.SelectedIndex = -1;
            txtAmount.Text = "0.00";
            txtChequeNo.Clear();
            txtNarration.Clear();
            txtManualNo.Clear();
            txtFromBalance.Text = "Balance: --";
            txtToBalance.Text = "Balance: --";
            dpVoucherDate.SelectedDate = DateTime.Today;
            SetNextVoucherNo();
        }
    }

    public class VoucherItem
    {
        public int VoucherID { get; set; }
        public int VoucherNo { get; set; }
        public string DateDisplay { get; set; } = "";
        public string FromLedgerName { get; set; } = "";
        public string ToLedgerName { get; set; } = "";
        public double Amount { get; set; }
        public string AmountDisplay { get; set; } = "";
        public string Narration { get; set; } = "";
    }
}
