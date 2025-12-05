using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Entity.DTOs.Auth
{
    public class SessionAuthorize: AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            return httpContext.Session["User"] != null;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.ActionDescriptor.ActionName.Equals("Login")) 
            {
                filterContext.Result = new RedirectResult("~/View/Login");
            }
            
        }
    }
}
