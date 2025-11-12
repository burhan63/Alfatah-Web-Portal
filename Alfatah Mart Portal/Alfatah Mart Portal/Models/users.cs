using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Alfatah_Mart_Portal.Models
{
    public class ClsUser
    {
        [Required(ErrorMessage = "User Name is Required")]
        public string User_Name { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
        public string USER_CD { get; set; }
        public string Branch_Code { get; set; }
        public string Branch_Name { get; set; }
        public string Business_Center_Code { get; set; }
        public string Class_Code { get; set; }
        public string Department_Code { get; set; }
        public string Email { get; set; }
        public string Agent_Code { get; set; }
        public string Designation { get; set; }
        public string Mobile_no { get; set; }
        public string email_address { get; set; }
        public string user_category { get; set; }
        public string Travel_Agent_Code { get; set; }
        public string Travel_Client_Code { get; set; }
        public string Parent_User { get; set; }
        public string parttaker_code { get; set; }
        public string Is_Active { get; set; }
        public string Mode { get; set; }
        public string Cost_Code { get; set; }
        public string Cost_Name { get; set; }
        public string LINE_MANAGER { get; set; }
        public string LM_EMAIL { get; set; }
        public string IS_HEAD { get; set; }
        public string UMS_TYPE { get; set; }
        public string TYPE { get; set; }
        public string Parent_Code { get; set; }
        public string IS_LEAD_TRANSFERABLE { get; set; }
        public string LOCK_USER { get; set; }
        public string LAST_PASS_DATE { get; set; }
   
    }
   
}