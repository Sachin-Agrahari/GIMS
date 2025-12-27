using DataAccess;
using EntityClass;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    [SessionAuthorize]
    public class ConsumptionSheetController : Controller
    {
        ConsumptionSheet_Data db_Consumption = new ConsumptionSheet_Data();
        // GET: /ConsumptionSheet/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetGridData(string FromDate, string ToDate, int status)
        {
            var tak = db_Consumption.BindData(FromDate, ToDate, status).ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.BuyerName), 
                            Convert.ToString(c.StyleNo), 
                            Convert.ToString(c.OrderQty), 
                            Convert.ToString(c.RecQty), 
                            Convert.ToString(c.BalQty), 
                            Convert.ToString(c.StyleID)               
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FabricView(string Key_Number, string StyleNo, int StyleID)
        {
            tblConsumptionSheet Consumption = new tblConsumptionSheet();
            Consumption.Key_number = Key_Number;
            Consumption.StyleID = StyleID;
            Consumption.StyleNo = StyleNo;

            return View(Consumption);
        }



        public ActionResult GetFabricData(string Key_Number, int StyleID)
        {
            var tak = db_Consumption.GetFabricData(Key_Number, StyleID, null, null, null, null, "").ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.StyleNo), 
                            Convert.ToString(c.OrderQty), 
                            Convert.ToString(c.Item), 
                            Convert.ToString(c.Process), 
                     

                            Convert.ToString(c.Sampling_Width_inch),
                            Convert.ToString(c.Sampling_Width_CM),                            
                            Convert.ToString(Convert.ToSingle(c.Sampling_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Total_Avg).ToString("######0.000")),

                            Convert.ToString(c.Docket_Width_inch),
                            Convert.ToString(c.Docket_Width_CM),
                            Convert.ToString(Convert.ToSingle(c.Docket_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Total_Avg).ToString("######0.000") ),

                            Convert.ToString(c.Cutting_Width_inch),
                            Convert.ToString(c.Cutting_Width_CM),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Total_Avg).ToString("######0.000") ),

    
                            Convert.ToString(c.StyleID), 
                            Convert.ToString(c.FabricID),
                            Convert.ToString(c.PrintID),
                            Convert.ToString(c.ColourID),
                            Convert.ToString(c.QualityID),
                            Convert.ToString(c.id),
                            Convert.ToString(c.CadCount)

             };


            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Edit(int? StyleID, int? FabricID, int? PrintID, int? ColourID, int? QualityID, string Process, string Key_Number)
        {

            if (StyleID == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblConsumptionSheet ObjConsumption = db_Consumption.GetFabriconsumptionData(Key_Number, StyleID, FabricID, PrintID, ColourID, QualityID, Process);
            if (ObjConsumption == null)
            {
                return HttpNotFound();
            }


            //  tblConsumptionSheet Consumption = new tblConsumptionSheet();
            return View(ObjConsumption);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(tblConsumptionSheet ObjConsumptionSheet)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    //  db.UserPersonalInfos.Add(ObjConsumptionSheet);
                    // db.SaveChanges();
                    db_Consumption.Save(ObjConsumptionSheet);
                    sb.Append("Sumitted");

                    return Content(sb.ToString());
                }
                else
                {
                    foreach (var key in this.ViewData.ModelState.Keys)
                    {
                        foreach (var err in this.ViewData.ModelState[key].Errors)
                        {
                            sb.Append(err.ErrorMessage + "<br/>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());

        }

        public ActionResult PendingApproval()
        {
            ViewBag.Title = "Consumption Sheet Approval";
            ViewBag.Key_Number = "";
            ViewBag.StyleID = "0";
            ViewBag.Approval = 1;
            return View();
        }

        public ActionResult ConsumptionSheetView(string Key_Number, int StyleID)
        {
            ViewBag.Title = "Consumption Sheet";
            ViewBag.Approval = 0;
            ViewBag.Key_Number = Key_Number;
            ViewBag.StyleID = StyleID;
            return View("~/Views/ConsumptionSheet/PendingApproval.cshtml");
        }

        public JsonResult ApproveSheets(string ids)
        {
            List<string> li = new List<string>();
            try
            {
                db_Consumption.Approved(ids);

                li.Add("Done");
            }
            catch (Exception)
            {
                li.Add("Error");
            }
            return Json(li, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPendingApprovalData(string Key_Number, int StyleID)
        {
            var tak = db_Consumption.GetConsumptionSheet_PendingApprovaData(Key_Number, StyleID).ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Process), 
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.BuyerName + "<br/>" + c.StyleNo +"<br/>" + c.Delivery_Date.ToString("dd-MMM-yyyy") +"<br/>" + c.Key_number ) , 
                            Convert.ToString(c.OrderQty), 
                            Convert.ToString(c.Item), 
                            Convert.ToString(c.Process),                      

                            Convert.ToString(c.Sampling_Width_inch),
                            Convert.ToString(c.Sampling_Width_CM),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Total_Avg).ToString("######0.000")),

                            Convert.ToString(c.Docket_Width_inch),
                            Convert.ToString(c.Docket_Width_CM),
                            Convert.ToString(Convert.ToSingle(c.Docket_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Total_Avg).ToString("######0.000") ),

                            Convert.ToString(c.Cutting_Width_inch),
                            Convert.ToString(c.Cutting_Width_CM),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Total_Avg).ToString("######0.000") ),
                            
                            Convert.ToString(c.StyleID), 
                            Convert.ToString(c.FabricID),
                            Convert.ToString(c.PrintID),
                            Convert.ToString(c.ColourID),
                            Convert.ToString(c.QualityID),
                            Convert.ToString(c.id),
                            Convert.ToString(c.ExcessShort),
                            Convert.ToString(c.CadCount),
                            Convert.ToString(c.AS_Per_Fabric +"%<br/><br/>" + c.Extra_Cut_per + "%" ) , 
                            Convert.ToString(c.GrnStatus)

             };



            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PrintReport(int? StyleID, int? FabricID, int? PrintID, int? ColourID, int? QualityID, string Process, string Key_Number)
        {

            if (StyleID == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblConsumptionSheet ObjConsumption = db_Consumption.GetFabriconsumptionData(Key_Number, StyleID, null, null, null, null, "");
            if (ObjConsumption == null)
            {
                return HttpNotFound();
            }


            //  tblConsumptionSheet Consumption = new tblConsumptionSheet();
            return View(ObjConsumption);
        }

        public ActionResult ConsumptionSheetData()
        {
            ViewBag.Title = "Consumption Sheet (Shipped)";
            ViewBag.Key_Number = "";
            ViewBag.StyleID = "0";
            ViewBag.Approval = 1;
            return View();
        }

        public ActionResult GetConsumptionSheetData(string FromDate, string ToDate)
        {
            var tak = db_Consumption.GetConsumptionSheet_Shipped(FromDate, ToDate).ToArray();

            var result = from c in tak
                         select new string[] { 
                            Convert.ToString(c.Process), 
                            Convert.ToString(c.Key_number),
                            Convert.ToString(c.BuyerName + "<br/>" + c.StyleNo +"<br/>" + c.Final_Ship_Date.ToString("dd-MMM-yyyy") +"<br/>" + c.Key_number ) , 
                    
                            Convert.ToString(c.Item), 
                            Convert.ToString(c.OrderQty), 
                            Convert.ToString(c.Process),                      

                            Convert.ToString(""),
                            Convert.ToString(""),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Sampling_Total_Avg).ToString("######0.000")),

                            Convert.ToString(""),
                            Convert.ToString(""),
                            Convert.ToString(Convert.ToSingle(c.Docket_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Docket_Total_Avg).ToString("######0.000") ),

                            Convert.ToString(""),
                            Convert.ToString(""),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Avg).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Wastage).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_CPL_Shrink).ToString("######0.000")),
                            Convert.ToString(Convert.ToSingle(c.Cutting_Total_Avg).ToString("######0.000") ),
                            
                            Convert.ToString(c.StyleID), 
                            Convert.ToString(c.FabricID),
                            Convert.ToString(c.PrintID),
                            Convert.ToString(c.ColourID),
                            Convert.ToString(c.QualityID),
                            Convert.ToString(c.QualityID),
                            Convert.ToString(c.ExcessShort),
                            Convert.ToString(c.CadCount),
                            Convert.ToString(c.AS_Per_Fabric +"%<br/><br/>" + c.Extra_Cut_per + "%" ) , 
                            Convert.ToString(c.GrnStatus)       
             };



            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }



    }
}