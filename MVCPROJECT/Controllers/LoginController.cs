using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class LoginController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: Login
        public ActionResult Login_PageLoad()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return RedirectToAction("Display_Pageload", "DisplayAll");
        }
        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult LoginClick(LoginCls clsobj)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_LoginCountId(clsobj.uname, clsobj.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_loginId(clsobj.uname, clsobj.password).FirstOrDefault();
                    Session["uid"] = uid;

                    var lt = dbobj.sp_loginType(clsobj.uname, clsobj.password).FirstOrDefault();
                    if (lt == "user")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (lt == "company")
                    {
                        Session["Companyid"] = uid;
                        return RedirectToAction("CompanyHome");
                    }
                }
                else
                {
                    ModelState.Clear();
                    clsobj.msg = "Invalid username and password";
                    return View("Login_pageload", clsobj);
                }

            }
            return View("Login_pageload", model: clsobj);
        }
    }
}