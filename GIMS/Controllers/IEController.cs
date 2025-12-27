
using DataAccess;
using EntityClass;
using GIMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{

    public class IEController : Controller
    {
        General objGen = new General();
        Plan_Data objPlan = new Plan_Data();
        PremisesU objPremises = new PremisesU();
        Stitch objstitch = new Stitch();
        IE objIE = new IE();

        public ActionResult Get_FR_Plan(string CompCode, string Date)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.Unit = objPremises.GetPremisesName(CompCode);
            ViewBag.Process = "Sewing";
            ViewBag.Date = Date != "" ? Date : DateTime.Now.ToString("dd-MMM-yyyy");
            return View();
        }

        public ActionResult Get_FR_PlanData(string compcode, string Process, string Date)
        {
            int rowcnt = 0;
            var result = from c in objPlan.GetPlaning_FR(compcode, Date, Date, null).Where(x => x.ManualEntry == 0)
                         select new string[] {
                           Convert.ToString(++rowcnt),
                           Convert.ToString(c.Line),
                           Convert.ToString(c.StyleNo),
                           Convert.ToString(c.Key_number),
                           Convert.ToString(c.Hour),
                           Convert.ToString(c.Operator),
                           Convert.ToString(c.Eff),
                           Convert.ToString(c.PlanQty),
                           Convert.ToString(c.Style)
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Get_PendingPlan()
        {
            return View();
        }
        public JsonResult Get_PendingPlanData(int page, int rows, string searchString)
        {
            var DataWithLine = from PR in objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403"))
                               join Plan in objPlan.GetPlaning_FR("", "", "", 0) on PR.CompCode equals Plan.CompCode
                               select new
                               {
                                   PlanDate = Plan.PlanDate.ToString("dd-MMM-yyyy"),
                                   N_CompCode = PR.N_CompCode,
                                   StyleNo = Plan.StyleNo == Plan.FR_StyleNO ? Plan.StyleNo : Plan.StyleNo + "<br/>(" + Plan.FR_StyleNO + ")",
                                   Key_no = Plan.Key_number,
                                   Desc = Plan.description,
                                   Line_No = Plan.Line,
                                   OP = Plan.Operator,
                                   hours = Plan.Hour,
                                   Eff = Plan.Eff,
                                   Days = Plan.Days,
                                   PlanPCS = Plan.PlanQty,
                                   Id = Plan.Id,
                                   Eff_Days = Plan.Eff_Days,
                                   Plan_Days = Plan.Plan_Days,
                                   ProdQty = Plan.ProdQty,
                                   Remark = Plan.Remark,
                                   IEReport = objPlan.GetManPower(Plan.PlanDate.ToString("dd-MMM-yyyy"), "SEWING", Plan.CompCode).Rows.Count > 0 ? 1 : 0
                               };

            var PlanDataWithLine = DataWithLine.Where(x => x.IEReport == 1);

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = PlanDataWithLine.Count();
            PlanDataWithLine = PlanDataWithLine.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                PlanDataWithLine = PlanDataWithLine.Where(m => m.StyleNo == searchString).ToList();
            }
            var jsonData = new
            {
                total = (int)Math.Ceiling((float)totalRecords / (float)rows),
                page,
                records = totalRecords,
                rows = PlanDataWithLine
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult ApprovedManualPlan(tblPlaning_FR[] Manual_Plan)
        {
            foreach (tblPlaning_FR IE in Manual_Plan.ToList())
            {
                objPlan.ApprovedManualPlan(IE.PlanQty, IE.Id, IE.Eff, objGen.GetUser());
            }
            return Content("true");
        }

        public ActionResult Get_ApprovalForNonContinuity()
        {
            return View();
        }
        public JsonResult Get_ApprovalForNonContinuityData(int page, int rows, string searchString)
        {
            var PlanDataWithLine = from PR in objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403"))
                                   join Plan in objPlan.GetPlaning_FR("", "", "", 1) on PR.CompCode equals Plan.CompCode
                                   select new
                                   {
                                       PlanDate = Plan.PlanDate.ToString("dd-MMM-yyyy"),
                                       N_CompCode = PR.N_CompCode,
                                       StyleNo = Plan.StyleNo == Plan.FR_StyleNO ? Plan.StyleNo : Plan.StyleNo + "<br/>(" + Plan.FR_StyleNO + ")",
                                       Key_no = Plan.Key_number,
                                       Desc = Plan.description,
                                       Line_No = Plan.Line,
                                       OP = Plan.Operator,
                                       hours = Plan.Hour,
                                       Eff = Plan.Eff,
                                       Days = Plan.Days,
                                       PlanPCS = Plan.PlanQty,
                                       Id = Plan.Id,
                                       Eff_Days = Plan.Eff_Days,
                                       Plan_Days = Plan.Plan_Days,
                                       Remark = Plan.Remark
                                   };

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = PlanDataWithLine.Count();
            PlanDataWithLine = PlanDataWithLine.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                PlanDataWithLine = PlanDataWithLine.Where(m => m.StyleNo == searchString).ToList();
            }
            var jsonData = new
            {
                total = (int)Math.Ceiling((float)totalRecords / (float)rows),
                page,
                records = totalRecords,
                rows = PlanDataWithLine
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ApprovedProductionBreak(tblPlaning_FR[] Manual_Plan)
        {
            foreach (tblPlaning_FR IE in Manual_Plan.ToList())
            {
                objPlan.ApprovedProductionBreak(IE.PlanQty, IE.Id, IE.Eff, objGen.GetUser(), IE.Reason);
            }
            return Content("true");
        }

        public ActionResult Prod_StyleTransfer(string CompCode, string Date)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.Date = Date;
            return View();
        }

        public ActionResult GetProd_Style(string compcode, string Date, string LineNo)
        {
            var enData = from en in objstitch.GetStitchEntry(1, compcode, LineNo, Date, Date, null, null, null, "", "", "", "")
                         group en by new { en.StyleNo, en.Colour, en.Print, en.Descr, en.Key_Number, en.Style, en.ColourID, en.PrintID } into g
                         select new
                         {

                             StyleNo = g.Key.StyleNo,
                             Colour = g.Key.Colour,
                             Print = g.Key.Print,
                             Descr = g.Key.Descr,
                             Pass = g.Sum(pc => (pc.Pass)),
                             Key_Number = g.Key.Key_Number,
                             Style = g.Key.Style,
                             ColourID = g.Key.ColourID,
                             PrintID = g.Key.PrintID,
                             id = g.Max(x => x.id)

                         };

            return Json(new
            {
                aaData = enData
            }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Prod_TransferData(List<tblStitchEntry> objStitch, int FromLineId, string CompCode, string Date, string Mode)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            General objGen = new General();

            if (objIE.CheckManpowerExists(CompCode, Date, "Sewing"))
            {
                sb.Append("IE Report Generated");
            }
            else
            {
                if (Mode == "Modify")
                {
                    foreach (var obj in objStitch)
                    {
                        tblStitchEntry _tblStitchEntry = objstitch.GetStitchEntry(1, CompCode, "", Date, Date, null, null, null, "", "", "", "", obj.id).First();

                        for (int i = obj.Pass; i < obj.Qty; i++)
                        {

                            var ret = objstitch.InsertStitchEntry(_tblStitchEntry.CompCode.ToUpper(), _tblStitchEntry.Line_no, _tblStitchEntry.Style, _tblStitchEntry.Line, _tblStitchEntry.Key_Number
                                     , _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy"), _tblStitchEntry.Shift, _tblStitchEntry.ColourID, _tblStitchEntry.PrintID, _tblStitchEntry.Size
                                     , _tblStitchEntry.Descr, "", "", 1, "", ""
                                     , "", "", "Auto-" + objGen.GetUser(), _tblStitchEntry.Operator, _tblStitchEntry.Party
                                     , null, _tblStitchEntry.OTOperator, _tblStitchEntry.OBOperation, _tblStitchEntry.LoginType
                                     , "", _tblStitchEntry.AlterID, _tblStitchEntry.OT_Hour, "", "", 0);

                            if (ret == "Balance Not Available In Production")
                            {
                                sb.Append(ret);
                                sb.Append(", Left Qty " + (obj.Qty - i));
                                break;

                            }
                            else if (ret != "Record save successfully")
                            {
                                sb.Append(ret);
                                break;
                            }
                        }
                    }
                    if (sb.ToString() == "")
                        sb.Append("Record save successfully");
                }
                else
                {
                    foreach (var obj in objStitch)
                    {
                        // tblStitchEntry obj = new tblStitchEntry();
                        obj.CompCode = CompCode;
                        obj.ProdDate = CommonModule.ConvertStringToDate(Date);
                        objstitch.TransferProduction(FromLineId, obj.CompCode, obj.ProdDate, objGen.GetUser(), obj.Key_Number, obj.Style, obj.ColourID, obj.PrintID
                        , obj.Descr, obj.Line, obj.Line_no);

                        sb.Append("Data Transfered");
                    }
                }
            }

            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult Get_PendingPlanData()
        //{
        //    var PlanDataWithLine = from PR in objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403"))
        //                           join Plan in objPlan.GetPlaning_FR("", "", "", 0) on PR.CompCode equals Plan.CompCode
        //                           select new
        //                          {
        //                              N_CompCode = PR.N_CompCode,
        //                              StyleNo = Plan.StyleNo,
        //                              Key_no = Plan.Key_number,
        //                              Desc = Plan.description,
        //                              Line_No = Plan.Line,
        //                              OP = Plan.Operator,
        //                              hours = Plan.Hour,
        //                              Eff = Plan.Eff,
        //                              PlanPCS = Plan.PlanQty,
        //                              Id = Plan.Id
        //                          };

        //    var jsonData = new
        //    {
        //        total = 1, // we'll implement later 
        //        page = 1,
        //        records = 3, // implement later 
        //        rows = new[]{
        //          PlanDataWithLine
        //        }
        //    };

        //    return Json(jsonData, JsonRequestBehavior.AllowGet);

        //}

        
        #region GetPageLoadData
        public ActionResult GetPageLoadData(string Buyer = "", string Style = "", string Key_Number = "", string Compcode = "")
        {
            Compcode = Session["CookieConnection"]?.ToString() ?? "";
            string UName = Session["LoginName"]?.ToString() ?? "";
            string CompanyName = Session["CompanyName"]?.ToString() ?? "";
            string softUserName = Request.UserHostAddress;
            string CompID = Session["CompanyID"]?.ToString() ?? "";

            DataTable data = objIE.GetPageLoadData(Compcode, UName, CompanyName, softUserName, CompID, Buyer, Style, Key_Number);

            string OB_Stage = "", Garment = "";
            if (data.Rows.Count > 0)
            {
                OB_Stage = data.Rows[0]["OB_Stage"].ToString();
                Garment = data.Rows[0]["Garment"].ToString();
            }
            var result = new
            {
                UName = UName,
                Compcode = Compcode,
                CompanyName = CompanyName,
                softUserName = softUserName,
                CompID = CompID,
                OB_Stage = OB_Stage,
                Garment = Garment
            };
            var res = JsonConvert.SerializeObject(result);
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region OperationBreak
        public ActionResult OperationBreakdown()
        {
            return View();
        }
        #endregion OperationBreak

        #region "Session_Expired"

        public ActionResult Session_Expired()
        {
            string ret = "1";
            if (HttpContext.Session["CookieConnection"] == null)
            {
                ret = "0";
            }

            return Json(ret, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "SECTION"

        public ActionResult BindSECTION(string CompCode)
        {
            var res = JsonConvert.SerializeObject(objIE.BindSECTION(CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "MAC TYPE"

        public ActionResult BindMacType(string CompCode)
        {
            var res = JsonConvert.SerializeObject(objIE.BindMacType(CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "BindAttach"

        public ActionResult BindAttach(string CompCode)
        {
            var res = JsonConvert.SerializeObject(objIE.BindAttach(CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region "BindBuyer"

        public ActionResult BindBuyer(string Type, string CompCode)
        {
            var res = JsonConvert.SerializeObject(objIE.BindBuyer(Type, CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region "STYLE"

        public ActionResult BindStyle(string Type, string BuyerID, string CompCode)
        {
            var res = JsonConvert.SerializeObject(objIE.BindStyle(Type, BuyerID, CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region "DESCRIPTION"

        public ActionResult BindOperationBreakDESCRIPTION(string Type, string BuyerID, string StyleID, string CompCode)
        {

            var res = JsonConvert.SerializeObject(objIE.BindOperationBreakDESCRIPTION(Type, BuyerID, StyleID, CompCode));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "OB STAGE"

        public ActionResult BindOBStage(string Type, string BuyerID, string StyleID, string CompCode, string DESC)
        {
            var res = JsonConvert.SerializeObject(objIE.BindOBStage(Type, BuyerID, StyleID, CompCode, DESC));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion



        #region "Print / Color" ::
        public ActionResult GridPrintColor(string BuyreID, string DDLStyle, string DDLGarment, string Compcode)
        {
            var res = JsonConvert.SerializeObject(objIE.GridPrintColor(BuyreID, DDLStyle, DDLGarment, Compcode));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "IE_Operation"

        public ActionResult IE_Operation(string Operation)
        {
            var res = JsonConvert.SerializeObject(objIE.IE_Operation(Operation));
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region "IE_TargetCost"
        public ActionResult IE_TargetCost(string Total)
        {
            var res = JsonConvert.SerializeObject(objIE.IE_TargetCost(Total));
            return Json(res, JsonRequestBehavior.AllowGet);


        }
        #endregion

        #region IEManPowerEntry

        public ActionResult BindStyledetails(string LineNo, string Style, string DDLUnit, string Shift, string Date, string deptId)
        {
            try
            {
                var result = objIE.BindStyledetails(LineNo, Style, DDLUnit, Shift, Date, deptId);
                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult BindManPowerDetails(string Date, string shift, string compCd, string deptId, string GrdType)
        {
            try
            {
                var result = objIE.BindManPowerDetails(Date, shift, compCd, deptId, GrdType);
                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult BindHeader(string Date, string shift, string compCd, string deptId, string Refresh)
        {
            try
            {
                var dt = objIE.BindHeader(Date, shift, compCd, deptId, Refresh);
                var result = dt.AsEnumerable().Select(row => new
                {
                    col1 = row["lineNo"].ToString(),
                    col2 = row["Qty"].ToString(),
                    col3 = row["SMV"].ToString(),
                    col4 = row["Eff"].ToString(),
                    col5 = row["STYLENO"].ToString(),
                    col6 = row["keyNo"].ToString(),
                    col7 = row["StyleID"].ToString(),
                    col8 = row["DESCRIPTION"].ToString(),
                    col9 = row["Per"].ToString(),
                    col10 = row["RowData"].ToString(),
                    ID = "",
                });

                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public ActionResult BindProcess(string Dept)
        {
            DataTable dt = objIE.BindProcess(Dept);
            if (dt.Rows.Count > 0)
            {
                var result = dt.AsEnumerable().Select(row => new
                {
                    IDVAL = row["Process"].ToString().ToUpper(),
                    VALUES = row["Process"].ToString().ToUpper(),
                });
                return Json(new { success = true, message = "Data Fetched Successfully", data = result }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Data not found" }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public ActionResult Bindkeynumber(string CompCode, string LineNo, string Date, string Dept, string Style, string Shift)
        {
            DataTable dt = objIE.Bindkeynumber(CompCode, LineNo, Date, Dept, Style, Shift);
            if (dt.Rows.Count > 0)
            {
                var result = dt.AsEnumerable().Select(row => new
                {
                    IDVAL = row["keyNo"].ToString().ToUpper(),
                    VALUES = row["keyNo"].ToString().ToUpper(),

                });
                return Json(new { success = true, message = "Data Fetched Successfully", data = result }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Data not found" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult BindDESCRIPTION(string CompCode, string LineNo, string Date, string Dept, string Style, string KEY_NUMBER, string Shift)
        {
            DataTable dt = objIE.BindDESCRIPTION(CompCode, LineNo, Date, Dept, Style, KEY_NUMBER, Shift);
            if (dt.Rows.Count > 0)
            {
                var result = dt.AsEnumerable().Select(row => new
                {

                    IDVAL = row["DESCRIPTION"].ToString().ToUpper(),
                    VALUES = row["DESCRIPTION"].ToString().ToUpper(),

                });
                return Json(new { success = true, message = "Data Fetched Successfully", data = result }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Data not found" }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult BindDept(string CompCode, string unit_cd)
        {
            try
            {
                var dt = objIE.BindDept(CompCode, unit_cd);
                var result = dt.AsEnumerable().Select(row => new
                {
                    IDVAL = row["dept_id"].ToString().ToUpper(),
                    VALUES = row["dept_name"].ToString().ToUpper(),
                });
                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult BindPremises(string CompCode)
        {
            try
            {
                var dt = objIE.BindPremises(CompCode);
                var result = dt.AsEnumerable().Select(row => new
                {
                    IDVAL = row["cd"].ToString().ToUpper(),
                    VALUES = row["nam"].ToString().ToUpper(),
                });
                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult BindShift(string CompCode)
        {
            try
            {
                var dt = objIE.BindShift(CompCode);
                var result = dt.AsEnumerable().Select(row => new
                {
                    IDVAL = row["Shift"].ToString().ToUpper(),
                    VALUES = row["Shift"].ToString().ToUpper(),
                });
                return Json(JsonConvert.SerializeObject(result), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion IEManPowerEntry

    }
}
