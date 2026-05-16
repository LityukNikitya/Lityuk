using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WarehouseData.Context;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class ProductsListWindow : Window
    {
        private ApplicationContext _context;
        private Organization _org;
        private bool _selectionMode;
        public Product SelectedProduct { get; private set; }

        public ProductsListWindow(ApplicationContext context, Organization org, bool selectionMode = false)
        {
            InitializeComponent();
            _context = context;
            _org = org;
            _selectionMode = selectionMode;
            if (!selectionMode)
                btnSelect.Visibility = Visibility.Collapsed;
            LoadProducts();
        }

        private void LoadProducts()
        {
        
            var allGlobalProducts = _context.products.ToList();
            var list = new List<ProductInfo>();

            foreach (var product in allGlobalProducts)
            {
                
                int totalStock = _org.warehouses
                    .SelectMany(w => w.products)
                    .Where(p => p.Article == product.Article)
                    .Sum(p => p.StockQuantity);

                list.Add(new ProductInfo
                {
                    Article = product.Article,
                    Name = product.Name,
                    TotalStock = totalStock,
                    Product = product
                });
            }

            dgProducts.ItemsSource = list;
        }

        private void dgProducts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var selected = dgProducts.SelectedItem as ProductInfo;
            btnSelect.IsEnabled = (selected != null);
            if (selected != null)
                SelectedProduct = selected.Product;
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProduct != null)
                DialogResult = true;
            else
                DialogResult = false;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private class ProductInfo
        {
            public string Article { get; set; }
            public string Name { get; set; }
            public int TotalStock { get; set; }
            public Product Product { get; set; }
        }
    }
}