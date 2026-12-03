using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class EmployeeRepository: IEmployeeRepository
    {
        Context context;
        public EmployeeRepository(Context _Context) { context = _Context; }//new Context(); }

        //CRUD
        public void Add(Employee emp)
        {
            context.Employees.Add(emp);
        }
        public void Update(Employee emp)
        {
            context.Employees.Update(emp);
        }

        public void Delete(Employee emp)
        {
            context.Employees.Remove(emp);
        }

        public List<Employee> GetAll()
        {
            return context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return context.Employees.FirstOrDefault(d => d.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }
        public List<Employee> GetByDeptId(int deptId)
        {
            return context.Employees.Where(e => e.DepartmentId == deptId).ToList();
        }
    }
}
