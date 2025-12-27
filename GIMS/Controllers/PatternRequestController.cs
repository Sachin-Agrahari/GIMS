using DataAccess;
using EntityClass.Procedure;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PatternRequestController : Controller
    {
        SampleOrderBal objsb= new SampleOrderBal();
        Sp_PatternSummary objPattrn = new Sp_PatternSummary();
        General objGen = new General();
        // GET: PatternRequest
        public ActionResult Index()
        {
            return View();
        } 

        public ActionResult PatternSummaryReport()
        {
            ViewBag.Delete = General.ValidSubPermission("PATTERN SUMMARY", "DELETE");
            ViewBag.UpdateResponsible = General.ValidSubPermission("PATTERN SUMMARY", "RESPONSIBLE UPDATE");

            return View();
        }

        public JsonResult GetReportType(string ReportType)
        {
            return Json(objPattrn.GetReportType(ReportType, objGen.GetUserID(), objGen.GetUser()));
        }

        public ActionResult PatternSummaryReportData(string Date, string ToDate, string ActName, string ReportType, string ReportValue, string CompCode)
        {
            DataTable Pivot_dt = new DataTable();
            var tak = objPattrn.GetPatternSummary(0, Date, ToDate, CompCode, 0, ReportType, ReportValue, ActName, objGen.GetUserID(), objGen.GetUser(), "","");

            int rowcnt = 0;
            int Groupcnt = 0;
            string Group = "";
            var result = from c in tak
                         select new string[] {
                           Convert.ToString(c.N_CompCode),
                           Convert.ToString(c.ACt_Name),
                           Convert.ToString(c.PrevPending),
                           Convert.ToString(c.TodayQty),
                           Convert.ToString(c.CompleteQty),
                           Convert.ToString(c.PendingQty),
                           Convert.ToString(c.HoldQty)
             };


            return Json(new { aaData = tak.ToArray() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PatternSummaryReportDetail(int Type, string Date, string CompCode, string ReportType, string ReportValue, string Merchant
            , string Act_Name, string PatternMaster, string mode,string ToDate )
        {
            ViewBag.Type = Type;
            ViewBag.Date = Date;
            ViewBag.ToDate = ToDate;
            ViewBag.CompCode = CompCode;
            ViewBag.ReportType = ReportType;
            ViewBag.ReportValue = ReportValue;
            ViewBag.Merchant = Merchant;
            ViewBag.Act_Name = Act_Name;
            ViewBag.PatternMaster = PatternMaster;
            ViewBag.mode = mode;


            return View();
        }

        public ActionResult PatternSummaryReportDetailData(int Type, string Date, string CompCode, string ReportType, string ReportValue, string Merchant, string Act_Name, string PatternMaster, string ToDate)
        {
            var tak = objPattrn.GetPatternSummary(Type, Date, ToDate, CompCode, 1, ReportType, ReportValue, Act_Name, objGen.GetUserID(), objGen.GetUser(), PatternMaster, Merchant);

            int rowcnt = 0;
            int Groupcnt = 0;
            string Group = "";
            var result = from c in tak
                         select new string[] {
                           Convert.ToString(c.N_CompCode),
                           Convert.ToString(c.Buyer),
                           Convert.ToString(c.Style),
                           Convert.ToString(c.KeyNumber),
                           Convert.ToString(c.Merchant),
                           Convert.ToString(c.PatternMaster),
                           Convert.ToString(c.Status),
                           Convert.ToString(c.Description),
                           Convert.ToString(c.Qty),
                           Convert.ToString(c.OrderDate),
                           Convert.ToString(c.Remark),
                           Convert.ToString(c.Responsible_List),
                           Convert.ToString(c.CompCode),
                           Convert.ToString(c.ResponsibleID),
                           Convert.ToString(c.OrderwiseID),
             };
            
            return Json(new { aaData = tak.ToArray() }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult DeleteSampleRequest(List<Sp_PatternSummary_En> GridMaindata)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (Sp_PatternSummary_En row in GridMaindata.ToList())
            {
               
                objPattrn.CancelSampleOrder(row.KeyNumber, row.CompCode, objGen.GetUser());
            }
            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateResponsibleSampleOrder(List<Sp_PatternSummary_En> GridMaindata)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (Sp_PatternSummary_En row in GridMaindata.ToList())
            {
                objsb.CreateOrderWiseLog(row.OrderwiseID.ToString(), "Before", objGen.GetUser());
                objPattrn.UpdateResponsibleSampleOrder(row.OrderwiseID, row.ResponsibleID);// CancelSampleOrder(row.KeyNumber, row.CompCode, General.GetUser());
                objsb.CreateOrderWiseLog(row.OrderwiseID.ToString(), "After", objGen.GetUser());
            }
            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PatternSummaryPivotReport(int Type, string Date,string ToDate, string CompCode, string ReportType, string ReportValue, string Act_Name, string PatternMaster)
        {
            //ViewBag.Date = Date;
            //ViewBag.CompCode = CompCode;
           
            DataTable tak = objPattrn.GetPatternSummaryPivot(Type, Date, ToDate, CompCode, 0, ReportType, ReportValue, Act_Name, objGen.GetUserID(), objGen.GetUser(), PatternMaster);

            var str = "";

            str += "<thead><tr>";
            foreach (DataColumn col in tak.Columns)
            {
                if (col.ColumnName == "PatternMaster")
                {
                    str += "<th>Pattern Master</th>";

                }
                else
                    str += "<th>" + col.ColumnName.Replace(" ", "<br/>") + "</th>";
            }
            str += "</tr></thead>";


            str += "<tbody>";
            string Pattern_Master = "";
            foreach (DataRow row in tak.Rows)
            {
                str += "<tr>";
                Pattern_Master = row["PatternMaster"].ToString();
                foreach (DataColumn col in tak.Columns)
                {
                    if (col.ColumnName == "PatternMaster")
                    {
                        str += "<td>" + row[col.ColumnName] + "</td>";

                    }
                    else if (col.ColumnName == "Total")
                        str += "<td style='text-align:right;' > <a href='javascript:void(0);' onclick=\"OpenDetailWindow("+ Type + ",'" + CompCode + "','" + Date + "','" + ToDate + "','" + Pattern_Master + "','','" + ReportType + "','" + ReportValue + "')\"   >" + row[col.ColumnName] + "</a> </td>";
                    else
                        str += "<td style='text-align:right;' > <a href='javascript:void(0);' onclick=\"OpenDetailWindow(" + Type + ",'" + CompCode + "','" + Date + "','" + ToDate + "','" + Pattern_Master + "','" + col.ColumnName + "','" + ReportType + "','" + ReportValue + "')\"   >" + row[col.ColumnName] + "</a> </td>";


                }

                str += "</tr>";
            }
            str += " </tbody>";
            str += "<tfoot><tr>";
            foreach (DataColumn col in tak.Columns)
            {
                if (col.ColumnName == "PatternMaster")
                    str += "<th>Total </th>";
                else if (col.ColumnName == "Total")
                    str += "<td style='text-align:right;' > <a href='javascript:void(0);' onclick=\"OpenDetailWindow(" + Type + ",'" + CompCode + "','" + Date + "','" + ToDate + "','" + PatternMaster + "','','" + ReportType + "','" + ReportValue + "')\"   >" + tak.Compute("SUM([" + col.ColumnName + "])", string.Empty) + "</a> </td>";
                else
                    str += "<td style='text-align:right;' > <a href='javascript:void(0);' onclick=\"OpenDetailWindow(" + Type + ",'" + CompCode + "','" + Date + "','" + ToDate + "','" + PatternMaster + "','" + col.ColumnName + "','" + ReportType + "','" + ReportValue + "')\"   >" + tak.Compute("SUM([" + col.ColumnName + "])", string.Empty) + "</a> </td>";
                //str += "<th>" + tak.Compute("SUM(["+ col.ColumnName + "])", string.Empty)  + "</th>";// col.ColumnName.Replace(" ", "<br/>")
            }
            str += "</tr></tfoot>";
            ViewBag.TableData = str;

            return View();
        }



    }
}
