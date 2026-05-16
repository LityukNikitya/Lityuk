using System;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public interface IServiceOrgs
    {
        ApplicationContext GetContext();
        bool AddOrg(Organization org);
        bool EditOrg(Organization org);
        bool DelOrg(Organization org);
    }

    public class ServiceOrgs : IServiceOrgs
    {
        private ApplicationContext _context { get; set; }

        public ServiceOrgs(ApplicationContext context)
        {
            this._context = context;
        }

        public bool AddOrg(Organization org)
        {
            if (org == null || string.IsNullOrWhiteSpace(org.OrgName))
                return false;

            if (_context.orgs.Any(o => o.OrgName.Equals(org.OrgName, StringComparison.OrdinalIgnoreCase)))
                return false;

            if (!_context.orgs.Contains(org))
            {
                _context.orgs.Add(org);
                return true;
            }
            return false;
        }

        public bool EditOrg(Organization org)
        {
            if (org == null || string.IsNullOrWhiteSpace(org.OrgName))
                return false;

            var target = _context.orgs.FirstOrDefault(o => o.OrgId == org.OrgId);
            if (target == null) return false;


            if (_context.orgs.Any(o => o.OrgId != org.OrgId && o.OrgName.Equals(org.OrgName, StringComparison.OrdinalIgnoreCase)))
                return false;

            int idx = _context.orgs.IndexOf(target);
            if (idx != -1) _context.orgs[idx] = org;
            return true;
        }

        public bool DelOrg(Organization org)
        {
            if (org == null || string.IsNullOrWhiteSpace(org.OrgName))
                return false;

            if (!_context.orgs.Contains(org))
                return false;

            bool hasNonEmptyStock = org.warehouses.Any(wh => wh.products.Sum(p => p.StockQuantity) > 0);
            if (hasNonEmptyStock)
                return false;

            _context.orgs.Remove(org);
            return true;
        }

        public ApplicationContext GetContext()
        {
            return _context;
        }
    }
}