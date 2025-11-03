using System.ComponentModel.DataAnnotations;

namespace POCOnWebAPI.Models
{
    public class Employees
    {
        [Key]
        public int EmployeesId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }


    }
}
