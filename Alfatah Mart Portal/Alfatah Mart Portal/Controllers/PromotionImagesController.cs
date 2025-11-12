using Alfatah_Mart_Portal.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Alfatah_Mart_Portal.Controllers
{
    public class PromotionImagesController : Controller
    {
        // GET: PromotionImages
        public ActionResult PromotionImages()
        {
            return View();
        }


        public ActionResult GetLoadProductDetails()
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            clsPromotionalImages cf = new clsPromotionalImages();
            dt = cf.LoadProductDetails();
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            var jsonResult = Json(jsonData, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }


        [HttpPost]
        public async Task<ActionResult> SaveProductDetails(mdlpromotionimages md, HttpPostedFileBase ImageFile)
        {

            var dbar = new DbActionResult();
            clsPromotionalImages cv = new clsPromotionalImages();

            // Local save operation
         //   dbar = cv.SaveProductDetails(md);

            // API ke liye prepare kar rahe hain
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                using (var client = new HttpClient())
                {
                    using (var form = new MultipartFormDataContent())
                    {
                        // Add image file
                        var streamContent = new StreamContent(ImageFile.InputStream);
                        streamContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                        {
                            Name = "\"ImageFile\"",
                            FileName = "\"" + Path.GetFileName(ImageFile.FileName) + "\""
                        };
                        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                        form.Add(streamContent, "ImageFile", ImageFile.FileName);

                        // Add JSON product data (as string)
                        var productModel = new
                        {
                            Id = md.Id,
                            IsActive = md.Product_Status // Replace with actual ID or required fields
                        };
                        var json = JsonConvert.SerializeObject(productModel);
                        form.Add(new StringContent(json, Encoding.UTF8, "application/json"), "productData");

                        if (md.Mode == "Save")
                        {   // Call API
                            var apiUrl = "https://testapi.salaamtakaful.com/api/App/UpdatePromotioanl";
                            var apiResponse = await client.PostAsync(apiUrl, form);
                            var apiResult = await apiResponse.Content.ReadAsStringAsync();
                            if (!apiResponse.IsSuccessStatusCode)
                            {
                                dbar.Action = false;
                                dbar.Message = "Image upload failed: " + apiResult;
                            }
                            else
                            {
                                dbar.Action = true;
                            }
                        }
                        else
                        {
                            var apiUrl = "https://testapi.salaamtakaful.com/api/App/UpdateingPromotioanl";
                            var apiResponse = await client.PostAsync(apiUrl, form);
                            var apiResult = await apiResponse.Content.ReadAsStringAsync();
                            if (!apiResponse.IsSuccessStatusCode)
                            {
                                dbar.Action = false;
                                dbar.Message = "Image upload failed: " + apiResult;
                            }
                            else
                            {
                                dbar.Action = true;
                            }
                        }
                       
                      
                    }
                }
            }

            // Return final result
            if (md.Mode == "Save")
            {
                if (dbar.Action)
                    dbar.Message = "Save Successfully";
            }
            else
            {
                if (dbar.Action)
                    dbar.Message = "Update Successfully";
            }

            var jsonData = JsonConvert.SerializeObject(dbar, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }




        [HttpGet]
        public ActionResult EditPrduct(String ID)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            clsPromotionalImages cg = new clsPromotionalImages();
            dt = cg.EditProductDetails(ID);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DeleteProducts(String ID)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            clsPromotionalImages cg = new clsPromotionalImages();
            dbar = cg.DeletePrductDetails(ID);
            if (dbar.Action == true)
            {
                dbar.Message = "Delete Successfully";
            }
            else
            {
                dbar.Message = "Error While Delete Details";
            }
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }




    }
}