using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PendingActivityDetailController : Controller
    {
        General objGen = new General();
        PendingActivity_Data db_Pending = new PendingActivity_Data();
        // GET: /PendingActivityDetail/
        [SessionAuthorize]
        public ActionResult Index()
        {

            return View();
        }

        // GET UserPersonalInfo/GetCutting80PerAboveGrid
        public ActionResult GetCutting80PerAboveGrid()
        {
            var tak = db_Pending.GetCutting80PerData(722, 0, objGen.GetUser()).ToArray();

            var result = from c in tak
                         select new string[] {
                 Convert.ToString(c.StyleID),
                 Convert.ToString(c.ptymt),
                 Convert.ToString(c.Styleno),
                 Convert.ToString(c.Key_number),
                 Convert.ToString(c.Segments),
                 Convert.ToString(c.Season) ,
                 Convert.ToString(c.Qty),
                 Convert.ToString(c.Cut_ord),
                 Convert.ToString(c.CutPer),
                 Convert.ToString(c.AsFabric_per),
                 Convert.ToString(c.Cut_rec),
                 Convert.ToString(c.CadCount),
                 Convert.ToString(c.CSCount)
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        [SessionAuthorize]
        public ActionResult ProjectedOrders(int? id)
        {
            ViewBag.Status = id;

            if (id == 3)
                ViewBag.Title = "Projected";
            if (id == 4)
                ViewBag.Title = "Hold";
            if (id == 5)
                ViewBag.Title = "Projected / Hold";
            return View();
        }

        [SessionAuthorize]
        public ActionResult GetProjectedOrdersGrid(int Status)
        {
            var tak = db_Pending.GetData(700, Status, objGen.GetUser()).ToArray();

            var result = from c in tak
                         select new string[] {
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.ptymt),
                            Convert.ToString(c.Styleno),
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.Qty),
                            Convert.ToString(c.Status),
                            Convert.ToString(c.Description),
                            Convert.ToString(c.First_mode),
                            Convert.ToString(c.Country),
                            Convert.ToString(c.Segments),
                            Convert.ToString(c.FIRST_DELIVERY_DATE.ToShortDateString()),
                            Convert.ToString(c.SECOND_DELIVERY_DATE.ToShortDateString()),
                            Convert.ToString(c.PREMISES)
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }


    }
}