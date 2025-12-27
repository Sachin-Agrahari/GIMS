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

public partial class ShippedOrders_Report_Fab_Sum_After_Shipped : System.Web.UI.Page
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

            string CompCode = "";
            BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID);
        }
    }       

    #region BindReport

    void CreateExcel(string KeyNumber)
    {

        //  HttpContext.Current.Response.Clear();
        //  HttpContext.Current.Response.ClearContent();
        // HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=OCRReport(Key_Number=" + Request.QueryString["Key_number"].ToString() + ").xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font


        string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
        StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
        StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0];


        SqlParameter[] paramsToStore = new SqlParameter[2];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = dt.Rows[0][0];
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Cutting_Details_PP]", paramsToStore).Tables[0];

        string str = "<table style='font-size:16px;' Border=1; cellspacing=0; width='1000px' > <tr> <td style='font-size:20px;'  colspan=10><Storn   <Center> FABRIC STATUS SUMMARY AFTER SHIPPED  </Center>   </td> </tr>";
        foreach (DataRow Row in dt.Rows)
        {
            string dis = Math.Round(float.Parse(Row["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span>");
            str += " <tr>   <td RowSpan=3> " + Row["Item"].ToString() + " " + Row["Fab_Acc_Process"].ToString() + " </td>";            
            str += "<td> " + Row["Buyer_Name"].ToString() + " </td>";            
            str += "<td> " + Row["StyleNO"].ToString() + " </td>";
            str += "<td> Sample Avg. </td>";
            str += "<td> " + Row["Cutting_Avg"].ToString() + " </td>";
            str += "<td>  Fabric Received  </td>";
            str += "<td> " + Row["Grn_Qty"].ToString() + " </td>";
            str += "<td>  BO Qty  </td>";
            str += "<td> " + Row["OrderQty"].ToString() + " </td> ";
            str += "<td rowspan=3> " + ((Convert.ToInt32(Row["Grn_Qty"].ToString()) - Convert.ToInt32(Row["tot_Required_with_sample_Qty"].ToString())) - Convert.ToInt32(Row["Left_Over"].ToString())).ToString() + "  </td> </tr>";
            
            

            str += "<td> " + Row["SampleMerchant"].ToString() + " </td>";            
            str += "<td> " + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td> PP Avg. </td>";
            str += "<td> " + Row["Cutt_Avg_PP"].ToString() + " </td>";
            str += "<td>  Fabric Required  </td>";
            str += "<td> " + Row["tot_Required_with_sample_Qty"].ToString() + " </td>";
            str += "<td>  Cut Qty  </td>";
            str += "<td> " + Row["Cut_Rec_Qty"].ToString() + "  " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Cut_Rec_Qty"].ToString()))?"-":"+")  + (Row["Extra_Cut_Per"].ToString() + "%") + " </td> </tr>";

            str += "<td> </td>";
            str += "<td> " + Row["FinalShippDate"].ToString() + " </td>";
            str += "<td> Final Avg. </td>";
            str += "<td> " + Row["Final_Avg_Total"].ToString() + " </td>";
            str += "<td>  Fabric Balance  </td>";
            str += "<td> " + Row["Left_Over"].ToString() + " </td>";
            str += "<td>  Shipped Qty  </td>";
            str += "<td> " + Row["Ship_Qty"].ToString() + "  " + ((Convert.ToInt32(Row["OrderQty"].ToString()) > Convert.ToInt32(Row["Ship_Qty"].ToString())) ? "-" : "+") + Row["Ship_bal_Per"].ToString() + "%  </td> </tr> <tr></tr>";
        }
        str += " </table> ";

        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }
    public void BindReport(string KeyNumber, string Comp_Code, string fabric_ID, string Print_ID, string Colour_ID, string Quality_ID, string Process_ID)
    {
        CreateExcel(KeyNumber);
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
}