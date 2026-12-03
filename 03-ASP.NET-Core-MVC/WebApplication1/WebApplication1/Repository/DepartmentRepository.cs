using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class DepartmentRepository:IDepartmentRepository
    {
        public string Id { get; set; }

        Context context;
        public DepartmentRepository(Context _Context) {
            context = _Context;//new Context();
            Id = Guid.NewGuid().ToString();
        }

        //CRUD
        public void Add(Department dept)
        {
            context.Departments.Add(dept);
        }
        public void Update(Department dept)
        {
            context.Departments.Update(dept);
        }

        public void Delete(Department dept)
        {
            context.Departments.Remove(dept);
        }

        public List<Department> GetAll()
        {
            return context.Departments.ToList();
        }

        public Department GetById(int id)
        {
            return context.Departments.FirstOrDefault(d => d.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }
    }
}
