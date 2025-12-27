using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_FabricReqApproval_ApproveData : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            txtfrom.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            txtTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            ltBody.Text = SetGrid("''", txtfrom.Text, txtTo.Text, 0, "");
            BindcompCode();
        }
    }

    void BindcompCode()
    {
        string str = " Select '' Compcode  union all Select CompCode from Req_fab  Group By CompCode ORder By CompCode ";
        DataSet dt = new DataSet();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        DDL_CompCode.DataSource = dt.Tables[0];
        DDL_CompCode.DataTextField = "CompCode";
        DDL_CompCode.DataValueField = "CompCode";
        DDL_CompCode.DataBind();
    }


    public static string SetGrid(string ReqNos, string startdate, string endDate, int ShowType, string Compcode)
    {

        string str = " <table border=1 cellpadding=3 width=80% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
        str += " <tr style='font-weight:bold'> ";
        if (ShowType == 0)
            str += " <td rowspan='2'></td> ";
        str += " <td rowspan='2'> ";
        str += " Req. No. <br/ /> ";
        str += " Req. Date ";
        str += " </td> ";
        /// str += " <td rowspan='2' >Buyer</td> ";
        str += " <td rowspan='2'>Buyer <br/>Style#<br /> ";
        str += " Key# <br /> ";
        str += " Merchant</td> ";
        str += " <td rowspan='2'>Item</td> ";
        //   str += " <td rowspan='2'>Process</td> ";
        str += " <td rowspan='2'>Order Qty</td> ";
        str += " <td rowspan='2'>Avg.</td> ";
        str += " <td rowspan='2'>Required Qty</td> ";
        str += " <td rowspan='2'>UOM</td> ";
        str += " <td rowspan='2'>Type</td> ";
        str += " <td colspan='2'>Extra Allowed</td> ";
        str += " <td colspan='4' style='Color:red' >Extra Above Prescribed Limit</td> ";
        str += " <td rowspan='2'>Sample Qty</td> ";
        str += " <td colspan='3'>Requistion Qty</td> ";
        str += " <td rowspan='2'>Reason</td> ";
        str += " <td rowspan='2'>Remarks</td> ";
        str += " <td rowspan='2'>Approval Remarks</td> ";
        str += " <td rowspan='2'>Approved By</td> ";
        str += " <td rowspan='2'></td> ";
        str += " </tr> ";
        str += " <tr style='font-weight:bold' > ";
        str += " <td style='width:40px'>%</td> ";
        str += " <td>Qty </td> ";
        str += " <td  style='Color:red;width:40px'>%</td> ";
        str += " <td  style='Color:red'>Qty </td> ";
        str += " <td  style='Color:red' >Approx Rate </td> ";
        str += " <td  style='Color:red'>Approx Value </td> ";
        str += " <td>Already Made </td>";
        str += " <td>Current </td> ";
        str += " <td>Total </td> ";

        str += " </tr> ";

        // string strqury = "GetApprovedData '" + txtfrom.Text + "','" + txtTo.Text + "'";
        string strqury = "GetApprovedData '" + startdate + "','" + endDate + "'," + ReqNos + ",'" + Compcode + "'";
        DataSet dt = new DataSet();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strqury);
        int total = 0;
        foreach (DataRow row in dt.Tables[0].Rows)
        {
            string URL_Req = "javascript:window.open('" + row["Attachment"].ToString() + "";
            // string chkattachfile = "";
            str += "	  <tr >	";
            if (ShowType == 0)
                str += "	  <td rowspan='3'><input name='chk1'   type='checkbox' value=" + row["ReqID"].ToString().Trim() + ">  </td>	";
            str += "	  <td rowspan='3'>" + row["Req_no"].ToString() + " <br/> " + row["Req_date"].ToString() + "</td>	";
            // str += "	  <td rowspan='3'>" + row["Buyer"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Buyer"].ToString() + "<br/>" + row["Styleno"].ToString() + "<br/>" + row["Key_number"].ToString() + "<br/>" + row["Merchant"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Item"].ToString() + "<br/>" + row["Process"].ToString() + "</td>	";
            //str += "	  <td rowspan='3'>" + row["Process"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["Edp_Qty"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["Cut_Avg"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["Consumption"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Units"].ToString() + "</td>	";
            str += "	  <td style='font-weight:bold'>Extra Cut</td>	";
            str += "	  <td align='right'>" + row["Allow_per"].ToString() + "% </td>	";
            str += "	  <td align='right'>" + row["EAlwQty"].ToString() + "</td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["EP_Per"].ToString() + "% </td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["EP_Qty"].ToString() + "</td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["Bud_Rate"].ToString() + "</td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["ApproxQty"].ToString() + "</td>  	";
            total += Convert.ToInt32((row["ApproxQty"].ToString() == "" ? "0" : row["ApproxQty"].ToString()));
            str += "	  <td rowspan='3' align='right'>" + row["Sample_qty"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["Already_made"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["Ordered_Qty"].ToString() + "</td>	";
            str += "	  <td rowspan='3' align='right'>" + row["TotalQty"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Extra_Remarks"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Remark"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["Approval_Remark"].ToString() + "</td>	";
            str += "	  <td rowspan='3'>" + row["ApproveBy"].ToString() + "</td>	";


            str += "	  <td rowspan='3'> <a  herf=\"#\"    onClick=\"" + URL_Req + "','MyAttachment +" + row["Attachment"].ToString() + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> " + (row["Attachment"].ToString() == "" ? "" : "View") + "  </a></td>	";

            str += "	  </tr>	";

            str += "	  <tr >	";
            str += "	  <td style='font-weight:bold' >CPL / Shrinkage</td>	";
            str += "	  <td align='right' >" + row["Allow_Per_CPL"].ToString() + "% </td>	";
            str += "	  <td  align='right'>" + row["AlwCPLQty"].ToString() + "</td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["CPL_P_Per"].ToString() + "% </td>	";
            str += "	  <td  style='Color:red' align='right'>" + row["CPL_P_Qty"].ToString() + "</td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  </tr>	";

            str += "	  <tr >	";
            str += "	  <td style='font-weight:bold' >Fabric / Layer Wastage</td>	";
            str += "	  <td align='right'>" + row["Lyr_Per"].ToString() + "% </td>	";
            str += "	  <td align='right'>" + row["AlwLyrQty"].ToString() + "</td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  <td  style='Color:red'></td>	";
            str += "	  </tr>	";

        }

        str += "<tr>";
        str += "<td colspan=7></td>";
        str += "<td colspan=6 style='font-weight:bold' > Total</td>";
        str += "<td align='right' style='font-weight:bold'>" + total.ToString() + "</td>	";
        str += "<td colspan=8></td>";
        str += "</tr>";

        str += " </table> ";

        return str;

    }

    [WebMethod]
    public static string CallCurrentReport(string ReqNos)
    {
        string str = SetGrid(ReqNos, "", "", 1, "");
        return str;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        ltBody.Text = SetGrid("''", txtfrom.Text, txtTo.Text, 0, DDL_CompCode.Text);
    }
}