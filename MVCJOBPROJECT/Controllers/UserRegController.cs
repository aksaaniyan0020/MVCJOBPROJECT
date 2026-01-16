using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCJOBPROJECT.Models;

namespace MVCJOBPROJECT.Controllers
{
    public class UserRegController : Controller
    {
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        // GET: UserReg
        public ActionResult User_Pageload()
        {
            return View();
        }
        public ActionResult User_Click(UserInsert clsobj,HttpPostedFileBase file)

        {

           // var errors = ModelState.Values.SelectMany(v => v.Errors);
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Photos");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\Photos", fname);
                    clsobj.photo = fullpath;
                }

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


                dbobj.sp_userReg(regid, clsobj.name, clsobj.address, clsobj.age, clsobj.gender, clsobj.email,clsobj.phone,clsobj.qualification,clsobj.experience,clsobj.skills,clsobj.photo,clsobj.status);
                dbobj.sp_loginsert(regid, clsobj.username, clsobj.pass, "User");
                clsobj.usermsg = "successfully inserted";
                return View("User_Pageload", clsobj);
            }
            return View("User_Pageload", clsobj);
        }
    }
}