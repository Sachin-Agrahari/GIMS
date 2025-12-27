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

public partial class ExportOrder_Entry_Order_Breakup_Order_ClosingEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string BuyerId = "";
        string StyleType = "";
        string Del_term = "";
        string SamePremises = "0";
        string Stylecategory = "";
        string Key_number = "";
        string StyleId = "";
        int ShortShip = 0;
        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();

        Key_number = Request.QueryString["KeyNo"].ToString();
        StyleId = Request.QueryString["StyleId"].ToString();

        BuyerId = Request.QueryString["BuyerId"].ToString();
        StyleType = Request.QueryString["StyleType"].ToString();
        Del_term = Request.QueryString["Del_term"].ToString();

        if (Request.QueryString["ShortShip"] != null)
        {
            ShortShip = 1;
        }

        int StatusUpdation = 0;

        GGWebService ggService = new GGWebService();
        DataTable dtt = new DataTable();
        dtt = ggService.GetPermissions("BUYERORDER SEARCH", Username);

        DataView DvPermission = dtt.DefaultView;
        DvPermission.RowFilter = "PermissionName = 'ADD BUYER ORDER' ";
        if (DvPermission.Count > 0)
        {
            StatusUpdation = 1;
        }

        DataTable dt = new DataTable();
        string str = "select Style_Category,Compcode from export_order where KEY_NUMBER ='" + Key_number + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            //if (dt.Rows[0]["CompCode"].ToString() == CompCode)
            SamePremises = "1";
            CompCode = dt.Rows[0]["CompCode"].ToString();
            Stylecategory = dt.Rows[0]["Style_Category"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','" + Factory + "','" + Username
            + "','" + Compname + "','" + Key_number + "','" + StyleId + "','" + dt.Rows[0]["Style_Category"].ToString() + "','" + BuyerId + "','" + StyleType
            + "','" + Del_term + "','" + SamePremises + "'," + StatusUpdation + "," + ShortShip + ");", true);


        if (!IsPostBack)
        {
        }
    }

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string KeyNo, string StyleId, int shortShip)
    {
        DataTable dt = null;
        //   string str = "";
        SqlParameter[] paramsToStore = new SqlParameter[4];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = KeyNo;

        paramsToStore[1] = new SqlParameter("@StyleId", SqlDbType.NVarChar);
        paramsToStore[1].Value = StyleId;

        paramsToStore[2] = new SqlParameter("@StyleType", SqlDbType.NVarChar);
        paramsToStore[2].Value = "";

        paramsToStore[3] = new SqlParameter("@shortShip", SqlDbType.NVarChar);
        paramsToStore[3].Value = shortShip;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_MainOrderbreakup", paramsToStore).Tables[0];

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
    #region Get Header Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeader[] GetHeaderDetail(string Key_Number, int Style, string StyleType)
    {

        List<CHeader> details = new List<CHeader>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            str = "SP_OLGetGHeaderDetail '" + Key_Number + "'," + Style + " ,'" + StyleType + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CHeader Common = new CHeader();
                Common.Buyer = dtrow["Buyer"].ToString();
                Common.Style = dtrow["Style"].ToString();
                Common.OrderQty = dtrow["Order_Qty"].ToString();
                Common.CurrencyType = dtrow["CurrencyType"].ToString();
                Common.TypeName = dtrow["TypeName"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    public class CHeader
    {
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string OrderQty { get; set; }
        public string CurrencyType { get; set; }
        public string TypeName { get; set; }
    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string CompCode, string Key_number, string StyleId, string Style_Category, string StyleType
        , string Company, string Factory, string Username, string Compname, string BuyerId, int ShortShip, string OrderQty

        )
    {
        int ret = 0;

        try
        {

            //if (Key_number != "")
            //{
            //    str = "Sp_CreateExportOrder_OldLog '" + Key_number + "','OrderBreakup','" + Username + "'";
            //    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);
            //}

            string str = "Sp_CreateExportOrder_OldLog '" + Key_number + "','Before','" + Username + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            foreach (Grddata row in Grddata.ToList())
            {
                string ShipDate = row.ShippedDate;
                //if (row.STATUS == "Un Shipped" || row.STATUS == "")
                //    continue;

                str = "Update STYLE_SIZE_DELIVERY  set Shipped_Status='" + row.STATUS + "',[STATUS]='" + row.STATUS + "',QC_Quantity='" + row.QCQuantity + "'";
                str += " ,shipped_mode='" + row.ShippedMode + "' ,Ship_Rate='" + row.ShippedRate + "' ,Curr_Rate='" + row.CurrRate + "'";
                if (ShortShip == 1)
                    str += " ,ShortShip_Status=1,ShortShip_User='" + Username + "',ShortShip_DTTM=getDate() ";
                if (ShipDate != "")
                {
                    str += " ,Shipped_Date='" + ShipDate + "' ";
                }
                str += " ,shipped_Quantity='" + row.ShippedQty + "' ";
                str += "   where EDP_NUMBER='" + row.EDPNo + "' and Compcode='" + CompCode + "'";

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
            }
            str = "Sp_CreateExportOrder_OldLog '" + Key_number + "','After','" + Username + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        }
        catch
        {
        }

        return ret.ToString();
    }

    public class Grddata
    {

        public string EDPNo { get; set; }
        public string PONo { get; set; }
        public string Country { get; set; }
        public string Desc { get; set; }
        public string Qty { get; set; }
        public string FabricID { get; set; }
        public string PrintID { get; set; }
        public string ColorID { get; set; }
        public string STYLE { get; set; }

        public string STATUS { get; set; }
        public string QCQuantity { get; set; }
        public string ShippedQty { get; set; }
        public string ShippedDate { get; set; }
        public string ShippedMode { get; set; }
        public string CurrRate { get; set; }
        public string ShippedRate { get; set; }


    }
    #endregion
}