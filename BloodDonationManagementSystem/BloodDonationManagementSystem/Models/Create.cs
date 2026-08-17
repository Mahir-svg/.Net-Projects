using System.ComponentModel.DataAnnotations;

namespace BloodDonationManagementSystem.Models
{
    public class Create
    {

        [Required]
        public string FullName { get; set; }

        [Required]
        public int ContactNo { get; set; }

        [Required]
        public string  City { get; set; }


        [Required]
        public string LastDonationDate {  get; set; }

        [Required]
        public string BloodGroup { get; set; }
    }
}
