using System;
using System.Collections.Generic;

namespace FlowerShopApp.Models;

public partial class Supplier
{
    public int IdSupplier { get; set; }

    public string Name { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? DeliveryTerms { get; set; }

    public virtual ICollection<SupplierProduct> SupplierProducts { get; set; } = new List<SupplierProduct>();
}
