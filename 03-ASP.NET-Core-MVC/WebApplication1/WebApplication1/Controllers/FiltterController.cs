using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    //[HandleError]
    //[Authorize]
    public class FiltterController : Controller
    {
        //[HandleError]
        //[AllowAnonymous]
        public IActionResult Index()
        {
            throw new Exception("Exception Fr index");   
        }

        //[HandleError]
        public IActionResult Index2()
        {
            throw new Exception("Exception Fr index2");
        }
    }
}
