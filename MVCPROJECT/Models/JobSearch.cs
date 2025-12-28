using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class JobSearch
    {
        public JobSearch()
        {
            selectjob = new List<jobList>();
            insertise = new jobList();
        }
        public jobList insertise { set; get; }
        public List<jobList> selectjob { set; get; }
    }
    public class jobList
    {
        public int JobId { set; get; }
        public int Companyid { set; get; }
        public string JobTitle { set; get; }
        public string JobDescription { set; get; }
        public string Experience { set; get; }
        public string Skill { set; get; }
        public System.DateTime EndDate { set; get; }
        public string Location { set; get; }
        public string Qualification { set; get; }
        public string JobStatus { set; get; }
        public int jobtype_id { set; get; }
        public string jobtype_name { set; get; }
    }
}