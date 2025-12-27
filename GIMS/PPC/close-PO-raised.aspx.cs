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
using EntityClass;
using DataAccess;

public partial class PPC_close_PO_raised : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(String Compcode, int ID)
    {

        DataTable dt = new DataTable();

        string str = " USP_REQUISITION_Close_FAB_NEW '" + Compcode + "'";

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
    public static string SaveRecord(CMainGrid[] GridMaindata)
    {

        var Mainret = 0;
        string str = "";

        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            str = "USP_Update_CLOSE_FABRIC_REQUISITION_New ";
            str += " '" + Mainrow.Req_No + "','" + Mainrow.buyerId + "','" + Mainrow.fabricid + "','" + Mainrow.printid + "',";
            str += "'" + Mainrow.colorId + "','" + Mainrow.qualityid + "','" + Mainrow.styleId + "','" + Mainrow.BOM_CLOSE + "'";
            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        return Mainret.ToString();
    }

    public class CMainGrid
    {

        public string Req_No { get; set; }
        public string buyerId { get; set; }
        public string fabricid { get; set; }
        public string printid { get; set; }
        public string colorId { get; set; }
        public string qualityid { get; set; }
        public string styleId { get; set; }
        public string BOM_CLOSE { get; set; }

    }
    #endregion

}