using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Hospital.WebUI.Filters
{
    public class RedirectAuthenticatedAttribute : ActionFilterAttribute
    {
        private readonly string _redirectController;
        private readonly string _redirectAction;

        public RedirectAuthenticatedAttribute(string redirectController = "Dashboard", string redirectAction = "Index")
        {
            _redirectController = redirectController;
            _redirectAction = redirectAction;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;
            if (user?.Identity != null && user.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult(_redirectAction, _redirectController, null);
            }

            base.OnActionExecuting(context);
        }
    }
}
