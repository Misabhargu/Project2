using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class JobController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: Job
        public ActionResult Job_Pageload()
        {
            return View();
        }
        public ActionResult Job_Click(Jobclass clsobj)
        {
            if(ModelState.IsValid)
            {
                int cpid = Convert.ToInt32(Session["uid"]);
                dbobj.sp_jobadd(cpid, clsobj.jobskill, clsobj.jobexp, clsobj.jobstatus, clsobj.lastdate, clsobj.loca, clsobj.sala);
                clsobj.jobmsg = "Successfully registered job";
                return View("Job_Pageload", clsobj);
            }
            else
            {
                return View("Job_Pageload", clsobj);
            }
        }
    }
}