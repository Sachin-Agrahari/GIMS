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

public partial class ExportOrder_Entry_GRN_Fabric_Receiving_Intertransfer : System.Web.UI.Page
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

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + GRNType + "','" + ValidDate(DateTime.Now.ToString("dd-MMM-yyyy")) + "');", true);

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
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string Party)
    {

        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.ol_GenrateGRN_No('" + Process + "','" + CompCode + "','" + MatType + "','E'," + Party + ",'"+ DateTime.Now.ToString("dd-MMM-yyyy") +"')";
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
            VendorDet.PTYID = dtrow["PTYID"].ToString();

            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
        public string PTYID { get; set; }

    }
    #endregion
    #region Bind Reference  NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRefNo[] BindReferenceNo(string Vendor, string Compcode)
    {

        List<CRefNo> details = new List<CRefNo>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindChallanNO '" + Vendor + "','" + Compcode + "','F','EMBROIDERY'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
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
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetGRNData(string Challanno, string ChallanCompcode, string BindType, string AddEdit, string CurrGrnNo)
    {
        DataTable dt = null;
        string str = "OL_SPBindGridProcessor '" + Challanno + "','" + ChallanCompcode + "','F','" + BindType + "','" + CurrGrnNo + "','" + AddEdit + "'";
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
    public static string SavedGRn(GridJdata[] GridJdata, string EditAdd, string GRNNo, string CompCode, string VendorCompCode, string Party, string MatType, string Process, string PartyID)
    {
        string ret = "0";
        string CurrGRN = "";
        string CurrCompcode = "";
        DataTable dt = new DataTable();
        string NewGRNNO = String.Empty;

        try
        {
            if (EditAdd == "1")
            {
                string MainId = GridJdata[0].IssueId;
                string Strdelete = "delete from Grn_fab_Jobber where id in (select G.id  from Grn_fab_Jobber G left join IssueF_Jobber I on I.Grn_ID = G.id where I.Id is null and G.Grn_no='" + GRNNo + "' and G.CompCode='" + CompCode + "')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Strdelete).ToString();
            }
            else
            {
                string str = String.Empty;
                NewGRNNO = GenerateGRNNo(CompCode, Process, "F", PartyID);
                //str = "Select dbo.ol_GenrateGRN_No('" + Process + "','" + CompCode + "','F','E')";
                //NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            }
            

            foreach (GridJdata row in GridJdata.ToList())
            {
                if (NewGRNNO !="")
                CurrGRN = NewGRNNO;
                else
                {
                    CurrGRN = row.GRNNO;
                }
                CurrCompcode = row.CompCode;

                SqlParameter[] paramsToStore = new SqlParameter[45];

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
                paramsToStore[8].Value = 0;

                paramsToStore[9] = new SqlParameter("@BinNo", SqlDbType.VarChar);
                paramsToStore[9].Value = 0;

                paramsToStore[10] = new SqlParameter("@Type", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Type;

                paramsToStore[11] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Status;

                paramsToStore[12] = new SqlParameter("@Sample", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Sample;

                paramsToStore[13] = new SqlParameter("@RecAgainst", SqlDbType.VarChar);
                paramsToStore[13].Value = row.RecAgainst;

                paramsToStore[14] = new SqlParameter("@GRNNO", SqlDbType.VarChar);
                paramsToStore[14].Value = CurrGRN;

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
                paramsToStore[35].Value = 0;

                paramsToStore[36] = new SqlParameter("@FromKeyNo", SqlDbType.VarChar);
                paramsToStore[36].Value = row.FromKeyNumber;

                paramsToStore[37] = new SqlParameter("@FromStyle", SqlDbType.VarChar);
                paramsToStore[37].Value = row.FromStyle;

                paramsToStore[38] = new SqlParameter("@FromBuyer", SqlDbType.VarChar);
                paramsToStore[38].Value = row.FromBuyer;

                paramsToStore[39] = new SqlParameter("@GSM", SqlDbType.VarChar);
                paramsToStore[39].Value = 0;

                paramsToStore[40] = new SqlParameter("@FileIndex", SqlDbType.VarChar);
                paramsToStore[40].Value = 0;

                paramsToStore[41] = new SqlParameter("@Party", SqlDbType.VarChar);
                paramsToStore[41].Value = Party;

                paramsToStore[42] = new SqlParameter("@EditAdd", SqlDbType.VarChar);
                paramsToStore[42].Value = EditAdd;

                paramsToStore[43] = new SqlParameter("@Po_No", SqlDbType.VarChar);
                paramsToStore[43].Value = row.Po_No;

                paramsToStore[44] = new SqlParameter("@PO_ID", SqlDbType.VarChar);
                paramsToStore[44].Value = row.PO_ID;


                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SP_CreateProcessorGRN", paramsToStore).ToString();

            }          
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

        public string FromKeyNumber { get; set; }
        public string FromStyle { get; set; }
        public string FromBuyer { get; set; }
        public string Po_No { get; set; }
        public string PO_ID { get; set; }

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
    #region Bind Open Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindopenGrid(string Compcode, string GrnNo, string DaysRight, string Status)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_SPOpenGRNProcessor '" + Compcode + "','" + GrnNo.Trim() + "'," + DaysRight + ",'" + Status + "',1";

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
}