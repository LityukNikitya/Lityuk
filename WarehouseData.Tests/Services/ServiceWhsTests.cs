using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using System.Linq;

namespace WarehouseData.Tests.Services
{
    [TestClass]
    public class ServiceWhsTests
    {
        private ApplicationContext _context;
        private Organization _org;
        private ServiceWhs _service;

        [TestInitialize]
        public void Setup()
        {
            _context = new ApplicationContext();
            _org = _context.orgs.First(o => o.OrgName == "Рога и копыта, ООО");
            _service = new ServiceWhs(_context, _org);
        }

        [TestMethod]
        public void Add_ValidWarehouse_ShouldReturnTrue()
        {
            int initialCount = _org.warehouses.Count;
            var wh = new Warehouse("Новый склад", "Новый адрес", _org.OrgId);

            bool result = _service.Add(wh);

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount + 1, _org.warehouses.Count);
        }

        [TestMethod]
        public void Add_NullWarehouse_ShouldReturnFalse()
        {
            bool result = _service.Add(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Add_EmptyName_ShouldReturnFalse()
        {
            var wh = new Warehouse("", "Адрес", _org.OrgId);
            int initialCount = _org.warehouses.Count;

            bool result = _service.Add(wh);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _org.warehouses.Count);
        }

        [TestMethod]
        public void Add_DuplicateWarehouse_ShouldReturnFalse()
        {
            var existingWh = _org.warehouses.First();
            var duplicate = new Warehouse(existingWh.WhName, existingWh.WhAddress, _org.OrgId);
            int initialCount = _org.warehouses.Count;

            bool result = _service.Add(duplicate);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _org.warehouses.Count);
        }

        [TestMethod]
        public void Update_ValidWarehouse_ShouldReturnTrue()
        {
            var wh = _org.warehouses.First();
            string newName = "Обновлённый склад";
            string newAddress = "Новый адрес";
            wh.WhName = newName;
            wh.WhAddress = newAddress;

            bool result = _service.Update(wh);

            Assert.IsTrue(result);
            Assert.AreEqual(newName, _org.warehouses.First().WhName);
            Assert.AreEqual(newAddress, _org.warehouses.First().WhAddress);
        }

        [TestMethod]
        public void Update_NullWarehouse_ShouldReturnFalse()
        {
            bool result = _service.Update(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Update_EmptyName_ShouldReturnFalse()
        {
            var wh = _org.warehouses.First();
            wh.WhName = "";
            int initialCount = _org.warehouses.Count;

            bool result = _service.Update(wh);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _org.warehouses.Count);
        }

        [TestMethod]
        public void Delete_ExistingWarehouse_ShouldReturnTrue()
        {
            var tempWh = new Warehouse("Временный склад", "Адрес", _org.OrgId);
            _service.Add(tempWh);
            int initialCount = _org.warehouses.Count;

            bool result = _service.Delete(tempWh);

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount - 1, _org.warehouses.Count);
        }

        [TestMethod]
        public void Delete_WarehouseWithProducts_ShouldReturnFalse()
        {
            var wh = _org.warehouses.First(w => w.products.Count > 0);
            int initialCount = _org.warehouses.Count;

            bool result = _service.Delete(wh);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _org.warehouses.Count);
        }

        [TestMethod]
        public void Delete_NullWarehouse_ShouldReturnFalse()
        {
            bool result = _service.Delete(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Delete_NonExistingWarehouse_ShouldReturnFalse()
        {
            var fakeWh = new Warehouse("Несуществующий", "Адрес", _org.OrgId);
            bool result = _service.Delete(fakeWh);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetProductsOnWarehouse_ReturnsProducts()
        {
            var wh = _org.warehouses.First();
            var products = _service.GetProductsOnWarehouse(wh.WhId);
            Assert.IsNotNull(products);
            Assert.AreEqual(wh.products.Count, products.Count);
        }

        [TestMethod]
        public void GetProductsOnWarehouse_InvalidWarehouse_ReturnsEmptyList()
        {
            var products = _service.GetProductsOnWarehouse(9999);
            Assert.IsNotNull(products);
            Assert.AreEqual(0, products.Count);
        }

        [TestMethod]
        public void IsProductOnWarehouse_ExistingProduct_ReturnsTrue()
        {
            var wh = _org.warehouses.First();
            var product = wh.products.First();
            bool result = _service.IsProductOnWarehouse(wh.WhId, product.Article);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsProductOnWarehouse_NonExistingProduct_ReturnsFalse()
        {
            var wh = _org.warehouses.First();
            bool result = _service.IsProductOnWarehouse(wh.WhId, "NOTEXIST");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsProductOnWarehouse_InvalidWarehouse_ReturnsFalse()
        {
            bool result = _service.IsProductOnWarehouse(9999, "A001");
            Assert.IsFalse(result);
        }
    }
}