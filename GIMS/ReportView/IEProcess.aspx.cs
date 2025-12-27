using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;
using System.IO;
using System.Data.SqlClient;

public partial class ReportView_IEProcess : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
            {
                Response.Redirect("../Default.aspx");
            }
            
            if ((Convert.ToString(Request.QueryString["STLID"]) != "") && (Convert.ToString(Request.QueryString["Key"]) != ""))
            {
                BindProcess(Convert.ToString(Request.QueryString["STLID"]), Convert.ToString(Request.QueryString["Key"]));
            }
        }
    }

    private void BindProcess(string stlno,string KeyID)
    {
        double sum1 = 0.00, sum2 = 0.00, sum3 = 0.00;

        DataTable dtProc = GetIE(stlno, KeyID);
        if (dtProc.Rows.Count > 0)
        {
            int cnt = dtProc.Rows.Count;
            string strTable = "";
            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            strTable += "<tr style='background-color: #c0c0c0'><td colspan='3' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>IE Status</td><td align='right'>&nbsp;</td></tr>";

            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Department</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Output</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost Per Pc.</strong></td>";
            strTable += "</tr>";


            for (int i = 0; i < dtProc.Rows.Count; i++)
            {
                sum1 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalCost"]) == "" ? 0 : dtProc.Rows[i]["TotalCost"]), 2);
                sum2 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalQty"]) == "" ? 0 : dtProc.Rows[i]["TotalQty"]), 2);
                sum3 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["CostperDay"]) == "" ? 0 : dtProc.Rows[i]["CostperDay"]), 2);

                strTable += "<tr style='border-left:none;border-right:none'>";
                strTable += "<td>" + dtProc.Rows[i]["DepartMent"].ToString() + "</td>";
                strTable += "<td align='right'>" + dtProc.Rows[i]["TotalCost"].ToString() + "</td>";
                strTable += "<td align='right'>" + dtProc.Rows[i]["TotalQty"].ToString() + "</td>";
                strTable += "<td align='right'>" + Math.Round(Convert.ToDecimal(dtProc.Rows[i]["CostperDay"].ToString()), 2) + "</td>";
                strTable += "</tr>";

            }
            strTable += "<tr style='border-left:none;border-right:none'>";
            strTable += "<td><strong>GRAND TOTAL</strong></td>";
            strTable += "<td align='right'><strong>" + sum1 + "</strong></td>";
            strTable += "<td align='right'><strong>" + sum2 + "</strong></td>";
            strTable += "<td align='right'><strong>" + sum3 + "</strong></td>";
            strTable += "</tr>";

            litIE.Text = strTable;
        }
    }

    public static DataTable GetIE(string styleno, string keyno)
    {
        DataTable dt = new DataTable();

        try
        {
            string StrSelect = "getIESummary";
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@mvFromDate", SqlDbType.Date);
            paramsToStore[0].Value = "01/01/2012";
            paramsToStore[1] = new SqlParameter("@mvToDate", SqlDbType.Date);
            paramsToStore[1].Value = System.DateTime.Now.ToShortDateString();
            paramsToStore[2] = new SqlParameter("@mvStyle", SqlDbType.VarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = styleno;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, StrSelect, paramsToStore).Tables[0];

            DataRow[] foundRows = dt.Select("Key_Number='" + keyno + "'");
            var groupbyfilter = from row in foundRows.AsEnumerable()
                                group row by row["Department"] into rows1
                                select new
                                {
                                    Dprt = rows1.Key,
                                    TtalDaycost = rows1.Sum(r => Convert.ToDouble(r["DayCost"])),
                                    TtalProdQty = rows1.Sum(r => Convert.ToDouble(r["ProdQty"])),
                                    CostperDay = rows1.Sum(r => Convert.ToDouble(r["DayCost"])) / rows1.Sum(r => Convert.ToDouble(r["ProdQty"]))
                                };

            DataTable queryResults = new DataTable();

            queryResults.Columns.Add("DepartMent");
            queryResults.Columns["DepartMent"].DataType = typeof(String);
            queryResults.Columns.Add("TotalCost");
            queryResults.Columns["TotalCost"].DataType = typeof(Decimal);
            queryResults.Columns.Add("TotalQty");
            queryResults.Columns["TotalQty"].DataType = typeof(Decimal);
            queryResults.Columns.Add("CostperDay");
            queryResults.Columns["CostperDay"].DataType = typeof(Decimal);

            foreach (var result in groupbyfilter)
                queryResults.Rows.Add(new object[] { result.Dprt, result.TtalDaycost, result.TtalProdQty, result.CostperDay });

            return queryResults;

        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        tblReport.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
}
