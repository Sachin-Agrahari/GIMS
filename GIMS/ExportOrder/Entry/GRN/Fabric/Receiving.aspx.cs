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

public partial class ExportOrder_Entry_GRN_Fabric_Receiving : System.Web.UI.Page
{
    #region  Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "F";
        string GRNType = "0";
        string YARNType = "0";

        DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        //{
        //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
        Compcode = Session["CookieConnection"].ToString();
        //}

        LoginName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();
        GRNType = Request.QueryString["GRNType"].ToString();
        if (Request.QueryString["YARNType"] != null)
            YARNType = Request.QueryString["YARNType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + GRNType + "','" + YARNType + "','" + ValidDate(DateTime.Now.ToString("dd-MMM-yyyy")) + "');", true);

    }

    [WebMethod]
    public static string ValidDate(string Dttime)
    {
        string str = "Select top 1  Convert(varchar(20), DDate,106) DDate1,DDate from daysList where Holiday = 0  and   DDate <= '" + Dttime + "' ORder By DDate desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            Dttime = dt.Rows[0]["DDate1"].ToString();
        }

        //string minday = string.Empty;
        //string str = "Select isnull(DATEDIFF(dd, max(Grn_dt),Getdate()),0) minday from grn_fab where CompCode ='" + compcode + "' ";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //if (dt.Rows.Count > 0)
        //{
        //    foreach (DataRow dtrow in dt.Rows)
        //    {
        //        minday = dtrow["minday"].ToString();
        //    }
        //}

        return Dttime;
    }

    #endregion
    #region Generate GRN NO
    [WebMethod]
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string Party, string YARNType,string Date)
    {        
        if (YARNType == "1")
            YARNType = "Y";

        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.ol_GenrateGRN_No('" + Process + "','" + CompCode + "','" + MatType + "','" + YARNType + "',12725,'" + Date + "')";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Status, string Compcode, string GrnType)
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();
        string str = "";
        if (GrnType == "0")
        {
            str = "Ol_BindVendor '" + Compcode + "','','R'";
            //str = "OL_SPBindGRNVendor " + Status + ",'" + Compcode + "','F'";
        }
        else
        {
            str = "select distinct pty_mt.id,pty_mt.name Vendor from pty_mt left join pty_mt_type on pty_mt.id=pty_mt_type.pty_mtid where pty_mt_type.type In ('Fabric Supplier', 'General Supplier', 'Jobber') And Isnull(pty_mt.mv_Block,'') <> 'Y' order by pty_mt.name";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CVendor VendorDet = new CVendor();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Vendor = dtrow["Vendor"].ToString();


            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }

    }
    #endregion
    #region Bind Reference  NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRefNo[] BindReferenceNo(string Vendor, string Compcode,string G_Date)
    {

        List<CRefNo> details = new List<CRefNo>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindChallanNO '" + Vendor + "','" + Compcode + "','F','Jobber','" + G_Date + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        //SqlParameter[] paramsToStore = new SqlParameter[2];

        //  paramsToStore[0] = new SqlParameter("@Vendor", SqlDbType.VarChar);
        //  paramsToStore[0].Value = Vendor;

        // paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        // paramsToStore[1].Value = Compcode;


        //  DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPBindChallanNO", paramsToStore);

        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            CRefNo RefDet = new CRefNo();
            RefDet.ChallanNo = dtrow["Challanno"].ToString();
            RefDet.CompCode = dtrow["CompCode"].ToString();
            details.Add(RefDet);
        }

        return details.ToArray();
    }
    public class CRefNo
    {
        public string ChallanNo { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Get CompCode
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetGRNData(string Challanno, string ChallanCompcode)
    {
        DataTable dt = null;
        string str = "OL_SPBindGRNReceived '" + Challanno + "','" + ChallanCompcode + "'";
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
    #region Bind ChallanDetail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanDet[] ChallanDetail(string PremisesId)
    {



        List<CChallanDet> details = new List<CChallanDet>();
        DataTable dt = new DataTable();

        string str = "Select CompCode Vendor,* from PREMISES where id=" + PremisesId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CChallanDet ChallanDet = new CChallanDet();
            ChallanDet.Vendor = dtrow["Vendor"].ToString();
            details.Add(ChallanDet);
        }

        return details.ToArray();
    }
    public class CChallanDet
    {
        public string Vendor { get; set; }
        public string Status { get; set; }
        public string Process { get; set; }

    }
    #endregion
    #region Bind Rack No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRackDet[] BindRackNo(string Compcode)
    {
        List<CRackDet> details = new List<CRackDet>();
        DataTable dt = new DataTable();

        string str = "Select ID,Rack from Rack where Compcode='" + Compcode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CRackDet RackDet = new CRackDet();
            RackDet.Id = dtrow["ID"].ToString();
            RackDet.RackNo = dtrow["Rack"].ToString();


            details.Add(RackDet);
        }

        return details.ToArray();
    }
    public class CRackDet
    {
        public string Id { get; set; }
        public string RackNo { get; set; }

    }
    #endregion
    #region Bind Bin No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBinDet[] BindBinNo(string RackId)
    {

        List<CBinDet> details = new List<CBinDet>();
        DataTable dt = new DataTable();

        string str = "Select Id,BinName,Capacity from BinMaster where RackID=" + RackId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CBinDet RackDet = new CBinDet();
            RackDet.Id = dtrow["ID"].ToString();
            RackDet.BinNo = dtrow["BinName"].ToString();
            RackDet.Capacity = dtrow["Capacity"].ToString();

            details.Add(RackDet);
        }

        return details.ToArray();
    }
    public class CBinDet
    {
        public string Id { get; set; }
        public string BinNo { get; set; }
        public string Capacity { get; set; }
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SavedGRn(GridJdata[] GridJdata, string EditAdd, string GRNNo, string CompCode, string VendorCompCode, string YARNType, string Party)
    {
        string ret = "0";
        string CurrGRN = "";
        string CurrCompcode = "";
        string RecFlag = "";
        string strGRnUpdate = "";
        DataTable dt = new DataTable();
        //string StrCheck = "Select Distinct g.Grn_no, G.CompCode fROM Grn_fab G Inner Join IssueF	I on G.ID = I.Grn_ID Where g.CompCode = '" + CompCode + "' And G.Grn_no = '" + GRNNo + "'";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];

        //if (dt.Rows.Count == 0)
        //{
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {

                if (EditAdd == "0")
                {
                    string MainId = GridJdata[0].MainIssuedId;
                    //string Strdelete = "Delete from Grn_fab where Grn_no='" + GRNNo + "' and CompCode='" + CompCode + "' and Isu_ID not in(Select item from dbo.split('" + MainId + "',',')) ";
                    string Strdelete = "delete from grn_fab where id in (select G.id  from grn_fab G left join IssueF I on I.Grn_ID = G.id where I.Id is null and G.Grn_no='" + GRNNo + "' and G.CompCode='" + CompCode + "')";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, Strdelete).ToString();
                }

                foreach (GridJdata row in GridJdata.ToList())
                {
                    if (row.MainIssue != "" && row.MainIssue != "0")
                    {
                        string str = " Update Grn_Fab set FileIndex='" + row.Fileindex + "'  where id in(Select Grn_id from Issuef where Id='" + row.MainIssue + "')";
                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                        continue;
                    }
                    else
                    {

                        CurrGRN = row.GRNNO;
                        CurrCompcode = row.CompCode;
                        SqlParameter[] paramsToStore = new SqlParameter[43];

                        paramsToStore[0] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                        paramsToStore[0].Value = row.Fabric;

                        paramsToStore[1] = new SqlParameter("@Print", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.Print;

                        paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.Colour;

                        paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.Quality;

                        paramsToStore[4] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Process;

                        paramsToStore[5] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[5].Value = row.Rate;

                        paramsToStore[6] = new SqlParameter("@Qty", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Qty;

                        paramsToStore[7] = new SqlParameter("@RecQty", SqlDbType.VarChar);
                        paramsToStore[7].Value = row.RecQty;

                        paramsToStore[8] = new SqlParameter("@RackNo", SqlDbType.VarChar);
                        paramsToStore[8].Value = row.RackNo;

                        paramsToStore[9] = new SqlParameter("@BinNo", SqlDbType.VarChar);
                        paramsToStore[9].Value = row.BinNo;

                        paramsToStore[10] = new SqlParameter("@Type", SqlDbType.VarChar);
                        paramsToStore[10].Value = row.Type;

                        paramsToStore[11] = new SqlParameter("@Status", SqlDbType.VarChar);
                        paramsToStore[11].Value = row.Status;

                        paramsToStore[12] = new SqlParameter("@Sample", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.Sample;

                        paramsToStore[13] = new SqlParameter("@RecAgainst", SqlDbType.VarChar);
                        paramsToStore[13].Value = row.RecAgainst;

                        paramsToStore[14] = new SqlParameter("@GRNNO", SqlDbType.VarChar);
                        paramsToStore[14].Value = row.GRNNO;

                        paramsToStore[15] = new SqlParameter("@Billable", SqlDbType.VarChar);
                        paramsToStore[15].Value = (row.Billable == "true" ? "Y" : "N");

                        paramsToStore[16] = new SqlParameter("@GRNDate", SqlDbType.VarChar);
                        paramsToStore[16].Value = row.GRNDate;

                        paramsToStore[17] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.Vendor;

                        paramsToStore[18] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                        paramsToStore[18].Value = row.ChallanNo;

                        paramsToStore[19] = new SqlParameter("@ChallanDate", SqlDbType.VarChar);
                        paramsToStore[19].Value = row.ChallanDate;

                        paramsToStore[20] = new SqlParameter("@GateEntryNo", SqlDbType.VarChar);
                        paramsToStore[20].Value = row.GateEntryNo;

                        paramsToStore[21] = new SqlParameter("@GateEntryDate", SqlDbType.VarChar);
                        paramsToStore[21].Value = row.GateEntryDate;

                        paramsToStore[22] = new SqlParameter("@IssueId", SqlDbType.VarChar);
                        paramsToStore[22].Value = (row.IssueId == "" ? "0" : row.IssueId);

                        paramsToStore[23] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.Key_Number;

                        paramsToStore[24] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.Style;

                        paramsToStore[25] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.Buyer;

                        paramsToStore[26] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.LoginName;

                        paramsToStore[27] = new SqlParameter("@CompName", SqlDbType.VarChar);
                        paramsToStore[27].Value = row.CompName;

                        paramsToStore[28] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.IPAddress;

                        paramsToStore[29] = new SqlParameter("@Import", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.Import;

                        paramsToStore[30] = new SqlParameter("@UOM", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.UOM;

                        paramsToStore[31] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.CompCode;

                        paramsToStore[32] = new SqlParameter("@CompID", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.CompID;

                        paramsToStore[33] = new SqlParameter("@Width", SqlDbType.VarChar);
                        paramsToStore[33].Value = row.Width;

                        paramsToStore[34] = new SqlParameter("@GrnID", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.GrnID;

                        paramsToStore[35] = new SqlParameter("@BaleNo", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.BaleNo;

                        paramsToStore[36] = new SqlParameter("@FromKeyNo", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.FromKeyNumber;

                        paramsToStore[37] = new SqlParameter("@FromStyle", SqlDbType.VarChar);
                        paramsToStore[37].Value = row.FromStyle;

                        paramsToStore[38] = new SqlParameter("@FromBuyer", SqlDbType.VarChar);
                        paramsToStore[38].Value = row.FromBuyer;

                        paramsToStore[39] = new SqlParameter("@GSM", SqlDbType.VarChar);
                        paramsToStore[39].Value = row.GSM_N;

                        paramsToStore[40] = new SqlParameter("@FileIndex", SqlDbType.VarChar);
                        paramsToStore[40].Value = row.Fileindex;

                        paramsToStore[41] = new SqlParameter("@Party", SqlDbType.VarChar);
                        paramsToStore[41].Value = Party;

                        paramsToStore[42] = new SqlParameter("@YARNType", SqlDbType.VarChar);
                        paramsToStore[42].Value = YARNType;


                        RecFlag = " Update IssueF Set Rec_flag='Y' where Challanno='" + row.ChallanNo + "' and CompCode='" + VendorCompCode + "'";
                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SP_CreateGRN", paramsToStore).ToString();
                    }
                }
                strGRnUpdate = "OL_SPUPDateGRNMaterialGroup '" + CurrGRN + "','" + CurrCompcode + "'";

                if (EditAdd == "1")
                {
                    strGRnUpdate += RecFlag;
                }
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strGRnUpdate).ToString();
                trans.Commit();
                conn.Close();

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }
        return ret.ToString();
        // }
        //else
        //{
        //    return ret = "3";
        //}
    }

    public class GridJdata
    {
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string Rate { get; set; }
        public string Qty { get; set; }
        public string RecQty { get; set; }
        public string RackNo { get; set; }
        public string BinNo { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string Sample { get; set; }
        public string RecAgainst { get; set; }
        public string GRNNO { get; set; }
        public string Billable { get; set; }
        public string GRNDate { get; set; }
        public string Vendor { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string GateEntryNo { get; set; }
        public string GateEntryDate { get; set; }
        public string IssueId { get; set; }

        public string Key_Number { get; set; }
        public string Style { get; set; }
        public string Buyer { get; set; }

        public string LoginName { get; set; }
        public string CompName { get; set; }
        public string IPAddress { get; set; }

        public string Import { get; set; }
        public string UOM { get; set; }
        public string CompCode { get; set; }
        public string CompID { get; set; }
        public string Width { get; set; }
        public string GrnID { get; set; }
        public string BaleNo { get; set; }

        public string FromKeyNumber { get; set; }
        public string FromStyle { get; set; }
        public string FromBuyer { get; set; }
        public string MainIssuedId { get; set; }
        public string GSM_N { get; set; }
        public string Fileindex { get; set; }
        public string MainIssue { get; set; }
    }
    
    #endregion
    #region Bind Already Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetAlreadyGRNData(string Fabric, string Print, string Colour, string Quality, string CompCode)
    {
        DataTable dt = null;
        string str = "OL_SPShowAlreadyExistData " + Fabric + "," + Print + "," + Colour + "," + Quality + ",'" + CompCode + "'";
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
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";

        if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion
    #region Auto Select Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremisesDet[] AutoSelectPremises(string PremisesId, string ChallanNo)
    {

        DataTable dt = new DataTable();
        List<CPremisesDet> details = new List<CPremisesDet>();

        string str = "  Select P.PREMISES,PMS.CompCode from IssueF  I";
        str += " Left Join PTY_MT P on I.Vendor=P.Id";
        str += " Left Join PREMISES PMS on P.PREMISES=PMS.id";
        str += " where Challanno='" + ChallanNo + "' and I.CompCode = (Select CompCode from PREMISES where id =" + PremisesId + ")";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            HttpContext.Current.Session["CompanyID"] = dtrow["PREMISES"].ToString();
            HttpContext.Current.Session["CookieConnection"] = dtrow["CompCode"].ToString();

            CPremisesDet PremisesDet = new CPremisesDet();
            PremisesDet.Premises = dtrow["PREMISES"].ToString();
            PremisesDet.CompCode = dtrow["CompCode"].ToString();

            details.Add(PremisesDet);
        }

        return details.ToArray();
    }

    public class CPremisesDet
    {
        public string Premises { get; set; }
        public string CompCode { get; set; }


    }
    #endregion
    // Edit Work on Sushant0
    #region Bind EditReceive
    [WebMethod]
    public static List<Dictionary<string, object>> EditReceive(string Compcode, string Fdate, string Tdate, string GRn_NO, string GRNType, string YARNType)
    {
        string str = "";
        DataTable dt = null;
        if (GRNType == "0")
        {

            if (GRn_NO == "0")
            {
                str = "OL_SPBindGRNReceivedEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',1,'','" + YARNType + "'";
            }
            else
            {
                str = "OL_SPBindGRNReceivedEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',3,'" + GRn_NO + "','" + YARNType + "'";
            }
        }
        else
        {

            str = "OL_SPBindGRNReceivedEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',4,'" + GRn_NO + "','" + YARNType + "'";
        }


        //if (GRn_NO.Trim() != "0")
        //{
        //    dt.RowFilter = "StyleNo like '" + Styleid.Trim() + "%' ";
        //}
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
    #region Bind GRN NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGRNNO[] BindGRNNO(string Compcode, string Fdate, string Tdate, string GRNTYpe, string YARNType)
    {

        List<CGRNNO> details = new List<CGRNNO>();
        DataTable dt = new DataTable();
        string str = "";
        if (GRNTYpe == "0")
        {
            str = "OL_SPBindGRNReceivedEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',2,'','" + YARNType + "'";
        }
        else
        {
            str = "EditGeneralGRN_No '','" + Compcode + "','" + Fdate + "','" + Tdate + "',1,'" + YARNType + "'";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGRNNO VendorDet = new CGRNNO();
            VendorDet.GRNNO = dtrow["Grn_no"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    public class CGRNNO
    {
        public string GRNNO { get; set; }

    }
    #endregion
    #region Bind REBindAllField
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CReBind[] REBindAllField(string Challanno, string ChallanCompcode, string FabricID, string Print
        , string Color, string Quality, string Grn_No)
    {

        List<CReBind> details = new List<CReBind>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindGRNReceived_EditiNew '" + Challanno + "','" + ChallanCompcode + "','" + FabricID + "','" + Print + "','" + Color + "','" + Quality + "','" + Grn_No + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            CReBind Obj = new CReBind();
            Obj.LblGRNNo = dt.Rows[0]["Grn_no"].ToString();
            Obj.TxtGRNDate = dt.Rows[0]["Grn_dt"].ToString();
            Obj.TxtChallanNo = dt.Rows[0]["Challanno"].ToString();
            Obj.TxtChallanDate = dt.Rows[0]["ChallanDate"].ToString();
            Obj.txtGateNo = dt.Rows[0]["GateEntryNo"].ToString();
            Obj.txtGateDate = dt.Rows[0]["GateEntryDt"].ToString();
            Obj.DDLVendorCompCode = dt.Rows[0]["Vendor"].ToString();
            Obj.DDLVendorName = dt.Rows[0]["VendorName"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CReBind
    {
        public string LblGRNNo { get; set; }
        public string TxtChallanNo { get; set; }
        public string TxtChallanDate { get; set; }
        public string txtGateNo { get; set; }
        public string txtGateDate { get; set; }
        public string TxtGRNDate { get; set; }
        public string DDLVendorCompCode { get; set; }
        public string DDLVendorName { get; set; }

    }
    #endregion
    #region Bind Grid at edit case
    [WebMethod]
    public static List<Dictionary<string, object>> BindEDitGrid(string GRN_No, string Compcode)
    {
        DataTable dt = null;
        string str = "OL_SPBindGRN_EDIT '" + GRN_No + "','" + Compcode + "'";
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
    #region GENERAL RECEIVING
    #region Bind GENERAL  RECEIVING BUYER
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenBuyer[] BindGBuyer()
    {

        List<CGenBuyer> details = new List<CGenBuyer>();
        DataTable dt = new DataTable();

        string str = "Select Buyer BuyerId,P.Alias BuyerName from Style  S Inner  Join PTY_MT P on P.Id=S.Buyer Group By S.Buyer,P.Alias order by P.Alias";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenBuyer BuyerDet = new CGenBuyer();
            BuyerDet.BuyerID = dtrow["BuyerId"].ToString();
            BuyerDet.BuyerName = dtrow["BuyerName"].ToString();

            details.Add(BuyerDet);
        }

        return details.ToArray();
    }
    public class CGenBuyer
    {
        public string BuyerID { get; set; }
        public string BuyerName { get; set; }

    }
    #endregion
    #region Bind GENERAL RECEIVING STYLE
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenSTYLE[] BindGStyle(string GenStyle, string Genbuyer)
    {

        List<CGenSTYLE> details = new List<CGenSTYLE>();
        DataTable dt = new DataTable();

        // string str = "Select Id StyleId,StylenO  from Style where Buyer=" + BuyerId + " Group By Id,StylenO  order by StylenO";
        string str = "";
        if (GenStyle == "")
            str = "Select distinct  top 50  Id StyleId,StylenO  from Style  where Buyer=" + Genbuyer + " order by StylenO";
        else
            str = "Select distinct  Id StyleId,StylenO  from Style where  Buyer=" + Genbuyer + " and StylenO  like '" + GenStyle + "%' and StylenO <>'1' and ISNULL(SDTTM,GETDATE())>'01-Jan-2014' order by StylenO";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenSTYLE StyleDet = new CGenSTYLE();
            StyleDet.StyleID = dtrow["StyleId"].ToString().Trim();
            StyleDet.StyleNo = dtrow["StylenO"].ToString().Trim();

            details.Add(StyleDet);
        }

        return details.ToArray();
    }
    public class CGenSTYLE
    {
        public string StyleID { get; set; }
        public string StyleNo { get; set; }

    }
    #endregion
    #region Bind GENERAL RECEIVING KeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenKeyNumber[] BindGKeynumber(string StyleNo, string StyleId)
    {

        List<CGenKeyNumber> details = new List<CGenKeyNumber>();
        DataTable dt = new DataTable();

        string str = "SP_OLGetGeneralKeyNumber '" + StyleNo + "','" + StyleId + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenKeyNumber KeyNumberDet = new CGenKeyNumber();
            KeyNumberDet.KeyNumber = dtrow["Key_Number"].ToString();

            details.Add(KeyNumberDet);
        }

        return details.ToArray();
    }
    public class CGenKeyNumber
    {
        public string KeyNumber { get; set; }

    }
    #endregion
    #region Bind GENERAL RECEIVING FABRIC
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGFabric[] BindGFabric()
    {

        List<CGFabric> details = new List<CGFabric>();
        DataTable dt = new DataTable();

        string str = "Select distinct ID,FABRIC  from FABRIC order by FABRIC";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGFabric Obj = new CGFabric();
            Obj.Id = dtrow["ID"].ToString();
            Obj.Fabric = dtrow["FABRIC"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGFabric
    {
        public string Id { get; set; }
        public string Fabric { get; set; }


    }
    #endregion
    #region  BindGPrint
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGPrint[] BindGPrint()
    {

        List<CGPrint> details = new List<CGPrint>();
        DataTable dt = new DataTable();

        string str = "select distinct id,Name PrintName from [PRINT] order by Name ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGPrint Obj = new CGPrint();
            Obj.Id = dtrow["id"].ToString();
            Obj.Print = dtrow["PrintName"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGPrint
    {
        public string Id { get; set; }
        public string Print { get; set; }


    }
    #endregion
    #region BindGColour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGColour[] BindGColour(string SearchAble)
    {
        string str = "";
        List<CGColour> details = new List<CGColour>();
        DataTable dt = new DataTable();
        if (SearchAble == "")
            str = "select distinct top 100 id,Name ColourName from COLOUR order by  Name";
        else
            str = "Select  id,Name ColourName from COLOUR  where Name like '" + SearchAble + "%'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGColour Obj = new CGColour();
            Obj.Id = dtrow["id"].ToString();
            Obj.Colour = dtrow["ColourName"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGColour
    {
        public string Id { get; set; }
        public string Colour { get; set; }


    }
    #endregion
    #region BindGQuality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGQuality[] BindGQuality(string Fabric)
    {

        List<CGQuality> details = new List<CGQuality>();
        DataTable dt = new DataTable();

        string str = " select distinct Id,QUALITY from  QUALITY where fabric=" + Fabric + " group by Id,QUALITY order by QUALITY   ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGQuality Obj = new CGQuality();
            Obj.Id = dtrow["Id"].ToString();
            Obj.Quality = dtrow["QUALITY"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGQuality
    {
        public string Id { get; set; }
        public string Quality { get; set; }

    }
    #endregion
    #region BindGUnits
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGUNITS[] BindGUnits()
    {

        List<CGUNITS> details = new List<CGUNITS>();
        DataTable dt = new DataTable();
        string str = " select distinct id,UNITS  from UNIT where UNITS in ('MTR','KGS','YRD')";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGUNITS Obj = new CGUNITS();
            Obj.Id = dtrow["Id"].ToString();
            Obj.UNITS = dtrow["UNITS"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGUNITS
    {
        public string Id { get; set; }
        public string UNITS { get; set; }

    }
    #endregion
    #region BindGProcess
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGProcess[] BindGProcess()
    {

        List<CGProcess> details = new List<CGProcess>();
        DataTable dt = new DataTable();

        string str = "Select ProcessIndex Id,Process_Type from Process where id <>67 and id<>93 and isnull(ProcessIndex,'')<>'' order by Process_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGProcess Obj = new CGProcess();
            Obj.Id = dtrow["id"].ToString();
            Obj.Process = dtrow["Process_Type"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGProcess
    {
        public string Id { get; set; }
        public string Process { get; set; }

    }
    #endregion
    #region BindGWidth
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGWidth[] BindGWidth(string Fabric, string Quality)
    {

        List<CGWidth> details = new List<CGWidth>();
        DataTable dt = new DataTable();
        string str = "select  distinct width from fabricWidth where fabric='" + Fabric + "' and Quality='" + Quality + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CGWidth Obj = new CGWidth();
            //.. Obj.Id = dtrow["id"].ToString();
            Obj.width = dtrow["width"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class CGWidth
    {
        public string Id { get; set; }
        public string width { get; set; }

    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SavedGeneralGRn(GridJdataGeneral[] GridJdata, string EditAdd, string GRNNo, string CompCode, string VendorCompCode)
    {
        string ret = "0";
        string CurrGRN = "";
        string CurrCompcode = "";
        DataTable dt = new DataTable();

        try
        {
            if (EditAdd == "1")
            {
                string MainId = GridJdata[0].MainIssuedId;


                string Strdelete = "delete from grn_fab where id in (select G.id  from grn_fab G left join IssueF I on I.Grn_ID = G.id where I.Id is null and G.Grn_no='" + GRNNo + "' and G.CompCode='" + CompCode + "')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Strdelete).ToString();
            }


            foreach (GridJdataGeneral row in GridJdata.ToList())
            {

                CurrGRN = row.GRNNO;
                CurrCompcode = row.CompCode;
                SqlParameter[] paramsToStore = new SqlParameter[41];

                paramsToStore[0] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Fabric;

                paramsToStore[1] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[1].Value = row.Print;

                paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Colour;

                paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Quality;

                paramsToStore[4] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Process;

                paramsToStore[5] = new SqlParameter("@Rate", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Rate;

                paramsToStore[6] = new SqlParameter("@Qty", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Qty;

                paramsToStore[7] = new SqlParameter("@RecQty", SqlDbType.VarChar);
                paramsToStore[7].Value = row.RecQty;

                paramsToStore[8] = new SqlParameter("@RackNo", SqlDbType.VarChar);
                paramsToStore[8].Value = row.RackNo;

                paramsToStore[9] = new SqlParameter("@BinNo", SqlDbType.VarChar);
                paramsToStore[9].Value = row.BinNo;

                paramsToStore[10] = new SqlParameter("@Type", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Type;

                paramsToStore[11] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Status;

                paramsToStore[12] = new SqlParameter("@Sample", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Sample;

                paramsToStore[13] = new SqlParameter("@RecAgainst", SqlDbType.VarChar);
                paramsToStore[13].Value = row.RecAgainst;

                paramsToStore[14] = new SqlParameter("@GRNNO", SqlDbType.VarChar);
                paramsToStore[14].Value = row.GRNNO;

                paramsToStore[15] = new SqlParameter("@Billable", SqlDbType.VarChar);
                paramsToStore[15].Value = (row.Billable == "True" ? "Y" : "N");

                paramsToStore[16] = new SqlParameter("@GRNDate", SqlDbType.VarChar);
                paramsToStore[16].Value = row.GRNDate;

                paramsToStore[17] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                paramsToStore[17].Value = row.Vendor;

                paramsToStore[18] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                paramsToStore[18].Value = row.ChallanNo;

                paramsToStore[19] = new SqlParameter("@ChallanDate", SqlDbType.VarChar);
                paramsToStore[19].Value = row.ChallanDate;

                paramsToStore[20] = new SqlParameter("@GateEntryNo", SqlDbType.VarChar);
                paramsToStore[20].Value = row.GateEntryNo;

                paramsToStore[21] = new SqlParameter("@GateEntryDate", SqlDbType.VarChar);
                paramsToStore[21].Value = row.GateEntryDate;

                paramsToStore[22] = new SqlParameter("@IssueId", SqlDbType.VarChar);
                paramsToStore[22].Value = 1;//(row.IssueId == "" ? "0" : row.IssueId);

                paramsToStore[23] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[23].Value = row.Key_Number;

                paramsToStore[24] = new SqlParameter("@Style", SqlDbType.VarChar);
                paramsToStore[24].Value = row.Style;

                paramsToStore[25] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[25].Value = row.Buyer;

                paramsToStore[26] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[26].Value = row.LoginName;

                paramsToStore[27] = new SqlParameter("@CompName", SqlDbType.VarChar);
                paramsToStore[27].Value = row.CompName;

                paramsToStore[28] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[28].Value = row.IPAddress;

                paramsToStore[29] = new SqlParameter("@Import", SqlDbType.VarChar);
                paramsToStore[29].Value = row.Import;

                paramsToStore[30] = new SqlParameter("@UOM", SqlDbType.VarChar);
                paramsToStore[30].Value = row.UOM;

                paramsToStore[31] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[31].Value = row.CompCode;

                paramsToStore[32] = new SqlParameter("@CompID", SqlDbType.VarChar);
                paramsToStore[32].Value = row.CompID;

                paramsToStore[33] = new SqlParameter("@Width", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Width;

                paramsToStore[34] = new SqlParameter("@GrnID", SqlDbType.VarChar);
                paramsToStore[34].Value = row.GrnID;

                paramsToStore[35] = new SqlParameter("@BaleNo", SqlDbType.VarChar);
                paramsToStore[35].Value = row.BaleNo;

                paramsToStore[36] = new SqlParameter("@FromKeyNo", SqlDbType.VarChar);
                paramsToStore[36].Value = row.FromKeyNumber;

                paramsToStore[37] = new SqlParameter("@FromStyle", SqlDbType.VarChar);
                paramsToStore[37].Value = row.FromStyle;

                paramsToStore[38] = new SqlParameter("@FromBuyer", SqlDbType.VarChar);
                paramsToStore[38].Value = row.FromBuyer;

                paramsToStore[39] = new SqlParameter("@GSM", SqlDbType.VarChar);
                paramsToStore[39].Value = row.GSM_N;

                paramsToStore[40] = new SqlParameter("@FileIndex", SqlDbType.VarChar);
                paramsToStore[40].Value = row.FileIndex;

                // RecFlag = " Update IssueF Set Rec_flag='Y' where Challanno='" + row.ChallanNo + "' and CompCode='" + VendorCompCode + "'";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SP_Insert_General_Fabric", paramsToStore).ToString();


            }

            string strGRnUpdate = "OL_SPUPDateGRNMaterialGroup '" + CurrGRN + "','" + CurrCompcode + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strGRnUpdate).ToString();

        }
        catch
        {
        }
        return ret.ToString();
        // }
        //else
        //{
        //    return ret = "3";
        //}
    }
    public class GridJdataGeneral
    {

        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string Rate { get; set; }
        public string Qty { get; set; }
        public string RecQty { get; set; }
        public string RackNo { get; set; }
        public string BinNo { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string Sample { get; set; }
        public string RecAgainst { get; set; }
        public string GRNNO { get; set; }
        public string Billable { get; set; }
        public string GRNDate { get; set; }
        public string Vendor { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string GateEntryNo { get; set; }
        public string GateEntryDate { get; set; }
        public string IssueId { get; set; }

        public string Key_Number { get; set; }
        public string Style { get; set; }
        public string Buyer { get; set; }

        public string LoginName { get; set; }
        public string CompName { get; set; }
        public string IPAddress { get; set; }

        public string Import { get; set; }
        public string UOM { get; set; }
        public string CompCode { get; set; }
        public string CompID { get; set; }
        public string Width { get; set; }
        public string GrnID { get; set; }
        public string BaleNo { get; set; }

        public string FromKeyNumber { get; set; }
        public string FromStyle { get; set; }
        public string FromBuyer { get; set; }
        public string MainIssuedId { get; set; }
        public string GSM_N { get; set; }
        public string FileIndex { get; set; }

    }
    #endregion
    #region Bind BindGeneralEDitGrid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGeneralEDitGrid(string GRN_No, string Compcode)
    {
        DataTable dt = null;
        string str = "GeneralEditReceving '" + Compcode + "','" + GRN_No + "'";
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
    #endregion
    #region Check Duplicate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDuplicateIndex(string FileIndex)
    {
        string retVal = "0";

        string str = "select count(*) from grn_fab where fileindex='" + FileIndex + "'";
        retVal = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return retVal;

    }
    #endregion
    #region Get ProcessIndex
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetProcessIndex(string ProcessName)
    {
        string ProcessIndex = "";
        string str = "";
        str = "Select ProcessIndex from Process  where Process_Type='" + ProcessName + "'";
        ProcessIndex = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ProcessIndex.ToString();
    }

    #endregion

}