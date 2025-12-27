using ClosedXML.Excel;
using DataAccess;
using EntityClass;
using GIMS.Models;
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
    public class ProductionController : Controller
    {
        Stitch objstitch = new Stitch();
        Shp_TrackDetail_Data objShip = new Shp_TrackDetail_Data();
        Productions objProd = new Productions();
        Plan_Data objPlan = new Plan_Data();
        Line_Data objLine = new Line_Data();
        PremisesU objPremises = new PremisesU();
        PTY_MTData objPTY_MT = new PTY_MTData();
        RichaERPDataContext rep = new RichaERPDataContext();
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();

        // GET: /Production/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TrackShipOrder(string ChallanNo)
        {
            var shp_TrackDetail = objShip.GetShp_TrackDetail(ChallanNo);
            return View(shp_TrackDetail);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Save(tblShpTrackDetail ObjShpTrackDetail)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    objShip.SaveDetail(ObjShpTrackDetail);
                    sb.Append("Sumitted");
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());
        }

        public ActionResult ShpTrackReport()
        {
            return View();
        }

        public ActionResult GetShpTrackData(string ChallanNo, string fromDate, string toDate)
        {
            return Json(new { aaData = objShip.GetData(ChallanNo, fromDate, toDate) }, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public ActionResult ProductionTracker()
        {
            return View();
        }

        public ActionResult ProdLineTracker(string CompCode, string LineNo)
        {

            ViewBag.Unit = objPremises.GetPremisesName(CompCode);
            ViewBag.LineNo = LineNo;
            ViewBag.compcode = CompCode;
            return View();
        }

        //[HttpPost]
        //public ContentResult SaveCapture(string data, int ProducePCS, string CompCode, string LineNo)
        //{
        //    DateTime nm = DateTime.Now;
        //    string date = nm.ToString("yyyymmddMMss");

        //    //Convert Base64 Encoded string to Byte Array.
        //    byte[] imageBytes = Convert.FromBase64String(data.Split(',')[1]);

        //    //Save the Byte Array as Image File.
        //    string filename = CompCode + LineNo + date + ".jpg";
        //    string filePath = Server.MapPath("~/GIMS_DOCUMENTS/ProductionScan/" + filename);
        //    System.IO.File.WriteAllBytes(filePath, imageBytes);
        //    Productions prod = new Productions();
        //    prod.InsertProductionTracker(CompCode, LineNo, ProducePCS, filename);

        //    return Content("true");
        //}


        //   [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SaveProduction(string Process, int Style, string Key_Number, int ProducePCS, string CompCode
            , string Line_No, int Line, string Shift, string Date, string Slot, int Party, int Colour, int Print, string Desc, int Operator, HttpPostedFileBase GarmentImage)
        {
            StyleSpecsheet ObjSpec = new StyleSpecsheet();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            if (GarmentImage != null)
            {
                string extension = Path.GetExtension(GarmentImage.FileName);
                if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                {
                    sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                    return Content(sb.ToString());
                }
                Stream fs = GarmentImage.InputStream;
                BinaryReader br = new BinaryReader(fs);
                byte[] bytes = br.ReadBytes((Int32)fs.Length);
                ObjSpec.UpdateGarmentImage(bytes, Style);
            }

            if (objProd.CheckManpower(CompCode, Date, Process))
            {
                sb.Append("Manpower Report Generated.");
            }
            else if (objProd.GetCurrentBalance(Date, CompCode, Style.ToString(), Key_Number, Line_No, Slot, Party, Colour, Print, Desc) >= ProducePCS)
            {
                DateTime nm = DateTime.Now;
                string date = nm.ToString("yyyymmddMMss");
                Productions prod = new Productions();
                prod.InsertProductionTracker(CompCode, Line_No, ProducePCS, "", Process, Style, Line, Shift, Key_Number, Date, Slot, Party, Colour, Print, Desc, Operator);
                // return Content("Record save successfully");
                sb.Append("Record save successfully");
            }
            else
                sb.Append("Produce Qty can't be greater than Balance Qty");
            return Content(sb.ToString());
        }


        public ActionResult ProductionEntryApp(string CompCode, string Date)
        {
            if (Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Unit = objPremises.GetPremisesName(CompCode);
            ViewBag.LineNo = new SelectList(objLine.GetLineNo(CompCode, "Sewing").Where(x => x.StitchToProduction != 0), "id", "lineNo");
            ViewBag.LastEntry = "Last Entry - " + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", Date, "").Line_no
                + " (" + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", Date, "").Qty + "), Time-" + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", Date, "").Entry_DT.ToString("HH:mm");
            ViewBag.TotalQty = objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", Date, "").TotalQty;
            return View();
        }

        public JsonResult BindTimeSlot(string CompCode, string Date, int? Type)
        {
            return Json(objProd.GetTrackerTimeSlot(CompCode, Date, Type));
        }

        public JsonResult IE_Process()
        {
            return Json(objPlan.GetIE_Process());
        }

        public JsonResult LineWithPlanQty(string CompCode, string Process, string LineNo, string Date)
        {


            var PlanData = from Plan in objPlan.GetPlaning_FR(CompCode, Date, Date, null)
                           group Plan by new { Plan.Line } into g
                           select new
                           {
                               Line = g.Key.Line,
                               PlanQty = g.Sum(pc => pc.PlanQty)
                           };


            var LineData = from Line in objLine.GetLineNo(CompCode, Process).Where(x => x.StitchToProduction != 1)
                           join Plan in PlanData on Line.lineNo equals Plan.Line
                           into joined
                           from j in joined.DefaultIfEmpty()
                           select new
                           {
                               Line = Line.lineNo,
                               id = Line.id,
                               PlanQty = j == null ? 0 : j.PlanQty,
                               Style = objPlan.GetCurrentPlanStyle(CompCode, Line.lineNo, 0, Date, "").Style + "*" + objPlan.GetCurrentPlanStyle(CompCode, Line.lineNo, 0, Date, ""),
                               TotalLineQty = objProd.GetLastEntryProductionTracker(CompCode, "Sewing", Line.lineNo, Date, "")
                           };

            return Json(LineData);
        }

        public JsonResult CurrentBalanceStyle(string CompCode, string Process, string Date)
        {
            Productions ld = new Productions();
            List<tblStyle> Prod = new List<tblStyle>();
            DataTable DvCurrentBal = objProd.GetProductionEntryTracker(CompCode, Process, "", Date);//.DefaultView;

            foreach (DataRow dr in ld.GetCurrentBalance(CompCode, Process, Date).Rows)
            {
                int Qty = DvCurrentBal.AsEnumerable().Where(row => row.Field<string>("key_Number") == dr["keyNo"].ToString()
                    && row.Field<int>("style") == Convert.ToInt32(dr["STYLE"].ToString())).Sum(row => row.Field<int>("Qty"));

                Prod.Add(new tblStyle
                {
                    id = Convert.ToInt32(dr["STYLE"].ToString()),
                    Style = dr["StyleNO"].ToString(),
                    //Select = Convert.ToInt32(dr["STYLE"].ToString()) == ld.GetCurrentPlanStyle(CompCode, LineNo, 0) ? 1 : 0,
                    KeyNumber = dr["keyNo"].ToString(),
                    val = CommonModule.ConvertStringToInt(dr["RecordCount"].ToString()),
                    val2 = Qty,
                    val3 = CommonModule.ConvertStringToInt(dr["Party"].ToString()),
                    PartyName = objPTY_MT.GetPartyDetail(CommonModule.ConvertStringToInt(dr["Party"].ToString())).Alias
                });
            }
            return Json(Prod, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLastEntryTracker(string CompCode, string Process, string LineNo, string Date, string TimeSlot)
        {
            List<tblProductionTracker> Prod = new List<tblProductionTracker>();
            Prod.Add(objProd.GetLastEntryProductionTracker(CompCode, Process, LineNo, Date, TimeSlot));

            return Json(Prod);
        }
        public ActionResult GetProductionEntryTracker(string CompCode, string Date)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.Process = "Sewing";
            ViewBag.Date = Date != "" ? Date : DateTime.Now.ToString("dd-MMM-yyyy");
            return View();
        }
        public ActionResult GetProductionEntryTrackerData(string compcode, string Process, string Date)
        {

            var Prod_Data = objProd.GetProductionEntryTracker(compcode, Process, "", Date).AsEnumerable().
                               Select(item => new
                               {
                                   N_CompCode = item.Field<string>("N_CompCode"),
                                   Line_No = item.Field<string>("Line_No"),
                                   Key_Number = item.Field<string>("Key_Number"),
                                   StyleNo = item.Field<string>("StyleNo"),
                                   TimeSlot = item.Field<string>("TimeSlot"),
                                   Qty = item.Field<int>("Qty"),
                                   CompCode = item.Field<string>("CompCode"),
                                   Descr = item.Field<string>("Descr"),
                                   Style = item.Field<int>("Style"),
                                   SMV = objBuyerOrder.GetSMV(item.Field<string>("Key_Number"), item.Field<int>("Style")),
                                   LineSno = item.Field<int>("LineSno"),
                                   UpdateDt = item.Field<DateTime>("UpdateDt"),
                               });


            var PlanDataWithLine = from Plan in objPlan.GetPlaning_FR("", Date, Date, null)
                                   group Plan by new { Plan.CompCode, Plan.Line, Plan.Style, Plan.Key_number, Plan.Eff, Plan.Operator, Plan.Hour, Plan.description } into g
                                   select new
                                   {
                                       CompCode = g.Key.CompCode,
                                       Line = g.Key.Line,
                                       Style = g.Key.Style,
                                       Key_number = g.Key.Key_number,
                                       Eff = g.Key.Eff,
                                       Operator = g.Key.Operator,
                                       PlanQty = g.Sum(pc => pc.PlanQty),
                                       Hour = g.Key.Hour,
                                       description = g.Key.description
                                       //Summary = g.First().Operator + " Tailor, " + Math.Round(g.Sum(pc => pc.Hour))
                                       //             + " Hour, " + g.Sum(pc => pc.PlanQty) + " Target, <BR/> " + g.First().Eff + " Eff, " + g.First().SMV + " SMV"
                                   };

            var CurrentTimeSlot = DateTime.Now.ToShortTimeString(); //objProd.GetTrackerTimeSlot(compcode, Date).First().DataText;

            var tak = (from Prod in Prod_Data
                       join Plan in PlanDataWithLine on new
                       {
                           CompCode = Prod.CompCode,
                           Line_No = Prod.Line_No,
                           Style = Prod.Style,
                           Key_number = Prod.Key_Number,
                           Descr = Prod.Descr
                       }
                      equals
                      new
                      {
                          CompCode = Plan.CompCode,
                          Line_No = Plan.Line,
                          Style = Plan.Style,
                          Key_number = Plan.Key_number,
                          Descr = Plan.description
                      }
                      into Plan_Left
                       from Plan_J in Plan_Left.DefaultIfEmpty()
                       select new
                       {
                           N_CompCode = Prod.N_CompCode,
                           Line_No = Prod.Line_No,
                           StyleNo = Prod.StyleNo,
                           TimeSlot = Prod.TimeSlot,
                           Qty = Prod.Qty,
                           Summary = Plan_J == null ? "" : Plan_J.Operator + " Tailor, " + Plan_J.Hour
                                    + " Hour, " + Plan_J.PlanQty + " Target, <BR/> " + Plan_J.Eff + " Eff, " + Prod.SMV + " SMV",
                           StyleId = Prod.Style,
                           GroupName = Prod.N_CompCode + Prod.Line_No + Prod.StyleNo + Prod.Style,
                           LineSno = Prod.LineSno,
                           UpdateDt = Prod.UpdateDt.ToString("dd-MMM-yyy HH:mm"),
                           CurrentTimeSlot = Date == DateTime.Now.ToString("dd-MMM-yyy") ? CurrentTimeSlot : ""
                       }).OrderBy(x => x.N_CompCode).ThenBy(x => x.LineSno).ThenBy(x => x.StyleNo).ToList();
            // var tak2 = tak.AsEnumerable().OrderBy(x => new { x.N_CompCode, x.Line_No, x.StyleNo });
            // var tak2 = tak.Select(group => new { Group = group, Count = group.Count() })
            // var tak2 = tak.AsEnumerable();

            //var o = tak.GroupBy(x => new { x.N_CompCode, x.Line_No,x.StyleNo, x.Summary, x.StyleId, x.GroupName })
            //   .SelectMany(g =>
            //       g.Select((j, i) => new { j.N_CompCode, j.Line_No, j.StyleNo, j.TimeSlot, j.Qty, j.Summary, j.StyleId, j.GroupName, rn = i + 1 })
            //   );

            //var o = tak
            //    .OrderBy(x => new { x.N_CompCode, x.Line_No, x.TimeSlot })
            //    .GroupBy(x => new { x.N_CompCode, x.Line_No, x.StyleNo, x.Summary, x.StyleId, x.GroupName })
            //    .Select(group => new { Group = group, Count = group.Count() })
            //    .SelectMany(groupWithCount =>
            //       groupWithCount.Group.Select(b => b)
            //       .Zip(
            //           Enumerable.Range(1, groupWithCount.Count),
            //           (j, i) => new { j.N_CompCode, j.Line_No, j.StyleNo, j.TimeSlot, j.Qty, j.Summary, j.StyleId, j.GroupName, RowNumber = i }
            //       )
            //    );

            int rowcnt = 0;
            int Groupcnt = 0;
            string Group = "";
            var result = from c in tak
                         select new string[] {
                           Convert.ToString(++rowcnt),
                           Convert.ToString(c.N_CompCode),
                           Convert.ToString(c.Line_No),
                           Convert.ToString(c.StyleNo),
                           Convert.ToString(c.TimeSlot),
                           Convert.ToString(c.Qty),
                           Convert.ToString(c.Summary),
                           Convert.ToString(c.N_CompCode + c.Line_No + c.StyleNo ) ,
                           Convert.ToString(c.StyleId ),
                           Convert.ToString(c.GroupName),
                           Convert.ToString(c.UpdateDt),
                           Convert.ToString(c.CurrentTimeSlot),
             };

            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public FileResult DailyProductionExportToExcel(string CompCode, string lblAttenDate)
        {
            DataTable dt_main = objProd.GetProductionEntryTracker(CompCode, "Sewing", "", lblAttenDate);

            DataTable dt = new DataTable("Data");
            dt.Columns.Add("Line");
            dt.Columns.Add("Style");
            dt.Columns.Add("Slot");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Entry Time");
            int LineTotal = 0;
            var LineNo = "";
            var Style = "";

            foreach (DataRow row in dt_main.Rows)
            {
                if (LineNo != "" && (LineNo != row["Line_No"].ToString() || Style != row["Style"].ToString()))
                {
                    dt.Rows.Add("Target(" + objPlan.GetCurrentPlanStyle(CompCode, LineNo, 0, lblAttenDate, Style).PlanQty + ")", "Total ", "", LineTotal, "");
                    LineTotal = 0;
                }
                dt.Rows.Add(row["Line_No"], row["StyleNo"], row["TimeSlot"], row["Qty"], row["Entry_DT"]);
                LineTotal += CommonModule.ConvertStringToInt(row["Qty"].ToString());
                LineNo = row["Line_No"].ToString();
                Style = row["Style"].ToString();
            }
            dt.Rows.Add("Target(" + objPlan.GetCurrentPlanStyle(CompCode, LineNo, 0, lblAttenDate, Style).PlanQty + ")", "Total ", "", LineTotal, "");

            using (XLWorkbook wb = new XLWorkbook())
            {
                //var ws = wb.Worksheets.Add("Data");
                //ws.FirstCell().InsertTable(dt).Theme = XLTableTheme.None;;
                wb.Worksheets.Add("Data").FirstCell().InsertTable(dt).Theme = XLTableTheme.None; ;
                using (MemoryStream stream = new MemoryStream())
                {

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProductionData.xlsx");
                }
            }
        }


        public ActionResult GetProductionTrackerSummary(string Date)
        {
            ViewBag.Date = Date;
            ViewBag.Process = "SEWING";
            return View();
        }

        public JsonResult GetProductionTrackerSummaryData(string Process, string Date)
        {
            //var PlanDataWithLine = from Plan in objPlan.GetPlaning_FR("", Date, Date, null)
            //                       join Line in rep.lineNos on Plan.Line equals Line.lineNo1
            //                       group Plan by new { Plan.CompCode, Plan.Line,Line.PremisesAlias } into g
            //                       select new
            //                       {
            //                           CompCode = g.Key.CompCode,
            //                           PremisesAlias = g.Key.PremisesAlias,
            //                           Line = g.Key.Line,
            //                           PlanQty = g.Sum(pc => pc.PlanQty),
            //                           Hour = g.Sum(pc => pc.Hour) > 15 ? 15 : g.Sum(pc => pc.Hour)
            //                       };


            //var PlanData = from Plan in PlanDataWithLine
            //               group Plan by new { Plan.CompCode, Plan.PremisesAlias } into g
            //               select new
            //               {
            //                   CompCode = g.Key.CompCode,
            //                   PremisesAlias = g.Key.PremisesAlias,
            //                   PlanQty = g.Sum(pc => pc.PlanQty),
            //                   Plan_Hour = g.Max(pc => pc.Hour),
            //                   Plan_Per_Hour = g.Max(pc => pc.Hour) > 0 ? g.Sum(pc => pc.PlanQty) / g.Max(pc => pc.Hour) : 0
            //               };


            //var ProdData = from Prod in objProd.GetProductionEntryTrackerList("", "Sewing", "", Date)
            //               join Line in rep.lineNos on Prod.Line equals Line.id
            //               group Prod by new { Prod.CompCode, Line.PremisesAlias } into g
            //               select new
            //               {
            //                   CompCode = g.Key.CompCode,
            //                   PremisesAlias = g.Key.PremisesAlias,
            //                   ProdQty = g.Sum(pc => pc.Qty),
            //                   TimeSlot = g.Max(pc => pc.TimeSlot),
            //                   // NoOfHour = g.Max(pc => pc.Hr_No),
            //                   NoOfHour = objProd.GetTrackerTimeSlot(g.Key.CompCode, Date, null).Count,
            //                   Prod_Per_Hour = g.Sum(pc => pc.Hr_No) > 0 ? g.Sum(pc => pc.Qty) / g.Max(pc => pc.Hr_No) : 0
            //               };


            //var StitchData = from en in objstitch.GetStitchEntry(1, "", "", Date, null, null, null, "", "").Where(x => x.Pass == 1)
            //                 join Line in rep.lineNos on en.Line equals Line.id
            //                 group en by new { en.CompCode, Line.PremisesAlias } into g
            //                 select new
            //                 {
            //                     CompCode = g.Key.CompCode,
            //                     PremisesAlias = g.Key.PremisesAlias,
            //                     TotalOutput = g.Sum(pc => pc.Pass)
            //                 };

            //var PremisesData = from en_Premises in objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403"))
            //                 join Line in rep.lineNos on en_Premises.CompCode equals Line.compcode
            //                  group en_Premises by new { en_Premises.N_CompCode, en_Premises.CompCode, Line.PremisesAlias } into g
            //                 select new
            //                 {
            //                     CompCode = g.Key.CompCode,
            //                     PremisesAlias = g.Key.PremisesAlias,
            //                     N_CompCode = g.Key.N_CompCode,
            //                 };


            var PlanDataWithLine = from Plan in objPlan.GetPlaning_FR("", Date, Date, null)
                                   group Plan by new { Plan.CompCode, Plan.Line } into g
                                   select new
                                   {
                                       CompCode = g.Key.CompCode,

                                       Line = g.Key.Line,
                                       PlanQty = g.Sum(pc => pc.PlanQty),
                                       Hour = g.Sum(pc => pc.Hour) > 15 ? 15 : g.Sum(pc => pc.Hour)
                                   };


            var PlanData = from Plan in PlanDataWithLine
                           group Plan by new { Plan.CompCode } into g
                           select new
                           {
                               CompCode = g.Key.CompCode,
                               PlanQty = g.Sum(pc => pc.PlanQty),
                               Plan_Hour = g.Max(pc => pc.Hour),
                               Plan_Per_Hour = g.Max(pc => pc.Hour) > 0 ? g.Sum(pc => pc.PlanQty) / g.Max(pc => pc.Hour) : 0,
                               NoOfLine = g.Select(x => x.Line).Distinct().Count()
                           };


            var ProdData = from Prod in objProd.GetProductionEntryTrackerList("", "Sewing", "", Date)
                           join Line in rep.lineNos on Prod.Line equals Line.id
                           group Prod by new { Prod.CompCode } into g
                           select new
                           {
                               CompCode = g.Key.CompCode,
                               ProdQty = g.Sum(pc => pc.Qty),
                               TimeSlot = g.Max(pc => pc.TimeSlot),
                               // NoOfHour = g.Max(pc => pc.Hr_No),
                               NoOfHour = objProd.GetTrackerTimeSlot(g.Key.CompCode, Date, null).Count == 0 ? 1 : objProd.GetTrackerTimeSlot(g.Key.CompCode, Date, null).Count,
                               Prod_Per_Hour = g.Sum(pc => pc.Hr_No) > 0 ? g.Sum(pc => pc.Qty) / g.Max(pc => pc.Hr_No) : 0,
                               NoOfLine = g.Select(x => x.Line).Distinct().Count()
                           };


            var StitchData = from en in objstitch.GetStitchEntry(1, "", "", Date, Date, null, null, null, "", "", "","").Where(x => x.Pass == 1)
                             join Line in rep.lineNos on en.Line equals Line.id
                             group en by new { en.CompCode } into g
                             select new
                             {
                                 CompCode = g.Key.CompCode,
                                 TotalOutput = g.Sum(pc => pc.Pass),
                                 Hr_No = g.Max(pc => pc.Hr_No)
                             };




            int Srno = 0;
            var PremisesData = from PR in objPremises.GetPremises("").Where(x => (x.Active == 1 && x.Work_Prod == "Y" && x.CompCode != "RCMAN403"))
                               join Plan in PlanData on PR.CompCode equals Plan.CompCode
                               into Leftplan
                               from Leftplan_j in Leftplan.DefaultIfEmpty()
                               join Prod in ProdData on PR.CompCode equals Prod.CompCode
                               into LeftProd
                               from LeftProd_j in LeftProd.DefaultIfEmpty()
                               join Stitch in StitchData on PR.CompCode equals Stitch.CompCode
                               into StitchProd
                               from StitchProd_J in StitchProd.DefaultIfEmpty()
                               select new
                               {
                                   Srno = ++Srno,
                                   N_CompCode = PR.N_CompCode,
                                   PlanQty = Leftplan_j == null ? 0 : Leftplan_j.PlanQty,
                                   ProdQty = LeftProd_j == null ? 0 : LeftProd_j.ProdQty,
                                   TargetPlan = (Leftplan_j == null || LeftProd_j == null) ? 0 : Math.Round((Leftplan_j.Plan_Hour < LeftProd_j.NoOfHour ? Leftplan_j.Plan_Hour : (LeftProd_j.NoOfHour == 0 ? StitchProd_J.Hr_No : LeftProd_j.NoOfHour)) * Leftplan_j.Plan_Per_Hour, 0),
                                   Achieve = (Leftplan_j == null || LeftProd_j == null) ? 0 : Math.Round(LeftProd_j.ProdQty * 100 / ((Leftplan_j.Plan_Hour < LeftProd_j.NoOfHour ? Leftplan_j.Plan_Hour : LeftProd_j.NoOfHour) * Leftplan_j.Plan_Per_Hour), 0),
                                   CompCode = PR.CompCode,
                                   MaxTimeSlot = LeftProd_j == null ? "" : LeftProd_j.TimeSlot,
                                   TotalOutput = StitchProd_J == null ? 0 : StitchProd_J.TotalOutput,
                                   StartTime = PR.PremisesTime.Value.ToString("HH:mm") + " (" + (LeftProd_j == null ? "" : LeftProd_j.NoOfLine.ToString()) + ")"
                                   //  NoOfLine = "(" + Leftplan_j == null ? (LeftProd_j == null ? "" : LeftProd_j.NoOfLine.ToString()) : Leftplan_j.NoOfLine.ToString() + ")"
                               };



            //int Srno = 0;
            //var SummaryData = from PR in PremisesData
            //                   join Plan in PlanData on PR.PremisesAlias equals Plan.PremisesAlias
            //                   into Leftplan
            //                   from Leftplan_j in Leftplan.DefaultIfEmpty()
            //                   join Prod in ProdData on PR.PremisesAlias equals Prod.PremisesAlias
            //                   into LeftProd
            //                   from LeftProd_j in LeftProd.DefaultIfEmpty()

            //                   join Stitch in StitchData on PR.PremisesAlias equals Stitch.PremisesAlias
            //                   into StitchProd
            //                   from StitchProd_J in StitchProd.DefaultIfEmpty()

            //                   select new
            //                   {
            //                       Srno = ++Srno,
            //                       PremisesAlias = PR.PremisesAlias,
            //                       PlanQty = Leftplan_j == null ? 0 : Leftplan_j.PlanQty,
            //                       ProdQty = LeftProd_j == null ? 0 : LeftProd_j.ProdQty,
            //                       TargetPlan = (Leftplan_j == null || LeftProd_j == null) ? 0 : Math.Round((Leftplan_j.Plan_Hour < LeftProd_j.NoOfHour ? Leftplan_j.Plan_Hour : LeftProd_j.NoOfHour) * Leftplan_j.Plan_Per_Hour, 0),
            //                       Achieve = (Leftplan_j == null || LeftProd_j == null) ? 0 : Math.Round(LeftProd_j.ProdQty * 100 / ((Leftplan_j.Plan_Hour < LeftProd_j.NoOfHour ? Leftplan_j.Plan_Hour : LeftProd_j.NoOfHour) * Leftplan_j.Plan_Per_Hour), 0),
            //                       CompCode = PR.CompCode,
            //                       MaxTimeSlot = LeftProd_j == null ? "" : LeftProd_j.TimeSlot,
            //                       TotalOutput = StitchProd_J == null ? 0 : StitchProd_J.TotalOutput,
            //                       N_CompCode = PR.N_CompCode,
            //                   };

            return Json(new { aaData = PremisesData.OrderByDescending(x => x.ProdQty).OrderBy(x => x.N_CompCode).ToArray() }, JsonRequestBehavior.AllowGet);

        }


        //public ActionResult ProductionQCApp(string CompCode)
        //{
        //    ViewBag.CompCode = CompCode;
        //    ViewBag.Reason = new SelectList(objPlan.GetIE_Process(), "DataText", "DataText");
        //    ViewBag.LineNo = new SelectList(objLine.GetLineNo(CompCode, "Sewing"), "id", "lineNo");
        //    ViewBag.LastEntry = "Last Entry - " + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", "", "").Line_no
        //        + " (" + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", "", "").Qty + "), Time-" + objProd.GetLastEntryProductionTracker(CompCode, "Sewing", "", "", "").Entry_DT.ToString("HH:mm");
        //    return View();
        //}


        public ActionResult GetProductionStyleList(string CompCode, string Date)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.Date = Date != "" ? Date : DateTime.Now.ToString("dd-MMM-yyyy");

            var AdminLogin = 0;
            if (VaildCheck.CheckLogin() == 1)
            {
                General ObjG = new General();
                AdminLogin = ObjG.GetAdmin();
            }
            ViewBag.AdminLogin = AdminLogin;
            return View();
        }
        public ActionResult GetProductionStyleListData(string compcode, string FromDate, string ToDate, int Type, string Desc)
        {
            if (Type == 1)
            {
                var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 1, 0,"")
                                       where (EO.DESCRIPTION == Desc || Desc == "")
                                       group EO by new { EO.PREMISES, EO.KEY_NUMBER, EO.STYLENO, EO.StyleID, EO.BuyerAlias, EO.ShippedStatus,EO.DESCRIPTION } into g
                                       select new
                                       {
                                           N_CompCode = g.Key.PREMISES,
                                           Key_Number = g.Key.KEY_NUMBER,
                                           StyleNo = g.Key.STYLENO,
                                           Style = g.Key.StyleID,
                                           StyleDesc = g.Key.ShippedStatus == 1 ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy") : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                                           BuyerAlias = g.Key.BuyerAlias,
                                           DESCRIPTION = g.Key.DESCRIPTION
                                       })
                                        .OrderByDescending(x => x.N_CompCode);

                return Json(new { aaData = BuyerOrder_Data }, JsonRequestBehavior.AllowGet);
            }
            else if (Type == 2)
            {
                var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate(FromDate), CommonModule.ConvertStringToDate(ToDate), 1, 1,"")
                                       where (EO.DESCRIPTION == Desc || Desc == "")
                                       group EO by new { EO.PREMISES, EO.KEY_NUMBER, EO.STYLENO, EO.StyleID, EO.BuyerAlias, EO.ShippedStatus, EO.DESCRIPTION } into g
                                       select new
                                       {
                                           N_CompCode = g.Key.PREMISES,
                                           Key_Number = g.Key.KEY_NUMBER,
                                           StyleNo = g.Key.STYLENO,
                                           Style = g.Key.StyleID,
                                           StyleDesc = g.Key.ShippedStatus == 1 ? "Ship. date : " + g.Max(x => x.Final_Ship_date).Value.ToString("dd-MMM-yyyy") : "Del. date : " + g.Max(x => x.BUYER_DELIVERY_DATE).Value.ToString("dd-MMM-yyyy"),
                                           BuyerAlias = g.Key.BuyerAlias,
                                           DESCRIPTION = g.Key.DESCRIPTION
                                       })
                                        .OrderByDescending(x => x.N_CompCode);

                return Json(new { aaData = BuyerOrder_Data }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var Prod_Data = objProd.GetProductionStyleList(compcode, FromDate, FromDate,"").AsEnumerable().
                               Select(item => new
                               {
                                   N_CompCode = item.Field<string>("N_CompCode"),
                                   //Line_No = item.Field<string>("Line_No"),
                                   Key_Number = item.Field<string>("Key_Number"),
                                   StyleNo = item.Field<string>("StyleNo"),
                                   BuyerAlias = item.Field<string>("Buyer"),
                                   //Qty = item.Field<int>("Qty"),
                                   CompCode = item.Field<string>("CompCode"),
                                   Style = item.Field<int>("Style"),
                                   DESCRIPTION = item.Field<string>("Descr"),
                                   StyleDesc = item.Field<string>("Line_No") + " (Qty " + item.Field<int>("Qty") + ")"
                               });
                if (Desc != "")
                    Prod_Data = Prod_Data.Where(x => x.DESCRIPTION == Desc);

                return Json(new { aaData = Prod_Data }, JsonRequestBehavior.AllowGet);
            }
            //int rowcnt = 0;
            //int Groupcnt = 0;
            //string Group = "";
            //var result = from c in Prod_Data
            //             select new string[] {
            //               Convert.ToString(++rowcnt),
            //               Convert.ToString(c.N_CompCode),
            //               Convert.ToString(c.Line_No),
            //               Convert.ToString(c.StyleNo),
            //               Convert.ToString(c.TimeSlot),
            //               Convert.ToString(c.Qty),
            //               Convert.ToString(c.Summary),
            //               Convert.ToString(c.N_CompCode + c.Line_No + c.StyleNo ) ,
            //               Convert.ToString(c.StyleId ),
            //               Convert.ToString(c.GroupName)
            // };


        }

        public ActionResult GetProductionStyleListDescData()
        {
 
                var BuyerOrder_Data = (from EO in objBuyerOrder.GetOrderDetailByDelivery(CommonModule.ConvertStringToDate("2023-01-01"), CommonModule.ConvertStringToDate("2024-01-31"), 1, 0,"")
                                       group EO by new { EO.DESCRIPTION } into g
                                       select new
                                       {
                                           DESCRIPTION = g.Key.DESCRIPTION,

                                       })
                                        .OrderBy(x => x.DESCRIPTION);

                return Json(new { aaData = BuyerOrder_Data }, JsonRequestBehavior.AllowGet);
            



        }


        #region TagCuttingRoll
        public ActionResult TagCuttingRoll()
        {
            return View();
        }


        public ActionResult CutJobData(string Style, string Key, string PrintID, string FabricID, string ColourID, string QualityID, string ChallanNo)
        {
            DataTable dt = objProd.CutJobData(Style, Key, PrintID, FabricID, ColourID, QualityID, ChallanNo);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }





        public ActionResult CuttingReceived()
        {
            return View();
        }

        #endregion TagCuttingRoll


        #region Cuttingreceived
        public ActionResult FillJobberBasedStyleAddMode(string PreOrderCode, string style, string Premises, string Dates, string keyNo, string Dep_id, string BuyerId)
        {
            var compCode = Session["CookieConnection"].ToString();
            try
            {
                SessionCheck();
                DataSet ds = objProd.FillJobberBasedStyleAddMode(compCode, PreOrderCode, style, Premises, Dates, keyNo, Dep_id, BuyerId);
                var result = JsonConvert.SerializeObject(ds);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult FillFloor(string CompCode)
        {
            DataTable dt = objProd.FillFloor(CompCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SessionCheck()
        {
            if (Session.Count == 0)
            {
                TempData["SessionExpiredMessage"] = "Session Expired! Please Re-Login to continue.";
                return Redirect("LoginNew.aspx");
            }
            return View();
        }

        public ActionResult BindGridData(string Dep_id, string Styles, string keyNo, string Print, string Color,
                               string Premises, string Dates, string LineNO, string Hour,
                               string ProcessCode, string PreOrderCode, string Prrecieveall, string Jobber)
        {
            var compCode = Session["CookieConnection"].ToString();
            DataSet dt = objProd.BindGridData(Dep_id, Styles, keyNo, Print, Color, Premises, Dates, LineNO, Hour, compCode, ProcessCode, PreOrderCode, Prrecieveall, Jobber);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion CuttingReceived


        #region FabricAvg
        public ActionResult GetFabricAvgdata(string key_number, string Ch_ord_no, string EDPNo,string OrderNo)
        {
            DataTable ds = objProd.GetFabricAvgdata(key_number, Ch_ord_no, EDPNo, OrderNo);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FillCPLRemarks(string CplReq)
        {
            DataTable dt = objProd.FillCPLRemarks(CplReq);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion FabricAvg




        public ActionResult BindGridJobberWise(string Jobber, string AliasName, string Dep_id, string Styles, string keyNo, string Premises, string Dates, string LineNO, string Hour,
                               string ProcessCode, string PreOrderCode, string Prrecieveall)
        {
            var compCode = Session["CookieConnection"].ToString();
            var Mode = "Add Mode";
            DataSet ds = objProd.BindGridJobberWise(Jobber, AliasName, Dep_id, Styles, keyNo, Premises, Dates, compCode, Mode, LineNO, Hour, ProcessCode, PreOrderCode, Prrecieveall);
            var result = JsonConvert.SerializeObject(ds);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ManageFabricDetailsData(List<ProductionEntrySizeWise> Challandata, FinalSaveFabricAvgDataRequest request,
            string ddlJobber,
            string KeyNo,
            string Date,
            string ChallanNo,
            string ExtraChk,
            string OrderName,
            string Premises,
            string Dep_ID,
            string SpeardingStartTime,
            string SpeardingEndTime,
            string CuttingStartTime,
            string CuttingEndTime,
            string TableNo)
        {
            try
            {
                var DDLCompany = Session["CookieConnection"]?.ToString();
                var LoginName = Session["LoginName"]?.ToString();
                var UserHostAddress = "UserHostAddress";
                var lblMode = "Add Mode";
                int r = objProd.ManageFabricAvgData(Challandata, request, ChallanNo, lblMode, Dep_ID, ExtraChk, KeyNo, OrderName, Premises, LoginName, UserHostAddress, Date, DDLCompany, ddlJobber,
                    SpeardingStartTime, SpeardingEndTime, CuttingStartTime, CuttingEndTime, TableNo);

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


        public ActionResult GenerateChallanNo(string Jobber, string Dates, string keyNo, string Dep_id)
        {

            var compCode = Session["CookieConnection"].ToString();
            DataTable dt = objProd.GenerateChallanNo(Jobber, compCode, Dates, keyNo, Dep_id);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


    }
}