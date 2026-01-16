using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCJOBPROJECT.Models
{
    public class Applicationcls
    {
        [Required]
        public int UserID { get; set; }
        [Required]
        public int JobID { get; set; }
        public int CompanyID { get; set; }
        public DateTime AppDate { get; set; }
        public string Resume { get; set; }
        public string Status { get; set; }
        public string msg { get; set; }
    }
}