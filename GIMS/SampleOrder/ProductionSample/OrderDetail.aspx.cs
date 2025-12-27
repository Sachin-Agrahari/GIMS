using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SampleOrder_ProductionSample_OrderDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string IPAddress = string.Empty;
        int BoughtOwn = 2;
        string WindowUsername = string.Empty;
        string Company = string.Empty;

        Compcode = Session["CookieConnection"].ToString();

        if (Request.QueryString["BoughtOwn"] != null)
            BoughtOwn = int.Parse(Request.QueryString["BoughtOwn"].ToString());

        LoginName = Session["LoginName"].ToString();
       // IPAddress = System.Windows.Forms.SystemInformation.ComputerName + "-" + Request.UserHostAddress;
        WindowUsername = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);
        Company = Session["CompanyID"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginName + "','" + IPAddress +
            "'," + BoughtOwn + ",'" + WindowUsername + "','" + Company + "');", true);
    }

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindOrderDetail(string Universalsearch, string FromDate, string ToDate, string Selbuyer, string SelBrand, string SelStyle, string SelMerchant, string Status, string SketchStatus)
    {
        DataTable dt = null;
        string str = "OL_SPBindOrderDetail '" + FromDate + "','" + ToDate + "','" + Universalsearch + "','" + Selbuyer + "','" + SelBrand + "','" + SelStyle + "','" + SelMerchant + "'," + Status + ",'',0," + SketchStatus + "";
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
    #region Delete Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DeleteStyle(string StyleID)
    {
        string str = " update style_specsheet Set spec_sheet2 = null   where Styleid = " + StyleID;
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return "Image Deleted Successfully ";
    }
    #endregion
    #region Excel
    [WebMethod]
    public static string ExcelExport(string Universalsearch, string FromDate, string ToDate, string Selbuyer, string SelBrand, string SelStyle, string SelMerchant, string Status, string SketchStatus)
    {
        DataTable table = null;
        string str = "OL_SPBindOrderDetail '" + FromDate + "','" + ToDate + "','" + Universalsearch + "','" + Selbuyer + "','" + SelBrand + "','" + SelStyle + "','" + SelMerchant + "'," + Status + ",'',0," + SketchStatus + "";
        table = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder ExcelString = new StringBuilder();


        ExcelString.Append(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");

        ExcelString.Append("<Table border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
          "style='font-size:12.0pt; font-family:Calibri; background:white;'> ");
        ExcelString.Append("<TR>");
        ExcelString.Append("<Td colspan=11 align='center' style='font-size:14.0pt;'>");
        ExcelString.Append("<strong>");
        ExcelString.Append("  Production Sample :  " + FromDate + " - " + ToDate);
        ExcelString.Append("</strong>");
        ExcelString.Append("</Td>");
        ExcelString.Append("</TR>");


        for (int i = 0; i < table.Columns.Count; i++)
        {
            if (table.Columns[i].ColumnName == "StyleID" || table.Columns[i].ColumnName == "BUYER_NAME" || table.Columns[i].ColumnName == "MERCHANDISER")
                continue;

            ExcelString.Append("<Td>");
            ExcelString.Append("<B>");
            if (Status == "1" && table.Columns[i].ColumnName == "Final_Ship_Date")
                ExcelString.Append("Shipped Date");
            else if (Status == "0" && table.Columns[i].ColumnName == "Final_Ship_Date")
                ExcelString.Append("Ex-Fact Date");
            else
                ExcelString.Append(table.Columns[i].ColumnName);

            ExcelString.Append("</B>");
            ExcelString.Append("</Td>");
        }

        foreach (DataRow row in table.Rows)
        {
            ExcelString.Append("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (table.Columns[i].ColumnName == "StyleID" || table.Columns[i].ColumnName == "BUYER_NAME" || table.Columns[i].ColumnName == "MERCHANDISER")
                    continue;

                ExcelString.Append("<Td>");
                ExcelString.Append(row[i].ToString());
                ExcelString.Append("</Td>");

            }

            ExcelString.Append("</TR>");
        }
        ExcelString.Append("</Table>");

        return ExcelString.ToString();
    }
    #endregion
    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType, string FilterValue, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindSample_Merch_order " + BindType + ",'" + FilterValue + "','" + Dependval + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

    }
    #endregion
    #region Bind And Set Permisssion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PermisssionNameDet[] SetPermission(string LoginName)
    {

        GGWebService WService = new GGWebService();
        List<PermisssionNameDet> details = new List<PermisssionNameDet>();
        DataTable dtt = new DataTable();
        dtt = WService.GetPermissions("SAMPLE", LoginName);
        if (dtt.Rows.Count > 0)
        {
            PermisssionNameDet user = new PermisssionNameDet();
            foreach (DataRow dtrow in dtt.Rows)
            {

                user.Bought = ((dtrow["PermissionName"].ToString() == "BOUGHT" || user.Bought == "1") ? "1" : "0");
                user.Design = ((dtrow["PermissionName"].ToString() == "DESIGN" || user.Design == "1") ? "1" : "0");
                user.Production = ((dtrow["PermissionName"].ToString() == "PRODUCTION" || user.Production == "1") ? "1" : "0");
                user.Sample = ((dtrow["PermissionName"].ToString() == "SAMPLE" || user.Sample == "1") ? "1" : "0");
                user.DESIGNREC = ((dtrow["PermissionName"].ToString() == "DESIGNREC" || user.DESIGNREC == "1") ? "1" : "0");
                user.FABRICDESIGN = ((dtrow["PermissionName"].ToString() == "FABRICDESIGN" || user.FABRICDESIGN == "1") ? "1" : "0");

            }
            details.Add(user);
        }
        else
        {
            PermisssionNameDet user = new PermisssionNameDet();
            user.Bought = "0";
            user.Design = "0";
            user.Production = "1";
            user.Sample = "0";
            user.DESIGNREC = "0";
            user.FABRICDESIGN = "0";
            details.Add(user);
        }

        return details.ToArray();
    }
    public class PermisssionNameDet
    {
        public string Bought { get; set; }
        public string Design { get; set; }
        public string Production { get; set; }
        public string Sample { get; set; }
        public string DESIGNREC { get; set; }
        public string FABRICDESIGN { get; set; }
    }
    #endregion



}