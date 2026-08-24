using System;
using System.Collections.Generic;

namespace DataAccessLayerAPI.EF.Tables;

public  class Order
{
    public int Id { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime Date { get; set; }

    public string Status { get; set; } = null!;

    public int CustomerId { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
}
