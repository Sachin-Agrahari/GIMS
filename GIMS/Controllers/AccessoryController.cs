using DataAccess;
using EntityClass;
using GIMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class AccessoryController : Controller
    {
         AccessoryDetails_Data db_Acc = new AccessoryDetails_Data();
        General GN = new General();
        private readonly int _pageSize = 10;

        // GET: /Accessory/
        public ActionResult Index()
        {
            return View();
        }

        // GET: /PendingActivityDetail/
        [SessionAuthorize]
        public ActionResult AccessoryDetails(string Key_number, int StyleID, int? Per)
        {
            ViewBag.Key_Number = Key_number;
            ViewBag.StyleID = StyleID;
            if (Per == null)
                ViewBag.Per = 5;
            else
                ViewBag.Per = Per;
            return View();
        }

        // GET UserPersonalInfo/GetCutting80PerAboveGrid
        public ActionResult GetAccessoryDetailsGrid(string Key_number, int StyleID, int Per)
        {
            var tak = db_Acc.GetAccessoryDetails(Key_number, StyleID, Per).ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Accessory),
                            Convert.ToString(c.Type), 
                            Convert.ToString(c.UOM), 
                            Convert.ToString(Convert.ToSingle(c.Req_Qty).ToString("######0.00")),
                            Convert.ToString(Convert.ToSingle(c.PO_Qty).ToString("######0.00")),
                            Convert.ToString(Convert.ToSingle(c.Grn_Qty).ToString("######0.00")),
                            Convert.ToString(Convert.ToSingle(c.Required_QTY).ToString("######0.00")),
                            Convert.ToString(Convert.ToSingle(c.Extra_As_per_grn).ToString("######0.00")),
                            Convert.ToString(Convert.ToSingle(c.Extra_Required_Based_on_5_percent).ToString("######0.00")),

                                      
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }



        #region Accessory

        public ActionResult AccessoryMaster()
        {
            return View();
        }

        public ActionResult ViewAccessoryMaster(int page = 1, string searchQuery = "")
        {
            var products = db_Acc.ViewAccessoryMaster(page, searchQuery);
            ViewBag.CurrentPage = page;
            if (page > 10)
            {
                ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / 10);
            }
            else
            {
                ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / _pageSize);
            }
            ViewBag.SearchQuery = searchQuery;
            if (Request.IsAjaxRequest())
            {
                return Json(products, JsonRequestBehavior.AllowGet);
            }
            return View("ViewAccessoryMaster", products);
        }

        public ActionResult BindUOM()
        {
            DataTable dt = db_Acc.BindUOM();
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult BindAccessoryData()
        {
            DataTable dt = db_Acc.BindAccessoryData();
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult ManageAccessory(En_Accessory AccessoryData)
        {
            string result = db_Acc.ManageAccessory(AccessoryData, GN.GetUser(), GN.GetUserIP());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetAccessoryData(string AccessoryID)
        {
            DataTable dt = db_Acc.SetAccessoryData(AccessoryID);
            var res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }

        #endregion Accessory
    }
}