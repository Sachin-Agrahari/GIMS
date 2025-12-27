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

public partial class ExportOrder_Report_GSTCheckList_GSTCheckList : System.Web.UI.Page
{
    static string MatType = "F";
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
        , PurchaseType = "2", compname = "", UserId = "0",  Style = "0", KeyNo = "", Buyer = "0", UserGroupPremises = "", UserProfile = "";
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

            if (MatType == "F")
            {
                strget = " select p.N_CompCode  from PREMISES p where p.CompCode in ( ";
                strget += " select F.CompCode from IssueF F where ChallanDt > '01-Jun-2017' Group by CompCode) and p.N_CompCode not like 'SS%' Order by p.N_CompCode";
            }
            if (MatType == "A")
            {
                strget = " select p.N_CompCode  from PREMISES p where p.CompCode in ( ";
                strget += " select F.CompCode from IssueA F where ChallanDt > '01-Jun-2017' Group by CompCode) and p.N_CompCode not like 'SS%' Order by p.N_CompCode";
            }
            if (MatType == "P")
            {
                strget = " select p.N_CompCode  from PREMISES p where p.CompCode in ( ";
                strget += " select F.CompCode from Production F where Ch_Ord_Dt > '01-Jun-2017' Group by CompCode) and p.N_CompCode not like 'SS%'  and  p.N_CompCode <> '' Order by p.N_CompCode";
            }

            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["N_CompCode"].ToString();
                    user.DataValue = dtrow["N_CompCode"].ToString();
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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Premises, string FDate, string TDate, string ChallanType, string MatType)
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[5];
            paramsToStore[0] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[0].Value = Premises;
            paramsToStore[1] = new SqlParameter("@FromDate", SqlDbType.VarChar);
            paramsToStore[1].Value = FDate;
            paramsToStore[2] = new SqlParameter("@ToDate", SqlDbType.VarChar);
            paramsToStore[2].Value = TDate;
            paramsToStore[3] = new SqlParameter("@ChallanType", SqlDbType.VarChar);
            paramsToStore[3].Value = ChallanType;
            paramsToStore[4] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[4].Value = MatType;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                , "Sp_GSTCheckListReport", paramsToStore).Tables[0];
        }
        catch
        {
        }

        string Strrep = CreateFabricReport(dt, MatType, FDate, TDate);

        //HttpContext.Current.Response.Buffer = true;
        //HttpContext.Current.Response.ContentType = "application/ms-excel";
        //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=StyleInsentive.xls");
        //HttpContext.Current.Response.Charset = "utf-8";
        //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");


        //HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        //HttpContext.Current.Response.Write(Strrep);
        //HttpContext.Current.Response.Write("</font>");
        //HttpContext.Current.Response.Flush();
        // HttpContext.Current.Response.End();

        return Strrep;
    }

    public static string CreateFabricReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 19;
        string ItemType = "Production";
        if (MatType == "F")
        {
            Colspan = 21;
            ItemType = "Fabric";
        }

        if (MatType == "A")
        {
            Colspan = 20;
            ItemType = "Accessory";
        }

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=2>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=" + Colspan + "> CHECK LIST </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Unit</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:125px'>Challan No. </td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:70px'>Challan Date</td>");
        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>Vendor</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>Buyer</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>StyleNo</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Key Number</td>");


        if (MatType != "P")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:150px'>" + ItemType + "</td>");

        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:" + (MatType == "P" ? 150 : 80) + "px'>Process Type</td>");

        if (MatType == "F")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Process</td>");

        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Qty</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>UOM</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Rate</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>CGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>SGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>IGST</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice Dt</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:250px'>GST Inv No.</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("</tr>");

        float Qty = 0;
        float Value = 0;
        float CGSTValue = 0;
        float SGSTValue = 0;
        float IGSTValue = 0;

        float TotalQty = 0;
        float TotalValue = 0;
        float TotalCGSTValue = 0;
        float TotalSGSTValue = 0;
        float TotalIGSTValue = 0;


        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style=''>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Challanno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Fabric"].ToString() + "</td>");
            if (MatType == "A")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process_Type"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

            Qty = dt.Rows[i]["Qty"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Qty"].ToString());
            TotalQty += Qty;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Qty.ToString("#####.##") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["rate"].ToString() + "</td>");

            Value = dt.Rows[i]["Value"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Value"].ToString());
            TotalValue += Value;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Value.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["CGST_Per"].ToString() + "</td>");

            CGSTValue = dt.Rows[i]["CGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["CGST_VAlue"].ToString());
            TotalCGSTValue += CGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + CGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["SGST_Per"].ToString() + "</td>");

            SGSTValue = dt.Rows[i]["SGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["SGST_VAlue"].ToString());
            TotalSGSTValue += SGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + SGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["IGST_Per"].ToString() + "</td>");

            IGSTValue = dt.Rows[i]["IGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["IGST_VAlue"].ToString());
            TotalIGSTValue += IGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + IGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_No"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_dt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["InvNo"].ToString() + "</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='" + (MatType == "F" ? 11 : (MatType == "P" ? 9 : 10)) + "'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalQty.ToString("######.##") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='2'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalCGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalSGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalIGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='3'></td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion

}