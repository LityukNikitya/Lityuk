using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public interface IServiceInvoices
    {
        bool CreateInvoice(Invoice invoice);
        List<Invoice> GetInvoicesForOrganization(BigInteger orgId);
        bool UpdateStockAfterInvoice(Invoice invoice);
    }

    public class ServiceInvoices : IServiceInvoices
    {
        private ApplicationContext _context;

        public ServiceInvoices(ApplicationContext context)
        {
            _context = context;
        }

        public bool CreateInvoice(Invoice invoice)
        {
            if (invoice == null) return false;

            bool possible = CheckStockBeforeInvoice(invoice);
            if (!possible) return false;

            invoice.Id = ++Invoice.InvoiceCounter;
            _context.invoices.Add(invoice);
            foreach (var item in invoice.Items)
            {
                item.InvoiceId = invoice.Id;
                _context.invoiceItems.Add(item);
            }

            bool updateResult = UpdateStockAfterInvoice(invoice);
            if (!updateResult)
            {
                foreach (var item in invoice.Items)
                    _context.invoiceItems.Remove(item);
                _context.invoices.Remove(invoice);
                return false;
            }
            return true;
        }

        private bool CheckStockBeforeInvoice(Invoice invoice)
        {
            if (invoice.Type == "Income")
            {
                
                return true;
            }
            else if (invoice.Type == "Outcome")
            {
                var warehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.WarehouseId);
                if (warehouse == null) return false;
                foreach (var item in invoice.Items)
                {
                    var product = _context.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (product == null) return false;
                    var existing = warehouse.products.FirstOrDefault(p => p.Article == product.Article);
                    if (existing == null || existing.StockQuantity < item.Quantity) return false;
                }
                return true;
            }

            else if (invoice.Type == "Transfer")
            {
                var fromWarehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.WarehouseId);
                if (fromWarehouse == null) return false;

                if (invoice.WarehouseId == invoice.TargetWarehouseId)
                    return false;

                foreach (var item in invoice.Items)
                {
                    var product = _context.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (product == null) return false;
                    var existing = fromWarehouse.products.FirstOrDefault(p => p.Article == product.Article);
                    if (existing == null || existing.StockQuantity < item.Quantity) return false;
                }

                var toWarehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.TargetWarehouseId);
                if (toWarehouse == null) return false;
                if (invoice.TargetOrgId == null) return false;
                return true;
            }
            return false;
        }

        public List<Invoice> GetInvoicesForOrganization(BigInteger orgId)
        {
            return _context.invoices.Where(i => i.OrgId == orgId || i.TargetOrgId == orgId)
                                    .OrderByDescending(i => i.Date).ToList();
        }

        public bool UpdateStockAfterInvoice(Invoice invoice)
        {
            if (invoice.Type == "Income")
            {
                var warehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.WarehouseId);
                if (warehouse == null) return false;
                foreach (var item in invoice.Items)
                {
                    var product = _context.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (product == null) return false;
                    var existing = warehouse.products.FirstOrDefault(p => p.Article == product.Article);
                    if (existing == null)
                    {
                        var newProduct = new Product
                        {
                            Article = product.Article,
                            Name = product.Name,
                            Unit = product.Unit,
                            Price = product.Price,
                            CategoryId = product.CategoryId,
                            ManufacturerId = product.ManufacturerId,
                            SupplierId = product.SupplierId,
                            DiscountPercent = product.DiscountPercent,
                            StockQuantity = item.Quantity,
                            Description = product.Description,
                            PhotoPath = product.PhotoPath
                        };
                        warehouse.products.Add(newProduct);
                    }
                    else
                    {
                        existing.StockQuantity += item.Quantity;
                    }
                }
                return true;
            }
            else if (invoice.Type == "Outcome")
            {
                var warehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.WarehouseId);
                if (warehouse == null) return false;
                foreach (var item in invoice.Items)
                {
                    var product = _context.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (product == null) return false;
                    var existing = warehouse.products.FirstOrDefault(p => p.Article == product.Article);
                    if (existing == null || existing.StockQuantity < item.Quantity) return false;
                    existing.StockQuantity -= item.Quantity;
                }
                return true;
            }
            else if (invoice.Type == "Transfer")
            {
                var fromWarehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.WarehouseId);
                var toWarehouse = _context.whs.FirstOrDefault(w => w.WhId == invoice.TargetWarehouseId);
                if (fromWarehouse == null || toWarehouse == null) return false;

                foreach (var item in invoice.Items)
                {

                    var fromProduct = fromWarehouse.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (fromProduct == null || fromProduct.StockQuantity < item.Quantity) return false;
                    fromProduct.StockQuantity -= item.Quantity;


                    var toProduct = toWarehouse.products.FirstOrDefault(p => p.Article == item.ProductArticle);
                    if (toProduct == null)
                    {
                        var globalProduct = _context.products.First(p => p.Article == item.ProductArticle);
                        var newProduct = new Product
                        {
                            Article = globalProduct.Article,
                            Name = globalProduct.Name,
                            Unit = globalProduct.Unit,
                            Price = globalProduct.Price,
                            CategoryId = globalProduct.CategoryId,
                            ManufacturerId = globalProduct.ManufacturerId,
                            SupplierId = globalProduct.SupplierId,
                            DiscountPercent = globalProduct.DiscountPercent,
                            StockQuantity = item.Quantity,
                            Description = globalProduct.Description,
                            PhotoPath = globalProduct.PhotoPath
                        };
                        toWarehouse.products.Add(newProduct);
                    }
                    else
                    {
                        toProduct.StockQuantity += item.Quantity;
                    }
                }
                return true;
            }
            return false;
        }
    }
}