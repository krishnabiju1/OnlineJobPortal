using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCPROJECT.Models;

namespace MVCPROJECT.Controllers
{
    public class AppApplicationController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: AppApplication
        public ActionResult Application_load(int cid, int jid)
        {
            Session["cid"] = cid;
            Session["jid"] = jid;
            TempData["jid"] = jid;
            int uid = Convert.ToInt32(Session["uid"]);
            ViewBag.msg = TempData["msg"];
            var getdata = dbobj.sp_JobView(jid, cid).FirstOrDefault();
            return View(new JobInsert
            {
                Jobtitle = getdata.Job_Title,
                Skills = getdata.Skill,
                Exp = getdata.Experience,
                Location = getdata.Job_Location
            });
        }
        // Insert application + resume
        public ActionResult Application_Click(HttpPostedFileBase file, ApplicationCls clsobj)
        {
            int cid = Convert.ToInt32(Session["cid"]);
            int jid = Convert.ToInt32(Session["jid"]);
            int uid = Convert.ToInt32(Session["uid"]);
            int count = Convert.ToInt32(dbobj.sp_IsApplied(uid, jid).FirstOrDefault());
            // IF ALREADY APPLIED
            if (count > 0)
            { 
                TempData["msg"] = "You have already applied for this job.";
            return RedirectToAction("Application_load", new { cid=cid, jid=jid });
            }
            if (ModelState.IsValid)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName); 
                    string folder = Server.MapPath("~/Resume");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fullPath = Path.Combine(folder, fname); 
                    file.SaveAs(fullPath);

                    clsobj.Resume = "~/Resume/" + fname;
                }
                DateTime CurrentDate = DateTime.Today;
                clsobj.AppDate=CurrentDate;
                clsobj.UserID=uid;
                clsobj.CompanyID = cid;
                int jobid = Convert.ToInt32(Session["jid"]);
                dbobj.sp_PostApplication(clsobj.UserID, jobid, clsobj.AppDate, clsobj.Resume, "Applied");
                TempData["msg"]= "Application Submitted Successfully!";
                return RedirectToAction("Application_load", new { cid=cid, jid = jid });
                
            }
            TempData["msg"] = "Something went wrong!";
            return RedirectToAction("Application_load", new { cid = cid, jid=jid });
        }  
    }
}