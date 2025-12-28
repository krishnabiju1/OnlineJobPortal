using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class CompanyRegController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: CompanyReg
        public ActionResult CompanyInsert_pageload()
        {
            return View();
        }
        public ActionResult CompanyInsert_click(CompanyInsert clsobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                //get
                dbobj.sp_Companyreg(regid, clsobj.name, clsobj.email, clsobj.phone, clsobj.location);
                dbobj.sp_LoginInsert(regid, clsobj.username, clsobj.pass, "company");
                clsobj.companymsg = "Successfully inserted";
                return View("CompanyInsert_pageload", clsobj);

            }
            else
            {
                return View("CompanyInsert_pageload", clsobj);
            }
        }
    }
}