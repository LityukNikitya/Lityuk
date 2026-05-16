using System.Windows.Input;
using Warehouse.Controls;
using Warehouse.Views;

namespace Warehouse
{
    internal class WindowCommands
    {
        static WindowCommands()
        {
            OrgCancel = new RoutedCommand("OrgCancel", typeof(OrgsView));
            OrgOk = new RoutedCommand("OrgOk", typeof(OrgsView));
            OrgAdd = new RoutedCommand("OrgAdd", typeof(OrgsView));
            OrgEdit = new RoutedCommand("OrgEdit", typeof(OrgsView));
            OrgDelete = new RoutedCommand("OrgDelete", typeof(OrgsView));

            WhAdd = new RoutedCommand("WhAdd", typeof(UserControlWarehouses));
            WhEdit = new RoutedCommand("WhEdit", typeof(UserControlWarehouses));
            WhDelete = new RoutedCommand("WhDelete", typeof(UserControlWarehouses));
            WhList = new RoutedCommand("WhList", typeof(MainWindow));

            Exit = new RoutedCommand("Exit", typeof(MainWindow));
            GetProducts = new RoutedCommand("GetProducts", typeof(MainWindow));
            AddProduct = new RoutedCommand("AddProduct", typeof(MainWindow));
            EditProduct = new RoutedCommand("EditProduct", typeof(MainWindow));
            RemoveProduct = new RoutedCommand("RemoveProduct", typeof(MainWindow));
            GetOrders = new RoutedCommand("GetOrders", typeof(MainWindow));
            AddOrder = new RoutedCommand("AddOrder", typeof(MainWindow));

            ShowCategories = new RoutedCommand("ShowCategories", typeof(MainWindow));
            ShowSuppliers = new RoutedCommand("ShowSuppliers", typeof(MainWindow));
            ShowManufacturers = new RoutedCommand("ShowManufacturers", typeof(MainWindow));

            Open = new RoutedCommand("Open", typeof(MainWindow));
            Save = new RoutedCommand("Save", typeof(MainWindow));
        }

        public static RoutedCommand Exit { get; set; }
        public static RoutedCommand GetProducts { get; set; }
        public static RoutedCommand AddProduct { get; set; }
        public static RoutedCommand EditProduct { get; set; }
        public static RoutedCommand RemoveProduct { get; set; }
        public static RoutedCommand GetOrders { get; set; }
        public static RoutedCommand AddOrder { get; set; }
        public static RoutedCommand Open { get; set; }
        public static RoutedCommand Save { get; set; }

        public static RoutedCommand OrgCancel { get; set; }
        public static RoutedCommand OrgOk { get; set; }
        public static RoutedCommand OrgAdd { get; set; }
        public static RoutedCommand OrgEdit { get; set; }
        public static RoutedCommand OrgDelete { get; set; }

        public static RoutedCommand WhAdd { get; set; }
        public static RoutedCommand WhEdit { get; set; }
        public static RoutedCommand WhDelete { get; set; }
        public static RoutedCommand WhList { get; set; }

        public static RoutedCommand ShowCategories { get; set; }
        public static RoutedCommand ShowSuppliers { get; set; }
        public static RoutedCommand ShowManufacturers { get; set; }
    }
}