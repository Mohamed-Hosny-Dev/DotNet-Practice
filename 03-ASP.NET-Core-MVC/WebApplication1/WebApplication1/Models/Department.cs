namespace WebApplication1.Models
{
    public class Department
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        //? >> to allow null value
        public string? Manager { get; set; }
        public List<Employee>? Emps { get; set; }
           
    }
}
