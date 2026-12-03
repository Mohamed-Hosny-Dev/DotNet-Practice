using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Repository;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        IEmployeeRepository EmployeeRepository;
        IDepartmentRepository DepartmentRepository;

        public EmployeeController(IDepartmentRepository deptRepo, IEmployeeRepository empRepo) {
            DepartmentRepository = deptRepo;
            EmployeeRepository = empRepo;
        }
        public IActionResult EmpCardPartial(int id)
        {
            Employee emp = EmployeeRepository.GetById(id);

            if (emp == null)
            {
                return NotFound();
            }

            return PartialView("_EmpCard", emp);
        }







        public IActionResult Index() {
            return View("Index", EmployeeRepository.GetAll());
        }
        public IActionResult Edit(int id)
        {
            Employee EmpModel = EmployeeRepository.GetById(id);
            List<Department> DepartmentList = DepartmentRepository.GetAll();
            //Created View Model Mapping
            EmpWithDeptListViewModel EmpViewModel = new EmpWithDeptListViewModel();
            EmpViewModel.Id = EmpModel.Id;
            EmpViewModel.Name = EmpModel.Name;
            EmpViewModel.Address = EmpModel.Address;
            EmpViewModel.ImageURL = EmpModel.ImageURL;
            EmpViewModel.salary = EmpModel.salary;
            EmpViewModel.JobTitle = EmpModel.JobTitle;
            EmpViewModel.DeptId = EmpModel.DepartmentId;
            EmpViewModel.DeptList = DepartmentList;


            return View("Edit", EmpViewModel);
        }
        [HttpPost]
        public IActionResult SaveEdit(int id, EmpWithDeptListViewModel EmpFromRequest)
        {
            if (EmpFromRequest.Name != null)
            {
                Employee EmpFromDB = EmployeeRepository.GetById(id);
                EmpFromDB.Address = EmpFromRequest.Address;
                EmpFromDB.Name = EmpFromRequest.Name;
                EmpFromDB.salary = EmpFromRequest.salary;
                EmpFromDB.JobTitle = EmpFromRequest.JobTitle;
                EmpFromDB.ImageURL = EmpFromRequest.ImageURL;
                EmpFromDB.DepartmentId = EmpFromRequest.DeptId;
                EmpFromDB.Id = EmpFromRequest.Id;
                EmployeeRepository.Update(EmpFromDB);
                EmployeeRepository.Save();
                return RedirectToAction("Index");
            }
            EmpFromRequest.DeptList = DepartmentRepository.GetAll();
            return View("Edit", EmpFromRequest);
        }
        public IActionResult Details(int id)
        {
            string msg = "Hello from action";
            int tmp = 32;
            List<string> branches = new List<string>();

            branches.Add("Giza");
            branches.Add("Alex");
            branches.Add("Cairo");
            // additional info send to view from action
            ViewData["Msg"] = msg;
            ViewData["Tmp"] = tmp;
            ViewData["brc"] = branches;
            ViewBag.Color = "Red";
            //ViewDaata.Model =empMo
            Employee EmpModel = EmployeeRepository.GetById(id);
            if (EmpModel == null) {
                return NotFound();
            }

            return View("Details", EmpModel);
        }
        public IActionResult DetailsVM(int id)
        {
            Employee empModel = EmployeeRepository.GetById(id);
            List<string> branches = new List<string>();
            branches.Add("Giza");
            branches.Add("Alex");
            branches.Add("Cairo");

            // declare ViewModel
            EmpDeptColorTempMsgBrchViewModel EmpVM = new();
            // Mapping 
            EmpVM.EmpName = empModel.Name;
            EmpVM.DeptName = empModel.DEPARTMENT.Name;
            EmpVM.Color = "Red";
            EmpVM.Temp = 12;
            EmpVM.Msg = "Hello from ViewNodel";
            EmpVM.Branches = branches;
            return View("DetailsVM", EmpVM);// EmpDeptColorTempMsgBrchViewModel

        }

        [HttpGet]
        public IActionResult Add() 
        {
            var vm = new EmpWithDeptListViewModel
            {
                DeptList = DepartmentRepository.GetAll(),
            };
            return View("Add", vm);
        }
        [HttpPost]
        public IActionResult SaveAdd(EmpWithDeptListViewModel newEmpVM) 
        {
            if (ModelState.IsValid)
            {
                var dept = DepartmentRepository.GetById(newEmpVM.DeptId);
                Employee newEmp = new Employee
                {
                    Name = newEmpVM.Name,
                    salary = newEmpVM.salary,
                    Address = newEmpVM.Address,
                    ImageURL = newEmpVM.ImageURL,
                    JobTitle = newEmpVM.JobTitle,
                    DepartmentId = newEmpVM.DeptId,
                    DEPARTMENT = dept! // use null-forgiving or check for null and handle
                };

                EmployeeRepository.Add(newEmp);
                EmployeeRepository.Save();
                return RedirectToAction("Index");
            }

            newEmpVM.DeptList = DepartmentRepository.GetAll();
            return View("Add", newEmpVM);
        }

    }
}
