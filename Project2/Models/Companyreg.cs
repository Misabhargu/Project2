using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class Companyreg
    {
        [Required(ErrorMessage ="Enter the Name")]
        public string cname { get; set; }
        [Required(ErrorMessage ="Enter the Address")]
        public string caddress { get; set; }
        [Required(ErrorMessage ="Enter the Phone")]
        [RegularExpression(@"^(\d{10})$",ErrorMessage ="Enter valid phone number")]
        public string cphone { get; set; }
        [Required(ErrorMessage ="Enter website address")]
        public string cwebaddress { get; set; }
        [Required(ErrorMessage ="Enter company description")]
        public string cdesc { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password mismatch")]
        public string cpassword { get; set; }
        public string compmsg { get; set; }
    }
}