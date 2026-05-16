using System;
using System.Linq;
using System.Numerics;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public interface IServiceWhs
    {
        bool Add(Warehouse warehouse);
        bool Update(Warehouse warehouse);
        bool Delete(Warehouse warehouse);
    }

    public class ServiceWhs : IServiceWhs
    {
        public ApplicationContext Context { get; private set; }
        public Organization Org { get; private set; }

        public ServiceWhs(ApplicationContext context, Organization org)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (org == null)
                throw new ArgumentNullException(nameof(org));

            Context = context;
            if (!Context.orgs.Contains(org))
                throw new InvalidOperationException("Организация не найдена в контексте");

            Org = org;
        }

        public bool Add(Warehouse warehouse)
        {
            if (warehouse == null || string.IsNullOrWhiteSpace(warehouse.WhName))
                return false;

            if (Org.warehouses.Any(w => w.WhName.Equals(warehouse.WhName, StringComparison.OrdinalIgnoreCase)))
                return false;

            Org.warehouses.Add(warehouse);
            Context.whs.Add(warehouse);
            return true;
        }

        public bool Delete(Warehouse warehouse)
        {
            if (warehouse == null) return false;
            if (!Org.warehouses.Contains(warehouse)) return false;

            int totalItems = warehouse.products.Sum(p => p.StockQuantity);
            if (totalItems > 0) return false;

            Org.warehouses.Remove(warehouse);
            Context.whs.Remove(warehouse);
            return true;
        }

        public bool Update(Warehouse warehouse)
        {
            if (warehouse == null || string.IsNullOrWhiteSpace(warehouse.WhName))
                return false;

            Warehouse target = Org.warehouses.FirstOrDefault(x => x.WhId == warehouse.WhId);
            if (target == null) return false;

            if (Org.warehouses.Any(w => w.WhId != warehouse.WhId && w.WhName.Equals(warehouse.WhName, StringComparison.OrdinalIgnoreCase)))
                return false;

            int idx = Org.warehouses.IndexOf(target);
            if (idx != -1) Org.warehouses[idx] = warehouse;

            int globalIdx = Context.whs.IndexOf(target);
            if (globalIdx != -1) Context.whs[globalIdx] = warehouse;

            return true;
        }

        public List<Product> GetProductsOnWarehouse(BigInteger warehouseId)
        {
            var warehouse = Context.whs.FirstOrDefault(w => w.WhId == warehouseId);
            if (warehouse == null) return new List<Product>();
            var articles = warehouse.products.Select(p => p.Article).ToList();
            return Context.products.Where(p => articles.Contains(p.Article)).ToList();
        }

        public bool IsProductOnWarehouse(BigInteger warehouseId, string productArticle)
        {
            var warehouse = Context.whs.FirstOrDefault(w => w.WhId == warehouseId);
            if (warehouse == null) return false;
            return warehouse.products.Any(p => p.Article == productArticle);
        }
    }
}