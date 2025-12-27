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

public partial class ExportOrder_Report_GSTCheckList_GSTJobberCheckList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
        , PurchaseType = "2", compname = "", UserId = "0", MatType = "F", Style = "0", KeyNo = "", Buyer = "0", UserGroupPremises = "", UserProfile = "";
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

            UserProfile = Session["UserProfile"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname
            + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType
            + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "' ,'" + Style + "','" + KeyNo + "','" + Buyer
            + "','" + UserGroupPremises + "','" + UserProfile + "');", true);


    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static String UpdateParty(string Party)
    {
        string str = " update PTY_MT Set  Exclude_ITC4 ='Y' where Id =" + Party;
        str = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static String UpdateChallan(string ChallanNo, string MatType)
    {
        string str = "";

        if (MatType == "F")
            str = "update IssueF Set Exclude_ITC4 ='Y' where Challanno in (Select item from dbo.Split('" + ChallanNo + "',','))";
        else if (MatType == "A")
            str = "update IssueA Set Exclude_ITC4 ='Y' where Challanno in (Select item from dbo.Split('" + ChallanNo + "',','))";
        else if (MatType == "P")
            str = "update Production Set Exclude_ITC4 ='Y' where Ch_ord_No in (Select item from dbo.Split('" + ChallanNo + "',','))";

        str = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return str;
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
            string LoginCompcode = HttpContext.Current.Session["CookieConnection"].ToString();

            string strget = String.Empty;
            if (UserGroupPremises != null && UserGroupPremises != "")
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
            else
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and Work_Prod ='Y' and companyid in (select companyid from PREMISES where CompCode ='" + LoginCompcode + "') order by companyid,PREMISES  ";

            //  strget = " select p.N_CompCode  from PREMISES p where p.CompCode in ( ";
            // strget += " select F.CompCode from IssueF F where ChallanDt > '01-Jun-2017' Group by CompCode) and p.N_CompCode not like 'SS%' Order by p.N_CompCode";

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["CompCode"].ToString();
                    user.DataValue = dtrow["PREMISES"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static CCommon[] BindParty(string Compcode, string UserGroupPremises)
    public static CCommon[] BindParty(string Premises, string FDate, string TDate, string ChallanType, string MatType, string FRecDate, string TRecDate)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = " SP_GSTR04_BindParty '" + Premises + "','" + FDate + "','" + TDate + "','" + FRecDate + "','" + TRecDate + "','" + MatType + "'";
            //  strget = "Select id,name Party from PTY_MT where TYPE<>'Buyer' and  TYPE<>'NOT IN USE'  and isnull(Exclude_ITC4,'N')<>'Y' and Id <> 6269 order by name";

            CCommon user = new CCommon();
            user.DataId = "0";
            user.DataValue = "- Select -";
            details.Add(user);

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CCommon();
                    user.DataId = dtrow["id"].ToString();
                    user.DataValue = dtrow["Party"].ToString();
                    details.Add(user);
                }
            }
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

    #region Method : BindReport
    [WebMethod(EnableSession=true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Premises, string FDate, string TDate, string ChallanType, string MatType, string FRecDate,
        string TRecDate, string Party, string ReportType, string ExculdeChallan, string AddColumn)
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        string Strrep = "";
        var SoftUserName = HttpContext.Current.Session["LoginName"].ToString();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@CompID", SqlDbType.VarChar);
            paramsToStore[0].Value = Premises;

            paramsToStore[1] = new SqlParameter("@IFromDate", SqlDbType.VarChar);
            paramsToStore[1].Value = FDate;

            paramsToStore[2] = new SqlParameter("@IToDate", SqlDbType.VarChar);
            paramsToStore[2].Value = TDate;

            paramsToStore[3] = new SqlParameter("@RFromDate", SqlDbType.VarChar);
            paramsToStore[3].Value = FRecDate;

            paramsToStore[4] = new SqlParameter("@RToDate", SqlDbType.VarChar);
            paramsToStore[4].Value = TRecDate;

            paramsToStore[5] = new SqlParameter("@Party", SqlDbType.VarChar);
            paramsToStore[5].Value = (Party == "" ? "0" : Party);

            paramsToStore[6] = new SqlParameter("@ReportType", SqlDbType.VarChar);
            paramsToStore[6].Value = (ReportType == "" ? "0" : ReportType);

            paramsToStore[7] = new SqlParameter("@Exclude_ITC4", SqlDbType.VarChar);
            paramsToStore[7].Value = (ExculdeChallan == "" ? "0" : ExculdeChallan);

            paramsToStore[8] = new SqlParameter("@Ship", SqlDbType.Int);
            if (AddColumn.Contains("4") || AddColumn.Contains("5"))
            {
                paramsToStore[8].Value = 1;
            }
            else
            {
                paramsToStore[8].Value = 0;
            }

            paramsToStore[9] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[9].Value = SoftUserName;

            if (MatType == "F")
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                    , "SP_GSTR04_Fabric_Rec_All_Filter", paramsToStore).Tables[0];
                if (dt.Rows.Count > 0)
                    Strrep = CreateProdReport(dt, MatType, FDate, TDate, ReportType, AddColumn);
                //Strrep = CreateFabricReport(dt, MatType, FDate, TDate);
                else
                    Strrep = "No Record found !";
            }
            else if (MatType == "A")
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                    , "SP_GSTR04_Accessory_Rec_All_Filter", paramsToStore).Tables[0];
                if (dt.Rows.Count > 0)
                    Strrep = CreateProdReport(dt, MatType, FDate, TDate, ReportType, AddColumn);
                //Strrep = CreateFabricReport(dt, MatType, FDate, TDate);
                else
                    Strrep = "No Record found !";
            }
            else if (MatType == "P")
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                    , "SP_GSTR04_Production_All_Filter", paramsToStore).Tables[0];
                if (dt.Rows.Count > 0)
                    Strrep = CreateProdReport(dt, MatType, FDate, TDate, ReportType, AddColumn);
                else
                    Strrep = "No Record found !";
            }

        }
        catch
        {
        }

        return Strrep;
    }

    public static string CreateFabricReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 26;
        string ItemType = "Production";
        if (MatType == "F")
        {
            Colspan = 28;
            ItemType = "Fabric";
        }

        if (MatType == "A")
        {
            Colspan = 28;
            ItemType = "Accessory";
        }

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=3>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=" + Colspan + "> CHECK LIST </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' Colspan=4>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:60px'>Company GSTIN</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:100px'>Challan No. </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:70px'>Challan Date</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>Item</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:30px'>UOM</td>");


        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Qty</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Issue Rate</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Issue Value</td>");

        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:60px'>Premises</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:120px'>Party</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:60px'>PO No</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:60px'>Process</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:60px'>Challan Type</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Item Type</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:95px'>Grn No</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:65px'>Grn Date</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:60px'>Invoice No</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:65px'>Invoice Date</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Qty</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Rate</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Grn Amt</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>CGST</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>CGST Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>SGST</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>SGST Value</td>");

        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>IGST</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>IGST Value</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:60px'>Voucher</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:40px'>TC</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:40px'>Company</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Books Invoice No</td>");

        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:65px'>Books Invoice Date</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;min-width:40px'>Books Amount</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:60px'>Process</td>");

        StrRep.Append("</tr>");



        float TotalIss_Qty = 0;
        float TotalRec_Qty = 0;
        float TotalAmount = 0;
        float TotalBooks_Amount = 0;

      //  float CheckIssueQty = 0;
      //  int CountIssueQtSpan = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Company_GSTIN"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>  <input id='chk" + (i + 1)
                + "' name='ChallanNo' type='checkbox'  value='" + dt.Rows[i]["Challanno"].ToString() + "' /> " + dt.Rows[i]["Challanno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Item"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");

            float Iss_Qty = float.Parse((dt.Rows[i]["Iss_Qty"].ToString() == "" ? "0" : dt.Rows[i]["Iss_Qty"].ToString()));
            TotalIss_Qty += Iss_Qty;
            float Iss_Rate = float.Parse((dt.Rows[i]["Iss_Rate"].ToString() == "" ? "0" : dt.Rows[i]["Iss_Rate"].ToString()));
            float Iss_Value = float.Parse((dt.Rows[i]["Iss_Value"].ToString() == "" ? "0" : dt.Rows[i]["Iss_Value"].ToString()));

            // if (CheckIssueQty != Iss_Qty)
            //  {
            //   CountIssueQtSpan+=1;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Iss_Qty.ToString("######.##") + "</td>");
            //  }
            // else
            //   {
            //     StrRep.Replace("ColspanIssue", "rowspan='" + CountIssueQtSpan + "'");
            //    CountIssueQtSpan = 0;
            // }
            //  CheckIssueQty = Iss_Qty;

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Iss_Rate.ToString("######.##") + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Iss_Value.ToString("######.##") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["pARTY"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["po_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Job_type"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Challan_type"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Data_Type"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Grn_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["grn_DT"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Invoice_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Invoice_Dt"].ToString() + "</td>");

            float Rec_Qty = float.Parse((dt.Rows[i]["Rec_Qty"].ToString() == "" ? "0" : dt.Rows[i]["Rec_Qty"].ToString()));

            TotalRec_Qty += Rec_Qty;

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Rec_Qty.ToString("######.##") + "</td>");

            float Rate = float.Parse((dt.Rows[i]["Rate"].ToString() == "" ? "0" : dt.Rows[i]["Rate"].ToString()));

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Rate.ToString("######.##") + "</td>");

            float Amount = float.Parse((dt.Rows[i]["Amount"].ToString() == "" ? "0" : dt.Rows[i]["Amount"].ToString()));
            TotalAmount += Amount;

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Amount.ToString("######.##") + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["CGST_per"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["CGST_Value"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["SGST_per"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["SGST_Value"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["IGST_per"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["IGST_Value"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Voucher_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["TC"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Company"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Books_Invoice_no"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Books_Invoice_Dt"].ToString() + "</td>");

            float Books_Amount = float.Parse((dt.Rows[i]["Books_Amount"].ToString() == "" ? "0" : dt.Rows[i]["Books_Amount"].ToString()));
            TotalBooks_Amount += Books_Amount;

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Books_Amount.ToString("######.##") + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_Job_type"].ToString() + "</td>");

        }

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:5px;font-weight:bold' colspan=6> Total </td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;font-weight:bold'>" + TotalIss_Qty.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");

        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");

        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;font-weight:bold'>" + TotalRec_Qty.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;font-weight:bold'>" + TotalAmount.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;font-weight:bold'>" + TotalBooks_Amount.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'></td>");
        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    public static string CreateProdReport(DataTable dt, string MatType, string FromDate, string ToDate, string ReportType, string AddColumn)
    {
        StringBuilder StrRep = new StringBuilder();

       // int Colspan = 24;
        string ItemType = "Production";
        if (MatType == "F")
        {
           // Colspan = 26;
            ItemType = "Fabric";
        }

        if (MatType == "A")
        {
           // Colspan = 26;
            ItemType = "Accessory";
        }

        if (ReportType == "1")
        {
            StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;font-size:11px;' >");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight:bold;'>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=3>" + ItemType + "</td>");
            int colspan = AddColumn.Contains("1") ? AddColumn.Split(',').Length : (AddColumn.Split(',').Length - 1);
            StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=" + (5 + colspan) + "> CHECK LIST </td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' Colspan=6>" + FromDate + " - " + ToDate + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;padding-left:2px;'>Sr No.</td>");  
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:60px'>Company GSTIN</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:60px'>Premises</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Party</td>");
            if (AddColumn.Contains("1"))
            {
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Style</td>");
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Key No.</td>");
            }
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:100px'>Challan No. </td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:70px'>Challan Date</td>");
            if (AddColumn.Contains("3"))
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-right:2px;min-width:40px'>Tax Invoice No </td>");
            if (AddColumn.Contains("2"))
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Process</td>");

            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:160px'>Item</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:30px'>UOM</td>");
            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Qty</td>");

            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Taxable Value </td>");
            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Tax %</td>");
            StrRep.Append("<td style='text-align:Left;vertical-align:top; padding-right:2px;min-width:40px'>GST NO</td>");
            if (AddColumn.Contains("4"))
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Export Invoice No.</td>");
            if (AddColumn.Contains("5"))
                StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:120px'>Date of Shipment(Last)  </td>");


            //if (MatType == "P")
            //    StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Approx Rate (Job Work)</td>");
            //else
            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Rate(Job Work)</td>");
            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;'>Approx</td>");
            StrRep.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StrRep.Append("<tr>");

                StrRep.Append("<td  style='text-align:center; padding-left:2px;'>" + (i + 1) + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Company_GSTIN"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["pARTY"].ToString() + "</td>");
                if (AddColumn.Contains("1"))
                {
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Styleno"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");
                }
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>  <input id='chk" + (i + 1)
                + "' name='ChallanNo' type='checkbox' Class='ChkChallan'  value='" + dt.Rows[i]["Challanno"].ToString() + "' /> " + dt.Rows[i]["Challanno"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
                if (AddColumn.Contains("3"))
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Tax_invoice_No"].ToString() + "</td>");
                if (AddColumn.Contains("2"))
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Item"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");
                float Qty = float.Parse((dt.Rows[i]["Qty"].ToString() == "" ? "0" : dt.Rows[i]["Qty"].ToString()));
                StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + Qty + "</td>");
                float Taxablevalue = float.Parse((dt.Rows[i]["Taxablevalue"].ToString() == "" ? "0" : dt.Rows[i]["Taxablevalue"].ToString()));
                StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + Taxablevalue + "</td>");
                StrRep.Append("<td  style='text-align:right; padding-left:2px;'>" + dt.Rows[i]["GST_Per"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["GST_NO"].ToString() + "</td>");
                if (AddColumn.Contains("4"))
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["InvNo"].ToString() + "</td>");
                if (AddColumn.Contains("5"))
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Shipdate"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");
                if (dt.Rows[i]["Rate"].ToString() == "" || dt.Rows[i]["Rate"].ToString() == "0")
                    StrRep.Append("<td  style='text-align:right; padding-left:2px;'></td>");
                else
                    StrRep.Append("<td  style='text-align:right; padding-left:2px;'>" + dt.Rows[i]["RateType"].ToString() + "</td>");

                StrRep.Append("</tr>");
            }
            StrRep.Append("</table>");

        }

        if (ReportType == "2")
        {
            StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;font-size:11px;' >");
            int colspan = AddColumn.Contains("1") ? AddColumn.Split(',').Length : (AddColumn.Split(',').Length - 1);
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold; padding-left:2px;' colspan=" + (3 + colspan) + ">" + ItemType + "</td>");
            StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=7> CHECK LIST </td>");

            StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold; padding-left:2px;' Colspan=" + (MatType == "F" ? 10 : 6) + " >" + FromDate + " - " + ToDate + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight:bold;'>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;'>Sr No.</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top; padding-left:2px;min-width:60px'>Company GSTIN</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:60px'>Premises</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:140px'>Party</td>");

            if (AddColumn.Contains("1"))
            {
                StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:120px'>Style</td>");
                StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:120px'>Key No.</td>");
            }

            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Order No. </td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:70px'>Order Date. </td>");

            if (AddColumn.Contains("2"))
                StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:120px'>Process</td>");

            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Party Inv No. </td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Party Inv Date. </td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Party Inv Value </td>");

            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Description</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;min-width:100px'>Process</td>");
            StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;'>UOM</td>");
            ////if (MatType == "P")
            ////    StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-left:2px;min-width:80px;'>Approx Rate (Job Work)</td>");            
            //if (MatType == "P")
            //    StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Approx Rate (Job Work)</td>");
            //else
            StrRep.Append("<td style='text-align:right;vertical-align:top; padding-right:2px;min-width:40px'>Item Rate</td>");

            StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-right:2px;'>Approx</td>");
            StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-right:2px;'>Qty</td>");

            if (MatType == "F" && ReportType == "2")
            {
                StrRep.Append("<td style='text-align:left;vertical-align:top;  padding-left:2px;'>Status</td>");
                StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-right:2px;'>% Process loss</td>");
                StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-right:2px;'>Qty. Process loss</td>");
                StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-right:2px;'>Net Qty. Received </td>");
            }

            StrRep.Append("<td style='text-align:right;vertical-align:top;  padding-left:2px;min-width:80px'>Taxable Value</td>");
            StrRep.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StrRep.Append("<tr>");

                StrRep.Append("<td  style='text-align:center; padding-left:2px;'>" + (i + 1) + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Company_GSTIN"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["pARTY"].ToString() + "</td>");

                if (AddColumn.Contains("1"))
                {
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Styleno"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");
                }

                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["OrderNo"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["OrderDt"].ToString() + "</td>");

                if (AddColumn.Contains("2"))
                    StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Invoice_no"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Invoice_Dt"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["bILL_qTY"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Item"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["Job_type"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left; padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");


                StrRep.Append("<td  style='text-align:right; padding-left:2px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");
                if (dt.Rows[i]["Rate"].ToString() == "" || dt.Rows[i]["Rate"].ToString() == "0")
                    StrRep.Append("<td  style='text-align:right; padding-left:2px;'></td>");
                else
                    StrRep.Append("<td  style='text-align:right; padding-left:2px;'>" + dt.Rows[i]["RateType"].ToString() + "</td>");
                float Qty = float.Parse((dt.Rows[i]["Qty"].ToString() == "" ? "0" : dt.Rows[i]["Qty"].ToString()));
                StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + Qty + "</td>");

                if (MatType == "F" && ReportType == "2")
                {
                    StrRep.Append("<td  style='text-align:left; padding-left:2px; padding-right:2px;'>" + dt.Rows[i]["status"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + dt.Rows[i]["final_shrink_per"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + dt.Rows[i]["QtyProcessloss"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + dt.Rows[i]["NetQtyreceived"].ToString() + "</td>");
                }

                float Taxablevalue = float.Parse((dt.Rows[i]["Taxablevalue"].ToString() == "" ? "0" : dt.Rows[i]["Taxablevalue"].ToString()));
                StrRep.Append("<td  style='text-align:right; padding-right:2px;'>" + Taxablevalue + "</td>");

                StrRep.Append("</tr>");
            }
            StrRep.Append("</table>");

        }

        return StrRep.ToString();
    }
    #endregion

}