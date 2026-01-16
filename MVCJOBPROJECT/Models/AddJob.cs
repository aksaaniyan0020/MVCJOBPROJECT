using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace MVCJOBPROJECT.Models
{

    public class CheckBoxListHelper//checkboxil set aakan
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }//checkbox checked aano allayo
    }
    public class jobclass//jobclass is a model class....dropdown stateil value set aakan...dropdownil 2 values aanu id name
    {
        public int QId { get; set; }//this is property of this cls
        public string QName { get; set; }
    }
    public class AddJob
    {
       

        public List<CheckBoxListHelper> MySkills { get; set; }//checkbox listilekk value kodukkan list use aaki
        public string[] selectedskill { get; set; }//oru string ilekk selected qualification eduthu vekkunnu


        public int QId { get; set; }
        public string QName { get; set; }

        [Required(ErrorMessage = "Enter the Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Enter the Description")]
        public string Desc { get; set; }

        [Required(ErrorMessage = "Enter the Location")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Enter the experience")]
        public string Exp { get; set; }

      //  [Required(ErrorMessage = "Enter the Skills")]
        public string Skills { get; set; }

        //[Required(ErrorMessage = "Enter the Qualification")]
        public string Qual { get; set; }
        public string Sal { get; set; }
        [Required(ErrorMessage = "Enter the passout Year")]
        public int passyr { get; set; }

        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }

        public string Jobstatus { get; set; }
        public string jobmsg { set; get; }
        public List<CheckBoxListHelper> Qualification { get; internal set; }
    }
}