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

public partial class TandAapproval_Popup_AccessorySketchPopup_New : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Buyer = Request.QueryString["Buyer"].ToString();
            string Style = Request.QueryString["Style"].ToString();
            string Key_Number = Request.QueryString["Key_Number"].ToString();
            string AccId = Request.QueryString["AccId"].ToString();
            string TypeId = Request.QueryString["TypeId"].ToString();
            string SizeId = Request.QueryString["SizeId"].ToString();
            string ColourId = Request.QueryString["ColourId"].ToString();
            string ShippedStatus = Request.QueryString["Shipped"].ToString();
            string Type = Request.QueryString["Type"].ToString();
            string Premises = Request.QueryString["Premises"].ToString();
            string DateFrom = Request.QueryString["DateFrom"].ToString();
            string DateTo = Request.QueryString["DateTo"].ToString();
            string PType = Request.QueryString["PType"].ToString();
            string Process = Request.QueryString["Process"].ToString();
            string Index = Request.QueryString["Index"].ToString();
            string FilterID = Request.QueryString["FilterID"].ToString();
            string F_Qty = Request.QueryString["F_Qty"].ToString();
            string F_Date = Request.QueryString["F_Date"].ToString();

            string LoginName = "";
            if (Session["LoginName"] != null)
            {
                LoginName = Session["LoginName"].ToString();
            }
            //  string LoginName = Session["LoginName"].ToString();


            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "onloadJSmethod('" + Premises + "','" + DateFrom + "','" + DateTo + "','" + Type + "','"
                + ShippedStatus + "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + AccId + "','" + TypeId + "','" + ColourId + "','" + SizeId + "','"
                + PType + "','" + Process + "','" + Index + "','" + FilterID + "','" + F_Qty + "','" + F_Date + "','" + LoginName + "');", true);
        }
    }
    #region "Bind" "View" "CATALOGUE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GRidClass[] BindMainTable(string Buyer, string Style, string Key_Number, string AccId, string TypeId, string SizeId, string ColourId, string ShippedStatus
    , string Type, string Premises, string DateFrom, string DateTo, string PType, string Process, string Index, string F_Qty, string F_Date)
    {
        string str = string.Empty;
        List<GRidClass> details = new List<GRidClass>();
        DataTable dt = new DataTable();
        str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (AccId == "" ? "0" : AccId) + "," + (TypeId == "" ? "0" : TypeId) + "," + (SizeId == "" ? "0" : SizeId) + "," + (ColourId == "" ? "0" : ColourId) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];
        DataView dv = dt.AsDataView();
        string filter = "1=1";
        if (F_Qty != "" && F_Qty != "0")
            filter += " and Act_LeftOver  " + F_Qty;
        if (F_Date != "")
            filter += " and LastShippedDt   " + F_Date.Replace("@", "#") + " ";
        dv.RowFilter = filter;

        dt = dv.ToTable();

        foreach (DataRow dtrow in dt.Rows)
        {
            GRidClass Obj = new GRidClass();

            Obj.ImgID = dtrow["ImgID"].ToString();
            Obj.Accessory = dtrow["Accessory"].ToString();
            Obj.Type = dtrow["Type"].ToString();
            Obj.Size = dtrow["Size"].ToString();
            Obj.Colour = dtrow["Colour"].ToString();
            Obj.Process = dtrow["Process"].ToString();
            Obj.RowId = dtrow["RowID"].ToString();
            Obj.Material = dtrow["Material"].ToString();
            Obj.LastShippedDt = dtrow["LastShippedDt"].ToString();
            Obj.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            Obj.import = dtrow["import"].ToString();
            Obj.Fileidex = dtrow["FileIndex"].ToString();
            details.Add(Obj);
        }

        return details.ToArray();
    }
    public class GRidClass
    {
        public string ImgID { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
        public string RowId { get; set; }
        public string Material { get; set; }
        public string LastShippedDt { get; set; }
        public string Act_LeftOver { get; set; }
        public string Process { get; set; }
        public string import { get; set; }
        public string Fileidex { get; set; }



    }
    #endregion
    #region "Bind" BindStock_tooltip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport_hover[] BindStock_tooltip1(string Key_Number, string Buyer, string Style, string AccId, string TypeId, string SizeId, string ColourId,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CStockReport_hover> details = new List<CStockReport_hover>();
        string str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (AccId == "" ? "0" : AccId) + "," + (TypeId == "" ? "0" : TypeId) + "," + (SizeId == "" ? "0" : SizeId) + ","
            + (ColourId == "" ? "0" : ColourId) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        ///  string str = "OL_SpStockReportDetail 0,0,'',2020,0,27712,8157,'5',1,'RCMAN25','26-Apr-2016','11-May-2016','1','DYED'";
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
            StockDet.Fabric = dtrow["Accessory"].ToString();
            StockDet.Print = dtrow["Type"].ToString();
            StockDet.Quality = dtrow["Size"].ToString();
            StockDet.Colour = dtrow["Colour"].ToString();

            StockDet.Process = dtrow["Process"].ToString();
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
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }

    }
    #endregion
    #region "Bind" Bale Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBaleDetail[] BindBaleDetail(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CBaleDetail> details = new List<CBaleDetail>();
        string str = "[OL_SpStockReportBaleDetail_Acc] 0,0,'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Quality == "" ? "0" : Quality) + "," + (Color == "" ? "0" : Color) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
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

}