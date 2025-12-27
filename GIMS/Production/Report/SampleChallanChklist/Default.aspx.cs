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

public partial class Production_Report_SampleChallanCheckList_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindPremises()
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Prod = 'Y' Order by id ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["CompCode"].ToString();
                    Party.DataValue = dtrow["PREMISES"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    public class CParty
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindParty()
    {        
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = " select PM.NAME,PM.Id from SampleOrderChallan SO 	inner Join PTY_MT PM on SO.Vendor = PM.Id ";
            str += " where SO.ChallanDt >='01-Apr-2017' Group by PM.NAME,PM.Id Order by PM.NAME,PM.Id ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["Id"].ToString();
                    Party.DataValue = dtrow["NAME"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }   
    #endregion

    #region Bind Line
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindLine(string Compcode)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<CommanClass> details = new List<CommanClass>();

        str = "Select id LineID,[lineNo] from [lineNo] where Process ='Sewing' and isnull(LineClose,0) =0 and compcode ='" + Compcode + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {
            CommanClass user = new CommanClass();
            user.DataID = dtrow["LineID"].ToString();
            user.DataName = dtrow["lineNo"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    public class CommanClass
    {
        public string DataID { get; set; }
        public string DataName { get; set; }
        public string StyleNo { get; set; }
        public string LineNo { get; set; }
        public string PlanDate { get; set; }
        public float Target { get; set; }
        public float Eff { get; set; }
    }
    #endregion

    public static float ConvertToFloat(string val)
    {
        if (val == "")
            return Convert.ToSingle(0);
        else
            return Convert.ToSingle(val);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommanClass[] BindGraph(string ReportType, string Premises, string txtFdate, string txtTdate, string LineNo)
    {
        DataTable dtPremises = new DataTable();
        List<CommanClass> details = new List<CommanClass>();

        string str = "Sp_StyleIEPlan_Data_New '" + ReportType + "','" + Premises + "','" + txtFdate + "','" + txtTdate + "','" + LineNo.ToString() + "'";
        if (ReportType == "4" || ReportType == "5")
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();
                user.StyleNo = dtrow["StyleNo"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_Style"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Style"].ToString());
                details.Add(user);
            }
        }
        else if (ReportType == "2")
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();
                user.PlanDate = dtrow["Plandate"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_@193_Shift"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Shift"].ToString());
                details.Add(user);
            }
        }
        else
        {
            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];
            foreach (DataRow dtrow in dtPremises.Rows)
            {
                CommanClass user = new CommanClass();

                user.LineNo = dtrow["Line_no"].ToString();
                user.Target = ConvertToFloat(dtrow["Target_Eff_@193_Shift"].ToString());
                user.Eff = ConvertToFloat(dtrow["Efficiency_Shift"].ToString());

                details.Add(user);
            }
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string compcode, string FDate, string TDate, string Buyer, string party, string StyleNo
        , string KeyNo, string ChallanType, string Inhouse)
    {

        string str = "sp_SampleChallanCheckList '" + compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + party + "','" + StyleNo
             + "','" + KeyNo + "','" + ChallanType + "','" + Inhouse + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            str = ReportSummary(ds, FDate, TDate);

        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ReportSummary(DataSet ds, string FDate, string TDate)
    {
        StringBuilder StrRep = new StringBuilder();
        try
        {
            DataTable dt = ds.Tables[0];

            
            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
            StrRep.Append("<thead>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' class='vertical-text' Colspan=9> <div><span> SAMPLE CHALLAN CHECK LIST </div></span></th>");

            StrRep.Append("<th style='text-align:Center;'> " + FDate + " </th>");
            StrRep.Append("<th style='text-align:left;' class='vertical-text' >  TO " + TDate + "</th>");

            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;'> Premises </th>");
            StrRep.Append("<th style='text-align:left;'> Challan No. </th>");
            StrRep.Append("<th style='text-align:left;'  > <div><span> Challan Date </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Party Name </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Type </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Item </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Colour </span> </div></th>");
            StrRep.Append("<th style='text-align:right;' > <div><span> Rate </span> </div></th>");
            StrRep.Append("<th style='text-align:right;' > <div><span> Qty </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> UOM </span></div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Buyer </span></div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Style No </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Merchant </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> FOB </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Currency </span> </div></th>");
            StrRep.Append("<th style='text-align:left;' > <div><span> Remarks </span></div></th>");
            StrRep.Append("</tr>");
            StrRep.Append("</thead>");

            StrRep.Append("<tbody>");

            string Style = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StrRep.Append("<tr  >");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["N_Compcode"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;padding-left: 30px;'  >" + dt.Rows[i]["Challanno"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' >" + Convert.ToDateTime(dt.Rows[i]["ChallanDt"].ToString()).ToString("dd-MMM-yyyy") + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' >" + dt.Rows[i]["VendorName"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' >" + dt.Rows[i]["Type"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' >" + dt.Rows[i]["Fabric"].ToString() + dt.Rows[i]["Accessory"].ToString() + " " + dt.Rows[i]["Sample_Desc"].ToString() + " " + dt.Rows[i]["Sampling_Type"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;' >" + dt.Rows[i]["Colour"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + dt.Rows[i]["Rate"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:right;border-top: 1px;' >" + dt.Rows[i]["Qty"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Units"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Merchant"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Avg_Rate"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Currency_Type"].ToString() + "</td>");
                StrRep.Append("<td style='text-align:Left;border-top: 1px;'  >" + dt.Rows[i]["Remarks"].ToString() + "</td>");
                StrRep.Append("</tr>");

            }
            StrRep.Append("</tbody>");
            StrRep.Append("</table>");

        }
        catch { }

        return StrRep.ToString();
    }



    public static string SetColor(string Value)
    {
        float Curr = ConvertToFloat(Value);
        if (Curr < 0)
        {
            return "color: green;";
        }
        else
            return "color: red;";

    }


}