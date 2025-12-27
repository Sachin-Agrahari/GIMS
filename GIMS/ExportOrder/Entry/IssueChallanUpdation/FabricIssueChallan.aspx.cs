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

public partial class ExportOrder_Entry_IssueChallanUpdate_FabricissueChallan : System.Web.UI.Page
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

        GRNType = "1";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + GRNType + "');", true);

    }
    #endregion
    #region Generate GRN NO
    [WebMethod]
    public static string GenerateGRNNo(string CompCode, string Process, string MatType)
    {

        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.ol_GenrateGRN_No('" + Process + "','" + CompCode + "','" + MatType + "','')";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Status, string Compcode)
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindIssueVendor " + Status + ",'" + Compcode + "'";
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
    public static CRefNo[] BindReferenceNo(string Vendor, string Compcode)
    {

        List<CRefNo> details = new List<CRefNo>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindChallanNO " + Vendor + ",'" + Compcode + "'";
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
    public static List<Dictionary<string, object>> GetIssueChallanData(string Challanno, string ChallanCompcode, string MatType)
    {
        DataTable dt = null;
        string str = "OL_SPBindIssueChallanDetail '" + Challanno + "','" + ChallanCompcode + ",','" + MatType + "'";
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

        string str = "Select Id,BinName from BinMaster where RackID=" + RackId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CBinDet RackDet = new CBinDet();
            RackDet.Id = dtrow["ID"].ToString();
            RackDet.BinNo = dtrow["BinName"].ToString();


            details.Add(RackDet);
        }

        return details.ToArray();
    }
    public class CBinDet
    {
        public string Id { get; set; }
        public string BinNo { get; set; }

    }
    #endregion
    #region Save Vendor
    [WebMethod]
    public static string Updatevendor(string ChallanNo, string Compcode, string MatType, string Vendor,string UserName,string IPAddress)
    {
        int ret = 0;      
        try
        {

            string str = "Ol_SPUpdateIssuechallan '" + ChallanNo + "','" + Compcode + "','" + Vendor + "','" + UserName + "','" + IPAddress + "','" + MatType + "'";
         
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        }
        catch
        {
        }
        return ret.ToString();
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
    #region Bind Issue Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CIssueChallan[] BindIssueChallan(string Compcode, string ChallanNo, string Mattype)
    {

        List<CIssueChallan> details = new List<CIssueChallan>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindIssueChallan '" + Compcode + "','" + ChallanNo + "','" + Mattype + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CIssueChallan IssueChallanDet = new CIssueChallan();
            IssueChallanDet.ChallanNo = dtrow["Challanno"].ToString();



            details.Add(IssueChallanDet);
        }

        return details.ToArray();
    }
    public class CIssueChallan
    {
        public string ChallanNo { get; set; }


    }
    #endregion
}