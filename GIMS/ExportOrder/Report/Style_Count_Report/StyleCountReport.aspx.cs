using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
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

public partial class ExportOrder_Report_StyleCountReport : System.Web.UI.Page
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
    public static string BindReport(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo)
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        List<ReportClass> details = new List<ReportClass>();
        StringBuilder StrRep = new StringBuilder();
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
                    + "',1,'" + BuyerID + "','" + MerchantID + "','" + BrandID + "',"+ BindType;


            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, str);

            dt = ds.Tables[0];

            if(BindType == "7")
            {
                StrRep.Append("<table id='tblBugetingData' class='table' style='width: 1100px; font-size: 13px;text-align:right;' cellspacing='2' cellpadding='2' border='1' >");
                StrRep.Append("<thead><tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Premises</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Buyer</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >keyNo</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Style</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Ex-Fact Date</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Order Qty.</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' > Month</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' >Produce Qty.</th>");
                StrRep.Append("</tr>");
                StrRep.Append(" </thead> <tbody>");
                foreach (DataRow dtrow in dt.Rows)
                {
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["PREMISES"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["keyNo"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["Styleno"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["ExFactory"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow["OrderQty"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:left;'>" + dtrow["mnth"].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow["ProduceQty"].ToString() + "</td>"); 
                    StrRep.Append("</tr>");
                }
                StrRep.Append("</tbody> </table>");

            }        
            else if (DateFillter != "6")
            {
                StrRep.Append("<table id='tblBugetingData' class='table' style='width: 1100px; font-size: 13px;text-align:right;' cellspacing='2' cellpadding='2' border='1' >");
                StrRep.Append("<thead><tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' RowSpan=2 >MONTH</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >UP TO 1000</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >1001 to 2000</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >2001 to 3000</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >3001 to 4000</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >4001 to 5000</th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' > 5000 ABOVE </th>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >TOTAL</th>");
                StrRep.Append("</tr>");
                StrRep.Append("<tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("</tr>");
                StrRep.Append(" </thead> <tbody>");

                foreach (DataRow dtrow in dt.Rows)
                {
                    //ReportClass Common = new ReportClass();
                    //Common.Month = dtrow[0].ToString();
                    //Common.Count_UPTo_1000 = dtrow[1].ToString();
                    //Common.Sum_UPTo_1000 = dtrow[2].ToString();
                    //Common.Count_1001_2000 = dtrow[3].ToString();
                    //Common.Sum_1001_2000 = dtrow[4].ToString();
                    //Common.Count_2001_3000 = dtrow[5].ToString();
                    //Common.Sum_2001_3000 = dtrow[6].ToString();
                    //Common.Count_3001_4000 = dtrow[7].ToString();
                    //Common.Sum_3001_4000 = dtrow[8].ToString();
                    //Common.Count_4001_5000 = dtrow[9].ToString();
                    //Common.Sum_4001_5000 = dtrow[10].ToString();
                    //Common.Count_Above_5000 = dtrow[11].ToString();
                    //Common.Sum_Above_5000 = dtrow[12].ToString();
                    //Common.Total = dtrow[13].ToString();
                    //details.Add(Common);

                    StrRep.Append("<tr>");
                    StrRep.Append("<td style='text-align:Left;'>" + dtrow[0].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[1].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[2].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[3].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[4].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[5].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[6].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[7].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[8].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[9].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[10].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[11].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[12].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[13].ToString() + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + dtrow[14].ToString() + "</td>");
                    StrRep.Append("</tr>");
                }
                StrRep.Append("</tbody> </table>");
            }
            else if (DateFillter == "6")
            {
                StrRep.Append("<table id='tblBugetingData' class='table' style='width: 1100px; font-size: 13px;text-align:right;' cellspacing='2' cellpadding='2' border='1' >");
                StrRep.Append("<thead>");

                StrRep.Append("<tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>");
                StrRep.Append("<th style='text-align:Center;font-weight:bold' RowSpan=2 >Premises</th>");
                ArrayList Col = new ArrayList();
                string Head = "";
                foreach (DataRow dtrow in dt.Rows)
                {
                    if (!Col.Contains(dtrow["Mnth"].ToString()))
                    {
                        Col.Add(dtrow["Mnth"].ToString());
                        StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >" + dtrow["Mnth"].ToString() + "</th>");

                        Head += "<th style='text-align:right;font-weight:bold' > Count </th>";
                        Head += "<th style='text-align:right;font-weight:bold' > Qty </th>";

                    }
                }
                StrRep.Append("<th style='text-align:Center;font-weight:bold' Colspan='2' >TOTAL</th>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>");
                StrRep.Append(Head);
                //foreach (DataRow dtrow in dt.Rows)
                //{
                //    StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                //    StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                //}
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Count </th>");
                StrRep.Append("<th style='text-align:right;font-weight:bold' > Qty </th>");
                StrRep.Append("</tr>");
                StrRep.Append(" </thead> <tbody>");

                var Premises = "";
                int Total_Cnt = 0;
                int Total_Qty = 0;

                foreach (DataRow dtrow in ds.Tables[2].Rows)
                {
                    StrRep.Append("<tr>");
                    StrRep.Append("<td style='text-align:Left;'>" + dtrow["Premises"].ToString() + "</td>");
                    foreach (DataRow dtCol in ds.Tables[1].Rows)
                    {
                        DataRow rows = dt.AsEnumerable().FirstOrDefault(r => ( r.Field<string>("Mnth") == dtCol["Mnth"].ToString() && r.Field<string>("PREMISES") == dtrow["PREMISES"].ToString()));
                                             

                        if (rows != null)
                        {
                            Total_Cnt += CommonModule.ConvertStringToInt(rows["NoOfStyle"].ToString());
                            Total_Qty += CommonModule.ConvertStringToInt(rows["ProduceQty"].ToString());

                            StrRep.Append("<td style='text-align:right;'>" + rows["NoOfStyle"].ToString() + "</td>");
                            StrRep.Append("<td style='text-align:right;'>" + rows["ProduceQty"].ToString() + "</td>");
                        }
                        else
                        {
                            StrRep.Append("<td style='text-align:right;'></td>");
                            StrRep.Append("<td style='text-align:right;'></td>");
                        }

                    }
                    StrRep.Append("<td style='text-align:right;'>" + Total_Cnt + "</td>");
                    StrRep.Append("<td style='text-align:right;'>" + Total_Qty + "</td>");
                    Total_Cnt = 0;
                    Total_Qty = 0;

                    StrRep.Append("</tr>");
                }

                //foreach (DataRow dtrow in dt.Rows)
                //{
                //    if (Premises != dtrow["Premises"].ToString())
                //    {
                //        if (Premises != "")
                //        {
                //            StrRep.Append("<td style='text-align:right;'>" + Total_Cnt + "</td>");
                //            StrRep.Append("<td style='text-align:right;'>" + Total_Qty + "</td>");
                //            StrRep.Append("</tr>");
                //            Total_Cnt = 0;
                //            Total_Qty = 0;
                //        }
                //        StrRep.Append("<tr>");
                //        StrRep.Append("<td style='text-align:Left;'>" + dtrow["Premises"].ToString() + "</td>");
                //    }
                //    Total_Cnt += CommonModule.ConvertStringToInt(dtrow["NoOfStyle"].ToString());
                //    Total_Qty += CommonModule.ConvertStringToInt(dtrow["ProduceQty"].ToString());

                //    var rows = ds.Tables[1].AsEnumerable().Where(r => r.Field<string>("Mnth") == dtrow["Mnth"].ToString());

                //    if (rows.Count() > 0)
                //    {
                //        StrRep.Append("<td style='text-align:right;'>" + dtrow["NoOfStyle"].ToString() + "</td>");
                //        StrRep.Append("<td style='text-align:right;'>" + dtrow["ProduceQty"].ToString() + "</td>");
                //    }
                //    else
                //    {
                //        StrRep.Append("<td style='text-align:right;'></td>");
                //        StrRep.Append("<td style='text-align:right;'></td>");
                //    }


                //    Premises = dtrow["Premises"].ToString();
                //}
                //StrRep.Append("<td style='text-align:right;'>" + Total_Cnt + "</td>");
                //StrRep.Append("<td style='text-align:right;'>" + Total_Qty + "</td>");
                //StrRep.Append("</tr>");
                StrRep.Append("</tbody> </table>");



            }
        }
        return StrRep.ToString();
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