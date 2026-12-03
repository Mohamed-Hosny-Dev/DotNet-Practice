using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class EmpWithDeptListViewModel
    {
        public int Id { get; set; }
        [Display(Name ="Full Name")]
        //[DataType(DataType.Password)]
        public string Name { get; set; }
        public int salary { get; set; }
        public string JobTitle { get; set; }
        public string ImageURL { get; set; }
        public string? Address { get; set; }
        public int DeptId { get; set; }
        public List<Department>? DeptList { get; set; }
    }
}
