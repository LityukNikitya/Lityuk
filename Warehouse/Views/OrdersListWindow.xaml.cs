using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WarehouseData.Context;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class OrdersListWindow : Window
    {
        public OrdersListWindow(ApplicationContext context, Organization org)
        {
            InitializeComponent();
            LoadInvoices(context, org);
        }

        private void LoadInvoices(ApplicationContext context, Organization org)
        {
            var invoices = context.invoices
                .Where(i => i.OrgId == org.OrgId || i.TargetOrgId == org.OrgId)
                .OrderByDescending(i => i.Date).ToList();

            var list = new List<InvoiceInfo>();
            foreach (var inv in invoices)
            {
                string warehouseName = "";
                string typeDisplay = "";
                if (inv.Type == "Income")
                {
                    var wh = context.whs.FirstOrDefault(w => w.WhId == inv.WarehouseId);
                    warehouseName = wh?.WhName ?? "Неизвестно";
                    typeDisplay = "Приход";
                }
                else if (inv.Type == "Outcome")
                {
                    var wh = context.whs.FirstOrDefault(w => w.WhId == inv.WarehouseId);
                    warehouseName = wh?.WhName ?? "Неизвестно";
                    typeDisplay = "Расход";
                }
                else if (inv.Type == "Transfer")
                {
                    var fromWh = context.whs.FirstOrDefault(w => w.WhId == inv.WarehouseId);
                    var toWh = context.whs.FirstOrDefault(w => w.WhId == inv.TargetWarehouseId);
                    warehouseName = $"{fromWh?.WhName ?? "?"} → {toWh?.WhName ?? "?"}";
                    typeDisplay = "Перемещение";
                }


                string itemsSummary = string.Join(", ", inv.Items.Take(3).Select(it => $"{it.ProductArticle} x{it.Quantity}"));
                if (inv.Items.Count > 3) itemsSummary += "...";

 
                var itemsWithProduct = new List<InvoiceItemDisplay>();
                foreach (var item in inv.Items)
                {
                    var product = context.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    itemsWithProduct.Add(new InvoiceItemDisplay
                    {
                        ProductArticle = item.ProductArticle,
                        Quantity = item.Quantity,
                        ProductName = product?.Name ?? "Неизвестно"
                    });
                }

                list.Add(new InvoiceInfo
                {
                    Id = inv.Id,
                    Date = inv.Date,
                    Type = typeDisplay,
                    WarehouseName = warehouseName,
                    ItemsSummary = itemsSummary,
                    Items = itemsWithProduct
                });
            }
            dgInvoices.ItemsSource = list;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private class InvoiceInfo
        {
            public System.Numerics.BigInteger Id { get; set; }
            public DateTime Date { get; set; }
            public string Type { get; set; }
            public string WarehouseName { get; set; }
            public string ItemsSummary { get; set; }
            public List<InvoiceItemDisplay> Items { get; set; }
        }

        private class InvoiceItemDisplay
        {
            public string ProductArticle { get; set; }
            public int Quantity { get; set; }
            public string ProductName { get; set; }
        }
    }
}