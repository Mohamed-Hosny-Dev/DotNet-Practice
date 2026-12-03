using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        // Method Public
        // Cant be static
        // Cant be overload
        // Home/ShowMsg
        public ContentResult ShowMsg() {
            // declare
            ContentResult result = new ContentResult();
            // intial
            result.Content = "HelloWorld";
            // return
            return result;
        }
        public ViewResult ShowView() {
            // Logic
            // declar
            ViewResult result = new ViewResult();
            // intial
            result.ViewName = "View1";
            // return
            return result;
        }
        //Home/ShowMix?id=1&name=Mohamed
        public IActionResult ShowMix(int id, string name)
        {
            if (id % 2 == 0)
            {
                return View("View1");
            }
            else
            {
                return Content("Hello");
            }
        }
        // Action Return type
        // String --> ContentResult
        // View --> ViewResult
        // Json -->JsonResult
        // File --> FileResult
        // notFound --> NotFoundResult
        // Unauthor --> UnAuthorResult

         

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
