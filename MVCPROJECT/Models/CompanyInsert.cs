using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class CompanyInsert
    {
        public string name { set; get; }
        [EmailAddress(ErrorMessage = "enter avalid emailid")]
        public string email { set; get; }
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter a valid number")]
        public string phone { set; get; }
        public string location { set; get; }
        public string username { set; get; }
        public string pass { set; get; }
        [Compare("pass", ErrorMessage = "Password mismatch")]
        public string cpassword { set; get; }
        public string companymsg { set; get; }
    }
}