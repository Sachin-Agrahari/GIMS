using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Budgeting_BudHistory : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        var Style = "0";
        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }

        string strReport = " ";
        DataTable dt;

        string str = " select distinct S.STYLENO Style,EOD.KEY_NUMBER,Sampling_Type,Convert(varchar,EO.Order_Date,106) Order_Date1,EO.Order_Date ";
        str += " , stuff(( ";
        str += " 	Select '@' + ChallanNo+','+ Convert(varchar,ChallanDt,106) + ',' + cast(Qty as varchar(5)) +','+ T.Sampling_Type  ";
        str += " 		from  SampleOrderChallan  SOC   Left Join Sampling_Type T on SOC.Sampling_Type = T.ID  ";
        str += " 		where SOC.Key_number = EO.KEY_NUMBER and SOC.Style = EO.Style ";
        str += " 		For xml path('') ";
        str += " 	  ),1,1,'') SampleChallan ";
        str += " from Export_Order_Detail EOD ";
        str += " 	Left Join EXPORT_ORDER EO on EO.KEY_NUMBER =EOD.KEY_NUMBER ";
        str += " 	Left Join Style S on Eo.Style = S.id ";
        str += " Where EoD.Style =" + Style;
        str += " Order by EO.Order_Date ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        strReport = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 1000px; '> ";
        strReport += "<tr> ";
        strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left;' rowspan='2'  > Style  </th> ";
        strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left;' rowspan='2'  > KEY# </th> ";
        strReport += "<th class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:left;' rowspan='2'  > Sampling_Type  </th> ";
        strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:left;' rowspan='2'  > Order Date  </th> ";
        strReport += "<th class='GridHeader_Vista' style='  padding-left: 2px;border-color:black;font-weight: bold;text-align:center;' Colspan='4' > SampleChallan  </th> ";
        strReport += "</tr> ";

        strReport += "<tr> ";
        strReport += "<th class='GridHeader_Vista' style='padding-right: 2px;border-color:black;font-weight: bold;text-align:left' > Challan#  </th> ";
        strReport += "<th class='GridHeader_Vista' style='padding-right: 2px;border-color:black;font-weight: bold;text-align:left' > Challan Dt  </th> ";
        strReport += "<th class='GridHeader_Vista' style='padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Qty  </th> ";
        strReport += "<th class='GridHeader_Vista' style='padding-right: 2px;border-color:black;font-weight: bold;text-align:left' > Sampling Type  </th> ";
        strReport += "</tr> ";
        foreach (DataRow row in dt.Rows)
        {
            string[] SampleChallan = row["SampleChallan"].ToString().Split('@');


            if (SampleChallan.Length > 0)
            {
                int Rcnt = 0;
                foreach (string rowS in SampleChallan)
                {
                    strReport += "<tr> ";
                    if (Rcnt == 0)
                    {
                        strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Style"].ToString() + " </th> ";
                        strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["KEY_NUMBER"].ToString() + " </th> ";
                        strReport += "<th style='padding-right: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Sampling_Type"].ToString() + "  </th> ";
                        strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Order_Date1"].ToString() + "  </th> ";
                    }
                    Rcnt++;
                    string[] SampleChallanCol = rowS.Split(',');
                    if (SampleChallanCol.Length > 0)
                    {
                        int Ccnt = 0;
                        foreach (string rowC in SampleChallanCol)
                        {
                            Ccnt++;

                            var url = @"/Reports/SampleChallan.aspx?ChallanNo=" + rowC + "&Compcode=&ReportType=Record Copy";
                            var URL_EmpDetail = "javascript:window.open('" + url + "";
                            if (Ccnt == 1)
                                strReport += "<th nowrap align=left  > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + rowC + " </a> </u>  </th>";
                            else  if (Ccnt == 3)
                                strReport += "<th style='padding-left: 2px;text-align:right;' >" + rowC + "</th> ";
                            else
                                strReport += "<th style='padding-left: 2px;text-align:left;' >" + rowC + "</th> ";

                        }
                    }
                    else
                        strReport += "<th style='padding-left: 2px;text-align:left' >  </th> ";

                    strReport += "</tr> ";
                }

            }
            else
            {
                strReport += "<tr> ";
                strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Style"].ToString() + " </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["KEY_NUMBER"].ToString() + " </th> ";
                strReport += "<th style='padding-right: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Sampling_Type"].ToString() + "  </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' rowspan='" + SampleChallan.Length + "' > " + row["Order_Date1"].ToString() + "  </th> ";
                strReport += "<th style='padding-left: 2px;text-align:left' >  </th> ";
                strReport += "</tr> ";
            }

        }
        strReport += "</table> ";

        ltrReport.Text = strReport;
    }


}