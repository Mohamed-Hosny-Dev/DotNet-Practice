using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class HandleErrorAttribute : Attribute,IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            ViewResult viewResult = new ViewResult();
            viewResult.ViewName = "Error";
            // catch
            //ContentResult contentResult = new ContentResult();
            //contentResult.Content = "Some Exception Throw";
            context.Result = viewResult;
        }
    }
}
