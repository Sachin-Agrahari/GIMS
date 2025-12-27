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

public partial class ExportOrder_UpDation_FabricCPLUpdation_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Pending Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindPendingGrid(String Compcode)
    {

        DataTable dt = new DataTable();

        string str = " SP_OLBindFabricCPLUpdataion";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView DtV = dt.DefaultView;
        DtV.RowFilter = "isnull(PendingFlag,0) = '1' Or isnull(PendingFlag_SHR,0)='1'";
        DataTable dPending = DtV.ToTable();

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow dr in dPending.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dPending.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }



    #endregion
    #region Bind All Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindAllGrid(String Compcode)
    {

        DataTable dt = new DataTable();

        string str = " SP_OLBindFabricCPLUpdataion";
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
    #region Save Data
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string LoginName)
    {

        var Mainret = 0;
        string str = "";

        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            str = "SP_OLInsert_FabricCPLUpdataion " + Mainrow.HID + ",'" + Mainrow.FABRICid + "','" + (Mainrow.CPL_Per.Trim() == "" ? "0" : Mainrow.CPL_Per) + "'";
            str += " ,'" + (Mainrow.Shrinkage.Trim() == "" ? "0" : Mainrow.Shrinkage) + "','" + LoginName + "'";
            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        return Mainret.ToString();
    }

    public class CMainGrid
    {

        public string HID { get; set; }
        public string FABRICid { get; set; }
        public string CPL_Per { get; set; }
        public string Shrinkage { get; set; }


    }
    #endregion

}