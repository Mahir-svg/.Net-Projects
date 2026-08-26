using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayerAPI.Model
{
    public class RequestModel1
    {
        public int Id { get; set; }

        public int ResturantId { get; set; }

        public int EmployeeId { get; set; }

        public string FoodDescription { get; set; } = null!;

        public DateTime MaxPreserveTime { get; set; }

        public string Status { get; set; } = null!;

        public DateTime CreateTime { get; set; }
    }
}
