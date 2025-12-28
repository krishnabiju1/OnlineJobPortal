using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCPROJECT.Models
{
    public class CheckBoxListHelper
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool Ischecked { get; set; }
    }
    public class UserInsert
    {
        public List<CheckBoxListHelper> MyFavouriteQual { get; set; }
        public string[] selectedQual { get; set; }
        [Required(ErrorMessage = "enter the name")]
        public string name { set; get; }
        [Range(18, 50, ErrorMessage = "Enter the age")]
        public int age { set; get; }
        [Required(ErrorMessage = "enter the address")]
        public string address { set; get; }
        [EmailAddress(ErrorMessage = "enter avalid emailid")]
        public string mail { set; get; }
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter a valid number")]
        public string phone { set; get; }
        public string Gender { get; set; }
        public string Qual { get; set; }
        public int exp { get; set; }
        public string skills { get; set; }

        public string username { set; get; }
        public string pass { set; get; }
        [Compare("pass", ErrorMessage = "Password mismatch")]
        public string cpassword { set; get; }
        public string usermsg { set; get; }
    }
}