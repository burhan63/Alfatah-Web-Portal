using Alfatah_Mart_Portal.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace Alfatah_Mart_Portal.Controllers
{
    public class AlFatahDashboardController : Controller
    {
        // GET: AlFatahDashboard
        public ActionResult AlFatahDashboard()
        {
            Clsproducts cv = new Clsproducts();
            TempData["GetDepartment"] = DataHelper.DT2SelectList(cv.GetDepartment("W"), "DepartmentCode", "DepartmentName");
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> SaveProductDetails(mdlprducts md, HttpPostedFileBase ImageFile)
        {
            var dbar = new DbActionResult();
            Clsproducts cv = new Clsproducts();

            // Local save operation
            dbar = cv.SaveProductDetails(md);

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
                            Id = md.ID // Replace with actual ID or required fields
                        };
                        var json = JsonConvert.SerializeObject(productModel);
                        form.Add(new StringContent(json, Encoding.UTF8, "application/json"), "productData");

                        // Call API
                        var apiUrl = "https://testapi.salaamtakaful.com/api/App/UpdateProduct";
                        var apiResponse = await client.PostAsync(apiUrl, form);
                        var apiResult = await apiResponse.Content.ReadAsStringAsync();

                        // Optional: handle API response
                        if (!apiResponse.IsSuccessStatusCode)
                        {
                            dbar.Action = false;
                            dbar.Message = "Image upload failed: " + apiResult;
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
        public ActionResult GetLoadProductDetails()
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            Clsproducts cf = new Clsproducts();
            dt = cf.LoadProductDetails();
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            var jsonResult = Json(jsonData, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        [HttpGet]
        public ActionResult EditPrduct(String ID)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            Clsproducts cg = new Clsproducts();
            dt = cg.EditProductDetails(ID);
            var jsonData = JsonConvert.SerializeObject(dt, Formatting.None);
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DeleteProducts(String ID)
        {
            var dbar = new DbActionResult();
            DataTable dt = new DataTable();
            Clsproducts ch = new Clsproducts();
            dbar = ch.DeletePrductDetails(ID);
            if(dbar.Action == true)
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