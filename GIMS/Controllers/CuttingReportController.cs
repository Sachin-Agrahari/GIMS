using ClosedXML.Excel;
using DataAccess;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class CuttingReportController : Controller
    {
        CuttingReportData CR = new CuttingReportData();
        // GET: CuttingReport
        public ActionResult Index()
        {
            return View();
        }

        #region FabricPointMasterDropdown

        public ActionResult GetFabricFourPointWise(string FromDate,string ToDate)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetFabricFourPointWise(compCode,FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAccessoryFourPointWise(string FromDate, string ToDate)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetAccessoryFourPointWise(compCode, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetTypeFourPointWise(string Accessory, string Colour, string FromDate, string ToDate)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetTypeFourPointWise(compCode, Accessory, Colour, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetSizeFourPointWise(string Accessory, string Type, string Colour, string FromDate, string ToDate)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetSizeFourPointWise(compCode, Accessory, Type, Colour, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetColorFourPointWise(string Fabric, string Accessory, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = CR.GetColorFourPointWise(Fabric, Accessory, MatType, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPrintFourPointWise(string Fabric, string Color, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = CR.GetPrintFourPointWise(Fabric, Color, MatType, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetQualityFourPointWise(string Fabric, string Color, string Print, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = CR.GetQualityFourPointWise(Fabric, Color, Print, MatType, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        #endregion FabricPointMasterDropdown

        #region MasterDropDown
        public ActionResult GetFabricData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetFabricData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetAccessoryData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetAccessoryData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

      

        public ActionResult GetType(string BuyerID, string StyleID, string KeyNo, string Accessory)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetType(compCode, BuyerID, StyleID, KeyNo, Accessory);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetSize(string BuyerID, string StyleID, string KeyNo, string Accessory, string Type)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetSize(compCode, BuyerID, StyleID, KeyNo, Accessory, Type);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetBuyer()
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetBuyer(compCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetColorData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Accessory, string MatType)
        {
            DataTable dt = CR.GetColorData(BuyerID, StyleID, KeyNo, Fabric, Accessory, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPrintData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string MatType)
        {
            DataTable dt = CR.GetPrintData(BuyerID, StyleID, KeyNo, Fabric, Color, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetQualityData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print, string MatType)
        {
            DataTable dt = CR.GetQualityData(BuyerID, StyleID, KeyNo, Fabric, Color, Print, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetEligibleBuyersForCutPlan(string BuyerId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetEligibleBuyersForCutPlan(compCode, BuyerId == "" ? 0 : Convert.ToInt32(BuyerId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEligibleStyleForCutPlan(string BuyerID, string StyleId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetEligibleStyleForCutPlan(compCode, BuyerID, StyleId == "" ? 0 : Convert.ToInt32(StyleId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetKeyNumberStyleWise(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetKeyNumberStyleWise(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetDescription(string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetDescription(compCode, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetFabricType(string Fabric, string Color, string StyleID, string Quality, string Print)
        {
            DataTable dt = CR.GetFabricType(Fabric, Color, StyleID, Quality, Print);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetFabricPanelCheckingData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetFabricPanelCheckingData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEligibleStyleForPanalChecking(string BuyerID, string StyleId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetEligibleStyleForPanalChecking(compCode, BuyerID, StyleId == "" ? 0 : Convert.ToInt32(StyleId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEligibleKeyNoForPanalChecking(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetEligibleKeyNoForPanalChecking(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCheckerName(string Premisse)
        {
            //var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetCheckerName(Premisse);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetFabricAccessoryDataWithMattype(string BuyerID, string StyleID, string DocketNo, string MatType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataSet ds = CR.GetFabricAccessoryDataWithMattype(compCode, BuyerID, StyleID, DocketNo, MatType);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        #endregion MasterDropDown

        //#region MarkerDetails

        //public ActionResult MarkerDetails(string KeyNo)
        //{
        //    BuyerOrder_Data objKey = new BuyerOrder_Data();
        //    var StyleData = objKey.GetStyleQtyData(KeyNo);
        //    ViewBag.BuyerID = StyleData.BuyerID;
        //    ViewBag.StyleID = StyleData.StyleID;
        //    ViewBag.Key_number = StyleData.Key_number;
        //    return View();
        //}

        //public ActionResult GetMarkerDetails(string KeyNo, string Fabric, string Color, string StyleID, string BuyerID, string MatType, string Quality, string Print = "0")
        //{
        //    DataTable dt = CR.GetMarkerDetails(KeyNo, Fabric, Color, StyleID, BuyerID, MatType, Quality, Print);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}



        //#endregion MarkerDetails

        #region Cutting Numbring Report

        public ActionResult CuttingPanelCheckingReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult GetMarkerLayerPlanNo(string BuyerID, string StyleID, string Accessory,
                string KeyNo,
                string Color,
                string Type,
                string Fabric,
                string Print,
                string Quality,
                string Mattype,
                string Size)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CR.GetMarkerLayerPlanNo(compCode, BuyerID, StyleID, Accessory, KeyNo, Color, Type, Fabric, Print, Quality, Mattype, Size);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCuttingReportDetails(string StyleID, string KeyNo, string Color,
                string Type,
                string Fabric,
                string Print,
                string Quality,
                string Accessory,
                string Size,
                string DocketNo,
                string MarkerNo,
                string LayerNo, string Description, string FabricType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataSet ds = CR.GetCuttingReportDetails(compCode, StyleID, KeyNo, Color, Type, Fabric, Print, Quality, Accessory, Size, DocketNo, MarkerNo, LayerNo, Description, FabricType);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion Cutting Numbring Report

        #region Cut Order Summary

        public ActionResult CutOrderSummary(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult BindDescription(string StyleID)
        {
            try
            {
                DataTable dt = CR.GetDescription(StyleID);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public ActionResult GetFabric(string StyleID, string BuyerID)
        {
            try
            {
                DataTable dt = CR.GetFabric(StyleID, BuyerID);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public ActionResult BindCutOrder(string BuyerID, string StyleID, string Description, string Fabric, string Color, string Print,
            string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            try
            {
                DataTable dt = CR.BindCutOrder(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

                if (dt.Rows.Count > 0)
                {
                    var Result = dt.AsEnumerable().Select(row => new
                    {
                        //Date = row["Date"],
                        Size = row["Size"],
                        Date = row["Date"] == DBNull.Value ? null : Convert.ToDateTime(row["Date"]).ToString("yyyy-MM-dd HH:mm:ss.fff"),
                        CountNo = row["Count NO"],
                        LayerNo = row["LayerNo"]
                    }).ToList();
                    return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = new List<object>(), message = "No data available for the selected criteria." }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new List<object>(), message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DownloadCutOrderSummary(string BuyerID, string StyleID, string Description, string Fabric, string Color,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = CR.BindCutOrder(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Asset Details");
                worksheet.Cell(1, 1).InsertTable(dt);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CutOrderSummary.xlsx");
                }
            }
        }

        #endregion

        #region Sobar No Record Report

        public ActionResult SobarNoReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult BindSobarNoReport(string BuyerID, string StyleID, string Description, string Fabric, string Color, string Print,
          string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            try
            {
                DataTable dt = CR.BindSobarNoReport(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

                if (dt.Rows.Count > 0)
                {
                    var Result = dt.AsEnumerable().Select(row => new
                    {
                        //Date = row["Date"],
                        BundalNO = row["Bundle"],
                        Size = row["Size"],
                        Date = row["Date"] == DBNull.Value ? null : Convert.ToDateTime(row["Date"]).ToString("yyyy-MM-dd HH:mm:ss.fff"),
                        CutNo = row["Cut No"],
                        RollNo = row["Role_No"],
                        LotNo = row["Lot_No"],
                        NoOfPcs = row["NoOfPcs"],
                        StartNo = row["SobarStarts"],
                        EndNo = row["SobarEnds"],
                    }).ToList();
                    return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = new List<object>(), message = "No data available for the selected criteria." }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new List<object>(), message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DownloadSobarNo(string BuyerID, string StyleID, string Description, string Fabric, string Color,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = CR.BindSobarNoReport(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Sobar No Report");
                worksheet.Cell(1, 1).InsertTable(dt);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CutOrderSummary.xlsx");
                }
            }
        }

        #endregion

        #region AfterWash Checking Report

        public ActionResult AfterWashCheckingReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult AfterWashCheckingReportData(string Premises, string MachineNo, string Dates)
        {
            DataTable dt = CR.AfterWashCheckingReportData(Premises, MachineNo, Dates);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        #endregion AfterWash Checking Report

        #region Fabric Checker Wise Performance

        public ActionResult FabricCheckerWisePerformance(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult FabricCheckerWisePerformanceRPT(string EmpCode, string FromDate, string ToDate, string CompCode)
        {
            DataTable dt = CR.FabricCheckerWisePerformanceRPT(EmpCode, FromDate, ToDate, CompCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion Fabric Checker Wise Performance

        #region Fabric Wise Supplier Defect

        public ActionResult FabricWiseSupplier(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult FabricWiseSuppliers(string Fabric, string Color, string Print,
          string QualityID, string MType, string AccessoryID, string AccType, string Size, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            dt = CR.FabricWiseSupplier(Fabric, Color, Print, QualityID,
                                         MType, AccessoryID, AccType, Size, FromDate, ToDate);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
            
        }

        #endregion

        #region Supplier Mill Wise Defect

        public ActionResult SupplierWiseDefect(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult BindSupplierMillWiseVendor(string FromDate = "", string ToDate = "")
        {
            DataTable dt = new DataTable();
            var compCode = Session["CookieConnection"].ToString();
            dt = CR.BindSupplierMillWiseVendor(FromDate, ToDate, compCode);
            if (dt.Rows.Count > 0)
            {
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "data not found" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult BinDSuppliterMillWiseReport(string Vendor, string ToDate, string FromDate)
        {
            DataTable dt = new DataTable();
            var compCode = Session["CookieConnection"].ToString();
            dt = CR.BinDSuppliterMillWiseReport(Vendor, ToDate, FromDate, compCode);

            if (dt.Rows.Count > 0)
            {
                var Result = dt.AsEnumerable().Select(row => new
                {
                    Quality = row["QUALITY"],
                    Fabric = row["FABRIC"],
                    Colour = row["Colour"],
                    Print = row["Print"],
                    TotalQty = row["TotalQty"],
                    FailQty = row["fail"],
                    PassQty = row["Pass"],
                    RejectQty = row["Reject"],
                    VendorName = row["VendorName"],

                }).ToList();
                return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, data = new List<object>(), message = "No data available for the selected criteria." }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Spreading And Cutting Report

        public ActionResult SpreadingCuttingReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }


        public ActionResult GetSpreadingData(string StyleID, string KeyNo, string Color,
                string Type,
                string Fabric,
                string Print,
                string Quality,
                string Accessory,
                string Size,
                string DocketNo,
                string MarkerNo,
                string LayerNo, string Description, string FabricType)
        {

            var compCode = Session["CookieConnection"].ToString();
            DataSet ds = CR.GetSpreadingData(compCode, StyleID, KeyNo, Color, Type, Fabric, Print, Quality, Accessory, Size, DocketNo, MarkerNo, LayerNo, Description, FabricType);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion Spreading And Cutting Report

        #region Defect wise Finshing Report

        public ActionResult DefectWiseFinishingReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult BindDefectWiseFinshing(string BuyerID, string StyleID, string Description, string Fabric, string Color,
             string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            try
            {
                DataTable dt = CR.BindDefectWiseFinshing(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

                if (dt.Rows.Count > 0)
                {
                    var Result = dt.AsEnumerable().Select(row => new
                    {
                        HourNumber = row["HourNumber"],
                        TotalOutput = row["TotalOutput"],
                        DefectName = row["Reason"],
                        TotalDefects = row["TotalDefects"],
                        DHU_Percentage = row["DHU_Percentage"]
                    }).ToList();

                    return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = new List<object>(), message = "No data available for the selected criteria." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new List<object>(), message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion  Defect wise Finshing Report

        #region Fabric Endbit Wise Report

        public ActionResult FabriEndbitWise(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult BindEndbitFabricWise(string BuyerID, string StyleID, string Description, string Fabric, string Color,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            try
            {
                DataTable dt = CR.BindEndbitFabricWise(BuyerID, StyleID, Description, Fabric, Color, Print, QualityID, KeyNo, MType,
                                                        AccessoryID, AccType, Size);

                if (dt.Rows.Count > 0)
                {
                    var Result = dt.AsEnumerable().Select(row => new
                    {
                        //Date = row["Date"],
                        Balance = row["Balance"],
                        SobarNo = row["SobarNo"],
                        Role_No = row["Role_No"],
                        Size = row["Size"],
                        RollNo = row["Role_No"],
                        PartName = row["Part Name"],
                        EndBit = row["EndBit"],
                        Lot_No = row["Lot_No"],
                        CutNo = row["Cut No"],
                    }).ToList();
                    return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = new List<object>(), message = "No data available for the selected criteria." }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new List<object>(), message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Fabric Endbit Wise Report

        #region Fabric Relaxation Report

        public ActionResult FabricRelaxation(string KeyNo)
        {
            BuyerOrder_Data Buyer = new BuyerOrder_Data();
            var Data = Buyer.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = Data.BuyerID;
            ViewBag.StyleID = Data.StyleID;
            ViewBag.Key_number = Data.Key_number;
            return View();
        }

        [HttpGet]
        public JsonResult GetFabricRelaxation(
                                            string BuyerID, string StyleID, string Description, string Fabric, string Color,
                                            string Print, string QualityID, string KeyNo, string MType, string AccessoryID,
                                            string AccType, string Size)
        {
            try
            {
                DataTable dt = CR.GetFabricRelaxationData(BuyerID, StyleID, Description, Fabric, Color,
                                                       Print, QualityID, KeyNo, MType, AccessoryID, AccType, Size);

                if (dt.Rows.Count > 0)
                {
                    var list = dt.AsEnumerable().Select(r => new
                    {
                        Role_No = r["Role_No"]?.ToString(),
                        Date = r["Date"]?.ToString(),
                        In_Date = r["In_Date"]?.ToString(),
                        In_Time = r["In_Time"]?.ToString(),
                        In_Relaxation = r["In_Relaxation"]?.ToString(),
                        Due_Date = r["Due_Date"]?.ToString(),
                        Due_Time = r["Due_Time"]?.ToString(),
                        Exit_Date = r["Exit_Date"]?.ToString(),
                        Exit_Time = r["Exit_Time"]?.ToString()
                    }).ToList();

                    return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "No data found." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        #endregion Fabric Relaxation Report
    }
}