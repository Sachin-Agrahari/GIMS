using CommonLogic;
using DataAccess;
using EntityClass;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace GIMS.Controllers
{
    public class RequsitionController : Controller
    {
        Requisition_Data objReq = new Requisition_Data();
        // GET: Requsition
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult RequisitionDataResuable(string UserName, string MatType)
        {
            return View();
        }

        public ActionResult RequisitionStock_Resuable(string ReqNo, string Compcode)
        {
            ViewBag.StockHtml = objReq.GetRequisitionStock_Resuable(ReqNo, Compcode);
            return View();
        }

        public ActionResult RequisitionDataResuableMail(string UserName, string MatType)
        {
            return View();
        }

        public ActionResult RequisitionDataResuableMailSave(List<tblReq> ReqData)
        {
            General objGen = new General();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach(var row in ReqData)
            {
                objReq.CreateStockMail(row.CompCode, row.req_no, row.matData, objGen.GetUser());
            }
            //General objGen = new General();

             

            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult DataResuable(string purchaseType, string FabAccId, string PrintTypeId, string ColourId, string QualitySizeId, string Process, string UOMID)
        {
            return View();
        }

        //public JsonResult SendMail(string Req_no, string CompCode)
        //{
        //    return View();
        //}

        #region Grn_Approval

        public ActionResult Grn_Approval()
        {
            return View();
        }

        
        public ActionResult BindGrid(string MatType, string ReportType, string KeyNo)
        {
            var UserName = Session["LoginName"].ToString();
            var CompCode = Session["CookieConnection"].ToString();
            General objGen = new General();
            string str = "";

            if (ReportType == "3")
            {
                str = "Sp_AccGRNAprvl '" + CompCode + "','" + UserName + "','" + KeyNo + "'"; //Accessory GRN Approval
            }
            else if (ReportType == "4")
            {
                str = "Sp_FabGRNAprvl '" + CompCode + "','" + UserName + "','" + KeyNo + "'"; //Fabric GRN Approval
            }
            else if (ReportType == "8") //Accessory Issue Challan Approval
            {
                str = " Select Challanno,convert(varchar(15),ChallanDt,106) ChallanDt,PMT.NAME Buyer,S.STYLENO,A.Accessory FABRIC ";
                str += " ,T.[Type] [Print],C.NAME Colour,  I.Buyer BuyerId,I.Style StyleId, I.Accessory FabId,I.[Type] PrintId ";
                str += " ,I.colour ColourId,I.Size  QualityId  ,SZ.sizes QUALITY,I.Process,I.Rate,I.Qty_issue,isnull(I.ExtraQty,0) ExtraQty";
                str += " ,isnull(I.ExtraQty,0)-I.Qty_issue ExtraBalQty from IssueA I  Left Join PTY_MT PMT on I.Buyer=PMT.id  ";
                str += " Left Join Style S on I.Style=S.id  ";
                str += " Left Join Accessory A on I.Accessory=A.id  ";
                str += " Left Join [Type] T on I.[Type]=T.id ";
                str += " Left Join Size1  SZ on I.Size=SZ.id ";
                str += " Left Join Colour C on I.[Colour]=C.id ";
                str += " Left Join UNIT U on I.UOM=U.id ";
                str += " where QtyApproval=1 and I.Compcode='" + CompCode + "'";
            }
            else if (ReportType == "9") //Fabric Issue Challan Approval
            {
                str = "Select Challanno,convert(varchar(15),ChallanDt,106) ChallanDt,PMT.NAME Buyer,S.STYLENO,F.FABRIC,P.[Print],C.NAME Colour, ";
                str += " I.Buyer BuyerId,I.Style StyleId, I.Fabric FabId,I.[Print] PrintId,I.colour ColourId,I.Quality QualityId ";
                str += " ,Q.QUALITY,I.Process,I.Rate,I.Qty_issue,isnull(I.ExtraQty,0) ExtraQty,isnull(I.ExtraQty,0)-I.Qty_issue ExtraBalQty from Issuef I ";
                str += " Left Join PTY_MT PMT on I.Buyer=PMT.id";
                str += " Left Join Style S on I.Style=S.id";
                str += " Left Join Fabric F on I.Fabric=F.id";
                str += " Left Join [Print] P on I.[Print]=P.id";
                str += " Left Join Colour C on I.[Colour]=C.id";
                str += " Left Join Quality Q on I.Quality=Q.id";
                str += " Left Join UNIT U on I.UOM=U.id";
                str += " where QtyApproval=1 and I.Compcode='" + CompCode + "'";
            }
            else if (ReportType == "11") //Accessory PO Approval
            {
                str = "OL_SPBindPOApproval '" + CompCode + "','" + UserName + "',A,'" + KeyNo + "'";
            }
            else if (ReportType == "12") //Fabric PO Approval
            {
                str = "OL_SPBindPOApproval '" + CompCode + "','" + UserName + "',F,'" + KeyNo + "'";
            }
            else if (ReportType == "13")
            {
                str = "  Select r.Req_no,convert(varchar,r.Req_date,106) Req_date,SS.STYLENO,r.Key_Number,a.ACCESSORY,T.[TYPE],S.SIZEs,C.NAME Colour ";
                str += ",r.Total_Qty Quantity,r.Lib_Qty,r.Lib_Type,LP.Req_id,isnull(M.Login,'') MERCHANTName,isnull(R.Lib_Reason,'') Lib_Reason,FR.OrderQty  ";
                str += "from Ol_lib_Pending LP  ";
                str += "    inner Join req_acc r on LP.Req_id = r.Id  ";
                str += "    Left Join ACCESSORY a on a.ID = r.Accessory ";
                str += "    Left Join [TYPE] T on T.ID = r.[Type] ";
                str += "    Left Join Size1 S on S.ID = r.Size ";
                str += "    Left Join STYLE SS on SS.ID = r.Style ";
                str += "    Left Join COLOUR C on C.ID = r.Colour ";
                str += "    Left Join Export_Order EO on EO.Key_number  = r.Key_number  ";
                str += "    Left Join USER_RIGHT M on M.id  = EO.MERCHANDISER  ";
                str += "  Left join VW_FR_SubStyle FR on FR.Key_number = r.Key_Number and FR.StyleID = r.Style  ";
                str += " where LP.ApprovedBY is null and LP.Mat_Type='A' ";
                str += " and ( Eo.MERCHANDISER =  " + objGen.GetUserID() + " OR M.Merchant_head = '" + UserName + "'  OR " + objGen.GetAdmin() + " = 1" + " OR " + objGen.GetEdp() + " = 1 )";
                if (KeyNo != "")
                    str += " and r.Key_Number = '" + KeyNo + "'";
            }
            else if (ReportType == "14")
            {
                str = "  Select r.Req_no,convert(varchar,r.Req_date,106) Req_date,SS.STYLENO,r.Key_Number,F.Fabric,P.Name [Print],Q.Quality,C.NAME Colour ,  case when isnull(r.ProcessWF,'') ='' then r.Process else r.ProcessWF end Process ";
                str += ",r.Total_Qty Quantity,r.Lib_Qty,LP.Req_id ,isnull(M.Login,'') MERCHANTName,isnull(R.Lib_Reason,'') Lib_Reason,sStyle.OrderQty ";
                str += "from Ol_lib_Pending LP  ";
                str += "    inner Join req_fab r on LP.Req_id = r.Id  ";
                str += "    Left Join Fabric F on F.ID = r.Fabric ";
                str += "    Left Join [Print] P on P.ID = r.[Print] ";
                str += "    Left Join Quality Q on Q.ID = r.Quality ";
                str += "    Left Join COLOUR C on C.ID = r.Colour ";
                str += "    Left Join STYLE SS on SS.ID = r.Style ";
                str += "    Left Join Export_Order EO on EO.Key_number  = r.Key_number  ";
                str += "    Left Join USER_RIGHT M on M.id  = EO.MERCHANDISER  ";
                str += "  Left join VW_FR_SubStyle sStyle on sStyle.Key_number = r.Key_Number and sStyle.StyleID = r.Style  ";
                str += " where LP.ApprovedBY is null and LP.Mat_Type='F' ";
                str += " and ( Eo.MERCHANDISER =  " + objGen.GetUserID() + " OR M.Merchant_head = '" + UserName + "' OR " + objGen.GetAdmin() + " = 1" + " OR " + objGen.GetEdp() + " = 1 )";
                if (KeyNo != "")
                    str += " and r.Key_Number = '" + KeyNo + "'";
            }

            DataTable dt = SqlData.GetDataTable(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), str);

            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        
        #endregion Grn_Approval
    }
}