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

public partial class ExportOrder_Report_OrderSummarySheet_OrderWise_Rec_Issue : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = "";
        string UserId = "0", Mattype = "F";

        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();
        if (Request.QueryString["Mattype"] != null)
        {
            Mattype = Request.QueryString["Mattype"].ToString();
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + UserId + "','" + Mattype + "');", true);

    }
    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindAllPONO(string CompCode, string Mattype)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string str = "";
                //And Process<>'Grey'
                str = "select  distinct PO_No from PO_Fab where Compcode='" + CompCode + "' and Po_date>='01-Apr-2019' ";
                str += "  Order BY 1";

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    foreach (DataRow dtrow in dt.Rows)
                    {
                        CCommon Common = new CCommon();
                        Common.DataId = dtrow["PO_No"].ToString();
                        Common.DataValue = dtrow["PO_No"].ToString();
                        details.Add(Common);
                    }
                }
            }
        }
        catch
        {

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetSupplierName(string CompCode, string Mattype, string OrderNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string str = "";

                if (Mattype == "F")
                {
                    str = "Select top 1 P.NAME from PO_Fab PO ";
                    str += " Left Join PTY_MT	P on PO.Vendor=P.id";
                    str += " Where PO.po_no='" + OrderNo + "'";
                }
                else
                {
                    str = "Select top 1 P.NAME from PO_Acc PO ";
                    str += " Left Join PTY_MT	P on PO.Vendor=P.id";
                    str += " Where PO.po_no='" + OrderNo + "'";
                }

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    foreach (DataRow dtrow in dt.Rows)
                    {
                        CCommon Common = new CCommon();
                        Common.DataId = dtrow["NAME"].ToString();
                        Common.DataValue = dtrow["NAME"].ToString();
                        details.Add(Common);
                    }
                }
            }
        }
        catch
        {

        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
}