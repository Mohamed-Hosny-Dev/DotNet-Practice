using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        public int Id { get; set; }


        [Required]
        [Display(Name = "Student Name")]
        [MaxLength(100)]
        [MinLength(3)]
        [UniqueName(ErrorMessage = "This name is already taken.")]
        public string Name { get; set; }


        [Required]
        [RegularExpression(@"(Giza|Cairo)")] 
        public string Address { get; set; }


        [ValidateNever] // 👈 يمنع الفريمورك من طلب هذا الحقل لأننا ننقله عبر clientFile
        public string ImageURL { get; set; }


        [Required]
        [Range(18, 60)]
        public int Age { get; set; }


        [ForeignKey("Department")]
        [Display(Name="Department Name")]
        public int Department_Id { get; set; }
        public Department Department { get; set; }
    }
}
