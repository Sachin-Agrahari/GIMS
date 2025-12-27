using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class MenuController : Controller
    {
        db dblayer = new db();
        // GET: /Menu/
        // [ChildActionOnly]
        public ActionResult Index()
        {
            return View();
        }

        [ChildActionOnly]
        public PartialViewResult GetMenu()
        {
            return PartialView("~/Views/Shared/_Menu.cshtml", dblayer.Master_FillMainParent().ToList());
        }

        public void get_Subtosubmenu(int Parent_Id)
        {
            var _tblmainmenu = dblayer.Master_FillSubParent(Parent_Id);
            Session["submenu"] = _tblmainmenu.ToList();
        }

    }
}