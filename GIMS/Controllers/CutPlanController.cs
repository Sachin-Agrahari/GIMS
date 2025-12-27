using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess;
using Newtonsoft.Json;
using EntityClass;
using GIMS.Models;

namespace GIMS.Controllers
{
    public class CutPlanController : Controller
    {
        // CutParts_Data CPD = new CutParts_Data();

        CutPlan CP = new CutPlan();
        // GET: CutPlan
        public ActionResult Index()
        {
            return View();
        }

        #region CutJob
        public ActionResult CutJob()
        {

            return View();
        }

        //public ActionResult CutJobData()
        //{
        //    DataTable dt = CPD.CutJobData();
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result);
        //}
        //public ActionResult BindMasterData()
        //{
        //    DataSet ds = CPD.BindMasterData();
        //    var result = JsonConvert.SerializeObject(ds);
        //    return Json(result,JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult BindBuyerData(string searchTerm)
        //{
        //    DataTable dt = CPD.BindBuyerData(searchTerm);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}
        #endregion CutJob


        #region CuttingPlan
        public ActionResult CuttingPlan(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult CuttingReport()
        {
            return View();
        }

        public ActionResult CuttingCPLReport()
        {
            return View();
        }

        public ActionResult GetBuyer(string BuyerId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetBuyer(compCode, BuyerId == "" ? 0 : Convert.ToInt32(BuyerId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public ActionResult GetStyleBuyerWise(string BuyerID, string StyleId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetStyleBuyerWise(compCode, BuyerID, StyleId == "" ? 0 : Convert.ToInt32(StyleId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetLineNo(string CompCode)
        {
            DataTable dt = CP.GetLineNo(CompCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetKeyNumberStyleWise(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetKeyNumberStyleWise(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BindDocektNo(string BuyerID, string StyleID, string KeyId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.BindDocektNo(compCode, BuyerID, StyleID, KeyId);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public ActionResult GetFabric(string BuyerID, string StyleID, string DocketNo, string MatType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataSet ds = CP.GetFabric(compCode, BuyerID, StyleID, DocketNo, MatType);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetColor(string BuyerID, string StyleID, string ChallanNo, string Fabric, string MatType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetColor(compCode, BuyerID, StyleID, ChallanNo, Fabric, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPrint(string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string MatType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetPrint(compCode, BuyerID, StyleID, ChallanNo, Fabric, Color, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetQuality(string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string MatType, string Print)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetQuality(compCode, BuyerID, StyleID, ChallanNo, Fabric, Color, MatType, Print);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetType(string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string Print, string Quality, string MatType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetType(compCode, BuyerID, StyleID, ChallanNo, Fabric, Color, Print, Quality, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDescription(string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetDescription(compCode, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SetSizeAndOrderQty(string DocektNo, string Fabric, string Color, string Type, string StyleID, string BuyerID, string MatType, string Quality, string Print = "0", string Description = "")
        {
            DataSet ds = CP.SetSizeAndOrderQty(DocektNo, Fabric, Color, Print, Type, StyleID, BuyerID, MatType, Quality, Description);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageCuttingPlanData(List<CutPlanRatio> CutRatioData, string DocektNo, string Type, string Fabric, string Color, string Print, string Style, string Buyer,
         string KeyNo, string DocumentNo, string SaveMode, string Quality, string MatType, string deleteCutPlanId, string Description)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                var userName = Session["LoginName"].ToString();
                int r = CP.ManageCuttingPlanData(CutRatioData, DocektNo, Type, Fabric, Color, Print, Style, Buyer, KeyNo, CompCode, userName, DocumentNo, SaveMode, Quality, MatType, deleteCutPlanId, Description);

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


        //public ActionResult ManageCuttingPlanData(List<CutPlanRatio> CutRatioData, string DocektNo, string Type, string Fabric, string Color, string Print, string Style, string Buyer,
        //    string KeyNo,string DocumentNo,string SaveMode,string Quality,string MatType)
        //{
        //    try
        //    {
        //        var CompCode = Session["CookieConnection"].ToString();
        //        var userName = Session["LoginName"].ToString();
        //        int r = CP.ManageCuttingPlanData(CutRatioData, DocektNo, Type, Fabric, Color, Print, Style, Buyer, KeyNo, CompCode, userName, DocumentNo, SaveMode, Quality, MatType);

        //        if (r > 0)
        //        {
        //            return Json(new { status = "success", message = "Data saved successfully!" });
        //        }
        //        else
        //        {
        //            return Json(new { status = "error", message = "Error saving data." });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return View("ErrorView");
        //    }
        //}


        public ActionResult GenerateDocumentNo()
        {
            var CompCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GenerateDocumentNo(CompCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        #endregion CuttingPlan

        public ActionResult GetLayerNoFromDocketNo(string Key_Number, string StyleId, string Fabric, string print, string Colour, string Quality, string Fabric_type)
        {
            DataTable CutDt = CP.GetLayerNoFromDocketNo(Key_Number, StyleId, Fabric, print, Colour, Quality, Fabric_type);
            var result = JsonConvert.SerializeObject(CutDt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CuttingReportPrint(string ChallanNo, int HeadID, string LayerNo)
        {
            try
            {
                if (string.IsNullOrEmpty(ChallanNo))
                {
                    return Json(new { status = "error", message = "Challan number is required." }, JsonRequestBehavior.AllowGet);
                }
                DataSet CutDt = CP.CuttingReports(ChallanNo, HeadID, LayerNo);
                var result = JsonConvert.SerializeObject(CutDt);
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult CuttingCPLReportPrint(string ChallanNo, int HeadID, string LayerNo)
        {
            try
            {
                if (string.IsNullOrEmpty(ChallanNo))
                {
                    return Json(new { status = "error", message = "Challan number is required." }, JsonRequestBehavior.AllowGet);
                }
                DataSet CutDt = CP.CuttingCPLReports(ChallanNo, HeadID, LayerNo);
                var result = JsonConvert.SerializeObject(CutDt);
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult GetlayerNoMarkerWise(string ChallanNo, int HeadID)
        {
            try
            {
                if (string.IsNullOrEmpty(ChallanNo))
                {
                    return Json(new { status = "error", message = "Challan number is required." }, JsonRequestBehavior.AllowGet);
                }
                DataTable CutDt = CP.GetlayerNoMarkerWise(ChallanNo, HeadID);
                var result = JsonConvert.SerializeObject(CutDt);
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #region CuttingAllocation

        public ActionResult CuttingAllocation()
        {
            var CompCode = Session["CookieConnection"].ToString();
            ViewBag.CompCode = CompCode;
            return View();
        }


        public ActionResult GetMapTableData(string PlanDate, string compCode, string Status)
        {
            //var CompCode = Session["CookieConnection"].ToString();
            DataSet ds = CP.GetMapTableData(compCode, PlanDate, Status);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetMapPendingTableData(string compCode)
        {
            //var CompCode = Session["CookieConnection"].ToString();
            DataSet ds = CP.GetMapPendingTableData(compCode);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        //public ActionResult GetMapTableData(string PlanDate)
        //{
        //    var CompCode = Session["CookieConnection"].ToString();
        //    DataSet ds = CP.GetMapTableData(CompCode, PlanDate);
        //    var result = JsonConvert.SerializeObject(ds);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult GetMapTableData(string PlanDate)
        //{
        //    var CompCode = Session["CookieConnection"].ToString();
        //    DataTable dt = CP.GetMapTableData(CompCode, PlanDate);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}


        public ActionResult ManageMapTableData(List<CutPlanRatio> DataList, string PlanDate)
        {
            try
            {
                int r = CP.ManageMapTableData(DataList, PlanDate);
                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data saved successfully!" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = "Exception: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DeleteMapTabledata(string CutPlan, string DocketNo, string MarkerNo, string LayerNo)
        {
            try
            {
                int r = CP.DeleteMapTabledata(CutPlan, DocketNo, MarkerNo, LayerNo);
                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data Delete successfully!" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = "Exception: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion CuttingAllocation


        #region MarkerDetails

        public ActionResult GetEligibleBuyersForCutPlan(string BuyerId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetEligibleBuyersForCutPlan(compCode, BuyerId == "" ? 0 : Convert.ToInt32(BuyerId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetEligibleStyleForCutPlan(string BuyerID, string StyleId)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetEligibleStyleForCutPlan(compCode, BuyerID, StyleId == "" ? 0 : Convert.ToInt32(StyleId));
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult MarkerDetails(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;

            User_Right Rights = new User_Right();
            string UserName = "";
            if (VaildCheck.CheckLogin() == 1)
            {
                UserName = HttpContext.Session["LoginName"].ToString();
            }

            DataTable Rdt = Rights.GetPermissions(UserName, "ActualCutPlan");

            ViewBag.Premission = Rdt.Rows.Count == 0 ? 0 : 1;

            ViewBag.ShowActualColumns = ViewBag.Premission == 1;

            return View();
        }

        public ActionResult GetMarkerDetails(string KeyNo, string Fabric, string Color, string StyleID, string BuyerID, string MatType, string Quality, string Print = "0")
        {
            //User_Right Rights = new User_Right();
            //string UserName = "";
            //if(VaildCheck.CheckLogin() == 1)
            //{
            //    UserName = HttpContext.Session["LoginName"].ToString();
            //}

            //DataTable Rdt = Rights.GetPermissions(UserName, "ActualCutPlan");

            //ViewBag.Premission = Rdt.Rows.Count == 0 ? 0 : 1;

            //ViewBag.ShowActualColumns = ViewBag.Premission == 1;

            //DataView DV = Rdt.DefaultView;
            //DV.RowFilter = " PermissionName = 'PRODUCTION' ";
            //ViewBag.Prod = DV.Count == 0 ? 0 : 1;

            DataTable dt = CP.GetMarkerDetails(KeyNo, Fabric, Color, StyleID, BuyerID, MatType, Quality, Print);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        #endregion MarkerDetails


        #region QA Points Removal

        public ActionResult QaPointsRemoval(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }


        public ActionResult GetDefectType(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetDefectType(BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID,
                                                    PrintID, QualityID, AccessoryID, Type, SizeID);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPointsRemovalDetails(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID, string DefectType)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetPointsRemovalDetails(BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID,
                                                    PrintID, QualityID, AccessoryID, Type, SizeID, DefectType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageRemovalDetailsData(List<RemovalPoints> FinalData)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                var userName = Session["LoginName"].ToString();
                int r = CP.ManageRemovalDetailsData(CompCode, userName, FinalData);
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


        #endregion QA Points Removal       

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

        public ActionResult GetFabricData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetFabricData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetAccessoryData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = CP.GetAccessoryData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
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
            DataTable dt = CP.GetMarkerLayerPlanNo(compCode, BuyerID, StyleID, Accessory, KeyNo, Color, Type, Fabric, Print, Quality, Mattype, Size);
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
                string LayerNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataSet ds = CP.GetCuttingReportDetails(compCode, StyleID, KeyNo, Color, Type, Fabric, Print, Quality, Accessory, Size, DocketNo, MarkerNo, LayerNo);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion Cutting Numbring Report


        #region FabricLayering

        public ActionResult FabricLayering()
        {
            var CompCode = Session["CookieConnection"].ToString();
            ViewBag.CompCode = CompCode;
            return View();
        }

        public ActionResult FabricLayeringDetails()
        {
            return View();
        }

        public ActionResult GetMapTableAllocationData(string PlanDate, string compCode, string Status)
        {
            try
            {
                DataSet ds = CP.GetMapTableAllocationData(PlanDate, compCode, Status);
                var result = JsonConvert.SerializeObject(ds);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetFabricLayeringDetails(string LineID, string PlanNo, string MarkerNo, string LayerNo)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                DataTable dt = CP.GetFabricLayeringDetails(
                    LineID, PlanNo, MarkerNo, LayerNo, CompCode
                );
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetTagDetail(string PlanNo, string MarkerNo, string LayerNo)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                DataTable dt = CP.GetTagDetail(
                    PlanNo, MarkerNo, LayerNo, CompCode
                );
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetFabricLayeringBaledata(string KeyNumber, string PlanNo, string MarkerNo, string LayerNo)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                DataTable dt = CP.GetFabricLayeringBaledata(KeyNumber, PlanNo, MarkerNo, LayerNo);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SaveFabricConsumption(List<tblFabricRoll> model)
        {
            if (model == null || model.Count == 0)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Fabric roll data Empty!!"
                });
            }

            try
            {
                DataTable dt = CP.InsertFabricConsumtion_List(model);

                string result = "";

                if (dt.Rows.Count > 0 && dt.Columns.Count > 0)
                {
                    result = dt.Rows[0][0].ToString(); 
                }

                if (result == "Fabric Consumption Successfully Saved")
                {
                    return Json(new
                    {
                        Status = true,
                        Message = result
                    });
                }
                else
                {
                    return Json(new
                    {
                        Status = false,
                        Message = result
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Server Error",
                    Error = ex.Message
                });
            }
        }

        public ActionResult DeleteDetailsdata(string rowId)
        {
            try
            {
                var CompCode = Session["CookieConnection"].ToString();
                DataTable dt = CP.DeleteDetailsdata(rowId);
                string result = "";
                if (dt.Rows.Count > 0 && dt.Columns.Count > 0)
                {
                    result = dt.Rows[0][0].ToString();
                }

                if (result == "Record Deleted")
                {
                    return Json(new
                    {
                        Status = true,
                        Message = result
                    });
                }
                else
                {
                    return Json(new
                    {
                        Status = false,
                        Message = result
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Server Error",
                    Error = ex.Message
                });
            }
        }

        
        public ActionResult ManageSpreaderCutter(ManageSpreaderCutterModel model)
        {
            if (model == null)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Spreader & Cutter  data empty!!"
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                int result = CP.ManageSpreaderCutter(model);

                if (result  > 0)
                {
                    return Json(new
                    {
                        Status = true,
                        Message = "Record Saved SuccessFully !!"
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        Status = false,
                        Message = "Record Not Saved !!"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Server Error",
                    Error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        #endregion  FanbricLayering

    }
}