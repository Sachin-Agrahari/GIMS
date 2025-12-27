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

public partial class TandAapproval_FabricAcceptableWidth : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind Pending Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindPendingGrid(string Compcode, string LoginName, string FilterType)
    {
        GGWebService WService = new GGWebService();

        DataTable dtPermission = new DataTable();
        dtPermission = WService.GetPermissions("FABRICRATEUPDATION", LoginName);
        DataView Dv = dtPermission.DefaultView;
        Dv.RowFilter = " PermissionName = 'ALL' ";

        DataTable dt = new DataTable();
        string str = "";
        if (Dv.Count == 0)
        {
            str = "Sp_SelectReqWidth '" + Compcode + "','" + FilterType + "'";
        }
        else
        {
            str = "Sp_SelectReqWidth '','" + FilterType + "'";
        }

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
    public static string SaveRecord(CMainGrid[] GridMaindata, string LoginName, string UID)
    {

        string w = "N";
        var Mainret = 0;
        string str = "";

        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {

            if (Mainrow.Width == Mainrow.acceptablewidth)
                w = "Y";


            str = "Update req_fab Set CPL_Per=" + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + ", ACP_MAil_flag = null,ACP_MAil_flag_Date = null,";
            str += " Acp_Width = '" + Mainrow.acceptablewidth + "' , Acp_Width_Comments = '" + Mainrow.Comments + "',";
            str += " Acp_Grey_Width = '" + Mainrow.Greywidth + "',Fin_Width = '" + Mainrow.Fin_Width + "' , Acp_Width_Confirm = '" + w + "', ";

            str += " [Extra%] = (isnull(" + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ), ";
            str += "  Extra_Qty = Ceiling( (Consumption + (Consumption * ((isnull(" + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) -  ((Consumption + (Consumption * ((isnull(" + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) ,";

            str += " Total_Qty = round(Total_Qty  +  ((Consumption + (Consumption * ((isnull(" + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) -(Consumption + (Consumption * ((isnull(CPL_Per,0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) ),0) ";
            str += " where ID in (" + Mainrow.ReqID + ") ";


            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            str = "insert into Log_req_fab_For_Width  (EntryDate,ReqID,Acp_Width,Grey_Width,Acp_Width_Comments,Acp_Width_Confirm,UserID,Fin_Width,CPL_Per)";
            str += " (Select GetDate(),ID,Acp_Width,Acp_Grey_Width,Acp_Width_Comments,Acp_Width_Confirm, " + UID + ",Fin_Width ," + float.Parse((Mainrow.CPL == "" ? "0" : Mainrow.CPL)) + " from req_fab  where ID in (" + Mainrow.ReqID + "))";

            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        return Mainret.ToString();
    }

    public class CMainGrid
    {

        public string ReqID { get; set; }
        public string Allow { get; set; }
        public string CPL { get; set; }
        public string Shrinkage { get; set; }
        public string acceptablewidth { get; set; }
        public string Fin_Width { get; set; }
        public string Greywidth { get; set; }
        public string ReqNo { get; set; }
        public string Comments { get; set; }
        public string Width { get; set; }
    }
    #endregion
}