using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using System.Linq;
using System.Collections.Generic;

namespace WarehouseData.Tests.Services
{
    [TestClass]
    public class ServiceInvoicesTests
    {
        private ApplicationContext _context;
        private ServiceInvoices _service;
        private Organization _org;
        private Warehouse _warehouse;

        [TestInitialize]
        public void Setup()
        {
            _context = new ApplicationContext();
            _service = new ServiceInvoices(_context);
            _org = _context.orgs.First(o => o.OrgName == "Рога и копыта, ООО");
            _warehouse = _org.warehouses.First(w => w.WhName == "Склад Рогов и Копыт №1");
        }

        [TestMethod]
        public void CreateInvoice_ValidIncomeInvoice_ShouldReturnTrueAndUpdateStock()
        {
            int initialStock = _warehouse.products.First(p => p.Article == "A001").StockQuantity;
            var invoice = new Invoice
            {
                Type = "Income",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = 5 } }
            };

            bool result = _service.CreateInvoice(invoice);

            Assert.IsTrue(result);
            Assert.AreEqual(initialStock + 5, _warehouse.products.First(p => p.Article == "A001").StockQuantity);
            Assert.AreEqual(1, _context.invoices.Count);
            Assert.AreEqual(1, _context.invoiceItems.Count);
        }

        [TestMethod]
        public void CreateInvoice_ValidOutcomeInvoice_ShouldReturnTrueAndUpdateStock()
        {
            int initialStock = _warehouse.products.First(p => p.Article == "A002").StockQuantity;
            var invoice = new Invoice
            {
                Type = "Outcome",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A002", Quantity = 3 } }
            };

            bool result = _service.CreateInvoice(invoice);

            Assert.IsTrue(result);
            Assert.AreEqual(initialStock - 3, _warehouse.products.First(p => p.Article == "A002").StockQuantity);
        }

        [TestMethod]
        public void CreateInvoice_ValidTransferInvoice_ShouldUpdateBothWarehouses()
        {
            var fromWh = _org.warehouses.First();
            var toWh = _org.warehouses.Last(w => w.WhId != fromWh.WhId);

            int initialFromStock = fromWh.products.First(p => p.Article == "A001").StockQuantity;
            int initialToStock = toWh.products.FirstOrDefault(p => p.Article == "A001")?.StockQuantity ?? 0;

            var invoice = new Invoice
            {
                Type = "Transfer",
                OrgId = _org.OrgId,
                WarehouseId = fromWh.WhId,
                TargetOrgId = _org.OrgId,
                TargetWarehouseId = toWh.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = 3 } }
            };

            bool result = _service.CreateInvoice(invoice);

            Assert.IsTrue(result);
            var updatedFrom = fromWh.products.First(p => p.Article == "A001");
            var updatedTo = toWh.products.First(p => p.Article == "A001");
            Assert.AreEqual(initialFromStock - 3, updatedFrom.StockQuantity);
            Assert.AreEqual(initialToStock + 3, updatedTo.StockQuantity);
        }

        [TestMethod]
        public void CreateInvoice_OutcomeInsufficientStock_ShouldReturnFalse()
        {
            var invoice = new Invoice
            {
                Type = "Outcome",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = 100 } }
            };

            bool result = _service.CreateInvoice(invoice);

            Assert.IsFalse(result);
            Assert.AreEqual(0, _context.invoices.Count);
        }

        [TestMethod]
        public void CreateInvoice_TransferMoreThanStock_ShouldReturnFalse()
        {
            var fromWh = _org.warehouses.First();
            var toWh = _org.warehouses.Last(w => w.WhId != fromWh.WhId);
            int currentStock = fromWh.products.First(p => p.Article == "A001").StockQuantity;

            var invoice = new Invoice
            {
                Type = "Transfer",
                OrgId = _org.OrgId,
                WarehouseId = fromWh.WhId,
                TargetOrgId = _org.OrgId,
                TargetWarehouseId = toWh.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = currentStock + 1 } }
            };

            bool result = _service.CreateInvoice(invoice);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CreateInvoice_TransferToSameWarehouse_ShouldReturnFalse()
        {
            var wh = _org.warehouses.First();
            var invoice = new Invoice
            {
                Type = "Transfer",
                OrgId = _org.OrgId,
                WarehouseId = wh.WhId,
                TargetOrgId = _org.OrgId,
                TargetWarehouseId = wh.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = 1 } }
            };

            bool result = _service.CreateInvoice(invoice);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CreateInvoice_NullInvoice_ShouldReturnFalse()
        {
            bool result = _service.CreateInvoice(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CreateInvoice_InvalidProduct_ShouldReturnFalse()
        {
            var invoice = new Invoice
            {
                Type = "Income",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "NOTEXIST", Quantity = 1 } }
            };

            bool result = _service.CreateInvoice(invoice);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetInvoicesForOrganization_ReturnsCorrectInvoices()
        {
            var invoice1 = new Invoice { Type = "Income", OrgId = _org.OrgId, WarehouseId = _warehouse.WhId };
            var invoice2 = new Invoice { Type = "Outcome", OrgId = _org.OrgId, WarehouseId = _warehouse.WhId };
            _service.CreateInvoice(invoice1);
            _service.CreateInvoice(invoice2);

            var invoices = _service.GetInvoicesForOrganization(_org.OrgId);

            Assert.AreEqual(2, invoices.Count);
        }

        [TestMethod]
        public void GetInvoicesForOrganization_Empty_ReturnsEmptyList()
        {
            var invoices = _service.GetInvoicesForOrganization(9999);
            Assert.AreEqual(0, invoices.Count);
        }

        [TestMethod]
        public void UpdateStockAfterInvoice_DirectCall_ShouldUpdateStock()
        {
            int initialStock = _warehouse.products.First(p => p.Article == "A001").StockQuantity;
            var invoice = new Invoice
            {
                Type = "Income",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "A001", Quantity = 5 } }
            };
            invoice.Id = ++Invoice.InvoiceCounter;
            _context.invoices.Add(invoice);
            foreach (var item in invoice.Items)
            {
                item.InvoiceId = invoice.Id;
                _context.invoiceItems.Add(item);
            }

            bool result = _service.UpdateStockAfterInvoice(invoice);

            Assert.IsTrue(result);
            Assert.AreEqual(initialStock + 5, _warehouse.products.First(p => p.Article == "A001").StockQuantity);
        }

        [TestMethod]
        public void UpdateStockAfterInvoice_AddsNewProductToWarehouse()
        {
            var newProduct = new Product
            {
                Article = "NEW001",
                Name = "Новый товар",
                Unit = "шт",
                Price = 500,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0,
                StockQuantity = 0
            };
            _context.products.Add(newProduct);

            var invoice = new Invoice
            {
                Type = "Income",
                OrgId = _org.OrgId,
                WarehouseId = _warehouse.WhId,
                Items = new List<InvoiceItem> { new InvoiceItem { ProductArticle = "NEW001", Quantity = 10 } }
            };
            invoice.Id = ++Invoice.InvoiceCounter;
            _context.invoices.Add(invoice);
            foreach (var item in invoice.Items)
            {
                item.InvoiceId = invoice.Id;
                _context.invoiceItems.Add(item);
            }

            bool result = _service.UpdateStockAfterInvoice(invoice);

            Assert.IsTrue(result);
            var added = _warehouse.products.FirstOrDefault(p => p.Article == "NEW001");
            Assert.IsNotNull(added);
            Assert.AreEqual(10, added.StockQuantity);
        }
    }
}