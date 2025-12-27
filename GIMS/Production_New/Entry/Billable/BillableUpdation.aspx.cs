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

public partial class Production_New_Entry_Billable_BillableUpdation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string CompCode = Session["CookieConnection"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "');", true);

    }

    #region Bind:Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindProdGrid(string Status, string Compcode, string FromDate, string ToDate)
    {
        DataTable dt = new DataTable();
        string str = "SP_BindBillableData '" + Compcode + "','" + Status + "','" + FromDate + "','" + ToDate + "'";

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
    #region Save Goods Receiving  GridData
    [WebMethod]
    public static int SaveRecord(CMainGrid[] GridMaindata)
    {
        string str = "";
        int ret = 0;
        foreach (CMainGrid Row in GridMaindata.ToList())
        {
            str = " Update Production set Billable='" + Row.Status + "' where Ch_Ord_No='" + Row.Ch_ord_No + "' and CompCode='" + Row.CompCode + "' ";
            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        }

        return ret;
    }
    public class CMainGrid
    {
        public string Ch_ord_No { get; set; }
        public string CompCode { get; set; }
        public string Status { get; set; }
    }
    #endregion

}