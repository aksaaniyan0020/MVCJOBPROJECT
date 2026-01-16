using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCJOBPROJECT.Models
{
    public class LoginInsert
    {
        [Required(ErrorMessage = "Enter the username")]
        public string Uname { set; get; }

        [Required(ErrorMessage = "Enter the Password")]
        public string password { set; get; }
        public string logmsg { set; get; }
        public string logtype { set; get; }


    }
}