using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class Loginclass
    {
        [Required(ErrorMessage ="Enter the username")]
        public string logname { get; set; }
        [Required(ErrorMessage ="Enter your password")]
        public string logpass { get; set; }
        public string msg { get; set; }
        public string logtype { get; set; }
    }
}