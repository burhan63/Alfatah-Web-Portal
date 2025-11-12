using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alfatah_Mart_Portal.Models
{
    public class mdlOrders
    {
        public String ID { get; set; }
       // public String Product_Name { get; set; }
        //public String Product_Image { get; set; }
        public List<string> Product_Image { get; set; }
        public List<string> Product_Name { get; set; }
        public List<string> Product_Price { get; set; }
        public String Ent_Date { get; set; }
        public String User_Name { get; set; }
        public String Status { get; set; }
        public String Order_No { get; set; }

        public List<assignlist> assignlist {get; set; }



    }

public class assignlist
{

    public string G_id { get; set; }
   // public string G_Assign_id { get; set; }

   
}
}