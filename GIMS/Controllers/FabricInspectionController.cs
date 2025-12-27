using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class FabricInspectionController : Controller
    {

        Fabric_Point_Data objFourPoint = new Fabric_Point_Data();
        Grn_Fab_Data objFabData = new Grn_Fab_Data();
        // GET: FabricInspection
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FabricInspectionReport()
        {
            return View();
        }


        #region LotEntryReport

        public ActionResult LotEntryReport(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }
        
        public ActionResult GetLotEntry(string keyNo, int StyleId, int Fabric, int Color, int Print, int Quality, int Accessory, int Size, int TypeId, string MatType, string LoginType)
        {
            DataTable dt = objFabData.GetBaleNoWithKeyNo(keyNo, StyleId, Fabric, Color, Print, Quality, Accessory, Size, TypeId, MatType, LoginType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetUsedfabricDetails(string AccessoryId, string SizeId, string TypeId, string FabricId, string ColorId, string PrintId, string QualityId, string GrnNo, string BaleNo, string LotNo)
        {
            DataTable dt = objFabData.GetUsedfabricDetails(AccessoryId, SizeId, TypeId, FabricId, ColorId, PrintId, QualityId, GrnNo, BaleNo, LotNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion LotEntryReport

        #region FabricInspectionReport
        public ActionResult FabricInspectionWorksheet(string KeyNo)
        {
            //string KeyNo = Request.QueryString["KeyNO"].ToString();
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult GetFabricInspectionRPT(string StyleId, string GrnNo, string Fabric, string Color, string Print, string Quality, string RefNo, string Report, string Accessory, string Size, string Type, string MatType, string Inspectiondate, string UserName)
        {
            DataSet ds = objFourPoint.GetFabricInspectionRPT(StyleId, GrnNo, Fabric, Color, Print, Quality, RefNo, Report, Accessory, Size, Type, MatType, Inspectiondate, UserName);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPenaltyPoint(string length, string width, string unitId, string defectPoints, string gsmBW)
        {
            DataTable dt = objFourPoint.GetPenaltyPoint(length,width,unitId,defectPoints,gsmBW);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        

        //public ActionResult GetFabricInspectionRPT(string StyleId, string GrnNo, string Fabric, string Color, string Print, string Quality, string RefNo, string Report,string Accessory,string Size,string Type,string MatType)
        //{
        //    DataSet ds = objFourPoint.GetFabricInspectionRPT(StyleId, GrnNo, Fabric, Color, Print, Quality, RefNo, Report,Accessory,Size,Type, MatType);
        //    var result = JsonConvert.SerializeObject(ds);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult GetFabricData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objFourPoint.GetFabricData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetAccessoryData(string BuyerID, string StyleID, string KeyNo)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objFourPoint.GetAccessoryData(compCode, BuyerID, StyleID, KeyNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetType(string BuyerID, string StyleID, string KeyNo, string Accessory)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objFourPoint.GetType(compCode, BuyerID, StyleID, KeyNo, Accessory);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetSize(string BuyerID, string StyleID, string KeyNo, string Accessory, string Type)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objFourPoint.GetSize(compCode, BuyerID, StyleID, KeyNo, Accessory, Type);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetBuyer()
        {
            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objFourPoint.GetBuyer(compCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBuyerStyleSearch(int BuyerID)
        {
            DataTable dt = objFourPoint.GetBuyerStyleSearch(BuyerID);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult GetRefNoByStyle(int StyleId)
        //{
        //    DataTable dt = objFourPoint.GetRefNoByStyle(StyleId);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult GetColorData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Accessory, string MatType)
        {
            DataTable dt = objFourPoint.GetColorData(BuyerID, StyleID, KeyNo, Fabric, Accessory, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPrintData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color)
        {
            DataTable dt = objFourPoint.GetPrintData(BuyerID, StyleID, KeyNo, Fabric, Color);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetQualityData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print)
        {
            DataTable dt = objFourPoint.GetQualityData(BuyerID, StyleID, KeyNo, Fabric, Color, Print);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetGrnData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print, string Quality)
        {
            DataTable dt = objFourPoint.GetGrnData(BuyerID, StyleID, KeyNo, Fabric, Color, Print, Quality);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetRefNoByStyle(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType)
        {
            DataTable dt = objFourPoint.GetRefNoByStyle(StyleId, Fabric, Color, Print, Quality, GrnNo, Accessory, Type, Size, MatType);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetInspectiondate(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType, string RefNo)
        {
            DataTable dt = objFourPoint.GetInspectiondate(StyleId, Fabric, Color, Print, Quality, GrnNo, Accessory, Type, Size, MatType, RefNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEnterByName(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType, string RefNo)
        {
            DataTable dt = objFourPoint.GetEnterByName(StyleId, Fabric, Color, Print, Quality, GrnNo, Accessory, Type, Size, MatType, RefNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion FabricInspectionReport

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


        public ActionResult GetEligibleBuyers(string BuyerId)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetEligibleBuyers(compCode, BuyerId == "" ? 0 : Convert.ToInt32(BuyerId));
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }


        public ActionResult GetEligibleStyle(string BuyerID, string StyleId)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetEligibleStyle(compCode, BuyerID, StyleId == "" ? 0 : Convert.ToInt32(StyleId));
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }


        public ActionResult GetKeyNumberStyleWise(string BuyerID, string StyleID, string KeyNo)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetKeyNumberStyleWise(compCode, BuyerID, StyleID, KeyNo);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }


        public ActionResult GetDefectType(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetDefectType(BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID,
                                                        PrintID, QualityID, AccessoryID, Type, SizeID);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }

        public ActionResult GetPointsRemovalDetails(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID, string DefectType, string DefectName)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetPointsRemovalDetails(BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID,
                                                        PrintID, QualityID, AccessoryID, Type, SizeID, DefectType, DefectName);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }



        public ActionResult ManageRemovalDetailsData(List<RemovalPoints> FinalData)
        {
            try
            {
                //List<RemovalPoints> FinalDatannShort = FinalData.Sort(x => x.d);
                var CompCode = Session["CookieConnection"].ToString();
                var userName = Session["LoginName"].ToString();
                int r = objFourPoint.ManageRemovalDetailsData(CompCode, userName, FinalData);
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

        #region LabEntry

        public ActionResult LabEntry(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        
        public ActionResult GetLabDetails(string StyleID,
           string Fabric, string Color, string Print, string Quality, string BaleId)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetLabDetails(compCode, StyleID, Fabric, Color,
                    Print, Quality, BaleId);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }

        public ActionResult GetCSV()
        {
            try
            {

                DataTable dt = objFourPoint.GetCSV();
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }

        public ActionResult GetBaleNo(string StyleID,
                  string Fabric, string Color, string Print, string Quality)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                DataTable dt = objFourPoint.GetBaleNo(compCode, StyleID, Fabric, Color,
                    Print, Quality);
                var result = JsonConvert.SerializeObject(dt);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }

        public ActionResult ManageLabEntryData(List<LabEntry> labEntries)
        {

            try
            {
                //List<RemovalPoints> FinalDatannShort = FinalData.Sort(x => x.d);
                var CompCode = Session["CookieConnection"].ToString();
                var userName = Session["LoginName"].ToString();
                int r = objFourPoint.ManageLabEntryData(CompCode, labEntries, userName);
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


        #endregion LabEntry

        #region Cutting manager Pending And Approvel starts

        public ActionResult CuttingManager(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        [HttpGet]
        public ActionResult Cutting_Manager(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID, string ColorID, string PrintID, string QualityID, string SizeID, string Type, string AccessoryID)
        {
            try
            {
                DataTable dt = objFourPoint.GetPointSlabdata(BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID, PrintID, QualityID, SizeID, Type, AccessoryID);

                var Result = dt.AsEnumerable().Select(row => new
                {
                    FromPoint = row["FP"],
                    ToPoint = row["TP"],
                    TotalQuantity = row["TotalQuantity"],
                    ID = row["Bale_ids"],
                    RequiredPer = row["CuttingManager_Required_Per"],
                    Remarks = row["CuttingManager_Required_Remark"]
                }).ToList();

                return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveCuttingManager(string ID, string BuyerID, string StyleID, string KeyNo, string Mattype,
                                        string FabricID, string ColorID, string PrintID, string QualityID,
                                        string AccessoryID, string Type, string SizeID, string PenalityPointSlab,
                                        string TotalQuantity, string RequiredPercent, string RequiredQuantity,
                                        string Remarks, string RowIndex)
        {
            try
            {
                if (string.IsNullOrEmpty(ID))
                    return Json(new { success = false, message = "Invalid record ID" });
                var userName = Session["LoginName"].ToString();
                bool isUpdated = objFourPoint.SaveCuttingManager(ID, BuyerID, StyleID, KeyNo, Mattype, FabricID, ColorID, PrintID, QualityID, AccessoryID, Type, SizeID,
                                                                    PenalityPointSlab, TotalQuantity, RequiredPercent, RequiredQuantity, Remarks, RowIndex, userName);

                if (isUpdated)
                    return Json(new { success = true, message = "Data saved successfully" });
                else
                    return Json(new { success = false, message = "No rows updated" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }




        public ActionResult Merchant_Review(string KeyNo)
        {
            BuyerOrder_Data objKey = new BuyerOrder_Data();
            var StyleData = objKey.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }


        [HttpGet]
        public ActionResult GetPendingApprovals(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string SizeID, string Type,
            string AccessoryID, string Status, string Fromdate, string Todate)
        {
            DataTable dt = new DataTable();
            dt = objFourPoint.GetPendingApprovels(FabricID, PrintID, QualityID, StyleID, StyleID, Status, Fromdate, Todate);
            if (dt.Rows.Count > 0)
            {
                var Result = dt.AsEnumerable().Select(row => new
                {
                    Fabric = row["FABRIC"],
                    Print = row["Prints"],
                    Colour = row["Colour"],
                    Quality = row["QUALITY"],
                    Size = row["Size"],
                    Type = row["TYPE"],
                    Style = row["Style"],
                    FabricID = row["FabricID"],
                    PrintID = row["PrintID"],
                    ColourID = row["ColourID"],
                    QualityID = row["QualityID"],
                    AccessoryID = row["AccessoryID"],
                    SizeID = row["SizeID"],
                    TypeID = row["TypeID"],
                    StyleID = row["StyleID"]

                }).ToList();
                return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "No Data Found " }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Merchant_Reviews(string FabricID, string PrintID, string ColourID, string QualityID, string SizeID, string TypeID, string StyleID, string AccessoryID)
        {
            try
            {
                DataTable dt = objFourPoint.GetMerchantReviewData(FabricID, PrintID, ColourID, QualityID, SizeID, TypeID, StyleID, AccessoryID);

                var Result = dt.AsEnumerable().Select(row => new
                {
                    FromPoint = row["FP"],
                    ToPoint = row["TP"],
                    TotalQuantity = row["TotalQuantity"],
                    ID = row["Bale_ids"],
                    RequiredPer = row["CuttingManager_Required_Per"],
                    Remarks = row["CuttingManager_Required_Remark"],
                    M_Remarks = row["M_Remarkes"],
                    IsApproved = row["IsApproved"]

                }).ToList();
                return Json(new { success = true, data = Result, message = "Data loaded successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveMerchantReview(string ID, string Approval, string MerchantRemark)
        {
            try
            {

                if (string.IsNullOrEmpty(ID))
                {
                    return Json(new { success = false, message = "Invalid record ID" });
                }
                var userName = Session["LoginName"].ToString();
                bool isUpdated = objFourPoint.UpdateMerchantReview(ID, Approval, MerchantRemark, userName);

                if (isUpdated)
                {
                    return Json(new { success = true, message = "Data saved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "No rows updated" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion Cutting manager Pending And Approvel End
        
        [HttpPost]
        [AllowAnonymous]
        public ActionResult MyPdfResult(string pdfname = null)
        {
            string embed = "<object data=\"{0}\" type=\"application/pdf\" width=\"500px\" height=\"300px\">";
            embed += "If you are unable to view file, you can download from <a href = \"{0}\">here</a>";
            embed += " or download <a target = \"_blank\" href = \"http://get.adobe.com/reader/\">Adobe PDF Reader</a> to view the file.";
            embed += "</object>";
            embed = "<div style=\"width:100%\"> FABRIC INSPECTION REPORT </div>";
            TempData["Embed"] = string.Format(embed, VirtualPathUtility.ToAbsolute("~/Files/pdf.pdf"));

            return View();
        }

        public ActionResult FabricDefectGraph()
        {
            // Example Data
            var reportData = new List<Defect>
            {
                new Defect { ID = "WE-10", Name = "Distortion", X = 0.2, Y = 5, Color = "cyan" },
                new Defect { ID = "WE-43", Name = "Needle Line", X = 0.4, Y = 15, Color = "purple" },
                new Defect { ID = "WE-53", Name = "Softner Patches", X = 1.2, Y = 25, Color = "cyan" },
                // Add more defects...
            };

            return View(reportData);
        }

        public class Defect
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public double X { get; set; }
            public double Y { get; set; }
            public string Color { get; set; }
        }
    }
}