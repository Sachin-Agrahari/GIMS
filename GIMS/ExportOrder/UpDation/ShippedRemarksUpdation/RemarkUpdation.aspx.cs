using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_ShippedRemarksUpdation_RemarkUpdation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = "";
        var RemarkType = "0";

        if (Session["LoginName"] == null)
        {
            string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
            Session["RedirectURL"] = "/" + Request.RawUrl.ToString();
            Response.Redirect("/LoginNew.aspx");
        }

        if (Request.QueryString["KeyNo"] != null)
        {
            RemarkType = Request.QueryString["RemarkType"].ToString();
            KeyNo = Request.QueryString["KeyNo"].ToString();
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + KeyNo + "','" + RemarkType + "');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Not Found');", true);
        }
    }

    #region "Bind" "Details"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindShipDetails(string KeyNo, string DDate, string RemarkType)
    {
        StringBuilder Ret = new StringBuilder();
        string strget = " sp_ShippedRemark '" + KeyNo + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        //Ret.Append("<table id='tblMain' style='border-collapse: collapse; margin-left: 0px;width:100%; font: 12px/21px 'HelveticaNeue','Helvetica Neue',Helvetica,Arial,sans-serif;' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e' border='1' >");
        Ret.Append(" <table id='tblMain' border=1 cellpadding=3 width=100% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");

        Ret.Append("<thead><tr style='background-color: #c0c0c0;font-weight:bold;font-size:12px; border-bottom: solid 1px #000000;height:25px;'>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Buyer</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Style No</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Description</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Colour</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Final Ship Date</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Bo Qty</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Cutting Qty</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Shipped Qty</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Cut to Ship % </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>BO to Ship % </th>");

        Ret.Append("<th style='text-align:left;padding-left:2px;" + (RemarkType == "2" ? "display:none;" : "display:none;") + "'>Short Fabric Remark</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;" + (RemarkType == "1" ? "" : "display:none;") + "'>Short Ship Remark</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;" + (RemarkType == "2" ? "" : "display:none;") + "'>Shipment Remark</th>");

        Ret.Append("<th style='text-align:left;padding-left:2px;" + (RemarkType == "1" ? "" : "display:none;") + "'> Debit to Raise</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;" + (RemarkType == "1" ? "" : "display:none;") + "'> Debit</th>");
        Ret.Append("<th id='CAmtHead' style='text-align:left;padding-left:2px;display:none;'> Debit Amt.</th>");
        Ret.Append("<th id='CpartyHead' style='text-align:left;padding-left:2px;display:none;'> Debit Party</th>");
        Ret.Append("<th id='CDN_NOHead' style='text-align:left;padding-left:2px;display:none;'> Debit Note#</th>");

        Ret.Append("</tr></thead><tbody>");

        int Cnt = 0;
        foreach (DataRow dtrow in dt.Rows)
        {
            Cnt++;
            Ret.Append("<tr>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >" + dtrow["Buyer"].ToString() + "</td>");
            string url = "javascript:window.open('http://192.168.41.4:89/ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + dtrow["Key_number"].ToString() + "&Compcode=&MatType=F";


            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' ><u> <a herf=\"#\" onClick=\"" + url + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> " + dtrow["StyleNo"].ToString() + " </a></u></td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' ><label id='lblDesc-" + Cnt + "'>" + dtrow["Description"].ToString() + " </label></td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >" + dtrow["Colour"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >" + dtrow["Final_Ship_Date"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Po_Qty"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["CutRec"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["ShpOrd"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["CutPer"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["ShipPer"].ToString() + "</td>");

            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;" + (RemarkType == "2" ? "display:none;" : "display:none;") + "' >");
            Ret.Append("<textarea id='txtFabricRemark-" + Cnt + "'  class='ShipRemark'  cols='15' rows='1' style='resize: none' title='' >" + dtrow["Fabric_UserRemarks"].ToString() + "</textarea>");
            Ret.Append("</td>");


            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;" + (RemarkType == "1" ? "" : "display:none;") + "' >");
            Ret.Append("<textarea id='txtRemark-" + Cnt + "' cols='15' class='ShipRemark' rows='1' style='resize: none' title='' >" + dtrow["GM_Remarks"].ToString() + "</textarea>");
            Ret.Append("</td>");

            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;" + (RemarkType == "2" ? "" : "display:none;") + "' >");
            Ret.Append("<textarea id='txtShipmentRemark-" + Cnt + "' class='ShipRemark'  cols='15' rows='1' style='resize: none' title='' >" + dtrow["Shipment_Remark"].ToString() + "</textarea>");
            Ret.Append("</td>");

            Ret.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:30px;white-space:nowrap;text-align: center;" + (RemarkType == "1" ? "" : "display:none;") + "'>");

            Ret.Append("<input type='checkbox' id='ChkDebit_Raise-" + Cnt + "' title='Debit to Raise'");
            if (dtrow["Debit_Raise"].ToString() == "1")
            {
                Ret.Append(" checked='checked' />");
            }
            else
            {
                Ret.Append(" />");
            }
            Ret.Append("</td>");


            Ret.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:30px;white-space:nowrap;" + (RemarkType == "1" ? "" : "display:none;") + "'>");


            Ret.Append("<label> <select id='ddlDebitType-" + Cnt + "' onchange='ShowDebitParty(this," + Cnt + ");' > <option value='No Debit' >No Debit</option><option value='Y'>Debit To Party</option><option value='Buyer Liability' >Buyer Liability</option><option value='Merchant Liability' >Merchant Liability</option> </select> ");
            Ret.Append("<input type='hidden' id='hdDebitType-" + Cnt + "' value='" + dtrow["DebitFlag"].ToString() + "' /> ");
            Ret.Append("<input id='hdKeyNo-" + Cnt + "' type='hidden'  value='" + dtrow["Key_number"].ToString() + "'   />");
            Ret.Append("<input id='hdStyle-" + Cnt + "' type='hidden' value='" + dtrow["StyleID"].ToString() + "' />");
            Ret.Append("<input id='hdColour-" + Cnt + "' type='hidden' value='" + dtrow["ColourID"].ToString() + "' />");
            Ret.Append("<input id='hdPrint-" + Cnt + "' type='hidden' value='" + dtrow["PrintID"].ToString() + "' />");
            Ret.Append("<input id='hdDebitParty-" + Cnt + "' type='hidden' value='" + dtrow["DebitParty"].ToString() + "' />");
            Ret.Append("<input type='checkbox' id='ChkDebit-" + Cnt + "' style='display:none' title='Mark if Debit !'");
            if (dtrow["DebitFlag"].ToString() == "Y")
            {
                Ret.Append(" checked='checked' onchange='ShowDebitParty(this," + Cnt + ");' /> </label>");
            }
            else
            {
                Ret.Append(" onchange='ShowDebitParty(this," + Cnt + ");' /> </label>");
            }
            Ret.Append("</td>");

            Ret.Append("<td id='CAmt-" + Cnt + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'>");
            Ret.Append("<input id='txtDebitAmt-" + Cnt + "' type='text' value='" + dtrow["DebitAmt"].ToString() + "' ");
            Ret.Append(" style='width:95%;text-align:right;display:none;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'");
            Ret.Append("onkeypress='return restrictInput(this, event,  integerOnly,3);' />");
            Ret.Append("</td>");

            Ret.Append("<td id='Cparty-" + Cnt + "' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;display:none;'>");
            Ret.Append(" <div class='CDebitParty'  id='DDLDebitParty-" + Cnt + "'  title='Select Debit Party !' style='display:none;vertical-align: bottom;'> </div>");
            Ret.Append("</td>");

            Ret.Append("<td id='CDN_No-" + Cnt + "' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;display:none;'>");
            Ret.Append(" <input id='txt_DN_NO-" + Cnt + "' type='text' onclick='OpenDebitURL(" + Cnt + ")' value='" + dtrow["DN_No"].ToString() + "' />");

            Ret.Append("<input id='hdDN_Dt-" + Cnt + "' type='hidden' value='" + dtrow["DN_Dt"].ToString() + "' />");
            Ret.Append("<input id='hdVoucher_No-" + Cnt + "' type='hidden' value='" + dtrow["Voucher_No"].ToString() + "' />");
            Ret.Append("<input id='hdVoucher_Dt-" + Cnt + "' type='hidden' value='" + dtrow["Voucher_Dt"].ToString() + "' />");
            Ret.Append("<input id='hdCompNo-" + Cnt + "' type='hidden' value='" + dtrow["CompNo"].ToString() + "' />");
            Ret.Append("<input id='hdTC-" + Cnt + "' type='hidden' value='" + dtrow["TC"].ToString() + "' />");

            Ret.Append("</td>");

            Ret.Append("</tr>");


        }
        Ret.Append("</tbody></table>");
        return Ret.ToString();
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string Save(CommonClass[] GridJdata, string RemarkType)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;

        ip = addr[1].ToString();

        //string User = HttpContext.Current.Session["LoginName"].ToString();

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (CommonClass row in GridJdata.ToList())
                {

                    SqlParameter[] paramsToStore = new SqlParameter[20];

                    paramsToStore[0] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                    paramsToStore[0].Value = row.KeyNo;

                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.Style;

                    paramsToStore[2] = new SqlParameter("@Desc", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.desc;

                    paramsToStore[3] = new SqlParameter("@Print", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.Print;

                    paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.Colour;

                    paramsToStore[5] = new SqlParameter("@GM_Remarks", SqlDbType.VarChar);
                    paramsToStore[5].Value = row.Remark;

                    paramsToStore[6] = new SqlParameter("@Fabric_UserRemark", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.FabricRemark;

                    paramsToStore[7] = new SqlParameter("@Debit_Flag", SqlDbType.VarChar);
                    paramsToStore[7].Value = row.Debit_Flag;

                    paramsToStore[8] = new SqlParameter("@DebitParty", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.DebitParty;

                    paramsToStore[9] = new SqlParameter("@DebitAmt", SqlDbType.VarChar);
                    paramsToStore[9].Value = row.DebitAmt;

                    paramsToStore[10] = new SqlParameter("@ShipmentRemark", SqlDbType.VarChar);
                    paramsToStore[10].Value = row.ShipmentRemark;

                    paramsToStore[11] = new SqlParameter("@RemarkType", SqlDbType.VarChar);
                    paramsToStore[11].Value = RemarkType;

                    paramsToStore[12] = new SqlParameter("@DN_NO", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.DN_NO;

                    paramsToStore[13] = new SqlParameter("@DN_Dt", SqlDbType.VarChar);
                    paramsToStore[13].Value = row.DN_Dt;

                    paramsToStore[14] = new SqlParameter("@Voucher_No", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.Voucher_No;

                    paramsToStore[15] = new SqlParameter("@Voucher_Dt", SqlDbType.VarChar);
                    paramsToStore[15].Value = row.Voucher_Dt;

                    paramsToStore[16] = new SqlParameter("@CompNo", SqlDbType.VarChar);
                    paramsToStore[16].Value = row.CompNo;

                    paramsToStore[17] = new SqlParameter("@TC", SqlDbType.VarChar);
                    paramsToStore[17].Value = row.TC;

                    paramsToStore[18] = new SqlParameter("@DN_User", SqlDbType.VarChar);
                    paramsToStore[18].Value = HttpContext.Current.Session["LoginName"].ToString();

                    paramsToStore[19] = new SqlParameter("@Debit_Raise", SqlDbType.VarChar);
                    paramsToStore[19].Value = row.Debit_Raise;

                    SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Sp_SaveShippedReamrk", paramsToStore).ToString();


                    //SqlParameter[] paramsToStore = new SqlParameter[10];

                    //paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.VarChar);
                    //paramsToStore[0].Value = row.KeyNo;

                    //paramsToStore[1] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                    //paramsToStore[1].Value = row.Style;

                    //paramsToStore[2] = new SqlParameter("@Description", SqlDbType.VarChar);
                    //paramsToStore[2].Value = row.desc;

                    //paramsToStore[3] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                    //paramsToStore[3].Value = row.fabric;

                    //paramsToStore[4] = new SqlParameter("@Print", SqlDbType.VarChar);
                    //paramsToStore[4].Value = row.Print;

                    //paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                    //paramsToStore[5].Value = row.Colour;

                    //paramsToStore[6] = new SqlParameter("@Quality", SqlDbType.VarChar);
                    //paramsToStore[6].Value = row.Quality;

                    //paramsToStore[7] = new SqlParameter("@Fab_Acc_Process", SqlDbType.VarChar);
                    //paramsToStore[7].Value = row.Process;

                    //paramsToStore[8] = new SqlParameter("@Style_Fab_ID", SqlDbType.VarChar);
                    //paramsToStore[8].Value = row.Style_Fab_ID;

                    //paramsToStore[9] = new SqlParameter("@GM_Remarks", SqlDbType.VarChar);
                    //paramsToStore[9].Value = row.Remark;

                    //SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Sp_StyleFabricRemark", paramsToStore).ToString();

                }

                if (GridJdata.Length > 0)
                {
                    trans.Commit();
                    conn.Close();
                    return "1";
                }

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }
        return "0";
    }
    #endregion
    #region "CommonClass"
    public class CommonClass
    {

        public string KeyNo { get; set; }
        public string Style { get; set; }
        public string fabric { get; set; }
        public string Colour { get; set; }
        public string Print { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string Style_Fab_ID { get; set; }
        public string desc { get; set; }
        public string Remark { get; set; }
        public string FabricRemark { get; set; }
        public string ShipmentRemark { get; set; }
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string DebitAmt { get; set; }
        public string Debit_Flag { get; set; }
        public string DebitParty { get; set; }

        public string DN_NO { get; set; }
        public string DN_Dt { get; set; }
        public string Voucher_No { get; set; }
        public string Voucher_Dt { get; set; }
        public string CompNo { get; set; }
        public string TC { get; set; }
        public string Debit_Raise { get; set; }
    }
    #endregion

    #region Bind:Debit Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindDebitParty(string KeyNo)
    {

        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";

            strbind = "  Select Id DataId,NAME DataValue from PTY_MT Where Id in(";
            strbind += "  Select distinct vendor from Grn_Fab where Key_Number in(select item from dbo.Split('" + KeyNo + "',','))";
            strbind += "  Union ";
            strbind += "  Select distinct vendor from Grn_Acc where Key_Number in(select item from dbo.Split('" + KeyNo + "',','))";
            strbind += " Union ";
            strbind += " Select distinct party from Production where keyNo in(select item from dbo.Split('" + KeyNo + "',','))";
            strbind += " ) and isnull(UnitInHouse,0)=0  Order BY 2";

            //strbind = " SELECT  Distinct P.ID DataId, P.NAME DataValue ";
            //strbind += " From PTY_MT                   P ";
            //strbind += " Left join pty_mt_type   T On P.ID = t.Pty_mtID ";
            //strbind += " Left Join JobberPro         J On P.ID = j.Ptyname ";
            //strbind += " Where (T.Type = 'Fabric Supplier' Or ( t.Type = 'Jobber' And J.JobType = 'Dyer/Printers')) And p.Type <> 'NOT IN USE' ";
            //strbind += " ORDER BY 2 ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CommonClass user = new CommonClass();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
}