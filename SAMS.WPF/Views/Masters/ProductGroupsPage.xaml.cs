using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SAMS.WPF.Data.Entities;
using SAMS.WPF.Data.Repositories;

namespace SAMS.WPF.Views.Masters
{
    public partial class ProductGroupsPage : UserControl
    {
        private readonly SAMSRepository _repo;
        private List<ProductGroupView> _allGroups = new();
        private int _selectedGroupID = 0;

        public ProductGroupsPage()
        {
            InitializeComponent();
            _repo = new SAMSRepository();
            Loaded += ProductGroupsPage_Loaded;
        }

        private void ProductGroupsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSections();
            LoadGroups();
        }

        private void LoadSections()
        {
            var sections = _repo.GetAllSections();
            sections.Insert(0, new Section { SectionID = 0, SectionName = "(All Sections)" });
            cmbSection.ItemsSource = sections;
            cmbSection.SelectedIndex = 0;
        }

        private void LoadGroups()
        {
            var groups = _repo.GetProductGroups();
            var sections = _repo.GetAllSections();
            var sectionDict = sections.ToDictionary(s => s.SectionID, s => s.SectionName);

            _allGroups = groups.Select(g => new ProductGroupView
            {
                ProductGroupID = g.ProductGroupID,
                GroupName = g.GroupName,
                SectionName = g.SectionID.HasValue && sectionDict.ContainsKey(g.SectionID.Value)
                              ? sectionDict[g.SectionID.Value] : "-",
                ParentGroupName = g.ParentGroupID.HasValue
                                  ? groups.FirstOrDefault(x => x.ProductGroupID == g.ParentGroupID)?.GroupName ?? "-"
                                  : "-",
                Description = g.Description ?? "",
                SectionID = g.SectionID,
                ParentGroupID = g.ParentGroupID
            }).ToList();

            FilterGrid();
            LoadParentGroups();
        }

        private void LoadParentGroups()
        {
            var groups = _repo.GetProductGroups();
            var parent = new List<ProductGroup> { new ProductGroup { ProductGroupID = 0, GroupName = "(None)" } };
            parent.AddRange(groups);
            cmbParentGroup.ItemsSource = parent;
            cmbParentGroup.SelectedIndex = 0;
        }

        private void FilterGrid()
        {
            string search = txtSearch.Text?.ToLower() ?? "";
            var filtered = string.IsNullOrEmpty(search)
                ? _allGroups
                : _allGroups.Where(g =>
                    g.GroupName.ToLower().Contains(search) ||
                    g.SectionName.ToLower().Contains(search)).ToList();

            dgGroups.ItemsSource = filtered;
            txtCount.Text = $"{filtered.Count} group(s)";
        }

        private void cmbSection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterGrid();

        private void dgGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgGroups.SelectedItem is ProductGroupView gv)
            {
                _selectedGroupID = gv.ProductGroupID;
                txtGroupName.Text = gv.GroupName;
                txtDescription.Text = gv.Description;

                // Set section
                var sections = cmbSection.ItemsSource as List<Section>;
                if (sections != null && gv.SectionID.HasValue)
                    cmbSection.SelectedItem = sections.FirstOrDefault(s => s.SectionID == gv.SectionID.Value);

                // Set parent group
                if (cmbParentGroup.ItemsSource is List<ProductGroup> parents && gv.ParentGroupID.HasValue)
                    cmbParentGroup.SelectedItem = parents.FirstOrDefault(p => p.ProductGroupID == gv.ParentGroupID.Value);
                else
                    cmbParentGroup.SelectedIndex = 0;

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
                var pg = new ProductGroup
                {
                    GroupName = txtGroupName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    SectionID = (cmbSection.SelectedValue as int?) > 0 ? (int?)cmbSection.SelectedValue : null,
                    ParentGroupID = (cmbParentGroup.SelectedValue as int?) > 0 ? (int?)cmbParentGroup.SelectedValue : null
                };
                _repo.SaveProductGroup(pg);
                MessageBox.Show("Product group saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            try
            {
                var pg = new ProductGroup
                {
                    ProductGroupID = _selectedGroupID,
                    GroupName = txtGroupName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    SectionID = (cmbSection.SelectedValue as int?) > 0 ? (int?)cmbSection.SelectedValue : null,
                    ParentGroupID = (cmbParentGroup.SelectedValue as int?) > 0 ? (int?)cmbParentGroup.SelectedValue : null
                };
                _repo.UpdateProductGroup(pg);
                MessageBox.Show("Product group updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroupID == 0) return;
            var result = MessageBox.Show("Are you sure you want to delete this product group?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _repo.DeleteProductGroup(_selectedGroupID);
                MessageBox.Show("Product group deleted!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            _selectedGroupID = 0;
            txtGroupName.Clear();
            txtDescription.Clear();
            cmbSection.SelectedIndex = 0;
            cmbParentGroup.SelectedIndex = 0;
            btnSave.IsEnabled = true;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;
            dgGroups.SelectedItem = null;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                MessageBox.Show("Please enter group name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtGroupName.Focus();
                return false;
            }
            return true;
        }
    }

    public class ProductGroupView
    {
        public int ProductGroupID { get; set; }
        public string GroupName { get; set; } = "";
        public string SectionName { get; set; } = "";
        public string? ParentGroupName { get; set; }
        public string? Description { get; set; }
        public int? SectionID { get; set; }
        public int? ParentGroupID { get; set; }
    }
}
