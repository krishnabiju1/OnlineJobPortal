using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class UserRegController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: UserReg
        public ActionResult insertuser_pageload()
        {
            //checkboxlist
            UserInsert user = new UserInsert();
            user.MyFavouriteQual = getQualificationData();
            return View(user);
        }
        public List<CheckBoxListHelper> getQualificationData()
        {
            List<CheckBoxListHelper> sts = new List<CheckBoxListHelper>()
            {
                new CheckBoxListHelper{Value="SSLC",Text="SSLC",Ischecked=true},
                new CheckBoxListHelper{Value="PLUS TWO",Text="PLUS TWO",Ischecked=false},
                new CheckBoxListHelper{Value="BCA",Text="BCA",Ischecked=false},
                new CheckBoxListHelper{Value="MCA",Text="MCA",Ischecked=false},
                new CheckBoxListHelper{Value="BTECH",Text="BTECH",Ischecked=false},
            };
            return sts;
        }
        public ActionResult InsertUser_Click(UserInsert clsobj, FormCollection form)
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

                var quid = string.Join(",", clsobj.selectedQual);
                clsobj.Qual = quid;//set
                clsobj.MyFavouriteQual = getQualificationData();//get

                //get
                dbobj.sp_Usereg(regid, clsobj.name, clsobj.address, clsobj.mail, clsobj.phone, clsobj.Gender, clsobj.age, clsobj.Qual, clsobj.skills, clsobj.exp, "active");
                dbobj.sp_LoginInsert(regid, clsobj.username, clsobj.pass, "user");
                clsobj.usermsg = "Successfully inserted";
                return View("insertuser_pageload", clsobj);

            }
            else
            {
                clsobj.MyFavouriteQual = getQualificationData();

                return View("insertuser_pageload", clsobj);
            }
        }
    }
}