using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;

namespace Warehouse.Views
{
    public partial class OrgsView : Window
    {
        private ServiceOrgs _service;
        private ServiceProducts _serviceProducts;
        private ServiceInvoices _serviceInvoices;
        private Organization? _org { get; set; }

        public OrgsView(ServiceOrgs svcOrgs, ServiceProducts svcProducts, ServiceInvoices svcInvoices)
        {
            InitializeComponent();
            this._service = svcOrgs;
            this._serviceProducts = svcProducts;
            this._serviceInvoices = svcInvoices;
            FillCompaniesCollection();
            this.lbxOrgsList.Focus();
        }

        private void Exit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }

        private void Ok_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (_org != null && !String.IsNullOrEmpty(_org.OrgName))
            {
                MainWindow mainWindow = new MainWindow(_service.GetContext(), _org, _serviceProducts, _serviceInvoices);
                mainWindow.Show();
                
            }
        }

        private void FillCompaniesCollection()
        {
            int idx = 0;
            if (lbxOrgsList.SelectedIndex > 0) idx = lbxOrgsList.SelectedIndex;
            lbxOrgsList.ItemsSource = null;
            lbxOrgsList.Items.Clear();
            lbxOrgsList.ItemsSource = _service.GetContext().orgs;
            if (lbxOrgsList.Items.Count > 0)
            {
                try { lbxOrgsList.SelectedIndex = idx; }
                catch { lbxOrgsList.SelectedIndex = -1; }
            }
        }

        private void OrgAdd_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OrgModWindow cmdWindow = new OrgModWindow("Новая компания",
                "Наименование компании:", "", 1, _service);
            cmdWindow.Owner = this;
            if (cmdWindow.ShowDialog() == true) FillCompaniesCollection();
        }

        private void OrgEdit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (_org != null)
            {
                OrgModWindow cmdWindow = new OrgModWindow("Изменить компанию",
                    "Наименование компании:", _org.OrgName, 2, _org, _service);
                cmdWindow.Owner = this;
                if (cmdWindow.ShowDialog() == true) FillCompaniesCollection();
            }
        }

        private void OrgDelete_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (_org != null)
            {
                OrgModWindow cmdWindow = new OrgModWindow("Удалить компанию",
                    "Наименование компании:", _org.OrgName, 3, _org, _service);
                cmdWindow.Owner = this;
                if (cmdWindow.ShowDialog() == true)
                {
                    FillCompaniesCollection();
                }
            }
        }

        private void lbxOrgsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _org = (Organization?)lbxOrgsList.SelectedItem;
            if (_org != null && !String.IsNullOrEmpty(_org.OrgName))
                tbStatus.Text = _org.OrgName;
        }
    }
}