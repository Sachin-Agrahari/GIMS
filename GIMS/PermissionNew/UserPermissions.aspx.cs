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

public partial class PermissionNew_UserPermissions : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindMenuWiseLocation(string User, string PageName, string PermissionName)
    {
        List<CCommonClass> details = new List<CCommonClass>();
        string str = "";
        str = " Select case when isnull(P.PremisesID,0) > 0 then 1 else 0 end Active , PR.ID,PR.PREMISES from PREMISES PR ";
        str += "	Left join   dbo.[Fun_GetPermissionsPremises]('" + User + "','" + PageName + "','" + PermissionName + "') P on PR.id  = P.PremisesID  ";
        str += " where SHOWINLOGIN = 1  ";
        str += " Order by CompanyID,2 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["ID"].ToString();
            Obj.DataValue = dtrow["PREMISES"].ToString();
            Obj.Active = dtrow["Active"].ToString();

            details.Add(Obj);
        }
        return details.ToArray();
    }

    #region Bind Default Pages
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindGroupName(int GroupID, string UserName)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "sp_SelectGroupForUserPermission '" + GroupID + "','" + UserName + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["GroupID"].ToString();
            Obj.DataValue = dtrow["GroupName"].ToString();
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
        public string PermissionID { get; set; }
        public string PremisesIds { get; set; }
        public string Status { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(int GroupID, string UserName)
    {

        DataTable dt = null;
        string str = "sp_SelectGroupForUserPermission '" + GroupID + "','" + UserName + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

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
    public static string InsertGroup(string UserName, int GroupName, CCommonClass[] GridJdata)
    {

        int ret = 0;

        foreach (CCommonClass row in GridJdata.ToList())
        {
            string str = " Delete  Ol_UserPermissions where UserName='" + UserName + "' and GroupID = '" + GroupName + "'  and PermissionID = '" + row.PermissionID  + "' ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            str = " insert into Ol_UserPermissions(UserName,GroupID,PermissionID,[Status],PremisesIds)    ";
            str += " values('" + UserName + "','" + GroupName + "','" + row.PermissionID + "','" + row.Status + "','" + row.PremisesIds + "')";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        //    insert into Ol_UserPermissions(UserName,GroupID,PermissionID,[Status],PremisesIds)    
        //string str = "sp_InsertUserPermissions '" + UserName + "','" + GroupName + "','" + PermissionIDs + "','" + Status + "','" + PremisesStr + "'";

        //ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ret.ToString();
    }

    #endregion
}