using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repository;

namespace WebApplication1.Controllers
{
    public class DepartmentController : Controller
    {
        //Context context = new();
        IDepartmentRepository DeptRepo;

        IEmployeeRepository EmpRepo;

        public DepartmentController(IDepartmentRepository deptRepo, IEmployeeRepository empRepo)
        {
            DeptRepo = deptRepo;
            EmpRepo = empRepo;
        }
        public IActionResult DeptEmps()
        {
            return View("DeptEmps", DeptRepo.GetAll());//List <Department
        }
        //Department/GetEmpsByDeptId?deptId=1
        public IActionResult GetEmpsByDeptId(int deptId)
        {
            List<Employee> EmpList = EmpRepo.GetByDeptId(deptId);
            return Json(EmpList);
        }
        [Authorize]
        public IActionResult Index()
        {
            List<Department> departmentList = DeptRepo.GetAll();
            return View("Index", departmentList);
        }
        [HttpGet]
        public IActionResult Add() {
            return View("Add"); // Model Null
        }
        [HttpPost]
        public IActionResult SaveAdd(Department newDeptFromRequest) {
            if (newDeptFromRequest.Name != null && newDeptFromRequest.Manager!= null)
            {
                DeptRepo.Add(newDeptFromRequest);
                DeptRepo.Save();
                //return View("Index", context.Departments.ToList());
                //Call Action from another Action
                return RedirectToAction("Index");
            }
            return View("Add", newDeptFromRequest);// Model Department
        }
    }
}
