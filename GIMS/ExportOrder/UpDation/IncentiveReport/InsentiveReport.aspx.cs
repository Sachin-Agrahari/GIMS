using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_IncentiveReport_InsentiveReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //string Fdate = "01-Jan-2016";
        //string Tdate = "31-Jan-2016";
        //string Compcode = "GG506";
        //  string FinalId = Request.QueryString["FinalId"].ToString();

        string FinalId = Request.QueryString["FinalId"].ToString();
        string Fdate = Request.QueryString["FDate"].ToString();
        string Tdate = Request.QueryString["Tdate"].ToString();
        string Compcode = Request.QueryString["Compcode"].ToString();
        string ExcelType = Request.QueryString["ExcelType"].ToString();
        CreateInsentiveReport(Fdate, Tdate, Compcode, FinalId, ExcelType);
    }

    public void CreateInsentiveReport(string FDate, string TDate, string CompCode, string FinalId, string ExcelType)
    {


        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=StyleInsentive.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");


        string strData = "Sp_IncentiveDetail '" + FDate + "','" + TDate + "','" + CompCode + "','',''," + FinalId + "," + ExcelType + " ";

        //string Str = "SP_OLExportToExcel '" + KeyNumber + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strData).Tables[0];



        string AllBorder = " border:solid 1px  #808080 ;  cellspacing=0;font-size:11px";

        string Header = " border:solid 1px  #808080 ;  cellspacing=0;font-family:calibary;font-weight:bold;font-size:12px";
        string str = "";
        if (ExcelType == "0")
            str = "<table style='font-size:16px;' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px; " + Header + "'  colspan=15 ><Storng>   <Center> List of style achieved the incentive target   </Center> </Storng>  </td><td style='text-align:center' colspan=5><strong> " + dt.Rows[0]["Unit"].ToString() + " </strong></td> </tr>";
        else
            str = "<table style='font-size:16px;' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px; " + Header + "'  colspan=14 ><Storng>   <Center> List of style achieved the incentive target   </Center> </Storng>  </td><td style='text-align:center' colspan=5><strong> " + dt.Rows[0]["Unit"].ToString() + " </strong></td> </tr>";



        str += " <tr style='height:20px'>  ";

        str += "<td style='" + AllBorder + ";border-right:none;'> </td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'> </td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        // str += "<td style='" + AllBorder + ";border-left:none;border-right:none;' colspan=8> <strong>  " + dt.Rows[0]["Prod_Start_dt"].ToString() + "   To   " + dt.Rows[0]["Prod_End_dt"].ToString() + " </strong></td>";

        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;' colspan=11> <strong>  " + FDate + "   To   " + TDate + " </strong></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        if (ExcelType == "0")
            str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;'></td>";
        str += "<td style='" + AllBorder + ";border-left:none;border-right:none;''></td>";
        str += "<td style='" + AllBorder + ";border-left:none;'></td>";

        str += " </tr>";


        str += "  <tr>";

        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:center'>Unit </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:center'>Line no</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:center'>Style no.</td>";
        if (ExcelType == "0")
            str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:center'>FR Style</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:right'>Plan Qty</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:right'> Qty_made </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:right'>Eff</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:Left'>  Prod_Start_dt</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2 style='vertical-align:middle;text-align:Left'>Prod_comp_dt  </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' colspan=3> Floor Incharge </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' colspan=3>Superviser </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' colspan=3> QC  </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' colspan=3> QA </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' colspan=3> M/C MECHANIC </td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc'' rowspan=2> Amount <br/>(Rs)  </td>  ";
        str += " </tr>";


        str += " <tr > ";

        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Name</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Card No.</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Amount</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''>Name</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''>Card No.</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Amount</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Name</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Card No.</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Amount</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Name</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Card No.</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Amount</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Name</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Card No.</td>";
        str += "<td style='" + AllBorder + ";background-color:#cfcccc''> Amount</td>";
        str += "</tr>";



        // str += " <tr style='background-color:#cfcccc'>  ";
        //str += " <tr>  ";

        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'>506 </td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'>Jan-16 </td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";
        //str += "<td style='" + AllBorder + ";background-color:#cfcccc'></td>";

        //str += " </tr>";



        foreach (DataRow Row in dt.Rows)
        {

            str += " <tr>  ";

            str += "<td style='" + AllBorder + "' >  " + Row["Unit"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >  " + Row["lineNo"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' style='text-align:Left'> '" + Row["Main_STYLENO"].ToString() + " </td>";
            if (ExcelType == "0")
                str += "<td style='" + AllBorder + "' style='text-align:Left'> " + Row["Main_Styleno"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >  " + Row["PlanQty"].ToString() + "   </td>";
            str += "<td style='" + AllBorder + "' >  " + Row["Qty_Made"].ToString() + "   </td>";
            str += "<td style='" + AllBorder + "' >  " + Row["Eff"].ToString() + "   </td>";
            str += "<td style='" + AllBorder + "' style='text-align:Left'> " + Row["Prod_Start_dt"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "'  style='text-align:Left'> " + Row["Prod_End_dt"].ToString() + "  </td>";
            str += "<td style='" + AllBorder + "' > " + Row["Floor_InchargeName"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' > " + Row["Floor_InchargeCardNo"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' > " + Row["Floor_Amt"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >" + Row["Superviser_Name"].ToString() + "</td>";
            str += "<td style='" + AllBorder + "' > " + Row["Superviser_CardNo"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' > " + Row["Superviser_Amt"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >" + Row["QC_Name"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >" + Row["QC_CardNo"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >" + Row["QC_Amt"].ToString() + " </td>";
            str += "<td style='" + AllBorder + "' >" + Row["QA_Name"].ToString() + "</td>";
            str += "<td style='" + AllBorder + "' >" + Row["QA_CardNo"].ToString() + "  </td>";
            str += "<td style='" + AllBorder + "' >" + Row["QA_Amt"].ToString() + "  </td>";

            str += "<td style='" + AllBorder + "' >" + Row["MC_Name"].ToString() + "</td>";
            str += "<td style='" + AllBorder + "' >" + Row["MC_CardNo"].ToString() + "  </td>";
            str += "<td style='" + AllBorder + "' >" + Row["MC_Amt"].ToString() + "  </td>";

            str += "<td style='" + AllBorder + "' > " + Row["Amount"].ToString() + "  </td>";

            str += " </tr>";


        }
        str += " </table> ";
        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }

}