using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public interface IEmployeeRepository
    {
        public void Add(Employee emp);


        public void Update(Employee emp);


        public void Delete(Employee emp);



        public List<Employee> GetAll();



        public Employee GetById(int id);



        public void Save();

        public List<Employee> GetByDeptId(int deptId);
    }
}
