using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;
using System.Data;
using System.Data.SqlClient;

namespace Project2.Controllers
{
    public class JoblistController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: Joblist
        public ActionResult Joblist_Pageload()
        {
            return View(getjoblist());
        }

        private Jobsearch getjoblist()
        {
            var joblists = new Jobsearch();
            var jobs = dbobj.sp_jobpost().ToList();
            foreach (var j in jobs)
            {
                var jobobj = new jobList
                {
                    Job_id = j.Job_ID,//property name=table name
                    Company_id = j.Comp_ID,
                    skill = j.Job_Skills,
                    exp = j.Job_Exp,
                    job_status = j.Job_Status,
                    date = j.Last_Date,
                    location = j.Location,
                    salary = j.Salary
                };
                joblists.selectjob.Add(jobobj);
            }
            return joblists;
        }

        [HttpPost]
        public ActionResult Joblist_Click(Jobsearch clsobj)
        {
            string qry = "";

            if (!string.IsNullOrWhiteSpace(clsobj.interse.exp))
                qry += " AND Job_Exp LIKE '%" + clsobj.interse.exp + "%'";

            if (!string.IsNullOrWhiteSpace(clsobj.interse.skill))
                qry += " AND Job_Skills LIKE '%" + clsobj.interse.skill + "%'";

            if (!string.IsNullOrWhiteSpace(clsobj.interse.location))
                qry += " AND Location LIKE '%" + clsobj.interse.location + "%'";

            return View("Joblist_Pageload", GetFilteredJobs(qry));
        }
        private Jobsearch GetFilteredJobs(string qry)
        {
            var joblist = new Jobsearch();
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importantdataconnection"].ToString()))
            {
                SqlCommand cmd = new SqlCommand("sp_Jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    var jobcls = new jobList
                    {
                        Job_id = Convert.ToInt32(dr["Job_ID"]),
                        Company_id = Convert.ToInt32(dr["Comp_ID"]),
                        skill = dr["Job_Skills"].ToString(),
                        exp = dr["Job_Exp"].ToString(),
                        job_status = dr["Job_Status"].ToString(),
                        date = dr["Last_Date"].ToString(),
                        location = dr["Location"].ToString(),
                        salary =dr["Salary"].ToString()
                    };
                    joblist.selectjob.Add(jobcls);
                }
                con.Close();
            }
            return joblist;
        }
    }
}