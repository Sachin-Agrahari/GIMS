using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class DashboardSaleController : Controller
    {
        Dashboard_Data db_Dashboard = new Dashboard_Data();
        // GET: /DashboardSale/
        public ActionResult Index()
        {
            return View();
        }

        // GET UserPersonalInfo/GetCutting80PerAboveGrid
        public ActionResult BindUnshippedOrder()
        {
            var tak = db_Dashboard.BindUnshippedOrder().ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Name),
                            Convert.ToString(c.Amount), 
                            Convert.ToString(c.Name1)
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BindBuyerUnshippedOrder()
        {
            var tak = db_Dashboard.BindBuyerUnshippedOrder().ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Name),
                            Convert.ToString(c.Amount), 
                            Convert.ToString(c.Name1),
                            Convert.ToString(c.Name2)
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BindYearRevenue()
        {
            var tak = db_Dashboard.BindYearRevenue().ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Name),
                            Convert.ToString(c.Amount), 
                            Convert.ToString(c.Amount2), 
                            Convert.ToString(c.Name1),
                            Convert.ToString(c.Name2),
                            Convert.ToString(c.Name3)
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BindProfitLoss(string fromDate, string toDate, string GraphType, string ReportType, string Compcode
        , string Buyer, string Merchandiser, string ProdMerchant, string Brand, string Division, string Season, string DESCRIPTION)
        {

            var tak = db_Dashboard.BindProfitLoss(fromDate, toDate, GraphType, ReportType, Compcode
                , Buyer, Merchandiser, ProdMerchant, Brand, Division, Season, DESCRIPTION).ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Name),
                            Convert.ToString(c.Amount), 
                            Convert.ToString(c.Amount2), 
                            Convert.ToString(c.Amount3), 
                            Convert.ToString(c.Amount4), 
                            Convert.ToString(c.Name1),
                            Convert.ToString(c.Name2),
                            Convert.ToString(c.Name3)
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

    }
}