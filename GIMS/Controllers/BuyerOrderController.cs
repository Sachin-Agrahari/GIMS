using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using DataAccess;
using EntityClass;
using Newtonsoft.Json;

namespace GIMS.Controllers
{
    public class BuyerOrderController : Controller
    {
        General objGe = new General();
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        Colour_Data objColour = new Colour_Data();
        Print_Data objPrint = new Print_Data();

        public JsonResult GetOrderDesc(string Key_number, int? Style, int? Print, int? Colour)
        {
            var DescList = from EOD in objBuyerOrder.GetExport_Order_Detail(Key_number)
                                    .Where(x => Style == null || x.STYLE == Style)
                                    .Where(t => Colour == null || Colour == t.COLOUR)
                                    .Where(t => Print == null || Print == t.PRINT)
                           group EOD by EOD.DESCRIPTION into g
                           select new
                           {
                               DESCRIPTION = g.First().DESCRIPTION
                           };


            return Json(DescList);
        }

        public JsonResult GetOrderPrints(string Key_number, int? Style, string Desc, int? Colour)
        {
            var EOD_PRINT = from EOD in objBuyerOrder.GetExport_Order_Detail(Key_number)
                                    .Where(x => Style == null || x.STYLE == Style)
                                    .Where(t => Colour == null || Colour == t.COLOUR)
                                    .Where(t => Desc == null || Desc == t.DESCRIPTION)
                            group EOD by EOD.PRINT into g
                            select new
                            {
                                PRINT = g.First().PRINT
                            };

            var PrintList = from EOD in EOD_PRINT
                            join PRINT in objPrint.GetPrints() on EOD.PRINT equals PRINT.id
                            select new
                            {
                                PrintID = PRINT.id,
                                Print = PRINT.Print,
                            };

            return Json(PrintList);
        }

        public JsonResult GetOrderColours(string Key_number, int? Style, string Desc, int? print)
        {
            var EOD_Colour = from EOD in objBuyerOrder.GetExport_Order_Detail(Key_number)
                                   .Where(x => Style == null || x.STYLE == Style)
                                   .Where(t => print == null || print == t.PRINT)
                                   .Where(t => Desc == null || Desc == t.DESCRIPTION)
                             group EOD by EOD.COLOUR into g
                             select new
                             {
                                 COLOUR = g.First().COLOUR
                             };

            var ColourList = from EOD in EOD_Colour
                             join Colour in objColour.GetColours() on EOD.COLOUR equals Colour.id
                             select new
                             {
                                 ColourID = Colour.id,
                                 Colour = Colour.NAME,
                             };

            return Json(ColourList);
        }

        public JsonResult GetOrderSizes(string Key_number, int Style)
        {
            var EOD_Size = from EOD in objBuyerOrder.GetStyleSize(Key_number, Style)
                           select new
                           {
                               Size = EOD.Size
                           };

            return Json(EOD_Size.ToList());
        }
        // GET: /BuyerOrder/
        public ActionResult ConfirmOrder()
        {
            return View();
        }

        // GET: /BuyerOrder/Details/5
        public ActionResult ConfirmOrderQty(string Key_number)
        {
            if (Key_number == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var Obj_BuyerOrder = objBuyerOrder.GetStyleQtyData(Key_number);
            if (Obj_BuyerOrder == null)
            {
                return HttpNotFound();
            }
            return View(Obj_BuyerOrder);
        }

        public ActionResult GroupStyle(string Key_number)
        {
            ViewBag.FRStyleId = objBuyerOrder.GetFR_KeyStyle(Key_number).StyleID;
            ViewBag.FRKey_No = objBuyerOrder.GetFR_KeyStyle(Key_number).Key_number;

            ViewBag.BuyerID = objBuyerOrder.GetStyleQtyData(Key_number).BuyerID;
            ViewBag.Buyer = objBuyerOrder.GetStyleQtyData(Key_number).Buyer;
            ViewBag.StyleNo = objBuyerOrder.GetStyleQtyData(Key_number).MainStyleNo;
            ViewBag.Key_number = Key_number;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult GroupStyleUpdate(string Key_Number, string Main_Key_Number)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                sb.Append(objBuyerOrder.UpdateGroupStyle(Key_Number, Main_Key_Number));

            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }
            return Content(sb.ToString());
        }


        public ActionResult FR_Report(int StyleID)
        {
            ViewBag.StyleID = StyleID;
            return View();
        }

        public ActionResult FR_ReportData(int StyleID)
        {
            var tak = objBuyerOrder.GetFR_StyleReport(StyleID).AsEnumerable().ToArray();
            int rowcnt = 0;
            var result = from c in tak
                         select new string[] {
                           Convert.ToString(++rowcnt),
                           Convert.ToString(c["Buyer"]),
                           Convert.ToString(c["Key_number"]),
                           Convert.ToString(c["Styleno"]),
                           Convert.ToString(c["FR_KeyNumber"]),
                           Convert.ToString(c["FR_StyleNO"]),
                           Convert.ToString(c["ExFactoryDate"]),
                           Convert.ToString(c["Shipped_Date"]),
                           Convert.ToString(c["Status"]),
                           Convert.ToString(c["OrderQty"]),
                           Convert.ToString(c["Shipped_Quantity"])
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Key_numberSettings(string Key_number)
        {
            //ViewBag.Stop_MerbudMail = GetStyleQtyData.Key_numberSettings(Key_number).Stop_MerbudMail;
            //ViewBag.Key_number = Key_number;
            //En_BuyerOrder En_BuyerOrder = new En_BuyerOrder();
            En_BuyerOrder En_BuyerOrder = objBuyerOrder.GetStyleQtyData(Key_number);
            if (En_BuyerOrder == null)
                En_BuyerOrder = new En_BuyerOrder();
            return View(En_BuyerOrder);
        }



        public ActionResult Key_numberSettingsUpdate(En_BuyerOrder objbuyer)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (objbuyer.Stop_MerbudMail_Remarks == "")
                {
                    sb.Append("Enter Remark ");
                }
                else
                {
                    sb.Append(objBuyerOrder.UpdateKey_numberSettings(objbuyer));
                }

            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }
            return Content(sb.ToString());
        }

        public ActionResult StyleDetail(string Key_number)
        {
            var AdminLogin = 0;
            if (VaildCheck.CheckLogin() == 1)
            {
                General ObjG = new General();
                AdminLogin = ObjG.GetAdmin();
            }
            if (AdminLogin == 0)
            {
                return Redirect("~/LoginNew.aspx");
            }

            if (Key_number != "" && Key_number != null)
                ViewBag.KeyNumber = Key_number;
            else
            {
                User_Right objUr = new User_Right();
                ViewBag.KeyNumber = objUr.DefaultKeyNo(objGe.GetUser());
            }
            return View();
        }


        public ActionResult POConfirmation(string Key_Number, string StyleID)
        {
            ViewBag.Key_Number = Key_Number;
            ViewBag.StyleID = StyleID;
            return View();
        }


        public ActionResult POConfirmationData(string Key_Number, int StyleID)
        {
            var tak = objBuyerOrder.GetBuyerPOData(Key_Number, StyleID).AsEnumerable().ToArray();
            return Json(new { d = tak }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult POConfirmationSave(En_BuyerOrder[] Buyer_Po)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            Style_Document objStyleDoc = new Style_Document();

            foreach (En_BuyerOrder ObjBuyerOrder in Buyer_Po.ToList())
            {
                if (objStyleDoc.GetStyle_links(ObjBuyerOrder.Key_number, ObjBuyerOrder.StyleID).ToList().Count > 0)
                {
                    objBuyerOrder.GetBuyerPOData(ObjBuyerOrder, objGe.GetUser());
                }
                else
                {
                    sb.Append("upload signed copy");
                    return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BuyerOrderQtyBreakup(string KeyNumber)
        {
            ViewBag.KeyNumber = KeyNumber;
            return View();
        }

        public ActionResult BuyerOrderLeftOver(string KeyNumber, string MatType)
        {
            ViewBag.KeyNumber = KeyNumber;
            ViewBag.MatType = MatType;
            return View();
        }

        public ActionResult BuyerOrderLeftOverSave(List<En_BOM> buyerOrderDifference)
        {

            objBuyerOrder.SaveActLeftover(buyerOrderDifference, objGe.GetUser());
            //  BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            //var Data = ObjBuyerOrder.GetStyleLeftOverData(KeyNumber, MatType);
            //return Json(new { Data }, JsonRequestBehavior.AllowGet);
            return null;
        }

        public ActionResult BuyerOrderLeftOverClosingDashboard(int ShippedOnly, string MatType = "F")
        {
            GGWebService WService = new GGWebService();
            DataTable dtt = WService.GetPermissions("PENDING ACTIVITY", objGe.GetUser());
            DataView Dv = dtt.DefaultView;
            Dv.RowFilter = " PermissionName = 'LEFTOVERCLOSING_ALL' ";
            var ViewAll = 0;
            if (Dv.Count > 0)
            {
                ViewAll = 1;
            }

            ViewBag.UserID = objGe.GetUserID();
            ViewBag.ViewAll = ViewAll;
            ViewBag.MatType = MatType;
            ViewBag.ShippedOnly = ShippedOnly;
            return View();
        }


        public ActionResult BuyerOrderCuttingAvgClosing()
        {
            ViewBag.CompCode = objGe.GetLoginCompCode();
            return View();
        }


        public ActionResult BuyerOrderMatSplit()
        {
            ViewBag.CompCode = objGe.GetLoginCompCode();
            return View();
        }

        public ActionResult BuyerOrderMatSplitSave(En_BOM[] objBom)
        {
            foreach (var bom in objBom)
            {

            }
            return View();
        }

        public ActionResult StyleColourWiseCatelogue(string Key_number)
        {
            ViewBag.KeyNumber = Key_number;
            return View();
        }

        #region StyleUpdate

        public ActionResult StyleUpdate()
        {
            return View();
        }

        public ActionResult UpdateNewStyle(En_BuyerOrder UpdateStyle)
        {
            string result = objBuyerOrder.UpdateNewStyle(UpdateStyle);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion StyleUpdate

        #region ShowExcelCopyData

        public ActionResult ShowCopyExcelData()
        {
            return View();
        }

        public ActionResult ManageCopyExcelData(List<ExcelCopyData> ExcelCopyData)
        {
            var res = "";
            int result = objBuyerOrder.ManageCopyExcelData(ExcelCopyData);
            if (result > 0)
            {
                res = "Recorde Saved SuccessFully !!";
            }
            else
            {
                res = "Style Is Already Exists !!";
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetExcelFilterData(string Styles)
        {
            DataSet ds = objBuyerOrder.GetExcelFilterData(Styles);
            var result = Newtonsoft.Json.JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageSizeScaleExalData(List<ManageExalData> SizeScaleData)
        {
            var res = "";
            int result = objBuyerOrder.ManageSizeScaleExalData(SizeScaleData);
            if (result > 0)
            {
                res = "Recorde Saved SuccessFully !!";
            }
            else
            {
                res = "Style Is Already Exists !!";
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageFinalExcelData(List<En_BuyerOrder> ExcelCopydata)
        {
            var res = "";
            int result = objBuyerOrder.ManageFinalExcelData(ExcelCopydata, HttpContext.Session["LoginName"]?.ToString());
            if (result > 0)
            {
                res = "Recorde Saved SuccessFully !!";
            }
            else
            {
                res = "Style Is Already Exists !!";
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        #endregion ShowExcelCopyData

        #region ImportExcelData

        public ActionResult ImportExcel()
        {
            return View();
        }

        public ActionResult ManageImportExcelData(List<ExcelImportData> ExcelImportData)
        {
            var res = "";
            int result = objBuyerOrder.ManageImportExcelData(ExcelImportData);
            if (result > 0)
            {
                res = "Recorde Saved SuccessFully !!";
            }
            else
            {
                res = "Style Is Already Exists !!";
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        #endregion ImportExcelData

        #region Export Order PackingList

        public ActionResult ExportOrderPackingList()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetSystemSizes(string StyleID)
        {
            try
            {
                var dt = objBuyerOrder.GetSystemSizesByStyleID(StyleID);
                var sizesList = new List<object>();

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    foreach (DataColumn col in dt.Columns)
                    {
                        var columnName = col.ColumnName;
                        var sizeValue = row[columnName]?.ToString();

                        if (!string.IsNullOrEmpty(sizeValue))
                        {
                            sizesList.Add(new
                            {
                                SizeCode = columnName,
                                SizeName = sizeValue
                            });
                        }
                    }
                }
                return Json(new { success = true, data = sizesList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult BindPoNumber(string StyleID)
        {
            try
            {
                var dt = objBuyerOrder.BindPoNumber(StyleID);
                if (dt.Rows.Count > 0)
                {
                    var list = dt.AsEnumerable().Select(row => new
                    {
                        PoNumber = row["PONUMBER"].ToString(),
                    }).ToList();

                    return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { message = "Data Not Found", success = false }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SavePackingList(PackingListSaveModel Entity)
        {
            try
            {
                if (Entity == null)
                {
                    return Json(new { success = false, message = "No data received" });
                }

                if (string.IsNullOrEmpty(Entity.StyleID))
                {
                    return Json(new { success = false, message = "StyleID is required" });
                }

                //if (string.IsNullOrEmpty(Entity.PoNumber))
                //{
                //    return Json(new { success = false, message = "PoNumber is required" });
                //}

                if (Entity.Rows == null || Entity.Rows.Count == 0)
                {
                    return Json(new { success = false, message = "No row data to save" });
                }

                bool isSuccess = objBuyerOrder.SaveOrUpdateExportOrderPackingList(Entity);

                if (isSuccess)
                {
                    return Json(new { success = true, message = "Packing list data saved successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save packing list data. Please check the data and try again." });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Controller Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

                string errorMessage = ex.Message.Contains("String")
                    ? "Data contains invalid characters or exceeds maximum length. Please check your input data."
                    : "Error saving packing list data: " + ex.Message;

                return Json(new { success = false, message = errorMessage });
            }
        }


        [HttpGet]
        public JsonResult GetPackingListByStyle(string styleId, string poNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(styleId))
                {
                    return Json(new { success = false, message = "StyleID is required" }, JsonRequestBehavior.AllowGet);
                }

                DataTable dt = objBuyerOrder.GetPackingListFromDatabase(styleId, poNumber);

                if (dt.Rows.Count > 0)
                {
                    var data = dt.AsEnumerable().Select(row => new
                    {
                        RowNumber = row["RowNumber"] != DBNull.Value ? Convert.ToInt32(row["RowNumber"]) : 0,
                        ColIndex = row["C_Index"] != DBNull.Value ? Convert.ToInt32(row["C_Index"]) : 0,
                        ColName = row["C_Name"]?.ToString() ?? "",
                        C_Value = row["C_Value"]?.ToString() ?? "",
                        Mapped_Size = row["Mapped_Size"]?.ToString() ?? ""
                    }).ToList();

                    return Json(new { success = true, data = data }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = true, data = new List<object>() }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading packing list: {ex.Message}");
                return Json(new { success = false, message = "Error loading packing list data: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeletePackingList(string StyleID, string PoNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(StyleID))
                {
                    return Json(new { success = false, message = "StyleID is required" });
                }

                bool isDeleted = objBuyerOrder.DeletePackingList(StyleID, PoNumber);

                if (isDeleted)
                {
                    return Json(new { success = true, message = "Packing list deleted successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete packing list" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting packing list: {ex.Message}");
                return Json(new { success = false, message = "Error deleting packing list: " + ex.Message });
            }
        }
        #endregion


        #region Export order tech pack start

        public ActionResult ExportOrderTechPack()
        {
            return View();
        }

        [HttpPost]
        public JsonResult SaveExcelData(List<Dictionary<string, string>> excelData, List<string> headers, string KeyNumber,
            string Description, string StyleID, string TechPackType, string Length, string Width, string Measurement)
        {
            try
            {
                if (excelData == null || excelData.Count == 0)
                {
                    return Json(new { success = false, message = "No data received from Excel" });
                }

                if (headers == null || headers.Count == 0)
                {
                    return Json(new { success = false, message = "No headers received from Excel" });
                }

                bool isSuccess = objBuyerOrder.SaveOrUpdateExportOrderTechPack(excelData, headers, KeyNumber, Description, StyleID,
                    TechPackType, Length, Width, Measurement);
                if (isSuccess)
                {
                    return Json(new { success = true, message = "Excel data saved successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save Excel data" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Controller Error: {ex.Message}");
                return Json(new { success = false, message = "Error saving Excel data: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetExportOrderTechPackData(string KeyNumber, string StyleID, string Descreption, string TechPackType,
            string Length, string Width)
        {
            if (Width == "select Mesurments")
            {
                Width = null;
            }
            DataTable dt = objBuyerOrder.GetExportOrderTechPackData(KeyNumber, StyleID, Descreption, TechPackType, Length, Width);

            if (dt.Rows.Count > 0)
            {
                var list = dt.AsEnumerable().Select(row => new
                {
                    Col_Name = row["C_Name"].ToString(),
                    Col_Value = row["C_Value"].ToString(),
                    StyleNo = row["StyleID"].ToString(),
                    KeyNumber = row["KeyNumber"].ToString(),
                    Descriptions = row["Descriptions"].ToString(),
                    RowNumber = row["RowNumber"].ToString(),
                    TechPackType = row["TechPackType"].ToString()
                }).ToList();

                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { message = "Data Not Found", success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteTechPack(string KeyNumber, string StyleID, string TechPackType, string Length, string Width,
            string Measurement)
        {
            if (string.IsNullOrEmpty(KeyNumber) || string.IsNullOrEmpty(StyleID) || string.IsNullOrEmpty(TechPackType))
            {
                return Json(new { message = "Invalid data provided", success = false }, JsonRequestBehavior.AllowGet);
            }

            bool isDeleted = objBuyerOrder.DeleteTechPackType(KeyNumber, StyleID, TechPackType, Length, Width, Measurement);

            if (isDeleted)
            {
                return Json(new { message = "TechPack deleted successfully", success = true }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { message = "Data not found or could not be deleted", success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult BindMesurment(string KeyNumber, string StyleID, string TechPackType)
        {
            DataTable dt = objBuyerOrder.BindMesurment(KeyNumber, StyleID, TechPackType);

            if (dt.Rows.Count > 0)
            {
                var list = dt.AsEnumerable().Select(row => new
                {
                    Length = row["Length"].ToString(),
                    Width = row["Width"].ToString(),
                    Measurement = row["Measurement"].ToString(),
                }).ToList();

                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { message = "Data Not Found", success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Export order tech pack end

        #region Measurement  Report

        public ActionResult TechPackMeasurementReport(string KeyNo)
        {
            var StyleData = objBuyerOrder.GetStyleQtyData(KeyNo);
            ViewBag.BuyerID = StyleData.BuyerID;
            ViewBag.StyleID = StyleData.StyleID;
            ViewBag.Key_number = StyleData.Key_number;
            return View();
        }

        public ActionResult GetTechPackMeasurmentReport(string StyleId, string Keyno, string TechPackType, string Size, string Date,string LineId)
        {
            try
            {
                var dt = objBuyerOrder.GetTechPackMeasurmentReport(StyleId,Keyno,TechPackType,Size,Date, LineId);
                if (dt.Rows.Count > 0)
                {
                    var result = JsonConvert.SerializeObject(dt);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { message = "Data Not Found", success = false }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Measurement  Report
    }
}