using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Permission_PagePermissions : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Default Pages
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindPageName(int GroupID)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "sp_SelectGroupPermissions '" + GroupID + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["PageID"].ToString();
            Obj.DataValue = dtrow["Pagename"].ToString();
            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region  Class
    public class CCommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Active { get; set; }
        public string DefaultPageID { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(int PageID)
    {

        DataTable dt = null;



        string str = "sp_SelectPagePermissions '" + PageID + "'";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        dt = ds.Tables[0];
        //if (PageID != "0")
        //{
        //    dt = dt.Select("PageID=" + PageID).CopyToDataTable();
        //}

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
    #region Save Sub Rights
    [WebMethod]
    public static string InsertGroup(int PageID, string PermissionIDs, string PermissionNames)
    {

        int ret = 0;


        string str = "sp_InsertPagePermissions '" + PageID + "','" + PermissionIDs + "','" + PermissionNames.Trim().ToUpper() + "'";        
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ret.ToString();
    }

    #endregion
}