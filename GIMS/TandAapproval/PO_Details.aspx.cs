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

public partial class TandAapproval_PO_Details : System.Web.UI.Page
{
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string PoNo = string.Empty;
            string KeyNumber = string.Empty;
            int MatID = 0;
            int Print = 0;
            int Colorid = 0;
            int QualityId = 0;
            string Process = string.Empty;
            int Type = 1;
            string StyleNo = string.Empty;
            float OrdQty = 0;


            PoNo = Request.QueryString["PoNo"].ToString();
            KeyNumber = Request.QueryString["Key_Number"].ToString();
            MatID = int.Parse(Request.QueryString["MatID"].ToString());
            Print = int.Parse(Request.QueryString["Print"].ToString());
            Colorid = int.Parse(Request.QueryString["Colorid"].ToString());
            QualityId = int.Parse(Request.QueryString["QualityId"].ToString());
            Process = Request.QueryString["Process"].ToString();
            Type = int.Parse(Request.QueryString["Type"].ToString());
            StyleNo = Request.QueryString["StyleNo"].ToString();
            OrdQty = float.Parse(Request.QueryString["OrdQty"].ToString());

            LblOrderQty.Text = OrdQty.ToString();
            LblOrderNo.Text = PoNo;
            BindData(PoNo, KeyNumber, MatID, Print, Colorid, QualityId, Process, Type, StyleNo);

        }
    }
    public void BindData(string Po_no, string Key_Number, int Fabric, int Print, int Color, int Quality, string Process, int FilterType, string StyleNo)
    {
        DataSet dsKey = new DataSet();
        string Str = " Select po_no,Fabric,[Print],Colour,Quality,Process,ProcessWF from po_fab where Key_Number ='" + Key_Number + "' ";
        Str += " Group by  po_no,Fabric,[Print],Colour,Quality,Process,ProcessWF ";
        dsKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        LtrPO_Detail.Text = "";
        Str = "";
        foreach (DataRow Row in dsKey.Tables[0].Rows)
        {
            Po_no = Row["po_no"].ToString();
            Fabric = int.Parse(Row["Fabric"].ToString());
            Print = int.Parse(Row["Print"].ToString());
            Color = int.Parse(Row["Colour"].ToString());
            Quality = int.Parse(Row["Quality"].ToString());
            Process = Row["ProcessWf"].ToString();
            FilterType = 5;

            DataSet ds = new DataSet();
            SqlParameter[] Param = new SqlParameter[8];
            Param[0] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
            Param[0].Value = Po_no;

            Param[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            Param[1].Value = Key_Number;

            Param[2] = new SqlParameter("@Fabric", SqlDbType.Int);
            Param[2].Value = Fabric;

            Param[3] = new SqlParameter("@Print", SqlDbType.Int);
            Param[3].Value = Print;

            Param[4] = new SqlParameter("@Color", SqlDbType.Int);
            Param[4].Value = Color;

            Param[5] = new SqlParameter("@Quality", SqlDbType.Int);
            Param[5].Value = Quality;

            Param[6] = new SqlParameter("@Process", SqlDbType.VarChar);
            Param[6].Value = Process;

            Param[7] = new SqlParameter("@FilterType", SqlDbType.Int);
            Param[7].Value = FilterType;


            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OL_PO_Details", Param);

            string StrReceive = string.Empty;
            string StrBoth = string.Empty;
            if (FilterType == 5)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    StrReceive = BindIssueReceiveLiteral(ds.Tables[0], FilterType, Key_Number, StyleNo, Po_no);
                }

                if (ds.Tables[1].Rows.Count > 0)
                {
                    StrBoth = BindOrderHeaderDeatil(ds.Tables[1], FilterType, Key_Number, StyleNo);
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    Str = "<table style='width:100%'>";
                    Str += "<tr>";
                    Str += "<td>";
                    Str += " <b>Order No:</b> " + Po_no + "  ";
                    Str += "</td>";
                    Str += "<td></td>";
                    Str += "</tr>";

                    Str += "<tr>";
                    Str += "<td>" + ds.Tables[2].Rows[0]["Fabric"].ToString() + " " + ds.Tables[2].Rows[0]["Print"].ToString() + " " + ds.Tables[2].Rows[0]["Colour"].ToString() + " " + ds.Tables[2].Rows[0]["QUALITY"].ToString() + " - " + ds.Tables[2].Rows[0]["Process"].ToString() + "</td>";
                    Str += "<td style='text-align:right'><b> Style:</b> " + StyleNo + " | <b> Key Number: </b>" + Key_Number + "</td>";
                    Str += "</tr>";
                    Str += "</table>";
                }

                LtrPO_Detail.Text += "<br>" + Str + "<br>" + StrBoth + "<br>" + StrReceive;
            }
            else
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    StrReceive = BindIssueReceiveLiteral(ds.Tables[0], FilterType, Key_Number, StyleNo, Po_no);
                }
                LtrPO_Detail.Text += StrReceive;
            }
        }

    }
    public void BindDataAccessory(string Po_no, string Key_Number, int Accessory, int Type, int Size, int Color, int FilterType, string StyleNo)
    {


        DataSet ds = new DataSet();
        SqlParameter[] Param = new SqlParameter[7];
        Param[0] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
        Param[0].Value = Po_no;

        Param[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        Param[1].Value = Key_Number;

        Param[2] = new SqlParameter("@Accessory", SqlDbType.Int);
        Param[2].Value = Accessory;

        Param[3] = new SqlParameter("@Type", SqlDbType.Int);
        Param[3].Value = Type;

        Param[4] = new SqlParameter("@Size", SqlDbType.Int);
        Param[4].Value = Size;

        Param[5] = new SqlParameter("@Color", SqlDbType.Int);
        Param[5].Value = Color;

        Param[6] = new SqlParameter("@FilterType", SqlDbType.Int);
        Param[6].Value = FilterType;


        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OL_PO_Details", Param);

        string StrReceive = string.Empty;
        string StrBoth = string.Empty;
        if (FilterType == 5)
        {
            StrReceive = BindIssueReceiveLiteral(ds.Tables[0], FilterType, Key_Number, StyleNo, Po_no);
            StrBoth = BindOrderHeaderDeatil(ds.Tables[1], FilterType, Key_Number, StyleNo);

            LtrPO_Detail.Text = StrBoth + "<br>" + StrReceive;
        }
        else
        {
            StrReceive = BindIssueReceiveLiteral(ds.Tables[0], FilterType, Key_Number, StyleNo, Po_no);
            LtrPO_Detail.Text = StrReceive;
        }
    }

    public string BindIssueReceiveLiteral(DataTable dt, int Type, string Key, string Style, string Po_no)
    {
        string Str = string.Empty;

        try
        {
      

            Str = "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '>";

            Lblstyle.Text = Style;
            LblKey_Number.Text = Key;
            LblMat.Text = dt.Rows[0]["Fabric"].ToString() + dt.Rows[0]["Print"].ToString() + dt.Rows[0]["Colour"].ToString() + dt.Rows[0]["QUALITY"].ToString();

            HeadDetail.Text = "FABRIC PO-STATUS REPORT";

            Str += " </table>";


            Str += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; width:100%'>";


            Str += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";

            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Premises</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Po No</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>GRN/Challan No</td>";
            Str += "<td  style='font-weight: bold;width:10%;text-align:center'>GRN/Challan Date</td>";
            Str += "<td  style='font-weight: bold;width:20%;text-align:center'>Name of Party</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Width</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Receive</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Issue</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Lsize</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Net</td>";

            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Invoice No</td>";
            Str += "<td  style='font-weight: bold;width:10%;text-align:center'>Invoice Date</td>";
            Str += "<td  style='font-weight: bold;width:8%;text-align:center'>Rate</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Bill Amount</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>TC</td>";
            Str += "<td  style='font-weight: bold;width:5%;text-align:center'>Voucher No</td>";


            Str += " </tr>";

            int i = 0;

            string checkStatus = string.Empty;
            int OrderType = 0;
            if (dt.Rows.Count > 0)
            {
                for (i = 0; i < dt.Rows.Count; i++)
                {

                    if (checkStatus != dt.Rows[i]["Status"].ToString())
                    {


                        if (i != 0)
                        {
                            OrderType = int.Parse(dt.Rows[i - 1]["OrderBy"].ToString());
                            Str += SetTotal("Status = '" + checkStatus + "'", dt, OrderType, checkStatus);
                        }

                        string MatType = string.Empty;
                        if (dt.Rows[i]["OrderBy"].ToString() == "1")
                            MatType = "Receive";
                        else
                            MatType = "Issue";
                        Str += "<tr>";
                        Str += "<td align='left' valign='top' colspan='8' style='font-weight: bold;'> " + dt.Rows[i]["Status"].ToString() + "  </td>";
                        Str += " </tr>";
                    }
                    Str += " <tr>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Premises"].ToString() + " </td>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Po_no"].ToString() + " </td>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Grn_no"].ToString() + "<br/> " + dt.Rows[i]["ChallanNo"].ToString() + " </td>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Grn_dt"].ToString() + "<br/> " + dt.Rows[i]["Challandt"].ToString() + " </td>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Name"].ToString() + " </td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + dt.Rows[i]["width"].ToString() + "</td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + GBmethod.ConvertToFloat(dt.Rows[i]["Recvd_qty"].ToString(), 0) + " </td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + GBmethod.ConvertToFloat(dt.Rows[i]["Issue_Qty"].ToString(), 0) + " </td>";

                    float Net = 0;
                    Net = (float.Parse(dt.Rows[i]["Recvd_qty"].ToString()) * float.Parse(dt.Rows[i]["l_size"].ToString())) / 100;

                    Str += " <td align='Right'  style='font-weight: normal'>" + dt.Rows[i]["l_size"].ToString() + "</td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + GBmethod.ConvertToFloat(Net.ToString(), 0) + "</td>";

                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["Invoice_no"].ToString() + " </td>";
                    Str += " <td align='Left'  style='font-weight: normal'>" + dt.Rows[i]["invoice_dt"].ToString() + " </td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + dt.Rows[i]["Rate"].ToString() + "</td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + GBmethod.ConvertToFloat(dt.Rows[i]["inv_amt"].ToString(), 0) + "</td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + dt.Rows[i]["TC"].ToString() + "</td>";
                    Str += " <td align='Right'  style='font-weight: normal'>" + dt.Rows[i]["Voucher_no"].ToString() + "</td>";

                    Str += " </tr>";
                    checkStatus = dt.Rows[i]["Status"].ToString();
                }



                Str += SetTotal("Status = '" + checkStatus + "'", dt, int.Parse(dt.Rows[i - 1]["OrderBy"].ToString()), checkStatus);
                // Str += SetTotal(" ", dt, OrderType, checkStatus);
                Str += " </table>";

            }
            else
            {
                Str += "<tr>";
                Str += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                Str += " </tr>";
            }

        }
        catch { }
        return Str;

    }
    string SetTotal(string Headvalue, DataTable dt, int Type, string checkStatus)
    {
        string backColor = string.Empty;
        string HeadName = string.Empty;


        if (Headvalue == " ")
        {

            backColor = " background-color: #c0c0c0; ";
            HeadName = "Grand Total";
        }
        else
        {
            if (int.Parse(Request.QueryString["Type"].ToString()) == 5)
            {
                DataView dv = new DataView();
                dv = dt.DefaultView;
                dv.RowFilter = "OrderBy='" + Type + "' and [Status]='" + checkStatus + "' ";
                dt = dv.ToTable();
            }

            HeadName = " Total";
        }


        string str = "<tr style=' " + backColor + " border-bottom: solid 2px #000001'>";


        str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='5'> " + HeadName + "</td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + GBmethod.ConvertToFloat(dt.Compute("Sum(Recvd_qty)", Headvalue).ToString(), 0) + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + GBmethod.ConvertToFloat(dt.Compute("Sum(Issue_Qty)", Headvalue).ToString(), 0) + " </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  >" + HeadName + "</td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + GBmethod.ConvertToFloat(dt.Compute("Sum(inv_amt)", Headvalue).ToString(), 0) + "</td>";
        str += "<td align='left' valign='top'  colspan='2'></td>";
        str += " </tr>";
        return str;
    }
    public string BindOrderHeaderDeatil(DataTable dt, int Type, string Key, string Style)
    {
        string strBoth = string.Empty;

        if (dt.Rows.Count > 0)
        {
            strBoth = "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:250px '>";
            float RecvdQty = 0;
            float IssueQty = 0;
            float ReIssueQty = 0;
            float ReRecvd_qty = 0;
            RecvdQty = float.Parse(dt.Compute("Sum(recvd_qty)", "").ToString());

            IssueQty = float.Parse(dt.Compute("Sum(Issue_Qty)", "").ToString());
            ReIssueQty = float.Parse(dt.Compute("Sum(ReIssue_Qty)", "").ToString());
            ReRecvd_qty = float.Parse(dt.Compute("Sum(ReRecvd_qty)", "").ToString());

            strBoth += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000001'>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Left'>  </td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Center'>Fresh</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Center'>Reprocessing</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Center'>Total</td>";
            strBoth += " </tr>";

            strBoth += " <tr>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Left'> Issue </td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat(IssueQty.ToString(), 0) + "</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat(ReIssueQty.ToString(), 0) + "</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat((IssueQty + ReIssueQty).ToString(), 0) + "</td>";
            strBoth += " </tr>";


            strBoth += " <tr>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Left'> Receive </td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat(RecvdQty.ToString(), 0) + "</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat(ReRecvd_qty.ToString(), 0) + "</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat((RecvdQty + ReIssueQty).ToString(), 0) + "</td>";
            strBoth += " </tr>";

            strBoth += " <tr>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Left'> Balance </td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat((IssueQty - RecvdQty).ToString(), 0) + " </td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat((ReIssueQty - ReRecvd_qty).ToString(), 0) + "</td>";
            strBoth += "<td  style='font-weight: bold;width:5%;text-align:Right'>" + GBmethod.ConvertToFloat(((ReIssueQty - ReRecvd_qty) + (IssueQty - RecvdQty)).ToString(), 0) + "</td>";
            strBoth += " </tr>";

            strBoth += " </table>";
        }
        return strBoth;

    }

}