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

public partial class PermissionNew_UserGroup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Code)
    {

        DataTable dt = null;
        string str = "sp_SelectUserGroup";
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
    #region Save Sub Rights
    [WebMethod]
    public static string InsertGroup(string GroupIDs, string GroupNames)
    {
        int ret = 0;
        string str = "sp_InsertGroup '" + GroupIDs + "','" + GroupNames.Trim().ToUpper() + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ret.ToString();
    }

    #endregion
}