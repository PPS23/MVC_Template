using Core.Services.Users;
using Entity.DTOs.Auth;
using Entity.DTOs.General;
using Entity.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Template.Controllers
{
    public class AuthController : Controller
    {
        [AllowAnonymous]
        [HttpPost]
        public ActionResult SignIn(LoginRequest request)
        {
            try
            {
                AuthService authService = new AuthService();
                LoginResponse response = new LoginResponse();
                response = authService.SignIn(request);

                if (response != null)
                {
                    Session["User"] = response;
                    return Json(new MainResponse { Status = StatusResponse.Success, Message = "Login correct.", Data = response });
                }
                else
                {
                    return Json(new MainResponse { Status = StatusResponse.Error, Message = "Incorrect.", Data = null });
                }
            }
            catch (Exception err)
            {

                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message.ToString(), Data = null });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult LogOut()
        {
            Session.Clear();
            return View("~/View/Login");
        }
    }
}