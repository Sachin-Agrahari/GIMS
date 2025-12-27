using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Thread_Calculation_Report : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var BuyerID = Request.QueryString["BuyerID"].ToString();
        var StyleID = Request.QueryString["StyleID"].ToString();
        var KeyNumber = Request.QueryString["KeyNumber"].ToString();
        var SampleStage = Request.QueryString["SampleStage"].ToString();
        var Size = Request.QueryString["Size"].ToString();
        var ThreadType = Request.QueryString["ThreadType"].ToString();
        // BuyerID == "" && StyleID == "" && && SampleStage == "" && Size == ""
        if (KeyNumber != "")
        {
            string strget = " Select * from ThreadCalMaster where KeyNumber = '" + KeyNumber + "'";
            if (StyleID != "" && StyleID != "0")
                strget += "   and  Style LIke '%" + StyleID + "%'  ";
            if (SampleStage != "" && SampleStage != "0")
                strget += "   and  SampleStage  = '" + SampleStage + "'  ";
            if (Size != "" && Size != "0")
                strget += "   and  Size  = '" + Size + "'  ";
            if (ThreadType != "" && ThreadType != "0")
                strget += "   and  ThreadType  = '" + ThreadType + "'  ";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget);

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                StyleID = row["Style"].ToString();
                BuyerID = row["Buyer"].ToString();
                SampleStage = row["SampleStage"].ToString();
                Size = row["Size"].ToString();
                ThreadType = row["ThreadType"].ToString();

                ltrReport.Text += BindReport(BuyerID, StyleID, KeyNumber, SampleStage, Size, ThreadType);
            }
        }
        else
            ltrReport.Text = BindReport(BuyerID, StyleID, KeyNumber, SampleStage, Size, ThreadType);

    }

    string BindReport(string BuyerID, string StyleID, string KeyNumber, string SampleStage, string Size, string ThreadType)
    {
        string strget = "Sp_Thread_Calculation_ADD_Edit '4','" + BuyerID + "','" + StyleID + "','" + KeyNumber + "','" + SampleStage + "','" + Size + "','" + ThreadType + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget);

        StringBuilder strReport = new StringBuilder(); ;

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            //lblStyle.Text = row["STYLENO"].ToString();
            //lblBuyer.Text = row["Buyer"].ToString();
            //lblDesc.Text = row["Desc"].ToString();
            //lblQty.Text = row["OrderQty"].ToString();
            //lblStage.Text = row["SampleStage"].ToString();
            //lblSize.Text = row["Size"].ToString();


            strReport.Append(" <table style='width: 800px; font-family: Calibri'>");
            strReport.Append("      <tr>");
            strReport.Append("             <td colspan='7' style='text-align:center;'><H2>THREAD CONSUMPTION SHEET</H2> </td>");
            strReport.Append("        </tr>");
            strReport.Append("         <tr style='font-weight: bold;font-size:small' >");
            strReport.Append("               <td></td>");
            strReport.Append("              <td>Style</td>");
            strReport.Append("             <td>");
            strReport.Append(row["STYLENO"].ToString());
            strReport.Append("               </td>");
            strReport.Append("             <td></td>");
            strReport.Append("            <td>Buyer</td>");
            strReport.Append("            <td>");
            strReport.Append(row["Buyer"].ToString());
            strReport.Append("            </td>");
            strReport.Append("          <td></td>");
            strReport.Append("        </tr>");
            strReport.Append("      <tr style='font-weight: bold;font-size:small'>");
            strReport.Append("          <td></td>");
            strReport.Append("           <td>Description</td>");
            strReport.Append("          <td>");
            strReport.Append(row["Desc"].ToString());
            strReport.Append("          </td>");
            strReport.Append("          <td></td>");
            strReport.Append("          <td>Order Qty.</td>");
            strReport.Append("          <td>");
            strReport.Append(row["OrderQty"].ToString());
            strReport.Append("          </td>");
            strReport.Append("          <td></td>");
            strReport.Append("      </tr>");
            strReport.Append("     <tr style='font-weight: bold;font-size:small'>");
            strReport.Append("         <td></td>");
            strReport.Append("         <td>STAGE</td>");
            strReport.Append("           <td>");
            strReport.Append(row["SampleStage"].ToString());
            strReport.Append("         </td>");
            strReport.Append("         <td></td>");
            strReport.Append("          <td>Size</td>");
            strReport.Append("          <td>");
            strReport.Append(row["Size"].ToString());
            strReport.Append("         </td>");
            strReport.Append("          <td></td>");
            strReport.Append("    </tr>");

            strReport.Append("     <tr style='font-weight: bold;font-size:small'>");
            strReport.Append("         <td></td>");
            strReport.Append("         <td>Unit</td>");
            strReport.Append("           <td>");
            strReport.Append(row["N_CompCode"].ToString());
            strReport.Append("         </td>");
            strReport.Append("         <td></td>");
            strReport.Append("          <td>User</td>");
            strReport.Append("          <td>");
            strReport.Append(row["AddUserName"].ToString());
            strReport.Append("         </td>");
            strReport.Append("          <td></td>");
            strReport.Append("    </tr>");

            strReport.Append("    <tr style='font-weight: bold;font-size:small'>");
            strReport.Append("        <td></td>");
            strReport.Append("        <td></td>");
            strReport.Append("        <td></td>");
            strReport.Append("        <td></td>");
            strReport.Append("        <td></td>");
            strReport.Append("         <td></td>");
            strReport.Append("         <td></td>");
            strReport.Append("     </tr>");
        }
        strReport.Append("      <tr>");
        strReport.Append("          <td colspan='7'>");

        strReport.Append("<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' width='100%' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' border='1' ><thead>");
        strReport.Append("<tr Style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >");
        strReport.Append("<th>S.No </th>");
        strReport.Append("<th>Machine Desc. </th>");
        strReport.Append("<th>Thread Type </th>");
        strReport.Append("<th>COLOUR </th>");
        if (ThreadType != "EMBROIDERY")
        {
            strReport.Append("<th>Seam Length </th>");
            strReport.Append("<th>Conversion factor</th>");
            strReport.Append("<th>Total Thread used</th>");
            strReport.Append("<th>Total thread avg. in mtres</th>");
        }
        else
        {
            strReport.Append("<th>STITCHES </th>");
            strReport.Append("<th>Thread avg. in MTR</th>");
        }
        strReport.Append("<th style='width:300px;'>Remark</th>");
        strReport.Append("</tr> </thead><tbody>");

        int i = 0;
        string TType = "";
        float TSeam = 0, Threadused = 0, ThreadAvg = 0;
        foreach (DataRow row in ds.Tables[1].Rows)
        {
            if (TType != row["TType"].ToString())
            {
                TType = row["TType"].ToString();
                strReport.Append("<tr>");
                strReport.Append("<td></td>");
                strReport.Append("<td style='text-align:center;font-weight: bold;' >" + row["TType"].ToString() + "</td>");
                strReport.Append("<td></td>");
                strReport.Append("<td></td>");
                if (ThreadType != "EMBROIDERY")
                {
                    strReport.Append("<td></td>");
                    strReport.Append("<td></td>");
                }
                strReport.Append("<td></td>");
                strReport.Append("<td></td>");
                strReport.Append("<td></td>");
                strReport.Append("</tr> ");
            }
            strReport.Append("<tr>");
            strReport.Append("<td>" + ++i + " </td>");
            strReport.Append("<td style='width: 80px;' >" + row["MacType"].ToString() + "</td>");
            strReport.Append("<td style='width: 300px;' >" + row["ThreadType"].ToString() + "</td>");
            strReport.Append("<td style='width: 150px;' >" + row["Colour"].ToString() + " </td>");

            strReport.Append("<td style='text-align:right;' >" + row["SeamLength"].ToString() + " </td>");
            if (ThreadType != "EMBROIDERY")
            {
                strReport.Append("<td style='text-align:right;'>" + row["Conversionfactor"].ToString() + "</td>");
                strReport.Append("<td style='text-align:right;'>" + row["Threadused"].ToString() + "</td>");
            }
            strReport.Append("<td style='text-align:right;'>" + row["ThreadAvg"].ToString() + "</td>");

            strReport.Append("<td style='text-align:left;'>" + row["Remark"].ToString() + "</td>");
            strReport.Append("</tr> ");
            TSeam += Convert.ToSingle((row["SeamLength"].ToString() == "" ? "0" : row["SeamLength"].ToString()));
            Threadused += Convert.ToSingle((row["Threadused"].ToString() == "" ? "0" : row["Threadused"].ToString()));
            ThreadAvg += Convert.ToSingle((row["ThreadAvg"].ToString() == "" ? "0" : row["ThreadAvg"].ToString()));
        }
        strReport.Append("<tr  Style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >");
        strReport.Append("<td style='text-align:center;font-weight: bold;' colspan=4 > Total </td>");
        strReport.Append("<td style='text-align:right;'>" + TSeam.ToString() + " </td>");
        if (ThreadType != "EMBROIDERY")
        {
            strReport.Append("<td style='text-align:right;'></td>");
            strReport.Append("<td style='text-align:right;'>" + Threadused.ToString() + "</td>");
        }
        strReport.Append("<td style='text-align:right;'>" + ThreadAvg.ToString() + "</td>");
        strReport.Append("<td style='text-align:right;'></td>");
        strReport.Append("</tr> ");
        strReport.Append("</tbody></table> ");

        ThreadAvg = 0;
        strReport.Append("<br/><br/><center> ");
        strReport.Append("<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' width='400px' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' border='1' >");
        foreach (DataRow row in ds.Tables[2].Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td style='width: 300px;' >" + row["ThreadType"].ToString() + "</td>");
            strReport.Append("<td style='text-align:right;'>" + row["ThreadAvg"].ToString() + "</td>");
            strReport.Append("<td style='text-align:right;'>MTR</td>");
            strReport.Append("</tr> ");
            ThreadAvg += Convert.ToSingle((row["ThreadAvg"].ToString() == "" ? "0" : row["ThreadAvg"].ToString()));
        }
        strReport.Append("<tr>");
        strReport.Append("<td style='width: 300px;text-algin:right;font-weight:bold;' >Total</td>");
        strReport.Append("<td style='text-align:right;font-weight:bold;'>" + ThreadAvg + "</td>");
        strReport.Append("<td style='text-align:right;font-weight:bold;'>MTR</td>");
        strReport.Append("</tr> ");
        strReport.Append("</table> ");
        strReport.Append("</center> ");
        strReport.Append("          </td>");
        strReport.Append("      </tr>");
        strReport.Append("  </table>");
        return strReport.ToString();
    }
}