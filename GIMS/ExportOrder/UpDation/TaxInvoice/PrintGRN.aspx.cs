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

public partial class ExportOrder_Update_TaxInvoice_PrintGRN : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var compcode = Session["CookieConnection"].ToString();
        var LoginName = Session["LoginName"].ToString();

        var MatType = "F"; 
        var ReportType = "0";

        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString();
        }

        if (Request.QueryString["ReportType"] != null)
        {
            ReportType = Request.QueryString["ReportType"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + compcode + "','" + LoginName + "','" + MatType + "','" + ReportType + "');", true);
    }


    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindTaxInvoice(string FromDate,string ToDate, string Premises, string MattYpe, string ReportType)
    {
        DataTable dt = null;
        string str = "OL_BindGRN_Report '','" + Premises + "','" + MattYpe + "','" + FromDate + "','" + ToDate + "','" + ReportType + "'";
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
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();
        string str = "";

        if (BindType == "1")
            str = "select  Compcode DataId,PREMISES  DataValue  from PREMISES where SHOWINLOGIN ='1' and Work_fab='Y'   order by PREMISES desc";



        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
}