using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class CheckboxListHelper
    {
        public string value { get; set; }
        public string text { get; set; }
        public bool Ischecked { get; set; }
    }
    public class Userregis
    {
        public List<CheckboxListHelper> Myfavouritequali { get; set; }
        public string[] selectedq { get; set; }
        [Required(ErrorMessage = "Enter the name")]
        public string name { get; set; }
        [Range(18, 50, ErrorMessage = "Enter the age")]
        public int age { get; set; }
        [Required(ErrorMessage = "Enter the address")]
        public string address { get; set; }
        [Required(ErrorMessage = "Enter the Phone")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid phone number")]
        public string phone { get; set; }
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string email { get; set; }
        
        public string gender { get; set; }
        //[Required(ErrorMessage = "Enter qualification")]
        public string qualification { get; set; }
        [Required(ErrorMessage = "Enter your experience")]

        public string experience { get; set; }
        [Required(ErrorMessage = "Enter your skills")]
        public string skill { get; set; }
        public string username { get; set; }
        public string pass { get; set; }
        [Compare("pass", ErrorMessage = "Password is not matching")]
        public string cpassword { get; set; }
        public string usermsg { get; set; }
        
        
    }
}