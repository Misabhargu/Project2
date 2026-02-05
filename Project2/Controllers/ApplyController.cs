using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class ApplyController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: Apply

        public ActionResult Apply_Pageload(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["jid"] = jid;
            TempData["Jid"] = jid;
            int userid = Convert.ToInt32(Session["uid"]);
            int jobid = Convert.ToInt32(Session["jid"]);
            var i = dbobj.sp_countapp(userid, jobid).FirstOrDefault();
            if (i == 1)
            {
                TempData["msg1"] = "Your application for this job is already on record";
                return RedirectToAction("Joblist_Pageload", "Joblist");
            }
            return View();
        }

        public ActionResult application_click(Applicationcls clsobj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);//save 
                    var fullpath = Path.Combine("~/Resume", fname);
                    clsobj.CV = fullpath;
                }
                DateTime cdate = DateTime.Today;
                string App_date = Convert.ToString(cdate);
                clsobj.App_Date = App_date;
                clsobj.user_id = Convert.ToInt32(Session["uid"]);
                clsobj.comp_id = Convert.ToInt32(TempData["cid"]);
                clsobj.Job_id = Convert.ToInt32(Session["jid"]);
                dbobj.sp_applicationposting(clsobj.user_id, clsobj.comp_id, clsobj.Job_id, clsobj.CV, clsobj.App_Date, "apply");
                return RedirectToAction("Joblist_Pageload", "Joblist");
            }
            return View("Apply_Pageload", clsobj);
        }

    }
}
