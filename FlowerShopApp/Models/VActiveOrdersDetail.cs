using System;
using System.Collections.Generic;

namespace FlowerShopApp.Models;

public partial class VActiveOrdersDetail
{
    public int IdOrder { get; set; }

    public DateTime OrderDate { get; set; }

    public string OrderStatus { get; set; } = null!;

    public string ClientName { get; set; } = null!;

    public string RecipientPhone { get; set; } = null!;

    public string FullAddress { get; set; } = null!;
}
