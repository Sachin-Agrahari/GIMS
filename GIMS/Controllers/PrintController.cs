using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using DataAccess;
using Newtonsoft.Json;
using GIMS.Models;

namespace GIMS.Controllers
{
    
    public class PrintController : Controller
    {
        Print_Data PD = new Print_Data();
        General obj = new General();
        private readonly int _pageSize = 10;
        // GET: Print
        public ActionResult Index()
        {
            return View();
        }

        #region Print
        public ActionResult Print()
        {
            return View();
        }

        public ActionResult ViewPrint(string searchQuery = "", int page = 1)
        {
            var products = PD.GetViewPrintData(searchQuery, page);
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
            return View("ViewPrint", products);
        }
        
        public ActionResult ManagePrint(string Print,int Active,string PrintId)
        {
            string Result = PD.ManagePrint(Print, Active, PrintId, obj.GetUser(), obj.GetUserIP());
            return Json(Result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetPrintData(int PrintId)
        {
            DataTable dt = PD.SetPrintData(PrintId);
            string Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }
        #endregion Print
    }
}