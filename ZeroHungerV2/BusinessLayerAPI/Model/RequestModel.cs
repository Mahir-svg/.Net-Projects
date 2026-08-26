using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayerAPI.Model
{
    public class RequestModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Provide ResturantId")]
        public int ResturantId { get; set; }

        
        public int? EmployeeId { get; set; }

        [Required(ErrorMessage = "Provide Food Details")]
        public string FoodDescription { get; set; } = null!;

        [Required(ErrorMessage = "Provide Preserve Time")]
        public DateTime MaxPreserveTime { get; set; }

         

        

      
    }
}
