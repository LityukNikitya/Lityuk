using System;
using System.Windows;
using WarehouseData.Models;
using WarehouseData.Services;
using WhModel = WarehouseData.Models.Warehouse;

namespace Warehouse.Views
{
    public partial class WhModWindow : Window
    {
        private int _mode;
        private WhModel? _warehouse;
        private ServiceWhs _service;

        
        public WhModWindow(string title, int mode, ServiceWhs service)
        {
            InitializeComponent();
            this.Title = title;
            this._mode = mode;
            this._service = service;
            this._warehouse = null;
            if (mode == 1)
            {
                tbMessage.Text = "Введите данные нового склада";
                spAddress.Visibility = Visibility.Visible;
                tbWhAddress.IsReadOnly = false;
                tbWhAddress.Background = System.Windows.Media.Brushes.White;
            }
            else if (mode == 3)
            {
               
                tbMessage.Text = "Для подтверждения введите название склада:";
                spAddress.Visibility = Visibility.Visible;
                tbWhAddress.IsReadOnly = true;
                tbWhAddress.Background = System.Windows.Media.Brushes.LightGray;
                tbWhName.Text = "";
                
            }
        }

        
        public WhModWindow(string title, int mode, WhModel warehouse, ServiceWhs service)
        {
            InitializeComponent();
            this.Title = title;
            this._mode = mode;
            this._warehouse = warehouse;
            this._service = service;

            if (mode == 2) 
            {
                tbMessage.Text = "Измените данные склада";
                tbWhName.Text = warehouse.WhName;
                tbWhAddress.Text = warehouse.WhAddress;
                spAddress.Visibility = Visibility.Visible;
                tbWhAddress.IsReadOnly = false;
                tbWhAddress.Background = System.Windows.Media.Brushes.White;
            }
            else if (mode == 3) 
            {
                tbMessage.Text = "Для подтверждения удаления введите название склада:";
                tbWhName.Text = "";
                tbWhAddress.Text = warehouse.WhAddress; 
                spAddress.Visibility = Visibility.Visible;
                tbWhAddress.IsReadOnly = true;
                tbWhAddress.Background = System.Windows.Media.Brushes.LightGray;
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_mode == 1)
            {
                if (string.IsNullOrWhiteSpace(tbWhName.Text))
                {
                    MessageBox.Show("Наименование склада не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                WhModel newWh = new WhModel(tbWhName.Text, tbWhAddress.Text, _service.Org.OrgId);
                if (_service.Add(newWh))
                {
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Не удалось добавить склад.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (_mode == 2) 
            {
                if (_warehouse != null)
                {
                    if (string.IsNullOrWhiteSpace(tbWhName.Text))
                    {
                        MessageBox.Show("Наименование склада не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    _warehouse.WhName = tbWhName.Text;
                    _warehouse.WhAddress = tbWhAddress.Text;
                    if (_service.Update(_warehouse))
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                        MessageBox.Show("Не удалось изменить склад.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (_mode == 3)
            {
                if (_warehouse != null)
                {
                    string enteredName = tbWhName.Text.Trim();
                    if (string.IsNullOrEmpty(enteredName))
                    {
                        MessageBox.Show("Введите название склада для подтверждения удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (enteredName != _warehouse.WhName)
                    {
                        MessageBox.Show($"Введённое название не совпадает с \"{_warehouse.WhName}\". Удаление отменено.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (_service.Delete(_warehouse))
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                        MessageBox.Show("Не удалось удалить склад.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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