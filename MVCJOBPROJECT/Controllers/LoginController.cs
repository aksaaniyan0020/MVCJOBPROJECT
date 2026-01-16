using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCJOBPROJECT.Models;

namespace MVCJOBPROJECT.Controllers
{
    public class LoginController : Controller
    {
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }

        public ActionResult UserHome()//user home page
        {
           
                var data = dbobj.sp_DisplayJobs().ToList();
                ViewBag.jobdetails = data;

                return View();
            
            //var jobs = dbobj.Job_Table.ToList();//to display jobs details in userhome page while user logined

            //return View(jobs);
            
        }
        public ActionResult AdminHome()//admin home page
        {
            return View();

        }
        public ActionResult Login_Click(LoginInsert clsobj)


        {


            
            if (ModelState.IsValid)
            {

                var val = dbobj.sp_LoginCountId(clsobj.Uname, clsobj.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_LoginId(clsobj.Uname, clsobj.password).FirstOrDefault();

                    Session["uid"] = uid;
                    var ltype = dbobj.sp_LoginType(clsobj.Uname, clsobj.password).FirstOrDefault();

                    if (ltype == "User")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (ltype == "Admin")
                    {
                        return RedirectToAction("AdminHome");
                    }
                }
                else
                {
                    ModelState.Clear();
                    clsobj.logmsg = "Invalid username and password....";
                    return View("Login_Pageload", clsobj);
                }

            }
            return View("Login_Pageload", clsobj);
         }
    }
}