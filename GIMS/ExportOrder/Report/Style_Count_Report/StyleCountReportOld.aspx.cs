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

public partial class ExportOrder_Report_StyleCountReportOld : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //  string FDate = "31-Aug-2017";// DateTime.Now.AddDays(180).ToString("dd-MMM-yyyy");
        //  string ReportType = "0";
        //  string DDate = "01-Aug-2017";// DateTime.Now.AddDays(180).ToString("dd-MMM-yyyy");


        string ReportType = "0";
        string FDate = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");        
        string TDate = DateTime.Now.ToString("dd-MMM-yyyy");

        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + FDate + "','" + TDate + "','" + ReportType + "');", true);

    }
    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
            {
                string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
                str = "Select ID DataId, PREMISES Datavalue  from PREMISES ";
                if (HttpContext.Current.Session["UserGroupPremises"] != null && HttpContext.Current.Session["UserGroupPremises"].ToString() != "")
                    str = "select CompCode,PREMISES , id from PREMISES where SHOWINLOGIN ='1'  and id in ("
                        + HttpContext.Current.Session["UserGroupPremises"].ToString() + ") order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                else
                    str = "select CompCode,PREMISES ,id  from PREMISES where SHOWINLOGIN ='1'   order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            else
            {
                string MerchantID = "";
                if (IsBuyer == "1")
                {
                    MerchantID = BuyerID;
                    BuyerID = "";
                    if (BindType == "2")
                        BindType = "3";
                }
                str = "Sp_MasterFillter '" + Compcode + "','" + FromDate + "','" + ToDate + "','" + ShippedStatus + "','" + DateFillter
                        + "',1,'" + BuyerID + "','" + MerchantID + "','" + BrandID + "','" + BindType + "'";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                           CommandType.Text, str).Tables[0];
            }

            foreach (DataRow dtrow in dt.Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow[0].ToString();
                Common.DataValue = dtrow[1].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ReportClass[] BindReport(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo)
    {
        DataTable dt = new DataTable();
        List<ReportClass> details = new List<ReportClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            string MerchantID = "";
            if (IsBuyer == "1")
            {
                MerchantID = BuyerID;
                BuyerID = "";
                if (BindType == "2")
                    BindType = "3";
            }
            str = "Sp_MasterFillter '" + Compcode + "','" + FromDate + "','" + ToDate + "','" + ShippedStatus + "','" + DateFillter
                    + "',1,'" + BuyerID + "','" + MerchantID + "','" + BrandID + "',5";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, str).Tables[0];


            foreach (DataRow dtrow in dt.Rows)
            {
                ReportClass Common = new ReportClass();
                Common.Month = dtrow[0].ToString();
                Common.Count_UPTo_1000 = dtrow[1].ToString();
                Common.Sum_UPTo_1000 = dtrow[2].ToString();
                Common.Count_1001_2000 = dtrow[3].ToString();
                Common.Sum_1001_2000 = dtrow[4].ToString();
                Common.Count_2001_3000 = dtrow[5].ToString();
                Common.Sum_2001_3000 = dtrow[6].ToString();
                Common.Count_3001_4000 = dtrow[7].ToString();
                Common.Sum_3001_4000 = dtrow[8].ToString();
                Common.Count_4001_5000 = dtrow[9].ToString();
                Common.Sum_4001_5000 = dtrow[10].ToString();
                Common.Count_Above_5000 = dtrow[11].ToString();
                Common.Sum_Above_5000 = dtrow[12].ToString();
                Common.Total = dtrow[13].ToString();


                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class ReportClass
    {
        public string Month { get; set; }
        public string Count_UPTo_1000 { get; set; }
        public string Sum_UPTo_1000 { get; set; }
        public string Count_1001_2000 { get; set; }
        public string Sum_1001_2000 { get; set; }
        public string Count_2001_3000 { get; set; }
        public string Sum_2001_3000 { get; set; }
        public string Count_3001_4000 { get; set; }
        public string Sum_3001_4000 { get; set; }
        public string Count_4001_5000 { get; set; }
        public string Sum_4001_5000 { get; set; }
        public string Count_Above_5000 { get; set; }
        public string Sum_Above_5000 { get; set; }
        public string Total { get; set; }
    }
    #endregion



}