using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_FabricStockLedger_GreyStockLedgerTransfer : System.Web.UI.Page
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
        dt = WService.GetPermissions("YARN", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'GROUPING' ";
        if (Dv.Count != 0)
            GrpPermission = "1";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompCode + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "'," + GrpPermission + ",'" + ApiPort + "','" + Fdate + "');", true);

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