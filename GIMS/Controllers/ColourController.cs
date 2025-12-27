using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DataAccess;
using System.Web.Mvc;
using EntityClass;
using Newtonsoft.Json;
using GIMS.Models;

namespace GIMS.Controllers
{
    public class ColourController : Controller
    {
        Colour_Data _cutparts = new Colour_Data();
        General obj = new General();
        private readonly int _pageSize = 10;
        // GET: Colour

        #region COLOUR
        public ActionResult ManageCOLOUR()
        {
            return View();
        }

        public ActionResult ViewColour(string searchQuery = "", int page = 1)
        {
            var products = _cutparts.GetViewColourData(searchQuery, page);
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
            return View("ViewColour", products);
        }

        public ActionResult ManageColourData(Ol_ColourData _Colour)
        {
            string result = _cutparts.ManageColourData(_Colour,obj.GetUser(),obj.GetUserIP());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetColourByCondition(string colour)
        {
            var dt = _cutparts.GetColourByCondition(colour);
            var Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }

        public ActionResult GetEditColourData(int ColourID)
        {
            var dt = _cutparts.GetEditColourData(ColourID);
            var Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }
        #endregion COLOUR

    }
}