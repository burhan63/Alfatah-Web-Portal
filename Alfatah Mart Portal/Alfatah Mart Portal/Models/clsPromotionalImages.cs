using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using TMS_NEW.Models;

namespace Alfatah_Mart_Portal.Models
{
    public class clsPromotionalImages
    {
        public DataTable LoadProductDetails()
        {
            DataTable dt = new DataTable();
            var dbHelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "select * from promotions_images";
         
            dt = dbHelper.ExecQueryReturnTable(StrSql, CommandType.Text);
            return dt;
        }



        //public DbActionResult SaveProductDetails(mdlpromotionimages md)
        //{
        //    DataTable dt = new DataTable();
        //    var dbhelper = new DbHelper();
        //    var dbar = new DbActionResult();
        //    String StrSql = "";




        //        if (md.Mode == "Save")
        //        {

        //            StrSql += "insert into promotions_images(  is_active) ";
        //            StrSql += " values";
        //            StrSql += " ('" + md.Product_Status + "')";
        //            dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
        //        }

        //        else
        //        {
        //            StrSql += "Update itemsetup set is_active = '" + md.Product_Status + "' where id = '" + md.Id + "'";
        //            dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
        //        }






        //    return dbar;
        //}



        public DataTable EditProductDetails(String ID)
        {
            DataTable dt;
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
            StrSql += "SELECT *";
            StrSql += " FROM promotions_images IG  ";
            StrSql += "  where IG.ID = '" + ID + "' ";
            dt = dbhelper.ExecQueryReturnTable(StrSql, CommandType.Text);
            return dt;
        }


        public DbActionResult DeletePrductDetails(String ID)
        {
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
            StrSql += "DELETE FROM promotions_images where ID = '" + ID + "'";
            dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
            return dbar;
        }


    }
}