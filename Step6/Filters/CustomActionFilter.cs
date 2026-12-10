using Microsoft.AspNetCore.Mvc.Filters;

namespace Step6.Filters
{
    public class CustomActionFilter : ActionFilterAttribute
    {

        //onactionexectuing  void

        // we need to write some logic before the action methto

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine("Before action method............");
            //base.OnActionExecuting(context);
        }


        // we need to write some logic after the action methto
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("After action method............");
            //base.OnActionExecuted(context);
        }



    }
}
