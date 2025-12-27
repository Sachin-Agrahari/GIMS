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
    public class FabricWidthController : Controller
    {
        General GN = new General();
        FabricWidth_Data FWD = new FabricWidth_Data();
        private readonly int _pageSize = 10;
        // GET: FabricWidth
        public ActionResult Index()
        {
            return View();
        }

        #region FabricWidth

        public ActionResult FabricMaster()
        {
            return View();
        }

        public ActionResult ViewFabricWidthMaster(int page = 1, string searchQuery = "")
        {
            var products = FWD.ViewFabricWidthMaster(page, searchQuery);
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
            return View("ViewFabricWidthMaster", products);
        }

        public ActionResult GetMaster()
        {
            DataSet ds = FWD.GetMaster();
            string result = JsonConvert.SerializeObject(ds);
            return Json(result);
        }

        public ActionResult ManageFabricWidth(Ol_FabricWidth FabricWidth)
        {
            string result = FWD.MangeFabricWidth(FabricWidth,GN.GetUser(),GN.GetUserIP());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetFabricWidth(int WidthId)
        {
            DataTable dt = FWD.SetFabricWidth(WidthId);
            string result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }
        #endregion FabricWidth
    }
}