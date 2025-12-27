using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Purchase_Update_FabricFlow_And_DeliveryUpdation_PO_RateUpdation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string Buyer = "";
        string Style = "";
        string Process = "";
        string Key_No = "";
        string MatType = "A";

        if (Session["UID"] == null)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired..');", true);
        else
        {
            string UID = Session["UID"].ToString();

            if (Request.QueryString["Buyer"] != null)
                Buyer = Request.QueryString["Buyer"].ToString().Replace("/", "&");
            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();
            if (Request.QueryString["Process"] != null)
                Process = Request.QueryString["Process"].ToString();
            if (Request.QueryString["KeyNo"] != null)
                Key_No = Request.QueryString["KeyNo"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();

            string DP_Date = DateTime.Now.AddMonths(6).ToString();
            string Compcode = Session["CookieConnection"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + DP_Date + "','" + Compcode + "','" + UID + "','" + Buyer + "','" + Style + "','" + Process + "','" + Key_No + "','" + MatType + "');", true);
        }
    }
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string DP_Date, string Compcode, string UID, string Buyer, string Style, string Process, string Key_No, string MatType)
    {
        DataTable dt = null;
        string str = "";

        //str = " sp_SelectFabFlow_DelUpdation4 '" + DP_Date + "','" + Compcode + "','" + UID + "','" + Buyer + "','','','','','" + Style + "'";
        //str += " , '" + Process + "', '" + Key_No + "'";

        str = " OL_SPBindPODetail '" + Key_No + "','" + MatType + "'";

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
