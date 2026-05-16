using System;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;

namespace Warehouse.Views
{
    public partial class ProductWindow : Window
    {
        private int _mode;
        private ServiceProducts _service;
        private Product _product;
        private ApplicationContext _context;

        public ProductWindow(int mode, ServiceProducts service, ApplicationContext context, Product product = null)
        {
            InitializeComponent();
            _mode = mode;
            _service = service;
            _context = context;

            if (mode == 1)
            {
                tbTitle.Text = "Добавление нового товара";
                _product = new Product();
                tbArticle.IsReadOnly = false;
            }
            else if (mode == 2 && product != null)
            {
                tbTitle.Text = "Редактирование товара";
                _product = product;
                tbArticle.IsReadOnly = true;
                LoadComboBoxes();
                FillFields();
                return;
            }
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            cbCategory.ItemsSource = _context.categories.ToList();
            cbCategory.DisplayMemberPath = "Name";
            cbCategory.SelectedValuePath = "Id";

            cbManufacturer.ItemsSource = _context.manufacturers.ToList();
            cbManufacturer.DisplayMemberPath = "Name";
            cbManufacturer.SelectedValuePath = "Id";

            cbSupplier.ItemsSource = _context.suppliers.ToList();
            cbSupplier.DisplayMemberPath = "Name";
            cbSupplier.SelectedValuePath = "Id";
        }

        private void FillFields()
        {
            tbArticle.Text = _product.Article;
            tbName.Text = _product.Name;
            tbUnit.Text = _product.Unit;
            tbPrice.Text = _product.Price.ToString();
            tbDiscount.Text = _product.DiscountPercent.ToString();
            tbPhotoPath.Text = _product.PhotoPath;
            tbDescription.Text = _product.Description;

            cbCategory.SelectedValue = _product.CategoryId;
            cbManufacturer.SelectedValue = _product.ManufacturerId;
            cbSupplier.SelectedValue = _product.SupplierId;
        }

        private void BrowsePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.jpg, *.png, *.bmp)|*.jpg;*.png;*.bmp|All files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                tbPhotoPath.Text = dialog.FileName;
            }
        }

        private void CbCategory_LostFocus(object sender, RoutedEventArgs e)
        {
            string newName = cbCategory.Text.Trim();
            if (string.IsNullOrEmpty(newName)) return;
            var existing = _context.categories.FirstOrDefault(c => c.Name == newName);
            if (existing == null)
            {
                int newId = _context.categories.Any() ? _context.categories.Max(c => c.Id) + 1 : 1;
                var newCat = new Category { Id = newId, Name = newName };
                _context.categories.Add(newCat);
                LoadComboBoxes();
                cbCategory.SelectedItem = newCat;
            }
        }

        private void CbManufacturer_LostFocus(object sender, RoutedEventArgs e)
        {
            string newName = cbManufacturer.Text.Trim();
            if (string.IsNullOrEmpty(newName)) return;
            var existing = _context.manufacturers.FirstOrDefault(m => m.Name == newName);
            if (existing == null)
            {
                int newId = _context.manufacturers.Any() ? _context.manufacturers.Max(m => m.Id) + 1 : 1;
                var newMan = new Manufacturer { Id = newId, Name = newName };
                _context.manufacturers.Add(newMan);
                LoadComboBoxes();
                cbManufacturer.SelectedItem = newMan;
            }
        }

        private void CbSupplier_LostFocus(object sender, RoutedEventArgs e)
        {
            string newName = cbSupplier.Text.Trim();
            if (string.IsNullOrEmpty(newName)) return;
            var existing = _context.suppliers.FirstOrDefault(s => s.Name == newName);
            if (existing == null)
            {
                int newId = _context.suppliers.Any() ? _context.suppliers.Max(s => s.Id) + 1 : 1;
                var newSup = new Supplier { Id = newId, Name = newName };
                _context.suppliers.Add(newSup);
                LoadComboBoxes();
                cbSupplier.SelectedItem = newSup;
            }
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(tbArticle.Text))
            {
                MessageBox.Show("Артикул обязателен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Наименование обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbUnit.Text))
            {
                MessageBox.Show("Единица измерения обязательна.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cbManufacturer.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!decimal.TryParse(tbDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            _product.Article = tbArticle.Text.Trim();
            _product.Name = tbName.Text.Trim();
            _product.Unit = tbUnit.Text.Trim();
            _product.Price = decimal.Parse(tbPrice.Text);
            _product.CategoryId = (int)cbCategory.SelectedValue;
            _product.ManufacturerId = (int)cbManufacturer.SelectedValue;
            _product.SupplierId = (int)cbSupplier.SelectedValue;
            _product.DiscountPercent = decimal.Parse(tbDiscount.Text);
            _product.PhotoPath = tbPhotoPath.Text.Trim();
            _product.Description = tbDescription.Text.Trim();

            if (_mode == 1)
            {
                if (_service.AddProduct(_product))
                {
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Не удалось добавить товар. Возможно, артикул уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                if (_service.UpdateProduct(_product))
                {
                    DialogResult = true;
                    Close();
                }
                else
                    MessageBox.Show("Не удалось изменить товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}