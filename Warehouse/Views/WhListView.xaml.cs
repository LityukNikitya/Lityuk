using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class WhListView : Window
    {
        public WhListView(Organization org)
        {
            InitializeComponent();
            LoadWarehouses(org);
        }

        private void LoadWarehouses(Organization org)
        {
            var list = new List<WarehouseInfo>();
            foreach (var wh in org.warehouses)
            {
                int totalItems = wh.products.Sum(p => p.StockQuantity);
                decimal totalValue = wh.products.Sum(p => p.Price * p.StockQuantity * (1 - p.DiscountPercent / 100));
                list.Add(new WarehouseInfo
                {
                    Id = wh.WhId,
                    Name = wh.WhName,
                    TotalItems = totalItems,
                    TotalValue = totalValue
                });
            }
            dgWhList.ItemsSource = list;
        }

        private class WarehouseInfo
        {
            public System.Numerics.BigInteger Id { get; set; }
            public string Name { get; set; }
            public int TotalItems { get; set; }
            public decimal TotalValue { get; set; }
        }
    }
}