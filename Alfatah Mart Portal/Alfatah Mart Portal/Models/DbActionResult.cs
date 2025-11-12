using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alfatah_Mart_Portal.Models
{
    public class DbActionResult
    {
        public string Message { get; set; }
        public string ErrorMessage { get; set; }
        public bool Action { get; set; }
        public string ReturnValue { get; set; }
        public object Value { get; set; }
    }
}