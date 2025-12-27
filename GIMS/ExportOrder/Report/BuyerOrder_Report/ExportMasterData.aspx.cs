using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BuyerOrder_Report_ExportMasterData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = "GG225";
        string Key_Number = "";
        string FDate = "01-Sep-2020";
        string TDate = "30-Sep-2020";
        string Buyer = "";
        string Style = "";
        string Qty = "0";
        string QtyType = "";
        string Download = "";
        string Desc = "";
        string Row = "";
        string DirectKeyNo = "";
        string Segment = "";
        string DetailReport = "0";


        if (Request.QueryString["Compcode"] != null)
        {
            Compcode = Request.QueryString["Compcode"].ToString();
        }

        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }

        if (Request.QueryString["FDate"] != null)
        {
            FDate = Request.QueryString["FDate"].ToString();
        }
        if (Request.QueryString["TDate"] != null)
        {
            TDate = Request.QueryString["TDate"].ToString();
        }
        if (Request.QueryString["Buyer"] != null)
        {
            Buyer = Request.QueryString["Buyer"].ToString();
        }
        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }
        if (Request.QueryString["Qty"] != null)
        {
            Qty = Request.QueryString["Qty"].ToString();
        }
        if (Request.QueryString["QtyType"] != null)
        {
            QtyType = Request.QueryString["QtyType"].ToString();
        }
        if (Request.QueryString["Download"] != null)
        {
            Download = Request.QueryString["Download"].ToString();
        }
        if (Request.QueryString["Desc"] != null)
        {
            Desc = Request.QueryString["Desc"].ToString();
        }
        if (Request.QueryString["Row"] != null)
        {
            Row = Request.QueryString["Row"].ToString();
        }

        if (Request.QueryString["DirectKeyNo"] != null)
        {
            DirectKeyNo = Request.QueryString["DirectKeyNo"].ToString();
        }
        if (Request.QueryString["Segment"] != null)
        {
            Segment = Request.QueryString["Segment"].ToString();
        }
        if (Request.QueryString["DetailReport"] != null)
        {
            DetailReport = Request.QueryString["DetailReport"].ToString();
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + FDate + "','" + TDate +
            "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + Qty + "','" + QtyType + "','" + Download + "','" + Desc +
            "','" + Row + "','" + DirectKeyNo + "','" + Segment + "','" + DetailReport
            + "');", true);


    }
    [WebMethod]
    public static string BindReport(string Compcode, string FDate, string TDate, string Buyer, string Style, string KeyNo, string Qty,
        string QtyType, string Download, string Desc, string Row, string DirectKeyNo, string Segment, string DetailReport,
        string ExportType, string AllShip, string AllProduction, string SelAccessory, string SelFabric, string SelRemark, string SelSurPlus)
    {



        DataTable dt = new DataTable();
        string Query = "sp_AllData '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "',";
        Query += " " + Qty + ",'" + QtyType + "','" + Download + "','" + Desc + "','" + Row + "','" + DirectKeyNo + "','" + Segment + "',";
        Query += " '" + DetailReport + "'," + SelAccessory + "," + SelFabric + "  ";

        //string Query = "sp_AllData 'GG225','01-Sep-2020','30-Sep-2020','','','',0," + SelAccessory + "  ";
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Query).Tables[0];
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);

        SqlCommand Cmd = new SqlCommand(Query, Con);
        Con.Open();
        SqlDataAdapter da = new SqlDataAdapter(Cmd);
        try
        {
            da.Fill(dt);
        }
        catch { }
        Con.Close();
        da.Dispose();

        StringBuilder strHtml = new StringBuilder();

        strHtml.Append("<table id='Tblmain'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e'");
        strHtml.Append(" style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '>");

        strHtml.Append(" <thead>");
        strHtml.Append(" <tr style='font-weight:bold;'>");

        strHtml.Append(" <th style='text-align:Left'>");
        strHtml.Append(" Premises");
        strHtml.Append(" </th>");

        if (ExportType.Contains("1"))
        {
            strHtml.Append(" <th style='text-align:Left'>");
            strHtml.Append(" Buyer");
            strHtml.Append(" </th>");

            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Style");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Key Number");
            strHtml.Append("</th>");
        }

        strHtml.Append("<th style='text-align:right'>");
        strHtml.Append("Desciption");
        strHtml.Append("</th>");

        strHtml.Append("<th style='text-align:Left'>");
        strHtml.Append("Segments");
        strHtml.Append("</th>");

        strHtml.Append("<th style='text-align:right'>");
        strHtml.Append("Order Qty");
        strHtml.Append("</th>");

     
        if (AllProduction.Contains("1"))
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Cut Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Cut Diff.");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Cut Diff %");
            strHtml.Append("</th>");
        }
        if (AllProduction.Contains("2"))
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Sewing");
            strHtml.Append("</th>");
        }
        if (AllProduction.Contains("3"))
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Finishing");
            strHtml.Append("</th>");
        }
        if (AllProduction.Contains("4"))
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Pack Qty");
            strHtml.Append("</th>");
        }
        if (AllShip.Contains('0'))
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Shipped Qty");
            strHtml.Append("</th>");


            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Shipped Diff.");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Shipped Diff %");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Final Ship Date");
            strHtml.Append("</th>");
        }

        if (SelSurPlus == "1")
        {
            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Sur Plus Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fresh (First)");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fresh (Second)");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Reject");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("P/C Reject");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Top / Sample");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Other");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Short");
            strHtml.Append("</th>");
        }
        if (SelRemark == "1")
        {
            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Remark");
            strHtml.Append("</th>");
        }
      
        if (AllShip.Contains('1'))
        {
            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Image");
        }
        strHtml.Append("</th>");


        if (SelFabric == "1")
        {
            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Fabric");
            strHtml.Append("</th>");

            //  strHtml.Append("<th style='text-align:right'>");
            //   strHtml.Append("Fabric Order Qty");
            //  strHtml.Append("</th>");

            // strHtml.Append("<th style='text-align:right'>");
            // strHtml.Append("Fabric Consumption");
            // strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Fabric Conv. UOM");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Required Qty");
            strHtml.Append("</th>");


            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Fabric Pur. UOM");
            strHtml.Append("</th>");


            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Req. Raised");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Reorder Qty");
            strHtml.Append("</th>");


            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Order Qty");
            strHtml.Append("</th>");

            //,Fabric_AvgOfcutting_avg,Fabric_CON_UOM,Fabric_Required_Qty,Fabric_Purchase_unit,Fabric_Req_qty,Fabric_ReOrder_qty,Fabric_ordered_qty,Fabric_Rate,Fabric_Recvd_qty,Fabric_Debit_qty,Fabric_Net_Rec_qty,Fabric_IssueQty,

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Rate");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Recvd. Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Debit Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Net Rec. Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Fabric Issue Qty");
            strHtml.Append("</th>");

            // strHtml.Append("<th style='text-align:right'>");
            // strHtml.Append("Fabric Qty in Stock");
            //  strHtml.Append("</th>");
        }
        if (SelAccessory == "1")
        {
            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Accessory");
            strHtml.Append("</th>");

            //  strHtml.Append("<th style='text-align:right'>");
            // strHtml.Append("Accessory Avg Of cutting_avg");
            // strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Accessory Con. UOM");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Required Qty");
            strHtml.Append("</th>");



            strHtml.Append("<th style='text-align:Left'>");
            strHtml.Append("Accessory Pur. UOM");
            strHtml.Append("</th>");


            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Req. Qty");
            strHtml.Append("</th>");



            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Re Order Qty");
            strHtml.Append("</th>");

            //Accessory_Name,Accessory_AvgOfcutting_avg,Accessory_CON_UOM,Accessory_Required_Qty,Accessory_Purchase_unit,Accessory_Req_qty,Accessory_ReOrder_qty,Accessory_ordered_qty,Accessory_Rate,Accessory_Recvd_qty,Accessory_Debit_qty,Accessory_Net_Rec_qty,Accessory_IssueQty

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Order Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Rate");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Recv. Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Debit Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Net Rec. Qty");
            strHtml.Append("</th>");

            strHtml.Append("<th style='text-align:right'>");
            strHtml.Append("Accessory Issue Qty.");
            strHtml.Append("</th>");
        }

        strHtml.Append(" </tr>");
        strHtml.Append(" </thead>");

        strHtml.Append(" <tbody>");
        for (int R = 0; R < dt.Rows.Count; R++)// dt.Rows.Count
        {
            strHtml.Append(" <tr>");

            strHtml.Append(" <td style='text-align:Left'>");
            strHtml.Append(dt.Rows[R]["Premises"].ToString());
            strHtml.Append(" </td>");

            if (ExportType.Contains("1"))
            {
                strHtml.Append(" <td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Buyer"].ToString());
                strHtml.Append(" </td>");

                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["STYLENO"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Key_Number"].ToString());
                strHtml.Append("</td>");
            }


            strHtml.Append("<td style='text-align:Left'>");
            strHtml.Append(dt.Rows[R]["DESCRIPTION"].ToString());
            strHtml.Append("</td>");


            strHtml.Append("<td style='text-align:Left'>");
            strHtml.Append(dt.Rows[R]["SEGMENTS"].ToString());
            strHtml.Append("</td>");

            strHtml.Append("<td style='text-align:right'>");
            strHtml.Append(dt.Rows[R]["OrderQty"].ToString());
            strHtml.Append("</td>");

            if (AllProduction.Contains("1"))
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["CutQty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["CutDiff"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["CutDiffPer"].ToString());
                strHtml.Append("</td>");
            }
            if (AllProduction.Contains("2"))
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["SewQty"].ToString());
                strHtml.Append("</td>");
            }
            if (AllProduction.Contains("3"))
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["FinQty"].ToString());
                strHtml.Append("</td>");
            }
            if (AllProduction.Contains("4"))
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["PackQty"].ToString());
                strHtml.Append("</td>");
            }
            if (AllShip.Contains('0'))
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["ShippedQty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["ShipDiff"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["ShipDiffPer"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Final_Ship_Date"].ToString());
                strHtml.Append("</td>");
            }
            if (SelSurPlus == "1")
            {
                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["SurplusQty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fresh_First"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fresh_Second"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Reject"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["PCS_Reject"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Top_Sample"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Others"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Short"].ToString());
                strHtml.Append("</td>");
            }
            if (SelRemark == "1")
            {
                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Remarks"].ToString());
                strHtml.Append("</td>");
            }
     

            if (AllShip.Contains('1'))
            {
                //  style="background-image:url()"

                string URL = "http://192.168.41.4:89/ImageGenerator/getBOMimg2.aspx?id=" + dt.Rows[R]["imageID"].ToString();

                strHtml.Append("<td style='text-align:Left;background-image:url(" + URL + ")'>");
                //strHtml.Append("<img alt='Sketch' height='102px' width='100px' style='background: Transperent;position:relative;top:1;width:20;height:13'");
                //strHtml.Append("src=http://192.168.41.4:89/ImageGenerator/getBOMimg2.aspx?id=" + dt.Rows[R]["imageID"].ToString() + ">");
                strHtml.Append("</td>");

                //strHtml.Append("<td style='text-align:Left;'>");
                //strHtml.Append("<img alt='Sketch' height='102px' width='100px' style='background: Transperent;position:relative;top:1;width:20;height:13'");
                //strHtml.Append("src=http://192.168.41.4:89/ImageGenerator/getBOMimg2.aspx?id=" + dt.Rows[R]["imageID"].ToString() + ">");
                //strHtml.Append("</td>");
            }


            //Row,Premises,Buyer,STYLENO,Key_Number,SEGMENTS,OrderQty,DESCRIPTION,CutQty,CutDiff,CutDiffPer,SewQty,FinQty,ShippedQty,ShipDiff,ShipDiffPer,SurplusQty,Fresh_First,Fresh_Seco//nd,Reject,PCS_Reject,Top_Sample,Others,Short,Remarks,PackQty,BuyerId,StyleId,FRStyle,CompCode,imageID,Final_Ship_Date,img1,img2,



            if (SelFabric == "1")
            {
                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Fabric_Name"].ToString());
                strHtml.Append("</td>");

                // strHtml.Append("<td style='text-align:right'>");
                // strHtml.Append(dt.Rows[R]["Fabric_AvgOfcutting_avg"].ToString());
                //  strHtml.Append("</td>");


                // strHtml.Append("<td style='text-align:right'>");
                //  strHtml.Append(dt.Rows[R]["Fabric_Consumption"].ToString());
                // strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Fabric_CON_UOM"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Required_Qty"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Fabric_Purchase_unit"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Req_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_ReOrder_qty"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_ordered_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Rate"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Recvd_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Debit_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_Net_Rec_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Fabric_IssueQty"].ToString());
                strHtml.Append("</td>");
            }
            if (SelAccessory == "1")
            {


                strHtml.Append("<td style='text-align:Left'>");
                strHtml.Append(dt.Rows[R]["Accessory_Name"].ToString());
                strHtml.Append("</td>");

                //strHtml.Append("<td style='text-align:right'>");
                // strHtml.Append(dt.Rows[R]["Accessory_AvgOfcutting_avg"].ToString());
                // strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_CON_UOM"].ToString());
                strHtml.Append("</td>");



                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Required_Qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Purchase_unit"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Req_qty"].ToString());
                strHtml.Append("</td>");



                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_ReOrder_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_ordered_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Rate"].ToString());
                strHtml.Append("</td>");


                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Debit_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Net_Rec_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_Recvd_qty"].ToString());
                strHtml.Append("</td>");

                strHtml.Append("<td style='text-align:right'>");
                strHtml.Append(dt.Rows[R]["Accessory_IssueQty"].ToString());
                strHtml.Append("</td>");
            }
            strHtml.Append(" </tr>");
        }
        strHtml.Append(" </tbody>");
        strHtml.Append(" </table>");

        return strHtml.ToString();
    }
    public static string BindDyanamicReport()
    {
        StringBuilder strHtml = new StringBuilder();
        DataTable dt = new DataTable();

        strHtml.Append("<table id='Tblmain'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e'");
        strHtml.Append(" style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '>");
        strHtml.Append("<thead>");
        strHtml.Append("<tr style='font-weight:bold;'>");
        for (int CN = 0; CN < dt.Columns.Count; CN++)
        {

            if (dt.Columns[CN].DataType == typeof(float) || dt.Columns[CN].DataType == typeof(int) || dt.Columns[CN].DataType == typeof(double))
            {
                strHtml.Append("<th style='text-align:right'>");
                strHtml.Append(dt.Columns[CN].ColumnName);
                strHtml.Append("</th>");
            }
            else
            {
                strHtml.Append("<th>");
                strHtml.Append(dt.Columns[CN].ColumnName);
                strHtml.Append("</th>");
            }

        }

        strHtml.Append("</tr>");
        strHtml.Append("</thead>");

        strHtml.Append("<tbody>");
        for (int R = 0; R < dt.Rows.Count; R++)
        {
            strHtml.Append("<tr>");
            for (int C = 0; C < dt.Columns.Count; C++)
            {

                if (dt.Columns[C].DataType == typeof(float) || dt.Columns[C].DataType == typeof(int) || dt.Columns[C].DataType == typeof(double))
                {
                    strHtml.Append("<td style='text-align:right'>");
                }
                else
                {
                    strHtml.Append("<td style='text-align:left'>");
                }


                strHtml.Append(dt.Rows[R][C].ToString());
                strHtml.Append("</td>");
            }
            strHtml.Append("</tr>");
        }
        strHtml.Append("</tbody>");
        strHtml.Append("</table>");

        return strHtml.ToString();

    }
}