using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class Jobclass
    {
        [Required(ErrorMessage ="Enter job skill")]
        public string jobskill { get; set; }
        [Required(ErrorMessage ="enter job experience")]
        public string jobexp { get; set; }
        [Required(ErrorMessage ="Give job current status")]
        public string jobstatus { get; set; }
        [Required(ErrorMessage ="Enter the last date of application")]
        public string lastdate { get; set; }
        [Required(ErrorMessage ="Give the location")]
        public string loca { get; set; }
        [Required(ErrorMessage ="Enter salary offered")]
        public string sala { get; set; }
        public string jobmsg { get; set; }
    }
}