using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCJOBPROJECT.Models;

namespace MVCJOBPROJECT.Controllers
{
    public class AddJobController : Controller
    {
        // GET: AddJob
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        public ActionResult AddJob_Pageload()
        {
            List<jobclass> joblist = new List<jobclass>//list undakki stlist... clstype list
            {
                new jobclass{QId=1,QName="BCA"},
                 new jobclass{QId=2,QName="BTECH"},
                  new jobclass{QId=1,QName="MCA"},
            };
            ViewBag.Selqual = new SelectList(joblist, "QId", "QName");//viewbaginu obj create aaki

            AddJob job = new AddJob();//create obj for model

            job.MySkills = getskillsData();


            return View(job);
        }


        public List<CheckBoxListHelper> getskillsData()
        {

            List<CheckBoxListHelper> sts = new List<CheckBoxListHelper>()//values to checkbox
             {
                    new CheckBoxListHelper {Value="Angular",Text="Angular",IsChecked=true},
                   new CheckBoxListHelper {Value="HTML",Text="HTML",IsChecked=false},
                   new CheckBoxListHelper { Value = "Javascript", Text = "Javascript", IsChecked = false },
                   new CheckBoxListHelper { Value = "CSS", Text = "CSS", IsChecked = false },
                   new CheckBoxListHelper { Value = "ASP.NET", Text = "ASP.NET", IsChecked = false },

             };


            return sts;
        }

        public ActionResult AddJob_click(AddJob clsobj,FormCollection form)
        {

           /* var errors = ModelState.Values.SelectMany(v => v.Errors);*///error checking code
            if (ModelState.IsValid)
            {
               

                List<jobclass> joblist = new List<jobclass>//list undakki stlist... clstype list
                 {
                new jobclass{QId=1,QName="BCA"},
                 new jobclass{QId=2,QName="BTECH"},
                  new jobclass{QId=1,QName="MCA"},
                  };
                ViewBag.Selqual = new SelectList(joblist, "QId", "QName");//viewbaginu obj create aaki

                int selectedId = Convert.ToInt32(form["qualid"]);//Read selected value from the form
                jobclass selecteditem = joblist.FirstOrDefault(c => c.QId == selectedId);//Find the selected item from list
                clsobj.QId = selecteditem.QId;//value set to property......Assign values to another object
                clsobj.QName = selecteditem.QName;


                var quid = string.Join(",", clsobj.selectedskill); //Takes multiple values. Joins them into one string .Puts the separator between values
                clsobj.Skills = quid;//set
                clsobj.MySkills = getskillsData();//get ...property once set cheytha value get cheythu kazhinjal property null aakum athine veendum apo value set aakanam

                int companyid = Convert.ToInt32(Session["uid"]);
                dbobj.sp_jobadd(companyid, clsobj.Title, clsobj.Desc, clsobj.Location,clsobj.Exp, clsobj.Skills,
                    clsobj.QName,clsobj.Sal, clsobj.passyr,Convert.ToDateTime("2025-11-16"), Convert.ToDateTime("2025-12-16"),"Active");

                clsobj.jobmsg = "Succesfully Inserted";
                return View("AddJob_Pageload", clsobj);

            }

            else
            {
                List<jobclass> joblist = new List<jobclass>
                {
                    new jobclass{QId=1,QName="BCA"},
                 new jobclass{QId=2,QName="BTECH"},
                  new jobclass{QId=1,QName="MCA"},

                };

                ViewBag.Selqual = new SelectList(joblist, "QId", "QName");
                clsobj.MySkills = getskillsData();
                return View("AddJob_Pageload", clsobj);
            }

        }
    }
}