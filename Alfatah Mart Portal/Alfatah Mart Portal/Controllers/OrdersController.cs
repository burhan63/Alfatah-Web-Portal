using Alfatah_Mart_Portal.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Alfatah_Mart_Portal.Controllers
{
    public class OrdersController : Controller
    {
        // GET: Orders
        public ActionResult Orders(string ORDER_NO = "")
        {
            
            ClsOrders co = new ClsOrders();
           
            TempData["GetProductName"] = DataHelper.DT2SelectList(co.GetProductName(), "item_name", "item_name");
           
                TempData["GetProductImage"] = new List<SelectListItem>(); // Empty dropdown
            
            return View();
        }
        public DataTable GetProductImagesOne(string ORDER_NO)
        {
            ClsOrders cv = new ClsOrders();
            return cv.GetProductImages(ORDER_NO);
        }
        [HttpGet]
        public ActionResult GetProductImagesOneJson(string ORDER_NO)
        {
            var dt = GetProductImagesOne(ORDER_NO);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult LoadPendingOrdersDetails(string from_date, string todate)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            ClsOrders co = new ClsOrders();
            dt = co.GetPendingOrdersDetails(from_date, todate);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult LoadDelievedOrdersDetails(string from_date, string todate)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            ClsOrders co = new ClsOrders();
            dt = co.GetDeliveredOrdersDetails(from_date, todate);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateOrderStatus(mdlOrders md)
        {
            var dbar = new DbActionResult();
            ClsOrders ck = new ClsOrders();
            dbar = ck.UpdateStatus(md);
            if (dbar.Action == true)
            {
                dbar.Message = "Order Delivered Success";
            }
            else
            {
                dbar.ErrorMessage = "Opps! Error While Processing";
            }
            var jsonData = JsonConvert.SerializeObject(dbar, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EditOrderDetails(string ORDER_NO)
        {
            var dbar = new DbActionResult();
            var dt = new DataTable();
            ClsOrders co = new ClsOrders();
            dt = co.EditOrder(ORDER_NO);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetProductPricesByName(List<string> productNames)
        {
            ClsOrders co = new ClsOrders();
            DataTable dt = co.GetPricesByProductNames(productNames); // Make sure this method accepts list of names

            var priceList = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
            {
                priceList.Add(new SelectListItem
                {
                    Value = row["item_Name"].ToString(),
                    Text = row["RetailPrice2"].ToString()
                });
            }

            return Json(priceList, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult GetProductImagesByName(List<string> productNames)
        {
            ClsOrders co = new ClsOrders();
            DataTable dt = co.GetImagesByProductNames(productNames); 

            var imageList = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
            {
                // Extract just the file name from the URL
                string imageUrl = row["item_image"].ToString();
                string fileName = "";

                if (!string.IsNullOrEmpty(imageUrl) && imageUrl.Contains("filename="))
                {
                    var split = imageUrl.Split(new[] { "filename=" }, StringSplitOptions.None);
                    fileName = HttpUtility.UrlDecode(split.Length > 1 ? split[1] : "");
                }

                imageList.Add(new SelectListItem
                {
                    Value = fileName,
                    Text = fileName
                });
            }

            return Json(imageList, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult UpdateOrder(string ORDER_NO, mdlOrders md)
        {
            var dbar = new DbActionResult();
            ClsOrders cp = new ClsOrders();
            dbar = cp.UpdateOrderDetails(ORDER_NO,md);
            if(dbar.Action == true)
            {
                dbar.Message = "Update Success...!!!";
            }
            else
            {
                dbar.Message = "Opps! Something is went wrong...!!!";
            }
            var jsonData = JsonConvert.SerializeObject(dbar, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }


    }
}