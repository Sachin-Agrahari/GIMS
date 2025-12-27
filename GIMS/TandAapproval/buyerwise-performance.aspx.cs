using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Text;
using System.Reflection;
using System.Web.Services;
using System.Web.Script.Services;

public partial class TandAapproval_BuyerWise_Performance : System.Web.UI.Page
{

    public static string UserGroupPremises { get; set; }
    public static string ProductionActive { get; set; }
    public static string OCPrint { get; set; }
    public static string Execute { get; set; }
    public static string CompanyUnit { get; set; }
    public static string CompanyName { get; set; }
    public static string UserProfile { get; set; }
    public static string CompCode { get; set; }
    public static string LoginName { get; set; }
    public static string PrmisesID { get; set; }
    public static string DID { get; set; }
    public static string IPAddress { get; set; }
    public static string Key_Number = "";

    public static int ActiveLink = 0;
    public static int ReActiveLink = 0;
    public static int lActiveLink = 0;
    public static string Globle_KeyNumber = "";
    public static int IsPageLoadExecute = 0;
    public static int IsStyle_KeyNumberEvent = 0;
    public static int ISonlyKey = 0;
    public static string[] Permissions;

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {


        DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

        UserGroupPremises = Session["UserGroupPremises"].ToString();
        CompanyUnit = Session["CompanyUnit"].ToString();
        UserProfile = Session["UserProfile"].ToString();
        CompCode = Session["CookieConnection"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        LoginName = Session["LoginName"].ToString();
        string UserId = Session["UID"].ToString();
        PrmisesID = GetCompCode_PremisesID(CompCode);
        DID = Request.QueryString["ID"].ToString();
        string Style_no = String.Empty;
        if (Request.QueryString["Style_no"] != null)
            Style_no = Request.QueryString["Style_no"].ToString();

        string Key_Number = String.Empty;
        if (Request.QueryString["Key_Number"] != null)
            Key_Number = Request.QueryString["Key_Number"].ToString();

        // UserId = "1019";
        //   LoginName = "Developer";

        string Str_Permission = "";
        Str_Permission = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select Count(*) from TBL_USER_Permissions_New where LOGIN_NAME = '" + LoginName + "' and MenuiD in (23,24)").ToString();

        if (Str_Permission == "0")
        {
            Response.Redirect("/LoginNew.aspx");
        }

        GetMenu();
        DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs ,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped from tbl_DefaultBuyers where User_ID='" + Session["UID"] + "'").Tables[0];
        ViewState["dt_Setting"] = dtt;

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + LoginName + "','" + UserProfile
            + "','" + PrmisesID + "','" + UserId + "','" + Style_no + "','" + Key_Number + "');", true);
        if (!IsPostBack)
        {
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
        if (UserGroupPremises != null && UserGroupPremises != "")
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
        else
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CPremises Pobj = new CPremises();
            Pobj.PREMISES = dtrow["PREMISES"].ToString();
            Pobj.PREMISESID = dtrow["id"].ToString();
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
    public static CBuyer_Marchant[] BindBuyer(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates)
    {
        DataTable dt = new DataTable();
        List<CBuyer_Marchant> details = new List<CBuyer_Marchant>();
        string strget = String.Empty;

        //if (UserProfile.ToString().ToUpper() == "ADMIN")
        //{
        SqlParameter[] paramsToStore = new SqlParameter[6];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = Compcode;
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        paramsToStore[2].Value = txt_DateFrom;
        // paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = txt_DateTo;
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant", paramsToStore).Tables[0];
        //}
        //else
        //{
        //    dt = GetBuyerwiseDtls_DropDown(RadioBtn_Buyer, txt_DateFrom, txt_DateTo, RadioBtn_Dates, ShippedStatus);
        //}

        if (Convert.ToInt32(RadioBtn_Buyer) == 1)
            dt.Columns["Marchant"].ColumnName = "Buyer";

        foreach (DataRow dtrow in dt.Rows)
        {
            CBuyer_Marchant Pobj = new CBuyer_Marchant();
            if (dt.Rows.Count > 0)
            {

                Pobj.Buyer = dtrow["Buyer"].ToString();
                Pobj.id = dtrow["id"].ToString();
                details.Add(Pobj);
            }

        }
        return details.ToArray();
    }
    public class CBuyer_Marchant
    {
        public string Buyer { get; set; }
        public string id { get; set; }
    }
    public static DataTable GetBuyerwiseDtls_DropDown(string RadioBtn_Buyer, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates, string ShippedStatus)
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";
        if (RadioBtn_Buyer == "0")
        {
            strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where compcode='" + CompCode + "'  and Merchant like '" + LoginName + "%'  and ";
        }
        else
        {
            strget = "SELECT distinct Merchant as Marchant from tbl_BuyerWisePerformance where compcode='" + CompCode + "' and Merchant like '" + LoginName + "%' and ";
        }
        if (RadioBtn_Dates == "0")
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateTo + "')) ";
            if (ShippedStatus == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD)) >=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateFrom + "')) ";
            }
        }
        else
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateTo + "')) ";
            if (ShippedStatus == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date)) >= DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateFrom + "')) ";
            }
        }
        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }
    #endregion
    #region Bind Brind
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBrand[] BindBrind(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates, string BuyerID)
    {
        DataTable dt = new DataTable();
        List<CBrand> details = new List<CBrand>();
        string strget = String.Empty;

        SqlParameter[] paramsToStore = new SqlParameter[7];
        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = Compcode;
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom);
        // paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo);
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);

        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = BuyerID;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CBrand Pobj = new CBrand();
            if (dt.Rows.Count > 0)
            {
                Pobj.brand = dtrow["brand"].ToString();
                Pobj.brandID = dtrow["id"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();

    }
    public class CBrand
    {
        public string brand { get; set; }
        public string brandID { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyle[] BindStyle(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates, string BuyerID, string BrandID)
    {
        DataTable dt = new DataTable();
        List<CStyle> details = new List<CStyle>();
        string strget = String.Empty;

        SqlParameter[] paramsToStore = new SqlParameter[8];
        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = Compcode;
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom);
        // paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo);
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);

        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = BuyerID;
        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = BrandID;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStyle Pobj = new CStyle();
            if (dt.Rows.Count > 0)
            {
                Pobj.Style = dtrow["STYLENO"].ToString();
                Pobj.StyleID = dtrow["STYLENO"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();

    }
    public class CStyle
    {
        public string Style { get; set; }
        public string StyleID { get; set; }
    }
    #endregion
    #region Bind KeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeynumber[] BindKeynumber(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo
        , string RadioBtn_Dates, string BrandID, string StyleID, string BuyerID)
    {
        DataTable dt = new DataTable();
        List<CKeynumber> details = new List<CKeynumber>();
        string strget = String.Empty;

        SqlParameter[] paramsToStore = new SqlParameter[9];
        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = Compcode;
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom);
        // paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo);
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);

        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = BuyerID;
        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = BrandID;
        paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[8].Size = 50;
        paramsToStore[8].Value = StyleID;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeynumber Pobj = new CKeynumber();
            if (dt.Rows.Count > 0)
            {
                Pobj.KEYNo_OrderDate = dtrow["KEYNo_OrderDate"].ToString();
                Pobj.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
                details.Add(Pobj);
            }
        }
        if (dt.Rows.Count == 1)
        {
            if (ShippedStatus == "0")
                //  Session["ProductionActive"] = 1;
                //   else
                //  Session["ProductionActive"] = 0;

                if (DID != "3")
                {
                    ActiveLink = 4;
                    ActiveLink = 4;
                    ReActiveLink = 0;
                    lActiveLink = 1;
                }
        }
        return details.ToArray();

    }
    public class CKeynumber
    {
        public string KEYNo_OrderDate { get; set; }
        public string KEY_NUMBER { get; set; }
    }
    #endregion
    #region Bind Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFabric[] BindFabric(string KeyNumber)
    {
        DataTable dt = new DataTable();
        List<CFabric> details = new List<CFabric>();
        string strget = String.Empty;
        DataTable dtFABRIC = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select distinct F.ID,F.FABRIC from Style_fabric Sf inner join FABRIC F on F.ID = Sf.fabric where Sf.Style_Ref_id in (Select SRTG.Style_Ref_Id from Style_Ref_Key_Tag SRTG inner Join Export_ORder Eo on SRTG.Key_Number = Eo.KEY_NUMBER and SRTG.CompCode = Eo.P_CompCode and EO.KEY_NUMBER in (Select Item from dbo.Split('" + KeyNumber + "',','))   ) Order by FABRIC").Tables[0];

        foreach (DataRow dtrow in dtFABRIC.Rows)
        {
            CFabric Pobj = new CFabric();
            Pobj.FABRIC = dtrow["FABRIC"].ToString();
            Pobj.ID = dtrow["id"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class CFabric
    {
        public string FABRIC { get; set; }
        public string ID { get; set; }

    }
    #endregion
    #region Bind Po No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPoNO[] BindPoNO(string KeyNumber)
    {
        List<CPoNO> details = new List<CPoNO>();
        string strget = String.Empty;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select distinct PO_No from po_fab where Key_Number  in (Select Item from dbo.Split('" + KeyNumber + "',',')) Order by PO_No").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CPoNO Pobj = new CPoNO();
            Pobj.PONO = dtrow["PO_No"].ToString();
            Pobj.PONOID = dtrow["PO_No"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class CPoNO
    {
        public string PONO { get; set; }
        public string PONOID { get; set; }

    }
    #endregion
    #region Bind Grid BudSummary
    [WebMethod]
    public static List<Dictionary<string, object>> GrdBudSummary(string KeyNumber)
    {
        DataTable dt = new DataTable();
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '15-5379,15-5437,15-5438,15-5439,15-5446,15-5447,15-5458,15-5483,'").Tables[0];
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '" + KeyNumber + "'").Tables[0];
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
    #region Get Compny Code
    public static string GetCompCode_PremisesID(string compcode)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and  compcode='" + compcode + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["id"].ToString();

    }
    #endregion
    #region Bind Menu
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindMenu()
    {

        string str = "select ID,Parent_Name,Child_Name,isnull(SubChild_Name,'') SubChild_Name,isnull(SubSubChild_Name,'') SubSubChild_Name,isnull(Navigation_URL,'') Navigation_URL  from OL_BudgetingMenu ";
        str += " where Is_Active=1 AND Is_Deleted=0 Order By Parent_OrderNo ASC,Child_OrderNo ASC,SUBChild_OrderNo,SubSubChild_Name ASC ";
        str += " select Is_Active from Ol_IPAddressPermissions where IP_Address='" + IPAddress + "' AND UPPER(LTRIM(RTRIM(PageName)))='BUYERWISE-PERFORMANCE' ";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataTable dt_Child = ds.Tables[0];
        #region Remove Permission (Which Are Not Accessable to Login User)

        for (int x = dt_Child.Rows.Count - 1; x >= 0; x--)
        {
            if (dt_Child.Rows[x]["SubChild_Name"].ToString().Trim() == "")
            {
                if (Permissions.Contains(dt_Child.Rows[x]["Child_Name"].ToString().Trim().ToUpper()))
                {
                }
                else
                {
                    dt_Child.Rows.RemoveAt(x);
                    //if (x == 0)
                    //    x = 0;
                    //else
                    //    x = x - 1;
                }
            }
            else
            {
                if (Permissions.Contains(dt_Child.Rows[x]["SubChild_Name"].ToString().Trim().ToUpper()))
                {
                }
                else
                {
                    dt_Child.Rows.RemoveAt(x);
                    //if (x == 0)
                    //    x = 0;
                    //else
                    //    x = x - 1;
                }
            }
        }

        #endregion

        StringBuilder sbitem_Parent = new StringBuilder();
        DataTable dt_Parent = dt_Child.DefaultView.ToTable(true, "Parent_Name");
        string LastParentName = string.Empty;
        Int16 CHECKfAB = 0;
        Int16 CHECKsHIPPED = 0;
        int CR = 0;
        int CRS = 0;
        for (int i = 0; i < dt_Parent.Rows.Count; i++)
        {
            #region 1st Level
            sbitem_Parent.Append("<li><a href'#about'>" + dt_Parent.Rows[i]["Parent_Name"].ToString() + "</a>");
            DataView dv = new DataView(dt_Child);
            dv.RowFilter = "Parent_Name = '" + dt_Parent.Rows[i]["Parent_Name"].ToString() + "'";
            DataTable dt_ChildMenu = dv.ToTable().DefaultView.ToTable(true, "Child_Name");
            #endregion
            sbitem_Parent.Append("<ul class='art-vmenu'>");
            for (int j = 0; j < dt_ChildMenu.Rows.Count; j++)
            {
                CR += j + 1;
                #region 2nd Level
                sbitem_Parent.Append("<li id=" + CR + "><a class='t' href'#about'>" + dt_ChildMenu.Rows[j]["Child_Name"].ToString() + "</a>");
                DataView dvData = new DataView(dt_Child);
                dvData.RowFilter = "Child_Name = '" + dt_ChildMenu.Rows[j]["Child_Name"].ToString() + "'";
                DataTable dt_SubChild = dvData.ToTable();
                #endregion
                sbitem_Parent.Append("<ul class='artc-vmenu'>");
                if (dvData.Count > 1)

                    for (int k = 0; k < dt_SubChild.Rows.Count; k++)
                    {
                        CRS += k + 1;
                        if (dt_SubChild.Rows[k]["SubChild_Name"].ToString() != "")
                        {
                            var URL = "";
                            if (dt_SubChild.Rows[k]["Navigation_URL"].ToString() != "")
                                URL = " OnClick='" + dt_SubChild.Rows[k]["Navigation_URL"].ToString() + "'";

                            if (CHECKfAB != 1 && dt_SubChild.Rows[k]["SubChild_Name"].ToString() != "AFTER SHIPPED")
                                sbitem_Parent.Append("<li id=" + CRS + "><a class='s' href'#about' " + URL + ">" + dt_SubChild.Rows[k]["SubChild_Name"].ToString() + "</a>");
                            else if (CHECKfAB == 2 && dt_SubChild.Rows[k]["SubChild_Name"].ToString() != "AFTER SHIPPED")
                                sbitem_Parent.Append("<li id=" + CRS + "><a class='s' href'#about' " + URL + " >" + dt_SubChild.Rows[k]["SubChild_Name"].ToString() + "</a>");

                            if (dt_SubChild.Rows[k]["SubChild_Name"].ToString() == "AFTER SHIPPED" && CHECKsHIPPED == 0)
                            {
                                sbitem_Parent.Append("<li id=" + CRS + "><a class='s' href'#about' " + URL + ">" + dt_SubChild.Rows[k]["SubChild_Name"].ToString() + "</a>");
                                CHECKsHIPPED += 1;
                            }
                        }
                        if (dt_SubChild.Rows[k]["SubChild_Name"].ToString() == "AFTER CUT")
                        {
                            CHECKfAB = 1;
                        }
                        else
                            CHECKfAB = 2;



                        DataView dvdvData = new DataView(dt_Child);
                        dvdvData.RowFilter = "SubChild_Name = '" + dt_SubChild.Rows[k]["SubChild_Name"].ToString() + "' and SubSubChild_Name<>''  ";
                        dvdvData.Sort = " SubSubChild_Name Asc";
                        DataTable dt_SubSubChild = dvdvData.ToTable();
                        int SubSubCount = dt_SubSubChild.Rows.Count;
                        //  int CRSubC = 0;
                        if (SubSubCount > 0)
                        {
                            sbitem_Parent.Append("<ul class='artcs-vmenu'>");

                            for (int z = 0; z < dt_SubSubChild.Rows.Count; z++)
                            {
                                //  CRSubC = z + 1;
                                #region 4rd Level
                                sbitem_Parent.Append("<li id=" + CRS + "><a class='g' href'#about'>" + dt_SubSubChild.Rows[z]["SubSubChild_Name"].ToString() + "</a>");
                                #endregion
                            }
                            sbitem_Parent.Append("</ul>");
                        }

                        sbitem_Parent.Append("</li>");
                    }
                sbitem_Parent.Append("</ul>");
                sbitem_Parent.Append("</li>");
            }
            sbitem_Parent.Append("</ul>");
            sbitem_Parent.Append("</li>");
        }
        return sbitem_Parent.ToString();
    }

    public static string GetMenu()
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        if (DID == "1")
            dt = WService.GetPermissions("buyerwise-performance", LoginName);

        Permissions = null;

        if (dt.Rows.Count > 0)
        {
            string str = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += dt.Rows[i]["PermissionName"].ToString().Trim().ToUpper() + ",";
            }
            str = str.TrimEnd(',');
            Permissions = str.Split(',');
            //BindMenu();
        }
        else
        {
        }
        return "";
    }
    #endregion
    #region GetKeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates
        , string BuyerID, string BrandID, string StyleID, string KeyNumber, string FabricID)
    {
        string Key_Nos = String.Empty;
        if (((IsPageLoadExecute == 1) || (Execute == "Yes" && IsPageLoadExecute == 0)) || IsStyle_KeyNumberEvent != 1 || ISonlyKey != 0)
        {
            try
            {

                IsPageLoadExecute = 0;
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                DataTable dt = new DataTable();

                cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
                cmd.Parameters.AddWithValue("@Premisses", Compcode);
                cmd.Parameters.AddWithValue("@Date", txt_DateTo);
                // if (span_DateFrom.Visible == true)
                cmd.Parameters.AddWithValue("@DateFrom", txt_DateFrom);
                //   else
                //  cmd.Parameters.AddWithValue("@DateFrom", null);
                if (RadioBtn_Dates == "0")
                    cmd.Parameters.AddWithValue("@IsPCD", 3);
                else if (RadioBtn_Dates == "3")
                    cmd.Parameters.AddWithValue("@IsPCD", 1);
                else if (RadioBtn_Dates == "1")
                    cmd.Parameters.AddWithValue("@IsPCD", 2);
                if (BuyerID != null && BuyerID != "0")
                    cmd.Parameters.AddWithValue("@Buyer", BuyerID);
                else
                    cmd.Parameters.AddWithValue("@Buyer", "");
                if (BrandID != null && BrandID != "0" && BrandID != "-Select-")
                    cmd.Parameters.AddWithValue("@Brand", BrandID);
                else
                    cmd.Parameters.AddWithValue("@Brand", "");

                if ((StyleID != "" && StyleID != "-Select-" && StyleID != "0"))
                    cmd.Parameters.AddWithValue("@Style", StyleID);
                else
                    cmd.Parameters.AddWithValue("@Style", "");
                if (KeyNumber != null && KeyNumber != "0" && KeyNumber != "-Select-")
                    cmd.Parameters.AddWithValue("@Key_NUmber", KeyNumber);
                else
                    cmd.Parameters.AddWithValue("@Key_NUmber", "");

                cmd.Parameters.AddWithValue("@ProductionPremises", "");

                cmd.Parameters.AddWithValue("@Description", "");
                if (FabricID != null && FabricID != "0" && FabricID != "-Select-")
                    cmd.Parameters.AddWithValue("@Fabric", FabricID);
                else
                    cmd.Parameters.AddWithValue("@Fabric", "");
                Key_Nos = cmd.ExecuteScalar().ToString();
                con.Close();
                Globle_KeyNumber = Key_Nos;
                IsStyle_KeyNumberEvent = 0;
            }
            catch
            {
            }
        }
        else if ((Execute == "No" && IsPageLoadExecute == 0) || IsStyle_KeyNumberEvent == 0)
        {
            Key_Nos = Globle_KeyNumber;
        }
        return Key_Nos.TrimEnd(',');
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
    #region DOWNLOADCOSTINGSUMMARY
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DOWNLOADCOSTINGSUMMARY(string KeyNumber)
    {
        //KeyNumber = "17-5916,17-9066,17-9080,17-9079,17-9081,17-9065,17-5739,16-1377,17-1367,17-1373,17-1375,17-1316,17-1550,17-9064,17-1082,17-1233,17-5675,17-0918,17-1425,17-0680,17-9082,17-5788,17-1569,17-1571,17-9078,17-3123,17-9075,17-9074,17-9068,17-9058,17-9059,17-9060,17-9061,17-0896,17-1157,17-1035,17-1554,17-9054,17-3061,17-0538";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_ShipStyleSummarytemp '" + KeyNumber + "'").Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        StringBuilder StrHTMl = new StringBuilder();
        StrHTMl.Append("<table border='1'> ");

        foreach (DataColumn col in dt.Columns)
        {
            StrHTMl.Append("<td>");
            StrHTMl.Append(col.ColumnName);
            StrHTMl.Append("</td>");
        }

        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            StrHTMl.Append("<tr>");

            foreach (DataColumn col in dt.Columns)
            {
                StrHTMl.Append("<td>");
                StrHTMl.Append(dr[col]);
                StrHTMl.Append("</td>");
                // row.Add(col.ColumnName, dr[col]);
            }
            StrHTMl.Append("</tr>");
            rows.Add(row);
        }
        StrHTMl.Append("</table>");
        return StrHTMl.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string OCRDATA(string Fdate, string TDate)
    {
        DataTable dt = new DataTable();

        string str = " Select stuff((Select ','+KEY_NUMBER  From Export_Order Where Not Final_Ship_date Is Null And IsNull(OCR_Mail_Flag,'') = 'Y'  ";
        str += "    And OCR_Mail_Auto = 'Y' And COnvert(Date, OCR_Mail_Auto_date) >= '" + Fdate + "' And COnvert(Date, OCR_Mail_Auto_date) <= '" + TDate + "' ";
        str += "  for xml path ('')),1,1,'') ";
        //string str = " Select stuff((Select ','+KEY_NUMBER  From Export_Order Where Not Final_Ship_date Is Null And IsNull(OCR_Mail_Flag,'') = 'Y'  ";
        //str += "    And OCR_Mail_Auto = 'Y' And COnvert(Date, Final_Ship_date) >= '" + Fdate + "' And COnvert(Date, Final_Ship_date) <= '" + TDate + "' ";
        //str += "  for xml path ('')),1,1,'') ";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_ShipStyleSummary '" + str + "'").Tables[0];
        //List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //Dictionary<string, object> row;
        //StringBuilder StrHTMl = new StringBuilder();
        //StrHTMl.Append("<table border='1'> ");

        //foreach (DataColumn col in dt.Columns)
        //{
        //    StrHTMl.Append("<td>");
        //    StrHTMl.Append(col.ColumnName);
        //    StrHTMl.Append("</td>");
        //}

        //foreach (DataRow dr in dt.Rows)
        //{
        //    row = new Dictionary<string, object>();
        //    StrHTMl.Append("<tr>");

        //    foreach (DataColumn col in dt.Columns)
        //    {
        //        StrHTMl.Append("<td>");
        //        StrHTMl.Append(dr[col]);
        //        StrHTMl.Append("</td>");
        //        // row.Add(col.ColumnName, dr[col]);
        //    }
        //    StrHTMl.Append("</tr>");
        //    rows.Add(row);
        //}
        //StrHTMl.Append("</table>");

        StringBuilder ReportString = new StringBuilder();

        ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=29>  <b style=''> OCR Report </b> <b> From </b> " + Fdate + " <b>To</b> " + TDate + "</td></tr>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;width:20px' >Sr. No.</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Key No</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Buyer</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Brand</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Style</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Desc</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Sample Merch.</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Prod Merch.</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;' >Qty</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;' >Cancel Qty</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Final Ship Date</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Ship Qty</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Acc. Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Acc. Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Prod. Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Prod. Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Other Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Other Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Total Budgeting</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Total Cost</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Sale</td>");

        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Total Cost</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Total Sale</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Discount</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Net</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Accessory</td>");

        ReportString.Append(" </tr> </thead> <tbody>");
        float CostPer = 0, ActualPer = 0, Discount = 0, NetPer = 0;
        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["BuyerAlias"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Brand"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["StyleNo"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["long_description"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["SMerchant"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["PMerchant"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Quantity"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Cancelled_Qty"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Final_Ship_Date"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Shipped_Quantity"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProductionBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProductionActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OtherBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OtherActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TCost"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Actual"].ToString() + "</td>");

                if (row["CostPer"].ToString() != "")
                    CostPer = float.Parse(row["CostPer"].ToString());

                if (row["ActualPer"].ToString() != "")
                    ActualPer = float.Parse(row["ActualPer"].ToString());

                if (row["Discount"].ToString() != "")
                    Discount = float.Parse(row["Discount"].ToString());

                if (row["NetPer"].ToString() != "")
                    NetPer = float.Parse(row["NetPer"].ToString());


                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + CostPer.ToString("###.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + ActualPer.ToString("###.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Discount.ToString("###.#") + "</td>");
                if (NetPer < 0)
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;color:red'  >" + NetPer.ToString("##0.0") + "</td>");
                else
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;color:Green' >" + NetPer.ToString("##0.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricLeftOverAmt"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryLeftOverAmt"].ToString() + "</td>");

                ReportString.Append(" </tr> ");
            }
        }
        ReportString.Append(" </table> ");
        return ReportString.ToString();
    }
    #endregion
    #region SessionCreator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string SessionCreator(string KeyNumber)
    {

        HttpContext.Current.Session["KeyNumbers"] = KeyNumber;

        return "";
    }
    #endregion
    #region GET OCR
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetOCRKeyNumber(string KeyNumber)
    {
        string KeyNos = "";
        DataTable dt = new DataTable();
        string str = "select * from OCR_Entry  where Key_Number in (Select item from Dbo.split('" + KeyNumber + "',','))";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            HttpContext.Current.Session["KeyNumbers"] = dt.Rows[0]["Key_Number"].ToString();
            KeyNos = dt.Rows[0]["Key_Number"].ToString();
        }
        else
        {
            KeyNos = "0";
        }
        return KeyNos;
    }
    #endregion
    #region Get All Preseelcted Data on LOad Event
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPresetting[] Get_PreSetting(string UserID)
    {
        DataTable dt = new DataTable();
        List<CPresetting> details = new List<CPresetting>();
        string strget = String.Empty;
        DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs ,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped from tbl_DefaultBuyers where User_ID='" + UserID + "'").Tables[0];

        foreach (DataRow dtrow in dtt.Rows)
        {
            CPresetting Pobj = new CPresetting();
            Pobj.BuyerIDs = dtrow["BuyerIDs"].ToString();
            Pobj.MerchantIDs = dtrow["MerchantIDs"].ToString();
            Pobj.Shipped_Days = dtrow["Shipped_Days"].ToString();
            Pobj.Unshipped_Days = dtrow["Unshipped_Days"].ToString();
            Pobj.Is_PositiveUnshipped = dtrow["Is_PositiveUnshipped"].ToString();

            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class CPresetting
    {
        public string BuyerIDs { get; set; }
        public string MerchantIDs { get; set; }
        public string Shipped_Days { get; set; }
        public string Unshipped_Days { get; set; }
        public string Is_PositiveUnshipped { get; set; }
    }
    #endregion
    #region Bind Grid Popup BudSummary
    [WebMethod]
    public static List<Dictionary<string, object>> GrdBudSummaryPopup(string KeyNumber, string GroupBy)
    {
        DataTable dt = new DataTable();
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '15-5379,15-5437,15-5438,15-5439,15-5446,15-5447,15-5458,15-5483,'").Tables[0];
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetGroupSummary '" + KeyNumber + "','" + GroupBy + "'").Tables[0];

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
    #region GET GetKeysFromStyle
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeysFromStyle(string Style)
    {
        DataTable dt = new DataTable();

        string str = "Select Stuff(( Select ',' + KEY_NUMBER from Export_Order inner join Style on Style.id=Export_Order.Style where Style.STYLENO in (Select item from Dbo.split('" + Style + "',',' )) Group By KEY_NUMBER for XML path('')),1,1,'') KEY_NUMBER ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        return dt.Rows[0]["KEY_NUMBER"].ToString();
    }

    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (LoginName == "" || LoginName == null || CompCode == null || CompCode == "" || PrmisesID == "" && PrmisesID == null)
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count == 0)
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

}

