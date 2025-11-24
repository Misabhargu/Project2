using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class UserRegController : Controller
    {
        Project2Entities dbobj = new Project2Entities();
        // GET: UserReg
        public ActionResult User_Pageload()
        {
            Userregis userobj = new Userregis();
            userobj.Myfavouritequali = getQualification();

            return View(userobj);
        }

        public List<CheckboxListHelper>getQualification()
        {
            List<CheckboxListHelper> sts = new List<CheckboxListHelper>()
            {
                new CheckboxListHelper {value="SSLC",text="SSLC",Ischecked=true},
                new CheckboxListHelper {value="PLUSTWO",text="PLUSTWO",Ischecked=false},
                new CheckboxListHelper {value="BCA",text="BCA",Ischecked=false},
                new CheckboxListHelper {value="MCA",text="MCA",Ischecked=false},
                new CheckboxListHelper {value="BTECH",text="BTECH",Ischecked=false},
                new CheckboxListHelper {value="MTECH",text="MTECH",Ischecked=false},
                new CheckboxListHelper {value="BSC IT",text="BSC IT",Ischecked=false},
            };
            return sts;
        }
        public ActionResult User_Click(Userregis clsobj,FormCollection form)
        {
            if(ModelState.IsValid)
            {
                var qualid = string.Join(",", clsobj.selectedq);
                clsobj.qualification = qualid;
                clsobj.Myfavouritequali = getQualification();

                var getmaxid = dbobj.sp_maxidLogin().FirstOrDefault();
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
                dbobj.sp_userreg(regid, clsobj.name, clsobj.age, clsobj.address, clsobj.phone, clsobj.email, clsobj.gender, clsobj.qualification, clsobj.experience, clsobj.skill);
                dbobj.sp_loginsert(regid, clsobj.username, clsobj.pass, "User");
                clsobj.usermsg = "Successfully Registered";
                return View("User_Pageload", clsobj);
            }
            else
            {
                clsobj.Myfavouritequali = getQualification();
            }
            return View("User_Pageload", clsobj);
        }
    }
}