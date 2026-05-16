using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using System.Linq;

namespace WarehouseData.Tests.Services
{
    [TestClass]
    public class ServiceProductsTests
    {
        private ApplicationContext _context;
        private ServiceProducts _service;

        [TestInitialize]
        public void Setup()
        {
            _context = new ApplicationContext();
            _service = new ServiceProducts(_context);
        }

        [TestMethod]
        public void AddProduct_ValidProduct_ShouldReturnTrue()
        {
            int initialCount = _context.products.Count;
            var product = new Product
            {
                Article = "A003",
                Name = "Тестовый товар",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0
            };

            bool result = _service.AddProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount + 1, _context.products.Count);
        }

        [TestMethod]
        public void AddProduct_DuplicateArticle_ShouldReturnFalse()
        {
            int initialCount = _context.products.Count;
            var duplicateProduct = new Product
            {
                Article = "A001",
                Name = "Дубликат",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0
            };

            bool result = _service.AddProduct(duplicateProduct);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.products.Count);
        }

        [TestMethod]
        public void AddProduct_NullProduct_ShouldReturnFalse()
        {
            bool result = _service.AddProduct(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void AddProduct_EmptyArticle_ShouldReturnFalse()
        {
            var product = new Product
            {
                Article = "",
                Name = "Тест",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0
            };

            bool result = _service.AddProduct(product);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UpdateProduct_ExistingProduct_ShouldReturnTrue()
        {
            var product = _context.products.First(p => p.Article == "A001");
            string newName = "Обновлённый монитор";
            product.Name = newName;

            bool result = _service.UpdateProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(newName, _context.products.First(p => p.Article == "A001").Name);
        }

        [TestMethod]
        public void UpdateProduct_NonExistingProduct_ShouldReturnFalse()
        {
            var product = new Product
            {
                Article = "X999",
                Name = "Несуществующий"
            };

            bool result = _service.UpdateProduct(product);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetProductByArticle_ExistingArticle_ReturnsProduct()
        {
            var product = _service.GetProductByArticle("A001");
            Assert.IsNotNull(product);
            Assert.AreEqual("Монитор Samsung", product.Name);
        }

        [TestMethod]
        public void GetProductByArticle_NonExistingArticle_ReturnsNull()
        {
            var product = _service.GetProductByArticle("NOTEXIST");
            Assert.IsNull(product);
        }

        [TestMethod]
        public void CanDeleteProduct_ZeroStock_ReturnsTrue()
        {
            var product = new Product
            {
                Article = "Z001",
                Name = "Тест",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0,
                StockQuantity = 0
            };
            _service.AddProduct(product);

            bool result = _service.CanDeleteProduct("Z001");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CanDeleteProduct_NonZeroStock_ReturnsFalse()
        {
            bool result = _service.CanDeleteProduct("A001");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DeleteProduct_ZeroStock_ShouldReturnTrue()
        {
            var product = new Product
            {
                Article = "Z002",
                Name = "Удаляемый",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 0,
                StockQuantity = 0
            };
            _service.AddProduct(product);
            int initialCount = _context.products.Count;

            bool result = _service.DeleteProduct("Z002");

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount - 1, _context.products.Count);
        }

        [TestMethod]
        public void DeleteProduct_NonZeroStock_ShouldReturnFalse()
        {
            int initialCount = _context.products.Count;
            bool result = _service.DeleteProduct("A001");
            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.products.Count);
        }
    }
}