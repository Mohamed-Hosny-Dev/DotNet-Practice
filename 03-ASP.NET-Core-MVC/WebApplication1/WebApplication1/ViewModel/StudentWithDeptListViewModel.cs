using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class StudentWithDeptListViewModel
    {
        public int Id { get; set; }


        [Required]
        [Display(Name = "Student Name")]
        [MaxLength(100)]
        [MinLength(3)]
        [UniqueName(ErrorMessage = "This name is already taken.")]
        [Remote(action:"CheckName", controller:"Student", ErrorMessage="Name Must be contain ITI")]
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
        [Display(Name = "Department Name")]
        [Required(ErrorMessage = "Please select department")]
        public int Department_Id { get; set; }
        [ValidateNever] // 👈 يمنع التحقق من قائمة الأقسام
        public List<Department> Departments{ get; set; }
    }
}
