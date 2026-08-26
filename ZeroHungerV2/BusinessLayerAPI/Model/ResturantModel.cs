using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayerAPI.Model
{
    public class ResturantModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Provide your Name")]
        public string Name { get; set; } = null!;

        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Provide your Address")]
        public string Address { get; set; } = null!;

        [Required(ErrorMessage = "Provide your Contact Number")]

        public string ContactNumber { get; set; } = null!;
    }
}
