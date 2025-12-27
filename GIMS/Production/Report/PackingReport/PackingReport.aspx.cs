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

public partial class Production_Report_PackingReport_PackingReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string CompanyName = Session["CompanyName"].ToString();
        string ReportDate = "09-Dec-2016";
        string Compcode = "GG236";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompanyName + "','" + ReportDate + "','" + Compcode + "');", true);

    }
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CReportFields[] BindReport(string SelPremises, string Date, string Seltype)
    {
        DataTable dt = new DataTable();
        List<CReportFields> details = new List<CReportFields>();
        string str = "Sp_DailyPackingReport '" + SelPremises + "','" + Date + "'," + Seltype + "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {
            CReportFields ReportF = new CReportFields();
            ReportF.BuyerName = dtrow["Buyer"].ToString();
            ReportF.STYLENO = dtrow["STYLENO"].ToString();
            ReportF.Colour = dtrow["Colour"].ToString();
            ReportF.Item = dtrow["DESCRIPTION"].ToString();
            ReportF.OrderQty = dtrow["QUANTITY"].ToString();
            ReportF.PreQty = dtrow["PrevQty"].ToString();
            ReportF.TodayQty = dtrow["TodayQty"].ToString();
            ReportF.TotalQty = dtrow["TotalQty"].ToString();
            ReportF.BalQty = dtrow["CutQty"].ToString();
            ReportF.Remark = ""; //dtrow["Remark"].ToString();
            details.Add(ReportF);
        }

        return details.ToArray();
    }
    public class CReportFields
    {
        public string BuyerName { get; set; }
        public string STYLENO { get; set; }
        public string Colour { get; set; }
        public string Item { get; set; }
        public string OrderQty { get; set; }
        public string PreQty { get; set; }
        public string TodayQty { get; set; }
        public string TotalQty { get; set; }
        public string BalQty { get; set; }
        public string Remark { get; set; }
    }
    #endregion
    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremises[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CPremises> details = new List<CPremises>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "Select P.id,PREMISES,RTRIM(LTRIM(P.CompCode)) CompCode,C.COMPANY from Premises P left Join  company C on P.companyid=C.id where P.Work_Online = 'Y' Order by Premises ";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPremises Premises = new CPremises();
                    Premises.PREMISES = dtrow["PREMISES"].ToString();
                    Premises.CompCode = dtrow["CompCode"].ToString();
                    Premises.COMPANY = dtrow["COMPANY"].ToString();

                    details.Add(Premises);
                }
            }
        }
        return details.ToArray();
    }
    public class CPremises
    {
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
        public string COMPANY { get; set; }

    }
    #endregion

}