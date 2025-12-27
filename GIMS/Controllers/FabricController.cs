using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess;
using Newtonsoft.Json;
using EntityClass;
using GIMS.Models;

namespace GIMS.Controllers
{
    public class FabricController : Controller
    {
        // GET: Fabric
        Fabric_Data FD = new Fabric_Data();
        General GL = new General();
        private readonly int _pageSize = 10;

        #region FABRIC

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Fabric()
        {
            return View();
        }

        public ActionResult ViewFabric(int page = 1, string searchQuery = "")
        {
            var products = FD.ViewFabric(page, searchQuery);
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
            return View("ViewFabric", products);
        }

        public ActionResult BindUOM()
        {
            DataTable dt = FD.BindUOM();
            var res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }

        public ActionResult ManageFabricData(Ol_Fabric FabricData)
        {
            string res = FD.ManageFabricData(FabricData, GL.GetUser(),GL.GetUserIP());
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetFabricData(int FabricID)
        {
            DataTable dt = FD.SetFabricData(FabricID);
            var res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }

        #endregion FABRIC
       
    }
}