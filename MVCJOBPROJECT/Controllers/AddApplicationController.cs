using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data.SqlClient;
using MVCJOBPROJECT.Models;

namespace MVCJOBPROJECT.Controllers
{
    public class AddApplicationController : Controller
    {
        // GET: AddApplication
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        public ActionResult Application_load(int cid, int jid)
        {
            Session["cid"] = cid;
            Session["jid"] = jid;
            TempData["jid"] = jid;
            var getdata = dbobj.sp_LoadJobApplicationPage(jid, cid).FirstOrDefault();
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            return View(new AddJob
            {
                Title=getdata.Job_Title,
                Skills=getdata.Skills,
                Exp=getdata.Job_Exp,
                Enddate=getdata.End_Date,
                Location=getdata.Job_Location,
                Sal=getdata.Sal

            });




        }


        public ActionResult Application_Click(HttpPostedFileBase file,Applicationcls clsobj)
        {
            int cid = Convert.ToInt32(Session["cid"]);
            int jid = Convert.ToInt32(Session["jid"]);
            int uid = Convert.ToInt32(Session["jid"]);
            int count=Convert.ToInt32(dbobj.sp_IsApplied(uid,jid).FirstOrDefault());
          
            if(count > 0)
            {
                TempData["msg"] = "You have already applied for this job";
                return RedirectToAction("Application_load", new { cid = cid, jid = jid });

            }
            if (ModelState.IsValid)
            {
                if(file !=null && file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    string folder = Server.MapPath("~/Resume");
                    if (Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
                    string fullpath = Path.Combine(folder, fname);
                    file.SaveAs(fullpath);
                    clsobj.Resume = "~/Resume/" + fname;

                }
                DateTime CurrentDate = DateTime.Today;
                clsobj.AppDate = CurrentDate;
                clsobj.UserID = uid;
                int jobid = Convert.ToInt32(Session["jid"]);
                dbobj.sp_PostApplication(clsobj.UserID, jobid, clsobj.AppDate, clsobj.Resume, "Applied");
                TempData["msg"] = "Application Submitted Successfully";
                return RedirectToAction("Application_load", new { cid = cid, jid = jid });

            }
            TempData["msg"] = "Something Went Wrong";
            return RedirectToAction("Application_load", new { cid = cid, jid = jid });
        }
    }
}