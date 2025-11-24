using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class LoginController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: Login
        public ActionResult Log_Pageload()
        {
            return View();
        }
        public ActionResult User_Home()
        {
            return View();
        }
        public ActionResult Company_Home()
        {
            return View();
        }
        public ActionResult Login_Click(Loginclass clsobj)
        {
            if(ModelState.IsValid)
            {
                var v = dbobj.sp_logincountID(clsobj.logname, clsobj.logpass).FirstOrDefault();
                if(v==1)
                {
                    var uid = dbobj.sp_loginId(clsobj.logname, clsobj.logpass).FirstOrDefault();
                    Session["uid"] = uid;

                    var vall = dbobj.sp_loginType(clsobj.logname, clsobj.logpass).FirstOrDefault();
                    if(vall=="User")
                    {
                        return RedirectToAction("User_Home");
                    }
                    else if(vall=="Company")
                    {
                        return RedirectToAction("Company_Home");
                    }    
                }
                else
                {
                    ModelState.Clear();
                    clsobj.msg = "Invalid Username and Password.....";
                    return View("Log_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.msg = "Invalid Login....";
                return View("Log_Pageload", clsobj);
            }
            return View("Log_Pageload", clsobj);
        }
    }
}