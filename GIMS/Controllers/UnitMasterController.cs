using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using DataAccess;
using Newtonsoft.Json;
using GIMS.Models;
using EntityClass;

namespace GIMS.Controllers
{
    public class UnitMasterController : Controller
    {
        UnitMaster UM = new UnitMaster();
        General GNR = new General();
        private readonly int _pageSize = 10;
        // GET: UnitMaster
        public ActionResult Index()
        {
            return View();
        }

        #region UnitMaster

        public ActionResult UnitMaster()
        {
            return View();
        }

        public ActionResult ViewUnitMaster(int page = 1, string searchQuery = "")
        {
            var products = UM.GetUnit(page, searchQuery);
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
            return View("ViewUnitMaster", products);
        }

        public ActionResult ManageUnitMaster(Ol_Unit Units)
        {
            string result = UM.ManageUnitMaster(Units, GNR.GetUser(), GNR.GetUserIP());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetUnit(int UnitID)
        {
            DataTable dt = UM.SetUnit(UnitID);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        #endregion UnitMaster


        #region ConversionFormula

        public ActionResult ConversionFormula()
        {
            return View();
        }

        public ActionResult GetUnitMaster()
        {
            DataTable dt = UM.GetUnitMaster();
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult ManageConversion(Ol_UnitConversion Conv_Unit)
        {
            string result = UM.ManageConversion(Conv_Unit);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewConversionFormula(int page = 1, string searchQuery = "")
        {
            var products = UM.GetConversionFormula(page, searchQuery);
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
            return View("ViewConversionFormula", products);
        }

        public ActionResult SetConversionUnit(int UnitID)
        {
            DataTable dt = UM.SetConversionUnit(UnitID);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        #endregion ConversionFormula
    }
}