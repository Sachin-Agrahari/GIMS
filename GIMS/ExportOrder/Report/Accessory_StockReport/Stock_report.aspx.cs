using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Yarn_Ledger_Summary : System.Web.UI.Page
{

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string Company = "";
        string GrpPermission = "0";
        string AllPremises = "0";
        var ApiPort = "http://localhost:50229/api/";

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();


        string Strfin = "";

        Strfin += "Declare @Fdate varchar(15),@FromDate varchar(15)=convert(varchar(15),Getdate(),106)";
        Strfin += " Select @Fdate = Convert(Varchar,Fabdate,106) From Company Where [Select] = 1 And Fabdate <= @FromDate ";
        Strfin += " if  @Fdate is null";
        Strfin += " Select @Fdate = Case When Month(@FromDate) = 3 Then '01-Apr-' + Convert(Varchar, Year(@FromDate) - 1) Else '01-Apr-' + Convert(Varchar,Year(@FromDate)) End";
        Strfin += "  Select CONVERT(CHAR(11),convert(datetime,@Fdate),120)";
        string Fdate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Strfin).ToString();


        DataTable dt = new DataTable();
        dt = WService.GetPermissions("AccessoryStock", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'GROUPING' ";
        if (Dv.Count != 0)
            GrpPermission = "1";

        Dv.RowFilter = "PermissionName = 'AllPremises' ";
        if (Dv.Count != 0)
            AllPremises = "1";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompCode + "','" + Company + "','" + Factory + "','" + Username
            + "','" + Compname + "'," + GrpPermission + ",'" + ApiPort + "','" + Fdate + "','" + AllPremises + "');", true);

    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string CompCode { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,'' PREMISES,'' PREMISES1,'' CompCode union All select id,PREMISES PREMISES,RTRIM(LTRIM(PREMISES)) PREMISES1,CompCode from Premises where  Active=1  Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["CompCode"].ToString(); //dtrow["PREMISES1"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();
                Common.CompCode = dtrow["CompCode"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor(int Accessory)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            if (Accessory == 0)
                str = "Select id,Name from PTY_MT where Id in (Select vendor from grn_acc ) Order by Name ";
            else
                str = "Select id,Name from PTY_MT where Id in (Select vendor from grn_acc where Accessory ="+ Accessory + " ) Order by Name ";
            //str = " Select 0 id,'' PREMISES,'' PREMISES1,'' CompCode union All select id,PREMISES PREMISES,RTRIM(LTRIM(PREMISES)) PREMISES1,CompCode from Premises where  Active=1  Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString(); //dtrow["PREMISES1"].ToString();
                Common.DataValue = dtrow["Name"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select B.id BuyerID,B.Alias BuyerName from PTY_MT B Left join EXPORT_ORDER Eo on B.ID = Eo.BUYER_NAME  where EO.ORDER_DATE >= '2020-01-01' and Eo.Job_Buyer ='B' Group by B.id,B.Alias Order by B.Alias  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["BuyerID"].ToString(); //dtrow["PREMISES1"].ToString();
                Common.DataValue = dtrow["BuyerName"].ToString();
                details.Add(Common);
            }
        }
        return details.ToArray();
    }

    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";
        if (HttpContext.Current.Session.Count <= 0)
        {
            retVal = "0";
        }

        return retVal;

    }
    #endregion
}