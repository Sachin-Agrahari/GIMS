

using CommonLogic;
using DataAccess;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Approval_Grn_Approval : System.Web.UI.Page
{
  //  General objGen = new General();
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = "";
        string UserName = "";
        string ReportType = "4";
        string MatType = "F";
        string KeyNo = "";
        string CUserName = Environment.UserName;
        string Compname = HttpContext.Current.Request.UserHostAddress;

        if (Session["LoginName"] != null)
        {
            UserName = Session["LoginName"].ToString();
        }
        if (Session["CookieConnection"] != null)
        {
            CompCode = Session["CookieConnection"].ToString();
        }
        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
        }
        if (Request.QueryString["ReportType"] != null)
        {
            ReportType = Request.QueryString["ReportType"].ToString();

            //8 accessory GRN 
            //4 Fabric GRN 
            //8 accessory Issue challan 
            //9 Fabric Issue challan 

            if (ReportType == "3" || ReportType == "8" || ReportType == "11")
            {
                MatType = "A";
            }
            else if (ReportType == "4" || ReportType == "9")
            {
                MatType = "F";
            }

        }
        if (ReportType == "11" && KeyNo != "")
        {
            Response.Redirect("/ExportOrder/Entry/Approval/BudPO_Approval.aspx?KeyNo=" + KeyNo);
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadJquery('" + UserName + "','" + CompCode + "','" + ReportType
            + "','" + MatType + "' ,'" + CUserName + "','" + Compname + "','" + KeyNo + "');", true);
    }

    #endregion

    #region BindGrid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string UserName, string CompCode, string MatType, string ReportType, string KeyNo)
    {
        General objGen = new General();
        DataTable dt = new DataTable();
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
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        dt = SqlData.GetDataTable(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), str);

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }

        return rows;
    }
    #endregion

    #region Bind  DropDownList
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExtrareason()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "Select * from Extra_Reason";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass Extrareason = new CommonClass();
            Extrareason.DataId = dtrow["ID"].ToString();
            Extrareason.DataValue = dtrow["Extra_reason"].ToString();
            details.Add(Extrareason);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindItem(string UserName)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();


        GGWebService WService = new GGWebService();

        dt = WService.GetPermissions("Approval", UserName);
        string str = "";
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            str += dt.Rows[i]["PermissionName"].ToString().Trim().ToUpper() + ",";
        }

        return str;

    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindChallanNo(string PO_No, string ReportType)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        if (ReportType == "3")
            str = "Select Challanno,ChallanDt from IssueA where Po_No = '" + PO_No + "' and [Status] in ('Reject','Debit Note')";
        else if (ReportType == "4")
            str = "Select Challanno,ChallanDt from IssueF where Po_No = '" + PO_No + "' and [Status] in ('Reject','Debit Note')";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass Extrareason = new CommonClass();
            Extrareason.DataId = dtrow["ChallanDt"].ToString();
            Extrareason.DataValue = dtrow["Challanno"].ToString();
            details.Add(Extrareason);
        }

        return details.ToArray();
    }

    public class CommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region BindDebitNotGrid

    [WebMethod]
    public static List<Dictionary<string, object>> BindDebintNoteGrid(string UserName, string CompCode, string VendorId, string MatType, string ReportType)
    {
        DataTable dt = new DataTable();
        string str = "";
        if (ReportType == "3")
            str = "Sp_VaildDebit '" + VendorId + "','','" + CompCode + "','A'";
        else if (ReportType == "4")
            str = "Sp_VaildDebit '" + VendorId + "','','" + CompCode + "','F'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);

            }
            rows.Add(row);
        }

        return rows;
    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string CompCode, string MatType, string CUserName, string UserName, string CompName)
    {
        int ret = 0;
        foreach (Grddata row in Grddata.ToList())
        {

            SqlParameter[] param = new SqlParameter[26];

            param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            param[0].Value = CompCode;

            param[1] = new SqlParameter("@Compname", SqlDbType.VarChar);
            param[1].Value = CompName;

            param[2] = new SqlParameter("@UserName", SqlDbType.VarChar);
            param[2].Value = UserName;

            param[3] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
            param[3].Value = CUserName;

            param[4] = new SqlParameter("@PO_No", SqlDbType.VarChar);
            param[4].Value = row.PO_NO;

            param[5] = new SqlParameter("@po_ID", SqlDbType.VarChar);
            param[5].Value = row.po_id;

            param[6] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
            param[6].Value = row.grn_no;

            param[7] = new SqlParameter("@Foc_Qty", SqlDbType.VarChar);
            param[7].Value = row.FOCQty;

            param[8] = new SqlParameter("@D_Qty", SqlDbType.VarChar);
            param[8].Value = row.DebitQty;

            param[9] = new SqlParameter("@F_Qty", SqlDbType.VarChar);
            param[9].Value = row.FOCQty;

            param[10] = new SqlParameter("@Extra_reason", SqlDbType.VarChar);
            param[10].Value = row.ExtraReason;

            param[11] = new SqlParameter("@IdGroup", SqlDbType.VarChar);
            param[11].Value = row.grnid;

            param[12] = new SqlParameter("@Remarks", SqlDbType.VarChar);
            param[12].Value = row.Remarks.ToUpper();

            param[13] = new SqlParameter("@CutWasteQty", SqlDbType.VarChar);
            param[13].Value = row.CutWasteQty;

            param[14] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            param[14].Value = row.DebitChallanNo;

            param[15] = new SqlParameter("@DebitChallanDt", SqlDbType.VarChar);
            param[15].Value = row.DebitChallanDt;

            param[16] = new SqlParameter("@DebitNoteNo", SqlDbType.VarChar);
            param[16].Value = row.DebitNoteNo;

            param[17] = new SqlParameter("@DebitNoteDt", SqlDbType.VarChar);
            param[17].Value = row.DebitNoteDt;

            param[18] = new SqlParameter("@FOCChallanNo", SqlDbType.VarChar);
            param[18].Value = row.FOCChallanNo;

            param[19] = new SqlParameter("@FOCChallanDt", SqlDbType.VarChar);
            param[19].Value = row.FOCChallanDt;

            param[20] = new SqlParameter("@FOCNoteNo", SqlDbType.VarChar);
            param[20].Value = row.FOCNoteNo;

            param[21] = new SqlParameter("@FOCNoteDt", SqlDbType.VarChar);
            param[21].Value = row.FOCNoteDt;

            param[22] = new SqlParameter("@CUTChallanNo", SqlDbType.VarChar);
            param[22].Value = row.CUTChallanNo;

            param[23] = new SqlParameter("@CUTChallanDt", SqlDbType.VarChar);
            param[23].Value = row.CUTNoteDt;

            param[24] = new SqlParameter("@CUTNoteNo", SqlDbType.VarChar);
            param[24].Value = row.CUTNoteNo;

            param[25] = new SqlParameter("@CUTNoteDt", SqlDbType.VarChar);
            param[25].Value = row.CUTNoteDt;

            if (MatType == "F")
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_FabGRNUpdate", param);
            else if (MatType == "A")
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_AccGRNUpdate", param);
        }

        ret = 1;

        return ret.ToString();
    }

    public class Grddata
    {
        public string grn_no { get; set; }
        public string PO_NO { get; set; }
        public string DebitQty { get; set; }
        public string FOCQty { get; set; }
        public string CutWasteQty { get; set; }
        public string ExtraReason { get; set; }
        public string Remarks { get; set; }
        public string grnid { get; set; }
        public string po_id { get; set; }
        public string Req_id { get; set; }
        public string VendorId { get; set; }
        public string QtyReturn { get; set; }

        public string DebitChallanNo { get; set; }
        public string DebitChallanDt { get; set; }
        public string DebitNoteNo { get; set; }
        public string DebitNoteDt { get; set; }

        public string FOCChallanNo { get; set; }
        public string FOCChallanDt { get; set; }
        public string FOCNoteNo { get; set; }
        public string FOCNoteDt { get; set; }

        public string CUTChallanNo { get; set; }
        public string CUTChallanDt { get; set; }
        public string CUTNoteNo { get; set; }
        public string CUTNoteDt { get; set; }


        public string BuyerId { get; set; }
        public string StyleId { get; set; }
        public string FabId { get; set; }
        public string PrintId { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string ChallanNo { get; set; }
        public string Qty_issue { get; set; }
        public string Rate { get; set; }
        public string ExtraQty { get; set; }

        public string POOrderQty { get; set; }
        public string ReqOrderQty { get; set; }
        public string Key_Number { get; set; }
        public string Lib_Reason { get; set; }

    }
    #endregion

    #region Approve  issue  record
    [WebMethod]
    public static string ApproveIssueRecord(Grddata[] Grddata, string CompCode, string MatType, string CUserName, string UserName, string CompName)
    {
        int ret = 0;
        string str = "";
        string LogType = "";
        foreach (Grddata row in Grddata.ToList())
        {

            if (MatType == "F")
            {
                str = "Update Issuef set  QtyApproval=2,ExtraQty_Remark='" + row.Remarks + "'  where challanno='" + row.ChallanNo + "'";
                str += " and Compcode='" + CompCode + "' and Fabric ='" + row.FabId + "' and [Print] ='" + row.PrintId + "' and Colour ='" + row.ColourId + "'";
                str += "  and Quality ='" + row.QualityId + "'";

                LogType = "FABRIC ISSUE CHALLAN";
            }
            else if (MatType == "A")
            {
                str = "Update IssueA set  QtyApproval=2,ExtraQty_Remark='" + row.Remarks + "'  where challanno='" + row.ChallanNo + "'";
                str += " and Compcode='" + CompCode + "' and Accessory ='" + row.FabId + "' and [Type] ='" + row.PrintId + "'   and Size ='" + row.QualityId + "'";
                str += "  and Colour ='" + row.ColourId + "' ";

                LogType = "ACCESSORY ISSUE CHALLAN";
            }

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            SqlParameter[] paramsToStore = new SqlParameter[16];

            paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
            paramsToStore[0].Value = row.ChallanNo;

            paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[1].Value = row.FabId;

            paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
            paramsToStore[2].Value = 0;

            paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
            paramsToStore[3].Value = row.ColourId;

            paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[4].Value = 0;

            paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[5].Value = 0;

            paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[6].Value = 0;

            paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
            paramsToStore[7].Value = MatType;

            paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
            paramsToStore[8].Value = 0;

            paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
            paramsToStore[9].Value = 0;

            paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
            paramsToStore[10].Value = row.Rate;

            paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
            paramsToStore[11].Value = row.ExtraQty;

            paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
            paramsToStore[12].Value = row.Remarks;

            paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[13].Value = UserName;

            paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
            paramsToStore[14].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[15] = new SqlParameter("@LogType", SqlDbType.NVarChar);
            paramsToStore[15].Value = LogType;


            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

        }



        return ret.ToString();
    }


    #endregion

    #region Approve  PO  record
    [WebMethod]
    public static string ApprovePORecord(Grddata[] Grddata, string CompCode, string MatType, string CUserName, string UserName, string CompName)
    {
        int ret = 0;
        string str = "";
        string LogType = "";
        foreach (Grddata row in Grddata.ToList())
        {
            if (MatType == "A")
            {
                str = "Update PO_Acc set  RateApproval=2,ExtraQty_Remark='" + row.Remarks + "' ";
                str += "  where PO_no='" + row.PO_NO + "' and Key_Number='" + row.Key_Number + "'";
                str += " and Compcode='" + CompCode + "' and Accessory ='" + row.FabId + "' and [Type] ='" + row.PrintId + "' and Colour ='" + row.ColourId + "'";
                str += "  and Size ='" + row.QualityId + "'";

                LogType = "ACCESSORY PO ";

                str = "Update PO_Acc set  RateApproval=2,Bud_Unlock_DTTM=Getdate(),Bud_Unlock_User='" + UserName + "'  where PO_no='" + row.PO_NO + "'";
                str += " and Compcode='" + CompCode + "' ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            }

            if (MatType == "F")
            {
                str = "Update PO_fab set  RateApproval=2,ExtraQty_Remark='" + row.Remarks + "' ,Bud_Unlock_DTTM=Getdate(),Bud_Unlock_User='" + UserName + "'  ";
                str += "  where PO_no='" + row.PO_NO + "' and Key_Number='" + row.Key_Number + "'";
                str += " and Compcode='" + CompCode + "' and Fabric ='" + row.FabId + "' and [Print] ='" + row.PrintId + "' and Colour ='" + row.ColourId + "'";
                str += "  and Quality ='" + row.QualityId + "'";

                LogType = "Fabric PO ";

                str = "Update PO_fab set  RateApproval=2,Bud_Unlock_DTTM=Getdate(),Bud_Unlock_User='" + UserName + "'  where PO_no='" + row.PO_NO + "'";
                str += " and Compcode='" + CompCode + "' ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            }

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            SqlParameter[] paramsToStore = new SqlParameter[16];

            paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
            paramsToStore[0].Value = row.PO_NO;

            paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[1].Value = row.FabId;

            paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
            paramsToStore[2].Value = 0;

            paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
            paramsToStore[3].Value = row.ColourId;

            paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[4].Value = 0;

            paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[5].Value = row.PrintId;

            paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[6].Value = row.QualityId;

            paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
            paramsToStore[7].Value = MatType;

            paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
            paramsToStore[8].Value = 0;

            paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
            paramsToStore[9].Value = 0;

            paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
            paramsToStore[10].Value = row.Rate;

            paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
            paramsToStore[11].Value = row.Rate;

            paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
            paramsToStore[12].Value = row.Remarks;

            paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[13].Value = UserName;

            paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
            paramsToStore[14].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[15] = new SqlParameter("@LogType", SqlDbType.NVarChar);
            paramsToStore[15].Value = LogType;


            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

        }



        return ret.ToString();
    }
    #endregion

    #region Approve Lib record
    [WebMethod]
    public static string ApproveLibRecord(Grddata[] Grddata, string CompCode, string MatType, string CUserName, string UserName, string CompName)
    {
        int ret = 0;
        string str = "";
        foreach (Grddata row in Grddata.ToList())
        {
            if (MatType == "A")
            {
                str = " update r Set r.Lib_Qty = LP.lib_Qty  from req_acc r  inner Join Ol_lib_Pending LP on LP.Req_id = r.Id  where LP.Req_id =  '" + row.Req_id + "'  and LP.Mat_Type='A' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str = " update Ol_lib_Pending Set ApprovedBY='" + UserName + "',Approveddt=Getdate(),Lib_Reason='"+ row.Lib_Reason + "' where Req_id ='" + row.Req_id + "'  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str = "Update P Set ";
                str += " P.Lib_Qty = R.Lib_Qty";
                str += " From PO_Acc                     p";
                str += " Left Join Req_Acc            r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
                str += " Where r.id = '" + row.Req_id + "'";
                //str += " And R.CompCode = '" + Compcode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            if (MatType == "F")
            {
                str = " update r Set r.Lib_Qty = LP.lib_Qty  from req_fab r  inner Join Ol_lib_Pending LP on LP.Req_id = r.Id  where LP.Req_id =  '" + row.Req_id + "'  and LP.Mat_Type='F' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str = " update Ol_lib_Pending Set ApprovedBY='" + UserName + "',Approveddt=Getdate(),Lib_Reason='" + row.Lib_Reason + "' where Req_id ='" + row.Req_id + "'  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str = "Update P Set ";
                str += " P.Lib_Qty = R.Lib_Qty";
                str += " From PO_fab                     p";
                str += " Left Join Req_fab          r On P.Req_ID = R.ID And P.Req_No = R.Req_No ";
                str += " Where r.id = '" + row.Req_id + "'";
                //str += " And R.CompCode = '" + Compcode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
        }
        return ret.ToString();
    }
    #endregion

    #region Bind Grid PO Lock
    [WebMethod]
    public static List<Dictionary<string, object>> BindPOLockGrid(string Key_number)
    {
        DataTable dt = null;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
            , "GetLockedPO '" + Key_number + "'").Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion

}