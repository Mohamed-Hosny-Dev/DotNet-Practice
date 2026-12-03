using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApplication1.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IDepartmentRepository deptRepo;


        //[Authorize]
        public IActionResult TestAuth()
        {
            if (User.Identity.IsAuthenticated)
            {
                Claim IDClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                string id = IDClaim.Value;
                string name = User.Identity.Name;
                return Content($"Welcome {name} \n ID = {id}");
            }
            return Content("Welcome Guest");
        }
        public ServiceController(IDepartmentRepository deptRepo)
        {
            this.deptRepo = deptRepo;
        }
        public IActionResult Index()//[FromServices]IDepartmentRepository deptrr)
        {
            ViewBag.Id = deptRepo.Id;
            return View("Index");
        }
    }
}
