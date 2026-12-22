using System;
using System.Collections.Generic;

namespace FlowerShopApp.Models;

public partial class Composition
{
    public int IdComposition { get; set; }

    public int ProductId { get; set; }

    public int ComponentId { get; set; }

    public int Quantity { get; set; }

    public virtual Product Component { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
