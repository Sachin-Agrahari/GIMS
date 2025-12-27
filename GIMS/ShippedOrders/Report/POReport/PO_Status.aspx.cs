using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_POReport_PO_Status : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
        , PurchaseType = "2", compname = "", UserId = "0", MatType = "F", Style = "0", KeyNo = "", Buyer = "0"
        , UserGroupPremises = "", UserProfile = "", ReportType = "0";

        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();
            LoginUserName = Environment.UserName;

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();
            UserProfile = Session["UserProfile"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
        }

        if (Request.QueryString["PurchaseType"] != null)
            PurchaseType = Request.QueryString["PurchaseType"].ToString();

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();

        if (Request.QueryString["Style"] != null)
            Style = Request.QueryString["Style"].ToString();

        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        if (Request.QueryString["Buyer"] != null)
            Buyer = Request.QueryString["Buyer"].ToString();

        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname
            + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType
            + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "' ,'" + Style + "','" + KeyNo + "','" + Buyer
            + "','" + UserGroupPremises + "','" + UserProfile + "','" + ReportType + "');", true);


    }

    #region Bind:Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises(string Compcode, string UserGroupPremises)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            if (UserGroupPremises != null && UserGroupPremises != "")
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
            else
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";


            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["Id"].ToString();
                    user.DataValue = dtrow["PREMISES"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, int ReportType)
    {
        List<CCommon> details = new List<CCommon>();
        DataTable dt = new DataTable();
        string str = "";
        if (ReportType == 0)
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Value = "";// Premises;

            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            paramsToStore[2].Value = FDate;

            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = TDate;

            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(DelExfact);

            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(Status);

            //string StrArr = "";
            //for (int i = 0; i < paramsToStore.Length; i++)
            //{
            //    if (paramsToStore[i].SqlDbType == SqlDbType.Float || paramsToStore[i].SqlDbType == SqlDbType.Int)
            //        StrArr += paramsToStore[i].SqlValue + ",";
            //    else
            //        StrArr += "'" + paramsToStore[i].SqlValue + "',";
            //}
            //StrArr = "OL_SPBindInv_Report " + StrArr;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant_ForWeb", paramsToStore).Tables[0];
        }
        else if (ReportType == 1 || ReportType == 3)
        {
            if (Convert.ToInt32(BuyerMerchant) == 0)
            {
                if (ReportType == 1)
                {
                    str = "Select P.Id,P.alias Buyer from Grn_Fab G  ";
                    str += " Left Join Pty_mt P	On G.Buyer=P.id where P.TYPE='Buyer' Group by P.Id,P.alias Order By 2 ";
                }
                else if (ReportType == 3)
                {
                    str = "Select P.Id,P.alias Buyer from Grn_Acc G ";
                    str += " Left Join Pty_mt  P  On G.Buyer=P.id   where P.TYPE='Buyer'  Group by P.Id,P.alias	Order By 2 ";
                }

            }
            else
            {
                str = "Select Distinct UR.id,UR.[User] as 'Marchant' from EXPORT_ORDER EO ";
                str += " Inner Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER=SSD.KEY_NUMBER ";
                str += " Left Join USER_RIGHT UR on  UR.id=EO.MERCHANDISER ";
                str += "	WHERE  EO.KEY_NUMBER Not Like 'SO%' and EO.KEY_NUMBER Not Like 'DO%' ";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else if (ReportType == 2 || ReportType == 4)
        {
            if (Convert.ToInt32(BuyerMerchant) == 0)
            {
                if (ReportType == 2)
                {
                    str = "Select P.Id,P.alias Buyer from Issuef G ";
                    str += " Left Join Pty_mt	 P	On G.Buyer=P.id where P.TYPE='Buyer' Group by P.Id,P.alias	Order By 2 ";
                }
                else if (ReportType == 4)
                {
                    str = "Select P.Id,P.alias Buyer from IssueA G ";
                    str += " Left Join Pty_mt  P	On G.Buyer=P.id  where P.TYPE='Buyer' Group by P.Id,P.alias	Order By 2 ";
                }
            }
            else
            {
                str = "Select Distinct UR.id,UR.[User] as 'Marchant' from EXPORT_ORDER EO ";
                str += " Inner Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER=SSD.KEY_NUMBER ";
                str += " Left Join USER_RIGHT UR on  UR.id=EO.MERCHANDISER ";
                str += "	WHERE  EO.KEY_NUMBER Not Like 'SO%' and EO.KEY_NUMBER Not Like 'DO%' ";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon user = new CCommon();

            user.DataId = dtrow["Id"].ToString();

            if (Convert.ToInt32(BuyerMerchant) == 0)
                user.DataValue = dtrow["Buyer"].ToString();
            else
                user.DataValue = dtrow["Marchant"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }

    public static DataTable GetBuyerwiseDtls_DropDown(string BuyerMerchant, string LoginUser, string Compcode, string DelExfact, string Status, string FDate, string TDate)
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";
        // compcode='" + Compcode + "'  and
        if (BuyerMerchant == "0")
        {
            strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where  Merchant like '" + LoginUser + "%'  and ";
        }
        else
        {
            strget = "SELECT distinct Merchant as Marchant from tbl_BuyerWisePerformance where  Merchant like '" + LoginUser + "%' and ";

        }
        if (DelExfact == "0")
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + TDate + "')) ";
            if (Status == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD)) >=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FDate + "')) ";
            }
        }
        else
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + TDate + "')) ";
            if (Status == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date)) >= DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FDate + "')) ";
            }
        }
        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }

    #endregion
    #region Bind:Brand
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBrand(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();


        string str = "Select id,Brand  from Brand where buyer=" + BuyerId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["brand"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        if (ReportType == 0)
        {
            SqlParameter[] paramsToStore = new SqlParameter[8];
            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Value = "";// Premises;

            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            paramsToStore[2].Value = Convert.ToDateTime(FDate).AddYears(-1);

            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(TDate).AddYears(1);

            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(DelExfact);

            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(Status);

            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);

            paramsToStore[6].Value = BuyerId;

            paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
            paramsToStore[7].Value = Convert.ToInt32(Brand == "" ? "0" : Brand);


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise_ForWeb", paramsToStore).Tables[0];
        }
        else if (ReportType == 1)
        {
            string str = "select Distinct S.id,S.StyleNo from GRN_Fab G Left Join Style S on G.Style=S.id where G.Buyer=" + BuyerId + "";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else if (ReportType == 2)
        {
            string str = "select Distinct S.id,S.StyleNo from IssueF G Left Join Style S on G.Style=S.id where G.Buyer=" + BuyerId + "";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else if (ReportType == 3)
        {
            string str = "select Distinct S.id,S.StyleNo from Grn_Acc G Left Join Style S on G.Style=S.id where G.Buyer=" + BuyerId + "";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }

        else if (ReportType == 4)
        {
            string str = "select Distinct S.id,S.StyleNo from IssueA G Left Join Style S on G.Style=S.id where G.Buyer=" + BuyerId + "";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }


        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["StyleNo"].ToString();
            details.Add(Style);
        }


        return details.ToArray();
    }
    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPUOM()
    {
        List<CCommon> details = new List<CCommon>();
        DataTable dt = new DataTable();
        string str = "";

        str = "SELECT Units,ID From Unit where  MatType='B' Order By Units";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon ConvUnit = new CCommon();
            ConvUnit.DataId = dtrow["id"].ToString();
            ConvUnit.DataValue = dtrow["Units"].ToString();
            details.Add(ConvUnit);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSeason()
    {
        List<CCommon> details = new List<CCommon>();
        DataTable dt = new DataTable();
        string str = "";

        str = "Select id,season from season where id > 250  order by id desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon ConvUnit = new CCommon();
            ConvUnit.DataId = dtrow["id"].ToString();
            ConvUnit.DataValue = dtrow["season"].ToString();
            details.Add(ConvUnit);
        }
        return details.ToArray();
    }

    #region Bind:Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand, string Style, int ReportType, int StyleId)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        if (ReportType == 0)
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Value = "";// Premises;

            //paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
            //paramsToStore[2].Value = FDate;

            //paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
            //paramsToStore[3].Value = TDate;

            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            paramsToStore[2].Value = Convert.ToDateTime(FDate).AddYears(-1);

            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(TDate).AddYears(1);

            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(DelExfact);

            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(Status);

            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Value = BuyerId;

            paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
            paramsToStore[7].Value = Convert.ToInt32(Brand == "" ? "0" : Brand);

            paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[8].Value = Style;


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];
        }
        else if (ReportType == 1)
        {
            string str = "Select Distinct Key_number from Grn_Fab where Grn_dt>'01-Apr-2015' and Style=" + StyleId + " Order by Key_Number desc ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        }
        else if (ReportType == 2)
        {
            string str = "Select Distinct Key_number from IssueF where challandt>'01-Apr-2015' and Style=" + StyleId + " Order by Key_Number desc ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else if (ReportType == 3)
        {
            string str = "Select Distinct Key_number from GRN_Acc where Grn_dt>'01-Apr-2015' and Style=" + StyleId + " Order by Key_Number desc ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else if (ReportType == 4)
        {
            string str = "Select Distinct Key_number from IssueA where challandt>'01-Apr-2015' and Style=" + StyleId + " Order by Key_Number desc ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon KeyDet = new CCommon();
            KeyDet.DataId = dtrow["Key_number"].ToString();
            KeyDet.DataValue = dtrow["Key_number"].ToString();
            details.Add(KeyDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Vendor
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor(string Search, string KeyNumbers, int ReportType, int Supplier)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0)
        {
            if (KeyNumbers == "")
            {
                str = "Select  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
                str += " and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";
            }
            else
            {
                if (Search == "")
                {
                    str = "Select top 5  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
                    str += " and Pf.Key_Number in(Select item from dbo.split('" + KeyNumbers + "',',')) and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";
                }
                else
                {
                    str = "Select  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
                    str += " and Pf.Key_Number in(Select item from dbo.split('" + KeyNumbers + "',',')) and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";
                }

                //  str = "Select top 5  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
                //  str += " and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";

                str = "	 select P.name Vendor, P.id from PTY_MT P where P.id in( ";
                str += "       Select distinct po_fab.Vendor from po_fab )  group by P.name, P.id order by P.name ";
            }
        }
        else if (ReportType == 1)
        {
            str = " select P.name Vendor, P.id from PTY_MT P where P.id in( ";
            str += "  Select distinct Grn_Fab.Vendor from Grn_Fab )  group by P.name, P.id order by P.name";

        }

        else if (ReportType == 2)
        {
            str = " select P.name Vendor, P.id from PTY_MT P where P.id in( ";
            str += "  Select distinct IssueF.Vendor from IssueF )  group by P.name, P.id order by P.name";

        }
        else if (ReportType == 3)
        {
            str = " select P.name Vendor, P.id from PTY_MT P where P.id in( ";
            str += "  Select distinct Grn_Acc.Vendor from Grn_Acc )  group by P.name, P.id order by P.name";
        }

        else if (ReportType == 4)
        {
            str = " select P.name Vendor, P.id from PTY_MT P where P.id in( ";
            str += "  Select distinct IssueA.Vendor from IssueA )  group by P.name, P.id order by P.name";
        }


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "0";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon KeyDet = new CCommon();
            KeyDet.DataId = dtrow["id"].ToString();
            KeyDet.DataValue = dtrow["Vendor"].ToString();
            details.Add(KeyDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Common Class
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand, string Style, string Key_Number, int ReportType)
    {
        string Key_Nos = String.Empty;

        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber_ForWeb", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            //================================================================
            cmd.Parameters.AddWithValue("@ShippedStatus", Status);
            //================================================================         
            cmd.Parameters.AddWithValue("@Premisses", "");//Premises
            //==================================================================
            cmd.Parameters.AddWithValue("@Date", TDate);

            if (DelExfact == "0")
                cmd.Parameters.AddWithValue("@DateFrom", FDate);
            else
                cmd.Parameters.AddWithValue("@DateFrom", null);
            //===================================================================
            // cmd.Parameters.AddWithValue("@IsPCD", 5);

            if (DelExfact == "0")
                cmd.Parameters.AddWithValue("@IsPCD", 3);
            else if (DelExfact == "1")
            {
                if (ReportType == 0)
                    cmd.Parameters.AddWithValue("@IsPCD", 2);
                else
                    cmd.Parameters.AddWithValue("@IsPCD", DelExfact);
            }

            //===================================================================
            cmd.Parameters.AddWithValue("@Buyer", BuyerId);
            //====================================================================
            if (Brand != "0")
                cmd.Parameters.AddWithValue("@Brand", Brand);
            else
                cmd.Parameters.AddWithValue("@Brand", "");
            //=====================================================================

            if (Style != "0")
                cmd.Parameters.AddWithValue("@Style", Style);
            else
                cmd.Parameters.AddWithValue("@Style", "");
            //======================================================================
            //if (Key_Number != "0")
            //    cmd.Parameters.AddWithValue("@Key_NUmber", Key_Number);
            //else
            cmd.Parameters.AddWithValue("@Key_NUmber", "");
            //=======================================================================

            cmd.Parameters.AddWithValue("@ProductionPremises", "");

            cmd.Parameters.AddWithValue("@Description", "");

            Key_Nos = cmd.ExecuteScalar().ToString();
            //if (Key_Nos == "")
            // {
            //    Key_Nos = Key_Number;
            // }
            con.Close();

        }
        catch
        {

        }
        return Key_Nos.TrimEnd(',');
    }
    #endregion
    #region Method : Globle Key Number Finder By Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumberByStyle(string Style)
    {
        string Key_Nos = String.Empty;

        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectOnStyleEntering_ForWeb", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();

            if (Style != "0")
                cmd.Parameters.AddWithValue("@Style", Style);
            else
                cmd.Parameters.AddWithValue("@Style", "");

            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();

        }
        catch
        {

        }
        return Key_Nos.TrimEnd(',');
    }
    #endregion
    #region Method : BindReport

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    [WebMethod]
    public static string BindReport(string KeyNos, string MatID, string ColorId, string PrintID, string QualityId
        , string DelFromDate, string DelToDate, string SampleMerchant, string ProdMerchant, string Units, string Process
        , string PurchaseType, string POFromDate, string POToDate, string PONOFrom, string PONOTo, string ExpectedFromDate, string ExpectedToDate
        , string Vendor, string Status, string OrderType, string Sorting
        , string Premises, string ShippedStatus, string DelExfact, string FDate, string TDate, string BuyerMerchant, string BuyerId, string Brand, string Style
        , string UnitID, string Season, string Export, string FabricType, string Segment
        )
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            string SoftUserName = HttpContext.Current.Session["LoginName"].ToString();

            SqlParameter[] paramsToStore = new SqlParameter[37];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            if (KeyNos != "")
                paramsToStore[0].Value = KeyNos;

            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.Char);
            paramsToStore[1].Value = "F";

            paramsToStore[2] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[2].Value = (MatID == "" ? "0" : MatID);

            paramsToStore[3] = new SqlParameter("@ColorId", SqlDbType.Int);
            paramsToStore[3].Value = (ColorId == "" ? "0" : ColorId);

            paramsToStore[4] = new SqlParameter("@PrintID", SqlDbType.Int);
            paramsToStore[4].Value = (PrintID == "" ? "0" : PrintID);

            paramsToStore[5] = new SqlParameter("@QualityId", SqlDbType.Int);
            paramsToStore[5].Value = (QualityId == "" ? "0" : QualityId);

            paramsToStore[6] = new SqlParameter("@DelFromDate", SqlDbType.VarChar);
            paramsToStore[6].Value = DelFromDate;

            paramsToStore[7] = new SqlParameter("@DelToDate", SqlDbType.VarChar);
            paramsToStore[7].Value = DelToDate;

            paramsToStore[8] = new SqlParameter("@SampleMerchant", SqlDbType.Int);
            paramsToStore[8].Value = (SampleMerchant == "" ? "0" : SampleMerchant);

            paramsToStore[9] = new SqlParameter("@ProdMerchant", SqlDbType.Int);
            paramsToStore[9].Value = (ProdMerchant == "" ? "0" : ProdMerchant);

            paramsToStore[10] = new SqlParameter("@Units", SqlDbType.NVarChar);
            paramsToStore[10].Value = Units;

            paramsToStore[11] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[11].Value = Process;

            paramsToStore[12] = new SqlParameter("@Vendor", SqlDbType.Int);
            paramsToStore[12].Value = int.Parse((Vendor == "" ? "0" : Vendor));

            paramsToStore[13] = new SqlParameter("@PurchaseType", SqlDbType.Int);
            paramsToStore[13].Value = int.Parse((PurchaseType == "" ? "0" : PurchaseType));

            paramsToStore[14] = new SqlParameter("@POFromDate", SqlDbType.VarChar);
            paramsToStore[14].Value = POFromDate;

            paramsToStore[15] = new SqlParameter("@POToDate", SqlDbType.VarChar);
            paramsToStore[15].Value = POToDate;

            paramsToStore[16] = new SqlParameter("@PONOFrom", SqlDbType.VarChar);
            paramsToStore[16].Value = PONOFrom;

            paramsToStore[17] = new SqlParameter("@PONOTo", SqlDbType.VarChar);
            paramsToStore[17].Value = PONOTo;

            paramsToStore[18] = new SqlParameter("@ExpectedFromDate", SqlDbType.VarChar);
            paramsToStore[18].Value = ExpectedFromDate;

            paramsToStore[19] = new SqlParameter("@ExpectedToDate", SqlDbType.VarChar);
            paramsToStore[19].Value = ExpectedToDate;

            paramsToStore[20] = new SqlParameter("@Status", SqlDbType.Int);
            paramsToStore[20].Value = Status;

            paramsToStore[21] = new SqlParameter("@OrderType", SqlDbType.VarChar);
            paramsToStore[21].Value = OrderType;

            paramsToStore[22] = new SqlParameter("@Sorting", SqlDbType.VarChar);
            paramsToStore[22].Value = Sorting;

            paramsToStore[23] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[23].Value = Premises;

            paramsToStore[24] = new SqlParameter("@ShippedStatus", SqlDbType.VarChar);
            paramsToStore[24].Value = ShippedStatus;

            paramsToStore[25] = new SqlParameter("@DelExfact", SqlDbType.VarChar);
            paramsToStore[25].Value = DelExfact;

            paramsToStore[26] = new SqlParameter("@FDate", SqlDbType.VarChar);
            paramsToStore[26].Value = FDate;

            paramsToStore[27] = new SqlParameter("@TDate", SqlDbType.VarChar);
            paramsToStore[27].Value = TDate;

            paramsToStore[28] = new SqlParameter("@BuyerMerchant", SqlDbType.VarChar);
            paramsToStore[28].Value = BuyerMerchant;

            paramsToStore[29] = new SqlParameter("@BuyerId", SqlDbType.VarChar);
            paramsToStore[29].Value = (BuyerId == "" ? "0" : BuyerId);

            paramsToStore[30] = new SqlParameter("@Brand", SqlDbType.VarChar);
            paramsToStore[30].Value = (Brand == "" ? "0" : Brand);

            paramsToStore[31] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStore[31].Value = (Style == "" ? "0" : Style);

            paramsToStore[32] = new SqlParameter("@UnitID", SqlDbType.VarChar);
            paramsToStore[32].Value = (UnitID == "" ? "0" : UnitID);

            paramsToStore[33] = new SqlParameter("@Season", SqlDbType.VarChar);
            paramsToStore[33].Value = (Season == "" ? "0" : Season);

            paramsToStore[34] = new SqlParameter("@FabricType", SqlDbType.VarChar);
            paramsToStore[34].Value = (FabricType == "" ? "" : FabricType);

            paramsToStore[35] = new SqlParameter("@Segments", SqlDbType.VarChar);
            paramsToStore[35].Value = (Segment == "" ? "" : Segment);

            paramsToStore[36] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[36].Value = SoftUserName;


            string StrArr = "";
            for (int i = 0; i < paramsToStore.Length; i++)
            {
                if (paramsToStore[i].SqlDbType == SqlDbType.Float || paramsToStore[i].SqlDbType == SqlDbType.Int)
                    StrArr += paramsToStore[i].SqlValue + ",";
                else
                    StrArr += "'" + paramsToStore[i].SqlValue + "',";
            }
            StrArr = "OL_SPBindPODetail " + StrArr;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                , CommandType.StoredProcedure, "OL_SPBindPODetail", paramsToStore).Tables[0];
        }
        catch(Exception e)
        {
           
        }

        // string Strrep = CreateFabricReport(dt);
        if (Export == "1")
            return CreateFabricExportReport(dt, ProdMerchant);
        else
            return CreateFabricReport(dt, ProdMerchant);
    }

    public static string CreateFabricReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;font-family:Verdana;' >");

        StrRep.Append("<thead>");
        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<th  colspan='5'  style='text-align:left;font-weight:bold;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append("" + dt.Rows[0]["COMPANY"].ToString() + ", <span  style='text-align:left;font-size:12px;'>" + dt.Rows[0]["PREMISES"].ToString() + "<span></th>");
            StrRep.Append("<th colspan='7'  style='text-align:center;padding-left:2px;border:none'> ");
            StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:15px;'> Fabric Status Report</span> </th>");
            //StrRep.Append("<td colspan='7'  style='text-align:center;padding-left:2px;border:none'> ");
            //StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:15px;'> Fabric Status Report</span> <span  style='text-align:left;font-size:12px;'>(Balance >0 </span> ) </td>");
            StrRep.Append("<th colspan='5'  style='text-align:right;padding-left:2px;border:none'> ");
            StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:13px;'> PRINT DATE : </span> ");
            StrRep.Append(" <span  style='text-align:left;font-size:12px;'>" + DateTime.Now.ToString("dd/MM/yyyy").Replace("-", "/") + " </th>");
            StrRep.Append("</tr>");
        }

        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<th  colspan='13'  style='text-align:left;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append("<span  style='text-align:left;font-weight:bold;font-size:14px;'>Buyer: </span> ");
            StrRep.Append("<span  style='text-align:left;font-size:13px;'>" + dt.Rows[0]["BUYER"].ToString() + " (" + dt.Rows[0]["Brand"].ToString() + ")</span>");
            if (ProdMerchant != "" && ProdMerchant != "0")
            {
                StrRep.Append("<span  style='text-align:left;font-weight:bold;font-size:14px;padding-left: 35px;'> Merchant : </span>");
                StrRep.Append("<span  style='text-align:left;font-size:13px;'>" + dt.Rows[0]["Merchant"].ToString() + "</span> </th>");
            }
            StrRep.Append("<th colspan='5'   style='text-align:left;font-weight:bold;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append(" </th>");
            StrRep.Append("</tr>");
        }


        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer<br/>Style No. </th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PCD<br/> Date</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Order<br/> No./<br/> Date</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Supplier's <br/> Name</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Fabric /<br/>Quality</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Print /<br/>Colour</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process<br/>Width</th>");
        StrRep.Append("<th  colspan='3' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Quantity</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Rate</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Grey<br/>Issue</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Initial /<br/> S/ OFF<br/> L/Dips</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Contact<br/>Person</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Supplier<br/>Date<br/> As Per PI</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Revised<br/>Supplier<br/>Date</th>");
        StrRep.Append("<th  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Remark</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Order</th>");
        StrRep.Append("<th  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Received</th>");
        StrRep.Append("<th  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Balance</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead><tbody>");

        double TotalOrdQty = 0;
        double TotalRecQty = 0;
        double TotalBalance = 0;
        double TotalDebitQty = 0;
        double TotalExcess = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:80px;'>" + dt.Rows[i]["BUYER"].ToString() + "<br/>" + dt.Rows[i]["StyleNO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;padding-left:2px;min-width:60px;'>");
            StrRep.Append("<span style='font-size:12px;'>" + dt.Rows[i]["PCD_Date"].ToString() + "</span><br/><span style='font-size:7px;font-weight:bold'>");

            StrRep.Append("" + dt.Rows[i]["PCDMsg"].ToString() + "</span> </td>");

            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-right:2px;min-width:60px;'>" + dt.Rows[i]["PO_no"].ToString() + "<br/>" + dt.Rows[i]["Po_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;max-width:100px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> ");

            if (dt.Rows[i]["Fabric_Type"].ToString().ToUpper() == "Linning".ToUpper())
                StrRep.Append("<span style='font-weight:bold;padding-right:5px;font-weight:bold'>" + dt.Rows[i]["Fabric_Type"].ToString() + "</span>");

            StrRep.Append("" + dt.Rows[i]["FABRIC"].ToString() + "<br/>" + dt.Rows[i]["Quality"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Print"].ToString() + "<br/>" + dt.Rows[i]["Colour"].ToString() + "</td>");
            //  string stra = "";
            //  if (dt.Rows[i]["PO_no"].ToString() == "21398")
            //    stra = "safsdfgds";
            if (dt.Rows[i]["Processwf"].ToString() == "With Fab")
            {
                StrRep.Append("<td  style='text-align:center;font-size:12px;'>Process " + dt.Rows[i]["Process"].ToString() + "<br/>" + dt.Rows[i]["width"].ToString() + "</td>");
            }
            else
            {
                StrRep.Append("<td  style='text-align:center;font-size:12px;'> " + dt.Rows[i]["Process"].ToString() + "<br/>" + dt.Rows[i]["width"].ToString() + "</td>");
            }

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) + "</td>");
            if (float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()) != 0)
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) + "</td>");
            else
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'></td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>");
            if (float.Parse(dt.Rows[i]["Balance_Qty"].ToString()) != 0)
            {
                StrRep.Append(Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0) < 0 ? "<b>(+)</b>" : "");
                StrRep.Append(Math.Abs(Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0)));
            }
            StrRep.Append("</td>");

            //if (float.Parse(dt.Rows[i]["Balance_Qty"].ToString()) != 0)
            //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0) + "</td>");
            //else
            //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'></td>");

            if (dt.Rows[i]["Approx"].ToString() == "True")
                StrRep.Append("<td  style='text-align:left;font-size:12px;paddings-left:2px;'><b>TBC</b></td>");
            else
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");

            if (dt.Rows[i]["Processwf"].ToString() != "With Fab")
            {
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:60px; '>");

                if (dt.Rows[i]["GrayIssue"].ToString() != "")
                    StrRep.Append("" + Math.Round(float.Parse(dt.Rows[i]["GrayIssue"].ToString()), 0) + "<br/>" + dt.Rows[i]["GrayIssueDt"].ToString() + "</td>");
                else
                    StrRep.Append("</td>");
            }
            else
            {
                StrRep.Append("<td  style='text-align:center;font-size:12px;padding-right:2px;min-width:60px; '>");
                StrRep.Append("" + dt.Rows[i]["Processwf"].ToString().ToUpper() + "</td>");
            }


            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Inital_S_OFF_LDips"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Contact_Person"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;;min-width:60px;'>" + dt.Rows[i]["del_date"].ToString() + "<br/>" + dt.Rows[i]["NuDel_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;;min-width:60px;'>" + dt.Rows[i]["Rev_Del_Date"].ToString() + "<br/>" + dt.Rows[i]["Rev_NuDel_Date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["POdateRevisionRemarks"].ToString() + "</td>");


            StrRep.Append("</tr>");

            TotalOrdQty += Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0);
            TotalRecQty += Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0);

            TotalBalance += (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0)) > 0 ? (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0)) : 0;

            TotalDebitQty += Math.Round(float.Parse(dt.Rows[i]["DebitQty"].ToString()), 0);
            TotalExcess = TotalExcess + (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) < Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) ? (Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0)) : 0);
        }

        // TotalBalance = (TotalOrdQty - TotalRecQty) > 0 ? (TotalOrdQty - TotalRecQty) : 0;

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;font-weight:bold;padding-right:10px;' colspan='8'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + TotalOrdQty + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + TotalRecQty + "</td>");
        StrRep.Append("<td  style='text-align:left;' colspan='7'><span  style='font-size:12px;padding-left:10px;font-weight:bold'>Balance:</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:2px;'>" + TotalBalance + "</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;font-weight:bold;padding-left:10px;'>Excess Received :</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:10px;'>" + TotalExcess + "</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;font-weight:bold;padding-left:10px;'>Debit:</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:10px;'>" + TotalDebitQty + "</span></td>");
        StrRep.Append("</tr>");


        StrRep.Append("</tbody></table>");

        return StrRep.ToString();
    }

    public static string CreateFabricExportReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;font-family:Verdana;' >");

        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td  colspan='5'  style='text-align:left;font-weight:bold;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append("" + dt.Rows[0]["COMPANY"].ToString() + ", <span  style='text-align:left;font-size:12px;'>" + dt.Rows[0]["PREMISES"].ToString() + "<span></td>");
            StrRep.Append("<td colspan='7'  style='text-align:center;padding-left:2px;border:none'> ");
            StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:15px;'> Fabric Status Report</span> </td>");
            //StrRep.Append("<td colspan='7'  style='text-align:center;padding-left:2px;border:none'> ");
            //StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:15px;'> Fabric Status Report</span> <span  style='text-align:left;font-size:12px;'>(Balance >0 </span> ) </td>");
            StrRep.Append("<td colspan='5'  style='text-align:right;padding-left:2px;border:none'> ");
            StrRep.Append("<span style='text-align:center;font-weight:bold;font-size:13px;'> PRINT DATE : </span> ");
            StrRep.Append(" <span  style='text-align:left;font-size:12px;'>" + DateTime.Now.ToString("dd/MM/yyyy").Replace("-", "/") + " </td>");
            StrRep.Append("</tr>");
        }

        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr>");

            StrRep.Append("<td  colspan='13'  style='text-align:left;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append("<span  style='text-align:left;font-weight:bold;font-size:14px;'>Buyer: </span> ");
            StrRep.Append("<span  style='text-align:left;font-size:13px;'>" + dt.Rows[0]["BUYER"].ToString() + " (" + dt.Rows[0]["Brand"].ToString() + ")</span>");
            if (ProdMerchant != "" && ProdMerchant != "0")
            {
                StrRep.Append("<span  style='text-align:left;font-weight:bold;font-size:14px;padding-left: 35px;'> Merchant : </span>");
                StrRep.Append("<span  style='text-align:left;font-size:13px;'>" + dt.Rows[0]["Merchant"].ToString() + "</span> </td>");
            }
            StrRep.Append("<td colspan='5'   style='text-align:left;font-weight:bold;font-size:14px;padding-left:2px;border:none'> ");
            StrRep.Append(" </td>");

            StrRep.Append("</tr>");
        }


        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");

        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer </td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style No. </td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PCD Date</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Order No. </td>");
        StrRep.Append("<td  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'> Date</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Supplier's Name</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Fabric</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Print</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Colour</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Quality</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Width</td>");
        StrRep.Append("<td  colspan='3' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Quantity</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Rate</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:center;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Grey Issue</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Initial / S/ OFF  L/Dips</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Contact Person</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Supplier Date</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>As Per PI</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Revised Supplier Date</td>");
        StrRep.Append("<td  rowspan='2' style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Remark</td>");

        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<td  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Order</td>");
        StrRep.Append("<td  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Received</td>");
        StrRep.Append("<td  style='text-align:left;font-weight:bold;font-size:12px;padding-left:2px;'>Balance</td>");
        StrRep.Append("</tr>");

        double TotalOrdQty = 0;
        double TotalRecQty = 0;
        double TotalBalance = 0;
        double TotalDebitQty = 0;
        double TotalExcess = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:80px;'>" + dt.Rows[i]["BUYER"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:80px;'>" + dt.Rows[i]["StyleNO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;padding-left:2px;min-width:60px;'>");
            StrRep.Append("<span style='font-size:12px;'>" + dt.Rows[i]["PCD_Date"].ToString() + "</span></td>");

            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-right:2px;min-width:60px;'>" + dt.Rows[i]["PO_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-right:2px;min-width:60px;'>" + dt.Rows[i]["Po_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;max-width:100px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> ");

            if (dt.Rows[i]["Fabric_Type"].ToString().ToUpper() == "Linning".ToUpper())
                StrRep.Append("<span style='font-weight:bold;padding-right:5px;font-weight:bold'>" + dt.Rows[i]["Fabric_Type"].ToString() + "</span>");

            StrRep.Append("" + dt.Rows[i]["FABRIC"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Print"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;padding-left:2px;min-width:60px;'>" + dt.Rows[i]["Colour"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;padding-left:2px;min-width:60px;'>" + dt.Rows[i]["Quality"].ToString() + "</td>");

            //  string stra = "";
            //  if (dt.Rows[i]["PO_no"].ToString() == "21398")
            //    stra = "safsdfgds";
            StrRep.Append("<td  style='text-align:center;font-size:12px;'>Process " + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:center;font-size:12px;'>" + dt.Rows[i]["width"].ToString() + "</td>");


            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) + "</td>");
            if (float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()) != 0)
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) + "</td>");
            else
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'></td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>");
            if (float.Parse(dt.Rows[i]["Balance_Qty"].ToString()) != 0)
            {
                StrRep.Append(Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0) < 0 ? "<b>(+)</b>" : "");
                StrRep.Append(Math.Abs(Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0)));
            }
            StrRep.Append("</td>");

            //if (float.Parse(dt.Rows[i]["Balance_Qty"].ToString()) != 0)
            //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + Math.Round(float.Parse(dt.Rows[i]["Balance_Qty"].ToString()), 0) + "</td>");
            //else
            //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'></td>");

            if (dt.Rows[i]["Approx"].ToString() == "True")
                StrRep.Append("<td  style='text-align:left;font-size:12px;paddings-left:2px;'>TBC</td>");
            else
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");

         //   StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");

            if (dt.Rows[i]["Processwf"].ToString() != "With Fab")
            {
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:60px; '>");

                if (dt.Rows[i]["GrayIssue"].ToString() != "")
                    StrRep.Append("" + Math.Round(float.Parse(dt.Rows[i]["GrayIssue"].ToString()), 0) + "  " + dt.Rows[i]["GrayIssueDt"].ToString() + "</td>");
                else
                    StrRep.Append("</td>");
            }
            else
            {
                StrRep.Append("<td  style='text-align:center;font-size:12px;padding-right:2px;min-width:60px; '>");
                StrRep.Append("" + dt.Rows[i]["Processwf"].ToString().ToUpper() + "</td>");
            }


            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Inital_S_OFF_LDips"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Contact_Person"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;;min-width:60px;'>" + dt.Rows[i]["del_date"].ToString() + " </td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;;min-width:60px;'>" + dt.Rows[i]["NuDel_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;;min-width:60px;'>" + dt.Rows[i]["Rev_Del_Date"].ToString() + " " + dt.Rows[i]["Rev_NuDel_Date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["POdateRevisionRemarks"].ToString() + "</td>");


            StrRep.Append("</tr>");

            TotalOrdQty += Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0);
            TotalRecQty += Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0);

            TotalBalance += (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0)) > 0 ? (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0)) : 0;

            TotalDebitQty += Math.Round(float.Parse(dt.Rows[i]["DebitQty"].ToString()), 0);
            TotalExcess = TotalExcess + (Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0) < Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) ? (Math.Round(float.Parse(dt.Rows[i]["Totrecvd_qty"].ToString()), 0) - Math.Round(float.Parse(dt.Rows[i]["ordered_qty"].ToString()), 0)) : 0);
        }

        // TotalBalance = (TotalOrdQty - TotalRecQty) > 0 ? (TotalOrdQty - TotalRecQty) : 0;

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;font-weight:bold;padding-right:10px;' colspan='8'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + TotalOrdQty + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + TotalRecQty + "</td>");
        StrRep.Append("<td  style='text-align:left;' colspan='7'><span  style='font-size:12px;padding-left:10px;font-weight:bold'>Balance:</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:2px;'>" + TotalBalance + "</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;font-weight:bold;padding-left:10px;'>Excess Received :</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:10px;'>" + TotalExcess + "</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;font-weight:bold;padding-left:10px;'>Debit:</span>");
        StrRep.Append("<span  style='text-align:right;font-size:12px;padding-left:10px;'>" + TotalDebitQty + "</span></td>");
        StrRep.Append("</tr>");


        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #endregion
    #region Bind:Fabric

    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    [WebMethod]
    public static CCommon[] BindFabric(string KeyNumbers, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0)
        {
            str = "   Select ID,Fabric from fabric where ID in(Select Distinct fabric from PO_Fab)  Order by 2 ";

            //if (Search == "")
            //{
            //    str = "Select top 10  F.ID,F.Fabric from PO_fab PO Left Join Fabric F on Po.Fabric=F.id ";
            //    str += " where PO.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //    str += " group by F.ID,F.Fabric order by F.Fabric";
            //}
            //else
            //{
            //    str = "Select  F.ID,F.Fabric from PO_fab PO Left Join Fabric F on Po.Fabric=F.id ";
            //    str += " where PO.Key_number in(select item from dbo.split('" + KeyNumbers + "',',')) and F.Fabric like '" + Search + "%'";
            //    str += " group by F.ID,F.Fabric order by F.Fabric";
            //}
        }
        else if (ReportType == 1)
        {
            str = " Select ID,Fabric from fabric where ID in(Select Distinct fabric from GRn_Fab)  Order by 2 ";


            //str = "Select   F.ID,F.Fabric from Grn_Fab G Left Join Fabric F on G.Fabric=F.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by F.ID,F.Fabric order by F.Fabric";

        }
        else if (ReportType == 2)
        {
            str = " Select ID,Fabric from fabric where ID in(Select Distinct fabric from IssueF)  Order by 2 ";

            //str = "Select  F.ID,F.Fabric from IssueF I Left Join Fabric F on I.Fabric=F.id ";
            //str += " where I.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by F.ID,F.Fabric order by F.Fabric";
        }
        else if (ReportType == 3)
        {
            str = " Select ID,Accessory Fabric from Accessory where ID in(Select Distinct Accessory from GRn_Acc)  Order by 2 ";

            //str = "Select  A.ID,A.Accessory Fabric from Grn_Acc G Left Join Accessory A on G.Accessory=A.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by A.ID,A.Accessory order by A.Accessory";
        }

        else if (ReportType == 4)
        {
            str = " Select ID,Accessory Fabric from Accessory where ID in(Select Distinct Accessory from IssueA)  Order by 2 ";

            //str = "Select  A.ID,A.Accessory Fabric from IssueA G Left Join Accessory A on G.Accessory=A.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by A.ID,A.Accessory order by A.Accessory";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Fabric"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Print
    [WebMethod]
    public static CCommon[] BindPrint(string KeyNumbers, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0)
        {
            str = "Select ID,[Print] from [Print] where id in(Select Distinct [Print] from PO_Fab) and Active=1  Order BY 2";

            //if (Search == "")
            //{
            //    str = "Select top 10 P.ID,P.[Print] from PO_fab PO Left Join [Print] P on Po.[Print]=P.id ";
            //    str += " where PO.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //    str += " group by P.ID,P.[Print]  order by P.[Print] ";
            //}
            //else
            //{
            //    str = "Select P.ID,P.[Print] from PO_fab PO Left Join [Print] P on Po.[Print]=P.id ";
            //    str += " where PO.Key_number in(select item from dbo.split('" + KeyNumbers + "',',')) and P.[Print] like '" + Search + "%'";
            //    str += " group by P.ID,P.[Print]  order by P.[Print] ";
            //}
        }
        else if (ReportType == 1)
        {
            str = "Select ID,[Print] from [Print] where id in(Select Distinct [Print] from GRN_Fab) and Active=1  Order BY 2";

            //str = "Select  P.ID,P.[Print] from Grn_Fab G Left Join [Print] P on G.[Print]=P.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by P.ID,P.[Print] order by P.[Print]";
        }
        else if (ReportType == 2)
        {
            str = "Select ID,[Print] from [Print] where id in(Select Distinct [Print] from IssueF) and Active=1  Order BY 2";

            //str = "Select  P.ID,P.[Print] from IssueF G Left Join [Print] P on G.[Print]=P.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by P.ID,P.[Print] order by P.[Print]";
        }
        else if (ReportType == 3)
        {
            str = "Select ID,[Type] [Print] from [Type] where id in(Select Distinct [Type] from Grn_Acc)  Order BY 2";


            //str = "Select  P.ID,P.[Type] [Print] from Grn_Acc G Left Join [Type] P on G.[Type]=P.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by P.ID,P.[Type] order by P.[Type]";

        }

        else if (ReportType == 4)
        {
            str = "Select ID,[Type] [Print] from [Type] where id in(Select Distinct [Type] from IssueA)   Order BY 2";

            //str = "Select  P.ID,P.[Type] [Print] from IssueA G Left Join [Type] P on G.[Type]=P.id ";
            //str += " where G.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            //str += " group by P.ID,P.[Type] order by P.[Type]";
        }



        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Print"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Colour
    [WebMethod]
    public static CCommon[] BindColour(string Search, string KeyNumbers, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0)
        {
            if (Search == "")
                str = " Select top 10 ID,Name  from Colour where ID in(Select Distinct Colour from PO_Fab)  Order by 2 ";
            else
                str = " Select  ID,Name  from Colour where Name like '%" + Search + "%'  Order by 2 ";

        }

        else if (ReportType == 1)
        {
            if (Search == "")
                str = " Select top 10  ID,Name  from Colour where ID in(Select Distinct Colour from Grn_Fab)  Order by 2 ";
            else
                str = " Select  ID,Name  from Colour where Name like '%" + Search + "%'  Order by 2 ";
        }
        else if (ReportType == 2)
        {
            if (Search == "")
                str = " Select top 10  ID,Name  from Colour where ID in(Select Distinct Colour from IssueF)  Order by 2 ";
            else
                str = " Select  ID,Name  from Colour where Name like '%" + Search + "%'  Order by 2 ";



        }
        else if (ReportType == 3)
        {
            if (Search == "")
                str = " Select top 10  ID,Name  from Colour where ID in(Select Distinct Colour from Grn_Acc)  Order by 2 ";
            else
                str = " Select  ID,Name  from Colour where Name like '%" + Search + "%'  Order by 2 ";

        }

        else if (ReportType == 4)
        {
            if (Search == "")
                str = " Select top 10  ID,Name  from Colour where ID in(Select Distinct Colour from IssueA)  Order by 2 ";
            else
                str = " Select  ID,Name  from Colour where Name like '%" + Search + "%'  Order by 2 ";

        }


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Name"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Quality
    [WebMethod]
    public static CCommon[] BindQuality(string KeyNumbers, string Fabric, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0 || ReportType == 1 || ReportType == 2)
            str = "Select id,Quality from Quality where Fabric='" + Fabric + "' order by Quality";
        else
            str = "Select Id,Sizes Quality from Size1  where Accessory='" + Fabric + "' order by Sizes";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Quality"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Process
    [WebMethod]
    public static CCommon[] BindProcess(string AllKeyNumbers, int ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (ReportType == 0)
        {
            str = "Select (case when Isnull(Processwf,'')='' then  Process else Processwf end) Process_Type  from po_fab ";
            // str += " where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',',')) ";
            str += " Group by (case when Isnull(Processwf,'')='' then  Process else Processwf end) order by Process_Type ";
        }
        else if (ReportType == 1)
        {
            str = "Select (case when Isnull(Processwf,'')='' then  Process else Processwf end) Process_Type  from GRN_fab ";
            //   str += " where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',','))";
            str += " Group by (case when Isnull(Processwf,'')='' then  Process else Processwf end) order by Process_Type ";
        }
        else if (ReportType == 2)
        {
            str = "Select (case when Isnull(Processwf,'')='' then  Process else Processwf end) Process_Type  from IssueF ";
            //  str += " where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',',')) ";
            str += " Group by (case when Isnull(Processwf,'')='' then  Process else Processwf end) order by Process_Type ";
        }

        else if (ReportType == 3)
        {
            str = "Select Process  Process_Type  from GRN_Acc ";
            //  str += " where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',','))";
            str += " Group by  Process order by Process_Type ";
        }
        else if (ReportType == 4)
        {
            str = "Select  Process  Process_Type  from IssueA ";
            //  str += " where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',',')) ";
            str += " Group by  Process order by Process_Type ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Process_Type"].ToString();
            Style.DataValue = dtrow["Process_Type"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Sampling Merchant
    [WebMethod]
    public static CCommon[] BindSamplingMerchant(string AllKeyNumbers, string ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " Select U.id,U.[User] Merchant from Export_Order EO ";
        str += " inner Join User_right U on Eo.Merchandiser=U.id where EO.key_number in(select item from dbo.split('" + AllKeyNumbers + "',',')) ";
        str += " Group by U.id,U.[User] order by U.[User]";

        str = "  Select U.id,U.[User] Merchant from USER_RIGHT U where DEPT = 12";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["id"].ToString();
            Style.DataValue = dtrow["Merchant"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Prod. Merchant
    [WebMethod]
    public static CCommon[] BindProdMerchant(string AllKeyNumbers, string ReportType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " Select U.id,U.[User] Merchant from Export_Order EO ";
        str += " Left Join User_right U on Eo.ProdMerchandiser=U.id where EO.key_number in(select item from dbo.split('" + AllKeyNumbers + "',',')) ";
        str += " Group by U.id,U.[User] order by U.[User]";

        str = "  Select U.id,U.[User] Merchant from USER_RIGHT U where DEPT = 12";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["id"].ToString();
            Style.DataValue = dtrow["Merchant"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion


}