using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShopApp.Models;

public partial class Product : INotifyPropertyChanged
{
    private bool _isSelectedForOrder;

    public int IdProduct { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? Category { get; set; }

    public int StockQuantity { get; set; }

    public bool IsAvailable { get; set; }

    public DateTime CreatedAt { get; set; }

    // Это свойство нужно только для UI (галочка в таблице).
    // [NotMapped] не даёт EF Core создать под него колонку в БД.
    [NotMapped]
    public bool IsSelectedForOrder
    {
        get => _isSelectedForOrder;
        set
        {
            if (_isSelectedForOrder == value)
                return;

            _isSelectedForOrder = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelectedForOrder)));
        }
    }

    public virtual ICollection<Composition> CompositionComponents { get; set; } = new List<Composition>();

    public virtual ICollection<Composition> CompositionProducts { get; set; } = new List<Composition>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<SupplierProduct> SupplierProducts { get; set; } = new List<SupplierProduct>();

    public event PropertyChangedEventHandler? PropertyChanged;
}
