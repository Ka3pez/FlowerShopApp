using System;
using System.Collections.Generic;

namespace FlowerShopApp.Models;

public partial class SupplierProduct
{
    public int IdSupplierProduct { get; set; }

    public int SupplierId { get; set; }

    public int ProductId { get; set; }

    public decimal PurchasePrice { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
