using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModel
{
    public class LoginUserViewModel
    {
        [Required(ErrorMessage ="*")]
        public string Name { get; set;  }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name="Remember Me!")]
        public bool RememperMe { get; set; }
    }
}
