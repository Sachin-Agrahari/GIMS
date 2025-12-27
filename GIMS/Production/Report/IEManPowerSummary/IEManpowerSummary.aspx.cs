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

public partial class Production_Report_IEManPowerSummary_IEManpowerSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "');", true);
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CComon[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CComon> details = new List<CComon>();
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
                    CComon Party = new CComon();
                    Party.DataID = dtrow["CompCode"].ToString();
                    Party.DataValue = dtrow["PREMISES"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CComon[] BindDesignation(string Compcode, string Dept)
    {
        DataTable dt = new DataTable();
        List<CComon> details = new List<CComon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "Select descrip2 from LINKER..ie_cst where dt >= '01-Jan-2019' and dept='" + Dept + "' ";
            str += " and compCd ='" + Compcode + "' and Left(grdRoID,1) = 'B' Group by descrip2 Order By 1 ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CComon Party = new CComon();
                    Party.DataID = dtrow["descrip2"].ToString();
                    Party.DataValue = dtrow["descrip2"].ToString();
                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }

    public class CComon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Compcode, string FDate, string TDate, string Desg, string WithCost, string Dept)
    {
        string str = "", TType = "1";

        str = " Sp_IEManpowerSummaryDateWise  '" + Dept + "','" + Desg + "','" + Compcode + "','" + FDate + "','" + TDate + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = IEDateWiseReport(ds, FDate, TDate, WithCost, Dept);
        return str;

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string IEDateWiseReport(DataSet ds, string FDate, string TDate, string WithCost, string Dept)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=" + (dt.Columns.Count - 1) + " > " + Dept + " IE MANPOWER SUMMARY FOR UNIT " + dt.Rows[0]["N_CompCode"].ToString() + " </td>");
        StrRep.Append("</tr>");
        StrRep.Append("<tr>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=" + (dt.Columns.Count - 1) + " > " + FDate + " To " + TDate + "  </td>");
        StrRep.Append("</tr>");

        string StrHead2 = "";
        if (WithCost == "0")
        {
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' >Date</th>");
            StrRep.Append("<th style='text-align:right;' >Production Qty</th>");
            for (int j = 3; j < dt.Columns.Count; j++)
            {
                if (dt.Columns[j].ColumnName.Contains("_No"))
                {
                    StrRep.Append("<th style='text-align:right;' >" + dt.Columns[j].ColumnName.Replace("_No", "") + "</th>");
                }
            }
            StrRep.Append("</tr>");
        }
        else
        {
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' >Date</th>");
            StrRep.Append("<th style='text-align:right;' >Production Qty</th>");
            for (int j = 3; j < dt.Columns.Count; j++)
            {
                if (dt.Columns[j].ColumnName.Contains("_No"))
                {
                    StrRep.Append("<th style='text-align:Center;' colspan=2 >" + dt.Columns[j].ColumnName.Replace("_No", "") + "</th>");

                    StrHead2 += "<th style='text-align:right;'>Manpower</th>";
                    StrHead2 += "<th style='text-align:right;'>Cost</th>";
                }
            }
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' ></th>");
            StrRep.Append("<th style='text-align:left;' ></th>");
            StrRep.Append(StrHead2);
            StrRep.Append("</tr>");
        }

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["dt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ProdQty"].ToString() + "</td>");
            for (int j = 3; j < dt.Columns.Count; j++)
            {
                if ((dt.Columns[j].ColumnName.Contains("_No") && WithCost == "0") || WithCost == "1")
                {
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i][j].ToString() + "</td>");
                }
            }
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");
        return StrRep.ToString();
    }



}