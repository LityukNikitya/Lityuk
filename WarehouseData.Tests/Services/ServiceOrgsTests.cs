using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using System.Linq;

namespace WarehouseData.Tests.Services
{
    [TestClass]
    public class ServiceOrgsTests
    {
        private ApplicationContext _context;
        private ServiceOrgs _service;

        [TestInitialize]
        public void Setup()
        {
            _context = new ApplicationContext();
            _service = new ServiceOrgs(_context);
        }

        [TestMethod]
        public void ServiceOrgsTest()
        {
            Assert.IsNotNull(_service);
            Assert.IsInstanceOfType(_service, typeof(ServiceOrgs));
        }

        [TestMethod]
        public void AddOrg_ValidOrg_ShouldReturnTrue()
        {
            int initialCount = _context.orgs.Count;
            Organization org = new Organization("Новая организация");

            bool result = _service.AddOrg(org);

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount + 1, _context.orgs.Count);
        }

        [TestMethod]
        public void AddOrg_NullOrg_ShouldReturnFalse()
        {
            bool result = _service.AddOrg(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void AddOrg_EmptyName_ShouldReturnFalse()
        {
            Organization org = new Organization("");
            int initialCount = _context.orgs.Count;

            bool result = _service.AddOrg(org);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.orgs.Count);
        }

        [TestMethod]
        public void AddOrg_DuplicateName_ShouldReturnFalse()
        {
            int initialCount = _context.orgs.Count;
            Organization duplicateOrg = new Organization("Рога и копыта, ООО");

            bool result = _service.AddOrg(duplicateOrg);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.orgs.Count);
        }

        [TestMethod]
        public void EditOrg_ValidOrg_ShouldReturnTrue()
        {
            Organization org = _context.orgs.First();
            string newName = "Изменённое имя";
            org.OrgName = newName;

            bool result = _service.EditOrg(org);

            Assert.IsTrue(result);
            Assert.AreEqual(newName, _context.orgs.First().OrgName);
        }

        [TestMethod]
        public void EditOrg_NullOrg_ShouldReturnFalse()
        {
            bool result = _service.EditOrg(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void EditOrg_EmptyName_ShouldReturnFalse()
        {
            Organization org = _context.orgs.First();
            org.OrgName = "";
            int initialCount = _context.orgs.Count;

            bool result = _service.EditOrg(org);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.orgs.Count);
        }

        [TestMethod]
        public void DelOrg_ExistingOrg_ShouldReturnTrue()
        {
            Organization tempOrg = new Organization("Временная");
            _service.AddOrg(tempOrg);
            int initialCount = _context.orgs.Count;

            bool result = _service.DelOrg(tempOrg);

            Assert.IsTrue(result);
            Assert.AreEqual(initialCount - 1, _context.orgs.Count);
        }

        [TestMethod]
        public void DelOrg_OrgWithNonEmptyWarehouse_ShouldReturnFalse()
        {
            var org = _context.orgs.First(o => o.OrgName == "Рога и копыта, ООО");
            int initialCount = _context.orgs.Count;

            bool result = _service.DelOrg(org);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.orgs.Count);
        }

        [TestMethod]
        public void DelOrg_NullOrg_ShouldReturnFalse()
        {
            bool result = _service.DelOrg(null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DelOrg_EmptyName_ShouldReturnFalse()
        {
            Organization org = new Organization("");
            int initialCount = _context.orgs.Count;

            bool result = _service.DelOrg(org);

            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, _context.orgs.Count);
        }

        [TestMethod]
        public void GetContext_ReturnsContext()
        {
            var result = _service.GetContext();
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(ApplicationContext));
        }
    }
}