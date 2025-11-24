using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class CompanyRegController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: CompanyReg
        public ActionResult Comp_Pageload()
        {
            return View();
        }

        public ActionResult Comp_Click(Companyreg clsobj)
        {
            if(ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_maxidLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if(mid==0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_companyreg(regid, clsobj.cname, clsobj.caddress, clsobj.cphone, clsobj.cwebaddress, clsobj.cdesc);
                dbobj.sp_loginsert(regid, clsobj.username, clsobj.password, "Company");
                clsobj.compmsg = "Successfully Registered";
                return View("Comp_Pageload", clsobj);
            }
            return View("Comp_Pageload", clsobj);
        }
    }
}