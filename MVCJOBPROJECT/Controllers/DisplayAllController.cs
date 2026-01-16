using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCJOBPROJECT.Models;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace MVCJOBPROJECT.Controllers
   
{
    public class DisplayAllController : Controller
    {
        // GET: DisplayAll
        MVCJOBPROJECTEntities dbobj = new MVCJOBPROJECTEntities();
        public ActionResult Display_Pageload()

        {


            var data = dbobj.sp_DisplayJobs().ToList();
            JobSearch js = new JobSearch();
            foreach (var d in data)
            {
                js.selectjob.Add(new jobList
                {
                    Job_Id = d.Job_Id,
                    Company_Id = d.Company_Id,
                    Job_Title = d.Job_Title,
                    Job_Desc= d.Job_Desc,
                     Job_Exp= d.Job_Exp,
                    Skills = d.Skills,
                    Enddate = d.End_Date,
                    Job_Location = d.Job_Location
                });
            }

            js.insertise = new jobList();

            return View(js);
        }
            public ActionResult searchjob_click(JobSearch clsobj)
            {
                string qry = "";
                if (!string.IsNullOrWhiteSpace(clsobj.insertise.Job_Exp))
                {
                    qry += " and Job_Exp like '%" + clsobj.insertise.Job_Exp + "%'";
                }
                if (!string.IsNullOrWhiteSpace(clsobj.insertise.Skills))
                {
                    qry += " and Skills like '%" + clsobj.insertise.Skills + "%'";
                }
                if (!string.IsNullOrWhiteSpace(clsobj.insertise.Job_Location))
                {
                    qry += " and Job_Location like '%" + clsobj.insertise.Job_Location + "%'";
                }
            if (!string.IsNullOrWhiteSpace(clsobj.insertise.Job_Location))
            {
                qry += " and Qual like '%" + clsobj.insertise.Qual + "%'";
            }
            return View("Display_Pageload", getdata(clsobj, qry));
            }
            private JobSearch getdata(JobSearch clsobj, string qry)
            {
         
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
                {

                SqlCommand cmd = new SqlCommand("sp_jobsearches", con); 
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@qry", qry);
                    con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
               

                var joblist = new JobSearch();
                    while (dr.Read())
                    {
                        var jobcls = new jobList();
                        jobcls.Job_Id = Convert.ToInt32(dr["Job_Id"].ToString());
                        jobcls.Company_Id = Convert.ToInt32(dr["Company_Id"].ToString());
                        jobcls.Job_Title = dr["Job_Title"].ToString();
                        jobcls.Job_Desc = dr["Job_Desc"].ToString();
                        jobcls.Job_Exp = dr["Job_Exp"].ToString();
                        jobcls.Skills = dr["Skills"].ToString();
                        jobcls.Enddate = Convert.ToDateTime(dr["End_Date"].ToString());
                        jobcls.Job_Location = dr["Job_Location"].ToString();

                        joblist.selectjob.Add(jobcls);
                    }
                    con.Close();
                    return joblist;
                }
            }
        }
    }
