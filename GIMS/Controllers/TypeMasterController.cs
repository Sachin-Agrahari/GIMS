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
    public class TypeMasterController : Controller
    {
        Type_Data TD = new Type_Data();
        General GNR = new General();
        private readonly int _pageSize = 10;


        #region TypeMaster
        public ActionResult TypeMaster()
        {
            return View();
        }

        public ActionResult ViewTypeMaster(int page = 1, string searchQuery = "")
        {
            var products = TD.ViewTypeMaster(page, searchQuery);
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
            return View("ViewTypeMaster", products);
        }

        public ActionResult GetAccessoryData()
        {
            DataTable dt = TD.GetAccessoryData();
            string res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }

        public ActionResult ManageType(Ol_TypeMaster Types)
        {
            string result = TD.ManageType(Types, GNR.GetUser(), GNR.GetUserIP());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetType(int TypeID)
        {
            DataTable dt = TD.SetType(TypeID);
            string res = JsonConvert.SerializeObject(dt);
            return Json(res);
        }
        #endregion TypeMaster
    }
}