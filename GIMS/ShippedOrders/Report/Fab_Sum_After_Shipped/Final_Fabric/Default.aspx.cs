using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_Final_Fabric_Default : System.Web.UI.Page
{
    public static string Fabric = string.Empty;
    public static string Print = string.Empty;
    public static string Color = string.Empty;
    public static string Quality_ID = string.Empty;
    public static string Process_ID = string.Empty;
    public static string CompCode = string.Empty;
    public static string Key_Number = string.Empty;
    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        if (Request.QueryString["Vtpath"] == null)
        {
            Session["HidePath"] = Request.Url.AbsoluteUri.ToString();
            Response.Redirect("http://" + ppt + "/Web.aspx");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        VirtualPath();
        if (!IsPostBack)
        {
            Key_Number = Request.QueryString["Key_Number"];

            Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();
            CompCode = "";

            BindDatalist();
        }
    }

    public void BindDatalist()
    {

        SqlParameter[] paramsToStore = new SqlParameter[7];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = Key_Number;
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = CompCode;
        paramsToStore[2] = new SqlParameter("@fabric_ID", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = Fabric;
        paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = Print;
        paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = Color;
        paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = Quality_ID;
        paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 20;
        paramsToStore[6].Value = Process_ID;

        // string ProStr = "Sp_Cutting_Details_Shipped '" + KeyNumber + "','' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Details_Shipped", paramsToStore).Tables[0];

        DataView vw = dt.DefaultView;
        //   FilterDt = vw.ToTable(true, "Colour", "Print");

        DTList.DataSource = vw.ToTable(true, "Key_Number"); ;
        DTList.DataBind();
    }
    protected void DTList_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item is DataListItem)
        {

            Label LblNarration = (Label)e.Item.FindControl("LblNarration");
            Literal Literal1 = (Literal)e.Item.FindControl("Literal1");
            HiddenField HKeyNumber = (HiddenField)e.Item.FindControl("HKeyNumber");
            string str = string.Empty;



            DataTable FilterDt = new DataTable();

            SqlParameter[] paramsToStore = new SqlParameter[7];
            paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 1000;
            paramsToStore[0].Value = Key_Number;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = CompCode;
            paramsToStore[2] = new SqlParameter("@fabric_ID", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            paramsToStore[2].Value = Fabric;
            paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
            paramsToStore[3].Size = 20;
            paramsToStore[3].Value = Print;
            paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = Color;
            paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
            paramsToStore[5].Size = 20;
            paramsToStore[5].Value = Quality_ID;
            paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 20;
            paramsToStore[6].Value = Process_ID;

            //string ProStr = "Sp_Cutting_Details_Shipped '" + HKeyNumber.Value + "','' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Details_Shipped", paramsToStore).Tables[0];


          //  DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr).Tables[0];


            DataView vw = dt.DefaultView;
            FilterDt = vw.ToTable(true, "Colour", "Print");

            int colspan = FilterDt.Rows.Count;
            string Narrat = string.Empty;
            for (int i = 0; i < colspan; i++)
            {
                string dis = Math.Round(float.Parse(dt.Rows[i]["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + dt.Rows[i]["Required_Extra"].ToString() + " (" + dt.Rows[i]["Required_Extra_per"].ToString() + "%) <br/> Based On GRN </span> ") : (" <span style='color:Red'>  Short by  " + dt.Rows[i]["Required_Extra"].ToString() + "  </span>");

                Narrat += "<Table><tr><td> * " + dt.Rows[i]["Alias"].ToString() + " # " + dt.Rows[i]["StyleNo"].ToString() + " " + dt.Rows[0]["ItemName"] + dt.Rows[i]["Prn_Name"] + " " + dt.Rows[i]["CLr_Name"] + " required " + dt.Rows[i]["Require_As_Per_Sample_Avg"] + " mtr as per sample avg where as " + dt.Rows[i]["Po_Qty"] + " ordered and " + dt.Rows[i]["Total_GRn_Qty"] + " received, " + dis + " mtr." + "</td></tr>";

            }
            LblNarration.Text = Narrat + "</Table>";

            str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";

            str += " <tr> ";
            //str += " <td style='font-size:x-large;font-weight: bold;font-family:Calibri;border-Bottom:solid;' colspan='" + ((colspan * 2) + 1) + "'>";
            //str += " <span style='text-align:left; width:100px'>Buyer : " + dt.Rows[0]["Buyer_Name"] + "</span> <span style='text-align:center;width:100px;'> <center>  FABRIC SUMMARY AFTER SHIPPING </center> </span> </td> ";

            str += " <td style='font-size:large;font-weight: bold;font-family:Calibri;border-Bottom:solid;' colspan='" + ((colspan * 2) + 1) + "'>";
            //str += " <Div style='float:left'> Buyer : " + dt.Rows[0]["Buyer_Name"] + "</Div> <Div style='float:center;width:200px;'  > <center>  FABRIC SUMMARY AFTER SHIPPING </center> </Div><Div style='float:right'><right> Style No : " + dt.Rows[0]["StyleNO"] + " </right> </Div> </td> ";
            str += " <table width=100% ><tr><td>Buyer : " + dt.Rows[0]["Buyer_Name"] + "</td><td style='text-align:center;'>    FABRIC SUMMARY AFTER SHIPPING  </td><td style='text-align:right;'> Style No : " + dt.Rows[0]["StyleNO"] + " </td></tr> </table>  </td>  ";
            str += " </tr> ";

            str += " <tr> ";

            if (dt.Rows.Count <= 0)
            {
                str += " <td align='center' valign='Center' colspan=" + (colspan * 2) + 1 + ">No Record Found</td> ";
                str += " </tr> ";
            }
            else
            {

                //str += " <td align='Left' valign='Center'    style='font-size:large;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:None;' colspan='" + (1 + ((colspan >= 4 ? colspan - 1 : colspan) * 2) - 2) + "'>Buyer : " + dt.Rows[0]["Buyer_Name"] + "</td> ";
                ////str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-Left:None;border-right:None;' colspan=" + ((colspan * 2) - 2) + ">" + dt.Rows[0]["Buyer_Name"] + "</td> ";

                ////str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-Left:None;border-right:None;'>Style No</td> ";
                //str += " <td align='right' valign='top' colspan='" + (colspan >= 4 ? 4 : 2) + "' style='font-size:large;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-Left:None;'> Style No : " + dt.Rows[0]["StyleNO"] + "</td> ";
                //str += " </tr> ";

                ////str += " <tr> ";
                ////str += " <td align='Left' valign='Center' style='Height:15px' colspan=" + (colspan * 2) + 1 + "></td> ";
                ////str += " </tr> ";

                //str += " <tr> ";
                str += " <td align='Left' valign='Center' style='Width:250px;border-Right:solid;font-size:14px;font-family:Calibri'>" + dt.Rows[0]["ItemName"] + "</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='center' valign='Center' colspan=2  style='border-Right:solid;font-size:14px;font-family:Calibri'>" + dt.Rows[i]["Prn_Name"] + " " + dt.Rows[i]["CLr_Name"] + " <br/>Cutable width : " + dt.Rows[0]["FA_Width"].ToString() + "'' </td> ";
                }
                str += " </tr> ";



                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Left' style='border-Right:solid;font-size:large;font-family:Calibri'>BO Qty</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["OrderQty"] + "</td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Sample Avg</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Cutting_Avg"] + "</td> ";
                }
                str += " </tr> ";


                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Required As Per Sample Avg.</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Require_As_Per_Sample_Avg"] + "</td> ";
                }
                str += " </tr> ";


                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Extra Requisition Raised</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'>" + dt.Rows[i]["Extra_Raised_per"] + " %</td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Extra_Raised"] + "</td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Requisition Raised</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Requisition_Qty"] + "</td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>PO Raised</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Po_Qty"] + "</td> ";

                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";

                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Extra received</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'  style='font-size:large;font-family:Calibri' >" + dt.Rows[i]["Extra_Received_Per"] + "%</td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri' >" + dt.Rows[i]["Extra_Received"] + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Total Fabric Received</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Total_GRn_Qty"] + "</td> ";
                }
                str += " </tr> ";
                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Return on Debit</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["debit_Qty"] + "</td> ";
                }
                str += " </tr> ";



                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";


                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;border-bottom:solid;font-size:large;font-family:Calibri'>Net Received Fabric</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' Style='border-bottom:solid;'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;border-bottom:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Grn_Qty"] + "</td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";
                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Buyer Order Qty</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["OrderQty"] + "</td> ";
                }
                str += " </tr> ";

                float PerCal = 0;


                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Extra qty / Short Cut</td> ";
                for (int i = 0; i < colspan; i++)
                {

                    PerCal = 0;
                    PerCal = float.Parse(dt.Rows[i]["Cut_rec_qty"].ToString()) - float.Parse(dt.Rows[i]["OrderQty"].ToString());
                    PerCal = PerCal / float.Parse(dt.Rows[i]["Cut_rec_qty"].ToString()) * 100;

                    string TitalHead = string.Empty;
                    TitalHead = PerCal > 0 ? (Math.Round(PerCal, 1).ToString() + "%") : ("(" + Math.Abs(Math.Round(PerCal, 1)) + " %)");

                    str += " <td align='Right' valign='Center'  style='font-size:large;font-family:Calibri'> " + TitalHead + "  </td> "; //<Span style='Padding-Left:50px'> " + dt.Rows[i]["Extra_Cut"] + "</Span></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'> " + dt.Rows[i]["Extra_Cut"] + "</td> ";

                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Cutting  Qty</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'> " + dt.Rows[i]["Cut_rec_qty"] + " </td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Cut Avg.</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'>" + dt.Rows[i]["Final_Avg"] + "</td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Required_As_Per_Final_avg"] + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Layer wastage</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'>" + dt.Rows[i]["Cut_Wastage"] + "%</td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Cut_Wastage_Qty"] + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>CPL</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'  style='font-size:large;font-family:Calibri'>" + dt.Rows[i]["CPL_Wastage"] + "%</td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["CPL_Wastage_Qty"] + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Issued to Sampling</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'>-</td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Iss_Sample_Qty"] + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='font-weight: bold;border-Right:solid;font-size:large;font-family:Calibri'>Total Fabric required</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-weight: bold;font-size:large;font-family:Calibri' >" + dt.Rows[i]["Tot_Required_With_Sample_Qty"] + "</td> ";
                }
                str += " </tr> ";



                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";


                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Extra/Short received</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    string dis = Math.Round(float.Parse(dt.Rows[i]["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + dt.Rows[i]["Required_Extra"].ToString() + " (" + dt.Rows[i]["Required_Extra_per"].ToString() + "%) <br/> Based On GRN </span> ") : (" <span style='color:Red'>  Short by  " + dt.Rows[i]["Required_Extra"].ToString() + " (" + dt.Rows[i]["Required_Extra_per"].ToString() + "%)<br/> Based on GRN </span>");

                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri' colspan='2'>" + dis + "</td> ";

                    //str += " <td align='Right' valign='Center'></td> ";
                    //str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Required_Extra"] + "</td> ";
                }
                str += " </tr> ";


                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Balance in ledger</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'></td> ";
                    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Left_Over"] + "</td> ";
                }
                str += " </tr> ";

                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Balance to Cut</td> ";
                //for (int i = 0; i < colspan; i++)
                //{

                //    float BalCut = 0;
                //    BalCut = float.Parse(dt.Rows[i]["Cut_Ord_Qty"].ToString()) - float.Parse(dt.Rows[i]["cut_rec_Qty"].ToString());


                //    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'></td> ";
                //    str += " <td align='Right' valign='Center'  style='border-Right:solid;font-size:large;font-family:Calibri'>" + BalCut + "</td> ";
                //}
                //str += " </tr> ";


                //str += " <tr> ";
                //str += " <td align='Left' valign='Center' style='border-Right:solid'></td> ";
                //for (int i = 0; i < colspan; i++)
                //{
                //    str += " <td align='Left' valign='Center'></td> ";
                //    str += " <td align='Left' valign='Center'  style='border-Right:solid;Height:15px'></td> ";

                //}
                //str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Buyer Order Qty</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'  style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["OrderQty"] + "</td> ";
                }
                str += " </tr> ";


                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Extra / Short Shipped</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center' style='font-size:large;font-family:Calibri'> " + dt.Rows[i]["Shipped_Status_Remark"].ToString() + " : " + (dt.Rows[i]["Shipped_Status_Remark"] == "Short Shipped" ? ("(" + Math.Abs(Convert.ToInt32(dt.Rows[i]["Ship_Bal_Per"])) + ")") : dt.Rows[i]["Ship_Bal_Per"]) + " %</td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'> " + (Convert.ToInt32(dt.Rows[i]["Ship_Bal_Qty"]) >= 0 ? dt.Rows[i]["Ship_Bal_Qty"] : Math.Abs(Convert.ToInt32(dt.Rows[i]["Ship_Bal_Qty"]))) + "</td> ";
                }
                str += " </tr> ";

                str += " <tr> ";
                str += " <td align='Left' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>Shipped Qty</td> ";
                for (int i = 0; i < colspan; i++)
                {
                    str += " <td align='Right' valign='Center'  style='font-size:large;font-family:Calibri'></td> ";
                    str += " <td align='Right' valign='Center' style='border-Right:solid;font-size:large;font-family:Calibri'>" + dt.Rows[i]["Ship_Qty"] + "</td> ";
                }
                str += " </tr> ";

            }
            str += "</table> ";

            Literal1.Text = str;
        }
    }

}