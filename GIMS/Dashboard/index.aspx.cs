
using DataAccess;
using GIMS.Models;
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

public partial class Dashboard_index : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('StylewiseData.aspx', 'iframe');", true);
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('MenuIist.aspx', 'iframe');", true);
        var OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
        string StrOnline = "";
        //if (OnlinePort == "1")
        //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('/Dashboard/Dashboard.aspx', 'iframe');", true);
        //else
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('/PendingDashboard.aspx?ChangeMasterPage=true', 'iframe');", true);
        User_Right ur = new User_Right();
        General objGen = new General();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('" + ur.GetDashboardDefaultPage(objGen.GetUser()) + "', 'iframe');", true);
        // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "window.open('/DashBoardOrder', 'iframe');", true);
    }

    #region Bind Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            //Select 0 id,'' PREMISES,'' CompCode union All
            str = "  select id,PREMISES PREMISES,CompCode  from Premises where Active=1   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["CompCode"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select id,Alias from PTY_MT where [TYPE] ='Buyer' Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Alias"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindUser()
    {
        General objGen = new General();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select * from USER_RIGHT where  (( isnull(UserRole,'') <> '' and  '" + objGen.GetUser() + "' = 'AJAYGUPTA') OR [LOGIN] ='" + objGen.GetUser() + "' ) ORder by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            CCommon Common = new CCommon();
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Login"].ToString();

                details.Add(Common);
            }
            Common = new CCommon();
            Common.DataID = "Logout";
            Common.DataValue = "Logout";
            details.Add(Common);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] Bindbrand(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select id,brand from brand where buyer  in(select item from dbo.Split('" + Buyers + "',',')) Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["brand"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDivision(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select ID,Division from Division   where Buyer in(select item from dbo.Split('" + Buyers + "',',')) Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Division"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static void Relogin(string User, string LoginID, string REurl)
    {
        HttpContext.Current.Session["LoginName"] = User;
        HttpContext.Current.Session["UID"] = LoginID;
        //HttpContext.Current.Server.Transfer(REurl);     
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSeason()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select * from season Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["season"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDESC()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,DESC_1 from [DESCRIPTION] where isnull(Locked,'') <> 'Y'  Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["DESC_1"].ToString();
                Common.DataValue = dtrow["DESC_1"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProdMerchant()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,[User] from user_right where Dept=12  and USER_STATUS = 0 and id in (Select prodMERCHANDISER from EXPORT_ORDER where ShippedStatus = 0)  Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPdMerchant()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,[User] from user_right where Dept=12 and USER_STATUS = 0  and id in (Select MERCHANDISER from EXPORT_ORDER where ShippedStatus = 0)  Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindMenu()
    {
        General objGen = new General();
        var OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
        string StrOnline = "";
        if (OnlinePort == "1" && objGen.GetAdmin() == 0)
        {
            StrOnline = " and onlineFlag=1  ";
        }

        DataTable dtPremises = new DataTable();
        StringBuilder MenuStr = new StringBuilder();
        string strget = String.Empty;
        strget = " Select * from ol_tblmainmenu_Dashboard where Parent_Id = 0 and Active = 1 " + StrOnline;
        strget += " and id in  (Select Item from dbo.Split((Select Show+',' from OL_TBLMainMenu_DashBoard where   id in (Select MenuID  from TBL_USER_Permissions_DashBoard where  VIEW_PAGE = 1 and LOGIN_NAME ='" + HttpContext.Current.Session["LoginName"] + "') for xml path('')),',')) ";
        strget += " Order by ParentSeq";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        MenuStr.Append("  <ul class='menu'> ");

        if (OnlinePort != "1" || objGen.GetAdmin() == 1)
            MenuStr.Append(" <li class='sidebar-title'><a href='/PendingDashboard.aspx?ChangeMasterPage=true' target='iframe' class='sidebar-link'> <span>Pending Activity</span></a></li> ");
        // Main_MenuLevel++; Main Menu
        int MenuLevel = Main_MenuLevel;
        foreach (DataRow dtrow in dt.Rows)
        {
            //if (dtrow["URL"].ToString().ToString() == "")
            //{
            MenuStr.Append(" <li class='sidebar-item has-sub '> ");
            if (dtrow["URL"].ToString().ToString() == "")
                MenuStr.Append(" <a href='#' class='sidebar-link'> ");
            else
                MenuStr.Append(" <a href='" + dtrow["URL"].ToString().ToString() + "' class='sidebar-link' target='iframe'   > ");
            MenuStr.Append("    <i data-feather='home' width='20'></i> ");
            MenuStr.Append("       <span>" + dtrow["Menu_Name"].ToString() + "</span>  ");
            MenuStr.Append("  </a>  ");
            MenuStr.Append(BindSubMenu(dtrow["id"].ToString(), MenuLevel, dtrow["Addclass"].ToString()));
            MenuStr.Append(" </li>  ");
            //}
            //else
            //{
            //    MenuStr.Append(" <li class='sidebar-item active ' onClick='Li_Click(this)' >");
            //    MenuStr.Append("    <a href='" + dtrow["URL"].ToString().ToString() + "' target='iframe'  class='sidebar-link'><i data-feather='home' width='20'></i> <span>" + dtrow["Menu_Name"].ToString() + "</span></a>");
            //    MenuStr.Append(" </li>");
            //}
        }
        MenuStr.Append("  </ul> ");
        return MenuStr.ToString();
    }

    static int Main_MenuLevel = 0;

    public static string BindSubMenu(string parent_id, int MenuLevel, string Addclass)
    {
        General objGen = new General();
        var OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
        string StrOnline = "";
        if (OnlinePort == "1" && objGen.GetAdmin() == 0)
        {
            StrOnline = " and onlineFlag=1  ";
        }

        DataTable dtPremises = new DataTable();
        StringBuilder MenuStr = new StringBuilder();
        string strget = String.Empty;
        strget = "Select * from ol_tblmainmenu_Dashboard where Parent_Id = " + parent_id + " and Active = 1 " + StrOnline;
        strget += " and id in  (Select Item from dbo.Split((Select Show+',' from OL_TBLMainMenu_DashBoard where id in (Select MenuID  from TBL_USER_Permissions_DashBoard where  VIEW_PAGE = 1 and  LOGIN_NAME ='" + HttpContext.Current.Session["LoginName"] + "') for xml path('')),',')) ";
        strget += " Order by ParentSeq";
        DataTable dtSub = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        if (dtSub.Rows.Count > 0)
        {
            MenuStr.Append("<ul class='submenu level-" + MenuLevel + " " + Addclass + "' menulevel='level-" + MenuLevel + "' >");
            MenuLevel++;
            foreach (DataRow dtrow in dtSub.Rows)
            {
                if (dtrow["URL"].ToString().ToString() == "")
                {
                    MenuStr.Append(" <li class='sidebar-item  has-sub'>");
                    MenuStr.Append(" <a href='#' class='sidebar-link'>  <span>" + dtrow["Menu_Name"].ToString() + "</span>  </a> ");
                    MenuStr.Append(BindSubMenu(dtrow["ID"].ToString(), MenuLevel, dtrow["Addclass"].ToString()));
                    MenuStr.Append(" </li>");
                }
                else
                {
                    MenuStr.Append(" <li  onClick='Li_Click(this)' >");
                    MenuStr.Append("    <a href='" + dtrow["URL"].ToString().ToString() + "' target='iframe'>" + dtrow["Menu_Name"].ToString() + "</a>");
                    MenuStr.Append(" </li>");
                }
            }
            MenuStr.Append("</ul>");
        }

        return MenuStr.ToString();

    }

    #region Bind Dashboard
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindUnshippedOrder()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        str = " Select	Case when SSD.FIRST_DELIVERY_DATE <= GETDATE() then 'Till Month' ";
        str += " 	when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
        str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
        str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
        str += " 		else 'After'+ DATENAME(month,DateAdd(m,3,GETDATE()))  end DName";
        str += " 		, sum(FIRST_QUANTITY - isnull(Shipped_Quantity,0))  Qty ";
        str += " , Max(Case when SSD.FIRST_DELIVERY_DATE <= GETDATE() then 0  	";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then 1  ";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then 2 ";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then 3  ";
        str += " else 4 end ) ";
        str += "from Style_Size_Delivery SSD ";
        str += " 		Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number";
        str += " 		Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
        str += "where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0";
        str += "Group by Case when SSD.FIRST_DELIVERY_DATE <= GETDATE() then 'Till Month' ";
        str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
        str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
        str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  ";
        str += " 		else 'After'+ DATENAME(month,DateAdd(m,3,GETDATE()))  end ";
        str += "Order by 3";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["DName"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["Qty"].ToString());
            details.Add(StKey);
        }
        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindSaleYear()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "Select DATENAME(month,Ch_Ord_Dt) Mnth,round(sum(amt_inr),0) amt_inr,Month(Ch_Ord_Dt) MnthNo  from ";
        str += " ( ";
        str += "	Select  P.Ch_Ord_Dt,sum(S.amt_inr) amt_inr from Production P Left join SHP_DETAIL S on S.prod_ref_id = P.id ";
        str += "	where P.poProcessType = 31 ";
        str += "	Group by P.Ch_Ord_Dt ";
        str += "	Union ";
        str += "	Select S.Challan_Dt,sum(S.amt_inr) amt_inr from ShipTab S ";
        str += "	Group by S.Challan_Dt ";
        str += " ) a where Ch_Ord_Dt Between ('01-Jan-' + cast(Year(getdate()) as varchar(4)) ) and GetDate() ";
        str += " Group by  DATENAME(month,Ch_Ord_Dt),Month(Ch_Ord_Dt)  ";
        str += "  Order by Month(Ch_Ord_Dt) ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["Mnth"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["amt_inr"].ToString()) / 10000000;
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindSale()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "Select Convert(varchar, Ch_Ord_Dt,106) Ch_Ord_Dt,round(sum(amt_inr),0) amt_inr from ";
        str += " ( ";
        str += "	Select  P.Ch_Ord_Dt,sum(S.amt_inr) amt_inr from Production P Left join SHP_DETAIL S on S.prod_ref_id = P.id ";
        str += "	where P.poProcessType = 31 ";
        str += "	Group by P.Ch_Ord_Dt ";
        str += "	Union ";
        str += "	Select S.Challan_Dt,sum(S.amt_inr) amt_inr from ShipTab S ";
        str += "	Group by S.Challan_Dt ";
        str += " ) a where Ch_Ord_Dt Between '" + DateTime.Now.AddDays(-10).ToString("dd-MMM-yyyy") + "' and '" + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy") + "'";
        str += " Group by Ch_Ord_Dt";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["Ch_Ord_Dt"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["amt_inr"].ToString());
            details.Add(StKey);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindEff()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "    Select PlanDate, ";
        str += "	round(  sum(ProdQty * Eo.SMV * 100) / (sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (	isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60),0) Eff ";
        str += " from  Vw_IE_Cst_Summary_Cost S     ";
        str += "    Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER		 ";
        str += " where    DATEADD(dd,-8,Getdate() ) <= S.PlanDate and Department  ='SEWING'    ";
        str += " Group by PlanDate ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["PlanDate"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["Eff"].ToString());
            details.Add(StKey);
        }

        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindDelayOrder()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = " ";
        str += " Select  ";
        str += " Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(DateAdd(m,-4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(DateAdd(m,-4,GETDATE())) then 'Before Month'  ";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " else DATENAME(month,SSD.FIRST_DELIVERY_DATE) end DName ,";
        str += " case when (sum(SSD.FIRST_QUANTITY)-sum(SSD.Shipped_Quantity)) > 0 then sum(SSD.FIRST_QUANTITY)-sum(SSD.Shipped_Quantity) else 0 end ShortShipped,";
        str += " Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(DateAdd(m,-4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(DateAdd(m,-4,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-3,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-2,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-1,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE) 		";
        str += " else MONTH(SSD.FIRST_DELIVERY_DATE) end Short";
        str += " from Style_Size_Delivery SSD  	";
        str += " Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		";
        str += " Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
        str += " where Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0  and SSD.STATUS in ('Un Shipped','Partial')";
        str += " and SSD.BUYER_DELIVERY_DATE < getdate()		";
        str += " Group by Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(DateAdd(m,-4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(DateAdd(m,-4,GETDATE())) then 'Before Month'  ";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  		";
        str += " else DATENAME(month,SSD.FIRST_DELIVERY_DATE) end , ";
        str += " Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(DateAdd(m,-4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(DateAdd(m,-4,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)";
        str += " 	when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-3,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)  	";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-2,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE)  ";
        str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,-1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,-1,GETDATE())) then MONTH(SSD.FIRST_DELIVERY_DATE) 	";
        str += " else MONTH(SSD.FIRST_DELIVERY_DATE) end";
        str += " Order by 3 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["DName"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["ShortShipped"].ToString());
            details.Add(StKey);
        }

        return details.ToArray();
    }
    public class CKeyDet
    {
        public string Name { get; set; }
        public long Amount { get; set; }
    }

    #endregion

}