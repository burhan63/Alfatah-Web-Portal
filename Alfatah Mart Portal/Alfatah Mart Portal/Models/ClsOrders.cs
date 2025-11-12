using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using TMS_NEW.Models;

namespace Alfatah_Mart_Portal.Models
{
    public class ClsOrders
    {
        public DataTable GetPendingOrdersDetails(string DateFrom, string DateTo)
        {
            var dbHelper = new DbHelper();
            DataTable dt;
            string Strsql = $@"
SET ARITHABORT ON;
        SELECT 
    o.order_no,
     MAX(o.location)location,
    -- Product Names
    STUFF((
        SELECT ', ' + o2.Product_name
        FROM app_orders o2
        WHERE o2.order_no = o.order_no
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS ProductNames,

    -- Product Prices
   	MAX(o.total_price)  AS ProductPrices,

    -- Product Images
    STUFF((
        SELECT ',' + o2.product_image
        FROM app_orders o2
        WHERE o2.order_no = o.order_no
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS ProductImages,

    CONVERT(DATE, MIN(o.ent_date)) AS ent_date,
    MAX(o.user_name) AS user_name,
    MAX(o.status) AS status

FROM app_orders o
WHERE status = 'Pending'
  AND ent_date BETWEEN CONVERT(DATE, '{DateFrom}', 113) AND CONVERT(DATE, '{DateTo}', 113)
GROUP BY o.order_no
ORDER BY o.order_no asc;
";

            dt = dbHelper.ExecQueryReturnTable(Strsql, CommandType.Text);
            return dt;
        }



        public DataTable GetDeliveredOrdersDetails(string DateFrom, string DateTo)
        {
            var dbHelper = new DbHelper();
            DataTable dt;
            string Strsql = $@"
                            SET ARITHABORT ON;
                            SELECT 
                                o.order_no,
 MAX(o.location)location,
                                -- Product Names concatenated
                                STUFF((
                                    SELECT ', ' + o2.Product_name
                                    FROM app_orders o2
                                    WHERE o2.order_no = o.order_no
                                    FOR XML PATH(''), TYPE
                                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS ProductNames,

                                -- Product Prices concatenated
                                  	MAX(o.total_price)  AS ProductPrices,

                                -- Product Images concatenated
                                STUFF((
                                    SELECT ',' + o2.product_image
                                    FROM app_orders o2
                                    WHERE o2.order_no = o.order_no
                                    FOR XML PATH(''), TYPE
                                ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS ProductImages,

                                CONVERT(DATE, MIN(o.ent_date)) AS ent_date,
                                MAX(o.user_name) AS user_name,
                                MAX(o.status) AS status

                            FROM app_orders o
                            WHERE status = 'Delivered'
                              AND ent_date BETWEEN CONVERT(DATE, '{DateFrom}', 113) AND CONVERT(DATE, '{DateTo}', 113)
                            GROUP BY o.order_no
                            ORDER BY o.order_no DESC;
                            ";

            dt = dbHelper.ExecQueryReturnTable(Strsql, CommandType.Text);
            return dt;
        }


        public DbActionResult UpdateStatus(mdlOrders md)
        {
            //var dbhepler = new DbHelper();
            //var dbar = new DbActionResult();
            //String StrSql = "update app_orders set status = 'Delivered' where id = '"+md.assignlist+"'";
            //dbar = dbhepler.SaveChangesWithoutPara(StrSql, CommandType.Text);
            //return dbar;
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();

            if (md.assignlist.Count > 0)
            {
                foreach (var item in md.assignlist)
                {
                    // Assuming item.id is the order ID (int)
                    String StrSql = $"update app_orders set status = 'Delivered' where order_no = {item.G_id}";
                    dbar = dbhelper.SaveChangesWithoutPara(StrSql, CommandType.Text);
                }
            }

            return dbar;
        }


        public DataTable GetPricesByProductNames(List<string> productNames)
        {
            var dbHelper = new DbHelper();
            DataTable dt;

            // Escape single quotes and join product names for IN clause
            string namesInClause = string.Join(",", productNames
                .Select(p => $"'{p.Replace("'", "''")}'"));  // Escape single quotes for SQL

            string query = $"SELECT Item_Name, RetailPrice2 FROM ItemSetup WHERE Item_Name IN ({namesInClause})";

            dt = dbHelper.ExecQueryReturnTable(query, CommandType.Text);
            return dt;
        }


        public DataTable GetImagesByProductNames(List<string> productNames)
        {
            var dbHelper = new DbHelper();
            DataTable dt;

            // Escape single quotes and join product names for IN clause
            string namesInClause = string.Join(",", productNames
                .Select(p => $"'{p.Replace("'", "''")}'"));  // Escape single quotes for SQL

            string query = $"SELECT Item_Name, item_image FROM ItemSetup WHERE Item_Name IN ({namesInClause})";

            dt = dbHelper.ExecQueryReturnTable(query, CommandType.Text);
            return dt;
        }


        public DataTable EditOrder(string ORDER_NO)
        {
            DataTable dt;
            var dbhelper = new DbHelper();
            var dbar = new DbActionResult();
            String StrSQL = "";
            StrSQL = "select ap.product_name, ap.product_price,ap.status , ap.product_image from app_orders ap where ap.order_no = '"+ ORDER_NO + "'";
            dt = dbhelper.ExecQueryReturnTable(StrSQL, CommandType.Text);
            return dt;
        }

        public DataTable GetProductName()
        {
            DataTable dt;
            var dbar = new DbActionResult();
            var db = new DbHelper();
            String Strsql = "select item_code, item_name from ItemSetup";
            dt = db.ExecQueryReturnTable(Strsql, CommandType.Text);
            return dt;
        }



        public DataTable GetProductImages(string ORDER_NO)
        {
            DataTable dt;
            var dbar = new DbActionResult();
            var db = new DbHelper();
            String Strsql = "select item_code, item_image from ItemSetup inner join app_orders on Item_Name = product_name where order_no = '"+ ORDER_NO + "' ";
            dt = db.ExecQueryReturnTable(Strsql, CommandType.Text);
            return dt;
        }

        public DataTable GetProductPrice(String ORDER_NO)
        {
            DataTable dt;
            var dbar = new DbActionResult();
            var db = new DbHelper();
            String Strsql = "";
            Strsql = "SELECT PP.Item_Name, PP.RetailPrice2 FROM ItemSetup PP INNER JOIN app_orders AP ";
            Strsql += " ON PP.Item_Name = AP.product_name AND AP.order_NO = '" + ORDER_NO + "'";
            dt = db.ExecQueryReturnTable(Strsql, CommandType.Text);
            return dt;
        }

        public DbActionResult UpdateOrderDetails(string ORDER_NO, mdlOrders md)
        {
            var dbar = new DbActionResult();
            var db = new DbHelper();
            String Strsql = "";
            Strsql = "Update app_orders set product_name = '"+md.Product_Name+"', product_price = '"+md.Product_Price+"', product_image = '"+md.Product_Image+"' where order_no = '" + ORDER_NO + "'";
            dbar = db.SaveChangesWithoutPara(Strsql, CommandType.Text);
            return dbar;
        }
    }
}