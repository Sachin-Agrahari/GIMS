using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_PO_Status_Accessory : System.Web.UI.UserControl
{
    GGWebService CompDet = new GGWebService();
    protected static string retCompcode = "";
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindGrid(string Key_Number, string MatID, string ColorId, string SizeID, string AccType, string Style_Fab_ID)
    {
        string str_CompCode = "select CompCode from EXPORT_ORDER where KEY_NUMBER='" + Key_Number.Trim() + "'";
        retCompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

        var StyleID = "0";
        if (Request.QueryString["StyleID"] != null)
        {
            StyleID = Request.QueryString["StyleID"].ToString();
        }

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[7];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = Key_Number;

            paramsToStore[1] = new SqlParameter("@materialID", SqlDbType.Int);
            paramsToStore[1].Value = MatID;

            paramsToStore[2] = new SqlParameter("@colorID", SqlDbType.Int);
            paramsToStore[2].Value = ColorId;

            paramsToStore[3] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[3].Value = SizeID;

            paramsToStore[4] = new SqlParameter("@Acctype", SqlDbType.Int);
            paramsToStore[4].Value = AccType;

            paramsToStore[5] = new SqlParameter("@Style_Fab_ID", SqlDbType.Int);
            paramsToStore[5].Value = Style_Fab_ID;

            paramsToStore[6] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[6].Value = StyleID;

            DataSet dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectAccPoStatusReport", paramsToStore);
            ViewState["dt"] = dt.Tables[0];

            RdGridPO_StatusAcc.DataSource = dt.Tables[0];
            RdGridPO_StatusAcc.DataBind();

            if (dt.Tables.Count > 0)
            {
             //   string StrBoQty = "";
                //StrBoQty = " <table style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; ' > <tr> <td><b> Bo Qty : " + SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                //   , " Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + Key_Number + "'").ToString();

                //string str = StrBoQty + " </b> </td><td></td><td> 
                string str ="  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";
                str += "<tr> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Style# </td> ";
              //  str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Bo Qty </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Accessory </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Units </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 80px;' > Ordered Qty </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Value </td> ";
              //  str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Avg. </td> ";
                str += "</tr> ";
                decimal Amount = 0, Avg = 0, Qty = 0;
                foreach (DataRow row in dt.Tables[1].Rows)
                {
                    str += "<tr> ";
                    str += " <td  style='border:1px solid black;  padding-Left: 5px' align='left'>  " + row["Styleno"].ToString() + "  </td>";
                //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'>  " + row["QUANTITY"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  " + row["Accessory"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> " + row["UNITS"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Convert.ToDecimal(row["ordered_qty"].ToString() == "" ? "0" : row["ordered_qty"].ToString()).ToString("#####") + " </td>";
                    Amount += Convert.ToDecimal(row["Amount"].ToString() == "" ? "0" : row["Amount"].ToString());
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " +  Convert.ToDecimal(row["Amount"].ToString() == "" ? "0" : row["Amount"].ToString()).ToString("#####") + " </td>";
                    Qty = Convert.ToDecimal(row["BO_qty"].ToString() == "" ? "0" : row["BO_qty"].ToString());
                    Avg = Amount / Qty;
                 //   str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Avg.ToString("####.00") + " </td>";
                    str += "</tr> ";
                }

                str += "<tr> ";
                str += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=4> Bo Qty : " + Qty + "  </td>";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'  >  " + Amount.ToString("####") + "  </td>";
                str += "</tr> ";

                str += "<tr> ";
                str += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=4> Avg   </td>";
                Avg = Amount / Qty;
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Avg.ToString("####.00") + " </td>";
                str += "</tr> ";

                str += "</table>";

                //</td> </tr> </table>  ";
                ltrSummary.Text = str;
            }

            LblKey.Text = Key_Number;
            if (dt.Tables[0].Rows.Count > 0)
            {
                LblStyle.Text = dt.Tables[0].Rows[0]["STYLENO"].ToString();
            }
            else
            {
            }
            ViewState["CompCode"] = retCompcode;
            DataTable Dt = CompDet.GetCompName(retCompcode);
            //LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
            //LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();

            if (dt.Tables[0].Rows.Count == 0)
                RdGridPO_StatusAcc.ShowFooter = false;
            else
                RdGridPO_StatusAcc.ShowFooter = true;
        }
        catch
        {
        }
    }

    protected void RdGridPO_StatusAcc_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "POName")
        {

            HiddenField HDPo = (HiddenField)e.Item.FindControl("HDPo");
            HiddenField HDCompcode = (HiddenField)e.Item.FindControl("HDCompcode");

            string url = "/Reports/ReportGetData.aspx?ChallanNo=" + HDPo.Value + "&Compcode=" + HDCompcode.Value + "&PrintCopy=Purchase Copy &PrintMode=L&ReportName=PO_Acc&RepType=F&PreviewType=1&POType=BO";
            //string url = "../TandAapproval/PO_Details.aspx?PoNo=" + HDPo.Value + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=4&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";
            string s = "window.open('" + url + "', 'IssuePOpupproceissue', 'width=12000,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }

    protected void RdGridPO_StatusAcc_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == GridItemType.Footer)
            {
                Label LblOrderTot = (Label)e.Item.FindControl("LblOrderTot");
                Label LblRecievedTot = (Label)e.Item.FindControl("LblRecievedTot");
                Label LblTotBal = (Label)e.Item.FindControl("LblTotBal");
                Label lbl_Reorder_QtyTotal = (Label)e.Item.FindControl("lbl_Reorder_QtyTotal");

                LblOrderTot.Text = Math.Round(Convert.ToDecimal(((DataTable)ViewState["dt"]).Compute("SUM(ordered_qty)", ""))).ToString();
                LblRecievedTot.Text = GBmethod.ConvertToFloat(Convert.ToDecimal(((DataTable)ViewState["dt"]).Compute("SUM(Rec_Qty)", "")).ToString(),1);
                LblTotBal.Text = GBmethod.ConvertToFloat(Convert.ToDecimal(((DataTable)ViewState["dt"]).Compute("SUM(Bal_Qty)", "")).ToString(),1);

                lbl_Reorder_QtyTotal.Text = GBmethod.ConvertToFloat(Convert.ToDecimal(((DataTable)ViewState["dt"]).Compute("SUM(Reorder_Qty)", "")).ToString(),1);

                e.Item.Visible = true;


            }


       
        }
        catch
        {
        }
    }
}