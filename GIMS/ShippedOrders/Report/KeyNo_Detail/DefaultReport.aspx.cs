using Microsoft.ApplicationBlocks.Data;
using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Reflection;
using System.IO;


public partial class ShippedOrders_Report_KeyNo_Detail_DefaultReport : System.Web.UI.Page
{

    public static Decimal TotalLit = 0;
    public String Key_Number;
    Globle gr = new Globle();

    public static DataTable dtExcel = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {
            if (Request.QueryString["Key_number"] != null)
            {
                string keyNos = Request.QueryString["Key_number"].ToString();
                string str = "Select Item from dbo.split('" + keyNos + "',',') ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                //DtListMulKeys.DataSource = dt;
                //DtListMulKeys.DataBind();
              
                keyNos = dt.Rows[0]["Item"].ToString();
                BindReport(keyNos);
                Getvalue(keyNos);
            }

        }
    }

    public void Getvalue(string Key_Number)
    {
        string str = "Sp_ORderDetail '" + Key_Number + "'";
        SqlDataReader z;
        z = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        if (z.Read())
        {
            lbl_Buyer.Text = z["BuyerAlias"].ToString();
            lbl_Style.Text = z["StyleNo"].ToString();
        }
    }
    protected void Page_Init(Object sender, EventArgs e)
    {
        HiddenField1.Value = Request.QueryString["Key_number"].ToString();  
    }

    void BindReport(string key_Number)
    {

        BindReportNew();


        JobWork.BindGrid(key_Number, "Palla Job Work (J)");
        if (((HiddenField)JobWork.FindControl("HdataChk")).Value == "0")
            DPalla.Visible = false;

        FillData(key_Number, "TESTING CHARGES");





    }

   
    
    public void BindReportNew()
    {
        string str = string.Empty;
        string key_Number = Request.QueryString["Key_number"].ToString();
        int count = 0;

      
        str = "OL_SPBindProductionData '" + key_Number + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            count = i;

            Label lblTitle = new Label();

            //if ((dt.Rows.Count - 1) == i)
            //{

            //    ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br style='page-break-before: initial;'/>"));
            
            //}
            //else
            //{
            //    ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br class='PageBreakAfter'/>"));
            //}

           

            lblTitle.Text = "<H2>" + dt.Rows[i]["FabAcc"].ToString() + "</H2>";



            ProdPlaceHolder_UC.Controls.Add(lblTitle);
           
            if (lblTitle.Text.Contains("(J)"))
            {
                var ProdDetControl = LoadControl("~/Production/Report/JobWork/JobWork.ascx");
                ProdPlaceHolder_UC.Controls.Add(ProdDetControl);
                Type T1 = ProdDetControl.GetType();
                MethodInfo mymethod1 = T1.GetMethod("BindGrid");
                mymethod1.Invoke(ProdDetControl, new object[] { key_Number, dt.Rows[i]["FabAcc"].ToString() });
                ProdDetControl.EnableViewState = false;
                ProdDetControl.ID = (ProdPlaceHolder_UC.Controls.Count - 1).ToString();
            }

            else
            {

                var ProdDetControl = LoadControl("~/Production/Report/ProductionDetails_IE/ProductionDetail_IEUC.ascx");
                ProdPlaceHolder_UC.Controls.Add(ProdDetControl);
                Type T1 = ProdDetControl.GetType();
                MethodInfo mymethod1 = T1.GetMethod("FillData");
                mymethod1.Invoke(ProdDetControl, new object[] { key_Number, dt.Rows[i]["FabAcc"].ToString() });
                ProdDetControl.EnableViewState = false;
                ProdDetControl.ID = (ProdPlaceHolder_UC.Controls.Count - 1).ToString();
            }

         //   ProdPlaceHolder_UC.Controls.Add(new LiteralControl("  <br  class='PageBreak'/>"));

        }
    }



    public void FillData(string Key_Number, string Department)
    {
        try
        {
            DataTable dtt = new DataTable();
            string strSelect = " Select R.Grn_no, Convert(varchar,R.Grn_dt,106) Grn_dt, Ve.Name As Vendor,Convert(varchar,R.Invoice_dt,106) Invoice_dt, R.Invoice_No,cast(round(R.Bill_Amount,2) as numeric(10,2)) Bill_Amount,Bo.Name As Buyer, St.StyleNo, R.CompCode,  ";
            strSelect += "  R.Exp_Inv_No,Convert(varchar,R.Exp_Inv_Date,106)  Exp_Inv_Date, B.bill_type,  R.Key_number ";
            strSelect += "      , (Select isnull(Qty,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Qty  ";
            strSelect += "  , (Select isnull(Avg_Rate,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Avg_Rate ";
            strSelect += " , (Select isnull(CCurr_Conv,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as CCurr_Conv  From Receive_Bill R Left Join Pty_Mt Ve On R.Vendor = Ve.ID ";
            strSelect += "  Left Join Pty_Mt Bo On R.Buyer = Bo.ID Left Join Style St On R.Style = St.ID Left Join Bill_type          B             On R.Bill_Type = B.ID  ";
            strSelect += "  where R.Key_Number = '" + Key_Number + "' and B.bill_type= '" + Department + "' ";

            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];

            if (dtt.Rows.Count == 0)
                DTesting.Visible = false;

            //DataTable Dt = dtt;

            string strHeader = " <table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;font-weight:bold'><tr > <td style='text-align:Left;font-size:medium'> " + Department + " DETAIL</td></tr></table>";

            string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            str += "<tr style='background-color:lightgray;'><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  > Receipt No.<br/> Export Inv. No.  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Receipt Date<br/> Exp. Inv. Dt. </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Buyer <br/> Style No </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill Type </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill No. </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill Date </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Bill Amount</td> ";
            str += "</tr> ";

            string Party = "";
            Double BillAmount = 0;
            if (dtt.Rows.Count > 0)
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    if (dtt.Rows[i]["Vendor"].ToString().ToUpper() != Party.ToUpper())//Grouping of Permises                        
                    {
                        //if (i != 0)
                        //    str += "</table><div style='text-align:right;font: Bold 11px Arial, Helvetica, sans-serif;padding-right:10px'> Party Wise Total : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + BillAmount + " </div><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        //BillAmount = 0;
                        str += "<tr><td Colspan='7'><strong>" + dtt.Rows[i]["Vendor"].ToString() + "</strong></td>  </tr>";
                        Party = dtt.Rows[i]["Vendor"].ToString();
                    }

                    str += "<tr><td style='width:80px;'>" + dtt.Rows[i]["Grn_No"].ToString() + " <br/> " + dtt.Rows[i]["Exp_Inv_no"].ToString() + "</td>  ";
                    str += "<td style='width:80px;'>" + dtt.Rows[i]["grn_dt"].ToString() + " <br/> " + dtt.Rows[i]["Exp_Inv_Date"].ToString() + "</td>  ";
                    str += "<td style='width:200px;' >" + dtt.Rows[i]["Buyer"].ToString() + " <br/> " + dtt.Rows[i]["StyleNo"].ToString() + "</td>  ";
                    str += "<td style='width:150px;' >" + dtt.Rows[i]["bill_Type"].ToString() + " </td>  ";
                    str += "<td style='width:100px;'>" + dtt.Rows[i]["Invoice_No"].ToString() + " </td>  ";
                    str += "<td style='width:80px;'>" + dtt.Rows[i]["Invoice_dt"].ToString() + " </td>  ";
                    str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[i]["Bill_Amount"].ToString() + " </td>  </tr>";
                    BillAmount += Convert.ToDouble(dtt.Rows[i]["Bill_Amount"].ToString());

                }

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Total Bill Amount </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px'>" + BillAmount + " </td>  </tr>";

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Shipped Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[0]["Qty"].ToString() + " </td>  </tr>";

         
                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Actual Value : Total Bill Amount / Shipped Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + Math.Round((BillAmount / Convert.ToDouble((((dtt.Rows[0]["Qty"].ToString() == "") ? "1" : (dtt.Rows[0]["Qty"].ToString()))))), 1).ToString() + " </td>  </tr>";
            }
            else
            {
                str += "<tr  ><td Colspan='7' Style='text-align:left;padding-right:15px;font-weight:bold'> No Records Found. </td>  </tr>";
            }

            str += " </table>";
            Literal1.Text = strHeader + "<br>" + str;

           

            ViewState["Dtexcel"] = dtExcel;
            //Literal1.Text =  "<br>" + str;
        }
        catch
        {
        }
    }

    protected void ImgBtnExcel_Click(object sender, ImageClickEventArgs e)
    {
        ExporttoExcel((DataTable)ViewState["Dtexcel"]);
    }

    private void ExporttoExcel(DataTable table)
    {
        GridView GridView1 = new GridView();
        GridView1.AllowPaging = false;

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearContent();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //  HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");
        HttpContext.Current.Response.AddHeader("content-disposition",
           "attachment;filename=OCRReport(Key_Number=" + Request.QueryString["Key_number"].ToString() + ").xls");


        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font
        HttpContext.Current.Response.Write("<font style='font-size:15.0pt; font-family:Calibri;'>");
        HttpContext.Current.Response.Write("<BR><BR><BR>");
        //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
        HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
          "style='font-size:15.0pt; font-family:Calibri; background:white;'> ");
        //am getting my grid's column headers
        int columnscount = GridView1.Columns.Count;



        HttpContext.Current.Response.Write("<TR>");
        HttpContext.Current.Response.Write("<Td colspan=3 align='center' style='font-size:20.0pt;'>");
        HttpContext.Current.Response.Write("<strong>");
        HttpContext.Current.Response.Write("Style Costing");
        HttpContext.Current.Response.Write("</strong>");
        HttpContext.Current.Response.Write("</Td>");
        HttpContext.Current.Response.Write("</TR>");

        foreach (DataRow row in table.Rows)
        {//write in new row
            HttpContext.Current.Response.Write("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (row.ItemArray[0].ToString().Contains("$"))
                {
                    HttpContext.Current.Response.Write("<Td colspan=3 align='Center'>");
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write("</Td>");
                    break;
                }
                if (i == 0)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write("</Td>");
                }
                else
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

            }

            HttpContext.Current.Response.Write("</TR>");
        }
        HttpContext.Current.Response.Write("</Table>");
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }

    protected void BtnKeys_Click(object sender, EventArgs e)
    {
        LinkButton BtnKeys = (LinkButton)sender;       
    }

    protected void DtListMulKeys_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
