using System;

namespace FlowerShopApp.Models;

/// <summary>
/// Позиция корзины. Отдельный класс нужен, чтобы не добавлять
/// UI-свойства Quantity/TotalPrice в сущность Product.
/// </summary>
public sealed class CartItem
{
    public CartItem(Product product)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
    }

    public Product Product { get; }

    public int IdProduct => Product.IdProduct;

    public string Name => Product.Name;

    public int Quantity { get; set; } = 1;

    public decimal UnitPrice => Product.Price;

    public decimal TotalPrice => UnitPrice * Quantity;
}
