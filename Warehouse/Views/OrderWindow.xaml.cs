using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using WhModel = WarehouseData.Models.Warehouse;

namespace Warehouse.Views
{
    public partial class OrderWindow : Window
    {
        private ApplicationContext _context;
        private ServiceInvoices _service;
        private ServiceWhs _serviceWhs;
        private Organization _currentOrg;
        private List<OrderItem> _items = new List<OrderItem>();

        public OrderWindow(ApplicationContext context, ServiceInvoices service, ServiceWhs serviceWhs, Organization currentOrg)
        {
            InitializeComponent();
            _context = context;
            _service = service;
            _serviceWhs = serviceWhs;
            _currentOrg = currentOrg;
            LoadInitialData();
            dgItems.ItemsSource = _items;
            CbType_SelectionChanged(null, null);
        }

        private void LoadInitialData()
        {
            var warehouses = _context.whs.Where(w => w.OrgId == _currentOrg.OrgId).ToList();
            cbWarehouse.ItemsSource = warehouses;
            cbFromWarehouse.ItemsSource = warehouses;

            var orgs = _context.orgs.ToList();
            cbTargetOrg.ItemsSource = orgs;

            cbProduct.ItemsSource = null;

            if (cbWarehouse.Items.Count > 0) cbWarehouse.SelectedIndex = 0;
            if (cbFromWarehouse.Items.Count > 0) cbFromWarehouse.SelectedIndex = 0;
        }

        private void ClearItems()
        {
            _items.Clear();
            dgItems.Items.Refresh();
        }

        private void CbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClearItems();
            var selectedItem = cbType.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            string tag = selectedItem.Tag.ToString();
            if (tag == "Income")
            {
                panelSingle.Visibility = Visibility.Visible;
                panelTransfer.Visibility = Visibility.Collapsed;
                LoadAllProducts();
            }
            else if (tag == "Outcome")
            {
                panelSingle.Visibility = Visibility.Visible;
                panelTransfer.Visibility = Visibility.Collapsed;
                UpdateProductListForOutcome();
            }
            else if (tag == "Transfer")
            {
                panelSingle.Visibility = Visibility.Collapsed;
                panelTransfer.Visibility = Visibility.Visible;
                UpdateProductListForTransfer();
            }
        }

        private void CbWarehouse_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbType.SelectedItem is ComboBoxItem typeItem && typeItem.Tag.ToString() == "Outcome")
            {
                ClearItems();
                UpdateProductListForOutcome();
            }
        }

        private void CbFromWarehouse_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbType.SelectedItem is ComboBoxItem typeItem && typeItem.Tag.ToString() == "Transfer")
            {
                ClearItems();
                UpdateProductListForTransfer();
            }
        }

        private void LoadAllProducts()
        {
            cbProduct.ItemsSource = _context.products.ToList();
        }

        private void UpdateProductListForOutcome()
        {
            if (cbWarehouse.SelectedItem is WhModel wh)
            {
                cbProduct.ItemsSource = _serviceWhs.GetProductsOnWarehouse(wh.WhId);
            }
            else
            {
                cbProduct.ItemsSource = null;
            }
        }

        private void UpdateProductListForTransfer()
        {
            if (cbFromWarehouse.SelectedItem is WhModel wh)
            {
                cbProduct.ItemsSource = _serviceWhs.GetProductsOnWarehouse(wh.WhId);
            }
            else
            {
                cbProduct.ItemsSource = null;
            }
        }

        private void CbTargetOrg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (panelTransfer.Visibility == Visibility.Visible)
                UpdateTargetWarehouses();
        }

        private void UpdateTargetWarehouses()
        {
            if (cbTargetOrg.SelectedItem is Organization targetOrg)
            {
                var sourceWarehouse = cbFromWarehouse.SelectedItem as WhModel;
                var allTargetWarehouses = _context.whs.Where(w => w.OrgId == targetOrg.OrgId).ToList();

                if (targetOrg.OrgId == _currentOrg.OrgId && sourceWarehouse != null)
                {
                    allTargetWarehouses = allTargetWarehouses.Where(w => w.WhId != sourceWarehouse.WhId).ToList();
                }
                cbToWarehouse.ItemsSource = allTargetWarehouses;
                if (cbToWarehouse.Items.Count > 0)
                    cbToWarehouse.SelectedIndex = 0;
                else
                    cbToWarehouse.ItemsSource = null;
            }
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (cbProduct.SelectedItem is Product prod && int.TryParse(tbQuantity.Text, out int qty) && qty > 0)
            {
                string typeTag = ((ComboBoxItem)cbType.SelectedItem).Tag.ToString();
                bool exists = false;

                if (typeTag == "Outcome")
                {
                    var wh = cbWarehouse.SelectedItem as WhModel;
                    if (wh != null)
                        exists = _serviceWhs.IsProductOnWarehouse(wh.WhId, prod.Article);
                }
                else if (typeTag == "Transfer")
                {
                    var wh = cbFromWarehouse.SelectedItem as WhModel;
                    if (wh != null)
                        exists = _serviceWhs.IsProductOnWarehouse(wh.WhId, prod.Article);
                }
                else 
                {
                    exists = true;
                }

                if (!exists)
                {
                    MessageBox.Show($"Товара \"{prod.Name}\" нет на выбранном складе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _items.Add(new OrderItem { Article = prod.Article, Name = prod.Name, Quantity = qty });
                dgItems.Items.Refresh();
                tbQuantity.Text = "1";
                cbProduct.SelectedIndex = -1;
            }
            else
                MessageBox.Show("Выберите товар и укажите корректное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is OrderItem item)
            {
                _items.Remove(item);
                dgItems.Items.Refresh();
            }
        }

        private bool Validate()
        {
            if (cbType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип операции.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (_items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var typeTag = ((ComboBoxItem)cbType.SelectedItem).Tag.ToString();

            if (typeTag == "Income")
            {
                if (cbWarehouse.SelectedItem == null)
                {
                    MessageBox.Show("Выберите склад получатель.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }
            else if (typeTag == "Outcome")
            {
                if (cbWarehouse.SelectedItem == null)
                {
                    MessageBox.Show("Выберите склад источник.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }
            else if (typeTag == "Transfer")
            {
                if (cbFromWarehouse.SelectedItem == null)
                {
                    MessageBox.Show("Выберите склад-источник.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (cbTargetOrg.SelectedItem == null)
                {
                    MessageBox.Show("Выберите организацию-получателя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (cbToWarehouse.SelectedItem == null)
                {
                    MessageBox.Show("Выберите склад-получатель.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                var targetOrg = cbTargetOrg.SelectedItem as Organization;
                var sourceWh = cbFromWarehouse.SelectedItem as WhModel;
                var targetWh = cbToWarehouse.SelectedItem as WhModel;
                if (targetOrg.OrgId == _currentOrg.OrgId && targetWh.WhId == sourceWh.WhId)
                {
                    MessageBox.Show("Нельзя перемещать товары на тот же самый склад.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }
            return false;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            var typeTag = ((ComboBoxItem)cbType.SelectedItem).Tag.ToString();
            Invoice invoice = new Invoice
            {
                Date = DateTime.Now,
                Type = typeTag,
                OrgId = _currentOrg.OrgId,
                Items = new List<InvoiceItem>()
            };

            if (typeTag == "Income")
            {
                invoice.WarehouseId = (System.Numerics.BigInteger)cbWarehouse.SelectedValue;
            }
            else if (typeTag == "Outcome")
            {
                invoice.WarehouseId = (System.Numerics.BigInteger)cbWarehouse.SelectedValue;
            }
            else if (typeTag == "Transfer")
            {
                invoice.WarehouseId = (System.Numerics.BigInteger)cbFromWarehouse.SelectedValue;
                invoice.TargetOrgId = (System.Numerics.BigInteger)cbTargetOrg.SelectedValue;
                invoice.TargetWarehouseId = (System.Numerics.BigInteger)cbToWarehouse.SelectedValue;
            }

            foreach (var item in _items)
            {
                invoice.Items.Add(new InvoiceItem { ProductArticle = item.Article, Quantity = item.Quantity });
            }

            try
            {
                if (_service.CreateInvoice(invoice))
                {
                    MessageBox.Show("Накладная успешно создана.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Ошибка при создании накладной. Проверьте остатки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private class OrderItem
        {
            public string Article { get; set; }
            public string Name { get; set; }
            public int Quantity { get; set; }
        }
    }
}