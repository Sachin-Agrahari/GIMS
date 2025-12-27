using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class ExportOrder_Report_POSummary_POSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = "";
        string UnitName = "";
        Compcode = Session["CookieConnection"].ToString();
        UnitName = Session["CompanyUnit"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Compcode + "','" + UnitName + "');", true);
    }

    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDDL[] BindCommonDropDown(string Bind, string FromDate, string ToDate, string Buyer, string Style, string Compcode, string Key_Number, string vendor, string Item, string ItemType, string Status)
    {
        DataTable dt = new DataTable();
        List<CCommonDDDL> details = new List<CCommonDDDL>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            String LoginName = HttpContext.Current.Session["LoginName"].ToString();
            string strbind = "Ol_SPBindPO_SummaryFilter '" + Bind + "','" + FromDate + "','" + ToDate + "','" + Buyer + "','" + Style + "','"
                + Compcode + "','" + Key_Number + "','" + vendor + "','" + Item + "','" + ItemType + "','" + Status + "','" + LoginName + "'";


            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonDDDL CommonDDL = new CCommonDDDL();
                    CommonDDL.DataID = dtrow["DataId"].ToString();
                    CommonDDL.DataValue = dtrow["Datavalue"].ToString();


                    details.Add(CommonDDL);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommonDDDL
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }

    }
    #endregion

    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPOSummary[] BindReport(string Fromdate, string ToDate, string Buyer, string Style, string Compcode, string Key_Number, string vendor, string Status, string PurchaseStatus,
      string BuyerFromDelDate, string BuyerToDelDate, string SamplingMerchant, string ProdMerchant, string Accessory, string Type, string Size,
      string Colour, string Process, string Sorting, string OrderType, string PONOFrom, string PONOTo,
      string ExpectedFromDate, string ExpectedToDate, string Season,string PoEnterBy
        )
    {
        DataTable dt = new DataTable();
        List<CPOSummary> details = new List<CPOSummary>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Ol_SPBindPO_Summary '" + Fromdate + "','" + ToDate + "','" + Buyer + "','" + Style + "','" + Compcode + "'";
            str += ",'" + Key_Number + "','" + vendor + "','" + Status + "','" + PurchaseStatus + "'";
            str += ",'" + BuyerFromDelDate + "','" + BuyerToDelDate + "','" + SamplingMerchant + "','" + ProdMerchant + "','" + Accessory + "'";
            str += ",'" + Type + "','" + Size + "','" + Colour + "','" + Process + "','" + Sorting + "','" + OrderType + "'";
            str += ",'" + PONOFrom + "','" + PONOTo + "','" + ExpectedFromDate + "','" + ExpectedToDate + "','" + Season + "','" + PoEnterBy + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPOSummary DCPOSummary = new CPOSummary();
                    DCPOSummary.Key_Number = dtrow["Key_Number"].ToString();
                    DCPOSummary.GDdate = dtrow["GDdate"].ToString();

                    DCPOSummary.STYLENO = dtrow["STYLENO"].ToString();
                    DCPOSummary.Req_no = dtrow["Req_no"].ToString();
                    DCPOSummary.Req_date = dtrow["Req_date"].ToString();
                    DCPOSummary.Vendor = dtrow["Vendor"].ToString();
                    DCPOSummary.Item = dtrow["Item"].ToString();
                    DCPOSummary.Rate = dtrow["Rate"].ToString();
                    DCPOSummary.ordered_qty = dtrow["ordered_qty"].ToString();
                    DCPOSummary.Del_date = dtrow["Del_date"].ToString();
                    DCPOSummary.STATUS = dtrow["STATUS"].ToString();
                    DCPOSummary.Remarks = dtrow["Remarks"].ToString();
                    DCPOSummary.PREMISES = dtrow["PREMISES"].ToString();
                    DCPOSummary.RecQty = dtrow["RecQty"].ToString();
                    DCPOSummary.Buyer = dtrow["Buyer"].ToString();
                    DCPOSummary.BalQty = dtrow["BalQty"].ToString();
                    DCPOSummary.UOM = dtrow["UOM"].ToString();
                    DCPOSummary.po_no = dtrow["po_no"].ToString();

                    DCPOSummary.Accessory = dtrow["Accessory"].ToString();
                    DCPOSummary.Type = dtrow["Type"].ToString();
                    DCPOSummary.Size = dtrow["Size"].ToString();
                    DCPOSummary.Colour = dtrow["Colour"].ToString();
                    DCPOSummary.Import = dtrow["Import"].ToString();
                    DCPOSummary.process = dtrow["process"].ToString();
                    DCPOSummary.Po_date = dtrow["Po_date"].ToString();
                    DCPOSummary.ReqNoComp = dtrow["ReqNoComp"].ToString();
                    DCPOSummary.PINo = dtrow["PINo"].ToString();
                    DCPOSummary.PIDATE = dtrow["PIDATE"].ToString();

                    details.Add(DCPOSummary);
                }
            }
        }
        return details.ToArray();
    }
    public class CPOSummary
    {
        public string Key_Number { get; set; }
        public string GDdate { get; set; }
        public string STYLENO { get; set; }
        public string po_no { get; set; }
        public string PREMISES { get; set; }
        public string Req_no { get; set; }
        public string Req_date { get; set; }
        public string Vendor { get; set; }
        public string Item { get; set; }
        public string Rate { get; set; }
        public string ordered_qty { get; set; }
        public string Del_date { get; set; }
        public string STATUS { get; set; }
        public string Remarks { get; set; }
        public string RecQty { get; set; }
        public string Buyer { get; set; }
        public string BalQty { get; set; }
        public string UOM { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
        public string Import { get; set; }
        public string process { get; set; }
        public string Po_date { get; set; }
        public string ReqNoComp { get; set; }
        public string PINo { get; set; }
        public string PIDATE { get; set; }

    }
    #endregion

    #region Bind StyelGrid
    [WebMethod]
    public static List<Dictionary<string, object>> GridStyle(string StyleID, string CustomStyle, string Fabric)
    {
        DataTable dt = new DataTable();
        string str = "sp_SelectOnStyleEntering '" + StyleID + "',0,'" + Fabric + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataView dv = new DataView();
        string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

        if (CustomStyle != "")
        {
            dv = dt.DefaultView;
            dv.RowFilter = Condition;
            dt = dv.ToTable();
        }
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
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDDL[] BindSeason()
    {
        List<CCommonDDDL> details = new List<CCommonDDDL>();
        DataTable dt = new DataTable();
        string str = "";

        str = "Select id,season from season where id > 250  order by id desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonDDDL ConvUnit = new CCommonDDDL();
            ConvUnit.DataID = dtrow["id"].ToString();
            ConvUnit.DataValue = dtrow["season"].ToString();
            details.Add(ConvUnit);
        }
        return details.ToArray();
    }

}