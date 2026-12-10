using Microsoft.AspNetCore.Mvc.Filters;

namespace Step6.Filters
{
    public class LoggingActionFitler : ActionFilterAttribute
    {
        //before 
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string Name = context.HttpContext.User.Identity.Name;

            Name = Name ?? "Anonomous";

            var headersList = context.HttpContext.Request.Headers;

            string methodType =  context.HttpContext.Request.Method;

            //base.OnActionExecuting(context);

            DateTime datetime =      DateTime.Now;
            Console.WriteLine($"Started At: {DateTime.Now}");
            Console.WriteLine($"methodType: {methodType}");
            Console.WriteLine($"Name: {Name}");
            //Console.WriteLine($"Started At: {DateTime.Now}");
        }


        //After
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            //base.OnActionExecuted(context);

            DateTime datetime = DateTime.Now;

            Console.WriteLine($"Completed At: {DateTime.Now}");


        }



    }
}
