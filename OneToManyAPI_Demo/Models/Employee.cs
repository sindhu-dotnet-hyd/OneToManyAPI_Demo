using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToManyAPI_Demo.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        
        [Required]
        public string EmployeeName { get; set; }

        //Foreign key for Department 
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        //navigation property
        public Department Department { get; set; }
    }
}
