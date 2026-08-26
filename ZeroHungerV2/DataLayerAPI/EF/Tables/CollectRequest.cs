using System;
using System.Collections.Generic;

namespace DataLayerAPI.EF.Tables;

public partial class CollectRequest
{
    public int Id { get; set; }

    public int ResturantId { get; set; }

    public int EmployeeId { get; set; }

    public string FoodDescription { get; set; } = null!;

    public DateTime MaxPreserveTime { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Resturant Resturant { get; set; } = null!;
}
