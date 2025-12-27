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

public partial class ExportOrder_Entry_Approval_TaskApproval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var TaskID = "0";
        if (Request.QueryString["TaskID"] != null)
            TaskID = Request.QueryString["TaskID"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod(" + TaskID + ");", true);
    }

    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string TaskID)
    {
        DataTable dt = new DataTable();
        string strQry = "";
        var UID = HttpContext.Current.Session["UID"];
        strQry = "sp_List_Of_Task " + TaskID + "," + UID;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry).Tables[0];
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
    public static string SaveRecord(GridJdata[] GridJdata, string TaskID
        )
    {
        var UID = HttpContext.Current.Session["UID"].ToString();
        try
        {
            foreach (GridJdata row in GridJdata.ToList())
            {
                string Qry = "";
                if (TaskID == "711")
                {
                    Qry = "sp_Approve_Task " + TaskID + "," + row.TaskRowID + "," + UID;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                }
            }
        }
        catch
        {
        }
        return "";
    }

    public class GridJdata
    {
        public string Key_number { get; set; }
        public string FromStyleID { get; set; }
        public string ToStyleID { get; set; }
        public string TaskRowID { get; set; }
    }
}