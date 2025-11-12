using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TMS_NEW.Models;

namespace Alfatah_Mart_Portal.Models
{
    public class Clsproducts
    {
        public DataTable GetDepartment(String calltype)
        {
            DataTable dt;
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String Query = "";
            Query = "select DepartmentCode, DepartmentName from DepartmentSetup";
          //  Query += " union all ";
          //  Query += " select  categoryCode DepartmentCode, CategoryName DepartmentName  from [dbo].[CategorySetup] ";
            dt = dbhelper.ExecQueryReturnTablePharmacy(Query, CommandType.Text);
            return dt;
        }

        public DbActionResult SaveProductDetails(mdlprducts md)
        {
            DataTable dt = new DataTable();
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
   
            StrSql = "select DepartmentCode, DepartmentName from DepartmentSetup where DepartmentCode = '"+md.Department_Id+ "' and DepartmentName = '"+md.Department_Name+"'";
            dt = dbhelper.ExecQueryReturnTable(StrSql, CommandType.Text);

            if (dt.Rows.Count > 0)
            {
                if (md.Mode == "Save")
                {

                    StrSql += "insert into itemsetup(CBarCode,Item_code,Item_Name, DepartmentCode,RetailPrice,UnitQty,Active,Description) ";
                    StrSql += " values";
                    StrSql += " ('1',NEWID(),'" + md.Product_Name + "', '" + md.Department_Id + "', '" + md.Product_Price + "','" + md.Quantity + "', '" + md.Product_Status + "', '" + md.Product_Description + "')";
                    dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
                }

                else
                {
                    StrSql += "Update itemsetup set Item_Name = '" + md.Product_Name + "', DepartmentCode = '" + md.Department_Id + "',RetailPrice = '" + md.Product_Price + "',UnitQty = '" + md.Product_Price + "',Active = '" + md.Product_Status + "',Description= '" + md.Product_Description + "' where ID = '"+md.ID+"'";
                    dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
                }
            }
            else
            {
                if (md.Mode == "Save")
                {

                    StrSql += "insert into itemsetup(CBarCode,Item_code,Item_Name, DepartmentCode,RetailPrice,UnitQty,Active,Description) ";
                    StrSql += " values";
                    StrSql += " ('1',NEWID(),'" + md.Product_Name + "', '" + md.Department_Id + "', '" + md.Product_Price + "','" + md.Quantity + "', '" + md.Product_Status + "', '" + md.Product_Description + "')";
                    dbar = dbhelper.SaveChangesWithoutParaPharmacy(StrSql, CommandType.Text);
                }
                
                else
                {
                    StrSql += "Update itemsetup set Item_Name = '" + md.Product_Name + "', DepartmentCode = '" + md.Department_Id + "',RetailPrice = '" + md.Product_Price + "',UnitQty = '"+md.Product_Price+"',Active = '"+md.Product_Status+"',Description= '"+md.Product_Description+ "' where ID = '" + md.ID + "'";
                    dbar = dbhelper.SaveChangesWithoutParaPharmacy(StrSql, CommandType.Text);
                }
            }
                
                
            
          
            return dbar;
        }

        public DataTable LoadProductDetails()
        {
            DataTable dt = new DataTable();
            var dbHelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
            StrSql += "SELECT ID,IG.Item_Name,DS.DepartmentName,IG.RetailPrice,UnitQty,IG.Active,IG.Description, IG.item_image ";
            StrSql += " FROM ItemSetup IG ";
            StrSql += " INNER JOIN DepartmentSetup DS ON IG.DepartmentCode = DS.DepartmentCode ";
            dt = dbHelper.ExecQueryReturnTable(StrSql, CommandType.Text);
            return dt;
        }

        public DataTable EditProductDetails(String ID)
        {
            DataTable dt;
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
            StrSql += "SELECT IG.Item_Name,DS.DepartmentCode,DS.DepartmentName,IG.RetailPrice,IG.UnitQty,IG.Active,IG.Description, IG.item_image ";
            StrSql += " FROM ItemSetup IG  ";
            StrSql += " INNER JOIN DepartmentSetup DS ON IG.DepartmentCode = DS.DepartmentCode where IG.ID = '"+ID+"' ";
            dt = dbhelper.ExecQueryReturnTable(StrSql, CommandType.Text);
            return dt;
        }


        public DbActionResult DeletePrductDetails(String ID)
        {
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSql = "";
            StrSql += "DELETE FROM ItemSetup where ID = '" + ID + "'";
            dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
            return dbar;
        }


    }
}