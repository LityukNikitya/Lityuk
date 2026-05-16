using System;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public interface IServiceProducts
    {
        bool AddProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(string article);
        Product GetProductByArticle(string article);
        bool CanDeleteProduct(string article);
    }

    public class ServiceProducts : IServiceProducts
    {
        private ApplicationContext _context;

        public ServiceProducts(ApplicationContext context)
        {
            _context = context;
        }

        public bool AddProduct(Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.Article))
                return false;
            if (_context.products.Any(p => p.Article == product.Article))
                return false;
            _context.products.Add(product);
            return true;
        }

        public bool UpdateProduct(Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.Article))
                return false;
            var existing = _context.products.FirstOrDefault(p => p.Article == product.Article);
            if (existing == null)
                return false;

            existing.Name = product.Name;
            existing.Unit = product.Unit;
            existing.Price = product.Price;
            existing.CategoryId = product.CategoryId;
            existing.ManufacturerId = product.ManufacturerId;
            existing.SupplierId = product.SupplierId;
            existing.DiscountPercent = product.DiscountPercent;
            existing.Description = product.Description;
            existing.PhotoPath = product.PhotoPath;

            foreach (var wh in _context.whs)
            {
                var copy = wh.products.FirstOrDefault(p => p.Article == product.Article);
                if (copy != null)
                {
                    copy.Name = product.Name;
                    copy.Unit = product.Unit;
                    copy.Price = product.Price;
                    copy.CategoryId = product.CategoryId;
                    copy.ManufacturerId = product.ManufacturerId;
                    copy.SupplierId = product.SupplierId;
                    copy.DiscountPercent = product.DiscountPercent;
                    copy.Description = product.Description;
                    copy.PhotoPath = product.PhotoPath;
                }
            }
            return true;
        }

        public bool DeleteProduct(string article)
        {
            if (!CanDeleteProduct(article))
                return false;
            var product = _context.products.FirstOrDefault(p => p.Article == article);
            if (product == null)
                return false;

            foreach (var wh in _context.whs)
            {
                var toRemove = wh.products.FirstOrDefault(p => p.Article == article);
                if (toRemove != null)
                    wh.products.Remove(toRemove);
            }
            _context.products.Remove(product);
            return true;
        }

        public Product GetProductByArticle(string article)
        {
            return _context.products.FirstOrDefault(p => p.Article == article);
        }

        public bool CanDeleteProduct(string article)
        {
            var product = GetProductByArticle(article);
            if (product == null) return false;
            int totalStock = _context.whs.Sum(wh => wh.products.Where(p => p.Article == article).Sum(p => p.StockQuantity));
            return totalStock == 0;
        }
    }
}