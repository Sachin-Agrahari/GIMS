using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_BOM_Accessory_Default_Accessory_Default_New : System.Web.UI.Page
{
    #region Load Event
    string KeyNumber = string.Empty;
    string BuyerId = string.Empty;
    string StyleId = string.Empty;
    string FinId = string.Empty;
    string Segment = string.Empty;
    string CompCode = string.Empty;
    string MatType = string.Empty;
    string UserName = string.Empty;
    string CompName = string.Empty;
    string CUserName = string.Empty;
    string SamePremises = "1";
    string RepType = "0";

    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        // var client = new WebClient();
        //var response = client.DownloadString("http://192.168.41.19:93/api/Colour");
        //  getWebApi();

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
                string str = "Select P_Compcode,SEGMENTS from Export_ORder where key_Number = '" + KeyNumber + "' and P_Compcode ='" + CompCode + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    CompCode = dt.Rows[0][0].ToString();
                    Segment = dt.Rows[0][1].ToString();
                }
                else
                {
                    SamePremises = "0";
                }

                UserName = Session["LoginName"].ToString();
                CompName = Session["CookieConnection"].ToString() + "-" + Request.UserHostAddress;
            }

            DataTable dtt = new DataTable();
            int ImportPer = 0;
            int ExportPer = 0;
            int updateAvg = 1;
            dtt = ggService.GetPermissions("BUYERORDER SEARCH", UserName);
            DataView BOMPermission = new DataView();
            BOMPermission = dtt.DefaultView;
            BOMPermission.RowFilter = "PermissionName = 'Import' ";
            if (BOMPermission.Count > 0)
            {
                ImportPer = 1;
            }

            BOMPermission.RowFilter = "PermissionName = 'Export' ";
            if (BOMPermission.Count > 0)
            {
                ExportPer = 1;
            }

            BOMPermission.RowFilter = "PermissionName = 'UpdateAccAvg' ";
            if (BOMPermission.Count > 0)
            {
                updateAvg = 1;
            }

            CUserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);

            MatType = "A";
            var HApiURL = ConfigurationManager.AppSettings["ApiPort"].ToString();
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadJquery('" + KeyNumber + "','" + FinId + "','" + CompCode + "','" + MatType
                + "' ,'" + CUserName + "','" + UserName + "','" + CompName +
                "','" + BuyerId + "','" + StyleId + "' ,'" + ImportPer + "','" + ExportPer + "','" + SamePremises + "','" + RepType + "','"
                + updateAvg + "','" + HApiURL + "','" + Segment + "');", true);
        }
    }
    #endregion

    //public static object getWebApi()
    //{
    //    System.Net.WebClient client = new System.Net.WebClient();
    //    //client.Headers[HttpRequestHeader.ContentType] = "application/json";
    //    //client.BaseAddress = "ENDPOINT URL";
    //    string response = client.DownloadString("http://192.168.41.19:93/api/Colour");

    //    // Deserialise the response into a GUID
    //    return JsonConvert.DeserializeObject(response);
    //}

    #region Bind All Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGRidBOM(string Key_number, string Mat_Type, string Compcode, string MatID)
    {
        DataTable dt = new DataTable();

        SqlParameter[] paramsToStore = new SqlParameter[5];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = Key_number;

        paramsToStore[1] = new SqlParameter("@Type", SqlDbType.NVarChar);
        paramsToStore[1].Value = Mat_Type;

        paramsToStore[2] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[2].Value = Compcode;

        paramsToStore[3] = new SqlParameter("@UserName", SqlDbType.NVarChar);
        paramsToStore[3].Value = HttpContext.Current.Session["LoginName"].ToString();

        paramsToStore[4] = new SqlParameter("@MatID", SqlDbType.NVarChar);
        paramsToStore[4].Value = (MatID == "" ? "0" : MatID);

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

        //List<Dictionary<string, object>> dictionaries = new List<Dictionary<string, object>>();
        //foreach (DataRow row in dt.Rows)
        //{
        //    Dictionary<string, object> dictionary = Enumerable.Range(0, dt.Columns.Count)
        //        .ToDictionary(i => dt.Columns[i].ColumnName, i => row.ItemArray[i]);


        //    dictionaries.Add(dictionary);
        //}
        //return dictionaries;   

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
    public static CommonClass[] BindAccessory()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "Select Id,Accessory from Accessory where BudGroup != 'G'  order by Accessory";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Value = dtrow["Accessory"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindType(string AccId, string FilterVal)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        // if (FilterVal == "")

        str = "SELECT ID,Type From Type where ACCESSORY=" + AccId + " and isnull(typeBlock,0) != 1 ";
        str += " And ";
        str += "        (        ";
        str += "                        (Type.Accessory In (Select Id From Accessory Where mv_flt = 1) And Type.mv_flt = 1) ";
        str += "                        Or           ";
        str += "                        (Not Type.Accessory In (Select Id From Accessory Where mv_flt = 1) And Isnull(Type.mv_flt,0) = 0) ";
        str += "       ) ";
        str += "Order By Type";

        //else
        //    str = "SELECT ID,Type From Type where  ACCESSORY=" + AccId + "  and Type like '" + FilterVal + "%' Order By Type";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CommonClass VendorDet = new CommonClass();
        VendorDet.Id = "0";
        VendorDet.Value = "-Select-";
        details.Add(VendorDet);

        foreach (DataRow dtrow in dt.Rows)
        {
            VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["Type"].ToString();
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
        // if (FilterVal == "")
        str = "SELECT  NAME,ID FROM COLOUR where [name] is not null group by NAME,ID order by name";
        //else
        //    str = "SELECT NAME,ID FROM COLOUR where  [name]  like '" + FilterVal + "%'  group by NAME,ID order by name";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CommonClass VendorDet = new CommonClass();
        VendorDet.Id = "0";
        VendorDet.Value = "-Select-";
        details.Add(VendorDet);

        foreach (DataRow dtrow in dt.Rows)
        {
            VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["NAME"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinRequiredFor(string AccID)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();

        string str = "select  distinct job,code ID from Jobcode where Process_Type= 'Order' And Consumption = 1 order by [Job]";

        str = " Declare @ReqFor varchar(100)='', @DefReqFor varchar(100)='' ";
        str += " Select @ReqFor = isnull(Required_For,''),@DefReqFor = isnull(Def_required_For,'') from ACCESSORY where ID = " + AccID + " ";
        str += "  select  distinct job,code ID,@DefReqFor DefReqFor from Jobcode where Process_Type= 'Order' And Consumption = 1  ";
        str += "  and (CODE in (Select item from dbo.Split(@ReqFor,',')) OR @ReqFor = '') ";
        str += "  order by [Job] ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["job"].ToString();
            VendorDet.Style = dtrow["DefReqFor"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinUom(string AccId)
    {
        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "SELECT Units,ID,Deci_Allow From Unit where units in(select item from dbo.split(";
        str += "  (Select Validuom From Accessory Where ID = " + AccId + ") ,','))";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["Units"].ToString();
            VendorDet.Deci_Allow = dtrow["Deci_Allow"].ToString();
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
    public static CommonClass[] BindPUOM(string POunit, string AccId)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        //  str = "SELECT id,Description Units From Conv_Unit where iunit=" + POunit + " and isnull(MvBlock,0) <> 1  order by Description";


        str = "Select id,Description Units From Conv_unit Where Iunit = " + POunit + " ";
        str += " And Punit In (SELECT ID From Unit where units in( select item from dbo.split( ";
        str += " (Select Validuom From Accessory Where ID =" + AccId + ") ,','))) and isnull(MvBlock,0) <> 1 ";
        str += " Group by id,Description Order by Description ";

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
    public static CommonClass[] BindSize(string AccID, string Filtertext, string Filtervalue)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";

        if (Filtertext == "" && Filtervalue == "0")
            str = "select  id,SIZEs from SIZE1  where ACCESSORY ='" + AccID + "' and  Active=1";
        else
        {
            if (Filtervalue != "0")
                str = "select  id,SIZEs from SIZE1  where ACCESSORY ='" + AccID + "' and  (Active=1 OR id = " + Filtervalue + ")";
            else
            {
                str = " Update SIZE1 set Active=1 where  ACCESSORY ='" + AccID + "' and SIZEs like '" + Filtertext + "%' ";
                str += "select  id,SIZEs from SIZE1  where ACCESSORY ='" + AccID + "' and SIZEs like '" + Filtertext + "%' ";
            }
        }

        str += " And Isnull(SizeBlock,0) <> 1 ";
        str += " And (  ";
        str += "         (Size1.Accessory In (Select Id From Accessory Where mv_flts = 1) And Size1.mv_flts = 1)  ";
        str += "         Or  ";
        str += "         (Not Size1.Accessory In (Select Id From Accessory Where mv_flts = 1) And Isnull(Size1.mv_flts,0) = 0)  ";
        str += "     ) ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CommonClass VendorDet = new CommonClass();
        if (Filtertext == "")
        {
            VendorDet.Id = " ";
            if (Filtervalue == "1")
                VendorDet.Value = "-Select-";
            else
                VendorDet.Value = "";
            details.Add(VendorDet);
        }

        foreach (DataRow dtrow in dt.Rows)
        {
            VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["SIZEs"].ToString();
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
        string str = " Select width from FABRICWIDTH where Fabric =" + FID + " and Quality =" + QID + " ";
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
        string str = " Select width from FABRICWIDTH where Fabric =" + FID + " and Quality =" + QID + " ";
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
        cmdstr += " LEN(RTRIM(DESCRIPTION)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled'";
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
    public static CommonClass[] BindBreakupStore(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = " Select PM.NAME,PM.id ";
        cmdstr += " from Export_Order_Detail EOD   ";
        cmdstr += " 	left join Style_size_delivery SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
        cmdstr += " 	inner Join PTY_MT PM on PM.Id = EOD.Store ";
        cmdstr += " 	where SSD.STATUS <> 'Cancelled' and EOD.KEY_NUMBER = '" + Key_Number + "' ";
        cmdstr += " Group by PM.NAME,PM.id ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["id"].ToString();
            VendorDet.Value = dtrow["NAME"].ToString();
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

        //cmdstr = "SELECT DISTINCT EOD.EDP_NUMBER +' ( ' + S.StyleNo + ' - # ' +  cast(SSD.FIRST_QUANTITY as varchar(10))   +')' EDP_NUMBER,EOD.EDP_NUMBER EDP_NUMBER1  FROM EXPORT_ORDER_DETAIL EOD ";
        cmdstr = "SELECT DISTINCT S.StyleNo , EOD.EDP_NUMBER +' (#' +  cast(SSD.FIRST_QUANTITY as varchar(10))   +') ' EDP_NUMBER,EOD.EDP_NUMBER EDP_NUMBER1  FROM EXPORT_ORDER_DETAIL EOD ";
        cmdstr += " left join  Style_size_delivery SSD  on ";
        cmdstr += " EOD.Key_number = SSD.Key_number";
        cmdstr += " And EOD.EDP_number = SSD.Edp_number ";
        cmdstr += " And EOD.CompCode = SSD.CompCode ";
        cmdstr += " Left join style S on EOD.Style=S.id";
        cmdstr += " WHERE      EOD.KEY_NUMBER ='" + Key_Number + "'  AND  LEN(RTRIM(EOD.EDP_NUMBER)) >0 And SSD.STATUS <> 'Cancelled'   ";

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
    public static List<Dictionary<string, object>> GetThreadList(string KeyNumber, string ReqFor, int AccId)
    {
        DataTable dt = new DataTable();
        var ThreadType = "STITCHING";
        if (ReqFor == "93")
            ThreadType = "EMBROIDERY";
        //if (AccId == 9)
        //    ThreadType = "LACE";

        string str = "  Select ThreadType, SUM(ThreadAvg) ThreadAvg from ThreadCalDetails where TASrno = (Select MAX(TASrno) from ThreadCalMaster where KeyNumber = '" + KeyNumber
                + "' and ThreadType = '" + ThreadType + "')";
        if (AccId == 9)
            str += "  and ThreadType Like '%Lace%'";
        str += " Group by ThreadType";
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
        , string MatID, string Type, string Size, string Colour, string required_for
        , string purchase_type, string UserName, string FabAccID, string PUOM)
    {
        string str = "";

        str = "  if exists( Select * from tblrateRequest where Key_Number = '" + Key_Number + "' and StyleID =" + StyleID + " and MatType='A' ";
        str += "  and MatID =" + MatID + " and TypeID =" + Type + " and SizeID = " + Size + " and ColourID =" + Colour + " ";
        str += "   and required_for ='" + required_for + "' and Purchase_type ='" + purchase_type + "' and FabAccID ='" + FabAccID + "' and PUOM ='" + PUOM + "') ";
        str += " begin ";
        str += "  update tblrateRequest Set Rate=null where Key_Number = '" + Key_Number + "' and StyleID =" + StyleID + " and MatType='A' ";
        str += "  and MatID =" + MatID + " and TypeID =" + Type + " and SizeID = " + Size + " and ColourID =" + Colour + " ";
        str += "   and required_for ='" + required_for + "' and Purchase_type ='" + purchase_type + "' and FabAccID ='" + FabAccID + "' and PUOM ='" + PUOM + "'";
        str += " End ";
        str += " else ";
        str += " begin ";
        str += " insert into tblrateRequest(Compcode,Key_Number,StyleID,MatType,Style_Ref_id,MatID,TypeID,SizeID,ColourID, ";
        str += " required_for,purchase_type,RequestBy,RequestDTTM,FabAccID ,PUOM) ";
        str += "  values('" + CompCode + "','" + Key_Number + "'," + StyleID + ",'A'," + Style_Ref_id + "," + MatID
            + "," + Type + "," + Size + "," + Colour + ",'" + required_for + "','" + purchase_type + "','" + UserName + "',getdate()," + FabAccID + "," + PUOM + ") ";
        str += " End ";

        string ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ret;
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
        public string Deci_Allow { get; set; }
    }
    #endregion
    #region Bind Selected Break up
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSelBreakup[] BindSelectedBreakup(string StyleFabId)
    {

        List<CSelBreakup> details = new List<CSelBreakup>();
        DataTable dt = new DataTable();
        string str = "Select BreakType,BreakValue from ConsBreakup where Acc_id = " + StyleFabId + "  order by BreakType ";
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
    public static string AvgUpdateRequest(string KeyNumber, int Fab_Acc_ID, string Consumption, string Consumption_New)
    {
        General objGen = new General();
        string str = " if exists( Select cast(Consumption_New as varchar(50)) + ' Avg. Pending for Approval' ret  from ol_PendingTask where Fab_Acc_ID = " + Fab_Acc_ID + " and isnull(Status,'') = '' ) ";
        str += " begin ";
        str += " update ol_PendingTask Set Consumption=" + Consumption + ",Consumption_New=" + Consumption_New + " where Fab_Acc_ID = " + Fab_Acc_ID + "  ";
        str += " End ";
        str += " Else ";
        str += " begin ";
        str += " insert into ol_PendingTask(FromKeynumber,EnterBy,EnterDt,TaskID,Fab_Acc_ID,Consumption,Consumption_New) values('"
                + KeyNumber + "','" + objGen.GetUserID() + "',getdate(),784," + Fab_Acc_ID + "," + Consumption + "," + Consumption_New + ") ";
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
        string str = " Select cast(Consumption_New as varchar(50)) + ' Avg. Pending for Approval' ret  from ol_PendingTask where Fab_Acc_ID = " + Fab_Acc_ID + " and TaskID = 784 and isnull(Status,'') = '' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            ret = row["ret"].ToString();
        }
        return ret;
    }
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string KeyNumber, string CompCode, string MatType, string CUserName, string UserName, string CompName, string StyleId)
    {
        string ret = "0";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string str = " Select isnull(MAX(Tran_No),0)+1 from BOM_Style_Accessory ";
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
                    SqlParameter[] paramsToStore = new SqlParameter[48];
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
                    paramsToStore[7].Value = 0;

                    paramsToStore[8] = new SqlParameter("@GreyWIDTH", SqlDbType.NVarChar);
                    paramsToStore[8].Value = 0;

                    paramsToStore[9] = new SqlParameter("@fabric_type", SqlDbType.NVarChar);
                    paramsToStore[9].Value = row.fabric_type;

                    paramsToStore[10] = new SqlParameter("@purchase_type", SqlDbType.NVarChar);
                    paramsToStore[10].Value = row.purchase_type;

                    paramsToStore[11] = new SqlParameter("@required_for", SqlDbType.NVarChar);
                    paramsToStore[11].Value = row.required_for;

                    paramsToStore[12] = new SqlParameter("@Sample_avg", SqlDbType.NVarChar);
                    paramsToStore[12].Value = 0;

                    paramsToStore[13] = new SqlParameter("@revised_cutting_avg", SqlDbType.NVarChar);
                    paramsToStore[13].Value = 0;

                    paramsToStore[14] = new SqlParameter("@Final_Avg", SqlDbType.NVarChar);
                    paramsToStore[14].Value = row.Final_Avg;

                    paramsToStore[15] = new SqlParameter("@Authorised_By", SqlDbType.NVarChar);
                    paramsToStore[15].Value = 0;

                    paramsToStore[16] = new SqlParameter("@Cutting_avg", SqlDbType.NVarChar);
                    paramsToStore[16].Value = 0;

                    paramsToStore[17] = new SqlParameter("@Rate", SqlDbType.NVarChar);
                    paramsToStore[17].Value = row.Rate;

                    paramsToStore[18] = new SqlParameter("@Value", SqlDbType.NVarChar);
                    paramsToStore[18].Value = 0;

                    paramsToStore[19] = new SqlParameter("@PCD", SqlDbType.NVarChar);
                    paramsToStore[19].Value = "";

                    paramsToStore[20] = new SqlParameter("@FabricDays", SqlDbType.NVarChar);
                    paramsToStore[20].Value = row.FabricDays;

                    paramsToStore[21] = new SqlParameter("@RIH", SqlDbType.NVarChar);
                    paramsToStore[21].Value = row.RIH;

                    paramsToStore[22] = new SqlParameter("@LeadTime", SqlDbType.NVarChar);
                    paramsToStore[22].Value = 0;

                    paramsToStore[23] = new SqlParameter("@fabric_processed", SqlDbType.NVarChar);
                    paramsToStore[23].Value = (row.fabric_processed == "Grey" ? '1' : '0');

                    paramsToStore[24] = new SqlParameter("@Remark", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.Remark;

                    paramsToStore[25] = new SqlParameter("@ApprovalDate", SqlDbType.NVarChar);
                    paramsToStore[25].Value = "";

                    paramsToStore[26] = new SqlParameter("@ApprovalReQuirement", SqlDbType.NVarChar);
                    paramsToStore[26].Value = "";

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
                    paramsToStore[33].Value = 0;

                    paramsToStore[34] = new SqlParameter("@ColorReq", SqlDbType.NVarChar);
                    paramsToStore[34].Value = row.ColorReq;

                    paramsToStore[35] = new SqlParameter("@SizeBreakup", SqlDbType.NVarChar);
                    paramsToStore[35].Value = (row.SizeBreakup == null ? "0" : row.SizeBreakup);

                    paramsToStore[36] = new SqlParameter("@FabaccBreakup", SqlDbType.NVarChar);
                    paramsToStore[36].Value = (row.FabaccBreakup == "1" ? "Y" : "N");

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

                    paramsToStore[43] = new SqlParameter("@ProcessType", SqlDbType.NVarChar);
                    paramsToStore[43].Value = row.ProcessType;

                    paramsToStore[44] = new SqlParameter("@ThreadType", SqlDbType.NVarChar);
                    paramsToStore[44].Value = row.ThreadType;

                    paramsToStore[45] = new SqlParameter("@Update", SqlDbType.NVarChar);
                    paramsToStore[45].Value = row.Update;

                    paramsToStore[46] = new SqlParameter("@ThreadTypeTag", SqlDbType.NVarChar);
                    paramsToStore[46].Value = row.ThreadTypeTag;

                    paramsToStore[47] = new SqlParameter("@TaggedAvg", SqlDbType.NVarChar);
                    paramsToStore[47].Value = row.TaggedAvg == "" ? "0" : row.TaggedAvg;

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

                            if (ArrSizeData[0] != "0" || ArrSizeData[2] != "0" || ArrSizeData[4] != "0" || ArrSizeData[6] != "0" || ArrSizeData[8] != "0" ||
                                ArrSizeData[10] != "0" || ArrSizeData[12] != "0" || ArrSizeData[14] != "0" || ArrSizeData[16] != "0" || ArrSizeData[18] != "0" ||
                                 ArrSizeData[20] != "0" || ArrSizeData[22] != "0" || ArrSizeData[24] != "0" || ArrSizeData[26] != "0" || ArrSizeData[28] != "0")
                            {
                                SqlParameter[] paramsSize = new SqlParameter[39];

                                paramsSize[0] = new SqlParameter("@CS1", SqlDbType.Decimal);
                                paramsSize[0].Value = ArrSizeData[1];

                                paramsSize[1] = new SqlParameter("@CS2", SqlDbType.Decimal);
                                paramsSize[1].Value = ArrSizeData[3];

                                paramsSize[2] = new SqlParameter("@CS3", SqlDbType.Decimal);
                                paramsSize[2].Value = ArrSizeData[5];

                                paramsSize[3] = new SqlParameter("@CS4", SqlDbType.Decimal);
                                paramsSize[3].Value = ArrSizeData[7];

                                paramsSize[4] = new SqlParameter("@CS5", SqlDbType.Decimal);
                                paramsSize[4].Value = ArrSizeData[9];

                                paramsSize[5] = new SqlParameter("@CS6", SqlDbType.Decimal);
                                paramsSize[5].Value = ArrSizeData[11];

                                paramsSize[6] = new SqlParameter("@CS7", SqlDbType.Decimal);
                                paramsSize[6].Value = ArrSizeData[13];

                                paramsSize[7] = new SqlParameter("@CS8", SqlDbType.Decimal);
                                paramsSize[7].Value = ArrSizeData[15];

                                paramsSize[8] = new SqlParameter("@CS9", SqlDbType.Decimal);
                                paramsSize[8].Value = ArrSizeData[17];

                                paramsSize[9] = new SqlParameter("@CS10", SqlDbType.Decimal);
                                paramsSize[9].Value = ArrSizeData[19];

                                paramsSize[10] = new SqlParameter("@CS11", SqlDbType.Decimal);
                                paramsSize[10].Value = ArrSizeData[21];

                                paramsSize[11] = new SqlParameter("@CS12", SqlDbType.Decimal);
                                paramsSize[11].Value = ArrSizeData[23];

                                paramsSize[12] = new SqlParameter("@CS13", SqlDbType.Decimal);
                                paramsSize[12].Value = ArrSizeData[25];

                                paramsSize[13] = new SqlParameter("@CS14", SqlDbType.Decimal);
                                paramsSize[13].Value = ArrSizeData[27];

                                paramsSize[14] = new SqlParameter("@CS15", SqlDbType.Decimal);
                                paramsSize[14].Value = ArrSizeData[29];

                                paramsSize[15] = new SqlParameter("@Style_Fab_Acc_ID", SqlDbType.Int);
                                paramsSize[15].Value = StyleFabAccId;

                                paramsSize[16] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                                paramsSize[16].Value = CompCode;

                                paramsSize[17] = new SqlParameter("@Size_Type", SqlDbType.NVarChar);
                                paramsSize[17].Value = TypeName;

                                paramsSize[18] = new SqlParameter("@Type", SqlDbType.NVarChar);
                                paramsSize[18].Value = "A";

                                paramsSize[19] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                                paramsSize[19].Value = KeyNumber;

                                paramsSize[20] = new SqlParameter("@S1", SqlDbType.Decimal);
                                paramsSize[20].Value = (ArrSizeData[0].Trim() == "" ? "0" : ArrSizeData[0]);

                                paramsSize[21] = new SqlParameter("@S2", SqlDbType.Decimal);
                                paramsSize[21].Value = (ArrSizeData[2].Trim() == "" ? "0" : ArrSizeData[2]);

                                paramsSize[22] = new SqlParameter("@S3", SqlDbType.Decimal);
                                paramsSize[22].Value = (ArrSizeData[4].Trim() == "" ? "0" : ArrSizeData[4]);

                                paramsSize[23] = new SqlParameter("@S4", SqlDbType.Decimal);
                                paramsSize[23].Value = (ArrSizeData[6].Trim() == "" ? "0" : ArrSizeData[6]);

                                paramsSize[24] = new SqlParameter("@S5", SqlDbType.Decimal);
                                paramsSize[24].Value = (ArrSizeData[8].Trim() == "" ? "0" : ArrSizeData[8]);

                                paramsSize[25] = new SqlParameter("@S6", SqlDbType.Decimal);
                                paramsSize[25].Value = (ArrSizeData[10].Trim() == "" ? "0" : ArrSizeData[10]);

                                paramsSize[26] = new SqlParameter("@S7", SqlDbType.Decimal);
                                paramsSize[26].Value = (ArrSizeData[12].Trim() == "" ? "0" : ArrSizeData[12]);

                                paramsSize[27] = new SqlParameter("@S8", SqlDbType.Decimal);
                                paramsSize[27].Value = (ArrSizeData[14].Trim() == "" ? "0" : ArrSizeData[14]);

                                paramsSize[28] = new SqlParameter("@S9", SqlDbType.Decimal);
                                paramsSize[28].Value = (ArrSizeData[16].Trim() == "" ? "0" : ArrSizeData[16]);

                                paramsSize[29] = new SqlParameter("@S10", SqlDbType.Decimal);
                                paramsSize[29].Value = (ArrSizeData[18].Trim() == "" ? "0" : ArrSizeData[18]);

                                paramsSize[30] = new SqlParameter("@S11", SqlDbType.Decimal);
                                paramsSize[30].Value = (ArrSizeData[20].Trim() == "" ? "0" : ArrSizeData[20]);

                                paramsSize[31] = new SqlParameter("@S12", SqlDbType.Decimal);
                                paramsSize[31].Value = (ArrSizeData[22].Trim() == "" ? "0" : ArrSizeData[22]);

                                paramsSize[32] = new SqlParameter("@S13", SqlDbType.Decimal);
                                paramsSize[32].Value = (ArrSizeData[24].Trim() == "" ? "0" : ArrSizeData[24]);

                                paramsSize[33] = new SqlParameter("@S14", SqlDbType.Decimal);
                                paramsSize[33].Value = (ArrSizeData[26].Trim() == "" ? "0" : ArrSizeData[26]);

                                paramsSize[34] = new SqlParameter("@S15", SqlDbType.Decimal);
                                paramsSize[34].Value = (ArrSizeData[28].Trim() == "" ? "0" : ArrSizeData[28]);

                                paramsSize[35] = new SqlParameter("@AccID", SqlDbType.Decimal);
                                paramsSize[35].Value = row.FabricID;

                                paramsSize[36] = new SqlParameter("@SUserName", SqlDbType.VarChar);
                                paramsSize[36].Value = UserName;

                                paramsSize[37] = new SqlParameter("@ComputrName", SqlDbType.VarChar);
                                paramsSize[37].Value = CompName;

                                paramsSize[38] = new SqlParameter("@Style_Id", SqlDbType.VarChar);
                                paramsSize[38].Value = Style_Id;

                                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertAcc_SizeBreak", paramsSize).ToString();
                            }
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
                    string AllStoreBreakup = row.AllStoreBreakup;

                    if (Breakup == "Y" || Breakup == "1")
                    {
                        AllColorBreakup = (AllColorBreakup == "False" ? "" : AllColorBreakup);
                        AllPrintBreakup = (AllPrintBreakup == "False" ? "" : AllPrintBreakup);
                        AllCountryBreakup = (AllCountryBreakup == "False" ? "" : AllCountryBreakup);
                        AllPONOBreakup = (AllPONOBreakup == "False" ? "" : AllPONOBreakup);
                        AllItemBreakup = (AllItemBreakup == "False" ? "" : AllItemBreakup);
                        AllEDPNOBreakup = (AllEDPNOBreakup == "False" ? "" : AllEDPNOBreakup);
                        AllStyleBreakup = (AllStyleBreakup == "False" ? "" : AllStyleBreakup);
                        AllStoreBreakup = (AllStoreBreakup == "False" ? "" : AllStoreBreakup);

                        if (AllColorBreakup != "" || AllPrintBreakup != "" || AllCountryBreakup != "" || AllPONOBreakup != "" || AllItemBreakup != ""
                            || AllEDPNOBreakup != "" || AllStyleBreakup != "" || AllStoreBreakup != "")
                        {
                            string strCmd = "sp_Insert_ConsBreakup   'A','" + StyleFabAccId + "','" + KeyNumber + "','" + CompCode + "','" + AllColorBreakup.TrimEnd(',') + "',";
                            strCmd += "'" + AllPrintBreakup.TrimEnd(',') + "','" + AllCountryBreakup.TrimEnd(',') + "','" + AllPONOBreakup.TrimEnd(',') + "',";
                            strCmd += " '" + AllEDPNOBreakup.TrimEnd(',') + "','" + AllItemBreakup.TrimEnd(',') + "','" + UserName + "','" + CompName + "','" + AllStyleBreakup + "','" + AllStoreBreakup + "'";
                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strCmd).ToString();
                        }
                    }
                }

                str = " Sp_CreateBomLog 'After','" + CompName + "','" + UserName + "','" + CUserName + "','" + KeyNumber + "','" + MatType + "'," + Tran_No + ",'BOM' ";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                trans.Commit();
                conn.Close();


                str = " Sp_UpdateIssue_Acc '" + KeyNumber + "'  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
            finally
            {
                string str = "Sp_Ol_GenrateMaterialRequirment '" + KeyNumber + "','A'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = " update tblrateRequest Set Style_Ref_id = (Select Style_Ref_Id from Style_Ref_Key_Tag where Key_Number =  '" + KeyNumber + "') where Style_Ref_id = 0 and Key_Number =  '" + KeyNumber + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = " update R Set R.FabAccID = S.Id from tblrateRequest R ";
                str += "     left join Style_Accessory S on R.Style_Ref_id = S.Style_Ref_id and R.MatID = S.accessory and R.TypeID = S.type and R.SizeID = S.size_1  ";
                str += "     and R.ColourID = S.Colour and R.required_for = S.required_for and R.PUOm = S.punit ";
                str += " where Key_Number = '" + KeyNumber + "' and  isnull(R.FabAccID,0) = 0 and R.rate is null ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }
        }
        return ret.ToString();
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
        public string Style_Fab_Acc_ID { get; set; }
        public string RowID { get; set; }
        public string PrintReq { get; set; }
        public string ColorReq { get; set; }
        public string SizeBreakup { get; set; }
        public string RowColor { get; set; }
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
        public string AllStoreBreakup { get; set; }
        public string ProcessType { get; set; }
        public string ThreadType { get; set; }
        public string Update { get; set; }
        public string ThreadTypeTag { get; set; }
        public string TaggedAvg { get; set; }
    }
    #endregion

    #region Bind Links  Total Required
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLinksQty[] GetLinksQty(string StyleFabId, string AccId, string TypeId, string SizeId, string ColourId, string MatType)
    {

        List<CLinksQty> details = new List<CLinksQty>();
        DataSet ds = new DataSet();
        //string str = "Ol_SPGetaStyleDetail '" + StyleFabId + "','" + AccId + "','" + TypeId + "','" + SizeId + "','" + ColourId + "' ,'" + MatType + "' ";
        string str = "Ol_SPGetaStyleDetail '" + StyleFabId + "','0','0','0','0' ,'" + MatType + "' ";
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
    #region Delete method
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
    #region Bind Export ImportBuyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportBuyer(string FilterText)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";
        str = "Select P.Id,P.name Buyer from EXPORT_ORDER EO inner join PTY_MT P  on EO.BUYER_NAME=P.id";
        str += " where P.TYPE='Buyer' and EO.Job_Buyer='B' and P.name like '" + FilterText + "%' Group by  P.Id,P.name order by P.name";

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
    #region Bind Export Import Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportStyle(string AllBuyer, string FilterText)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "";

        str = "Select  S.Id,S.StyleNo from EXPORT_ORDER EO inner Join STYLE S on EO.Style=S.id ";
        str += " where S.buyer in ( select item from dbo.split('" + AllBuyer + "',',')) And EO.Job_Buyer='B' and S.StyleNo like '" + FilterText + "%'";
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
    #region Bind Export Import Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindExportKeyNo(string AllBuyer, string AllStyle, string FilterText)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();

        string str = " Select  KEY_NUMBER Id,KEY_NUMBER from EXPORT_ORDER where BUYER_NAME in ( select item from dbo.split('" + AllBuyer + "',','))";
        str += " And Style in(select item from dbo.split('" + AllStyle + "',',')) and Job_Buyer='B' and KEY_NUMBER like '" + FilterText + "%' ";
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
    #region Bind Export Import Method
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportBOMOtherStyle(string StyleFabAccId, string StyleRefId, string KeyNos, string ImportExport, string CurrKeyNo, string CompCode)
    {

        string Ret = "1";
        string str = " OL_SPExportBOM '" + StyleFabAccId + "','" + StyleRefId + "','" + KeyNos + "','A','" + ImportExport + "','" + CompCode + "','" + CurrKeyNo + "'";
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

        Query = " OL_GetImportableData '" + Key_number + "','A'";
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
    #region Bind Process
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BinProcessType()
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "Select ID,Process_type from Process order by  Process_type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Value = dtrow["Process_type"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetFIXRate(string Accessory, string Type, string Size, string Colour, string UOM, string PurchaseType)
    {
        string Ret = "0";
        string str = "  Select top 1 Rate  from PO_Rate_Acc  P Left Join conv_unit C on C.Punit = P.UOM where   ToDate is null  and Accessory = " + Accessory + " and [Type] = " + Type + " and  C.id = " + UOM + "  and  import = " + PurchaseType + "";
        // and  Size = " + Size             + " and Colour = " + Colour + " 
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Ret = dt.Rows[0][0].ToString();
        return Ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetMaxAvg(string Accessory)
    {
        string Ret = "0";
        string str = " Select Case When isnull(maxavg,0) = 0 Then 10000 Else isnull(maxavg,0) End maxAvg From Accessory Where ID = " + Accessory + "";
        // and  Size = " + Size             + " and Colour = " + Colour + " 
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Ret = dt.Rows[0][0].ToString();
        return Ret;
    }

}