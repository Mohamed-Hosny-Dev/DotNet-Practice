using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public interface IDepartmentRepository
    {
        public string Id { get; set; }

        //CRUD
        public void Add(Department dept);

        public void Update(Department dept);


        public void Delete(Department dept);


        public List<Department> GetAll();


        public Department GetById(int id);


        public void Save();
        
    }
}
