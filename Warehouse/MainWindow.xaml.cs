using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Warehouse.Controls;
using Warehouse.Views;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;

namespace Warehouse
{
    public partial class MainWindow : Window
    {
        private ApplicationContext _context;
        private Organization? _org;

        public ServiceWhs serviceWhs { get; private set; }
        public ServiceProducts serviceProducts { get; private set; }
        public ServiceInvoices serviceInvoices { get; private set; }

        public MainWindow(ApplicationContext applicationContext, Organization org,
                          ServiceProducts serviceProducts, ServiceInvoices serviceInvoices)
        {
            InitializeComponent();

            this._context = applicationContext;
            this._org = org;
            this.serviceProducts = serviceProducts;
            this.serviceInvoices = serviceInvoices;

            if (_org != null && !string.IsNullOrEmpty(_org.OrgName))
            {
                tbStatus.Text = _org.OrgName;
                this.Title = _org.OrgName;
            }

            serviceWhs = new ServiceWhs(applicationContext, org);
            this.MainFrame.Navigate(new UserControlWarehouses(serviceWhs));
        }

        private void Exit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }

        private void GetProducts_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ProductsListWindow win = new ProductsListWindow(_context, _org);
            win.Owner = this;
            win.ShowDialog();
        }

        private void GetOrders_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OrdersListWindow win = new OrdersListWindow(_context, _org);
            win.Owner = this;
            win.ShowDialog();
        }

        private void AddProduct_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ProductWindow win = new ProductWindow(1, serviceProducts, _context);
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                RefreshProductsInCurrentWarehouse();
            }
        }

        private void EditProduct_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ProductsListWindow listWin = new ProductsListWindow(_context, _org, true);
            listWin.Owner = this;
            if (listWin.ShowDialog() == true && listWin.SelectedProduct != null)
            {
                ProductWindow win = new ProductWindow(2, serviceProducts, _context, listWin.SelectedProduct);
                win.Owner = this;
                if (win.ShowDialog() == true)
                    RefreshProductsInCurrentWarehouse();
            }
        }

        private void RemoveProduct_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ProductsListWindow listWin = new ProductsListWindow(_context, _org, true);
            listWin.Owner = this;
            if (listWin.ShowDialog() == true && listWin.SelectedProduct != null)
            {
                if (serviceProducts.CanDeleteProduct(listWin.SelectedProduct.Article))
                {
                    if (MessageBox.Show($"Удалить товар \"{listWin.SelectedProduct.Name}\"?", "Подтверждение",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        serviceProducts.DeleteProduct(listWin.SelectedProduct.Article);
                        RefreshProductsInCurrentWarehouse();
                    }
                }
                else
                {
                    MessageBox.Show("Нельзя удалить товар, так как он имеет остатки на складах.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void AddOrder_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OrderWindow win = new OrderWindow(_context, serviceInvoices, serviceWhs, _org);
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                RefreshProductsInCurrentWarehouse();
            }
        }

        private void WhList_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            WhListView win = new WhListView(serviceWhs.Org);
            win.Owner = this;
            win.ShowDialog();
        }

        private void ShowCategories_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var items = _context.categories.Select(c => c.Name).ToList();
            ReferenceView win = new ReferenceView("Категории товаров", items);
            win.Owner = this;
            win.ShowDialog();
        }

        private void ShowSuppliers_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var items = _context.suppliers.Select(s => s.Name).ToList();
            ReferenceView win = new ReferenceView("Поставщики", items);
            win.Owner = this;
            win.ShowDialog();
        }

        private void ShowManufacturers_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var items = _context.manufacturers.Select(m => m.Name).ToList();
            ReferenceView win = new ReferenceView("Производители", items);
            win.Owner = this;
            win.ShowDialog();
        }

        private void RefreshProductsInCurrentWarehouse()
        {
            if (MainFrame.Content is UserControlWarehouses uc)
            {
                uc.RefreshProducts();
            }
        }
    }
}