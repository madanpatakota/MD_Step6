using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Step6.Filters
{
    public class ValidationEmailFilter : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string Email  = context.HttpContext.Request.Headers["Email"].FirstOrDefault();  // null
            
            bool isMisardDomain = Email?.Split("@")[1] == "misard.com";

            if (!isMisardDomain)
            {
                context.Result = new BadRequestObjectResult("Only Misard email adress are allowed");
            }
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            //base.OnActionExecuted(context);

            DateTime datetime = DateTime.Now;

            Console.WriteLine($"Completed At: {DateTime.Now}");


        }

    }
}
