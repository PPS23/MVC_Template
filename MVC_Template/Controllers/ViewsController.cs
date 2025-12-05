using Entity.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Template.Controllers
{
    [SessionAuthorize]
    public class ViewController : Controller
    {
        [AllowAnonymous]
        public ActionResult Login()
        {
            if (Session["User"] != null)
            {
                Session.Clear();
            }

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return new RedirectResult("~/View/Login");
        }

        public ActionResult Users()
        {
            return View();
        }
    }
}