using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data;

public partial class Production_Report_ActualProductionSummary_ActualProductionSummaryUC : System.Web.UI.UserControl
{
    string TDate, FDate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           // BindDatalist("01-feb-2015", "19-Mar-2015");
        }
    }

    public void BindDatalist(string ToDate, string FromDate)
    {
        try
        {
            string str = string.Empty;
            TDate = ToDate;
            FDate = FromDate;
            str = "SP_ActualProductionSummary '" + ToDate + "','" + FromDate + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            ViewState["MainDt"] = dt;
            DataTable distinctdt = new DataTable();
            DataView view = new DataView(dt);
            distinctdt = view.ToTable(true, "COMPCODE");
            DListActualProductionSummary.DataSource = distinctdt;
            DListActualProductionSummary.DataBind();
            LblTotal.Text = "<B>Total :</b> " + " " + dt.Compute("Sum(Total)", "1=1");  
        }
        catch { }
    }

    protected void DListActualProductionSummary_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField Hcompcode = (HiddenField)e.Item.FindControl("Hcompcode");
                Literal LtrlActualProductionSummary = (Literal)e.Item.FindControl("LtrlActualProductionSummary");

                DataView dtv = ((DataTable)ViewState["MainDt"]).DefaultView;
                dtv.RowFilter = "COMPCODE= '" + Hcompcode.Value + "'";
                DataTable dt = dtv.ToTable();



                string str = string.Empty;
                if (dt.Rows.Count > 0)
                {
                    for (int i = 1; i < dt.Columns.Count; i++)
                    {
                        str = "  <table  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '> ";
                        str += " <tr> ";
                        //str += " <td align='center' valign='Center' style='font-weight: bold;' rowspan=2 width=100px>" + dt.Rows[0]["COMPCODE"].ToString() + "</td> ";
                        //str += " <td align='center' valign='Center' style='font-weight: bold;' width=100px>Total</td> ";
                        //for (int j = 1; j < dt.Columns.Count - 2; j++)
                        //{
                        //    string colName = "Col" + j;
                        //    if (dt.Rows[0][colName].ToString() != "")
                        //    {

                        //        str += " <td align='center' valign='Center' style='font-weight: bold;' width=50px>" + dt.Rows[0][colName].ToString() + "</td> ";
                        //    }
                        //}
                        //str += " </tr> ";


                        string Mmm = string.Empty;
                        //str += " <td align='center' valign='Center' style='font-weight: bold;' rowspan=2 width=100px>" +  dt.Rows[0]["COMPCODE"].ToString() + "&nbsp; &nbsp;&nbsp; " + dt.Rows[1]["Total"].ToString() + "</td> ";
                        //str += " <td align='Left' valign='Center' style='font-weight: bold;' rowspan=2 width=130px>";
                        //Mmm = LinkCReator(dt.Rows[0]["COMPCODE"].ToString());
                        //str += Mmm;                        
                        //str += "<Span style='padding-left:20px'> " + dt.Rows[1]["Total"].ToString() + "</span></td> ";

                        //str += " <td align='center' valign='Center' style='font-weight: bold;' width=100px>Total</td> ";

                        str += " <td align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;' rowspan=2 width=60px>";
                        Mmm = LinkCReator(dt.Rows[0]["COMPCODE"].ToString());
                        str += Mmm;
                        str += "</td>";
                        str += " <td align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;padding-left:5px;' rowspan=2 width=40px> " + dt.Rows[1]["Total"].ToString() + "</td> ";
                        for (int j = 1; j < dt.Columns.Count - 2; j++)
                        {
                            string colName = "Col" + j;
                            if (dt.Rows[0][colName].ToString() != "")
                            {

                                str += " <td align='center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=40px>" + dt.Rows[0][colName].ToString() + "</td> ";
                            }
                        }
                        str += " </tr> ";


                        str += " <tr> ";
//                        str += " <td align='center' valign='Center' style='font-weight: bold;'  width=50px> <a href='../LinePlan/Default.aspx?ActProd=1&compcode=" + dt.Rows[0]["COMPCODE"].ToString() + "&FromDate=" + TDate + "&Todate=" + FDate + "'> " + dt.Rows[1]["Total"].ToString() + " </a> </td> ";

                        //str += " <td align='center' valign='Center' style='font-weight: bold;'  width=50px> " + dt.Rows[1]["Total"].ToString() + " </td> ";

                        for (int j = 1; j < dt.Columns.Count - 2; j++)
                        {
                            string colName = "Col" + j;
                            if (dt.Rows[1][colName].ToString() != "")
                            {

                                str += " <td align='center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'  width=50px>" + dt.Rows[1][colName].ToString() + "</td> ";
                            }
                        }
                        str += " </tr> ";


                    }
                    str += " </table> ";
                }
                LtrlActualProductionSummary.Text = str;
            }
        }
        catch { }
    }

    public string LinkCReator(string LinkValue)
    {
        string strLink;
        strLink = " <a  href=\"Default.aspx?Compcode=" + LinkValue + "&Type=2&Todate=" + TDate + "&Fromdate=" + FDate + "\"  ><span style=\"color:Black;padding-left:5px\">  " + LinkValue + "</span></a>";        
        return strLink;
    }
    protected void ImgStyle_Click(object sender, ImageClickEventArgs e)
    {
        TextBox txtDateTo = (TextBox)Parent.FindControl("txtDateTo");
        TDate = txtDateTo.Text;
        TextBox txtDate = (TextBox)Parent.FindControl("txtDate");
        FDate = txtDate.Text;


        Response.Redirect("Default.aspx?Compcode=GG193&Type=2&Todate=" + TDate + "&Fromdate=" + FDate + "&StyleNo=" + txtStyle.Text + "");
    }
}