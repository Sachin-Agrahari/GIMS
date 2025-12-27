using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_History_BudHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = "";
        var Accessory = "";
        var MatType = "";
        var Process = "";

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
        string str = " Select Rate,Convert(varchar,MIn(Tran_Date),106) Tran_Date, from Export_Bom_Accessory_log where Key_Number = '" + KeyNo + "' and Accessory = " + Accessory + " Group by Rate Order by 2 ";

        string strReport = " ";
        DataTable dt;
        //if (MatType == "F")
        //{
        //    str = " Select  Rate, Tran_Date  TranDate ,Tran_SUserName,isnull(ApprovedRemark,'') ApprovedRemark from Export_Bom_Fabric_log L ";
        //    str += " where L.Tran_Type ='After' and L.Fabric = " + Accessory + "  and  Tran_No in ( ";
        //    str += "	         Select Min(Tran_No) from Export_Bom_Fabric_log E ";
        //    str += "		        where E.Key_Number =  '" + KeyNo + "' ";
        //    if (Accessory != "")
        //        str += " and E.Fabric = " + Accessory + "  ";
        //    str += "	         Group by Rate ";
        //    str += "        ) Order by Tran_Date ";

        //    str = "  Select A.Fabric ACCESSORY, Tran_Type, isnull(itemRate,l.Rate) Rate,LEFT( CONVERT(varchar, Tran_Date ,113),17)  TranDate ,Tran_SUserName,isnull(ApprovedRemark,'') ApprovedRemark ";
        //    str += " from Export_Bom_Fabric_log L  ";
        //    str += "	Left join FABRIC A on L.Fabric = A.ID ";
        //    str += "	Inner join (   Select  E.Key_Number,E.Fabric,E.Process,Tran_No  ";
        //    str += "					from Export_Bom_Fabric_log E             ";
        //    str += "       	        Group by E.Key_Number,E.Fabric,E.Process,Tran_No ";
        //    str += "       	        Having MAX(isnull(itemRate,Rate)) <> MIN(isnull(itemRate,Rate))  or (Count(Tran_No) =1  and Tran_No >	(Select Min(Tran_No) Tran_No  ";
        //    str += "		from Export_Bom_Accessory_log   ";
        //    str += "	where Key_Number = '" + KeyNo + "' ))  ";
        //    str += "        	     ) H On L.Key_Number = H.Key_Number and L.Fabric = H.Fabric and L.Process = H.Process and L.Tran_No = H.Tran_No  ";
        //    str += " where L.Key_Number =  '" + KeyNo + "' ";
        //    if (Accessory != "")
        //        str += " and L.Fabric = " + Accessory + "  ";
        //    if (Process != "")
        //        str += " and L.Process = " + Accessory + "  ";
        //    str += " Order by   A.Fabric,Tran_Date  ";

        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


        //    strReport = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 550px; '> ";
        //    strReport += "<tr> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Item  </th> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' >  </th> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Date </th> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Budget  </th> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > User  </th> ";
        //    strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Remark  </th> ";
        //    strReport += "</tr> ";
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        strReport += "<tr> ";
        //        strReport += "<th style='padding-left: 2px;text-align:left' > " + row["ACCESSORY"].ToString() + " </th> ";
        //        strReport += "<th style='padding-left: 2px;text-align:left' > " + row["Tran_Type"].ToString() + " </th> ";
        //        strReport += "<th style='padding-left: 2px;text-align:left' > " + row["TranDate"].ToString() + " </th> ";
        //        strReport += "<th style='padding-right: 2px;text-align:right' > " + row["Rate"].ToString() + "  </th> ";
        //        strReport += "<th style='padding-left: 2px;text-align:left' > " + row["Tran_SUserName"].ToString() + "  </th> ";
        //        strReport += "<th style='padding-left: 2px;text-align:left' > " + row["ApprovedRemark"].ToString() + "  </th> ";
        //        strReport += "</tr> ";
        //    }
        //    strReport += "</table> ";

        //}
        //else
        //{
        //    str = " Select  Rate, Tran_Date  TranDate ,Tran_SUserName,isnull(ApprovedRemark,'') ApprovedRemark from Export_Bom_Accessory_log L ";
        //    str += " where L.Tran_Type ='After' and L.Accessory = " + Accessory + "  and  Tran_No in ( ";
        //    str += "	         Select Min(Tran_No) from Export_Bom_Accessory_log E ";
        //    str += "		        where E.Key_Number =  '" + KeyNo + "' and E.Accessory = " + Accessory + "  ";
        //    str += "	         Group by Rate ";
        //    str += "        ) Order by Tran_Date ";

        //    str = " Select A.ACCESSORY, Tran_Type, l.Rate, LEFT( CONVERT(varchar, Tran_Date ,113),17)  TranDate ,Tran_SUserName,isnull(ApprovedRemark,'') ApprovedRemark  ";
        //    str += "      from Export_Bom_Accessory_log L  ";
        //    str += "          Left join ACCESSORY A on L.Accessory = A.ID ";
        //    str += "          Inner join (   Select  E.Key_Number,E.Accessory,Tran_No  ";
        //    str += " 			            from Export_Bom_Accessory_log E          ";
        //    str += "  	                    Group by E.Key_Number,E.Accessory,Tran_No  ";
        //    str += "  	                    Having MAX(Rate) <> MIN(Rate)  or (Count(Tran_No) =1  and Tran_No >	(Select Min(Tran_No) Tran_No  ";
        //    str += "		from Export_Bom_Accessory_log   ";
        //    str += "	where Key_Number = '" + KeyNo + "'   ";
        //    str += "		and Accessory not in (Select ID from ACCESSORY   ";
        //    str += "			where ACCESSORY in ('CUTTING','SEWING','Washing','FINISHING','FIXED SALARY','FACTORY OVERHEAD','TESTING CHARGES','MARK UP'))  ";
        //    str += "		))  ";
        //    str += "  	                 ) H On L.Key_Number = H.Key_Number and L.Accessory = H.Accessory and L.Tran_No = H.Tran_No ";
        //    str += "  where L.Key_Number = '" + KeyNo + "' and isnull(A.BudGroup_Prod,'') <> 'O' ";
        //    if (Accessory != "")
        //        str += "    and L.Accessory = " + Accessory + "  ";
        //    str += "  Order by   A.BudGroup_Prod, A.ACCESSORY,Tran_Date  ";


        str = "Sp_BudLog '" + KeyNo + "'," + (Accessory == "" ? "0" : Accessory) + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        strReport = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;max-width: 700px;'> ";
        strReport += "<tr> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' >  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Item  </th> ";
        //strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' >  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Date </th> ";
        strReport += "<th style='padding-right:2px;border-color:black;font-weight: bold;text-align:right' > Budget  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > User  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Remark  </th> ";
        strReport += "</tr> ";
        var MatName = "";
        foreach (DataRow row in dt.Rows)
        {
            strReport += "<tr> ";
            if (row["MatTypeRow"].ToString() == "1")
                strReport += "<th style='padding-left: 2px;text-align:left' RowSpan='" + row["MatTypeCnt"].ToString() + "' > " + row["MatTypeNAME"].ToString() + " </th> ";

            if (MatName != row["ACCESSORY"].ToString())
            {
                strReport += "<th style='padding-left: 2px;text-align:left' RowSpan='" + row["Cnt"].ToString() + "' > " + row["ACCESSORY"].ToString() + " </th> ";
                MatName = row["ACCESSORY"].ToString();
            }
            //  strReport += "<th style='padding-left: 2px;text-align:left' > " + row["Tran_Type"].ToString() + " </th> ";
            strReport += "<th style='padding-left: 2px;text-align:left' > " + row["TranDate"].ToString() + " </th> ";
            strReport += "<th style='padding-right: 2px;text-align:right;" + (row["Cnt"].ToString() != "1" ? "background-color: yellow;" : "") + "'  > " + Convert.ToSingle(row["Rate"].ToString()).ToString("####0.00") + "  </th> ";
            strReport += "<th style='padding-left: 2px;text-align:left' > " + row["Tran_SUserName"].ToString() + "  </th> ";
            strReport += "<th style='padding-left: 2px;text-align:left' > " + row["ApprovedRemark"].ToString() + "  </th> ";
            strReport += "</tr> ";
        }
        strReport += "</table> ";


        // }

        ltrReport.Text = strReport;
    }
}