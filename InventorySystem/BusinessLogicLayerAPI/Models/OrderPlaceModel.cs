using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayerAPI.Models
{
    public class OrderPlaceModel
    {
        public int CustomerId { get; set; }
        public List<ProductModel> Products { get; set; }
    }
}
