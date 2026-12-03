using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class BindController : Controller
    {
        //Request HTML (Data)
        //Binding Prmitive(int, string......)
        //<form action= "Bind/TestPrmitive" method = "get">
        //    <input type="text" name = "name">
        //    <input type = "text" name = "age">
        //Bind/TestPrmitive?name=mohamed&age=12&id=10&Color=red&Color=blue
        //Bind/TestPrmitive/10?name=mohamed&age=12 [RouteValues]
        public IActionResult TestPrmitive(string name, int id, string[] color, int age)
        {
            return Content($"{name} \t {age}");
        }

        //Bind Collection
        //Bind/TestDic?name=mohamed&Phones[Ahmed]=123&Phones[chris]=456
        public IActionResult TestDic(Dictionary<string, string> Phones, string name)
        {
            return Content("OK");
        }

        //Bind/TestObj/1?name=SD&manager=Mohamed&emps[0].name=manar
        public IActionResult TestObj(Department deptObj)
        {
            return Content("OK");
        }
    }
}
