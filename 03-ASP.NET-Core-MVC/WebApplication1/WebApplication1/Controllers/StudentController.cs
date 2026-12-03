using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        // Remote Attribute using Ajax Call
        public IActionResult CheckName(string Name) {
            if (Name.Contains("ITI"))
                return Json(true);
            return Json(false);
        }
        //Student/ShowAll
        private readonly IWebHostEnvironment _webHostEnvironment;

        // حقن IWebHostEnvironment لرفع الصور
        public StudentController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        Context context = new();

        public IActionResult ShowAll()
        {
            // تم إضافة .ToList() لحل المشكلة
            var students = context.Students.Include(s => s.Department).ToList();

            return View("ShowAll", students);
        }

        public IActionResult ShowDetails(int id)
        {
            var students = context.Students
                                 .Include(i => i.Department)
                                 .FirstOrDefault(i => i.Id == id);

            return View("ShowDetails", students);
        }

        public IActionResult Add()
        {
            var vm = new StudentWithDeptListViewModel
            {
                Departments = context.Departments.ToList()
            };
            return View("Add", vm);
        }

        [HttpPost] // إضافة Post
        public IActionResult SaveAdd(StudentWithDeptListViewModel newTraineeVM, IFormFile? clientFile)
        {
            // إضافة التحقق المخصص لـ DeptId
            if (newTraineeVM.Department_Id == 0)
            {
                ModelState.AddModelError("Department_Id", "Select Department");
            }

            if (ModelState.IsValid)
            {
                string imageName = "default.png";

                if (clientFile != null && clientFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    imageName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(clientFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, imageName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        clientFile.CopyTo(fileStream);
                    }
                }

                Student newTrainee = new Student()
                {
                    Name = newTraineeVM.Name,
                    Age = newTraineeVM.Age,
                    ImageURL = imageName,
                    Address = newTraineeVM.Address,
                    Department_Id = newTraineeVM.Department_Id
                };

                context.Students.Add(newTrainee);
                context.SaveChanges();
                return RedirectToAction("ShowAll");
            }

            // إعادة تحميل قائمة الأقسام عند حدوث خطأ
            newTraineeVM.Departments = context.Departments.ToList();
            return View("Add", newTraineeVM);
        }
        public IActionResult Delete(int id)
        {
            Student tra = context.Students.FirstOrDefault(t => t.Id == id);
            if (tra != null)
            {
                context.Students.Remove(tra);
                context.SaveChanges();
            }

            return RedirectToAction("ShowAll");
        }
    }
}
