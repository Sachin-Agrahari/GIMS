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

public partial class ExportOrder_Entry_Fabric_OP_Balance_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string FabType = "Y";
        string PartyType = "1";
        string Company = "";

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        if (Request.QueryString["FabType"] != null)
            FabType = Request.QueryString["FabType"].ToString();
        if (Request.QueryString["PartyType"] != null)
            PartyType = Request.QueryString["PartyType"].ToString();

        string Ytd_Out_Qty = "0";
        string Ytd_In_Qty = "0";
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompCode + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + PartyType + "','" + FabType + "','" + Ytd_Out_Qty + "','" + Ytd_In_Qty + "');", true);

    }

    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Fabric[] BindFabricDet(string FabType)
    {
        if (FabType == "G")
            FabType = "F";

        DataTable dt = new DataTable();
        List<Fabric> details = new List<Fabric>();
        string str = "Select * from (Select '0' as id,'-Select-' as Fabric Union Select id,Fabric from fabric where category='" + FabType + "') p "; str += " ORDER BY  case when Fabric = '-Select-' then cast(id as varchar(20)) else Fabric end  asc";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Fabric FabricDetail = new Fabric();
            FabricDetail.Id = dtrow["Id"].ToString();
            FabricDetail.FabricName = dtrow["Fabric"].ToString();
            details.Add(FabricDetail);
        }


        return details.ToArray();
    }
    public class Fabric
    {
        public string Id { get; set; }
        public string FabricName { get; set; }
    }
    #endregion
    #region Bind Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Print[] BindPrint(string FilterText)
    {

        DataTable dt = new DataTable();
        List<Print> details = new List<Print>();
        string str = "";
        if (FilterText == "")
            str = "Select top 100 id,[Print] from [PRINT] order by [Print]";
        else
            str = "Select  id,[Print] from [PRINT] where [Print] like '" + FilterText + "%' order by [Print]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //    "Select * from ( Select '0' as id,'- Select -' as 'Print'  UNION   Select id,LTRIM(RTRIM([PRINT])) as 'Print' from [PRINT]  where [PRINT]<> '-'   ) p order by [PRINT] asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Print PrintDetail = new Print();
            PrintDetail.Id = dtrow["Id"].ToString();
            PrintDetail.PrintName = dtrow["Print"].ToString();
            details.Add(PrintDetail);
        }


        return details.ToArray();
    }
    public class Print
    {
        public string Id { get; set; }
        public string PrintName { get; set; }
    }
    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Colour[] BinColour(string FilterText)
    {

        DataTable dt = new DataTable();
        List<Colour> details = new List<Colour>();
        string str = "";
        if (FilterText == "")
            str = "Select top 100 id,NAME as 'Colour' from COLOUR";
        else
            str = "Select id,NAME as 'Colour' from COLOUR where [NAME] like '" + FilterText + "%' order by [NAME]";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Colour ColourDetail = new Colour();
            ColourDetail.Id = dtrow["Id"].ToString();
            ColourDetail.ColourName = dtrow["Colour"].ToString();
            details.Add(ColourDetail);
        }


        return details.ToArray();
    }
    public class Colour
    {
        public string Id { get; set; }
        public string ColourName { get; set; }
    }
    #endregion
    #region Bind QUALITY
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static QUALITY[] BindQuality(string Fabric)
    {

        DataTable dt = new DataTable();
        List<QUALITY> details = new List<QUALITY>();
        string str="Select '0' as id,'-Select-' as 'QUALITY'  UNION   Select id,QUALITY from QUALITY   where FABRIC='" + Fabric + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            QUALITY QUALITYDetail = new QUALITY();
            QUALITYDetail.Id = dtrow["Id"].ToString();
            QUALITYDetail.QUALITYName = dtrow["QUALITY"].ToString();
            details.Add(QUALITYDetail);
        }


        return details.ToArray();
    }
    public class QUALITY
    {
        public string Id { get; set; }
        public string QUALITYName { get; set; }
    }
    #endregion
    #region Bind Process_Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Process_Type[] BindProcess_Type(string FabType, string PartyType)
    {

        DataTable dt = new DataTable();
        List<Process_Type> details = new List<Process_Type>();
        string str = "";
        if (FabType == "Y" || PartyType == "1")
        {
         //   str = "SELECT * FROM ( SELECT '0' AS id, '-Select-' AS 'Process_Type' 	UNION ";
            str += " select id,Process_Type from Process  ORDER BY Process_Type ASC";
        }
        else if (FabType == "G")
        {
          //  str = "SELECT * FROM ( SELECT '0' AS id, '-Select-' AS 'Process_Type' 	UNION ";
            str += " select id,Process_Type from Process where processcategory = 'Grey'  ORDER BY Process_Type ASC";
        }
        else
        {
           // str = "SELECT * FROM ( SELECT '0' AS id, '-Select-' AS 'Process_Type' 	UNION ";
            str += " select id,Process_Type from Process where processcategory != 'Grey'  ORDER BY Process_Type ASC";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Process_Type Process_TypeDetail = new Process_Type();
            Process_TypeDetail.Id = dtrow["Id"].ToString();
            Process_TypeDetail.Process_TypeName = dtrow["Process_Type"].ToString();
            details.Add(Process_TypeDetail);
        }


        return details.ToArray();
    }
    public class Process_Type
    {
        public string Id { get; set; }
        public string Process_TypeName { get; set; }
    }
    #endregion
    #region Bind  Unit
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PurchaseUnit[] BindUnit()
    {
        DataTable dt = new DataTable();
        List<PurchaseUnit> details = new List<PurchaseUnit>();
        string str = " Select * from (Select '0' as id,'-Select-' as 'UNITS'  UNION select id,UNITS from Unit where MatType = 'B' and id <> 14 )P order by id";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PurchaseUnit PurchaseUnittDetail = new PurchaseUnit();
            PurchaseUnittDetail.Id = dtrow["Id"].ToString();
            PurchaseUnittDetail.UNITS = dtrow["UNITS"].ToString();
            details.Add(PurchaseUnittDetail);
        }
        return details.ToArray();
    }
    public class PurchaseUnit
    {
        public string Id { get; set; }
        public string UNITS { get; set; }
    }
    #endregion
    #region Bind Width
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Width[] BinWidth(string Fabric, string Quality)
    {

        DataTable dt = new DataTable();
        List<Width> details = new List<Width>();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select '0' as id,'-Select-' as 'Width'  UNION   select ID,Cast(Width as nvarchar(50)) as Width from fabricWidth where Fabric='" + Fabric + "' AND Quality='" + Quality + "') p order by Width asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Width WidthDetail = new Width();
            WidthDetail.Id = dtrow["Id"].ToString();
            WidthDetail.Widthname = dtrow["Width"].ToString();
            details.Add(WidthDetail);
        }


        return details.ToArray();
    }
    public class Width
    {
        public string Id { get; set; }
        public string Widthname { get; set; }
    }
    #endregion
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static BuyerName[] BindBuyer(string LoginCompCode)
    {


        DataTable dt = new DataTable();
        List<BuyerName> details = new List<BuyerName>();

        SqlParameter[] paramsToStore = new SqlParameter[1];
        paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
        paramsToStore[0].Value = LoginCompCode;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyer", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerName user = new BuyerName();
            user.Id = dtrow["Id"].ToString();
            user.Buyer = dtrow["Buyer"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class BuyerName
    {
        public string Id { get; set; }
        public string Buyer { get; set; }
    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PrefferedSupplier[] BindPrefferedSupplier()
    {

        DataTable dt = new DataTable();
        List<PrefferedSupplier> details = new List<PrefferedSupplier>();
        string str = "";
        str = "SELECT * FROM ( SELECT '0' AS id, '-Select-' AS 'Alias'  UNION 	SELECT DISTINCT P.id,P.NAME as 'Alias' 	FROM PTY_MT p ";
        str += " inner JOIN Jobberpro J ON p.ID =J.PtyName and J.jobType='Dyer/Printers' ) q ORDER BY  case when Alias = '-Select-' ";
        str += " then cast(id as  varchar(20)) else Alias end  asc ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PrefferedSupplier PrefferedSupplierDetail = new PrefferedSupplier();
            PrefferedSupplierDetail.Id = dtrow["Id"].ToString();
            PrefferedSupplierDetail.Alias = dtrow["Alias"].ToString();
            details.Add(PrefferedSupplierDetail);
        }


        return details.ToArray();
    }
    public class PrefferedSupplier
    {
        public string Id { get; set; }
        public string Alias { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindStyle(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        string str = "";
        str = "Select Eod.style DataId,S.STYLENO Datavalue from Export_Order_Detail EOD";
        str += " left join EXPORT_ORDER EO on EOD.KEY_NUMBER=EO.KEY_NUMBER";
        str += " Left Join  Style S on EOD.STYLE=S.id";
        str += " where EO.ORDER_DATE>'01-01-2014' and EO.Job_Buyer='B' and EO.BUYER_NAME=" + BuyerID + " ";
        str += " group by Eod.style ,S.STYLENO";



        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Style StyleDetail = new Style();
            StyleDetail.Id = dtrow["DataId"].ToString();
            StyleDetail.StyleNo = dtrow["Datavalue"].ToString();
            details.Add(StyleDetail);
        }


        return details.ToArray();
    }
    public class Style
    {
        public string Id { get; set; }
        public string StyleNo { get; set; }
    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKEY_NUMBER[] BindKey_Number(string BuyerID)
    {

        DataTable dt = new DataTable();
        List<CKEY_NUMBER> details = new List<CKEY_NUMBER>();

        SqlParameter[] paramsToStore = new SqlParameter[1];

        string str = "Select KEY_NUMBER from EXPORT_ORDER where BUYER_NAME=" + BuyerID + " and Job_Buyer='B' and ORDER_DATE>'01-01-2014'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKEY_NUMBER Details = new CKEY_NUMBER();
            Details.DataId = dtrow["KEY_NUMBER"].ToString();
            Details.Datavalue = dtrow["KEY_NUMBER"].ToString();
            details.Add(Details);
        }


        return details.ToArray();
    }
    public class CKEY_NUMBER
    {
        public string DataId { get; set; }
        public string Datavalue { get; set; }
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(string Vendor, string Process, string Fabric, string Print, string Color, string Quality, string Width, string UOM, string PurchaseType,
        string Buyer, string Style, string Key_Number, string YTDOutQty, string YTDInQty, string CloseDate, string CloseBal, string OPDate, string OPBal, string Rate
        , string StockType, string CompCode, string Company, string Factory, string Username, string Compname, string FabType

        )
    {

        string ret = "0";
        try
        {


            SqlParameter[] paramsToStore = new SqlParameter[37];

            paramsToStore[0] = new SqlParameter("@Fabric", SqlDbType.VarChar);
            paramsToStore[0].Value = Fabric;

            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.VarChar);
            paramsToStore[1].Value = Print;

            paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.VarChar);
            paramsToStore[2].Value = Color;

            paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.VarChar);
            paramsToStore[3].Value = Quality;

            paramsToStore[4] = new SqlParameter("@Op_Bal", SqlDbType.VarChar);
            paramsToStore[4].Value = OPBal;

            paramsToStore[5] = new SqlParameter("@Ytd_In_Qty", SqlDbType.VarChar);
            paramsToStore[5].Value = YTDInQty;

            paramsToStore[6] = new SqlParameter("@Ytd_Out_Qty", SqlDbType.VarChar);
            paramsToStore[6].Value = YTDOutQty;

            paramsToStore[7] = new SqlParameter("@Cl_Bal", SqlDbType.VarChar);
            paramsToStore[7].Value = CloseBal;

            paramsToStore[8] = new SqlParameter("@Rate", SqlDbType.VarChar);
            paramsToStore[8].Value = Rate;

            paramsToStore[9] = new SqlParameter("@import", SqlDbType.VarChar);
            paramsToStore[9].Value = PurchaseType;

            paramsToStore[10] = new SqlParameter("@process", SqlDbType.VarChar);
            paramsToStore[10].Value = Process;

            paramsToStore[11] = new SqlParameter("@vendor", SqlDbType.VarChar);
            paramsToStore[11].Value = Vendor;

            paramsToStore[12] = new SqlParameter("@uom", SqlDbType.VarChar);
            paramsToStore[12].Value = UOM;

            paramsToStore[13] = new SqlParameter("@adjusted", SqlDbType.VarChar);
            paramsToStore[13].Value = 0;

            paramsToStore[14] = new SqlParameter("@FDate", SqlDbType.VarChar);
            paramsToStore[14].Value = OPDate;

            paramsToStore[15] = new SqlParameter("@width", SqlDbType.VarChar);
            paramsToStore[15].Value = (Width == "-Select-" ? "0" : Width);

            paramsToStore[16] = new SqlParameter("@atul", SqlDbType.VarChar);
            paramsToStore[16].Value = "";

            paramsToStore[17] = new SqlParameter("@FromDate", SqlDbType.VarChar);
            paramsToStore[17].Value = OPDate;

            paramsToStore[18] = new SqlParameter("@ToDate", SqlDbType.VarChar);
            paramsToStore[18].Value = CloseDate;

            paramsToStore[19] = new SqlParameter("@Last_Op_Bal", SqlDbType.VarChar);
            paramsToStore[19].Value = OPBal;

            paramsToStore[20] = new SqlParameter("@Image", SqlDbType.VarChar);
            paramsToStore[20].Value = "";

            paramsToStore[21] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[21].Value = CompCode;

            paramsToStore[22] = new SqlParameter("@PartyType", SqlDbType.VarChar);
            paramsToStore[22].Value = StockType;

            paramsToStore[23] = new SqlParameter("@StockType", SqlDbType.VarChar);
            paramsToStore[23].Value = StockType;

            paramsToStore[24] = new SqlParameter("@Temp_quality", SqlDbType.VarChar);
            paramsToStore[24].Value = 0;

            paramsToStore[25] = new SqlParameter("@UnitId", SqlDbType.VarChar);
            paramsToStore[25].Value = 0;

            paramsToStore[26] = new SqlParameter("@SHORTNAME", SqlDbType.VarChar);
            paramsToStore[26].Value = 0;

            paramsToStore[27] = new SqlParameter("@COUNT", SqlDbType.VarChar);
            paramsToStore[27].Value = 0;

            paramsToStore[28] = new SqlParameter("@TUBE", SqlDbType.VarChar);
            paramsToStore[28].Value = 0;

            paramsToStore[29] = new SqlParameter("@GSM", SqlDbType.VarChar);
            paramsToStore[29].Value = 0;

            paramsToStore[30] = new SqlParameter("@Factory", SqlDbType.VarChar);
            paramsToStore[30].Value = Factory;


            paramsToStore[31] = new SqlParameter("@MatStatus", SqlDbType.VarChar);
            paramsToStore[31].Value = "";

            paramsToStore[32] = new SqlParameter("@grn_Status", SqlDbType.VarChar);
            paramsToStore[32].Value = "";

            paramsToStore[33] = new SqlParameter("@Buyer", SqlDbType.VarChar);
            paramsToStore[33].Value = Buyer;

            paramsToStore[34] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStore[34].Value = Style;

            paramsToStore[35] = new SqlParameter("@Key_number", SqlDbType.VarChar);
            paramsToStore[35].Value = (Key_Number == "0" ? "" : Key_Number);

            paramsToStore[36] = new SqlParameter("@FabType", SqlDbType.VarChar);
            paramsToStore[36].Value = FabType;

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_InsertOpeningEntry", paramsToStore).ToString();



        }
        catch
        {
        }



        return ret.ToString();
    }

    public class GridJdata
    {

        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string BalQty { get; set; }
        public string TotalQty { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string Vendor { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string LoginName { get; set; }
        public string CompName { get; set; }
        public string CompCode { get; set; }
        public string Factory { get; set; }
        public string CompID { get; set; }
        public string Edp_number { get; set; }
        public string Grn_ID { get; set; }
        public string Status { get; set; }
        public string width { get; set; }
        public string l_size { get; set; }

        public string FROMBUYER { get; set; }
        public string FROMSTYLE { get; set; }
        public string FromKeyNo { get; set; }
        public string Rack { get; set; }
        public string BinNo { get; set; }
        public string Bale_no { get; set; }
        public string Iss_type { get; set; }
        public string OldGRNID { get; set; }



    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Vendor, string Fabric, string Print, string Colour, string Quality, string Buyer, string Style,
        string KeyNo, string CompCode, string OpDate, string CloseDate, string FabType, string PartyType)
    {
        DataTable dt = null;


        SqlParameter[] paramsToStore = new SqlParameter[13];
        paramsToStore[0] = new SqlParameter("@Fabric", SqlDbType.NVarChar);
        paramsToStore[0].Value = Fabric;

        paramsToStore[1] = new SqlParameter("@Print", SqlDbType.NVarChar);
        paramsToStore[1].Value = Print;

        paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.NVarChar);
        paramsToStore[2].Value = Colour;

        paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.NVarChar);
        paramsToStore[3].Value = Quality;

        paramsToStore[4] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
        paramsToStore[4].Value = Buyer;

        paramsToStore[5] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[5].Value = Style;

        paramsToStore[6] = new SqlParameter("@KeyNo", SqlDbType.NVarChar);
        paramsToStore[6].Value = KeyNo;

        paramsToStore[7] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[7].Value = CompCode;

        paramsToStore[8] = new SqlParameter("@OpDate", SqlDbType.NVarChar);
        paramsToStore[8].Value = OpDate;

        paramsToStore[9] = new SqlParameter("@CloseDate", SqlDbType.NVarChar);
        paramsToStore[9].Value = CloseDate;

        paramsToStore[10] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
        paramsToStore[10].Value = Vendor;

        paramsToStore[11] = new SqlParameter("@FabType", SqlDbType.NVarChar);
        paramsToStore[11].Value = FabType;

        paramsToStore[12] = new SqlParameter("@PartyType", SqlDbType.Int);
        paramsToStore[12].Value = PartyType;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPBindOpeningDet", paramsToStore).Tables[0];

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
    #region Get YTD Qty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CYTDDetail[] GetYTDQty(string FinYear)
    {

        DataTable dt = new DataTable();
        List<CYTDDetail> details = new List<CYTDDetail>();
        string str = "Select isnull(sum(Ytd_Out_Qty),0) Ytd_Out_Qty,isnull(sum(Ytd_In_Qty),0) Ytd_In_Qty from Fab_mast where FromDate='01-Apr-" + FinYear + "'";
        str += " and ToDate='31-Mar-" + FinYear + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        CYTDDetail Detail = new CYTDDetail();

        if (dt.Rows.Count > 0)
        {
            Detail.YTDINQty = dt.Rows[0]["Ytd_Out_Qty"].ToString();
            Detail.YTDOUTQty = dt.Rows[0]["Ytd_In_Qty"].ToString();
            details.Add(Detail);
        }

        return details.ToArray();
    }
    public class CYTDDetail
    {
        public string YTDINQty { get; set; }
        public string YTDOUTQty { get; set; }
    }
    #endregion
}