using System;
using System.Globalization;
using System.Windows;
using FlowerShopApp.Models;

namespace FlowerShopApp
{
    public partial class AddProductWindow : Window
    {
        public Product? CreatedProduct { get; private set; }

        public AddProductWindow()
        {
            InitializeComponent();
            cmbCategory.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Введите название товара.");
                return;
            }

            string priceText = txtPrice.Text
                .Replace(" ", string.Empty)
                .Replace(',', '.');

            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) ||
                price < 0)
            {
                ShowError("Введите корректную цену (например, 3500 или 3500.50).");
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock) ||
                stock < 0)
            {
                ShowError("Введите корректный остаток (целое число ≥ 0).");
                return;
            }

            CreatedProduct = new Product
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? null
                    : txtDescription.Text.Trim(),
                Price = price,
                Category = string.IsNullOrWhiteSpace(cmbCategory.Text)
                    ? null
                    : cmbCategory.Text.Trim(),
                StockQuantity = stock,
                IsAvailable = chkIsAvailable.IsChecked == true,
                CreatedAt = DateTime.Now
            };

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ShowError(string message)
        {
            lblError.Content = message;
            lblError.Visibility = Visibility.Visible;
        }
    }
}
