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

public partial class Test_UC_StockReport : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Scanndata"] != null)
        {
            string ScannedData = Request.QueryString["Scanndata"].ToString();
            //ScannedData = "79-P16-00258-0";
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + ScannedData + "');", true);
        }
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremises[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CPremises> details = new List<CPremises>();
        string strget = String.Empty;   
   //     string UserGroupPremises = "";// HttpContext.Current.Session["UserGroupPremises"].ToString();

        strget = "select id,PREMISES , CompCode from PREMISES where  Work_Fab ='y'  order by PREMISES ";// SHOWINLOGIN ='1'   order by [select] desc";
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
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBuyer[] BindBuyer(string Premises, string status, string fromdate, string todate)
    {

        List<CBuyer> details = new List<CBuyer>();
        DataTable dt = new DataTable();

        string str = "OL_SpBindStockReport '','1' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CBuyer BuyerDet = new CBuyer();
            BuyerDet.Id = dtrow["Id"].ToString();
            BuyerDet.Buyer = dtrow["Buyer"].ToString();


            details.Add(BuyerDet);
        }

        return details.ToArray();
    }
    public class CBuyer
    {
        public string Id { get; set; }
        public string Buyer { get; set; }

    }
    #endregion
    #region Bind Brand
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CBrand[] BindBrand(string BuyerId)
    {

        List<CBrand> details = new List<CBrand>();

        DataTable dt = new DataTable();
        // string str = "OL_SpBindStockReport '" + BuyerId + "','2' ";
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CBrand BrandDet = new CBrand();
            BrandDet.Id = dtrow["Id"].ToString();
            BrandDet.Brand = dtrow["Brand"].ToString();


            details.Add(BrandDet);
        }

        return details.ToArray();
    }
    public class CBrand
    {
        public string Id { get; set; }
        public string Brand { get; set; }

    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyle[] BindStyle(string BuyerId, string Premises)
    {
        DataTable dt = new DataTable();
        List<CStyle> details = new List<CStyle>();
        string str = "OL_SpBindStockReport '" + BuyerId + "','2' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CStyle StyleDet = new CStyle();
            StyleDet.Id = dtrow["Id"].ToString();
            StyleDet.Style = dtrow["STYLENO"].ToString();
            details.Add(StyleDet);
        }
        return details.ToArray();
    }
    public class CStyle
    {
        public string Id { get; set; }
        public string Style { get; set; }

    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyNumber[] BindKey_Number(string StyleId, string Premises)
    {
        DataTable dt = new DataTable();
        List<CKeyNumber> details = new List<CKeyNumber>();
        string str = "OL_SpBindStockReport '0','3'," + StyleId + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyNumber KeyNoDet = new CKeyNumber();
            KeyNoDet.Key_Number = dtrow["KEY_NUMBER"].ToString();
            details.Add(KeyNoDet);
        }
        return details.ToArray();
    }
    public class CKeyNumber
    {
        public string Key_Number { get; set; }
    }
    #endregion
    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFabric[] BindFabric(string Key_Number, string Buyer, string Style, string Premises)
    {
        DataTable dt = new DataTable();
        List<CFabric> details = new List<CFabric>();

        string str = "OL_SpBindStockReport '" + (Buyer == "" ? "0" : Buyer) + "','4'," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CFabric FabricDet = new CFabric();
            FabricDet.Id = dtrow["id"].ToString();
            FabricDet.Fabric = dtrow["Fabric"].ToString();
            details.Add(FabricDet);
        }

        return details.ToArray();
    }
    public class CFabric
    {
        public string Id { get; set; }
        public string Fabric { get; set; }
    }
    #endregion
    #region Bind Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrint[] BindPrint(string Key_Number, string FabId, string Buyer, string Style, string Premises)
    {
        DataTable dt = new DataTable();
        List<CPrint> details = new List<CPrint>();
        string str = "OL_SpBindStockReport " + (Buyer == "" ? "0" : Buyer) + ",'5'," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + FabId + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CPrint PrintDet = new CPrint();
            PrintDet.Id = dtrow["id"].ToString();
            PrintDet.PrintName = dtrow["Print"].ToString();
            details.Add(PrintDet);
        }

        return details.ToArray();
    }
    public class CPrint
    {
        public string Id { get; set; }
        public string PrintName { get; set; }
    }
    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CColour[] BindColour(string Key_Number, string Fabric, string PrintID, string Buyer, string Style, string Premises)
    {
        DataTable dt = new DataTable();
        List<CColour> details = new List<CColour>();
        string str = "OL_SpBindStockReport " + (Buyer == "" ? "0" : Buyer) + ",'6'," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "' ," + (Fabric == "" ? "0" : Fabric) + "," + (PrintID == "" ? "0" : PrintID) + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CColour ColourDet = new CColour();
            ColourDet.Id = dtrow["id"].ToString();
            ColourDet.ColourName = dtrow["COLOUR"].ToString();
            details.Add(ColourDet);
        }

        return details.ToArray();
    }
    public class CColour
    {
        public string Id { get; set; }
        public string ColourName { get; set; }
    }
    #endregion
    #region Bind Quality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CQuality[] BindQuality(string Key_Number, string Fabric, string Colour, string Buyer, string Style, string Premises)
    {
        DataTable dt = new DataTable();
        List<CQuality> details = new List<CQuality>();
        string str = "OL_SpBindStockReport " + (Buyer == "" ? "0" : Buyer) + ",'7'," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + ",0," + (Colour == "" ? "0" : Colour) + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CQuality QualityDet = new CQuality();
            QualityDet.Id = dtrow["id"].ToString();
            QualityDet.Quality = dtrow["QUALITY"].ToString();
            details.Add(QualityDet);
        }

        return details.ToArray();
    }
    public class CQuality
    {
        public string Id { get; set; }
        public string Quality { get; set; }
    }
    #endregion
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport[] BindStock(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process)
    {
        DataTable dt = new DataTable();
        List<CStockReport> details = new List<CStockReport>();
        string str = "OL_SpStockReportSummary " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "'," + Type + ",'" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "',0";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport StockDet = new CStockReport();
            StockDet.Image = dtrow["ImgID"].ToString();
            StockDet.Process = dtrow["Process"].ToString();
            StockDet.LeftOverQty = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();
            StockDet.FabricId = dtrow["MaterialID"].ToString();
            StockDet.PrintId = dtrow["PrintID"].ToString();
            StockDet.ColorId = dtrow["ColorID"].ToString();
            StockDet.QualityId = dtrow["QualityID"].ToString();

            StockDet.Fabric = dtrow["Fabric"].ToString();
            StockDet.Quality = dtrow["Quality"].ToString();
            StockDet.Print = dtrow["Print"].ToString();
            StockDet.Color = dtrow["Color"].ToString();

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
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColorId { get; set; }
        public string QualityId { get; set; }

        public string Fabric { get; set; }
        public string Quality { get; set; }
        public string Print { get; set; }
        public string Color { get; set; }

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
        string str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "'," + Type + ",'" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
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
            StockDet.Width = dtrow["width"].ToString();
            StockDet.StyleId = dtrow["StyleId"].ToString();
            StockDet.BuyerName = dtrow["BuyerName"].ToString();
            StockDet.BuyerID = dtrow["BuyerID"].ToString();

            StockDet.Import = dtrow["Import"].ToString();
            StockDet.UOM = dtrow["UOM"].ToString();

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


    }
    #endregion
    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDL[] BindCommonControlDropDown(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process, string FilterID)
    {


        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        string str = "OL_SpStockReportSummary " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "'," + Type + ",'" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'," + FilterID + "";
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
    #region Get Scanned Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CScannedDet[] GetScannedDetail(string PremisesId, string ChallanNo, string MaterialGroup)
    {
        DataTable dt = new DataTable();
        List<CScannedDet> details = new List<CScannedDet>();
        string strget = String.Empty;

        strget = "Select  top 1 case when isnull(ProcessWF,'')='' then Process else ProcessWF end Process,Buyer,Style,Key_Number,";
        strget += " Fabric ,[Print],Colour,quality";
        strget += " from Grn_Fab where [status]='Inter Transfer' and factory=" + PremisesId + " and Grn_no='" + ChallanNo + "' and isnull(MaterialGroup,0)=" + MaterialGroup + "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CScannedDet Scbj = new CScannedDet();
            Scbj.Process = dtrow["Process"].ToString();
            Scbj.Buyer = dtrow["Buyer"].ToString();
            Scbj.Style = dtrow["Style"].ToString();
            Scbj.Key_Number = dtrow["Key_Number"].ToString();
            Scbj.Fabric = dtrow["Fabric"].ToString();
            Scbj.Print = dtrow["Print"].ToString();
            Scbj.Colour = dtrow["Colour"].ToString();
            Scbj.Quality = dtrow["quality"].ToString();
            details.Add(Scbj);
        }
        return details.ToArray();
    }
    public class CScannedDet
    {
        public string Process { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
    }
    #endregion
}