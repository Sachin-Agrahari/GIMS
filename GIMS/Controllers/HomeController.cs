using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    [SessionAuthorize]
    public class HomeController : Controller
    {
        db dblayer = new db();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

    
        string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            return char.ToUpper(s[0]) + s.Substring(1).ToLower() ;
        }

        //[ChildActionOnly]
        //public PartialViewResult GetMenu()
        //{
        //    DataSet ds = dblayer.Master_FillMainParent();
        //    ViewBag.MainMenu = ds.Tables[0];


        //    return PartialView("~/Views/Shared/_Menu.cshtml");
        //}
    }
}