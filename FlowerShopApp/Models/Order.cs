using System;
using System.Collections.Generic;

namespace FlowerShopApp.Models;

public partial class Order
{
    public int IdOrder { get; set; }

    public int DeliveryId { get; set; }

    public DateTime OrderDate { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string PaymentStatus { get; set; } = null!;

    public string OrderStatus { get; set; } = null!;

    public virtual Delivery Delivery { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
