using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Entry_TechnicalSheet_Mail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = "";
        if (Request.QueryString["DDate"] != null)
        {
            BindReport(Request.QueryString["DDate"].ToString());
        }
    }


    public void BindReport(string DDate)
    {
        DataTable dt = new DataTable();
        string str = "Select D.id,Convert(varchar,DDate,106) DDate ,P.N_CompCode,DType,Style,Problem,Solution,Url_1,Url_2,Url_3,Url_4 from Ol_Defect_and_Solution D ";
        str += " Left Join PREMISES P on D.Compcode = P.CompCode  where DDate = '" + DDate + "' ";

        string Compcode = "0";
        if (Compcode != "0")
            str += "   and  D.Compcode ='" + Compcode + "'  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        int rowCount = 1;
        var recRow = "";

        recRow = recRow + " <table id='Tbl-1' Class='table2excel'  border='1' cellspacing='1' cellpadding='3' bordercolor='#7e7e7e' style='margin-left:20px;width:1000px; font: normal 15px Tahoma; border-collapse: collapse;'>  ";

        //recRow = recRow + "<table id='tblPrintInspectData'  cellspacing='0' bordercolor='#7e7e7e'  cellpadding='0' border='1' style='width: 1000px; font-size: 14px; border-collapse: collapse'> ";
        recRow = recRow + " <thead> ";
        recRow = recRow + " <tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;'> ";
        recRow = recRow + " <td class='InHead' style='width: 40px;'>SL.NO</td> ";
        recRow = recRow + " <td class='InHead' style='width: 120px;'>PREMISES</td> ";
        recRow = recRow + " <td class='InHead' style='width: 350px;'>PROBLEM</td> ";
        recRow = recRow + " <td class='InHead' style='width: 400px;' colspan='3'>SKETCH</td> ";
        recRow = recRow + " <td class='InHead' style='width: 350px;'>SOLUTION</td> ";
        recRow = recRow + " </tr>";
        recRow = recRow + " </thead> ";
        recRow = recRow + " <tbody>";

        if (dt.Rows.Count == 0)
            recRow = recRow + " <tr style='vertical-align: top;' >  <td colspan='7'> No Entry </td>  </tr> ";

        var EntDate = "";

        foreach (DataRow dtrow in dt.Rows)
        {

            if (EntDate != dtrow["DDate"].ToString())
            {
                recRow = recRow + " <tr style='vertical-align: top;' >  <td colspan='7' >  Date : " + dtrow["DDate"].ToString() + " </td>  </tr> ";
                EntDate = dtrow["DDate"].ToString();
            }

            recRow = recRow + "<tr style='vertical-align: top;' >";
            recRow = recRow + "<td class='InHead' > " + rowCount + "</td>";
            recRow = recRow + "<td class='InHead'  style='text-align: left; text-transform: uppercase' > <Label name='StyleNo'>" + dtrow["N_CompCode"].ToString()
                + " </label>   <br/> <br/> <Label id='LblType" + rowCount + "' name='LineNo' >" + dtrow["DType"].ToString()
                + " </label> <br/> <br/> <Label id='LblStyle" + rowCount + "' name='StyleNo' >  " + dtrow["Style"].ToString() + " </label>  </td>  ";

            recRow = recRow + "<td class='InHead'  style='text-align: left; text-transform: uppercase' > <Label name='KeyNumber'>" + dtrow["Problem"].ToString() + " </label></td>";

            var URL = "";
            if (dtrow["Url_1"].ToString() != "")
                URL = " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_1"].ToString() + "' style='max-height: 200px;Max-width:200px;'    /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";

            URL = "";
            if (dtrow["Url_2"].ToString() != "")
                URL = " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_2"].ToString() + "' style='max-height: 200px;Max-width:200px;' /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";

            URL = "";
            if (dtrow["Url_3"].ToString() != "")
                URL = "<img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_3"].ToString() + "' style='max-height: 200px;Max-width:200px;' /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";
            
            recRow = recRow + "<td class='InHeadright' style'text-align: left; text-transform: uppercase'> <Label id='LblSolution" + rowCount + "' name='KP'  >" + dtrow["Solution"].ToString() + " </label> </td>";
            recRow = recRow + " </tr>";
            rowCount = rowCount + 1;
        }

        recRow = recRow + " </tbody>";
        recRow = recRow + " </table>";

        ltrReport.Text = recRow;

    }


}