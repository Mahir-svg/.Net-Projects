using DataLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayerAPI.Model
{
    public class EmployeeModel
    {
        public int Id { get; set; }

        
        

        [Required(ErrorMessage="Provide your Name")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Provide your Phone")]
        [MaxLength(11)]
        public string Phone { get; set; } = null!;
    }
}
