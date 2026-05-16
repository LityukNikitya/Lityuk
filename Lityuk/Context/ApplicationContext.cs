using System.Collections.ObjectModel;
using System.Linq;
using WarehouseData.Models;

namespace WarehouseData.Context
{
    public class ApplicationContext
    {
        public ObservableCollection<Organization> orgs;
        public ObservableCollection<Warehouse> whs;
        public ObservableCollection<Category> categories;
        public ObservableCollection<Manufacturer> manufacturers;
        public ObservableCollection<Supplier> suppliers;
        public ObservableCollection<Product> products;
        public ObservableCollection<Invoice> invoices;
        public ObservableCollection<InvoiceItem> invoiceItems;

        public ApplicationContext()
        {
            orgs = new ObservableCollection<Organization>();
            whs = new ObservableCollection<Warehouse>();
            categories = new ObservableCollection<Category>();
            manufacturers = new ObservableCollection<Manufacturer>();
            suppliers = new ObservableCollection<Supplier>();
            products = new ObservableCollection<Product>();
            invoices = new ObservableCollection<Invoice>();
            invoiceItems = new ObservableCollection<InvoiceItem>();

            OrgsFill();
            FillTestData();
        }

        public void OrgsFill()
        {
            Organization org1 = new Organization("Рога и копыта, ООО");
            Organization org2 = new Organization("Пупкин и сыновья, ООО");

            orgs.Add(org1);
            orgs.Add(org2);

            Warehouse wh1 = new Warehouse("Склад Рогов и Копыт №1", "Там, за лесом.", org1.OrgId);
            Warehouse wh2 = new Warehouse("Склад Рогов и Копыт №2", "Там, за лесом.", org1.OrgId);
            Warehouse wh3 = new Warehouse("Склад Пупкина №1", "Там, за горой.", org2.OrgId);
            Warehouse wh4 = new Warehouse("Склад Пупкина №2", "Там, за горой.", org2.OrgId);

            org1.warehouses.Add(wh1);
            org1.warehouses.Add(wh2);
            org2.warehouses.Add(wh3);
            org2.warehouses.Add(wh4);

            whs.Add(wh1);
            whs.Add(wh2);
            whs.Add(wh3);
            whs.Add(wh4);
        }

        private void FillTestData()
        {
            categories.Add(new Category { Id = 1, Name = "Электроника" });
            categories.Add(new Category { Id = 2, Name = "Мебель" });

            manufacturers.Add(new Manufacturer { Id = 1, Name = "Samsung" });
            manufacturers.Add(new Manufacturer { Id = 2, Name = "IKEA" });

            suppliers.Add(new Supplier { Id = 1, Name = "ООО Поставка-Сервис" });
            suppliers.Add(new Supplier { Id = 2, Name = "ТД Мебель" });

            var wh1 = whs.FirstOrDefault(w => w.WhName == "Склад Рогов и Копыт №1");
            if (wh1 != null)
            {
                var prod1 = new Product
                {
                    Article = "A001",
                    Name = "Монитор Samsung",
                    Unit = "шт",
                    Price = 12000m,
                    CategoryId = 1,
                    ManufacturerId = 1,
                    SupplierId = 1,
                    DiscountPercent = 5,
                    StockQuantity = 10,
                    Description = "27 дюймов",
                    PhotoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ResFoto", "Mon.png")
                };
                var prod2 = new Product
                {
                    Article = "A002",
                    Name = "Стул офисный",
                    Unit = "шт",
                    Price = 3500m,
                    CategoryId = 2,
                    ManufacturerId = 2,
                    SupplierId = 2,
                    DiscountPercent = 0,
                    StockQuantity = 25,
                    Description = "Компьютерное кресло",
                    PhotoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ResFoto", "Styl.png")
                };
                products.Add(prod1);
                products.Add(prod2);
                wh1.products.Add(prod1);
                wh1.products.Add(prod2);
            }
        }
    }
}