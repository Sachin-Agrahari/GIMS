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

public partial class Production_New_Entry_Order_ShipmentOrdersada_Shipment_Confirm : System.Web.UI.Page
{
    #region Load event
    protected void Page_Load(object sender, EventArgs e)
    {


        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string UserId = "0";


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();

        // Username = "NEERAJVERMA";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Company + "','" + Factory + "','" + Username +
            "','" + Compname + "','" + CompCode + "','" + UserId + "');", true);

    }
    #endregion
    #region Bind  all fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindFIelds(string Username, string CompCode)
    {
        List<CCommon> details = new List<CCommon>();

        string Str = "";
        DataTable dt = new DataTable();
        CCommon CCommonFields = new CCommon();

        Str = "OL_SPBindShipCOnfirmData  '" + Username + "','" + CompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            CCommonFields.LOGIN = dt.Rows[0]["LOGIN"].ToString();
            CCommonFields.PREMISES = dt.Rows[0]["PREMISES"].ToString();
            CCommonFields.Challan_Date = dt.Rows[0]["Challan_Date"].ToString();
            CCommonFields.Status = dt.Rows[0]["Status"].ToString();
            CCommonFields.ID = dt.Rows[0]["ID"].ToString();
        }
        else
        {
            CCommonFields.LOGIN = "";
            CCommonFields.PREMISES = "";
            CCommonFields.Challan_Date = "";
            CCommonFields.Status = "";
            CCommonFields.ID = "";
        }
        details.Add(CCommonFields);

        return details.ToArray();
    }
    #endregion
    #region Confirm Shipment
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ConfirmShipment(string Username, string CompCode, string ChallanDate, string Status, string ShipId)
    {
        List<CCommon> details = new List<CCommon>();

        string Str1 = "";
        DataTable dt = new DataTable();
        string MachineName = "", IpAddress = "";

        try
        {
            IpAddress = HttpContext.Current.Request.UserHostAddress;
            MachineName = Environment.MachineName;
        }
        catch
        {

        }

        MachineName += "-" + IpAddress;

        Str1 = "Update Shipment_Confirm Set ";
        Str1 += " Status  = 'CONFIRM', ";
        Str1 += " DTTm = GetDate(), ";
        Str1 += " CompName = '" + MachineName + "', ";
        Str1 += " CUserName = '" + Username + "' ";
        Str1 += " Where ID = " + ShipId + "";


        Str1 += "  Update ShipTab Set ";
        Str1 += " Ship_Confirm = 'Y' ";
        Str1 += " Where Challan_Dt <= '" + ChallanDate + "' ";
        Str1 += " And Isnull(Ship_Confirm,'') <> 'Y' ";
        Str1 += " And CompCode =  '" + CompCode + "' ";

        Str1 += " Update Production Set Ship_Confirm = 'Y' ";
        Str1 += " Where Ch_Ord_Dt <= '" + ChallanDate + "' ";
        Str1 += " And PoProcesstype = 31 ";
        Str1 += " And Isnull(Ship_Confirm,'') <> 'Y' ";
        Str1 += " And CompCode =   '" + CompCode + "' ";

        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str1).ToString();


        return "1";
    }
    #endregion
    #region Class Definition
    public class CCommon
    {
        public string LOGIN { get; set; }
        public string PREMISES { get; set; }
        public string Challan_Date { get; set; }
        public string Status { get; set; }
        public string ID { get; set; }
    }
    #endregion

}