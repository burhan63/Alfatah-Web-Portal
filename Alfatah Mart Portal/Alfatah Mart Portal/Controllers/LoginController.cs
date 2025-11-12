using Alfatah_Mart_Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Alfatah_Mart_Portal.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public JsonResult LoginAjax(string User_Name, string Password)
        {
            if (User_Name == "admin" && Password == "admin")
            {
                Session["UserName"] = User_Name;
                return Json(new { success = true, redirectUrl = Url.Action("AlFatahDashboard", "AlFatahDashboard") });
            }
            else
            {
                return Json(new { success = false, message = "Invalid username or password." });
            }
        }
    }
}