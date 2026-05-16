using System;
using System.Windows;
using WarehouseData.Models;
using WarehouseData.Services;

namespace Warehouse.Views
{
    public partial class OrgModWindow : Window
    {
        private int _mode;
        private Organization? _org;
        private ServiceOrgs _service;

        public OrgModWindow(string title, string message, string orgName, int mode, ServiceOrgs service)
        {
            InitializeComponent();
            Title = title;
            tbMessage.Text = message;
            _mode = mode;
            _service = service;
            _org = null;

            if (mode == 1) 
            {
                tbName.Text = "";
                tbName.IsReadOnly = false;
            }
            else if (mode == 3) 
            {
                tbName.Text = "";
                tbName.IsReadOnly = false;
                tbMessage.Text = "Для подтверждения введите название организации:";
            }
        }

        public OrgModWindow(string title, string message, string orgName, int mode, Organization org, ServiceOrgs service)
        {
            InitializeComponent();
            Title = title;
            tbMessage.Text = message;
            _mode = mode;
            _org = org;
            _service = service;

            if (mode == 2) 
            {
                tbName.Text = orgName;
                tbName.IsReadOnly = false;
            }
            else if (mode == 3) 
            {
                tbName.Text = "";
                tbName.IsReadOnly = false;
                tbMessage.Text = "Для подтверждения удаления введите название организации:";
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_mode == 1) 
            {
                if (string.IsNullOrWhiteSpace(tbName.Text))
                {
                    MessageBox.Show("Наименование не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                Organization newOrg = new Organization(tbName.Text);
                if (_service.AddOrg(newOrg))
                {
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Не удалось добавить организацию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (_mode == 2) 
            {
                if (_org != null)
                {
                    if (string.IsNullOrWhiteSpace(tbName.Text))
                    {
                        MessageBox.Show("Наименование не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    _org.OrgName = tbName.Text;
                    if (_service.EditOrg(_org))
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                        MessageBox.Show("Не удалось изменить организацию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (_mode == 3)
            {
                if (_org != null)
                {
                    string enteredName = tbName.Text.Trim();
                    if (string.IsNullOrEmpty(enteredName))
                    {
                        MessageBox.Show("Введите название организации для подтверждения удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (enteredName != _org.OrgName)
                    {
                        MessageBox.Show($"Введённое название не совпадает с \"{_org.OrgName}\". Удаление отменено.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (_service.DelOrg(_org))
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                        MessageBox.Show("Не удалось удалить организацию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}