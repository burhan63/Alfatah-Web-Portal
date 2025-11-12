using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alfatah_Mart_Portal.Models
{
    public class mdlprducts
    {
        public String ID { get; set; }
        public String Product_Name { get; set; }
        public String Department_Id { get; set; }
        public String Department_Name { get; set; }
        public String Product_Price { get; set; }
        public HttpPostedFileBase Product_Image { get; set; }
        public String Product_Description { get; set; }
        public String Product_Status { get; set; }
        public String Quantity { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
        public String Mode { get; set; }
    }
}