using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Warehouse.Views;
using WarehouseData.Models;
using WarehouseData.Services;
using WhModel = WarehouseData.Models.Warehouse;

namespace Warehouse.Controls
{
    public partial class UserControlWarehouses : UserControl
    {
        public ServiceWhs Service { get; private set; }
        private Organization Org { get; set; }
        private WhModel? _selectedWarehouse;

        public UserControlWarehouses(ServiceWhs serviceWhs)
        {
            InitializeComponent();
            Service = serviceWhs;
            Org = serviceWhs.Org;
            FillWarehousesCollection();
            lbxWhList.Focus();
        }

        public void FillWarehousesCollection()
        {
            int idx = 0;
            if (lbxWhList.SelectedIndex > 0) idx = lbxWhList.SelectedIndex;
            lbxWhList.ItemsSource = null;
            lbxWhList.Items.Clear();
            lbxWhList.ItemsSource = Org.warehouses;
            if (lbxWhList.Items.Count > 0)
            {
                try { lbxWhList.SelectedIndex = idx; }
                catch { lbxWhList.SelectedIndex = -1; }
            }
            if (lbxWhList.SelectedItem != null)
                _selectedWarehouse = (WhModel)lbxWhList.SelectedItem;
            LoadProducts();
            LoadSuppliersForCurrentWarehouse();
        }

        public void RefreshProducts()
        {
            if (_selectedWarehouse != null)
            {
                LoadProducts(); 
                var products = _selectedWarehouse.products;
                dgProducts.ItemsSource = null;
                dgProducts.ItemsSource = products;
                LoadSuppliersForCurrentWarehouse();
            }
        }

        private void LoadProducts()
        {
            if (_selectedWarehouse != null)
            {
                foreach (var prod in _selectedWarehouse.products)
                {
                    prod.Category = Service.Context.categories.FirstOrDefault(c => c.Id == prod.CategoryId);
                    prod.Manufacturer = Service.Context.manufacturers.FirstOrDefault(m => m.Id == prod.ManufacturerId);
                    prod.Supplier = Service.Context.suppliers.FirstOrDefault(s => s.Id == prod.SupplierId);
                }
                dgProducts.ItemsSource = _selectedWarehouse.products;
            }
        }

        private void LoadSuppliersForCurrentWarehouse()
        {
            if (_selectedWarehouse == null) return;
            var supplierIds = _selectedWarehouse.products.Select(p => p.SupplierId).Distinct().ToList();
            var suppliersList = new List<Supplier> { new Supplier { Id = -1, Name = "Все поставщики" } };
            suppliersList.AddRange(Service.Context.suppliers.Where(s => supplierIds.Contains(s.Id)));
            cbSupplierFilter.ItemsSource = suppliersList;
            cbSupplierFilter.SelectedValue = -1;
        }

        private void lbxWhList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWarehouse = (WhModel?)lbxWhList.SelectedItem;
            LoadProducts();
            LoadSuppliersForCurrentWarehouse();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null) return;
            string filter = tbSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(filter))
                dgProducts.ItemsSource = _selectedWarehouse.products;
            else
                dgProducts.ItemsSource = _selectedWarehouse.products.Where(p => p.Name.ToLower().Contains(filter)).ToList();
        }

        private void SupplierFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_selectedWarehouse == null) return;
            var selectedSupplier = cbSupplierFilter.SelectedItem as Supplier;
            if (selectedSupplier == null || selectedSupplier.Id == -1)
                dgProducts.ItemsSource = _selectedWarehouse.products;
            else
                dgProducts.ItemsSource = _selectedWarehouse.products.Where(p => p.SupplierId == selectedSupplier.Id).ToList();
        }

        private void dgProducts_Sorting(object sender, DataGridSortingEventArgs e)
        {
            var col = e.Column;
            var view = CollectionViewSource.GetDefaultView(dgProducts.ItemsSource);
            if (view != null)
            {
                view.SortDescriptions.Clear();
                view.SortDescriptions.Add(new System.ComponentModel.SortDescription(col.SortMemberPath,
                    (e.Column.SortDirection != System.ComponentModel.ListSortDirection.Ascending)
                    ? System.ComponentModel.ListSortDirection.Ascending
                    : System.ComponentModel.ListSortDirection.Descending));
                e.Column.SortDirection = (e.Column.SortDirection == System.ComponentModel.ListSortDirection.Ascending)
                    ? System.ComponentModel.ListSortDirection.Descending
                    : System.ComponentModel.ListSortDirection.Ascending;
                e.Handled = true;
            }
        }

        private void WhAdd_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            WhModWindow win = new WhModWindow("Новый склад", 1, Service);
            win.Owner = Window.GetWindow(this);
            if (win.ShowDialog() == true)
                FillWarehousesCollection();
        }

        private void WhEdit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (_selectedWarehouse != null)
            {
                WhModWindow win = new WhModWindow("Редактирование склада", 2, _selectedWarehouse, Service);
                win.Owner = Window.GetWindow(this);
                if (win.ShowDialog() == true)
                    FillWarehousesCollection();
            }
            else
                MessageBox.Show("Выберите склад для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void WhDelete_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (_selectedWarehouse != null)
            {
                int totalItems = _selectedWarehouse.products.Sum(p => p.StockQuantity);
                if (totalItems > 0)
                {
                    MessageBox.Show("Нельзя удалить склад, на котором есть товары.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                WhModWindow win = new WhModWindow("Удалить склад", 3, _selectedWarehouse, Service);
                win.Owner = Window.GetWindow(this);
                if (win.ShowDialog() == true)
                    FillWarehousesCollection();
            }
            else
                MessageBox.Show("Выберите склад для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}