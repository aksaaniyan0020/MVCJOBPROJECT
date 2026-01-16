using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCJOBPROJECT.Models
{
    public class UserInsert
    {
        [Required(ErrorMessage = "Enter the name")]
        public string name { set; get; }

        [Required(ErrorMessage = "Enter the Address")]
        public string address { set; get; }


        [Range(18, 50, ErrorMessage = "Enter Age")]
        public int age { set; get; }


        [Required(ErrorMessage = "Enter the gender")]
        public string gender { set; get; }

        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { set; get; }

        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter Valid Number")]
        public string phone { set; get; }

        [Required(ErrorMessage = "Enter the Qualification")]
        public string qualification { set; get; }

        [Required(ErrorMessage = "Enter the Experience")]
        public int experience { set; get; }

        [Required(ErrorMessage = "Enter the Skills")]
        public string skills { set; get; }

        public string photo { set; get; }
        public string status { set; get; }
        public string username { set; get; }
        public string pass { set; get; }
        [Compare("pass", ErrorMessage = "Password mismatch")]

        public string cpassword { set; get; }
        public string usermsg { set; get; }
    }
}