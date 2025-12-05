using Core.Services.Users;
using Entity.DTOs.Auth;
using Entity.DTOs.General;
using Entity.DTOs.Users;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static System.Net.WebRequestMethods;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace MVC_Template.Controllers
{
    [SessionAuthorize]
    public class UserController : Controller
    {
        [HttpGet]
        public JsonResult GetAll()
        {
            try
            {
                UserService userService = new UserService();
                List<UserDTO> users = userService.GetAll();

                return Json(new MainResponse { Status = StatusResponse.Success, Message = "All users", Data = users }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetUsersByFilter(string filter)
        {
            try
            {
                UserService userService = new UserService();
                List<UserDTO> users = userService.GetUsersByFilter(filter);

                return Json(new MainResponse { Status = StatusResponse.Success, Message = "All results", Data = users }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AddNewUser(UserDTO userDTO)
        {
            try
            {
                UserService userService = new UserService();
                userService.AddUser(userDTO);

                return Json(new MainResponse { Status = StatusResponse.Success, Message = "User added", Data = null }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateUser(UserDTO userDTO)
        {
            try
            {
                UserService userService = new UserService();
                userService.UpdateUser(userDTO);

                return Json(new MainResponse { Status = StatusResponse.Success, Message = "User updated", Data = null }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DisableEnableUser(UserEnableDisableRequestDTO request)
        {
            try
            {
                UserService userService = new UserService();
                userService.DisableEnableUser(request.Id, request.IsActive);

                return Json(new MainResponse { Status = StatusResponse.Success, Message = "User updated", Data = null }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult GenerateReport(string filter)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("Pedro_Pablo_Soto");

                using (var package = new ExcelPackage())
                {
                    // create a sheet
                    var worksheet = package.Workbook.Worksheets.Add("Users");

                    // headers
                    worksheet.Cells[1, 1].Value = "Id";
                    worksheet.Cells[1, 2].Value = "Name";
                    worksheet.Cells[1, 3].Value = "Last Name";
                    worksheet.Cells[1, 4].Value = "Email";
                    worksheet.Cells[1, 5].Value = "Is Active";

                    UserService userService = new UserService();
                    List<UserDTO> users = new List<UserDTO>();
                    if (string.IsNullOrEmpty(filter))
                    {
                        users = userService.GetAll();
                    }
                    else
                    {
                        users = userService.GetUsersByFilter(filter);
                    }

                    int row = 2;
                    foreach (UserDTO user in users)
                    {
                        worksheet.Cells[row, 1].Value = user.Id;
                        worksheet.Cells[row, 2].Value = user.Name;
                        worksheet.Cells[row, 3].Value = user.LastName;
                        worksheet.Cells[row, 4].Value = user.Email;
                        worksheet.Cells[row, 5].Value = user.IsActive ? "Yes" : "No";
                        row++;
                    }

                    // Ajustar ancho de columnas
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // save in a location
                    //var xlsFile = new FileInfo("Ejemplo.xlsx");
                    //package.SaveAs(xlsFile);

                    var bytes = package.GetAsByteArray();

                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","usersReport.xlsx");
                }

            }
            catch (Exception err) 
            {
                return Json(new MainResponse { Status = StatusResponse.Error, Message = err.Message, Data = null }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetPaged(int page = 1, int pageSize = 5)
        {
            try
            {
                UserService userService = new UserService();
                var result = userService.GetAllPaged(page, pageSize);
                return Json(new MainResponse { Status = StatusResponse.Success, Message = "Users Paged", Data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                return Json(err.Message);
            }
        }
    }
}