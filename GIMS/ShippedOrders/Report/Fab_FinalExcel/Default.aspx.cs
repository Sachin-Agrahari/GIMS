using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Text;

public partial class ShippedOrders_Report_Fab_Sum_After_Cut_FabricDet : System.Web.UI.Page
{
    Globle gr = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            //  VirtualPath();
            string Key_Number = Request.QueryString["Key_Number"];
            string Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            string Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            string Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            string Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            string Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();
            string TypeOFData = Request.QueryString["DataType"] == null ? "" : Request.QueryString["DataType"].ToString();

            string CompCode = "";
            if (TypeOFData == "")
                BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID, "");
            else if (TypeOFData == "1")
            {
                if (Key_Number == "")
                {
                    Key_Number = Session["OWKeys"].ToString();
                }
                CreateExcelForShippedData(Key_Number);
            }
            else if (TypeOFData == "2")
                CreateExcelCut(Key_Number);
            else if (TypeOFData == "3")
                BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID, TypeOFData);
            else if (TypeOFData == "5")
            {
                string Fillter = Request.QueryString["Fillter"] == null ? "" : Request.QueryString["Fillter"].ToString();
                ExportStyle(Key_Number, Fillter);
            }
            //   CreateExcelCut(Key_Number);


        }
    }

    #region BindReport
    //public override void VerifyRenderingInServerForm(Control control)
    //{
    //    //base.VerifyRenderingInServerForm(control);
    //}
    void CreateExcelCut(string KeyNumber)
    {

        //  HttpContext.Current.Response.Clear();
        //  HttpContext.Current.Response.ClearContent();
        // HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=OCRReport.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font


        DataTable dt;
        //string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
        //StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
        //StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0];

        SqlParameter[] paramsToStore = new SqlParameter[8];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = KeyNumber;// dt.Rows[0][0];

        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = "";

        paramsToStore[2] = new SqlParameter("@Fabric_ID", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = "";

        paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = "";

        paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = "";

        paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = "";

        paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 20;
        paramsToStore[6].Value = "";

        paramsToStore[7] = new SqlParameter("@MainFabric", SqlDbType.NVarChar);
        paramsToStore[7].Size = 20;
        paramsToStore[7].Value = "Y";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Cutting_Details_PP]", paramsToStore).Tables[0];
        string key_number = "";
        string LBorder = " border-left:solid 1px  #808080; cellspacing=0; ";
        string RBorder = " border-right:solid 1px  #808080; cellspacing=0; ";
        string TBorder = " border-Top:solid 1px  #808080; cellspacing=0; ";
        string BBorder = " border-bottom:solid 1px  #808080 ;  cellspacing=0;";

        string str = "<table style='font-size:16px;' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px; " + LBorder + RBorder + TBorder + BBorder + "'  colspan=11><Strong>   <Center> FABRIC STATUS SUMMARY AFTER CUT  </Center> </Strong>  </td> </tr>";
        // Border=1;
        int ccount = 0;


        foreach (DataRow Row in dt.Rows)
        {
            string dis = Math.Round(float.Parse(Row["Required_Extra_GRN"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra_GRn"].ToString() + " (" + Row["Required_Extra_per_GRn"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra_GRn"].ToString() + " (" + Row["Required_Extra_per_GRn"].ToString() + "%) <br/> </span>");
            str += " <tr>  ";

            if (key_number != Row["Key_Number"].ToString())
            {
                DataView Dv = dt.DefaultView;
                Dv.RowFilter = " Key_Number = '" + Row["Key_Number"].ToString() + "' ";
                str += "   <td valign='Center' RowSpan=" + (6 * Dv.Count) + " Style='" + LBorder + BBorder + "' ><center> " + ++ccount + " </center> </td>";
                key_number = Row["Key_Number"].ToString();
            }

            str += "<td RowSpan=6 style='" + LBorder + BBorder + "' > " + Row["Item"].ToString() + " " + Row["Fab_Acc_Process"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  " + Row["Buyer_Name"].ToString() + " </td>";
            str += "<td align='left' > " + Row["StyleNO"].ToString() + " </td>";


            //str += "<td style='" + LBorder + TBorder + "' >  Sample  </td>";
            //str += "<td  > " + Row["Cutting_Avg"].ToString() + " </td>";
            str += "<td style='" + LBorder + "'> Sample(" + Row["Cutting_Avg"].ToString() + " + " + Row["Lyr_per"].ToString() + " %  + " + Row["CPL_per"].ToString() + "%)  </td>";
            str += "<td  > " + Row["Sample_Avg_Total"].ToString() + " </td>";


            str += "<td style='" + LBorder + TBorder + "' > Received  </td>";
            str += "<td  > " + Row["Grn_Qty"].ToString() + " </td>";
            str += "<td style='" + LBorder + TBorder + "'  >  BO  </td>";
            str += "<td>  </td>";
            str += "<td align='right'  style='" + RBorder + "' > " + Row["OrderQty"].ToString() + " </td> </tr>";
            // str += "<td  style='" + LBorder + BBorder + RBorder + TBorder + "' >   </td> </tr>";
            //    str += "<td align='right' >FOB </td> ";
            //    str += "<td align='right'> " + Row["TCost"].ToString() + " </td> ";
            //    str += "<td align='right' style='" + RBorder + "'  > " + Row["CostLac"].ToString() + "  </td> </tr>";

            str += "<tr>  <td style='" + LBorder + "' > " + Row["SampleMerchant"].ToString() + " </td>";
            str += "<td align='left'  > " + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' > FIT (" + Row["FIT_Avg"].ToString() + " + " + Row["Fit_Wastage"].ToString() + "% + " + Row["Fit_CPL_Per"].ToString() + "%)  </td>";
            str += "<td  > " + Row["FIT_Avg_Total"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Required  </td>";
            str += "<td > " + Row["tot_Required_As_Per_Final_avg"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Docket  </td>";
            str += "<td align='right'> " + Row["Extra_Cut_Per"].ToString() + "%  </td>";
            str += "<td align='right' style='" + RBorder + "' > " + Row["Cut_Ord_Qty"].ToString() + " </td> </tr> ";
            //      str += "<td align='right'> Cost </td> ";
            //   str += "<td align='right'> " + Row["TActual"].ToString() + " </td> ";
            //   str += "<td align='right' style='" + RBorder + "'> " + Row["ShiCostLac"].ToString() + "  </td> </tr>";

            str += "<tr> <td style='" + LBorder + "' > " + Row["ProdPremises"].ToString() + " </td>";
            str += "<td align='left'  >  " + Row["FirstDate"].ToString() + "</td>";
            str += "<td style='" + LBorder + "' > PP (" + Row["Cutt_Avg_PP"].ToString() + " + " + Row["PP_Wastage"].ToString() + "% + " + Row["PP_CPL_Per"].ToString() + "%) </td>";
            str += "<td  > " + Row["PP_Avg_Total"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Sample  </td>";
            str += "<td  > " + Row["iss_Sample_Qty"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Cut  </td>";
            str += "<td align='right'>    </td> ";
            //str += "<td align='right'>  " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Cut_Rec_Qty"].ToString())) ? "" : "+") + (Row["Extra_Cut_Per"].ToString() + "%") + "  </td> ";
            str += "<td  align='right' style='" + RBorder + "' > " + Row["Cut_Rec_Qty"].ToString() + "   </td> </tr>";
            //  str += "<td align='right'> " + (Convert.ToSingle(Row["Dis"].ToString()) == 0 ? "" : "Discount") + " </td> ";
            //  str += "<td align='right'>  </td> ";
            //  str += "<td align='right' style='" + RBorder + "'> " + (Convert.ToSingle(Row["Dis"].ToString()) == 0 ? "" : Row["Dis"].ToString() + " ") + "  </td> </tr>";

            str += "<tr> <td Style='" + LBorder + "'> " + Row["Key_Number"].ToString() + " </td> ";
            str += "<td >   " + Row["LastDate"].ToString() + "</td>";
            str += "<td Style='" + LBorder + "'> Final (" + Row["Final_Avg"].ToString() + " + " + Row["Cut_Wastage"].ToString() + "% + " + Row["CPL_Wastage"].ToString() + "%) </td> ";
            str += "<td >  " + Row["Final_Avg_Total"].ToString() + "  </td> ";
            str += "<td Style='" + LBorder + "'> Diff. </td> ";
            str += "<td > " + (Convert.ToInt32(Row["Grn_Qty"].ToString()) - Convert.ToInt32(Row["tot_Required_with_sample_Qty"].ToString())) + " </td> "; //Row["Required_Extra_GRN"].ToString() + " </td> ";// 
            str += "<td Style='" + LBorder + "'>Ship </td> ";
            str += "<td  >  " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Ship_Qty"].ToString())) ? "-" : "+") + Row["Ship_bal_Per"].ToString() + "% </td>";
            str += "<td Style='" + RBorder + "'> " + Row["Ship_Qty"].ToString() + "   </td>  </tr> ";


            str += "<tr> <td Style='" + LBorder + "'>  </td> ";
            str += "<td >  </td> ";//" + Row["FOB"].ToString() + "
            str += "<td Style='" + LBorder + "'> </td> ";
            str += "<td >    </td> ";
            str += "<td Style='" + LBorder + "'>In Stock</td> ";
            str += "<td >  " + Row["Left_Over"].ToString() + " </td> ";
            str += "<td Style='" + LBorder + "'> </td> ";
            str += "<td > </td>";
            str += "<td Style='" + RBorder + "'> </td>  </tr> ";


            str += "<tr> <td Style='" + BBorder + LBorder + "'>  </td> ";
            str += "<td Style='" + BBorder + "'>  </td> ";//" + Row["FOB"].ToString() + "
            str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            str += "<td Style='" + BBorder + "'>    </td> ";
            str += "<td Style='" + LBorder + BBorder + "'></td> ";
            str += "<td Style='" + BBorder + "'>   </td> ";
            str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            str += "<td  Style='" + BBorder + "'> </td>";
            str += "<td Style='" + RBorder + BBorder + "'> </td>  </tr> ";


            // str += "<td align='right' Style='" + BBorder + "' > Net </td> ";
            // str += "<td align='right' Style='" + BBorder + "' > " + Row["net"].ToString() + " </td> ";
            // str += "<td align='right' style='" + RBorder + BBorder + "' > " + Row["NetPer"].ToString() + "  </td> </tr>";


        }
        str += " </table> ";
        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();


        // ConvertHtmlToPdf("<html><head> </head><body> " + @str + " </body> </html> ", KeyNumber);

    }
    private void ConvertHtmlToPdf(string strPdf, string KeyNumber)
    {
        // StringBuilder sbHtmlText = new StringBuilder();
        //sbHtmlText.Append("<html><head>Employee Info</head>");
        //sbHtmlText.Append("<body>Hi This is Employee Info</body></html>");

        //Document document = new Document();
        //PdfWriter.GetInstance(document, new FileStream(Request.PhysicalApplicationPath + "\\MySamplePDF" + KeyNumber + ".pdf", FileMode.Create));


        //document.Open();
        //iTextSharp.text.html.simpleparser.HTMLWorker hw = new iTextSharp.text.html.simpleparser.HTMLWorker(document);
        //hw.Parse(new StringReader(strPdf.ToString()));
        //document.Close();



        var doc1 = new iTextSharp.text.Document();

        //string path = Server.MapPath("~/Invoices/Pdf");
        string path = Request.PhysicalApplicationPath;
        //string pdffilename = "Invoice " + dt.Rows[0]["Invoice No"] + "(" + DateTime.Now.ToString("dd-MM-yyyy") + ")" + ".pdf";
        string pdffilename = "Invoice2.pdf";
        PdfWriter.GetInstance(doc1, new FileStream(path + "/" + pdffilename, FileMode.Create));
        doc1.Open();

        iTextSharp.text.html.simpleparser.HTMLWorker hw = new iTextSharp.text.html.simpleparser.HTMLWorker(doc1);

        //strPdf = " <html><head></head>  <body><table style='font-size: 16px;'  width='1000px'> <tr>  <td style='font-size: 20px; border-left: solid 1px  #808080; border-right: solid 1px  #808080;  					border-top: solid 1px  #808080;  border-bottom: solid 1px  #808080; ' colspan='11'><strong><Center> FABRIC STATUS SUMMARY AFTER CUT  </Center> </strong>  </td> </tr> <tr>  <td valign='Center' rowspan='10' style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '><center> 1 </center>  </td>  <td rowspan='5' style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '>FELT<br /><span style='color: #6600FF'></span><span style='color: Blue'>IVORY</span><br /><span style='color: Red'>360 GSM</span> DYED </td>  <td style='border-left: solid 1px  #808080; '>POTTERY BARN KIDS </td>  <td align='left'>8176208 </td>  <td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>Sample  </td>  <td>0.55 </td>  <td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>Received  </td>  <td>617 </td>  <td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>BO  </td>  <td></td>  <td align='right' style='border-right: solid 1px  #808080; '>956 </td>  <tr><td style='border-left: solid 1px  #808080; '>RAVINDER198 </td><td align='left'>PILLOW </td><td style='border-left: solid 1px  #808080; '>FIT (0 + 0% + 0%)  </td><td>0 </td><td style='border-left: solid 1px  #808080; '>Required  </td><td>536 </td><td style='border-left: solid 1px  #808080; '>Docket  </td><td align='right'>5%  </td><td align='right' style='border-right: solid 1px  #808080; '>1012 </td>  </tr> <tr><td style='border-left: solid 1px  #808080; '>H.F. DIV-198 </td><td align='left'>03 Nov 2014</td><td style='border-left: solid 1px  #808080; '>PP (0.55 + 0% + 0%) </td><td>0.55 </td><td style='border-left: solid 1px  #808080; '>Sample  </td><td>0 </td><td style='border-left: solid 1px  #808080; '>Cut  </td><td align='right'>+5%  </td><td align='right' style='border-right: solid 1px  #808080; '>1012</td>  </tr>  <tr><td style='border-left: solid 1px  #808080; '>14-7212 </td><td>04 Jun 2015</td><td style='border-left: solid 1px  #808080; '>Final (0.53 + 0% + 0%) </td><td>0.53  </td><td style='border-left: solid 1px  #808080; '>Diff. </td><td>81 </td> ";
        //strPdf += " <td style='border-left: solid 1px  #808080; '>Ship </td><td>+0% </td><td style='border-right: solid 1px  #808080; '>956</td>  </tr>  <tr><td style='border-bottom: solid 1px  #808080;  border-left: solid 1px  #808080; '></td><td style='border-bottom: solid 1px  #808080; '></td><td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td><td style='border-bottom: solid 1px  #808080; '></td><td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '>In Stock</td><td style='border-bottom: solid 1px  #808080; '>84 </td>  <td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td><td style='border-bottom: solid 1px  #808080; '></td><td style='border-right: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td>  </tr>  <tr><td rowspan='5' style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '>FELT <br /> ";
        //strPdf += "  <span style='color: #6600FF'></span><span style='color: Blue'>IVORY</span> <br /> <span style='color: Red'>360 GSM</span> DYED </td><td style='border-left: solid 1px  #808080; '>POTTERY BARN KIDS </td><td align='left'>8176208 </td><td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>Sample  </td><td>0.55 </td><td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>Received  </td><td>617 </td><td style='border-left: solid 1px  #808080;  border-top: solid 1px  #808080; '>BO  </td><td></td><td align='right' style='border-right: solid 1px  #808080; '>956 </td><tr> <td style='border-left: solid 1px  #808080; '>RAVINDER198 </td> <td align='left'>PILLOW </td> <td style='border-left: solid 1px  #808080; '>FIT (0 + 0% + 0%)  </td> <td>0 </td> <td style='border-left: solid 1px  #808080; '>Required  </td> <td>536 </td> <td style='border-left: solid 1px  #808080; '>Docket  </td> <td align='right'>5%  </td> <td align='right' style='border-right: solid 1px  #808080; '>1012 </td></tr><tr> <td style='border-left: solid 1px  #808080; '>H.F. DIV-198 </td> <td align='left'>03 Nov 2014</td> <td style='border-left: solid 1px  #808080; '>PP (0.55 + 0% + 0%) </td> <td>0.55 </td> <td style='border-left: solid 1px  #808080; '>Sample  </td> <td>0 </td> <td style='border-left: solid 1px  #808080; '>Cut  </td> <td align='right'>+5%  </td> <td align='right' style='border-right: solid 1px  #808080; '>1012</td></tr><tr> <td style='border-left: solid 1px  #808080; '>14-7212 </td> <td>04 Jun 2015</td> ";
        //strPdf += " <td style='border-left: solid 1px  #808080; '>Final (0.53 + 0% + 0%) </td> <td>0.53  </td> <td style='border-left: solid 1px  #808080; '>Diff. </td> <td>81 </td> <td style='border-left: solid 1px  #808080; '>Ship </td> <td>+0% </td> <td style='border-right: solid 1px  #808080; '>956</td></tr><tr> <td style='border-bottom: solid 1px  #808080;  border-left: solid 1px  #808080; '></td> <td style='border-bottom: solid 1px  #808080; '></td> <td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td> <td style='border-bottom: solid 1px  #808080; '></td> <td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '>In Stock</td> <td style='border-bottom: solid 1px  #808080; '>84 </td> <td style='border-left: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td> <td style='border-bottom: solid 1px  #808080; '></td> <td style='border-right: solid 1px  #808080;  border-bottom: solid 1px  #808080; '></td></tr></table>  </body>  </html> ";

        //StyleSheet styles = new iTextSharp.text.html.simpleparser.StyleSheet();
        //styles.LoadTagStyle(".sr", "font-size", "16px");
        //styles.LoadTagStyle(".sr", "width", "1000px");

        // var parsedHtmlElements = HTMLWorker.ParseToList(new StringReader(mainContents), styles);

        hw.Parse(new StringReader("<html><head></head>  <body>  " + strPdf + " </body> </html>"));

        doc1.Close();

    }

    void ExportStyle(string KeyNumber, string Fillter)
    {
        string StrKey = Session["OWKeys"].ToString();
        StrKey += ",'" + KeyNumber + "'";
        StrKey += Session["RigthKeys"].ToString() + ",'" + Fillter + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[2];

        GridView1.DataSource = dt;
        GridView1.DataBind();

        if (GridView1.Rows.Count > 0)
        {
            Page.Form.Controls.Add(GridView1);

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView1.Visible = true;
            GridView1.AllowPaging = false;
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            GridView1.Visible = false;

        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }

    }

    void CreateExcel(string KeyNumber, string DataType)
    {

        //  HttpContext.Current.Response.Clear();
        //  HttpContext.Current.Response.ClearContent();
        // HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=OCRReport.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font


        string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
        StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
        StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0];


        SqlParameter[] paramsToStore = new SqlParameter[8];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = dt.Rows[0][0];
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = "";
        paramsToStore[2] = new SqlParameter("@Fabric_ID", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = "";
        paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = "";
        paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = "";
        paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = "";
        paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 20;
        paramsToStore[6].Value = "";
        paramsToStore[7] = new SqlParameter("@MainFabric", SqlDbType.NVarChar);
        paramsToStore[7].Size = 20;
        paramsToStore[7].Value = "Y";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Cutting_Details_PP]", paramsToStore).Tables[0];
        string key_number = "";
        string LBorder = " border-left:solid 1px  #808080; cellspacing=0; ";
        string RBorder = " border-right:solid 1px  #808080; cellspacing=0; ";
        string TBorder = " border-Top:solid 1px  #808080; cellspacing=0; ";
        string BBorder = " border-bottom:solid 1px  #808080 ;  cellspacing=0;";

        string str = "<table style='font-size:16px;' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px; " + LBorder + RBorder + TBorder + BBorder + "'  colspan=11 ><Storng>   <Center> FABRIC STATUS SUMMARY AFTER SHIPPED  </Center> </Storng>  </td><td style='" + LBorder + RBorder + TBorder + BBorder + "'>Physical Fabric/Remark</td> " + (DataType == "3" ? "" : " <td style='" + LBorder + RBorder + TBorder + BBorder + "' Colspan=3></td> ") + " </tr>";
        // Border=1;
        int ccount = 0;


        foreach (DataRow Row in dt.Rows)
        {
            string dis = Math.Round(float.Parse(Row["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span>");
            str += " <tr>  ";

            if (key_number != Row["Key_Number"].ToString())
            {
                DataView Dv = dt.DefaultView;
                Dv.RowFilter = " Key_Number = '" + Row["Key_Number"].ToString() + "' ";
                str += "   <td valign='Center' RowSpan=" + ((6 * Dv.Count)) + " Style='" + LBorder + BBorder + "' ><center> " + ++ccount + " </center> </td>";
                key_number = Row["Key_Number"].ToString();
            }

            str += "<td RowSpan=6 style='" + LBorder + BBorder + "' > " + Row["Item"].ToString() + " " + Row["Fab_Acc_Process"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  " + Row["Buyer_Name"].ToString() + " </td>";
            str += "<td align='left' > " + Row["StyleNO"].ToString() + " </td>";
            str += "<td style='" + LBorder + "'> Sample(" + Row["Cutting_Avg"].ToString() + " + " + Row["Lyr_per"].ToString() + " %  + " + Row["CPL_per"].ToString() + "%)  </td>";
            str += "<td  > " + Row["Sample_Avg_Total"].ToString() + " </td>";
            str += "<td style='" + LBorder + TBorder + "' > Received  </td>";
            str += "<td  > " + Row["Grn_Qty"].ToString() + " </td>";
            str += "<td style='" + LBorder + TBorder + "'  >  BO  </td>";
            str += "<td>  </td>";
            str += "<td align='right'> " + Row["OrderQty"].ToString() + " </td> ";
            str += "<td rowspan=6 style='" + LBorder + BBorder + RBorder + TBorder + "' > " + Row["SpeclRemarks"].ToString() + " </td> ";

            if (DataType != "3")
            {
                str += "<td align='right' >FOB </td> ";
                str += "<td align='right'> " + Row["TCost"].ToString() + " </td> ";
                str += "<td align='right' style='" + RBorder + "'  > " + Row["CostLac"].ToString() + "  </td> </tr>";
            }
            str += " </tr> ";



            str += "<tr>  <td style='" + LBorder + "' > " + Row["SampleMerchant"].ToString() + " </td>";
            str += "<td align='left'  > " + Row["DESCRIPTION"].ToString() + " </td>";

            str += "<td style='" + LBorder + "' > FIT (" + Row["FIT_Avg"].ToString() + " + " + Row["Fit_Wastage"].ToString() + "% + " + Row["Fit_CPL_Per"].ToString() + "%)  </td>";

            str += "<td  > " + Row["FIT_Avg_Total"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Issued against docket  </td>";
            str += "<td > " + Row["CutissueQty"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Docket </td>";
            str += "<td align='right'>  </td>";
            str += "<td align='right'> " + Row["Extra_Cut"].ToString() + " </td> ";
            if (DataType != "3")
            {
                str += "<td align='right'> Cost </td> ";
                str += "<td align='right'> " + Row["TActual"].ToString() + " </td> ";
                str += "<td align='right' style='" + RBorder + "'> " + Row["ShiCostLac"].ToString() + "  </td> ";
            }
            str += " </tr> ";



            str += "<tr> <td style='" + LBorder + "' > " + Row["ProdPremises"].ToString() + " </td>";
            str += "<td align='left'  > " + Row["Final_Ship_Date"].ToString() + " </td>";//FinalShippDate
            str += "<td style='" + LBorder + "' > PP (" + Row["Cutt_Avg_PP"].ToString() + " + " + Row["PP_Wastage"].ToString() + "% + " + Row["PP_CPL_Per"].ToString() + "%) </td>";
            str += "<td  > " + Row["PP_Avg_Total"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' > Sample </td>";
            str += "<td  > " + Row["iss_Sample_Qty"].ToString() + " </td>";
            str += "<td style='" + LBorder + "' >  Cut  </td>";
            str += "<td align='right'> " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Cut_Rec_Qty"].ToString())) ? "" : "+") + (Row["Extra_Cut_Per"].ToString() + "%") + "  </td> ";
            str += "<td  align='right' > " + Row["Cut_Rec_Qty"].ToString() + "   </td>";
            if (DataType != "3")
            {
                str += "<td align='right'> " + (Convert.ToSingle(Row["Dis"].ToString()) == 0 ? "" : "Discount") + " </td> ";
                str += "<td align='right'>  </td> ";
                str += "<td align='right' style='" + RBorder + "'> " + (Convert.ToSingle(Row["Dis"].ToString()) == 0 ? "" : Row["Dis"].ToString() + " ") + "  </td> ";
            }
            str += " </tr> ";



            

            str += "<tr> <td Style='" + LBorder + "'> " + Row["Key_Number"].ToString() + (Row["OCR_Mail_Flag"].ToString() == "Y" ? "*" : "") + " </td> ";
            if (DataType != "3")
                str += "<td > " + Row["FOB"].ToString() + " </td> ";
            else
                str += "<td >  </td> ";

            str += "<td Style='" + LBorder + "'> Final (" + Row["Final_Avg"].ToString() + " + " + Row["Cut_Wastage"].ToString() + "% + " + Row["CPL_Wastage"].ToString() + "%) </td> ";
            str += "<td >  " + Row["Final_Avg_Total"].ToString() + "  </td> ";
            str += "<td Style='" + LBorder + "'>  RP + Cut Waste </td> ";
            str += "<td > " + (Convert.ToInt32(Row["RP_Bal_Qty"].ToString()) + Convert.ToInt32(Row["Cut_W_Qty"].ToString())) + " </td> ";
            str += "<td Style='" + LBorder + "'> Ship </td> ";
            str += "<td   align='right'>  " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Ship_Qty"].ToString())) ? "-" : "+") + Row["Ship_bal_Per"].ToString() + "%  </td>";
            str += "<td align='right' > " + Row["Ship_Qty"].ToString() + " </td>   ";
            if (DataType != "3")
            {
                str += "<td align='right' > Net </td> ";
                str += "<td align='right'  > " + Row["net"].ToString() + " </td> ";
                str += "<td align='right' style='" + RBorder + "' > " + Row["NetPer"].ToString() + "  </td> ";
            }
            str += " </tr> ";



            str += "<tr> <td Style='" + LBorder + "'>  </td> ";
            str += "<td >  </td> ";
            str += "<td Style='" + LBorder + "'> </td> ";
            str += "<td >   </td> ";
            str += "<td Style='" + LBorder + "'> In Stock </td> ";
            str += "<td > " + Row["Left_Over"].ToString() + " </td> "; //(Convert.ToInt32(Row["Grn_Qty"].ToString()) - Convert.ToInt32(Row["tot_Required_with_sample_Qty"].ToString())) + " </td> ";
            str += "<td Style='" + LBorder + "'> </td> ";
            str += "<td  > </td>";
            str += "<td > </td>   ";
            if (DataType != "3")
            {
                str += "<td align='right'' >  </td> ";
                str += "<td align='right'  > </td> ";
                str += "<td align='right' style='" + RBorder + "' >  </td> ";
            }
            str += " </tr> ";


            str += "<tr> <td Style='" + LBorder + BBorder + "'>  </td> ";
            str += "<td Style='" + BBorder + "'>  </td> ";
            str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            str += "<td Style='" + BBorder + "'>   </td> ";
            str += "<td Style='" + LBorder + BBorder + "'> Extra issue to cutting </td> ";
            if ((Convert.ToInt32(Row["CutissueQty"].ToString()) - Convert.ToInt32(Row["tot_Required_As_Per_Final_avg"].ToString())) < 0)
                str += "<td Style='" + BBorder + "'>  0</td> ";
            else
                str += "<td Style='" + BBorder + "'> " + (Convert.ToInt32(Row["CutissueQty"].ToString()) - Convert.ToInt32(Row["tot_Required_As_Per_Final_avg"].ToString())).ToString() + "</td> ";
            str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            str += "<td  Style='" + BBorder + "'> </td>";
            str += "<td Style='" + BBorder + "'> </td>   ";
            if (DataType != "3")
            {
                str += "<td align='right' Style='" + BBorder + "' >  </td> ";
                str += "<td align='right' Style='" + BBorder + "' > </td> ";
                str += "<td align='right' style='" + RBorder + BBorder + "' >  </td> ";
            }
            str += " </tr> ";

            //str += "<tr> <td Style='" + LBorder + BBorder + "'> Remark : </td> ";
            //str += "<td Style='" + BBorder + "' Colspan=9>  " + Row["SpeclRemarks"].ToString() + "</td> ";
            ////str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            ////str += "<td Style='" + BBorder + "'>   </td> ";
            ////str += "<td Style='" + LBorder + BBorder + "'> In Stock </td> ";
            ////str += "<td Style='" + BBorder + "'> " + Row["Left_Over"].ToString() + "</td> ";
            ////str += "<td Style='" + LBorder + BBorder + "'> </td> ";
            ////str += "<td  Style='" + BBorder + "'> </td>";
            ////str += "<td Style='" + BBorder + "'> </td>   ";
            //if (DataType != "3")
            //{
            //    str += "<td align='right' Style='" + BBorder + "' >  </td> ";
            //    str += "<td align='right' Style='" + BBorder + "' > </td> ";
            //    str += "<td align='right' style='" + RBorder + BBorder + "' >  </td> ";
            //}
            //str += " </tr> ";


        }

        str += "<tr> <td >  </td> ";
        str += "<td align='Center' > </td> ";
        str += "<td>    </td> ";
        str += "<td>    </td> ";
        str += "<td>    </td> ";
        str += "<td>    </td> ";
        str += "<td>    </td> ";
        str += "<td>    </td>";
        str += "<td>    </td>   ";
        if (DataType != "3")
        {
            str += "<td>    </td> ";
            str += "<td>    </td> ";
            str += "<td>    </td> ";
        }
        str += " </tr> ";


        str += "<tr><td>    </td> ";
        str += "<td align='Center'> </td> ";
        str += "<td></td> ";
        str += "<td>  </td> ";
        str += "<td>  </td> ";
        str += "<td>  </td> ";
        str += "<td>  </td> ";
        str += "<td> </td>";
        str += "<td>  </td>   ";
        if (DataType != "3")
        {
            str += "<td>  </td> ";
            str += "<td> </td> ";
            str += "<td>  </td> ";
        }
        str += " </tr> ";


        str += "<tr> <td> MM </td>  <td >PD Merchant  </td> ";
        str += "<td align='Center' >Production Merchant  </td> ";
        str += "<td>Fabric Head</td> ";
        // str += "<td>  </td> ";
        str += "<td> Cutting Head </td> ";
        str += "<td>  </td> ";
        str += "<td>Production GM  </td> ";
        str += "<td> </td>";
        str += "<td align='right'> Factory GM </td>   ";
        if (DataType != "3")
        {
            str += "<td>  </td> ";
            str += "<td> </td> ";
            str += "<td>  </td> ";
        }
        str += " </tr> ";

        str += " </table> ";
        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }



    void CreateExcelForShippedData(string KeyNumber)
    {


        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=OrderSummary.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font



        string Str = "SP_OLExportToExcel '" + KeyNumber + "'";
        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        DataSet ds = new DataSet();
        SqlCommand command = new SqlCommand(Str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        da.Fill(ds);

        DataTable dt = ds.Tables[0];// SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];



        string key_number = "";
        string LBorder = " border-left:solid 1px  #808080; cellspacing=0; ";
        string RBorder = " border-right:solid 1px  #808080; cellspacing=0; ";
        string TBorder = " border-Top:solid 1px  #808080; cellspacing=0; ";
        string BBorder = " border-bottom:solid 1px  #808080 ;  cellspacing=0;";
        string AllBorder = " border:solid 1px  #808080 ;  cellspacing=0;;font-size:11px";

        string Header = " border:solid 1px  #808080 ;  cellspacing=0;font-family:calibary;font-weight:bold;font-size:12px";
        string str = "<table style='font-size:16px;' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px; " + Header + "'  colspan=" + dt.Columns.Count + " ><Storng>   <Center> Style Detail  </Center> </Storng>  </td><td ></td> </tr>";
        // Border=1;
        int ccount = 0;

        str += " <tr>  ";
        foreach (DataColumn Col in dt.Columns)
        {
            str += "<td style='" + Header + "' >  " + Col.ColumnName + " </td>";
        }
        str += " </tr>";
        //str += " <tr>  ";
        //str += "<td colspan=" + dt.Columns.Count + " >   </td>";
        //str += " </tr>";
     
        foreach (DataRow Row in dt.Rows)
        {
            str += " <tr>  ";
            foreach (DataColumn Col in dt.Columns)
            {
                str += "<td style='" + AllBorder + "' >  " + Row[Col.ColumnName].ToString() + " </td>";
            }
            str += " </tr>";
        }
      

        //foreach (DataRow Row in dt.Rows)
        //{

        //    str += " <tr>  ";

        //    str += "<td style='" + AllBorder + "' >  " + Row["Premises"].ToString() + " </td>";
        //    str += "<td style='" + AllBorder + "' >  " + Row["Buyer"].ToString() + " </td>";
        //    str += "<td style='" + AllBorder + "' >  " + Row["Buyer"].ToString() + " </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["StyleNO"].ToString() + " </td>";
        //    str += "<td style='" + AllBorder + "' >  " + Row["Description"].ToString() + "   </td>";
        //    str += "<td style='" + AllBorder + "' >  " + Row["Key Number"].ToString() + "   </td>";
        //    str += "<td style='" + AllBorder + "'> " + Row["Merchant"].ToString() + " </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["Order Date"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["Final Ship Date"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["OrderQty"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["CuttingQty"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["ShippedQty"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["Order To Ship %"].ToString() + "  </td>";
        //    str += "<td style='" + AllBorder + "' > " + Row["Cut To Ship %"].ToString() + "  </td>";

        //    str += " </tr>";


        //}
        str += " </table> ";
        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }
    public void BindReport(string KeyNumber, string Comp_Code, string fabric_ID, string Print_ID, string Colour_ID, string Quality_ID, string Process_ID, string DataType)
    {
        CreateExcel(KeyNumber, DataType);
    }
    #endregion
    #region Set Total In Footer
    public void SetFooter(decimal ReqSamAvg, decimal Reqraised, decimal PoRaised, decimal FabRec, decimal cutQty, decimal FabReqCutAvg, decimal BOQty, decimal TotalFabric)
    {
        try
        {
            TableRow Tr = new TableRow();

            TableCell TCRow_No = new TableCell();
            TCRow_No.Text = "";
            TCRow_No.CssClass = "CellStyleFooterLeft";
            Tr.Cells.Add(TCRow_No);


            TableCell TCMerchant = new TableCell();
            TCMerchant.Text = "";
            TCMerchant.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCMerchant);

            TableCell TCBuyer = new TableCell();
            TCBuyer.Text = "";
            TCBuyer.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBuyer);

            TableCell TCStyleNo = new TableCell();
            TCStyleNo.Text = "";
            TCStyleNo.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCStyleNo);

            //TableCell TCKeyNumber = new TableCell();
            //TCKeyNumber.Text = "";
            //TCKeyNumber.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCKeyNumber);

            TableCell TCFabricDetails = new TableCell();
            TCFabricDetails.Text = "";
            TCFabricDetails.CssClass = "CellStyleFooter";
            TCFabricDetails.Width = 100;
            Tr.Cells.Add(TCFabricDetails);

            TableCell TCSampleAvg = new TableCell();
            TCSampleAvg.Text = "Total";
            TCSampleAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCSampleAvg);

            TableCell TCRequiredAsPerSampleAvg = new TableCell();
            TCRequiredAsPerSampleAvg.Text = Math.Round(ReqSamAvg) + "<br> <br> " + Math.Round(Reqraised);
            TCRequiredAsPerSampleAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCRequiredAsPerSampleAvg);

            TableCell TCPORaised = new TableCell();
            TCPORaised.Text = Math.Round(PoRaised) + " <br> <br> " + Math.Round(FabRec);
            TCPORaised.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCPORaised);

            TableCell TCBoQty = new TableCell();
            TCBoQty.Text = Math.Round(BOQty) + "<br> <br> ";
            TCBoQty.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBoQty);

            //TableCell TCProductionAvg = new TableCell();
            //TCProductionAvg.Text = "";
            //TCProductionAvg.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCProductionAvg);

            TableCell TCAvgMeanAvgAfterCutting = new TableCell();
            TCAvgMeanAvgAfterCutting.Text = " <br> <br>" + Math.Round(TotalFabric);
            TCAvgMeanAvgAfterCutting.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();
            TCFabricRequiredAsPerCutAvg.Text = "";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

            TableCell TCShippedQty = new TableCell();
            TCShippedQty.Text = "";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            TCShippedQty.CssClass = "CellStyleFooterRight";
            Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

        }
        catch { }

    }
    #endregion

    #region Rendering Method for Export
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    #endregion
}