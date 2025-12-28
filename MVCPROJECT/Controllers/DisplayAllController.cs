using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using MVCPROJECT.Models;
using System.Configuration;

namespace MVCPROJECT.Controllers
{
    public class DisplayAllController : Controller
    {
        MVCPROJECTEntities dbobj = new MVCPROJECTEntities();
        // GET: DisplayAll
        public ActionResult Display_Pageload()
        {
            var data = dbobj.sp_SelectAll().ToList();
            JobSearch js = new JobSearch();
            foreach (var d in data)
            {
                js.selectjob.Add(new jobList
                {
                    JobId = d.Job_Id,
                    Companyid = d.CompanyId,
                    JobTitle = d.Job_Title,
                    JobDescription = d.Job_Description,
                    Experience = d.Experience,
                    Skill = d.Skill,
                    EndDate = d.Enddate,
                    Location = d.Job_Location,
                    Qualification=d.Qual
                });
            }

            js.insertise = new jobList();

            return View(js);

            //ViewBag.userdetails = data;
            //return View();
        }
        public ActionResult searchjob_click(JobSearch clsobj)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(clsobj.insertise.Experience))
            {
                qry += " and Experience like '%" + clsobj.insertise.Experience + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertise.Skill))
            {
                qry += " and Skill like '%" + clsobj.insertise.Skill + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertise.Location))
            {
                qry += " and Job_Location like '%" + clsobj.insertise.Location + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertise.Qualification))
            {
                qry += " and Qual like '%" + clsobj.insertise.Qualification + "%'";
            }
            return View("Display_Pageload", getdata(clsobj, qry));
        }
        private JobSearch getdata(JobSearch clsobj, string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Jobsearch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new JobSearch();
                while (dr.Read())
                {
                    var jobcls = new jobList();
                    jobcls.JobId = Convert.ToInt32(dr["Job_Id"].ToString());
                    jobcls.Companyid = Convert.ToInt32(dr["CompanyId"].ToString());
                    jobcls.JobTitle = dr["Job_Title"].ToString();
                    jobcls.JobDescription = dr["Job_Description"].ToString();
                    jobcls.Experience = dr["Experience"].ToString();
                    jobcls.Skill = dr["Skill"].ToString();
                    jobcls.EndDate = Convert.ToDateTime(dr["Enddate"].ToString());
                    jobcls.Location = dr["Job_Location"].ToString();
                    jobcls.Qualification = dr["Qual"].ToString();

                    joblist.selectjob.Add(jobcls);
                }
                con.Close();
                return joblist;
            }
        }
    }
}