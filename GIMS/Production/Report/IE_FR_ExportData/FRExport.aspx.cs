using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_IE_FR_ExportData_FRExport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static DataClass[] BindKeyNo(string SelStyle)
    {
        string str = "";
        List<DataClass> details = new List<DataClass>();
        str = "SELECT ID, PTY_MT.Alias Buyer FROM pty_mt where [type]='Buyer' Order by 2";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            DataClass user = new DataClass();
            user.DataID = dtrow["Id"].ToString();
            user.DataName = dtrow["Buyer"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class DataClass
    {
        public string DataID { get; set; }
        public string DataName { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static DataClass[] GetManpowerTransfer_Time()
    {
        List<DataClass> details = new List<DataClass>();
        string ret = "";
        string str = "Select * from tbl_IE_ManpowerTransfer_Time";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            DataClass user = new DataClass();
            user.DataID = dtrow["Type"].ToString();
            user.DataName = dtrow["DTTM"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static DataClass[] GetConfirm_Time(string CompCode, string FromDate, string ToDate)
    {
        List<DataClass> details = new List<DataClass>();
        string ret = "";
        string str = "Select * From Linker..IE_CST Where CompCd = '" + CompCode  + "' And dept = 'Sewing' And Dt >= '" + FromDate + "' And Dt <= '" + ToDate + "' And IE_Confirm = 1 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            DataClass user = new DataClass();
            user.DataID = dtrow["IE_Confirm"].ToString();
            user.DataName = dtrow["IE_Confirm_User"].ToString() + ' ' + dtrow["IE_Confirm_DTTM"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    [WebMethod] 
    public static string SetConfirm_Time(string CompCode, string FromDate, string ToDate)
    {
        General objGen = new General();
        string ret = "";
        string str = "Update Linker..IE_CST Set IE_Confirm = 1, IE_Confirm_User = '"+ objGen.GetUser() + "', IE_Confirm_DTTM = getDate() Where CompCd = '" + CompCode + "' And dept = 'Sewing' And Dt >= '" + FromDate + "' And Dt <= '" + ToDate + "'  ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);       
        return "Confirmed";
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(int ReportType, string style, string FromDate, string ToDate)
    {
        string str = "sp_Get_FR_Data '" + style + "', " + ReportType + "";

        if (ReportType == 11)
            str = " SP_Richa_FR_manp_swg_daily '" + FromDate + "', '" + ToDate + "' ";

        if (ReportType == 12)
            str = " Sp_TransferFRData_TO_GIMS '" + FromDate + "', '" + ToDate + "' ";

        if (ReportType == 13)
            str = "  Select Buyer,FR_StyleNO MainStyle,FR_KeyNumber MainKeyNumber, Styleno,Key_number from VW_FR_SubStyle where Styleno <> FR_StyleNO and ShippedStatus_EOD  in (0,1) and MaxExFactoryDate >= '2021-01-01' Order by 1,2 ";

        if (ReportType == 14)
            str = "  ol_SP_FRCMData 2,'" + FromDate + "', '" + ToDate + "' ";
        if (ReportType == 15)
            str = "  ol_SP_FRCMData 1,'" + FromDate + "', '" + ToDate + "' ";


        DataTable dt = new DataTable();
        DataSet dS = new DataSet();
        StringBuilder sb = new StringBuilder();

        // dS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);

        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(dS);

        if (dS.Tables.Count > 0)
            dt = dS.Tables[0];
        else
            sb.Append("Data Not Found");

        foreach (DataColumn dc in dt.Columns)
        {
            sb.Append("\"");
            sb.Append(dc.ColumnName);
            sb.Append("\",");
        }
        sb.Append("\n");

        foreach (DataRow dr in dt.Rows)
        {
            foreach (DataColumn dc in dt.Columns)
            {
                sb.Append("\"");
                sb.Append(dr[dc.ColumnName]);
                sb.Append("\",");
            }
            sb.Append("\n");
        }


        //sb.Append("<table>");

        //sb.Append("<tr>");
        //foreach (DataColumn dc in dt.Columns)
        //{
        //    sb.Append("<td>");
        //    sb.Append(dc.ColumnName);
        //    sb.Append("</td>");
        //}
        //sb.Append("</tr>");

        //foreach(DataRow dr in dt.Rows)
        //{
        //    sb.Append("<tr>");
        //    foreach (DataColumn dc in dt.Columns)
        //    {
        //        sb.Append("<td>");
        //        sb.Append(dr[dc.ColumnName]);
        //        sb.Append("</td>");
        //    }
        //    sb.Append("</tr>");
        //}
        //sb.Append("</table>");

        return sb.ToString();
    }


}