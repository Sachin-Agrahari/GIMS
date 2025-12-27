using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Avg_Updation_AvgUpdation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string KeyNo = string.Empty;
        string Accessory = string.Empty;
        string SizeID = string.Empty;
        string AccType = string.Empty;
        string Colour = string.Empty;
        string P_Unit = string.Empty;
        string Process = string.Empty;
        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
        }
        if (Request.QueryString["Accessory"] != null)
        {
            Accessory = Request.QueryString["Accessory"].ToString();
        }
        if (Request.QueryString["Accessory"] != null)
        {
            Accessory = Request.QueryString["Accessory"].ToString();
        }
        if (Request.QueryString["SizeID"] != null)
        {
            SizeID = Request.QueryString["SizeID"].ToString();
        }
        if (Request.QueryString["AccType"] != null)
        {
            AccType = Request.QueryString["AccType"].ToString();
        }
        if (Request.QueryString["Colour"] != null)
        {
            Colour = Request.QueryString["Colour"].ToString();
        }
        if (Request.QueryString["P_Unit"] != null)
        {
            P_Unit = Request.QueryString["P_Unit"].ToString();
        }
        if (Request.QueryString["Process"] != null)
        {
            Process = Request.QueryString["Process"].ToString();
        }
        //string KeyNo = "16-1346";
        //string Style_Fab_ID = "535423";


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadJsAvgUpdateion('" + KeyNo + "','" + Accessory + "','" + SizeID + "','" + AccType + "','" + Colour + "','" + P_Unit + "','" + Process + "');", true);

    }
    #region "SAVE::UPDATE
    [WebMethod]
    public static int SaveAvgUpdation(AvgClass[] AvgClass)
    {
        int ret = 0;
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        ip = addr[1].ToString();
        if (HttpContext.Current.Session["LoginName"].ToString() == "")
        {
            ret = 88;
            return ret;
        }

        try
        {
            foreach (AvgClass row in AvgClass.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[15];
                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Key_Number;
                paramsToStore[1] = new SqlParameter("@Accessory", SqlDbType.Int);
                paramsToStore[1].Value = int.Parse(row.ACCESSORY);
                paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                paramsToStore[2].Value = int.Parse(row.AccType);
                paramsToStore[3] = new SqlParameter("@Size", SqlDbType.Int);
                paramsToStore[3].Value = int.Parse(row.SizeID);
                paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.Int);
                paramsToStore[4].Value = int.Parse(row.Colour);
                paramsToStore[5] = new SqlParameter("@UOM", SqlDbType.Int);
                paramsToStore[5].Value = int.Parse(row.P_Unit);
                paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Process;
                paramsToStore[7] = new SqlParameter("@AVG", SqlDbType.Float);
                paramsToStore[7].Value = float.Parse(row.AVG);
                paramsToStore[8] = new SqlParameter("@Style_Fab_ID", SqlDbType.Int);
                paramsToStore[8].Value = int.Parse(row.Style_fab_Id);
                paramsToStore[9] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[9].Value = HttpContext.Current.Session["LoginName"].ToString();
                paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.VarChar);
                paramsToStore[10].Value = strHostName.ToUpper();
                paramsToStore[11] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[11].Value = ip;
                paramsToStore[12] = new SqlParameter("@Depart", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Depart;
                paramsToStore[13] = new SqlParameter("@ChallanNo ", SqlDbType.VarChar);
                paramsToStore[13].Value = row.ChallanNo;
                paramsToStore[14] = new SqlParameter("@StyleID ", SqlDbType.VarChar);
                paramsToStore[14].Value = row.STYLE;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPSaveFabricationAVG", paramsToStore);

                string Avg = "Sp_Cutting_Mean_Avg '" + row.ChallanNo + "','FOR_AVG'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Avg);
            }
        }
        catch
        {
            ret = 0;
        }

        return ret;

    }
    public class AvgClass
    {
        public string Key_Number { get; set; }
        public string Style_fab_Id { get; set; }
        public string ACCESSORY { get; set; }
        public string AccType { get; set; }
        public string SizeID { get; set; }
        public string Colour { get; set; }
        public string P_Unit { get; set; }
        public string Process { get; set; }
        public string AVG { get; set; }
        public string LoginName { get; set; }
        public string ComputerName { get; set; }
        public string IPAddress { get; set; }
        public string Depart { get; set; }
        public string ChallanNo { get; set; }
        public string STYLE { get; set; }
    }
    #endregion
    #region "Avg Updation"
    [WebMethod]
    public static List<Dictionary<string, object>> AvgUpdation(string KeyNo, string Accessory, string SizeID, string AccType, string Colour, string P_Unit, string Process)
    {
        DataTable dt = null;
        string strget = "";
        strget = "Sp_GetChallanAvg '" + KeyNo + "',5," + Accessory + "," + SizeID + "," + AccType + "," + Colour + "," + P_Unit + ",'" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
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