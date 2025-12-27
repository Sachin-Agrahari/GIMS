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

public partial class ExportOrder_Report_StockReport_StockAccReport_Master : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDL[] BindCommonControlDropDown(string Key_Number, string Buyer, string Style, string Accessory, string Acctype, string AccSize, string AccColour,
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process, string FilterID)
    {


        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        string str = "OL_SpStockReportSummary_Acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Accessory == "" ? "0" : Accessory) + "," + (Acctype == "" ? "0" : Acctype) + "," + (AccSize == "" ? "0" : AccSize) + "," + (AccColour == "" ? "0" : AccColour) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'," + FilterID + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonDDL DDLCommonDet = new CCommonDDL();
            DDLCommonDet.DataId = dtrow["DataId"].ToString();
            DDLCommonDet.Datavalue = dtrow["Datavalue"].ToString();


            details.Add(DDLCommonDet);
        }

        return details.ToArray();
    }
    public class CCommonDDL
    {
        public string DataId { get; set; }
        public string Datavalue { get; set; }


    }

    #endregion
    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremises[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CPremises> details = new List<CPremises>();
        string strget = String.Empty;


        strget = "select id,PREMISES , CompCode from PREMISES where  PREMISES like '%Acc%' ";// SHOWINLOGIN ='1'   order by [select] desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CPremises Pobj = new CPremises();
            Pobj.PREMISES = dtrow["PREMISES"].ToString();
            Pobj.PREMISESID = dtrow["CompCode"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class CPremises
    {
        public string PREMISES { get; set; }
        public string PREMISESID { get; set; }
    }
    #endregion
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport[] BindStock(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process, string SortBy, string SortType, string Content)
    {
        DataTable dt = new DataTable();
        List<CStockReport> details = new List<CStockReport>();
        string str = "OL_SpStockReportSummary_Acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "',0,'" + Content + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (SortBy != "")
        {
            DataView dv = dt.DefaultView;
            dv.Sort = SortBy + " " + SortType;
            dt = dv.ToTable();
        }
        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport StockDet = new CStockReport();
            StockDet.Image = dtrow["ImgID"].ToString();
            StockDet.Process = dtrow["Process"].ToString();
            StockDet.LeftOverQty = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();
            StockDet.MaterialID = dtrow["MaterialID"].ToString();
            StockDet.TypeID = dtrow["TypeID"].ToString();
            StockDet.SizeID = dtrow["SizeID"].ToString();
            StockDet.ColorId = dtrow["ColourID"].ToString();
            StockDet.Accessory = dtrow["Accessory"].ToString();
            StockDet.AccType = dtrow["Type"].ToString();
            StockDet.Print = dtrow["Sizes"].ToString();
            StockDet.Color = dtrow["Colour"].ToString();
            StockDet.UOM = dtrow["UOM"].ToString();
            StockDet.import = dtrow["import"].ToString();
            StockDet.LastShippedDt = dtrow["LastShippedDt"].ToString();
            StockDet.QUANTITY = dtrow["QUANTITY"].ToString();
            StockDet.Shipped_Quantity = dtrow["Shipped_Quantity"].ToString();
            details.Add(StockDet);
        }

        return details.ToArray();
    }
    public class CStockReport
    {
        public string Image { get; set; }
        public string Item { get; set; }
        public string Process { get; set; }
        public string LeftOverQty { get; set; }
        public string RackNo { get; set; }
        public string BinNo { get; set; }

        public string MaterialID { get; set; }
        public string TypeID { get; set; }
        public string AccType { get; set; }
        public string ColorId { get; set; }
        public string SizeID { get; set; }
        public string Accessory { get; set; }
        public string Quality { get; set; }
        public string Print { get; set; }
        public string Color { get; set; }
        public string UOM { get; set; }
        public string import { get; set; }
        public string LastShippedDt { get; set; }
        public string QUANTITY { get; set; }
        public string Shipped_Quantity { get; set; }
    }

    #endregion
    #region Bind BindStock_tooltip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport_hover[] BindStock_tooltip1(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CStockReport_hover> details = new List<CStockReport_hover>();
        string str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Quality == "" ? "0" : Quality) + "," + (Color == "" ? "0" : Color) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport_hover StockDet = new CStockReport_hover();
            StockDet.ImgID = dtrow["ImgID"].ToString();
            StockDet.STYLE = dtrow["STYLE"].ToString();
            StockDet.Key_Number = dtrow["Key_Number"].ToString();
            StockDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();
            StockDet.Width = "0";
            StockDet.StyleId = dtrow["StyleId"].ToString();
            StockDet.BuyerName = dtrow["BuyerName"].ToString();
            StockDet.BuyerID = dtrow["BuyerID"].ToString();
            StockDet.Import = dtrow["Import"].ToString();
            StockDet.UOM = dtrow["UOM"].ToString();
            StockDet.UNITIS = dtrow["Units"].ToString();
            StockDet.Premises = dtrow["PREMISES"].ToString();
            StockDet.Material = dtrow["Material"].ToString();
            StockDet.Accessory = dtrow["Accessory"].ToString();
            StockDet.Type = dtrow["Type"].ToString();
            StockDet.Size = dtrow["Size"].ToString();
            StockDet.Colour = dtrow["Colour"].ToString();



            details.Add(StockDet);
        }
        return details.ToArray();
    }
    public class CStockReport_hover
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string Material { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }

    }
    #endregion
    #region Bind Bale Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBaleDetail[] BindBaleDetail(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CBaleDetail> details = new List<CBaleDetail>();
        string str = "[OL_SpStockReportBaleDetail_Acc] 0,0,'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CBaleDetail BaleDet = new CBaleDetail();
            BaleDet.ImgID = dtrow["ImgID"].ToString();
            BaleDet.STYLE = dtrow["STYLENO"].ToString();
            BaleDet.Key_Number = dtrow["Key_number"].ToString();
            BaleDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            BaleDet.RackNo = dtrow["RackNo"].ToString();
            BaleDet.BinNo = dtrow["BinNo"].ToString();
            //  BaleDet.Width = dtrow["width"].ToString();
            // BaleDet.StyleId = dtrow["Style"].ToString();
            //   BaleDet.BuyerName = dtrow["BuyerName"].ToString();
            //  BaleDet.BuyerID = dtrow["BuyerID"].ToString();
            //  BaleDet.Import = dtrow["Import"].ToString();
            // BaleDet.UOM = dtrow["UOM"].ToString();
            // BaleDet.UNITIS = dtrow["Units"].ToString();
            //  BaleDet.Premises = dtrow["PREMISES"].ToString();
            BaleDet.GRN_No = dtrow["Grn_No"].ToString();
            BaleDet.Bale_No = dtrow["bale_no"].ToString();

            details.Add(BaleDet);
        }
        return details.ToArray();
    }
    public class CBaleDetail
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string GRN_No { get; set; }
        public string Bale_No { get; set; }

    }
    #endregion
    #region Get Ip Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetIPAddress()
    {
        string LoginName = "";
        string CurrentIpAddess = "192.168.41.22";
        // string CurrentIpAddess = HttpContext.Current.Request.UserHostAddress;//"192.168.41.22";// 
        string str = "Select isnull(U.LOGIN,0) LOGIN from USER_RIGHT U Inner Join OL_IP_AddressTracer I on U.IP_ID=I.ID where I.IP_Address='" + CurrentIpAddess + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            LoginName = dt.Rows[0][0].ToString();
            HttpContext.Current.Session["LoginNameIP"] = LoginName;
        }
        return LoginName;
    }

    #endregion
}