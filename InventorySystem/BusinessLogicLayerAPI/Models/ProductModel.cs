using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayerAPI.Models
{
    public class ProductModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public decimal Quantity { get; set; }
    }
}
