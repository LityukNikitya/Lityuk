using System.Windows;
using Warehouse.Views;
using WarehouseData.Context;
using WarehouseData.Services;

namespace Warehouse
{
    public partial class App : Application
    {
        private ApplicationContext _context;
        public ServiceOrgs svcOrgs { get; set; }
        public ServiceProducts svcProducts { get; set; }
        public ServiceInvoices svcInvoices { get; set; }

        public App()
        {
            _context = new ApplicationContext();
            svcOrgs = new ServiceOrgs(_context);
            svcProducts = new ServiceProducts(_context);
            svcInvoices = new ServiceInvoices(_context);

            OrgsView orgsView = new OrgsView(svcOrgs, svcProducts, svcInvoices);
            orgsView.Show();
        }
    }

}