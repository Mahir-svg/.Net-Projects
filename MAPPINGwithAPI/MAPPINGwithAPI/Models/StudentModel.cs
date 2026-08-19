namespace MAPPINGwithAPI.Models
{
    public class StudentModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Cgpa { get; set; }

        public string UniversityName { get; set; } = null!;
        public int DeptId { get; set; }
    }
}
