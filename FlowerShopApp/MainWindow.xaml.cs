using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FlowerShopApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShopApp
{
    public partial class MainWindow : Window
    {
        private readonly OnlineFlowerStoreContext _context;
        private ObservableCollection<Product> _productList = new();
        private readonly ObservableCollection<CartItem> _cartItems = new();

        public MainWindow()
        {
            _context = new OnlineFlowerStoreContext();
            InitializeComponent();

            dgCart.ItemsSource = _cartItems;

            LoadProducts();
            CheckPermissions();
            UpdateTotal();
        }

        private void LoadProducts()
        {
            try
            {
                // AsNoTracking: каталог только читаем, поэтому EF не должен
                // держать эти объекты в ChangeTracker.
                IQueryable<Product> query = _context.Products
                    .AsNoTracking()
                    .Where(p => p.IsAvailable);

                if (chkOnlyAvailable.IsChecked == true)
                    query = query.Where(p => p.StockQuantity > 0);

                string? category = (cmbCategoryFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (!string.IsNullOrWhiteSpace(category) &&
                    !string.Equals(category, "Все категории", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(p => p.Category == category);
                }

                // Сохраняем уже выбранные товары при смене фильтра.
                var selectedIds = _cartItems.Select(c => c.IdProduct).ToHashSet();
                var products = query.OrderBy(p => p.Name).ToList();

                foreach (Product product in products)
                    product.IsSelectedForOrder = selectedIds.Contains(product.IdProduct);

                _productList = new ObservableCollection<Product>(products);
                dgProducts.ItemsSource = _productList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки каталога:\n{ex.GetBaseException().Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CheckPermissions()
        {
            User? user = LoginForm.CurrentUser;
            if (user == null)
            {
                btnAddProduct.Visibility = Visibility.Collapsed;
                return;
            }

            string role = user.Role?.Trim().ToLowerInvariant() ?? string.Empty;
            Title = $"🌸 Цветочный магазин | {user.FirstName} ({role})";

            bool canManageCatalog = role is "administrator" or "manager";
            btnAddProduct.Visibility = canManageCatalog ? Visibility.Visible : Visibility.Collapsed;
        }

        // ВАЖНО: товар берём из DataContext чекбокса, а не из SelectedItem.
        // Иначе при клике по чекбоксу в невыделенной строке в корзину попадал
        // не тот товар (или возникал NullReferenceException).
        private void ChkProduct_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox checkBox || checkBox.DataContext is not Product product)
                return;

            bool isSelected = checkBox.IsChecked == true;
            product.IsSelectedForOrder = isSelected;

            if (isSelected)
            {
                if (!_cartItems.Any(c => c.IdProduct == product.IdProduct))
                    _cartItems.Add(new CartItem(product));
            }
            else
            {
                CartItem? item = _cartItems.FirstOrDefault(c => c.IdProduct == product.IdProduct);
                if (item != null)
                    _cartItems.Remove(item);
            }

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = _cartItems.Sum(c => c.TotalPrice);
            if (lblTotalPrice != null)
                lblTotalPrice.Text = $"{total:N0} ₽";
        }

        private async void BtnMakeOrder_Click(object sender, RoutedEventArgs e)
        {
            User? currentUser = LoginForm.CurrentUser;
            if (currentUser == null)
            {
                MessageBox.Show(
                    "Сессия истекла. Войдите снова.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (_cartItems.Count == 0)
            {
                MessageBox.Show(
                    "Выберите товары галочкой!",
                    "Корзина пуста",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            string recipientName = txtRecipientName.Text.Trim();
            string recipientPhone = txtRecipientPhone.Text.Trim();
            string city = txtCity.Text.Trim();
            string street = txtStreet.Text.Trim();
            string houseNumber = txtHouseNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(recipientName) ||
                string.IsNullOrWhiteSpace(recipientPhone) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(street) ||
                string.IsNullOrWhiteSpace(houseNumber))
            {
                MessageBox.Show(
                    "Заполните все поля доставки: получатель, телефон, город, улица, дом.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            btnMakeOrder.IsEnabled = false;

            try
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                // 1. Доставка
                var delivery = new Delivery
                {
                    UserId = currentUser.IdUser,
                    RecipientName = recipientName,
                    RecipientPhone = recipientPhone,
                    City = city,
                    Street = street,
                    HouseNumber = houseNumber
                };

                _context.Deliveries.Add(delivery);
                await _context.SaveChangesAsync();

                // 2. Заказ.
                // PaymentMethod обязателен: в БД Orders.Payment_Method NOT NULL
                // и не имеет DEFAULT. Без него был бы SqlException.
                var order = new Order
                {
                    DeliveryId = delivery.IdDelivery,
                    OrderDate = DateTime.Now,
                    PaymentMethod = GetSelectedPaymentMethod(),
                    PaymentStatus = "Pending",
                    OrderStatus = "New"
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // 3. Позиции заказа
                foreach (CartItem cartItem in _cartItems)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.IdOrder,
                        ProductId = cartItem.IdProduct,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                MessageBox.Show(
                    $"✅ Заказ №{order.IdOrder} создан!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _cartItems.Clear();
                _context.ChangeTracker.Clear();

                // Триггер БД уже списал остатки — перечитываем каталог.
                LoadProducts();
                UpdateTotal();
            }
            catch (Exception ex)
            {
                // После отката транзакции в ChangeTracker остаются добавленные
                // сущности. Если их не очистить, следующая попытка заказа
                // попытается добавить их повторно.
                _context.ChangeTracker.Clear();

                MessageBox.Show(
                    $"Не удалось оформить заказ:\n{ex.GetBaseException().Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                btnMakeOrder.IsEnabled = true;
            }
        }

        private string GetSelectedPaymentMethod()
        {
            if (cmbPaymentMethod.SelectedItem is ComboBoxItem item &&
                item.Content is string value &&
                !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return "Cash";
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddProductWindow { Owner = this };
            if (dialog.ShowDialog() != true || dialog.CreatedProduct is not Product product)
                return;

            try
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                _context.ChangeTracker.Clear();
                LoadProducts();
            }
            catch (Exception ex)
            {
                _context.ChangeTracker.Clear();
                MessageBox.Show(
                    $"Не удалось добавить товар:\n{ex.GetBaseException().Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // SelectionChanged может сработать во время InitializeComponent,
            // когда поля окна ещё не созданы.
            if (IsLoaded)
                LoadProducts();
        }

        private void ChkOnlyAvailable_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                LoadProducts();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context.Dispose();
            base.OnClosed(e);
        }
    }
}
