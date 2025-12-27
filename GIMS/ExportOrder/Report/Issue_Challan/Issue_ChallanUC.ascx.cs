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

public partial class ExportOrder_Report_Issue_Challan_Issue_ChallanUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            //string Compcode = "";
            //ViewState["ChallanNo"] = "P14-15094";
            //ViewState["mattype"] = "A";




            //BindPrintCopy(ViewState["mattype"].ToString(), ViewState["ChallanNo"].ToString);
        }
    }
    public string BindFabricChallan(DataTable dtFab, string Copyname)
    {
        string StrTbl = string.Empty;
        string StrHeader = string.Empty;
        string StrFooter = string.Empty;
        string StrBigTable = string.Empty;
        decimal TotQty = 0;
        if (dtFab.Rows.Count > 0)
        {

            StrHeader += " <table  width='100%'><tr><td style='height:600px;vertical-align:top'>";

            StrHeader += "<table width='100%'>";
            StrHeader += "<tr>";
            StrHeader += "<td align='center' valign='top' width='25%' style='font-weight: bold;'></td>";
            StrHeader += "<td colspan='3' align='center' width='50%' valign='top' style='font-weight: bold;'>Fabric Issue Challan (GENERAL)</td>";
            StrHeader += "     <td align='right' valign='top' width='25%'  style='font-weight: bold;'>Fresh</td>";
            StrHeader += "  </tr>";
            StrHeader += " <tr>";
            StrHeader += "     <td align='left' valign='top' width='35%' style='font-weight: bold;font-size:large'>" + dtFab.Rows[0]["company"].ToString() + "</td>";
            StrHeader += "   <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "    <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "     <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "     <td align='left' valign='top' width='15%' style='font-weight: bold;'></td>";
            StrHeader += " </tr>";
            StrHeader += "  <tr>";
            StrHeader += "     <td align='left' valign='top' width='39%' style='font-size:X-small'>(GOVT. RECOGNISED STAR EXPORT HOUSE)</td>";
            StrHeader += "     <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "     <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "    <td align='left' valign='top'  width='20%' ><b>To:</b> " + dtFab.Rows[0]["Vendor"].ToString() + "</td>";
            StrHeader += "     <td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "  </tr>";
            StrHeader += "  <tr>";
            StrHeader += "    <td align='left' valign='top' width='39%' style='font-size:small'>" + dtFab.Rows[0]["ADDRESS1"].ToString() + "</td>";
            StrHeader += "    <td align='left' valign='top' width='20%' style='font-size:small'></td>";
            StrHeader += "    <td align='left' valign='top' width='10%' style='font-size:small'></td>";
            StrHeader += "    <td align='left' valign='top' width='20%' style='font-size:small'>" + dtFab.Rows[0]["ADDRESS_1"].ToString() + "</td>";
            StrHeader += "    <td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += " <tr>";
            StrHeader += "   <td align='left' valign='top'  width='39%' style='font-size:small'>" + dtFab.Rows[0]["ADDRESS3"].ToString() + "</td>";
            StrHeader += "   <td align='left' valign='top'  width='20%' style='font-weight: bold;'></td>";
            StrHeader += "   <td align='left' valign='top'  width='10%' style='font-weight: bold;'></td>";
            StrHeader += "   <td align='left' valign='top'  width='20%' style='font-size:small'>" + dtFab.Rows[0]["ADDRESS_2"].ToString() + "</td>";
            StrHeader += "   <td align='left' valign='top'  width='11%' width='200px' style='font-weight: bold;'></td>";
            StrHeader += " </tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small'>" + dtFab.Rows[0]["ADDRESS4"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%'style='font-size:small'> " + dtFab.Rows[0]["ADDRESS_3"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += " </tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small' ><b>Challan No :</b> " + dtFab.Rows[0]["ChallanNo"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='right' valign='top'width='10%'><b>Challan Date :</b>  </td>";
            StrHeader += "<td align='left' valign='top' width='20%'>" + dtFab.Rows[0]["Challandt"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += " </table> ";


            StrTbl += " <table width='100%'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            StrTbl += " <tr>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Order No</td>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Description of Goods</td>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Bale No</td>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>'L'</td>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Width</td>";
            StrTbl += " <td align='left' valign='top' width='15%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Quantity</td>";
            StrTbl += " <td align='left' valign='top' width='15%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Style EDP No.</td>";
            StrTbl += " <td align='left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Remark</td>";
            StrTbl += " </tr>";

            for (int i = 0; i < dtFab.Rows.Count; i++)
            {
                StrTbl += " <tr>";
                StrTbl += " <td align='left'  width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["Po_no"].ToString() + "</td>";
                StrTbl += " <td align='left'  width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["MatName"].ToString() + "</td>";
                StrTbl += " <td align='left'  width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'></td>";
                StrTbl += " <td align='right' width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["L_size"].ToString() + "</td>";
                StrTbl += " <td align='right' width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["Width"].ToString() + "</td>";
                StrTbl += " <td align='right' width='15%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["Qty_issue"].ToString() + " <Br>" + dtFab.Rows[0]["UNITS"].ToString() + "</td>";
                StrTbl += " <td align='left'  width='15%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["styleNo"].ToString() + "</td>";
                StrTbl += " <td align='left'  width='10%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtFab.Rows[i]["Remark"].ToString() + "</td>";
                StrTbl += " </tr>";
                TotQty += Convert.ToDecimal(dtFab.Rows[i]["Qty_issue"].ToString());
            }

            StrTbl += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            StrTbl += " <td align='left' valign='top'  width='10%' style='font-weight: bold;'></td>";
            StrTbl += " <td align='right' valign='top' width='10%' style='font-weight: bold;padding-right:5px'>Total</td>";
            StrTbl += " <td align='right' valign='top' width='10%' style='font-weight: bold;Padding-right:5px'></td>";
            StrTbl += " <td align='right' valign='top' width='10%' style='font-weight: bold;Padding-right:5px'></td>";
            StrTbl += " <td align='right' valign='top' width='10%' style='font-weight: bold;Padding-right:5px'>Total</td>";
            StrTbl += " <td align='right' valign='top' width='15%' style='font-weight: bold;Padding-right:5px'>" + TotQty + "</td>";
            StrTbl += " <td align='left' valign='top'  width='15%' style='font-weight: bold;'></td>";
            StrTbl += " <td align='left' valign='top'  width='10%' style='font-weight: bold;'></td>";
            StrTbl += " </tr>";




            StrTbl += " </table> ";

            StrTbl += " </table>      </td></tr> </table>";



            StrFooter += " <table width='100%'  border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '>";
            StrFooter += " <tr>";
            StrFooter += " <td>";
            StrFooter += " <table>";
            StrFooter += " <tr>";
            StrFooter += " <td align='left' valign='top' width='0%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='0%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='15%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='center' valign='top'width='20%' style='font-weight: bold;border:solid'>" + Copyname + "</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top'  width='15%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='15%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top'  width='0%' style='font-weight: bold;'></td>";
            StrFooter += " </tr>";


            StrFooter += " <tr>";
            StrFooter += " <td align='Left' valign='top' width='10%' style='font-weight: bold;'>Prepared By</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'>" + dtFab.Rows[0]["USERNM"].ToString() + "</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'>Recieved By</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'>Insepected By</td>";
            StrFooter += " <td align='left' valign='top' width='15%' style='font-weight: bold;'>Quantity</td>";
            StrFooter += " <td align='left' valign='top' width='15%' style='font-weight: bold;'>Store Keeper</td>";
            StrFooter += " <td align='left' valign='top' width='15%' style='font-weight: bold;'></td>";
            StrFooter += " </tr>";
            StrFooter += " </table> ";
            StrFooter += " <td>";
            StrFooter += " <tr>";            
            StrFooter += " </table> ";
        }

        //  string AllCombindTable = StrBigTable + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<hr>" + StrFooter; ;
        // string AllCombindTable =  StrTbl + "<hr>" + StrFooter; ;

        return StrHeader + StrTbl + "<Br>" + "<center>" + StrFooter + "</center>";




    }
    public string BindAccessoryChallan(DataTable dtAcc, string Copyname)
    {
        string StrTbl = string.Empty;
        string StrHeader = string.Empty;
        string StrFooter = string.Empty;
        decimal TotalQty = 0;

        if (dtAcc.Rows.Count > 0)
        {
            StrHeader += " <table  width='100%' ><tr><td style='height:600px;vertical-align:top'>";

            StrHeader += "<table width='100%'>";
            StrHeader += "<tr>";
            StrHeader += "<td align='center' valign='top' width='25%' style='font-weight: bold;'></td>";
            StrHeader += "<td colspan='3' align='center'  width='50%' valign='top' style='font-weight: bold;font-size:normal'>Accessory Issue Challan (GENERAL)</td>";
            StrHeader += "<td align='right' valign='top'  width='25%'  style='font-weight: bold;'>Fresh</td>";
            StrHeader += "</tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='35%' style='font-weight: bold;font-size:large'>" + dtAcc.Rows[0]["company"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='15%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:X-small;'>(GOVT. RECOGNISED STAR EXPORT HOUSE)</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' ><b>To:</b> " + dtAcc.Rows[0]["Vendor"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS1"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS_1"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS3"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS_2"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS4"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='left' valign='top' width='20%' style='font-size:small'>" + dtAcc.Rows[0]["ADDRESS_3"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += " </tr>";
            StrHeader += "<tr>";
            StrHeader += "<td align='left' valign='top' width='39%' style='font-size:small' ><b>Challan No :</b> " + dtAcc.Rows[0]["ChallanNo"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='11%' style='font-weight: bold;'></td>";
            StrHeader += "<td align='right'valign='top' width='20%'> <b>Challan Date :</b>  </td>";
            StrHeader += "<td align='left' valign='top' width='20%'>" + dtAcc.Rows[0]["Challandt"].ToString() + "</td>";
            StrHeader += "<td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrHeader += "</tr>";
            StrHeader += " </table> ";


            StrTbl += " <table width='100%'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            StrTbl += " <tr>";
            StrTbl += " <td align='Left' valign='top' width='10%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Order No <br>Order Date</td>";
            StrTbl += " <td align='Left' valign='top' width='30%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Description of Goods</td>";

            StrTbl += " <td align='right' valign='top' width='20%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Quantity</td>";
            StrTbl += " <td align='left' valign='top' width='20%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Style</td>";
            StrTbl += " <td align='left' valign='top' width='20%' style='font-weight: bold;Padding-right:2px;Padding-Left:2px;'>Remark</td>";
            StrTbl += " </tr>";
            if (dtAcc.Rows.Count > 0)
            {
                for (int i = 0; i < dtAcc.Rows.Count; i++)
                {
                    StrTbl += " <tr>";
                    StrTbl += " <td align='left' width='20%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtAcc.Rows[0]["Po_no"].ToString() + " <br> " + dtAcc.Rows[0]["po_dt"].ToString() + "</td>";
                    StrTbl += " <td align='left' width='20%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtAcc.Rows[0]["MatName"].ToString() + "</td>";

                    StrTbl += " <td align='right' width='20%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtAcc.Rows[0]["Qty_issue"].ToString() + " <Br> " + dtAcc.Rows[0]["UNITS"].ToString() + "</td>";
                    StrTbl += " <td align='left' width='20%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtAcc.Rows[0]["styleNo"].ToString() + "</td>";
                    StrTbl += " <td align='left' width='20%' style='font-weight: normal;Padding-right:5px;Padding-Left:2px;'>" + dtAcc.Rows[0]["Remark"].ToString() + "</td>";
                    StrTbl += " </tr>";
                    TotalQty = TotalQty + Convert.ToDecimal(dtAcc.Rows[0]["Qty_issue"].ToString());
                }
            }


            StrTbl += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            StrTbl += " <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrTbl += " <td align='right' valign='top' width='20%' style='font-weight: bold;padding-right:5px'>Total</td>";

            StrTbl += " <td align='right' valign='top' width='20%' style='font-weight: bold;Padding-right:5px'>" + TotalQty + "</td>";
            StrTbl += " <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrTbl += " <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrTbl += " </tr>";


            StrTbl += " </table> ";
            StrTbl += " </table>  </td></tr> </table>";

            StrFooter = " <table width='100%'  border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            StrFooter += " <tr>";
            StrFooter += " <td style='width:100%;  Text-Align:Center'>";
            StrFooter += " <table>";

            StrFooter += " <tr>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='20%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='center' valign='top' width='20%' style='font-weight: bold;border:solid'>" + Copyname + "</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " </tr>";



            StrFooter += " <tr>";
            StrFooter += " <td align='right' valign='top' width='12%' style='font-weight: bold;'>Prepared By</td>";
            StrFooter += " <td align='left' valign='top' width='20%' style='font-weight: bold;'>" + dtAcc.Rows[0]["USERNM"].ToString() + "</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'>Recieved By</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='0%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'>Issued By</td>";
            StrFooter += " <td align='left' valign='top' width='10%' style='font-weight: bold;'></td>";
            StrFooter += " <td align='left' valign='top' width='30%' style='font-weight: bold;'>Authorised Signature</td>";
            StrFooter += " </tr>";
            StrFooter += " </table> ";
            StrFooter += " <td>";
            StrFooter += " <tr>";
            StrFooter += " </table> ";
        }

        return StrHeader + StrTbl + "<Br>" +"<Center>"+ StrFooter +"<Center>";

        //return StrHeader + StrTbl + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<Br>" + "<hr>" + StrFooter;



    }
    public void BindDataList(DataTable dt)
    {
        dataList1.DataSource = dt;
        dataList1.DataBind();
    }
    protected void dataList1_ItemDataBound(object sender, DataListItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField HcopyType = (HiddenField)e.Item.FindControl("HcopyType");

            Literal LtrChallan = (Literal)e.Item.FindControl("LtrChallan");


            string StrData = string.Empty;
            StrData = "SP_OLIssue_Challan '" + ViewState["ChallanNo"].ToString() + "', '" + ViewState["mattype"].ToString() + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrData).Tables[0];

            if (ViewState["mattype"].ToString() == "F")
            {
                string Tblstr = BindFabricChallan(dt, HcopyType.Value);
                LtrChallan.Text = Tblstr;
          
            }
            else
            {
                string Tblstr = BindAccessoryChallan(dt, HcopyType.Value);
                LtrChallan.Text = Tblstr;
             
            }


            //BindFabricChallan(dt);
        }
    }
    public void BindPrintCopy(string mat_Type, string Challano)
    {

        ViewState["ChallanNo"] = Challano;
        ViewState["mattype"] = mat_Type;

        string str;
        if (mat_Type == "F")
        {
            str = "select Top_Down id,Print_Type Copyname from print_type where Print_For = 'Issue_Fab' and  (isnull(compcode,'')=(select top 1 compcode from issuef where Challanno ='" + Challano + "') or isnull(compcode,'')='') ";
            //str = "select Top_Down id,Print_Type from print_type where Print_For = 'Issue_Fab' and  isnull(compcode,'')=''";

        }
        else
        {
            //str = "select Top_Down id,Print_Type from print_type where Print_For = 'Issue_Acc' and  isnull(compcode,'')=''";
            str = "select Top_Down id,Print_Type Copyname from print_type where Print_For = 'Issue_Acc' and  (isnull(compcode,'')=(select top 1 compcode from issuef where Challanno ='" + Challano + "') or isnull(compcode,'')='') ";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ChkPrintList.DataSource = dt;
        ChkPrintList.DataTextField = "Copyname";
        ChkPrintList.DataValueField = "id";
        ChkPrintList.DataBind();


        DataTable Dtt = new DataTable();
        DataRow dr1 = null;
        Dtt.Columns.Add(new DataColumn("Copyname", typeof(string)));

        dr1 = Dtt.NewRow();
        dr1["Copyname"] = "Gate Copy ";
        Dtt.Rows.Add(dr1);

        foreach (ListItem item in ChkPrintList.Items)
        {

            if (item.Text.Trim().ToUpper() == "GATE COPY")
            {
                item.Selected = true;
            }
        }
        BindDataList(Dtt);



    }
    public void BtnPrint_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();

        DataRow dr = null;
        dt.Columns.Add(new DataColumn("Copyname", typeof(string)));

        foreach (ListItem item in ChkPrintList.Items)
        {

            if (item.Selected == true)
            {
                dr = dt.NewRow();
                dr["Copyname"] = item.Text;
                dt.Rows.Add(dr);
            }
        }
        if (dt.Rows.Count > 0)
        {
            BindDataList(dt);
        }
        else
        {
            dr = dt.NewRow();
            dr["Copyname"] = "Gate Copy ";
            dt.Rows.Add(dr);
            BindDataList(dt);
        }

    }
}
