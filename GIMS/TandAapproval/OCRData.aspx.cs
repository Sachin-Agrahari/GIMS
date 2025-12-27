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

public partial class TandAapproval_OCRData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string FrmData = "", ToData = "";
        if (Request.QueryString["FrmData"] != null)
            FrmData = Request.QueryString["FrmData"].ToString();

        if (Request.QueryString["ToData"] != null)
            ToData = Request.QueryString["ToData"].ToString();

        if (FrmData != "" && ToData != "")
            OCRDATA(FrmData, ToData);
    }


    public void OCRDATA(string Fdate, string TDate)
    {
        DataTable dt = new DataTable();

        string str = " Select stuff((Select ','+KEY_NUMBER  From Export_Order Where Not Final_Ship_date Is Null And IsNull(OCR_Mail_Flag,'') = 'Y'  ";
        str += "    And OCR_Mail_Auto = 'Y' And COnvert(Date, OCR_Mail_Auto_date) >= '" + Fdate + "' And COnvert(Date, OCR_Mail_Auto_date) <= '" + TDate + "' ";
        str += "  for xml path ('')),1,1,'') ";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_ShipStyleSummary '" + str + "'").Tables[0];
        StringBuilder ReportString = new StringBuilder();

        ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=29>  <b style=''> OCR Report </b> <b> From </b> " + Fdate + " <b>To</b> " + TDate + "</td></tr>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;width:20px' >Sr. No.</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Key No</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Buyer</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Brand</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Style</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Desc</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Sample Merch.</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;' >Prod Merch.</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;' >Qty</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;' >Cancel Qty</td>");
        ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Final Ship Date</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Ship Qty</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Acc. Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Acc. Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Prod. Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Prod. Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Other Bud</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Other Actual</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Per PCS Budget</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Per PCS Cost</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Per PCS Sale</td>");

        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Cost(in Lac)</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Sale(in Lac)</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Discount</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Net</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Fabric</td>");
        ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'>Accessory</td>");

        ReportString.Append(" </tr> </thead> <tbody>");
        float CostPer = 0, ActualPer = 0, Discount = 0, NetPer = 0;
        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["BuyerAlias"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Brand"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["StyleNo"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["long_description"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["SMerchant"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["PMerchant"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Quantity"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Cancelled_Qty"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Final_Ship_Date"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Shipped_Quantity"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProductionBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProductionActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OtherBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OtherActual"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TBudgeted"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TCost"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Actual"].ToString() + "</td>");

                if (row["CostPer"].ToString() != "")
                    CostPer = float.Parse(row["CostPer"].ToString());

                if (row["ActualPer"].ToString() != "")
                    ActualPer = float.Parse(row["ActualPer"].ToString());

                if (row["Discount"].ToString() != "")
                    Discount = float.Parse(row["Discount"].ToString());

                if (row["NetPer"].ToString() != "")
                    NetPer = float.Parse(row["NetPer"].ToString());


                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + CostPer.ToString("###.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + ActualPer.ToString("###.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Discount.ToString("##0.#") + "</td>");
                if (NetPer < 0)
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;color:red'  >" + NetPer.ToString("##0.0") + "</td>");
                else
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;color:Green' >" + NetPer.ToString("##0.0") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FabricLeftOverAmt"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AccessoryLeftOverAmt"].ToString() + "</td>");

                ReportString.Append(" </tr> ");
            }
        }
        ReportString.Append(" </table> ");

        ltr_Costing.Text = ReportString.ToString();        
    }

}