using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manger_And_Employee_Details.Models.Entites
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }
        public int? ManagerId { get; set; } 

        [ForeignKey("ManagerId")]
        public Manager? Manager { get; set; }
    }
}
