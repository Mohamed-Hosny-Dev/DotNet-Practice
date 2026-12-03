using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Employee
    {
        // if the name not is Id , the EF will not consider it as primary key, so we need to use [Key] attribute to tell EF that this is the primary key
        public int Id { get; set; }
        public required string Name { get; set; }
        public int salary { get; set; }
        public string JobTitle { get; set; }
        public string ImageURL { get; set; }
        public string? Address { get; set; }
        // this code to avoid the error of "The relationship between the two entities cannot be represented because they are not compatible."
        // the name to be the Foreign key must be the same as the navigation property in the Department class
        [ForeignKey("DEPARTMENT")]
        public int DepartmentId { get; set; }
        public required Department DEPARTMENT { get; set;  }
    }
}
