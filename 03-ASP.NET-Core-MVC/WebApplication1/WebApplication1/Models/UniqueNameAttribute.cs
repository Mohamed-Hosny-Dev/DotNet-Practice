using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UniqueNameAttribute : ValidationAttribute
    {
        public string msg { get; set; }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return null;
            string newName = value.ToString();
            Context context = new Context();
            Student stddb = context.Students.FirstOrDefault(s => s.Name == newName);
            //Student stdForm = (Student)ValidationContext.ObjectInstance;
            if(stddb != null)
                return new ValidationResult("Name already exists");
            return ValidationResult.Success;
        }
    }
}
