using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class StateController : Controller
    {
        public IActionResult SetSession(string name)
        {
            //logic 
            HttpContext.Session.SetString("name", name);

            //Logic
            HttpContext.Session.SetInt32("Age", 20);
            return Content("Data session save success");
        }
        public IActionResult GetSession(string name)
        {
            string n = HttpContext.Session.GetString("name");
            int? a = HttpContext.Session.GetInt32("Age");
            return Content($"name={n} \t Age={a}");
        }

        public IActionResult SetCookie() {
            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(1);
            //Logic
            //session cookie
            HttpContext.Response.Cookies.Append("Name", "Mohamed", options);
            //presisitent cookie
            HttpContext.Response.Cookies.Append("Age", "12", options);
            return Content("Cookie Save");
        }
        public IActionResult GetCookie() {
            string name = HttpContext.Request.Cookies["Name"];
            string age = HttpContext.Request.Cookies["Age"];
            return Content($"name={name} \t age={age}");

        }
    }
}
 