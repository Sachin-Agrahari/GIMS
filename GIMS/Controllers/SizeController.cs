using DataAccess;
using GIMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntityClass;

namespace GIMS.Controllers
{
    public class SizeController : Controller
    {
        Size_Data SD = new Size_Data();
        General GNR = new General();
        private readonly int _pageSize = 10;

        #region Size
        public ActionResult SizeMaster()
        {
            return View();
        }

        public ActionResult GetAccessoryData()
        {
            DataTable dt = SD.GetAccessoryData();
            string result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult ManageSize(Ol_Size Sizes)
        {
            string res = SD.ManageSize(Sizes,GNR.GetUser(),GNR.GetUserIP());
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewSizeMaster(int page = 1, string searchQuery = "")
        {
            var products = SD.ViewSizeMaster( page, searchQuery);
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
            return View("ViewSizeMaster", products);
        }

        public ActionResult SetSize(int SizeID)
        {
            DataTable dt = SD.SetSize(SizeID);
            string result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }
        #endregion Size
    }
}