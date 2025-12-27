using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_BOM_Fabric_Default_Fabric_Default_New : System.Web.UI.Page
{
    #region GLobal Variable
    string KeyNumber = string.Empty;
    string FinId = string.Empty;
    string CompCode = string.Empty;
    string MatType = string.Empty;
    string BuyerId = string.Empty;
    string StyleId = string.Empty;
    string CUserName = string.Empty;
    string UserName = string.Empty;
    string CompName = string.Empty;
    string SamePremises = "1";
    string RepType = "0";

    #endregion
    #region Load Event
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["key_Number"] != null)
            {
                KeyNumber = Request.QueryString["key_Number"].ToString();
            }
            if (Request.QueryString["FinId"] != null)
            {
                FinId = Request.QueryString["FinId"].ToString();
            }
            if (Request.QueryString["BuyerId"] != null)
            {
                BuyerId = Request.QueryString["BuyerId"].ToString();
            }
            if (Request.QueryString["StyleId"] != null)
            {
                StyleId = Request.QueryString["StyleId"].ToString();
            }
            if (Request.QueryString["RepType"] != null)
            {
                RepType = Request.QueryString["RepType"].ToString();
            }



            if (Session["CookieConnection"] != null)
            {
                CompCode = Session["CookieConnection"].ToString();
                //string str = "Select P_Compcode from Export_ORder where key_Number = '" + KeyNumber + "' and ( CompCode = '" + CompCode + "' or P_Compcode ='" + CompCode + "') ";
                string str = "Select P_Compcode from Export_ORder where key_Number = '" + KeyNumber + "' and P_Compcode ='" + CompCode + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                    CompCode = dt.Rows[0][0].ToString();
                else
                {
                    SamePremises = "0";
                }

                CompName = Session["CookieConnection"].ToString() + "-" + Request.UserHostAddress;
            }

            if (Session["LoginName"] != null)
            {
                UserName = Session["LoginName"].ToString();
            }
            CUserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);


            DataTable dtt = new DataTable();
            int ImportPer = 0;
            int ExportPer = 0;
            int updateAvg = 0;
            dtt = ggService.GetPermissions("BUYERORDER SEARCH", UserName);
            DataView BOMPermission = new DataView();
            BOMPermission = dtt.DefaultView;
            BOMPermission.RowFilter = "PermissionName = 'IMPORT' ";
            if (BOMPermission.Count > 0)
            {
                ImportPer = 1;
            }
            BOMPermission.RowFilter = "PermissionName = 'EXPORT' ";
            if (BOMPermission.Count > 0)
            {
                ExportPer = 1;
            }

            BOMPermission.RowFilter = "PermissionName = 'UpdateFabAvg' ";
            if (BOMPermission.Count > 0)
            {
                updateAvg = 1;
            }


            MatType = "F";
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadJquery('" + KeyNumber + "','" + FinId + "','" + CompCode + "','" + MatType + "' ,'" + CUserName + "','" + UserName + "','" + CompName +
                "','" + BuyerId + "','" + StyleId + "','" + ImportPer + "','" + ExportPer + "','" + SamePremises + "','" + RepType + "','" + updateAvg + "'  );", true);
        }
    }
    #endregion
    #region Bind All Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGRidBOM(string Key_number, string Mat_Type, string Compcode)
    {
        DataTable dt = new DataTable();

        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = Key_number;

        paramsToStore[1] = new SqlParameter("@Type", SqlDbType.NVarChar);
        paramsToStore[1].Value = Mat_Type;

        paramsToStore[2] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[2].Value = Compcode;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_BomFabACC", paramsToStore).Tables[0];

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
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridSizeBreakup(string Key_number, string StyleFabAccID, string Mat_type, string SizeId)
    {
        DataTable dt = new DataTable();

        string str = "OL_SP_BOM_SizeBreakup '" + Key_number + "','" + StyleFabAccID + "','" + Mat_type + "'," + SizeId + "";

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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string SaveRateRequest(string CompCode, string Key_Number, string StyleID, string MatType, string Style_Ref_id
        , string MatID, string Quality, string Print, string Colour, string required_for
        , string purchase_type, string UserName, string FabAccID, string PUOM)
    {
        string str = "";

        str = "  if exists( Select * from tblrateRequest where Key_Number = '" + Key_Number + "' and StyleID =" + StyleID + " and MatType='F' ";
        str += "  and MatID =" + MatID + " and QualityID =" + Quality + " and PrintID = " + Print + " and ColourID =" + Colour + " ";
        str += "   and required_for ='" + required_for + "' and Purchase_type ='" + purchase_type + "' and FabAccID ='" + FabAccID + "' and PUOM ='" + PUOM + "') ";
        str += " begin ";
        str += "  update tblrateRequest Set Rate=null where Key_Number = '" + Key_Number + "' and StyleID =" + StyleID + " and MatType='F' ";
        str += "  and MatID =" + MatID + " and QualityID =" + Quality + " and PrintID = " + Print + " and ColourID =" + Colour + " ";
        str += "   and required_for ='" + required_for + "' and Purchase_type ='" + purchase_type + "' and FabAccID ='" + FabAccID + "' and PUOM ='" + PUOM + "'";
        str += " End ";
        str += " else ";
        str += " begin ";
        str += " insert into tblrateRequest(Compcode,Key_Number,StyleID,MatType,Style_Ref_id,MatID,QualityID,PrintID,ColourID, ";
        str += " required_for,purchase_type,RequestBy,RequestDTTM,FabAccID ,PUOM) ";
        str += "  values('" + CompCode + "','" + Key_Number + "'," + StyleID + ",'F'," + Style_Ref_id + "," + MatID
            + "," + Quality + "," + Print + "," + Colour + ",'" + required_for + "','" + purchase_type + "','" + UserName + "',getdate()," + FabAccID + "," + PUOM + ") ";
        str += " End ";

        string ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ret;
    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindGridProductionAvg(string StyleFabId, string Avg_type, string fabric, string print, string color, string quality
        , string process)
    {
        DataTable dt = new DataTable();
        string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataView dv = dt.AsDataView();
        dv.RowFilter = "FabricID = " + fabric + " and PrintID = " + print + " and ColorID  = " + color + " and QualityID  = " + quality + " and Process = '" + process + "'";
        dt = dv.ToTable();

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
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridFinalAvg(string StyleFabId, string Avg_type)
    {
        DataTable dt = new DataTable();

        string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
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
    #region Bind REBindAllField
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBuyerOrderHeader[] BuyerOrderHeader(string Key_Number)
    {

        List<CBuyerOrderHeader> details = new List<CBuyerOrderHeader>();
        DataTable dt = new DataTable();
        string str = string.Empty;

        str = "  select P.Alias Buyer,S.STYLENO Style,Sum(SSD.FIRST_QUANTITY) Order_Qty,eo.Currency_Type CurrencyType ";
        str += " ,EO.Style StyleID from EXPORT_ORDER EO ";
        str += " inner join PTY_MT P on EO.BUYER_NAME=P.Id";
        str += " inner join style S on S.id=EO.Style ";
        str += " Inner join Export_Order_Detail EOD on EOD.KEY_NUMBER =EO.KEY_NUMBER ";
        str += " Inner join STYLE_SIZE_DELIVERY SSD on SSD.KEY_NUMBER =EOD.KEY_NUMBER  and SSD.EDP_NUMBER =EOD.EDP_NUMBER ";
        str += " and SSD.[STATUS]<>'Cancelled' ";
        str += " where EO.key_number='" + Key_Number + "'";
        str += " group by  P.Alias,S.STYLENO,eo.Currency_Type,EO.Style ";

        //str = " select P.Alias Buyer,S.STYLENO Style,Sum(EOD.QUANTITY) Order_Qty,eo.Currency_Type CurrencyType ,EO.Style StyleID from EXPORT_ORDER EO";
        //str += " inner join PTY_MT P on EO.BUYER_NAME=P.Id";
        //str += " inner join style S on S.id=EO.Style  ";
        //str += " Inner join Export_Order_Detail EOD on EOD.KEY_NUMBER =EO.KEY_NUMBER ";
        //str += " where EO.key_number='" + Key_Number + "'";
        //str += " group by  P.Alias,S.STYLENO,eo.Currency_Type,EO.Style ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            CBuyerOrderHeader Obj = new CBuyerOrderHeader();
            Obj.Buyer = dt.Rows[0]["Buyer"].ToString();
            Obj.Style = dt.Rows[0]["Style"].ToString();
            Obj.StyleID = dt.Rows[0]["StyleID"].ToString();
            // LblKey_Number.Text = Key_Number;
            Obj.Qty = dt.Rows[0]["Order_Qty"].ToString();
            Obj.Currency = dt.Rows[0]["CurrencyType"].ToString();

            details.Add(Obj);
        }

        return details.ToArray();
    }

    public class CBuyerOrderHeader
    {
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string StyleID { get; set; }
        public string Key_Number { get; set; }
        public string Qty { get; set; }
        public string Currency { get; set; }

    }
    #endregion
    #region Bind All DropDownList
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindFabric()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "SELECT ID,Fabric From Fabric Order By Fabric";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["Fabric"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinPrint(string FilterVal)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        if (FilterVal == "")
            str = "SELECT top 100 [PRINT],ID FROM [PRINT] where [print] is not null group by [PRINT],ID order by [print]";
        else
            str = "SELECT [PRINT],ID FROM [PRINT] where [print] like '" + FilterVal + "%' group by [PRINT],ID order by [print]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["PRINT"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinColour(string FilterVal)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        if (FilterVal == "")
            str = "SELECT top 100 NAME,ID FROM COLOUR where [name] is not null group by NAME,ID order by name";
        else
            str = "SELECT NAME,ID FROM COLOUR where  [name]  like '" + FilterVal + "%'  group by NAME,ID order by name";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["NAME"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinRequiredFor()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "select  distinct job,code ID from Jobcode where Process_Type= 'Order' And Consumption = 1 order by [Job]";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["job"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinUom()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "SELECT Units,ID From Unit where  MatType='B' and id <> 14  Order By Units";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["Units"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindMainProcess()
    {
        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "select id,Process_Type from process order by Process_Type ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["id"].ToString();
            VendorDet.Value = dtrow["Process_Type"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindPUOM(string UOMID)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        if (UOMID == "")
        {
            str = "SELECT id,Description Units From Conv_Unit where  Description in (select units from unit where MatType='B') and isnull(MvBlock,0) <> 1  order by Description";
        }
        else
        {
            str = "SELECT min(id) id ,Description Units From Conv_Unit where iunit='" + UOMID
                + "' and isnull(MvBlock,0) <> 1 and Description in (select units from unit where MatType='B') Group BY Description order by Description";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["id"].ToString();
            VendorDet.Value = dtrow["Units"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindQuality(string FID)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = " + FID + " GROUP BY QUALITY.QUALITY,QUALITY.ID Order by  QUALITY.QUALITY";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["QUALITY"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindCuttWidth(string FID, string QID)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = " Select width from FABRICWIDTH where Fabric =" + FID + " and Quality =" + QID + " order by width ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["width"].ToString();
            VendorDet.Value = dtrow["width"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindGrayWidth(string FID, string QID)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = " Select width from FABRICWIDTH where Fabric =" + FID + " and Quality =" + QID + " order by width ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["width"].ToString();
            VendorDet.Value = dtrow["width"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    //BreakUp
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupColour(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "SELECT DISTINCT COLOUR.NAME,COLOUR.ID FROM EXPORT_ORDER_DETAIL,COLOUR , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += " EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM(COLOUR.NAME)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled'";
        //  cmdstr += " export_order_detail.compcode='" + CompCode + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["NAME"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupPrint(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = "SELECT DISTINCT [PRINT].[PRINT],[PRINT].ID FROM EXPORT_ORDER_DETAIL,[PRINT] , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += "  EXPORT_ORDER_DETAIL.[PRINT] =[PRINT].ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM([PRINT].[PRINT])) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";
        //  cmdstr += " export_order_detail.compcode='" + CompCode + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["PRINT"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupCountry(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = " SELECT DISTINCT COUNTRY.COUNTRY,COUNTRY.ID FROM EXPORT_ORDER_DETAIL,COUNTRY , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += " EXPORT_ORDER_DETAIL.COUNTRY =COUNTRY.ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM(COUNTRY.COUNTRY)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["COUNTRY"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupPonumber(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = " SELECT DISTINCT PONUMBER FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += "  Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        cmdstr += "  LEN(RTRIM(PONUMBER)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";
        //  cmdstr += " export_order_detail.compcode='" + CompCode + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["PONUMBER"].ToString();
            VendorDet.Value = dtrow["PONUMBER"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupDESCRIPTION(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = " SELECT DISTINCT DESCRIPTION FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += "  Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        cmdstr += " LEN(RTRIM(DESCRIPTION)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' order by DESCRIPTION";
        //  cmdstr += " export_order_detail.compcode='" + CompCode + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["DESCRIPTION"].ToString();
            VendorDet.Value = dtrow["DESCRIPTION"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupEDP_NUMBER(string Key_Number, string SizeType)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        //cmdstr = " SELECT DISTINCT Export_order_detail.EDP_NUMBER FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        //cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        //cmdstr += "  Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        //cmdstr += " LEN(RTRIM(Export_order_detail.EDP_NUMBER)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";
        ////  cmdstr += " export_order_detail.compcode='" + CompCode + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";

        //cmdstr = "SELECT DISTINCT EOD.EDP_NUMBER +' ( ' + S.StyleNo + ' - # ' +  cast(SSD.FIRST_QUANTITY as varchar(10))   +')' EDP_NUMBER,EOD.EDP_NUMBER EDP_NUMBER1 FROM EXPORT_ORDER_DETAIL EOD ";
        cmdstr = "SELECT DISTINCT S.StyleNo , EOD.EDP_NUMBER +' (#' +  cast(SSD.FIRST_QUANTITY as varchar(10))   +') ' EDP_NUMBER,EOD.EDP_NUMBER EDP_NUMBER1  FROM EXPORT_ORDER_DETAIL EOD ";
        cmdstr += " left join  Style_size_delivery SSD  on ";
        cmdstr += " EOD.Key_number = SSD.Key_number";
        cmdstr += " And EOD.EDP_number = SSD.Edp_number ";
        cmdstr += " And EOD.CompCode = SSD.CompCode ";
        cmdstr += " Left join style S on EOD.Style=S.id";
        cmdstr += " WHERE      EOD.KEY_NUMBER ='" + Key_Number + "'  AND  LEN(RTRIM(EOD.EDP_NUMBER)) >0 And SSD.STATUS <> 'Cancelled' ";
        if (SizeType != "0")
            cmdstr += "  and SSD.SIZE_TYPE=" + SizeType + " ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["EDP_NUMBER1"].ToString();
            VendorDet.Value = dtrow["EDP_NUMBER"].ToString();
            VendorDet.Style = dtrow["StyleNo"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupStyle(string Key_Number, string SizeType)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = " SELECT S.id, ";
        cmdstr += " S.StyleNo Style1  FROM EXPORT_ORDER_DETAIL EOD ";
        cmdstr += " left join  Style_size_delivery SSD  on  EOD.Key_number = SSD.Key_number ";
        cmdstr += " And EOD.EDP_number = SSD.Edp_number  And EOD.CompCode = SSD.CompCode  ";
        cmdstr += " Left join style S on EOD.Style=S.id ";
        cmdstr += " WHERE      EOD.KEY_NUMBER ='" + Key_Number + "'  AND  LEN(RTRIM(EOD.EDP_NUMBER)) >0 And SSD.STATUS <> 'Cancelled' ";
        if (SizeType != "0")
            cmdstr += "  and SSD.SIZE_TYPE=" + SizeType + " ";
        cmdstr += " Group by S.id,S.StyleNo";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["id"].ToString();
            VendorDet.Value = dtrow["Style1"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindSizename(string Key_No)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        //  str = "Select id,size_type from SIZE_MA ";

        str = "Select id,size_type from SIZE_MA where id in(Select size_type from STYLE_SIZE_DELIVERY where KEY_NUMBER='" + Key_No + "')";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["id"].ToString();
            VendorDet.Value = dtrow["size_type"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static SizeBreakCal[] BindPO_Req_Rec(string ddl_Process, string StylefabAccID, string DDL_Fabric, string DDL_Print
        , string DDL_Color, string DDL_Quality, string KeyNumber)
    {
        List<SizeBreakCal> details = new List<SizeBreakCal>();
        try
        {
            string ProcessType = string.Empty;
            if (ddl_Process.Trim().ToUpper() != "--SELECT--")
            {
                ProcessType = (ddl_Process.Trim().ToUpper() == "PROCESS WITH FAB" ? "Process" : ddl_Process);
            }
            else
            {
                ProcessType = "";
            }


            string str1 = "Select S.STYLENO Style,EO.Style StyleID,P.NAME BUYER_NAME,EO.Buyer_Name BuyerID from export_Order EO	Left Join PTY_MT P on EO.BUYER_NAME=P.Id Left Join Style S on S.Id=EO.Style Where Key_Number='" + KeyNumber + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];
            string Style = dt.Rows[0]["style"].ToString();
            string Buyer = dt.Rows[0]["BUYER_NAME"].ToString();
            string StyleID = dt.Rows[0]["styleID"].ToString();
            string BuyerID = dt.Rows[0]["BuyerID"].ToString();

            string str = "Select round(sum(isnull(Ordered_Qty,0)),0) Ordered_Qty from req_fab where Style_Fab_id=" + StylefabAccID + " and isnull(Fabric,0)=" + DDL_Fabric + " and isnull([Print],0)=" + DDL_Print + " and isnull(colour,0)=" + DDL_Color + " and isnull(quality,0)=" + DDL_Quality + " and Process='" + ProcessType + "' ";
            str += "  Select round(sum(isnull(Totrecvd_qty,0)),0) Totrecvd_qty from po_fab where Style_Fab_id=" + StylefabAccID + " and isnull(Fabric,0)=" + DDL_Fabric + " and isnull([Print],0)=" + DDL_Print + " and isnull(colour,0)=" + DDL_Color + " and isnull(quality,0)=" + DDL_Quality + " and Process='" + ProcessType + "' ";
            str += "Select round(Sum(isnull(Recvd_qty,0)),0) Recvd_qty from grn_fab  where Style_Fab_id=" + StylefabAccID + "  and isnull(Fabric,0)=" + DDL_Fabric + " and isnull([Print],0)=" + DDL_Print + " and isnull(colour,0)=" + DDL_Color + " and isnull(quality,0)=" + DDL_Quality + "   and isnull(Buyer,0)=" + BuyerID + " and isnull(Style,0)=" + StyleID + " and Process='" + ProcessType + "'";
            str += "   select round(Sum(isnull(Consumption,0)),0) Consumption from Material_Requirement where Fab_Acc_Id=" + StylefabAccID + " and Type='F' and Fab_Acc_Process='" + ProcessType + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            SizeBreakCal Obj = new SizeBreakCal();
            Obj.LnkTotalReq = (ds.Tables[3].Rows[0]["Consumption"].ToString() == "" ? "0" : ds.Tables[3].Rows[0]["Consumption"].ToString());
            Obj.LnkReq_Raised = (ds.Tables[0].Rows[0]["Ordered_Qty"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["Ordered_Qty"].ToString());
            Obj.LnkPoQty = (ds.Tables[1].Rows[0]["Totrecvd_qty"].ToString() == "" ? "0" : ds.Tables[1].Rows[0]["Totrecvd_qty"].ToString());
            Obj.LnkRecQty = (ds.Tables[2].Rows[0]["Recvd_qty"].ToString() == "" ? "0" : ds.Tables[2].Rows[0]["Recvd_qty"].ToString());
            details.Add(Obj);

        }
        catch { }
        return details.ToArray();
    }
    public class SizeBreakCal
    {
        public string LnkTotalReq { get; set; }
        public string LnkReq_Raised { get; set; }
        public string LnkPoQty { get; set; }
        public string LnkRecQty { get; set; }
        public string LnkReq_Bal { get; set; }
        public string LnkPoBalance { get; set; }
        public string LnkMatBal { get; set; }

    }

    public static string SaveBreakUpData()
    {
        int ret = 0;
        string strCmd = "";
        try
        {

            // string strCmd = "sp_Insert_ConsBreakup   '" + Type + "','" + Style_Fab_Acc_ID + "','" + Key_Number + "','" + CompCode + "','" + Colors.TrimEnd(',') + "','" + Prints.TrimEnd(',') + "','" + Countries.TrimEnd(',') + "','" + PONumbers.TrimEnd(',') + "','" + EDPNumbers.TrimEnd(',') + "','" + ItemDescriptions.TrimEnd(',') + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strCmd);
            //if (ret != 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Record submitted successfully.');", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Some error occur try again...');", true);
            //}

        }
        catch
        {
        }
        return "0";
    }
    public class BreakupClass
    {
        public string Colors { get; set; }
        public string Prints { get; set; }
        public string Countries { get; set; }
        public string PONumbers { get; set; }
        public string EDPNumbers { get; set; }
        public string Value { get; set; }
        public string ItemDescriptions { get; set; }
        public string Style_Fab_Acc_ID { get; set; }
        public string Key_Number { get; set; }
        public string CompCode { get; set; }
        public string Type { get; set; }

    }
    public class CommonClass
    {
        public string Id { get; set; }
        public string Value { get; set; }
        public string Style { get; set; }
    }
    #endregion
    #region Bind Selected Break up
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSelBreakup[] BindSelectedBreakup(string StyleFabId)
    {

        List<CSelBreakup> details = new List<CSelBreakup>();
        DataTable dt = new DataTable();
        string str = "Select BreakType,BreakValue from ConsBreakup_F where Fab_ID = " + StyleFabId + "  order by BreakType ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CSelBreakup BreakDet = new CSelBreakup();
            BreakDet.BreakType = dtrow["BreakType"].ToString();
            BreakDet.BreakValue = dtrow["BreakValue"].ToString();
            details.Add(BreakDet);
        }

        return details.ToArray();
    }

    public class CSelBreakup
    {
        public string BreakType { get; set; }
        public string BreakValue { get; set; }


    }

    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckMainFabric(string KeyNumber, string fabric, string QUANTITY)
    {
        string ret = "0";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        string Query = "";
        Query = " Select Count(*) from Export_Order_Detail  where KEY_NUMBER ='" + KeyNumber + "' and fabric = " + fabric + " and QUALTITY =" + QUANTITY + " ";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).ToString();
        return ret;
    }

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string KeyNumber, string CompCode, string MatType, string CUserName,
        string UserName, string CompName, string StyleId)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string str = " Select isnull(MAX(Tran_No),0)+1 from Bom_Style_Fabric ";
                var Tran_No = SqlHelper.ExecuteScalar(trans, CommandType.Text, str);

                str = " Sp_CreateBomLog 'Before','" + CompName + "','" + UserName + "','" + CUserName + "','" + KeyNumber + "','" + MatType + "'," + Tran_No + ",'BOM' ";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                foreach (Grddata row in Grddata.ToList())
                {
                    if (row.RowColor == "2")
                    {
                        CalDelMethod(row.Style_Ref_id, row.Style_Fab_Acc_ID, MatType, KeyNumber, trans);
                        continue;
                    }
                    string StyleFabAccId = "0";
                    SqlParameter[] paramsToStore = new SqlParameter[51];
                    paramsToStore[0] = new SqlParameter("@FabricID", SqlDbType.NVarChar);
                    paramsToStore[0].Value = row.FabricID;

                    paramsToStore[1] = new SqlParameter("@Iunit", SqlDbType.NVarChar);
                    paramsToStore[1].Value = row.Iunit;

                    paramsToStore[2] = new SqlParameter("@PUnit", SqlDbType.NVarChar);
                    paramsToStore[2].Value = row.PUnit;

                    paramsToStore[3] = new SqlParameter("@DaysType", SqlDbType.NVarChar);
                    paramsToStore[3].Value = row.DaysType;

                    paramsToStore[4] = new SqlParameter("@PrintID", SqlDbType.NVarChar);
                    paramsToStore[4].Value = row.PrintID;

                    paramsToStore[5] = new SqlParameter("@ColorID", SqlDbType.NVarChar);
                    paramsToStore[5].Value = row.ColorID;

                    paramsToStore[6] = new SqlParameter("@Quality", SqlDbType.NVarChar);
                    paramsToStore[6].Value = row.Quality;

                    paramsToStore[7] = new SqlParameter("@WIDTH", SqlDbType.NVarChar);
                    paramsToStore[7].Value = row.WIDTH;

                    paramsToStore[8] = new SqlParameter("@GreyWIDTH", SqlDbType.NVarChar);
                    paramsToStore[8].Value = row.GreyWIDTH;

                    paramsToStore[9] = new SqlParameter("@fabric_type", SqlDbType.NVarChar);
                    paramsToStore[9].Value = row.fabric_type;

                    paramsToStore[10] = new SqlParameter("@purchase_type", SqlDbType.NVarChar);
                    paramsToStore[10].Value = row.purchase_type;

                    paramsToStore[11] = new SqlParameter("@required_for", SqlDbType.NVarChar);
                    paramsToStore[11].Value = row.required_for;

                    paramsToStore[12] = new SqlParameter("@Sample_avg", SqlDbType.NVarChar);
                    paramsToStore[12].Value = row.Sample_avg;

                    paramsToStore[13] = new SqlParameter("@revised_cutting_avg", SqlDbType.NVarChar);
                    paramsToStore[13].Value = row.revised_cutting_avg;

                    paramsToStore[14] = new SqlParameter("@Final_Avg", SqlDbType.NVarChar);
                    paramsToStore[14].Value = row.Final_Avg;

                    paramsToStore[15] = new SqlParameter("@Authorised_By", SqlDbType.NVarChar);
                    paramsToStore[15].Value = row.Authorised_By;

                    paramsToStore[16] = new SqlParameter("@Cutting_avg", SqlDbType.NVarChar);
                    paramsToStore[16].Value = row.Cutting_avg;

                    paramsToStore[17] = new SqlParameter("@Rate", SqlDbType.NVarChar);
                    paramsToStore[17].Value = row.Rate;

                    paramsToStore[18] = new SqlParameter("@Value", SqlDbType.NVarChar);
                    paramsToStore[18].Value = row.Value;

                    paramsToStore[19] = new SqlParameter("@PCD", SqlDbType.NVarChar);
                    paramsToStore[19].Value = row.PCD;

                    paramsToStore[20] = new SqlParameter("@FabricDays", SqlDbType.NVarChar);
                    paramsToStore[20].Value = row.FabricDays;

                    paramsToStore[21] = new SqlParameter("@RIH", SqlDbType.NVarChar);
                    paramsToStore[21].Value = row.RIH;

                    paramsToStore[22] = new SqlParameter("@LeadTime", SqlDbType.NVarChar);
                    paramsToStore[22].Value = 0;

                    paramsToStore[23] = new SqlParameter("@fabric_processed", SqlDbType.NVarChar);
                    paramsToStore[23].Value = (row.fabric_processed == "Grey" ? "0" : "1");

                    paramsToStore[24] = new SqlParameter("@Remark", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.Remark;

                    paramsToStore[25] = new SqlParameter("@ApprovalDate", SqlDbType.VarChar);
                    paramsToStore[25].Value = row.ApprovalDate;

                    paramsToStore[26] = new SqlParameter("@ApprovalReQuirement", SqlDbType.NVarChar);
                    paramsToStore[26].Value = row.ApprovalReQuirement;

                    paramsToStore[27] = new SqlParameter("@Type", SqlDbType.NVarChar);
                    paramsToStore[27].Value = MatType;

                    paramsToStore[28] = new SqlParameter("@Style_Ref_id", SqlDbType.NVarChar);
                    paramsToStore[28].Value = row.Style_Ref_id;

                    paramsToStore[29] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                    paramsToStore[29].Value = KeyNumber;

                    paramsToStore[30] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[30].Value = StyleId;

                    paramsToStore[31] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[31].Value = CompCode;

                    paramsToStore[32] = new SqlParameter("@RowID", SqlDbType.NVarChar);
                    paramsToStore[32].Value = row.RowID;

                    paramsToStore[33] = new SqlParameter("@PrintReq", SqlDbType.NVarChar);
                    paramsToStore[33].Value = row.PrintReq;

                    paramsToStore[34] = new SqlParameter("@ColorReq", SqlDbType.NVarChar);
                    paramsToStore[34].Value = row.ColorReq;

                    paramsToStore[35] = new SqlParameter("@SizeBreakup", SqlDbType.NVarChar);
                    paramsToStore[35].Value = row.SizeBreakup;

                    paramsToStore[36] = new SqlParameter("@FabaccBreakup", SqlDbType.NVarChar);
                    paramsToStore[36].Value = row.FabaccBreakup;

                    paramsToStore[37] = new SqlParameter("@Consumption", SqlDbType.NVarChar);
                    paramsToStore[37].Value = row.Consumption;

                    paramsToStore[38] = new SqlParameter("@ConsumptionOn", SqlDbType.NVarChar);
                    paramsToStore[38].Value = row.ConsumptionOn;

                    paramsToStore[39] = new SqlParameter("@Process", SqlDbType.NVarChar);
                    paramsToStore[39].Value = row.Process;

                    paramsToStore[40] = new SqlParameter("@CUserName", SqlDbType.NVarChar);
                    paramsToStore[40].Value = CUserName;

                    paramsToStore[41] = new SqlParameter("@SUserName", SqlDbType.NVarChar);
                    paramsToStore[41].Value = UserName;

                    paramsToStore[42] = new SqlParameter("@ComputrName", SqlDbType.NVarChar);
                    paramsToStore[42].Value = CompName;

                    paramsToStore[43] = new SqlParameter("@Update", SqlDbType.NVarChar);
                    paramsToStore[43].Value = row.Update;

                    paramsToStore[44] = new SqlParameter("@FFin_Width", SqlDbType.NVarChar);
                    paramsToStore[44].Value = row.FFin_Width;

                    paramsToStore[45] = new SqlParameter("@GSM_Start", SqlDbType.NVarChar);
                    paramsToStore[45].Value = row.GSM_Start;

                    paramsToStore[46] = new SqlParameter("@GSM_End", SqlDbType.NVarChar);
                    paramsToStore[46].Value = row.GSM_End;

                    paramsToStore[47] = new SqlParameter("@FabricContent", SqlDbType.NVarChar);
                    paramsToStore[47].Value = row.FabricContent;

                    paramsToStore[48] = new SqlParameter("@Lab_Test", SqlDbType.NVarChar);
                    paramsToStore[48].Value = row.Lab_Test;

                    paramsToStore[49] = new SqlParameter("@TexturedType", SqlDbType.NVarChar);
                    paramsToStore[49].Value = row.TexturedType;

                    paramsToStore[50] = new SqlParameter("@b_mrk_wst", SqlDbType.NVarChar);
                    paramsToStore[50].Value = row.b_mrk_wst;

                    StyleFabAccId = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_Sp_BomInsert", paramsToStore).ToString();

                    // Size Wise data

                    string SizeBreakup = row.SizeBreakup;
                    string Breakup = row.FabaccBreakup;

                    string SizeData = row.AllSizeData;
                    string[] ArrSize = SizeData.Split('@');

                    if (SizeData != "" && (SizeBreakup == "true" || SizeBreakup == "1"))
                    {
                        for (int i = 0; i < ArrSize.Length; i++)
                        {
                            string[] ArrFields = ArrSize[i].Split('~');
                            if (ArrSize[i] == "")
                                continue;


                            var Style_Id = ArrFields[0];
                            var TypeName = ArrFields[1];
                            var ArrSizeData = ArrFields[2].Split(',');

                            SqlParameter[] paramsToSize = new SqlParameter[23];

                            paramsToSize[0] = new SqlParameter("@CS1", SqlDbType.Decimal);
                            paramsToSize[0].Value = Math.Round(Convert.ToDecimal((ArrSizeData[1] == "" ? "0" : ArrSizeData[1])), 2);

                            paramsToSize[1] = new SqlParameter("@CS2", SqlDbType.Decimal);
                            paramsToSize[1].Value = Math.Round(Convert.ToDecimal((ArrSizeData[3] == "" ? "0" : ArrSizeData[3])), 2);

                            paramsToSize[2] = new SqlParameter("@CS3", SqlDbType.Decimal);
                            paramsToSize[2].Value = Math.Round(Convert.ToDecimal((ArrSizeData[5] == "" ? "0" : ArrSizeData[5])), 2);

                            paramsToSize[3] = new SqlParameter("@CS4", SqlDbType.Decimal);
                            paramsToSize[3].Value = Math.Round(Convert.ToDecimal((ArrSizeData[7] == "" ? "0" : ArrSizeData[7])), 2);

                            paramsToSize[4] = new SqlParameter("@CS5", SqlDbType.Decimal);
                            paramsToSize[4].Value = Math.Round(Convert.ToDecimal((ArrSizeData[9] == "" ? "0" : ArrSizeData[9])), 2);

                            paramsToSize[5] = new SqlParameter("@CS6", SqlDbType.Decimal);
                            paramsToSize[5].Value = Math.Round(Convert.ToDecimal((ArrSizeData[11] == "" ? "0" : ArrSizeData[11])), 2);

                            paramsToSize[6] = new SqlParameter("@CS7", SqlDbType.Decimal);
                            paramsToSize[6].Value = Math.Round(Convert.ToDecimal((ArrSizeData[13] == "" ? "0" : ArrSizeData[13])), 2);

                            paramsToSize[7] = new SqlParameter("@CS8", SqlDbType.Decimal);
                            paramsToSize[7].Value = Math.Round(Convert.ToDecimal((ArrSizeData[15] == "" ? "0" : ArrSizeData[15])), 2);

                            paramsToSize[8] = new SqlParameter("@CS9", SqlDbType.Decimal);
                            paramsToSize[8].Value = Math.Round(Convert.ToDecimal((ArrSizeData[17] == "" ? "0" : ArrSizeData[17])), 2);

                            paramsToSize[9] = new SqlParameter("@CS10", SqlDbType.Decimal);
                            paramsToSize[9].Value = Math.Round(Convert.ToDecimal((ArrSizeData[19] == "" ? "0" : ArrSizeData[19])), 2);

                            paramsToSize[10] = new SqlParameter("@CS11", SqlDbType.Decimal);
                            paramsToSize[10].Value = Math.Round(Convert.ToDecimal((ArrSizeData[21] == "" ? "0" : ArrSizeData[21])), 2);

                            paramsToSize[11] = new SqlParameter("@CS12", SqlDbType.Decimal);
                            paramsToSize[11].Value = Math.Round(Convert.ToDecimal((ArrSizeData[23] == "" ? "0" : ArrSizeData[23])), 2);

                            paramsToSize[12] = new SqlParameter("@CS13", SqlDbType.Decimal);
                            paramsToSize[12].Value = Math.Round(Convert.ToDecimal((ArrSizeData[25] == "" ? "0" : ArrSizeData[25])), 2);

                            paramsToSize[13] = new SqlParameter("@CS14", SqlDbType.Decimal);
                            paramsToSize[13].Value = Math.Round(Convert.ToDecimal((ArrSizeData[27] == "" ? "0" : ArrSizeData[27])), 2);

                            paramsToSize[14] = new SqlParameter("@CS15", SqlDbType.Decimal);
                            paramsToSize[14].Value = Math.Round(Convert.ToDecimal((ArrSizeData[29] == "" ? "0" : ArrSizeData[29])), 2);

                            paramsToSize[15] = new SqlParameter("@Style_Fab_Acc_ID", SqlDbType.Int);
                            paramsToSize[15].Value = Convert.ToInt64(StyleFabAccId);

                            paramsToSize[16] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                            paramsToSize[16].Value = CompCode;

                            paramsToSize[17] = new SqlParameter("@Size_Type", SqlDbType.NVarChar);
                            paramsToSize[17].Value = TypeName;

                            paramsToSize[18] = new SqlParameter("@Type", SqlDbType.NVarChar);
                            paramsToSize[18].Value = "F";

                            paramsToSize[19] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                            paramsToSize[19].Value = KeyNumber;

                            paramsToSize[20] = new SqlParameter("@SUserName", SqlDbType.NVarChar);
                            paramsToSize[20].Value = UserName;

                            paramsToSize[21] = new SqlParameter("@ComputrName", SqlDbType.NVarChar);
                            paramsToSize[21].Value = CompName;

                            paramsToSize[22] = new SqlParameter("@Style_Id", SqlDbType.NVarChar);
                            paramsToSize[22].Value = Style_Id;

                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertFab_SizeBreak", paramsToSize).ToString();
                        }
                    }
                    // Breakup 

                    string AllColorBreakup = row.AllColorBreakup;
                    string AllPrintBreakup = row.AllPrintBreakup;
                    string AllCountryBreakup = row.AllCountryBreakup;
                    string AllPONOBreakup = row.AllPONOBreakup;
                    string AllItemBreakup = row.AllItemBreakup;
                    string AllEDPNOBreakup = row.AllEDPNOBreakup;
                    string AllStyleBreakup = row.AllStyleBreakup;

                    if (Breakup == "Y" || Breakup == "1")
                    {
                        if (AllColorBreakup != "" || AllPrintBreakup != "" || AllCountryBreakup != "" || AllPONOBreakup != "" || AllItemBreakup != "" || AllEDPNOBreakup != "" || AllStyleBreakup != "")
                        {
                            string strCmd = "sp_Insert_ConsBreakup   'F','" + StyleFabAccId + "','" + KeyNumber + "','" + CompCode + "','" + AllColorBreakup.TrimEnd(',') + "',";
                            strCmd += "'" + AllPrintBreakup.TrimEnd(',') + "','" + AllCountryBreakup.TrimEnd(',') + "','" + AllPONOBreakup.TrimEnd(',') + "',";
                            strCmd += " '" + AllEDPNOBreakup.TrimEnd(',') + "','" + AllItemBreakup.TrimEnd(',') + "','" + UserName + "','" + CompName + "','" + AllStyleBreakup + "'";

                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strCmd).ToString();
                        }
                    }
                    //
                }

                str = " Sp_CreateBomLog 'After','" + CompName + "','" + UserName + "','" + CUserName + "','" + KeyNumber + "','" + MatType + "'," + Tran_No + ",'BOM' ";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                trans.Commit();
                conn.Close();
            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
            finally
            {
                string str = "Sp_Ol_GenrateMaterialRequirment '" + KeyNumber + "','F'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
        }
        return ret.ToString();
    }

    public class CFiles
    {
        public HttpContext context { get; set; }
    }
    public class Grddata
    {

        public string FabricID { get; set; }
        public string Iunit { get; set; }
        public string PUnit { get; set; }
        public string DaysType { get; set; }
        public string PrintID { get; set; }
        public string ColorID { get; set; }
        public string Quality { get; set; }
        public string WIDTH { get; set; }
        public string GreyWIDTH { get; set; }
        public string fabric_type { get; set; }
        public string purchase_type { get; set; }
        public string required_for { get; set; }
        public string Sample_avg { get; set; }
        public string revised_cutting_avg { get; set; }
        public string Final_Avg { get; set; }
        public string Authorised_By { get; set; }
        public string Cutting_avg { get; set; }
        public string Rate { get; set; }
        public string Value { get; set; }
        public string PCD { get; set; }
        public string FabricDays { get; set; }
        public string RIH { get; set; }
        public string fabric_processed { get; set; }
        public string Remark { get; set; }
        public string ApprovalDate { get; set; }
        public string ApprovalReQuirement { get; set; }
        public string Style_Ref_id { get; set; }
        public string RowID { get; set; }
        public string RowColor { get; set; }
        public string Style_Fab_Acc_ID { get; set; }
        public string PrintReq { get; set; }
        public string ColorReq { get; set; }
        public string SizeBreakup { get; set; }
        public string FabaccBreakup { get; set; }
        public string Consumption { get; set; }
        public string ConsumptionOn { get; set; }
        public string Process { get; set; }
        public string AllSizeData { get; set; }
        public string AllColorBreakup { get; set; }
        public string AllPrintBreakup { get; set; }
        public string AllCountryBreakup { get; set; }
        public string AllPONOBreakup { get; set; }
        public string AllItemBreakup { get; set; }
        public string AllEDPNOBreakup { get; set; }
        public string AllStyleBreakup { get; set; }
        public string Update { get; set; }
        public string FFin_Width { get; set; }
        public string GSM_Start { get; set; }
        public string GSM_End { get; set; }
        public string FabricContent { get; set; }
        public string Lab_Test { get; set; }
        public string TexturedType { get; set; }
        public string b_mrk_wst { get; set; }
    }

    #endregion
    #region Delete Method
    public static void CalDelMethod(string StyleRefID, string Style_Fab_acc_Id, string MatType, string Key_Number, SqlTransaction trans)
    {
        string ret = string.Empty;
        SqlParameter[] paramsToStore = new SqlParameter[4];
        paramsToStore[0] = new SqlParameter("@StyleRefID", SqlDbType.NVarChar);
        paramsToStore[0].Value = StyleRefID;

        paramsToStore[1] = new SqlParameter("@Type", SqlDbType.NVarChar);
        paramsToStore[1].Value = MatType;

        paramsToStore[2] = new SqlParameter("@Style_Fab_Acc_ID", SqlDbType.NVarChar);
        paramsToStore[2].Value = Style_Fab_acc_Id;

        paramsToStore[3] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[3].Value = Key_Number;

        ret = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_SP_DeleteBom", paramsToStore).ToString();
    }
    #endregion
    #region Bind Links  Total Required
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLinksQty[] GetLinksQty(string StyleFabId, string AccId, string TypeId, string SizeId, string ColourId, string MatType)
    {

        List<CLinksQty> details = new List<CLinksQty>();
        DataSet ds = new DataSet();
        string str = "Ol_SPGetaStyleDetail '" + StyleFabId + "','" + AccId + "','" + TypeId + "','" + SizeId + "','" + ColourId + "' ,'" + MatType + "' ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        CLinksQty BreakDet = new CLinksQty();

        BreakDet.ReqQty = (ds.Tables[3].Rows[0]["Consumption"].ToString() == "" ? "0" : ds.Tables[3].Rows[0]["Consumption"].ToString());
        BreakDet.RaisedQty = (ds.Tables[0].Rows[0]["Ordered_Qty"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["Ordered_Qty"].ToString());
        BreakDet.PoQty = (ds.Tables[1].Rows[0]["Totrecvd_qty"].ToString() == "" ? "0" : ds.Tables[1].Rows[0]["Totrecvd_qty"].ToString());
        BreakDet.RecQty = (ds.Tables[2].Rows[0]["Recvd_qty"].ToString() == "" ? "0" : ds.Tables[2].Rows[0]["Recvd_qty"].ToString());
        BreakDet.ReqBalance = ((float.Parse(BreakDet.ReqQty) - float.Parse(BreakDet.RaisedQty)) < 0 ? 0 : (float.Parse(BreakDet.ReqQty) - float.Parse(BreakDet.RaisedQty))).ToString();
        BreakDet.MatBalance = ((float.Parse(BreakDet.PoQty) - float.Parse(BreakDet.RecQty)) < 0 ? 0 : (float.Parse(BreakDet.PoQty) - float.Parse(BreakDet.RecQty))).ToString();
        BreakDet.POBalance = ((float.Parse(BreakDet.RaisedQty) - float.Parse(BreakDet.PoQty)) < 0 ? 0 : (float.Parse(BreakDet.RaisedQty) - float.Parse(BreakDet.PoQty))).ToString();

        details.Add(BreakDet);

        return details.ToArray();
    }

    public class CLinksQty
    {
        public string ReqQty { get; set; }
        public string RaisedQty { get; set; }
        public string PoQty { get; set; }
        public string RecQty { get; set; }
        public string ReqBalance { get; set; }
        public string MatBalance { get; set; }
        public string POBalance { get; set; }


    }

    #endregion
    #region Bind EXport Import Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportBuyer(string FilterText, string JKeyNumber, string type)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        string TypeStr = "";

        if (type == "Export")
        {
            TypeStr = " and EO.ShippedStatus = 0 ";
        }

        str = "Select P.Id,P.name Buyer from EXPORT_ORDER EO inner join PTY_MT P  on EO.BUYER_NAME=P.id";
        str += " where P.TYPE='Buyer' and EO.Job_Buyer='B' " + TypeStr + "  and P.name like '" + FilterText + "%' Group by  P.Id,P.name order by P.name";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Value = dtrow["Buyer"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind EXport Import Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportStyle(string AllBuyer, string FilterText, string JKeyNumber, string type)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";

        string TypeStr = "";

        if (type == "Export")
        {
            TypeStr = " and EO.ShippedStatus = 0 ";
        }

        str = "Select  S.Id,S.StyleNo from EXPORT_ORDER EO inner Join STYLE S on EO.Style=S.id ";
        str += " where  S.buyer in ( select item from dbo.split('" + AllBuyer + "',','))  " + TypeStr + "  And EO.Job_Buyer='B' and S.StyleNo like '" + FilterText + "%'";
        str += "  group by S.Id,S.StyleNo order by S.StyleNo";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Value = dtrow["StyleNo"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind EXport Import Key_ number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportKeyNo(string AllBuyer, string AllStyle, string FilterText, string JKeyNumber, string type)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();

        string TypeStr = "";

        if (type == "Export")
        {
            TypeStr = " and EO.ShippedStatus = 0 ";
        }

        string str = " Select  KEY_NUMBER Id,KEY_NUMBER from EXPORT_ORDER EO where BUYER_NAME in ( select item from dbo.split('" + AllBuyer + "',','))";
        str += " And Style in(select item from dbo.split('" + AllStyle + "',','))  " + TypeStr + "  and Job_Buyer='B' and KEY_NUMBER like '" + FilterText + "%' ";
        str += "   group by KEY_NUMBER  order by KEY_NUMBER";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Value = dtrow["KEY_NUMBER"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind EXport import Method
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportBOMOtherStyle(string StyleFabAccId, string StyleRefId, string KeyNos,
        string ImportExport, string CurrKeyNo, string CompCode, string FabId, string PrintId, string ColourId, string QualityId)
    {

        string Ret = "1";
        string str = " OL_SPExportBOM '" + StyleFabAccId + "','" + StyleRefId + "','" + KeyNos + "','F','" + ImportExport + "','" + CompCode + "','" + CurrKeyNo + "'";
        str += " ,'" + FabId + "','" + PrintId + "','" + ColourId + "','" + QualityId + "' ";

        Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return Ret;
    }
    #endregion
    #region Bind Imported Items Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindImportedGrid(string Key_number)
    {
        DataTable dt = new DataTable();

        string Query = "";

        Query = " OL_GetImportableData '" + Key_number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];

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
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";

        if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion

    [WebMethod]
    public static string AvgUpdateRequest(string KeyNumber, int Fab_Acc_ID, string Consumption, string Consumption_New)
    {
        General objGen = new General();
        string str = " if exists( Select cast(Consumption_New as varchar(50)) + ' Avg. Pending for Approval' ret  from ol_PendingTask where Fab_Acc_ID = " + Fab_Acc_ID + " and isnull(Status,'') = '' ) ";
        str += " begin ";
        str += "    update ol_PendingTask Set Consumption=" + Consumption + ",Consumption_New=" + Consumption_New + " where Fab_Acc_ID = " + Fab_Acc_ID + "  ";
        str += " End ";
        str += " Else ";
        str += " begin ";
        str += "     insert into ol_PendingTask(FromKeynumber,EnterBy,EnterDt,TaskID,Fab_Acc_ID,Consumption,Consumption_New) values('"
                    + KeyNumber + "','" + objGen.GetUserID() + "',getdate(),783," + Fab_Acc_ID + "," + Consumption + "," + Consumption_New + ") ";
        str += " End ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return "";
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetAvgUpdateRequest(int Fab_Acc_ID)
    {
        General objGen = new General();
        string ret = "";
        string str = " Select cast(Consumption_New as varchar(50)) + ' Avg. Pending for Approval' ret  from ol_PendingTask where Fab_Acc_ID = " + Fab_Acc_ID + " and TaskID = 783 and isnull(Status,'') = '' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            ret = row["ret"].ToString();
        }
        return ret;
    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindProcessList(string JStyle_Fab_Acc_ID)
    {
        DataTable dt = new DataTable();

        string str = "Select  PROCESS_TYPE,P.[Print],C.NAME Colour,PW.Width from PROCESS_WASTAGE PW ";
        str += " Left Join [Print] P on PW.[Print]=P.Id ";
        str += " Left Join COLOUR C on PW.COLOUR=C.Id ";
        str += " where STYLE_FAB_ACC_ID = '" + JStyle_Fab_Acc_ID + "'";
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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string RemoveImage(string PIStyle_Fab_ID)
    {
        string Ret = "1";

        string str = " Delete From Style_Fabric_PI Where Style_Fab_ID = " + PIStyle_Fab_ID + "";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return Ret;
    }
}
