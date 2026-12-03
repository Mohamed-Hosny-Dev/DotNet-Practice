using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class RouteController : Controller
    {
        //Default route
        //Route/Method?name=ahmed
        //R1/ahmed/20
        [Route("M1/{age:int}/{name?}",Name ="R1")]
        public IActionResult Method1(string name, int age)
        {
            return Content("M1");
        }
        public IActionResult Method2()
        {
            return Content("M2");
        }
    }
}
