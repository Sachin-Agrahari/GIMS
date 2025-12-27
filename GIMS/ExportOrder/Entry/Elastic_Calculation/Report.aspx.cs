using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Elastic_Calculation_Report : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var BuyerID = Request.QueryString["BuyerID"].ToString();
        var StyleID = Request.QueryString["StyleID"].ToString();
        var KeyNumber = Request.QueryString["KeyNumber"].ToString();
        var SampleStage = Request.QueryString["SampleStage"].ToString();
        var Size = Request.QueryString["Size"].ToString();

        string strget = "Sp_Elastic_Calculation_ADD_Edit '4','" + BuyerID + "','" + StyleID + "','" + KeyNumber + "','" + SampleStage + "','" + Size + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            lblStyle.Text = row["STYLENO"].ToString();
            lblBuyer.Text = row["Buyer"].ToString();
            lblDesc.Text = row["Desc"].ToString();
            lblQty.Text = row["OrderQty"].ToString();
            lblStage.Text = row["SampleStage"].ToString();
            lblSize.Text = row["Size"].ToString();
        }

        string strReport = "";
        strReport = "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' width='100%' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' border='1' ><thead>";
        strReport += "<tr Style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >";
        strReport += "<th>S.No </th>";
        strReport += "<th>Machine Desc. </th>";
        strReport += "<th>Elastic Type </th>";
        strReport += "<th>COLOUR </th>";
        strReport += "<th>Seam Length </th>";
        strReport += "<th>Conversion factor</th>";
        strReport += "<th>Total Elastic used</th>";
        strReport += "<th>Total Elastic avg. in mtres</th>";
        strReport += "<th style='width:300px;'>Remark</th>";
        strReport += "</tr> </thead><tbody>";

        int i = 0;
        string TType = "";
        float TSeam = 0, Threadused = 0, ThreadAvg = 0;
        foreach (DataRow row in ds.Tables[1].Rows)
        {
            if (TType != row["TType"].ToString())
            {
                TType = row["TType"].ToString();
                strReport += "<tr>";
                strReport += "<td></td>";
                strReport += "<td style='text-align:center;font-weight: bold;' >" + row["TType"].ToString() + "</td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "<td></td>";
                strReport += "</tr> ";
            }
            strReport += "<tr>";
            strReport += "<td>" + ++i + " </td>";
            strReport += "<td style='width: 80px;' >" + row["MacType"].ToString() + "</td>";
            strReport += "<td style='width: 300px;' >" + row["ThreadType"].ToString() + "</td>";
            strReport += "<td style='width: 150px;' >" + row["Colour"].ToString() + " </td>";
            strReport += "<td style='text-align:right;' >" + row["SeamLength"].ToString() + " </td>";
            strReport += "<td style='text-align:right;'>" + row["Conversionfactor"].ToString() + "</td>";
            strReport += "<td style='text-align:right;'>" + row["Threadused"].ToString() + "</td>";
            strReport += "<td style='text-align:right;'>" + row["ThreadAvg"].ToString() + "</td>";
            strReport += "<td style='text-align:left;'>" + row["Remark"].ToString() + "</td>";
            strReport += "</tr> ";
            TSeam += Convert.ToSingle((row["SeamLength"].ToString() == "" ? "0" : row["SeamLength"].ToString()));
            Threadused += Convert.ToSingle((row["Threadused"].ToString() == "" ? "0" : row["Threadused"].ToString()));
            ThreadAvg += Convert.ToSingle((row["ThreadAvg"].ToString() == "" ? "0" : row["ThreadAvg"].ToString()));
        }
        strReport += "<tr  Style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >";
        strReport += "<td style='text-align:center;font-weight: bold;' colspan=4 > Total </td>";
        strReport += "<td style='text-align:right;'>" + TSeam.ToString() + " </td>";
        strReport += "<td style='text-align:right;'></td>";
        strReport += "<td style='text-align:right;'>" + Threadused.ToString() + "</td>";
        strReport += "<td style='text-align:right;'>" + ThreadAvg.ToString() + "</td>";
        strReport += "<td style='text-align:right;'></td>";
        strReport += "</tr> ";
        strReport += "</tbody></table> ";

        ThreadAvg = 0;
        strReport += "<br/><br/><center> ";
        strReport += "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' width='400px' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' border='1' >";
        foreach (DataRow row in ds.Tables[2].Rows)
        {
            strReport += "<tr>";
            strReport += "<td style='width: 300px;' >" + row["ThreadType"].ToString() + "</td>";
            strReport += "<td style='text-align:right;'>" + row["ThreadAvg"].ToString() + "</td>";
            strReport += "<td style='text-align:right;'>MTR</td>";
            strReport += "</tr> ";
            ThreadAvg += Convert.ToSingle((row["ThreadAvg"].ToString() == "" ? "0" : row["ThreadAvg"].ToString()));
        }
        strReport += "<tr>";
        strReport += "<td style='width: 300px;text-algin:right;font-weight:bold;' >Total</td>";
        strReport += "<td style='text-align:right;font-weight:bold;'>" + ThreadAvg + "</td>";
        strReport += "<td style='text-align:right;font-weight:bold;'>MTR</td>";
        strReport += "</tr> ";
        strReport += "</table> ";
        strReport += "</center> ";

        ltrReport.Text = strReport;

    }
}