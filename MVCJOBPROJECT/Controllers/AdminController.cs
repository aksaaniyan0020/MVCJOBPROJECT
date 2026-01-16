using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCJOBPROJECT.Models;

namespace MVCJOBPROJECT.Controllers
{
    public class AdminController : Controller
    {
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        // GET: Admin
        public ActionResult Admin_Pageload()
        {
            return View();
        }

        public ActionResult Admin_click(AdminInsert clsobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_adminReg(regid, clsobj.name, clsobj.address, clsobj.description,clsobj.email, clsobj.phone);
                Session["admid"] = regid;
                dbobj.sp_loginsert(regid, clsobj.username, clsobj.pass, "Admin");
                clsobj.adminmsg = "Successfully Inserted";
                return View("Admin_Pageload", clsobj);
            }
            return View("Admin_Pageload", clsobj);
        }
    }
}