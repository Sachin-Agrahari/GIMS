using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GIMS.Helpers;
using System.Data;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace GIMS.Controllers
{
    public class ProductionDashboardController : Controller
    {
        private ICacheManager _ICacheManager;
         
        PremisesU objPremises = new PremisesU();
        ProductionDashboard_Data objProdDash = new ProductionDashboard_Data();
        Productions objProd = new Productions();
        Plan_Data objPlan = new Plan_Data();
        Stitch objStitch = new Stitch();
        User_Right objuser = new User_Right();
        RichaERPDataContext rep = new RichaERPDataContext();

        public ProductionDashboardController()
        {
            _ICacheManager = new CacheManager();
        }
         
        public ActionResult Index()
        {
            ViewBag.ProdPremses = new SelectList(objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403")), "CompCode", "N_CompCode");
            return View();
        }

        public ActionResult GetProdDashboard(DateTime Date, string CompCode)
        { 
            var ProdData = objProdDash.GetProductionDashboard(Date, CompCode);
            return Json(new { aaData = ProdData }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetProductionCatalogue()
        {
            string user = "";
            DataTable dtt = new DataTable();
            General ObjGen = new General();
            if (VaildCheck.CheckLogin() == 1)
                user = HttpContext.Session["LoginName"].ToString();

            dtt = objuser.GetPermissions(user, "FABRICCATALOGUE");

            DataView Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'PRODUCTION' ";
            ViewBag.Prod = Dv.Count == 0 ? 0 : 1;
            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'SAMPLE' ";
            ViewBag.Sample = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'ASSORTED' ";
            ViewBag.Assorted = Dv.Count == 0 ? 0 : 1;


            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'DELVDATE' ";
            ViewBag.DELVDATE = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'NOTIFY' ";
            ViewBag.NOTIFY = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'SHIPDATE' ";
            ViewBag.SHIPDATE = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'REUSABLESHIPPED' ";
            ViewBag.ShippedStyle = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'UNSHIPPED' ";
            ViewBag.UnShippedStyle = Dv.Count == 0 ? 0 : 1;

            Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'ENABLETRANSFER' ";
            ViewBag.ENABLETRANSFER = Dv.Count == 0 ? 0 : 1;

            ViewBag.LoginProfile = ObjGen.GetAdmin();

            return View();
        }
         
        public ActionResult LinePlanUpto()
        {
            return View();
        }

        public ActionResult PrintableCatalogue()
        {

            return View();
        }

        public ActionResult PrintableSwatch()
        {

            return View();
        }

        #region Cart Data

        public ActionResult GetPendingChallan()
        {
            string currentIpAddress = Request.UserHostAddress;
            string loginName = Session["LoginName"]?.ToString() ?? "Unknown";
            string currentUser = currentIpAddress + "-" + loginName;
            var Data = objProdDash.GetPendingChallan(currentIpAddress, loginName, currentUser);
            var result = JsonConvert.SerializeObject(Data);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
         
        public ActionResult DeleteCartItem(string Fabric, string PrintId, string ColourId, string QualityId, string Process)
        {
            try
            {
                var IP = HttpContext.Request.UserHostAddress + "-" + HttpContext.Session["LoginName"].ToString();
                int r = objProdDash.DeleteCartItem(Fabric,PrintId,ColourId,QualityId,Process,IP);
                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data saved successfully!" });
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." });
                }
            }
            catch (Exception ex)
            {
                return View("ErrorView");
            }
        }
         
        public ActionResult ManageCartRequestData(string Process = "Process")
        {
            try
            {
                var IP = HttpContext.Request.UserHostAddress + "-" + HttpContext.Session["LoginName"].ToString();
                int r = objProdDash.ManageCartRequestData(Process, IP);
                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data saved successfully!" });
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." });
                }
            }
            catch (Exception ex)
            {
                return View("ErrorView");
            }
        } 
        #endregion Cart Data

        public ActionResult BindDashboardOtherCatalogData(string FabricID, string Premises, string buyer, string colourName, string printName,
                                                            string QualityName, string Process, string Status)
        {
            DataTable dt = objProdDash.BindDashboardOtherCatalogData(FabricID, Premises, buyer, colourName, printName, QualityName, Process, Status);
            if(dt.Rows.Count>0)
            {
                var result = JsonConvert.SerializeObject(dt);
                return Json(new { success = true, message = "Data Fetched Successfully", data = result },JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message ="Data not found" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
