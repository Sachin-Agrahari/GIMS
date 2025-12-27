using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
using Microsoft.Ajax.Utilities;
using System.Text;

[System.Web.Script.Services.ScriptService]
public partial class ExportOrder_BuyerOrder_ConsolidateManage : System.Web.UI.Page 
{
    public static string Compcode;
    public static string LoginUser;
    public static string Buyer;
    public static string Style;
    public static string TDate;
    public static string CompCodeR;
    public static string Merchant;
    public static string FDate;
    public static string IsProjected;


    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string SMV = "0", FormType = "0";
        Compcode = Session["CookieConnection"].ToString();
        LoginUser = Session["LoginName"].ToString();

        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }

        if (Request.QueryString["TDate"] != null)
        {
            TDate = Request.QueryString["TDate"].ToString();
        }
        if (Request.QueryString["FDate"] != null)
        {
            FDate = Request.QueryString["FDate"].ToString();
        }
        if (Request.QueryString["IsProjected"] != null)
        {
            //IsProjected = Request.QueryString["IsProjected"].ToString();
            IsProjected = "1";
        }
        if (Request.QueryString["CompCode"] != null)
        {
            CompCodeR = Request.QueryString["CompCode"].ToString();
        }
        if (Request.QueryString["Buyer"] != null)
        {
            Buyer = "AEO";
            // Buyer = Request.QueryString["Buyer"].ToString();
        }
        if (Request.QueryString["Merchant"] != null)
        {
            Merchant = Request.QueryString["Merchant"].ToString();
        }
        if (Request.QueryString["SMV"] != null)
        {
            SMV = Request.QueryString["SMV"].ToString();
        }
        if (Request.QueryString["FormType"] != null)
        {
            FormType = Request.QueryString["FormType"].ToString();
        }

        string AddPer = "0";
        string RepPer = "0";

        DataTable dtt = new DataTable();
        dtt = ggService.GetPermissions("BUYERORDER SEARCH", LoginUser);

        DataView DvPermission = dtt.DefaultView;
        DvPermission.RowFilter = "PermissionName = 'ADD BUYER ORDER' ";
        if (DvPermission.Count > 0)
        {
            AddPer = "1";
        }
        DataView DvRepPermission = dtt.DefaultView;
        DvRepPermission.RowFilter = "PermissionName = 'REPORT BUYER ORDER'";
        if (DvRepPermission.Count > 0)
        {
            RepPer = "1";
        }

        if (SMV == "1")
        {
            AddPer = "0";
            RepPer = "0";
        }
        var help = 0;
        if (LoginUser.ToUpper() == "DEVELOPER" || LoginUser.ToUpper() == "DILLIP" || LoginUser.ToUpper() == "AJAYGUPTA")
        {
            help = 1;
        }
        RepPer = "0";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginUser + "','" + Style + "','" + TDate + "','" +
            FDate + "','" + IsProjected + "','" + CompCodeR + "','" + Buyer + "','" + Merchant + "','" + AddPer
            + "','" + RepPer + "','" + SMV + "','" + FormType + "'," + help + ");", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerName[] BindDatatable(string WithImage, string Buyer, string KeyNumber, string StyleFilter, string Compcode, string CompCodeR, string IsProjected, string Merchant, string Style, string LoginUser, string YearSelected)
    {
        DataTable dt = new DataTable();
        List<BuyerName> details = new List<BuyerName>();
        string str = "sp_BuyerOrderSearch '','','" + IsProjected + "','" + 0 + "','" + Compcode + "','" + Buyer + "','" + Style + "','','','" + YearSelected + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerName user = new BuyerName();
            user.Id = dtrow["DataID"].ToString();
            user.Buyer_Name = dtrow["DataValue"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    public class BuyerName
    {
        public string Id { get; set; }
        public string Buyer_Name { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyle[] BindDataStyle(string WithImage, string Buyer, string KeyNumber, string StyleFilter, string Compcode, string CompCodeR, string IsProjected, string Merchant, string Style, string LoginUser, string YearSelected)
    {
        DataTable dt = new DataTable();
        List<CStyle> details = new List<CStyle>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "sp_BuyerOrderSearch '','','" + IsProjected + "','" + 1 + "','" + Compcode + "','" + Buyer + "','','','" + KeyNumber + "','" + YearSelected + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dtrow in dt.Rows)
            {
                CStyle user = new CStyle();
                user.Id = dtrow["DataID"].ToString();
                user.Style = dtrow["DataValue"].ToString();
                details.Add(user);
            }

        }
        return details.ToArray();
    }
    public class CStyle
    {
        public string Id { get; set; }
        public string Style { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyNum[] bindKeynum(string WithImage, string Buyer, string KeyNumber, string StyleFilter, string Compcode, string CompCodeR, string IsProjected, string Merchant, string Style, string LoginUser, string YearSelected)
    {
        DataTable dt = new DataTable();
        List<CKeyNum> details = new List<CKeyNum>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "sp_BuyerOrderSearch '','','" + IsProjected + "','" + 2 + "','" + Compcode + "','" + Buyer + "','','','','" + YearSelected + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


            foreach (DataRow dtrow in dt.Rows)
            {
                CKeyNum user = new CKeyNum();
                user.Id = dtrow["DataID"].ToString();
                user.Keynumber = dtrow["DataValue"].ToString();
                details.Add(user);
            }

        }
        return details.ToArray();
    }
    public class CKeyNum
    {
        public string Id { get; set; }
        public string Keynumber { get; set; }
    }

    [WebMethod]
    public static List<Dictionary<string, object>> GetJgird(string Year, string Buyer, string Style, string Keynumber)
    {
        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[6];
        paramsToStore[0] = new SqlParameter("@Premisses", SqlDbType.NVarChar);
        paramsToStore[0].Size = 20;
        paramsToStore[0].Value = Compcode;

        paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = Buyer;

        paramsToStore[2] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = (Style == "0" ? "" : Style);// ""; 

        paramsToStore[3] = new SqlParameter("@Key_NUmber", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = (Keynumber == "--Select--" ? "" : Keynumber);// "";

        paramsToStore[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = Year; //"15-";

        paramsToStore[5] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = LoginUser; // "DEVELOPER";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BuyerOrderFilterCase", paramsToStore).Tables[0];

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

    #region Bind Financial Year
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static FinDetail[] BindFinDetail()
    {

        DataTable dt = new DataTable();
        List<FinDetail> details = new List<FinDetail>();

        string str = "Select Id,Short_name,Active from Financial_Master";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            FinDetail FinDet = new FinDetail();
            FinDet.Id = dtrow["Id"].ToString();
            FinDet.FinYear = dtrow["Short_name"].ToString();
            FinDet.Active = dtrow["Active"].ToString();
            details.Add(FinDet);
        }

        return details.ToArray();
    }
    public class FinDetail
    {
        public string Id { get; set; }
        public string FinYear { get; set; }
        public string Active { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)] //, string Compcode, string CompCodeR, string IsProjected, string Merchant, string Style
    public static string BindData(string WithImage, string Buyer, string KeyNumber, string StyleFilter, string Compcode, string CompCodeR, string IsProjected, string Merchant
        , string Style, string LoginUser, string YearSelected, string SortBy, string SortType, string SMV, string FormType)
    {
        GGWebService ggService = new GGWebService();
        StringBuilder sBulid = new StringBuilder();
        int ID = 0;
        string ImageCheck = "";
        int CountMerchant = 1;
        string MerchantName = "";
        int CountPremises = 1;
        string PremisesName = "";

        try
        {
            if (KeyNumber != "" || StyleFilter != "")
            {
                Buyer = "0";
            }
            string str2 = "";
            str2 = "sp_BuyerOrderSearch '','','" + IsProjected + "','" + 3 + "','" + Compcode + "','" + Buyer + "','" + StyleFilter + "','','" + KeyNumber + "','" + YearSelected + "'," + SMV + ",'" + LoginUser + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

            DataTable dt_filtered = new DataTable();
            DataView dv1 = dt.DefaultView;

            int sort1 = 1;
            int sort2 = 1;
            int sort3 = 1;
            int sort4 = 1;
            int sort5 = 1;
            int sort6 = 1;
            int sort7 = 1;
            int sort8 = 1;
            int sort9 = 1;
            int sort10 = 1;
            int sort11 = 1;
            int sort12 = 1;

            if (SortBy != "")
            {
                if (SortType == "1")
                    dv1.Sort = SortBy + " Asc";
                else
                    dv1.Sort = SortBy + " Desc";
                dt_filtered = dv1.ToTable();
            }
            else
            {
                dv1.Sort = "Merchant Asc";
                dt_filtered = dv1.ToTable();
            }

            if (SortBy == "Merchant" && SortType == "2")
                sort1 = 2;
            if (SortBy == "PREMISES" && SortType == "2")
                sort2 = 2;
            if (SortBy == "Alias" && SortType == "2")
                sort3 = 2;
            if (SortBy == "STYLENO" && SortType == "2")
                sort4 = 2;
            if (SortBy == "brand" && SortType == "2")
                sort5 = 2;
            if (SortBy == "DESCRIPTION" && SortType == "2")
                sort6 = 2;
            if (SortBy == "QUANTITY" && SortType == "2")
                sort7 = 2;
            if (SortBy == "TYPE" && SortType == "2")
                sort8 = 2;
            if (SortBy == "Currency_Type" && SortType == "2")
                sort9 = 2;
            if (SortBy == "ord_rate" && SortType == "2")
                sort10 = 2;
            if (SortBy == "ExFactDateSort" && SortType == "2")
                sort11 = 2;
            if (SortBy == "DeliveryDateSort" && SortType == "2")
                sort12 = 2;

            DataTable dtt = new DataTable();

            int UpdatePer = 0;
            int HandOver = 0;
            int BOM = 0;
            int ORDERBREAKUP = 0;
            int SIZEBREAKUP = 0;
            int ShippedStatus = 0;
            int OrderReport = 0;
            int Budgeting = 0;
            int UPLOADDOCUMENT = 0;
            int THREAD_CALCULATIONCopy = 0;
            int KeySetting = 0;
            int PoConfirmation = 0;

            if (SMV != "1")
            {
                dtt = ggService.GetPermissions("BUYERORDER SEARCH", LoginUser);
                DataView UDvPermission = new DataView();
                UDvPermission = dtt.DefaultView;
                UDvPermission.RowFilter = "PermissionName = 'UPDATE BUYER ORDER' ";

                if (UDvPermission.Count > 0)
                {
                    UpdatePer = 1;
                }

                DataView DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;

                DvPerHandOver.RowFilter = "PermissionName = 'HANDOVER' ";
                if (DvPerHandOver.Count > 0)
                {
                    HandOver = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'BOM' ";
                if (DvPerHandOver.Count > 0)
                {
                    BOM = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'ORDERBREAKUP' ";
                if (DvPerHandOver.Count > 0)
                {
                    ORDERBREAKUP = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'SIZEBREAKUP' ";
                if (DvPerHandOver.Count > 0)
                {
                    SIZEBREAKUP = 1;
                }    
                
                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'THREAD_CALCULATIONCopy' ";
                if (DvPerHandOver.Count > 0)
                {
                    THREAD_CALCULATIONCopy = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'PO CONFIRMATION' ";
                if (DvPerHandOver.Count > 0)
                {
                    PoConfirmation = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'Budgeting' ";
                if (DvPerHandOver.Count > 0)
                {
                    Budgeting = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'REPORT BUYER ORDER' ";
                if (DvPerHandOver.Count > 0)
                {
                    OrderReport = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'SHIPPEDSTATUSUPDATION' ";
                if (DvPerHandOver.Count > 0)
                {
                    ShippedStatus = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'UPLOAD DOCUMENT' ";
                if (DvPerHandOver.Count > 0)
                {
                    UPLOADDOCUMENT = 1;
                }

                DvPerHandOver = new DataView();
                DvPerHandOver = dtt.DefaultView;
                DvPerHandOver.RowFilter = "PermissionName = 'KEYSETTING' ";
                if (DvPerHandOver.Count > 0)
                {
                    KeySetting = 1;
                }

            }

            HiddenField UserRightd = new HiddenField();

       //     string str = "";

            sBulid.Append(" <table id='MainTable' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            sBulid.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:22px;'>");
            sBulid.Append(" <td align='left' valign='middle' style='font-weight: bold'>S.No.</td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold'>Merchant Name");

            sBulid.Append(" <img id='ImgSortMerchant' src='/images/Sort" + sort1 + ".png' class='SortImage' onclick='SortFunction(this,\"Merchant\");' /> </td>");

            if ((Buyer != null && CompCodeR == null) || Merchant != null)
            {
                sBulid.Append(" <td align='left' valign='top' style='font-weight: bold'>Premises<br/>Prod Premises");
                sBulid.Append(" <img id='ImgSortPREMISES' src='/images/Sort" + sort2 + ".png' class='SortImage' onclick='SortFunction(this,\"PREMISES\");' /> </td>");
            }

            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Buyer");
            sBulid.Append(" <img id='ImgSortBuyer' src='/images/Sort" + sort3 + ".png' class='SortImage' onclick='SortFunction(this,\"Alias\");' /> </td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:left'>Style No");
            sBulid.Append("   <img id='ImgSortStyle' src='/images/Sort" + sort4 + ".png' class='SortImage' onclick='SortFunction(this,\"STYLENO\");'/></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:left;  width: 70px;'>Key#<br/> Entry Date</td>");

            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:left'>Brand ");
            sBulid.Append(" <img id='ImgSortStyle' src='/images/Sort" + sort5 + ".png' class='SortImage'  onclick='SortFunction(this,\"brand\");'/></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Gar. Des. ");
            sBulid.Append("  <img id='ImgSortDesc' src='/images/Sort" + sort6 + ".png' class='SortImage' onclick='SortFunction(this,\"DESCRIPTION\");' /></td>");
            sBulid.Append(" <td align='right' valign='top' style='font-weight: bold;text-align:center'>Quantity  ");
            sBulid.Append(" <img id='ImgSortQuantity' src='/images/Sort" + sort7 + ".png' class='SortImage' onclick='SortFunction(this,\"QUANTITY\");' /></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Unit ");
            sBulid.Append(" <img id='ImgSortUnit' src='/images/Sort" + sort8 + ".png' class='SortImage' onclick='SortFunction(this,\"TYPE\");' /></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Currency ");
            sBulid.Append(" <img id='ImgSortCurrency' src='/images/Sort" + sort9 + ".png' class='SortImage' onclick='SortFunction(this,\"Currency_Type\");'/></td>");
            sBulid.Append(" <td align='right' valign='top' style='font-weight: bold;text-align:center;width:60px;display:none'> Rate");
            sBulid.Append("    <img id='ImgSortRate' src='/images/Sort" + sort10 + ".png' class='SortImage' onclick='SortFunction(this,\"ord_rate\");'/></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Ex-Factory Date ");
            sBulid.Append("   <img id='ImgSortExDate' src='/images/Sort" + sort11 + ".png' class='SortImage' onclick='SortFunction(this,\"ExFactDateSort\");'/></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>Delivery Date ");
            sBulid.Append("  <img id='ImgSortDelDate' src='/images/Sort" + sort12 + ".png' class='SortImage' onclick='SortFunction(this,\"DeliveryDateSort\");'/></td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center; display:none'>Mode</td>");
            sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'></td>");

            //sBulid.Append(" <td align='left' valign='top' style='font-weight: bold;text-align:center'>BOM</td>";


            sBulid.Append(" </tr>");

            if (dt.Rows.Count > 0)
            {
                // DataTable dt_uniqe = new DataTable();
                // dt_uniqe = dt.DefaultView.ToTable(true, "Merchant");

                //for (int j = 0; j < dt_filtered.Rows.Count; j++)
                //{
                //  DataView dv = new DataView(dt);
                //  dv.RowFilter = "Merchant='" + dt_uniqe.Rows[j]["Merchant"].ToString() + "'";
                //  DataTable dt_filtered = dv.ToTable();



                for (int i = 0; i < dt_filtered.Rows.Count; i++)
                {
                    ID++;
                    string Imagenull = "0";
                    string IMG = dt_filtered.Rows[i]["ImageID"].ToString();
                    ImageCheck = "select Case When Not spec_sheet Is Null Then 1 Else 0 End ImgE, spec_sheet from style_specsheet where id = " + IMG + "";
                    DataTable Imgdt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ImageCheck).Tables[0];
                    if (Imgdt.Rows.Count > 0)
                    {
                        Imagenull = Imgdt.Rows[0]["ImgE"].ToString();
                    }
                    string PREMISES = dt_filtered.Rows[i]["PREMISES"].ToString();

                    string style = "";
                    if (dt_filtered.Rows[i]["Projected"].ToString() == "1")
                    {
                        style = " Style='background-color: #0ff3;' ";
                    }

                    if (dt_filtered.Rows[i]["ShippedStatus"].ToString() == "1")
                    {
                        style = " Style='background-color: #33961f33;' ";
                    }

                    if (dt_filtered.Rows[i]["ShippedStatus"].ToString() == "2")
                    {
                        style = " Style='background-color: #f5c1c1;' ";
                    }

                    sBulid.Append("<tr " + style + ">");
                    sBulid.Append("<td align='center' valign='top'>" + (i + 1) + " </td>");

                    if (MerchantName != dt_filtered.Rows[i]["Merchant"].ToString())
                    {
                        //str = str.Replace("MerchantRowspan", CountMerchant.ToString());
                        sBulid.Replace("MerchantRowspan", CountMerchant.ToString());
                        CountMerchant = 1;

                        sBulid.Append("<td align='left' valign='middle' Style='Font-weight:bold' Rowspan='MerchantRowspan'>");
                        sBulid.Append(" " + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");
                        MerchantName = dt_filtered.Rows[i]["Merchant"].ToString();
                    }
                    else
                    {
                        CountMerchant += 1;
                    }

                    if (PremisesName != dt_filtered.Rows[i]["PREMISES"].ToString())
                    {
                        //str = str.Replace("PremisesRowspan", CountPremises.ToString());
                        sBulid.Replace("PremisesRowspan", CountPremises.ToString());
                        CountPremises = 1;
                        sBulid.Append("<td align='left' valign='middle' Rowspan='PremisesRowspan'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");

                        PremisesName = dt_filtered.Rows[i]["PREMISES"].ToString();
                    }
                    else
                    {
                        CountPremises += 1;
                    }

                    sBulid.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Alias"].ToString() + " </td>");

                    if (FormType == "3")
                    {
                        sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'><img src='../../images/GridView.jpg' style='width:20px;' onclick='GroupStyleReport(" + dt_filtered.Rows[i]["StyleID"].ToString() + ")' /> " + dt_filtered.Rows[i]["STYLENO"].ToString() + "</td>");
                    }
                    else if (UpdatePer == 1 )
                    {
                        sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'><a target='_blank'  href='/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1'>" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</a></td>");
                    }
                    else
                    { 
                        sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</td>");
                    }
                    sBulid.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "<br/> " + dt_filtered.Rows[i]["EntryDate"].ToString() + " </td>");
               
                    sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["brand"].ToString() + " </td>");
                    if (Imagenull == "0")
                    {
                        sBulid.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "</td>");
                    }
                    else
                    {
                        sBulid.Append("<td align='left' valign='top'><a style='display:none' id='ImageID-" + ID + "' href='ImageHander.ashx?ImgID=" + IMG + "'></a><a onmouseover='MouseOver(" + ID + ",event)' onmouseout='MouseOut(" + ID + ",event)' href='javascript:void(0)'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "<a></td>");
                    }

                    //if (UpdatePer == 1)
                    //{
                    //    sBulid.Append("<td align='right' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'><a target='_blank'  href='/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1&Qty=1'>" + dt_filtered.Rows[i]["QUANTITY"].ToString() + "</a> </td>";
                    //}
                    //else
                    //{
                    sBulid.Append("<td align='right' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["QUANTITY"].ToString() + "</td>");
                    //}

                    // sBulid.Append("<td align='right' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["QUANTITY"].ToString() + " </td>";
                    sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["TYPE"].ToString() + " </td>");
                    sBulid.Append("<td align='left onmouseout='MouseOutTD(" + ID + ",event)'' valign='top'>" + dt_filtered.Rows[i]["Currency_Type"].ToString() + " </td>");
                    sBulid.Append("<td align='right' style='display:none' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'><span Style='font-size:xx-small;font-style: italic'>" + dt_filtered.Rows[i]["Approx"].ToString() + "</span> " + dt_filtered.Rows[i]["ord_rate"].ToString() + " </td>");
                    sBulid.Append("<td align='left' onmouseout='MouseOutTD(" + ID + ",event)' valign='top'>" + dt_filtered.Rows[i]["ExFactDate"].ToString() + " </td>");
                    sBulid.Append("<td align='left'  valign='top'>" + dt_filtered.Rows[i]["DeliveryDate"].ToString() + " </td>");
                    sBulid.Append("<td align='left' valign='top' style='display:none'>" + dt_filtered.Rows[i]["FIRST_Mode"].ToString() + " </td>");

                    sBulid.Append("<td align='center' valign='top' style='min-width:80px;width:auto;white-space:nowrap'>");

                    sBulid.Append("<div  Class='Option' style='float:right;' >");
                    sBulid.Append("<ul>");
                    sBulid.Append("<li id='Option' >Option");
                    sBulid.Append("<ul style='width: 150px;'>");
                    //sBulid.Append("<li><a href='javascript:void(0);' onclick='PreviewReport(1)' >Summary</a></li>");

                    if (FormType == "0")
                    {

                        if (UpdatePer == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='RedirectMain(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\")' >");
                            sBulid.Append("<img src='/images/Edit1.png' title='Update Buyer Order' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append("Edit Order</a></li>");
                        }

                        if (ORDERBREAKUP == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\""
                                + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",1)' >");
                            sBulid.Append("<img src='/images/Order-Breakup.png' title='Order Breakup Detail' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                            sBulid.Append("Order Breakup</a></li>");
                        }

                        if (SIZEBREAKUP == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",2)' >");
                            sBulid.Append("<img src='/images/SizePriceBreakUp.png' title='Size Breakup Detail' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                            sBulid.Append("Size Breakup</a></li>");
                        }

                        if (THREAD_CALCULATIONCopy == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",8)' >");
                            sBulid.Append("<img src='/images/upload.png'  title='COPY THREAD CALC' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                            sBulid.Append("Copy Thread</a></li>");
                        }

                        if (OrderReport == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",5)' >");
                            sBulid.Append("<img src='/images/GridView.jpg' title='Summary Report' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                            sBulid.Append(" Summary Report</a></li>");

                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",6)' > ");
                            sBulid.Append("<img src='/images/Report.png' title='Detail Report' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append(" Detail Report</a></li>");

                        }
                        if (SIZEBREAKUP == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",9)' >");
                            sBulid.Append("<img src='/images/Report.png' title='Import Detail' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                            sBulid.Append("Import Detail</a></li>");
                        }
                        if (Budgeting == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",4)' >");
                            sBulid.Append("<img src='/images/budgeting.jpg' title='Budget' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append(" Budget</a></li>");
                        }

                    }

                    if (UPLOADDOCUMENT == 1)
                    {
                        sBulid.Append("<li>");
                        sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",7)' >");
                        sBulid.Append("<img src='/images/upload.png' title='UPLOAD' ");
                        sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                        sBulid.Append(" Attachments</a></li>");
                    }
                    if (FormType == "3")
                    {
                        sBulid.Append("<li>");
                        sBulid.Append("<a href='javascript:void(0);' onclick='AddGroupStyle(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\")' >");
                        sBulid.Append("<img src='/images/Order-Breakup.png' title='Add Group Style' ");
                        sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                        sBulid.Append("Add Group Style</a></li>");
                    }
                    if (FormType == "0")
                    {
                        if (SMV == "1")
                        {
                            sBulid.Append("<li onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",17)'>");

                            sBulid.Append("<img src='/images/ddreport.png' title='OB' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'/>");
                            sBulid.Append("<a href='javascript:void(0);'>OB</a></li>");
                        }

                        if (HandOver == 1 && dt_filtered.Rows[i]["ShippedStatus"].ToString() != "2")
                        {
                            if (dt_filtered.Rows[i]["Projected"].ToString() == "0")
                            {
                                if (dt_filtered.Rows[i]["transferdate"].ToString() == "")
                                {
                                    sBulid.Append("<li>");
                                    sBulid.Append("<a href='javascript:void(0);' onclick='HandOver(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\")' > ");
                                    sBulid.Append("<img src='/images/handOver.png' title='Pending for HandOver' ");
                                    sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                                    sBulid.Append("Hand Over</a></li>");
                                }
                                else
                                {
                                    sBulid.Append("<li>");
                                    sBulid.Append("<a href='javascript:void(0);' title='HandOver Date: " + dt_filtered.Rows[i]["transferdate"].ToString() + "' >");
                                    sBulid.Append("<img src='/images/Update.Gif' title='HandOver Date: " + dt_filtered.Rows[i]["transferdate"].ToString() + "' ");
                                    sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;' />");
                                    sBulid.Append(" Hand Over</a></li>");
                                }
                            }
                        }

                        if (PoConfirmation == 1)
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",21)' >");
                            sBulid.Append("<img src='/images/handOver.png' title='Pending for PO Confirmation' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append("PO Confirmation</a></li>");
                        }

                        if (BOM == 1 && dt_filtered.Rows[i]["Projected"].ToString() != "1" && dt_filtered.Rows[i]["transferdate"].ToString() != "")
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectBOM(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\")' > ");
                            sBulid.Append("<img src='/images/BOM.jpg' title='Bom Detail' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append(" BOM</a></li>");
                        }

                        if (ShippedStatus == 1 && dt_filtered.Rows[i]["Projected"].ToString() != "1" && dt_filtered.Rows[i]["transferdate"].ToString() != "")
                        {
                            sBulid.Append("<li>");
                            sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",3)' >");
                            sBulid.Append("<img src='/images/OrderClosing.png' title='Shipped Status updation' ");
                            sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                            sBulid.Append("Status Updation</a></li>");
                        }

                    }


                    if (KeySetting == 1)
                    {
                        sBulid.Append("<li>");
                        sBulid.Append("<a href='javascript:void(0);' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",\"" + dt_filtered.Rows[i]["STYLENO"].ToString() + "\",20)' >");
                        sBulid.Append("<img src='/images/upload.png' title='UPLOAD' ");
                        sBulid.Append(" style='width:15px;height:15px;cursor:pointer;float: left; margin-right: 5px;'  />");
                        sBulid.Append(" Setting</a></li>");
                    }

                    sBulid.Append("</ul>");
                    sBulid.Append("</li>");
                    sBulid.Append("</ul>");
                    sBulid.Append("</div>");

                    sBulid.Append("</td>");

                    // sBulid.Append("<td align='center' valign='top' style='min-width:60px;'>";
                    //  sBulid.Append("<img src='/images/BOM.jpg' title='Bom Detail' ";
                    //  sBulid.Append(" style='width:50px;height:30px;cursor:pointer' onclick='ReDirectBOM(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\")' />";
                    //sBulid.Append("<img src='/images/Order-Breakup.png' title='Order Breakup Detail' ";
                    //sBulid.Append(" style='width:25px;height:25px;cursor:pointer' onclick='ReDirectOrderBreakup(\"" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "\",\"" + dt_filtered.Rows[i]["StyleID"].ToString() + "\",\"" + dt_filtered.Rows[i]["BuyerId"].ToString() + "\",1)' />";

                    //  sBulid.Append("</td>";
                    //if (WithImage == "True")
                    //{
                    //    if (IMG == "0")
                    //    {
                    //        sBulid.Append("<td><div class='image-cropper'><img src='/images/ImageNot4.jpg' class='rounded'/></div></td>";
                    //    }
                    //    else
                    //    {
                    //        sBulid.Append("<td align='center'><div class='image-cropper'><img target='_blank' align='center' ondblclick='Dbclick(" + ID + ")' id='ImageID-" + ID + "' src='ImageHander.ashx?ImgID=" + IMG + "' class='rounded'  onmouseover='MouseOver(" + ID + ",event)' onmouseout='MouseOut(" + ID + ",event)' /></td>";
                    //    }
                    //}

                    sBulid.Append(" </tr>");
                }
                // }
                sBulid.Append("<tr >");
                if ((Buyer != null && CompCodeR != null) || (Buyer == null && CompCodeR != null))
                    sBulid.Append("<td align='left' valign='top' colspan='8'  style='font-weight: bold'>Total</td>");
                else
                    sBulid.Append("<td align='left' valign='top' colspan='8'  style='font-weight: bold'>Total</td>");
                sBulid.Append("<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(QUANTITY)", "").ToString() + "</td>");
                sBulid.Append("<td align='right' valign='top' colspan='6'  style='font-weight: bold'></td>");
                sBulid.Append(" </tr>");
            }
            else
            {
                sBulid.Append("<tr >");
                sBulid.Append("<td align='left' valign='top' colspan='11'  style='font-weight: bold'>No Records Found. </td>");
                sBulid.Append(" </tr>");
            }
            sBulid.Replace("MerchantRowspan", CountMerchant.ToString());
            sBulid.Replace("PremisesRowspan", CountPremises.ToString());

            //str = str.Replace("MerchantRowspan", CountMerchant.ToString());
            //str = str.Replace("PremisesRowspan", CountPremises.ToString());
            //sBulid.Append(str);
        }
        catch
        { }
        return sBulid.ToString();
    }
    #region Get CompCode
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }
    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string UpdateHandOver(string KeyNo)
    {
        int ret = 0;
        string str = "update Export_order set transferdate=GETDATE() where Key_number='" + KeyNo + "'";
        ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
        return ret.ToString();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckUnit()
    {
        string ret = "1";

        string str = "Select Key_Number_Start from PREMISES where CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString() + "' and ISNULL(Key_Number_Start,0) = 0";
        if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows.Count > 0)
        {
            ret = "0";
        }

        return ret;
    }


}

