using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_History_CostComparisionHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = "";
        var Accessory = "SEWING";
        var MatType = "";
        var Process = "";
        var Top = "10";

        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
        }
        if (Request.QueryString["Accessory"] != null)
        {
            Accessory = Request.QueryString["Accessory"].ToString();
        }
        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString();
        }
        if (Request.QueryString["Top"] != null)
        {
            Top = Request.QueryString["Top"].ToString();
        }

        DataTable dt;
        string str = " select Eo.smv,isnull(Eo.smv*0.90,0) MinSmv,isnull(Eo.smv *1.1,0) MaxSmv ";
        //str += " ,O.OrderQty,O.OrderQty -2000  MinQty,O.OrderQty +5000  MaxQty,Eo.BUYER_NAME,O.DescrGroup  ";
        //str += " from EXPORT_ORDER Eo ";
        //str += " 	Left Join OrderCalcQty O on Eo.KEY_NUMBER = O.KEY_NUMBER";
        //str += " where Eo.Key_number = '" + KeyNo + "'  ";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        string strReport = " ";

        string SelectKey = "";
        str = "Select * from dbo.Fun_getHistoryCost( '" + KeyNo + "','" + Accessory + "',0,1)";
        DataTable dtCS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dtCS.Rows.Count > 0)
            SelectKey = dtCS.Rows[0]["Key_number"].ToString();

        //str = " Select " + Top + " KEY_NUMBER, BUYER_NAME, STYLENO,  DESCRIPTION,  SHIPdATE, ORDERQTY, FABACC, SMV, RATE, ACTRATE ,M.Alias Buyer ";
        //str += " From  Vw_CostRange V ";
        //str += " Left join PTY_MT M on V.BUYER_NAME = M.Id";
        //str += " Where buyer_name = " + dt.Rows[0]["BUYER_NAME"].ToString() + " and '" + dt.Rows[0]["DescrGroup"].ToString() + "'  Like '%'+DESCRGROUP+ '%' ";
        //str += " 	and fabAcc = '" + Accessory + "'  "; // AND DESCRIPTION = '" + dt.Rows[0]["Descr"].ToString() + "' 
        //if (dt.Rows[0]["MinSmv"].ToString() != "0")
        //    str += " 	and smv >= " + dt.Rows[0]["MinSmv"].ToString() + " and smv <= " + dt.Rows[0]["MaxSmv"].ToString() + " ";
        //else
        //    str += " 	and (orderqty >=  " + dt.Rows[0]["MinQty"].ToString() + " and  orderqty <= " + dt.Rows[0]["MaxQty"].ToString() + " ) ";
        //str += " Order by Convert(Date, Shipdate) desc ,DESCRIPTION,SMV ";
        //// str += " 	and (orderqty >=  " + dt.Rows[0]["MinQty"].ToString() + " and  orderqty <= " + dt.Rows[0]["MaxQty"].ToString() + " ) ";

        str = "Select * from dbo.Fun_getHistoryCost( '" + KeyNo + "','" + Accessory + "',0," + Top + ")";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
     
        if (dt.Rows.Count > 0)
        {
            strReport = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 900px; '> ";
            strReport += "<tr> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Key# </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Buyer  </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > StyleNo  </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > DESCRIPTION  </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Ship Date </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Order Qty </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > FOB </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' >   </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > SMV  </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Allocated  </th> ";
            strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Actual Cost  </th> ";
            //strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Remark  </th> ";
            strReport += "</tr> ";
            var MatName = "";
            foreach (DataRow row in dt.Rows)
            {
                if (SelectKey == row["KEY_NUMBER"].ToString())
                    strReport += "<tr Style=' background-color: yellow;'> ";
                else
                    strReport += "<tr> ";

                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["KEY_NUMBER"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["Buyer"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["STYLENO"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["DESCRIPTION"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["SHIPdATE"].ToString() + " </th> ";
                strReport += "<th style='padding-right: 2px;text-align:right' > " + row["ORDERQTY"].ToString() + " </th> ";
                strReport += "<th style='padding-right: 2px;text-align:right' > " + row["Avg_Rate"].ToString() + " " + row["Currency"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' > " + row["FABACC"].ToString() + " </th> ";
                strReport += "<th style='padding-right: 2px;text-align:right' > " + row["SMV"].ToString() + "  </th> ";
                strReport += "<th style='padding-right: 2px;text-align:right' > " + row["RATE"].ToString() + "  </th> ";
                strReport += "<th style='padding-right: 2px;text-align:right' > " + row["ACTRATE"].ToString() + "  </th> ";
                strReport += "</tr> ";
            }
            strReport += "</table> ";
        }

        //}

        ltrReport.Text = strReport;
    }
}