using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess;
using EntityClass;
using GIMS.Models;
using Newtonsoft.Json;

namespace GIMS.Controllers
{
    public class QualityController : Controller
    {
        Quality_Data QD = new Quality_Data();
        General obj = new General();
        private readonly int _pageSize = 10;
        // GET: Quality
        public ActionResult Index()
        {
            return View();
        }

        #region Quality

        public ActionResult Quality()
        {
            return View();
        }

        public ActionResult ViewQuality(int page = 1, string searchQuery = "")
        {
            var products = QD.ViewQuality(page, searchQuery);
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
            return View("ViewQuality", products);
        }

        public ActionResult GetFabric()
        {
            DataTable dt = QD.GetFabric();
            string result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult ManageQualityData(Ol_Quality QualityData)
        {
            string res = QD.ManageQualityData(QualityData,obj.GetUser(),obj.GetUserIP());
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetQualityData(string QualityID)
        {
            DataTable dt = QD.SetQualityData(QualityID);
            string res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }
        
        #endregion Quality
    }
}