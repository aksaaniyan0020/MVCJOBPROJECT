using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCJOBPROJECT.Models
{
    public class JobSearch
    {
        public JobSearch(){


        selectjob = new List<jobList>();
        insertise = new jobList();
       }


    public jobList insertise { set; get; }
    public List<jobList> selectjob { set; get; }
}

    public class jobList
    {
        public int Job_Id { set; get; }
        public int Company_Id { set; get; }
        public string Job_Title { set; get; }
        public string Job_Desc { set; get; }
        public string Job_Location { set; get; }
        public string Job_Exp { set; get; }
        public string Skills { set; get; }
        public string Qual { set; get; }
        public string Sal { set; get; }
        public int passyr { get; set; }
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }

        public string Jobstatus { get; set; }
        public string jobmsg { set; get; }
    }
}

