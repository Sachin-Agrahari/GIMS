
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
public partial class ExportOrder_Entry_GRN_Default : System.Web.UI.Page
{
    #region  Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "A";
        string GRNType = "0";

        DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        //{
        //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
        Compcode = Session["CookieConnection"].ToString();
        // }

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

        return Dttime;
    }

    #endregion
    #region Generate GRN NO
    [WebMethod]
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string GRNTYpe)
    {

        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.ol_GenrateGRN_No('" + Process + "','" + CompCode + "','" + MatType + "','" + (GRNTYpe == "2" ? "IE" : "") + "',0,Getdate())";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Compcode, string SaveType, string GRNTYpe)
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();
        string str = "";
      

        if (SaveType == "0")
            str = "Ol_BindVendor '" + Compcode + "','','" + GRNTYpe + "'";
        else
        {
            str = "select distinct pty_mt.id,pty_mt.name Vendor";
            str += " from pty_mt left join pty_mt_type on pty_mt.id=pty_mt_type.pty_mtid ";
            str += " where pty_mt_type.type In ('Accessory Supplier', 'General Supplier', 'Jobber') and  IE_Party in ('Y')";
            str += "  And Isnull(pty_mt.mv_Block,'') <> 'Y' order by pty_mt.name";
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
    //public static CVendor[] BindVendor(string Status, string Compcode, string SaveType)
    //{

    //    List<CVendor> details = new List<CVendor>();
    //    DataTable dt = new DataTable();
    //    string str = "";
    //    if (SaveType == "0")
    //        str = "OL_SPBindGRNVendor " + Status + ",'" + Compcode + "','A'";
    //    else
    //    {
    //        str = "select distinct pty_mt.id,pty_mt.name Vendor";
    //        str += " from pty_mt left join pty_mt_type on pty_mt.id=pty_mt_type.pty_mtid ";
    //        str += " where pty_mt_type.type In ('Accessory Supplier', 'General Supplier', 'Jobber')";
    //        str += "  And Isnull(pty_mt.mv_Block,'') <> 'Y' order by pty_mt.name";
    //    }

    //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

    //    foreach (DataRow dtrow in dt.Rows)
    //    {
    //        CVendor VendorDet = new CVendor();
    //        VendorDet.Id = dtrow["Id"].ToString();
    //        VendorDet.Vendor = dtrow["Vendor"].ToString();


    //        details.Add(VendorDet);
    //    }

    //    return details.ToArray();
    //}
    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }

    }
    #endregion
    #region Bind Reference  NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRefNo[] BindReferenceNo(string Vendor, string Compcode, string MatType, string GRNTYpe)
    {

        List<CRefNo> details = new List<CRefNo>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindChallanNO_Acc " + Vendor + ",'" + Compcode + "','" + MatType + "','" + (GRNTYpe == "2" ? "IE" : "") + "'";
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
    public static List<Dictionary<string, object>> GetGRNData(string Challanno, string ChallanCompcode, string MatType, string GRNTYpe)
    {
        DataTable dt = null;
        string str = "OL_SPBindGRNReceived '" + Challanno + "','" + ChallanCompcode + "','" + MatType + "','" + (GRNTYpe == "2" ? "IE" : "") + "'";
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
    public static string SavedGRn(GridJdata[] GridJdata, string EditAdd, string GRNNo, string CompCode, string VendorCompCode, string GRNTYpe)
    {
        string ret = "0";
        string CurrGRN = "";
        string CurrCompcode = "";
        string RecFlag = "";
        string strGRnUpdate = "";
        DataTable dt = new DataTable();


        try
        {
            if (EditAdd == "0")
            {
                string MainId = GridJdata[0].MainIssuedId;


                string Strdelete = "delete from grn_acc where id in (select G.id  from grn_acc G left join IssueA I on I.Grn_ID = G.id where I.Id is null and G.Grn_no='" + GRNNo + "' and G.CompCode='" + CompCode + "')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Strdelete).ToString();
            }
            string GENERAL="";
            if (GRNTYpe == "2")
                GENERAL="I";
            foreach (GridJdata row in GridJdata.ToList())
            {

                CurrGRN = row.GRNNO;
                CurrCompcode = row.CompCode;
                SqlParameter[] paramsToStore = new SqlParameter[42];

                paramsToStore[0] = new SqlParameter("@AccId", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Accessory;

                paramsToStore[1] = new SqlParameter("@TypeId", SqlDbType.VarChar);
                paramsToStore[1].Value = row.TypeId;

                paramsToStore[2] = new SqlParameter("@SizeId", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Size;

                paramsToStore[3] = new SqlParameter("@ColourId", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Colour;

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


                paramsToStore[39] = new SqlParameter("@FileIndex", SqlDbType.VarChar);
                paramsToStore[39].Value = row.Fileindex;

                paramsToStore[40] = new SqlParameter("@grn_Status", SqlDbType.VarChar);
                paramsToStore[40].Value = row.grn_Status;

                paramsToStore[41] = new SqlParameter("@GENERAL", SqlDbType.VarChar);
                paramsToStore[41].Value = GENERAL;

                RecFlag = " Update IssueA Set Rec_flag='Y' where Challanno='" + row.ChallanNo + "' and CompCode='" + VendorCompCode + "'";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SP_CreateGRN_Acc", paramsToStore).ToString();

            }
            strGRnUpdate = "OL_SPUPDateGRNMaterialGroup_Acc '" + CurrGRN + "','" + CurrCompcode + "'";

            if (EditAdd == "1")
            {
                strGRnUpdate += RecFlag;
            }
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strGRnUpdate).ToString();
        }
        catch
        {
        }
        return ret.ToString();

    }
    public class GridJdata
    {

        public string Accessory { get; set; }
        public string TypeId { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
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
        public string Fileindex { get; set; }
        public string FromKeyNumber { get; set; }
        public string FromStyle { get; set; }
        public string FromBuyer { get; set; }
        public string MainIssuedId { get; set; }
        public string grn_Status { get; set; }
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
    #region Bind EditReceive
    [WebMethod]
    public static List<Dictionary<string, object>> EditReceive(string Compcode, string Fdate, string Tdate, string GRn_NO, string GRNTYpe)
    {
        string str = "";
        DataTable dt = null;
        if (GRn_NO == "0")
        {
            str = "OL_SPBindGRNReceived_AccEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',1,'','" + (GRNTYpe == "2" ? "IE" : "") + "'";
        }
        else
        {
            str = "OL_SPBindGRNReceived_AccEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',3,'" + GRn_NO + "','" + (GRNTYpe == "2" ? "IE" : "") + "'";
        }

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
    public static CGRNNO[] BindGRNNO(string Compcode, string Fdate, string Tdate, string GRNTYpe)
    {

        List<CGRNNO> details = new List<CGRNNO>();
        DataTable dt = new DataTable();
        string str = "";
        if (GRNTYpe == "0")
        {
            str = "OL_SPBindGRNReceived_AccEdit '" + Compcode + "','" + Fdate + "','" + Tdate + "',2,'','" + (GRNTYpe == "2" ? "IE" : "") + "'";
        }
        else
        {
            str = "EditGeneralGRN_No_Ac'','" + Compcode + "','" + Fdate + "','" + Tdate + "',1,'" + (GRNTYpe == "2" ? "IE" : "") + "'";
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
    public static CReBind[] REBindAllField(string Challanno, string ChallanCompcode, string AccID, string TypeId, string SizeId, string ColorId, string GRNTYpe)
    {

        List<CReBind> details = new List<CReBind>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindGRNReceived_EditiNew_Acc '" + Challanno + "','" + ChallanCompcode + "'," + AccID + "," + TypeId + "," + SizeId + "," + ColorId + " ,'" + (GRNTYpe == "2" ? "0" : "") + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            CReBind Obj = new CReBind();
            if (dt.Rows[i]["Grn_no"].ToString() != "")
                Obj.LblGRNNo = dt.Rows[i]["Grn_no"].ToString();

            if (dt.Rows[i]["Grn_dt"].ToString() != "")
                Obj.TxtGRNDate = dt.Rows[i]["Grn_dt"].ToString();
            if (dt.Rows[i]["Challanno"].ToString() != "")
                Obj.TxtChallanNo = dt.Rows[i]["Challanno"].ToString();
            if (dt.Rows[i]["ChallanDate"].ToString() != "")
                Obj.TxtChallanDate = dt.Rows[i]["ChallanDate"].ToString();
            if (dt.Rows[i]["GateEntryNo"].ToString() != "")
                Obj.txtGateNo = dt.Rows[i]["GateEntryNo"].ToString();
            if (dt.Rows[i]["GateEntryDt"].ToString() != "")
                Obj.txtGateDate = dt.Rows[i]["GateEntryDt"].ToString();
            if (dt.Rows[i]["Vendor"].ToString() != "")
                Obj.DDLVendorCompCode = dt.Rows[i]["Vendor"].ToString();
            if (dt.Rows[i]["VendorName"].ToString() != "")
                Obj.DDLVendorName = dt.Rows[i]["VendorName"].ToString();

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
        string str = "OL_SPBindGRN_EDIT_Acc '" + GRN_No + "','" + Compcode + "'";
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
    #region Bind GENERAL  RECEIVING BUYER
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenBuyer[] BindGENERALBuyer(string StyleID)
    {

        List<CGenBuyer> details = new List<CGenBuyer>();
        DataTable dt = new DataTable();

        string str = "Select Buyer BuyerId,P.Alias BuyerName from Style  S Inner  Join PTY_MT P on P.Id=S.Buyer where s.id=" + StyleID + " Group By S.Buyer,P.Alias order by P.Alias";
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
    public static CGenSTYLE[] BindGENERALSTYLE(string BuyerId)
    {

        List<CGenSTYLE> details = new List<CGenSTYLE>();
        DataTable dt = new DataTable();

        string str = "";
        //if (BuyerId == "")
        //{
        //    str = "Select distinct top 5000 Id StyleId,StylenO  from Style order by StylenO";
        //}
        //else
        //{
        //    str = "Select distinct Id StyleId,StylenO  from Style where StylenO like '" + BuyerId + "%'  order by StylenO";
        //}

        str = "Select distinct Id StyleId,StylenO  from Style where id=322  order by StylenO";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenSTYLE StyleDet = new CGenSTYLE();
            StyleDet.StyleID = dtrow["StyleId"].ToString();
            StyleDet.StyleNo = dtrow["StylenO"].ToString();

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
    public static CGenKeyNumber[] BindGENERALKey_Number(string StyleNo, string StyleId)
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
    #region Bind GENERAL RECEIVING Accessory
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenAccessory[] BindGENERALAccessory()
    {
        List<CGenAccessory> details = new List<CGenAccessory>();
        DataTable dt = new DataTable();
        string str = "Select ID,ACCESSORY  from ACCESSORY where isnull(BudGroup,'')='A' and isnull([GROUP],'') in ('Y','B') ORder BY ACCESSORY";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenAccessory AccessoryDet = new CGenAccessory();
            AccessoryDet.Id = dtrow["ID"].ToString();
            AccessoryDet.Accessory = dtrow["ACCESSORY"].ToString();

            details.Add(AccessoryDet);
        }
        return details.ToArray();
    }
    public class CGenAccessory
    {
        public string Id { get; set; }
        public string Accessory { get; set; }


    }
    #endregion
    #region Bind GENERAL RECEIVING type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenType[] BindGENERALType(string Accessory)
    {

        List<CGenType> details = new List<CGenType>();
        DataTable dt = new DataTable();

        string str = "Select ID,TYPE from TYPE where ACCESSORY=" + Accessory + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenType TypeDet = new CGenType();
            TypeDet.Id = dtrow["ID"].ToString();
            TypeDet.TypeName = dtrow["TYPE"].ToString();

            details.Add(TypeDet);
        }

        return details.ToArray();
    }
    public class CGenType
    {
        public string Id { get; set; }
        public string TypeName { get; set; }


    }
    #endregion
    #region Bind GENERAL RECEIVING Size
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenSize[] BindGENERALSize(string Accessory)
    {

        List<CGenSize> details = new List<CGenSize>();
        DataTable dt = new DataTable();

        string str = "Select ID,SIZEs from SIZE1 where ACCESSORY=" + Accessory + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenSize SizeDet = new CGenSize();
            SizeDet.Id = dtrow["ID"].ToString();
            SizeDet.SizeName = dtrow["SIZEs"].ToString();

            details.Add(SizeDet);
        }

        return details.ToArray();
    }
    public class CGenSize
    {
        public string Id { get; set; }
        public string SizeName { get; set; }


    }
    #endregion
    #region Bind GENERAL RECEIVING Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenColour[] BindGENERALColour(string Accessory, string SearchStr)
    {

        List<CGenColour> details = new List<CGenColour>();
        DataTable dt = new DataTable();
        string str = "";
        if (SearchStr == "")
            str = "Select top 100 ID,NAME Colour from COLOUR ";
        else
            str = "Select  ID,NAME Colour from COLOUR  where NAME like '" + SearchStr + "%'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenColour ColourDet = new CGenColour();
            ColourDet.Id = dtrow["ID"].ToString();
            ColourDet.ColourName = dtrow["Colour"].ToString();

            details.Add(ColourDet);
        }

        return details.ToArray();
    }
    public class CGenColour
    {
        public string Id { get; set; }
        public string ColourName { get; set; }


    }
    #endregion
    #region Bind GENERAL RECEIVING Process
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenProcess[] BindGENERALProcess()
    {

        List<CGenProcess> details = new List<CGenProcess>();
        DataTable dt = new DataTable();
        string str = "";
        str = "Select Id,Process_Type from Process where id in(2,3) order by Process_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CGenProcess ProcessDet = new CGenProcess();
            ProcessDet.Id = dtrow["ID"].ToString();
            ProcessDet.Process = dtrow["Process_Type"].ToString();
            details.Add(ProcessDet);
        }
        return details.ToArray();
    }
    public class CGenProcess
    {
        public string Id { get; set; }
        public string Process { get; set; }



    }
    #endregion
    #region Bind GENERAL RECEIVING UOM
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGenUOM[] BindGENERALUOM(string AccId)
    {

        List<CGenUOM> details = new List<CGenUOM>();
        DataTable dt = new DataTable();
        string str = "";
        //str = "select A.UOM Units,U.id ID from ACCESSORY A left join UNIT U on U.UNITS=A.UOM where A.ID=" + AccId + "";
        str = "Select A.Item Units,U.id ID from dbo.Split((Select top 1 VALIDUOM  from ACCESSORY  where ID=" + AccId + "),',') A left join UNIT U on U.UNITS=A.Item ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CGenUOM UOMDet = new CGenUOM();
            UOMDet.Id = dtrow["ID"].ToString();
            UOMDet.Units = dtrow["Units"].ToString();

            details.Add(UOMDet);
        }

        return details.ToArray();
    }
    public class CGenUOM
    {
        public string Id { get; set; }
        public string Units { get; set; }



    }
    #endregion
    #region Save GENERAL GridData
    [WebMethod]
    public static string SaveGENERALGRN(GeneralGridJdata[] GridJdata, string EditAdd, string GRNNo, string CompCode, string VendorCompCode)
    {
        string ret = "0";
        string CurrGRN = "";
        string CurrCompcode = "";
     //   string RecFlag = "";
        DataTable dt = new DataTable();

        try
        {


            string MainId = GridJdata[0].MainIssuedId;

            string Strdelete = "delete from grn_acc where id in (select G.id  from grn_acc G left join IssueA I on I.Grn_ID = G.id where I.Id is null and G.Grn_no='" + GRNNo + "' and G.CompCode='" + CompCode + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Strdelete).ToString();


            foreach (GeneralGridJdata row in GridJdata.ToList())
            {
                if (row.MainIssue != "" && row.MainIssue != "0" && row.MainIssue != null)
                {
                    string str = " Update Grn_Acc set FileIndex='" + row.Fileindex + "'  where id in(Select Grn_id from IssueA where Id='" + row.MainIssue + "')";
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                    continue;

                }
                else
                {
                    CurrGRN = row.GRNNO;
                    CurrCompcode = row.CompCode;
                    SqlParameter[] paramsToStore = new SqlParameter[40];

                    paramsToStore[0] = new SqlParameter("@AccId", SqlDbType.VarChar);
                    paramsToStore[0].Value = row.Accessory;

                    paramsToStore[1] = new SqlParameter("@TypeId", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.TypeId;

                    paramsToStore[2] = new SqlParameter("@SizeId", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.Size;

                    paramsToStore[3] = new SqlParameter("@ColourId", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.Colour;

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
                    paramsToStore[10].Value = 1;//row.Type;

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

                    paramsToStore[39] = new SqlParameter("@Fileindex", SqlDbType.VarChar);
                    paramsToStore[39].Value = row.Fileindex;

                    //  RecFlag = " Update IssueA Set Rec_flag='Y' where Challanno='" + row.ChallanNo + "' and CompCode='" + VendorCompCode + "'";

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SP_CreateGENERALGRN_Acc", paramsToStore).ToString();

                }


                string strGRnUpdate = "OL_SPUPDateGRNMaterialGroup_Acc '" + CurrGRN + "','" + CurrCompcode + "'";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strGRnUpdate).ToString();
            }
        }
        catch
        {
        }
        return ret.ToString();

    }
    public class GeneralGridJdata
    {

        public string Accessory { get; set; }
        public string TypeId { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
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
        public string Fileindex { get; set; }
        public string MainIssue { get; set; }
    }
    #endregion
    //// Sushant
    #region Bind Grid at edit case
    [WebMethod]
    public static List<Dictionary<string, object>> BindEDitGeneralGrid(string GRN_No, string Compcode)
    {
        DataTable dt = null;
        string str = "OL_SPBindGRNReceiveGeneralAccEdit '" + Compcode + "','" + GRN_No + "'";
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