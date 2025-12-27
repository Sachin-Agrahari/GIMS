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

public partial class Dashboard_StylewiseData : System.Web.UI.Page
{
    public static string[] Permissions;
    public static string LoginName { get; set; }

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        LoginName = Session["LoginName"].ToString();

        var Buyer = "";
        if (Request.QueryString["Buyer"] != null)
            Buyer = Request.QueryString["Buyer"].ToString();

        var PDMerchant = "";
        if (Request.QueryString["PDMerchant"] != null)
            PDMerchant = Request.QueryString["PDMerchant"].ToString();

        var GraphType = "0";
        if (Request.QueryString["GraphType"] != null)
            GraphType = Request.QueryString["GraphType"].ToString();

        var CompCode = "";
        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallOrderMethod('" + Buyer + "','" + GraphType + "','" + CompCode + "','" + PDMerchant + "');", true);
        GetMenu();
    }

    #region Bind Menu
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindOrderMenu()
    {

        string str = "select ID,Parent_Name,Child_Name,isnull(SubChild_Name,'') SubChild_Name,isnull(SubSubChild_Name,'') SubSubChild_Name,isnull(Navigation_URL,'') Navigation_URL  from OL_BudgetingMenu ";
        str += " where Is_Active=1 AND Is_Deleted=0 Order By Parent_OrderNo ASC,Child_OrderNo ASC,SUBChild_OrderNo,SubSubChild_Name ASC ";
        str += " select Is_Active from Ol_IPAddressPermissions where  UPPER(LTRIM(RTRIM(PageName)))='BUYERWISE-PERFORMANCE' ";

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

    #region Bind Grid BudSummary
    //[WebMethod]
    //public static List<Dictionary<string, object>> GrdBudSummary(string KeyNumber) 
    [WebMethod]
    public static List<Dictionary<string, object>> GrdBudSummary(string ShippedStatus, string Compcode, string txt_DateFrom, string txt_DateTo
         , string BuyerID, string BrandID, string Merchandiser, string ProdMerchant, string Division, string Season, string DESCRIPTION, string GraphType)
    {

        DataTable dt = new DataTable();
        string Key_Nos = String.Empty;

        string str = "Sp_SaleGraph '" + txt_DateFrom + "' ,'" + txt_DateTo + "' ,'Style','" + Compcode + "','"
            + BuyerID + "','" + Merchandiser + "','" + ProdMerchant + "','" + BrandID + "','" + Division + "','" + Season + "','" + DESCRIPTION + "'," + GraphType + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Key_Nos = dt.Rows[0][0].ToString();


        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '15-5379,15-5437,15-5438,15-5439,15-5446,15-5447,15-5458,15-5483,'").Tables[0];
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '" + Key_Nos + "'").Tables[0];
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

    #region GetKeyNumber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string ShippedStatus, string Compcode, string txt_DateFrom, string txt_DateTo
        , string BuyerID, string BrandID, string Merchandiser, string ProdMerchant, string Division, string Season, string DESCRIPTION, string GraphType)
    {
        string Key_Nos = String.Empty;

        string str = "Sp_SaleGraph '" + txt_DateFrom + "' ,'" + txt_DateTo + "' ,'Style','" + Compcode + "','"
            + BuyerID + "','" + Merchandiser + "','" + ProdMerchant + "','" + BrandID + "','" + Division + "','" + Season + "','" + DESCRIPTION + "'," + GraphType + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            Key_Nos = dt.Rows[0][0].ToString();

        //if (((IsPageLoadExecute == 1) || (Execute == "Yes" && IsPageLoadExecute == 0)) || IsStyle_KeyNumberEvent != 1 || ISonlyKey != 0)
        //{
        //try
        //{

        //    IsPageLoadExecute = 0;
        //    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        //    SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    con.Open();
        //    DataTable dt = new DataTable();

        //    cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
        //    cmd.Parameters.AddWithValue("@Premisses", Compcode);
        //    cmd.Parameters.AddWithValue("@Date", txt_DateTo);
        //    if (span_DateFrom.Visible == true)
        //        cmd.Parameters.AddWithValue("@DateFrom", txt_DateFrom);
        //    else
        //        cmd.Parameters.AddWithValue("@DateFrom", null);
        //    if (RadioBtn_Dates == "0")
        //        cmd.Parameters.AddWithValue("@IsPCD", 3);
        //    else if (RadioBtn_Dates == "3")
        //        cmd.Parameters.AddWithValue("@IsPCD", 1);
        //    else if (RadioBtn_Dates == "1")
        //        cmd.Parameters.AddWithValue("@IsPCD", 2);
        //    if (BuyerID != null && BuyerID != "0")
        //        cmd.Parameters.AddWithValue("@Buyer", BuyerID);
        //    else
        //        cmd.Parameters.AddWithValue("@Buyer", "");
        //    if (BrandID != null && BrandID != "0" && BrandID != "-Select-")
        //        cmd.Parameters.AddWithValue("@Brand", BrandID);
        //    else
        //        cmd.Parameters.AddWithValue("@Brand", "");

        //    if ((StyleID != "" && StyleID != "-Select-" && StyleID != "0"))
        //        cmd.Parameters.AddWithValue("@Style", StyleID);
        //    else
        //        cmd.Parameters.AddWithValue("@Style", "");
        //    if (KeyNumber != null && KeyNumber != "0" && KeyNumber != "-Select-")
        //        cmd.Parameters.AddWithValue("@Key_NUmber", KeyNumber);
        //    else
        //        cmd.Parameters.AddWithValue("@Key_NUmber", "");

        //    cmd.Parameters.AddWithValue("@ProductionPremises", "");

        //    cmd.Parameters.AddWithValue("@Description", "");
        //    if (FabricID != null && FabricID != "0" && FabricID != "-Select-")
        //        cmd.Parameters.AddWithValue("@Fabric", FabricID);
        //    else
        //        cmd.Parameters.AddWithValue("@Fabric", "");
        //    Key_Nos = cmd.ExecuteScalar().ToString();
        //    con.Close();
        //    Globle_KeyNumber = Key_Nos;
        //    IsStyle_KeyNumberEvent = 0;
        //}
        //catch
        //{
        //}
        //}
        //else if ((Execute == "No" && IsPageLoadExecute == 0) || IsStyle_KeyNumberEvent == 0)
        //{
        //    Key_Nos = Globle_KeyNumber;
        //}
        return Key_Nos.TrimEnd(',');
    }
    #endregion

}