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
using System.Data.SqlClient;

public partial class StockReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //string str = "Select ID,Img from ol_StyleMaterialImage  where id >0 and id <=200 ";
        //System.Data.DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //string id=string.Empty;
        //foreach(DataRow Row in dtImg.Rows)
        //{

        //    if (Row[0].ToString().Trim() != "")
        //    {
        //        id  =Row[0].ToString();
        //        //context.Response.BinaryWrite((Byte[])dtImg.Rows[0][0]);
        //        byte[] img = (byte[])Row["Img"];

        //        System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
        //        System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
        //        System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
        //        System.IO.MemoryStream myResult = new System.IO.MemoryStream();
        //        newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
        //        img = myResult.ToArray();  //Returns a new byte array.

        //        String query = "update ol_StyleMaterialImage Set ImgShort = @ImgShort where id = "+ id ;
        //        string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        //        SqlConnection connection = new SqlConnection(strcon);
        //        connection.Open();
        //        SqlCommand cmd = new SqlCommand(query, connection);
        //        cmd.CommandType = CommandType.Text;
        //        cmd.Parameters.AddWithValue("@ImgShort", img);
        //        cmd.ExecuteNonQuery();

        //        connection.Close();

        //    }
        //}

        if (!IsPostBack)
        {
            BlankPersonalCart();
        }

        string ScannedData = "";

        string LoginName = string.Empty;
        if (Session["LoginName"] != null)
        {
            LoginName = Session["LoginName"].ToString();
        }

        if (Request.QueryString["Scanndata"] != null)
        {
            ScannedData = Request.QueryString["Scanndata"].ToString();
        }
        string Yarn = "0";
        if (HttpContext.Current.Request.QueryString["Yarn"] != null)
            Yarn = HttpContext.Current.Request.QueryString["Yarn"].ToString();
        //   LoginName = "AJAYGUPTA";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + ScannedData + "','" + LoginName + "','" + Yarn + "');", true);
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremises[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CPremises> details = new List<CPremises>();
        string strget = String.Empty;
      //  string UserGroupPremises = "";// HttpContext.Current.Session["UserGroupPremises"].ToString();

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
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process, string Content, string SortBy
        , string SortType, string Yarn)
    {
        DataTable dt = new DataTable();
        List<CStockReport> details = new List<CStockReport>();

        string str = "OL_SpStockReportSummary " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Content + "',0," + Yarn + "";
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
            StockDet.FabricId = dtrow["MaterialID"].ToString();
            StockDet.PrintId = dtrow["PrintID"].ToString();
            StockDet.ColorId = dtrow["ColorID"].ToString();
            StockDet.QualityId = dtrow["QualityID"].ToString();
            StockDet.Fabric = dtrow["Fabric"].ToString();
            StockDet.Quality = dtrow["Quality"].ToString();
            StockDet.Print = dtrow["Print"].ToString();
            StockDet.Color = dtrow["Color"].ToString();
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
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColorId { get; set; }
        public string QualityId { get; set; }

        public string Fabric { get; set; }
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
        string str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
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
            StockDet.UNITIS = dtrow["Units"].ToString();
            StockDet.Premises = dtrow["PREMISES"].ToString();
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

    }
    #endregion

    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDL[] BindCommonControlDropDown(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Premises, string ShippedStatus, string Type, string DateFrom, string DateTo, string PType, string Process, string Content, string FilterID)
    {


        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        string str = "OL_SpStockReportSummary " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Content + "'," + FilterID + "";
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
    public static CScannedDet[] GetScannedDetail(string PremisesId, string ChallanNo, string MaterialGroup, string scandType)
    {
        DataTable dt = new DataTable();
        List<CScannedDet> details = new List<CScannedDet>();
        string strget = String.Empty;

        strget = "Select  top 1 convert(varchar(15),Grn_dt,106) Grn_dt,case when isnull(ProcessWF,'')='' then Process else ProcessWF end Process,Frombuyer Buyer,FromStyle Style,FromKeyNo Key_Number,";
        strget += " Fabric ,[Print],Colour,quality";
        if (scandType == "0")
            strget += " from Grn_Fab where  factory=" + PremisesId + " and Grn_no='" + ChallanNo + "' and isnull(MaterialGroup,0)=" + MaterialGroup + "";
        if (scandType == "1")
            strget += " from Grn_Fab where  factory=" + PremisesId + " and Grn_no='" + ChallanNo + "' and isnull(FileIndex,0)='" + MaterialGroup + "'";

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
            Scbj.GRN_Date = dtrow["Grn_dt"].ToString();
            details.Add(Scbj);
        }
        return details.ToArray();
    }
    public class CScannedDet
    {
        public string GRN_Date { get; set; }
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
    #region Get Ip Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetIPAddress()
    {
        string LoginName = "";
        // string CurrentIpAddess = "192.168.41.6"; 
        string CurrentIpAddess = HttpContext.Current.Request.UserHostAddress;//"192.168.41.22";// 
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
    #region Bind Bale Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBaleDetail[] BindBaleDetail(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CBaleDetail> details = new List<CBaleDetail>();
        string str = "OL_SpStockReportBaleDetail 0,0,'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CBaleDetail BaleDet = new CBaleDetail();
            BaleDet.ImgID = dtrow["ImgID"].ToString();
            BaleDet.STYLE = dtrow["STYLE"].ToString();
            BaleDet.Key_Number = dtrow["Key_Number"].ToString();
            BaleDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            BaleDet.RackNo = dtrow["RackNo"].ToString();
            BaleDet.BinNo = dtrow["BinNo"].ToString();
            BaleDet.Width = dtrow["width"].ToString();
            BaleDet.StyleId = dtrow["StyleId"].ToString();
            BaleDet.BuyerName = dtrow["BuyerName"].ToString();
            BaleDet.BuyerID = dtrow["BuyerID"].ToString();

            BaleDet.Import = dtrow["Import"].ToString();
            BaleDet.UOM = dtrow["UOM"].ToString();
            BaleDet.UNITIS = dtrow["Units"].ToString();
            BaleDet.Premises = dtrow["PREMISES"].ToString();
            BaleDet.GRN_No = dtrow["GRN_No"].ToString();
            BaleDet.Bale_No = dtrow["Bale_No"].ToString();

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
    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("STOCKREPORT", LoginName);
        DataView Dv = new DataView();

        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'ASSORTED' ";
        Permision.ASSORTED = Dv.Count == 0 ? "0" : "1";
        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'SAMPLE' ";
        Permision.SAMPLE = Dv.Count == 0 ? "1" : "1";

        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'FRESH' ";
        Permision.FRESH = Dv.Count == 0 ? "0" : "1";

        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'REUSABLE' ";
        Permision.REUSABLE = Dv.Count == 0 ? "0" : "1";


        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'DEAD' ";
        Permision.DEAD = Dv.Count == 0 ? "0" : "1";


        Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'LIABILITY' ";
        Permision.LIABILITY = Dv.Count == 0 ? "1" : "1";

        details.Add(Permision);

        return details.ToArray();
    }

    public class Permission
    {
        public string ASSORTED { get; set; }
        public string SAMPLE { get; set; }
        public string FRESH { get; set; }
        public string REUSABLE { get; set; }
        public string DEAD { get; set; }
        public string LIABILITY { get; set; }

    }
    #endregion

    public void BlankPersonalCart()
    {
        string str = "Delete from CartIssuef where compname='" + HttpContext.Current.Request.UserHostAddress + "' ";
        if (HttpContext.Current.Session["LoginName"] != null)
        {
            str = "Delete from CartIssuef where compname='" + HttpContext.Current.Request.UserHostAddress + "-" + HttpContext.Current.Session["LoginName"].ToString() + "' ";
        }
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
    }

    #region Get Pending Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPendingChallan[] GetPendingChallan()
    {
        List<CPendingChallan> details = new List<CPendingChallan>();
        string CurrentIpAddess = HttpContext.Current.Request.UserHostAddress + "-" + HttpContext.Current.Session["LoginName"].ToString();//"192.168.41.22";// 
        string str = "Ol_SPGetCartIssueDetail '" + CurrentIpAddess + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CPendingChallan Pobj = new CPendingChallan();
            Pobj.Item = dtrow["Item"].ToString();
            Pobj.Qty = dtrow["QTY_ISSUE"].ToString();
            Pobj.FabricID = dtrow["FabricID"].ToString();
            Pobj.PRINTID = dtrow["PrintID"].ToString();
            Pobj.COLOURID = dtrow["ColourId"].ToString();
            Pobj.QualityID = dtrow["QualityId"].ToString();
            Pobj.Process = dtrow["Process"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }

    public class CPendingChallan
    {
        public string Item { get; set; }
        public string Qty { get; set; }
        public string FabricID { get; set; }
        public string PRINTID { get; set; }
        public string COLOURID { get; set; }
        public string QualityID { get; set; }
        public string Process { get; set; }
    }

    #endregion
    [WebMethod]
    public static string FinalSaveChallan(string Process)
    {
        string ret = "";
        DataTable dt = new DataTable();


        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[26];

            paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
            paramsToStore[0].Value = 0;

            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[1].Value = 0;

            paramsToStore[2] = new SqlParameter("@MatId", SqlDbType.VarChar);
            paramsToStore[2].Value = 0;

            paramsToStore[3] = new SqlParameter("@Print", SqlDbType.VarChar);
            paramsToStore[3].Value = 0;

            paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
            paramsToStore[4].Value = 0;

            paramsToStore[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
            paramsToStore[5].Value = 0;

            paramsToStore[6] = new SqlParameter("@Rack", SqlDbType.VarChar);
            paramsToStore[6].Value = 0;

            paramsToStore[7] = new SqlParameter("@Bin", SqlDbType.VarChar);
            paramsToStore[7].Value = 0;

            paramsToStore[8] = new SqlParameter("@Width", SqlDbType.VarChar);
            paramsToStore[8].Value = 0;

            paramsToStore[9] = new SqlParameter("@Party", SqlDbType.VarChar);
            paramsToStore[9].Value = 0;

            paramsToStore[10] = new SqlParameter("@ReQNos", SqlDbType.VarChar);
            paramsToStore[10].Value = 0;

            paramsToStore[11] = new SqlParameter("@ChallanQty", SqlDbType.Int);
            paramsToStore[11].Value = 0;

            paramsToStore[12] = new SqlParameter("@Mattype", SqlDbType.VarChar);
            paramsToStore[12].Value = "F";

            paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[13].Value = "RCMAN403";// row.CompId;

            paramsToStore[14] = new SqlParameter("@Process", SqlDbType.VarChar);
            paramsToStore[14].Value = Process;

            paramsToStore[15] = new SqlParameter("@company", SqlDbType.VarChar);
            paramsToStore[15].Value = 0;

            paramsToStore[16] = new SqlParameter("@factory", SqlDbType.VarChar);
            paramsToStore[16].Value = 0;

            paramsToStore[17] = new SqlParameter("@username", SqlDbType.NVarChar);
            paramsToStore[17].Value = 0;

            paramsToStore[18] = new SqlParameter("@compname", SqlDbType.NVarChar);
            paramsToStore[18].Value = HttpContext.Current.Request.UserHostAddress + "-" + HttpContext.Current.Session["LoginName"].ToString();

            paramsToStore[19] = new SqlParameter("@TypeId", SqlDbType.NVarChar);
            paramsToStore[19].Value = "0";

            paramsToStore[20] = new SqlParameter("@SizeId", SqlDbType.NVarChar);
            paramsToStore[20].Value = "0";

            paramsToStore[21] = new SqlParameter("@UOM", SqlDbType.NVarChar);
            paramsToStore[21].Value = 0;

            paramsToStore[22] = new SqlParameter("@Import", SqlDbType.NVarChar);
            paramsToStore[22].Value = 0;

            paramsToStore[23] = new SqlParameter("@Coureir", SqlDbType.NVarChar);
            paramsToStore[23].Value = 0;

            paramsToStore[24] = new SqlParameter("@Remark", SqlDbType.NVarChar);
            paramsToStore[24].Value = 0;


            paramsToStore[25] = new SqlParameter("@Cart", SqlDbType.Int);
            paramsToStore[25].Value = 1;

            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "InterTranferWithOutReq_no", paramsToStore).ToString();



        }
        catch
        {
        }
        return ret;
    }
    #region Delete Unwanted Item
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DeleteItem(string Fabric, string PrintId, string ColourId, string QualityId, string Process)
    {
        string Ret = "0";
        List<CPendingChallan> details = new List<CPendingChallan>();


        string CurrentIpAddess = HttpContext.Current.Request.UserHostAddress;
        string str = "Delete from CartIssuef where Fabric=" + Fabric + " and [Print]=" + PrintId + " and Colour=" + ColourId + " and Quality=" + QualityId + " and Process='" + Process + "' and compname='" + CurrentIpAddess + "'";
        Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return Ret;

    }
    #endregion

}
