using DataAccess;
using GIMS.Models;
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

public partial class ExportOrder_UpDation_ShippedRemarksUpdation_VarianceRemark : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = "";
        var RemarkType = "0";
        var Avg_type = "CUT";
        if (Request.QueryString["Avg_type"] != null)
            Avg_type = Request.QueryString["Avg_type"].ToString();
        string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();

        if ((Session["LoginName"] == null) || (Session["CookieConnection"] == null) || (Session["UserProfile"] == null) || (Session["UID"] == null))
        {
            //  Session.Abandon();
            if (Session["CompanyName"] == null)
            {
                string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                Session["RedirectURL"] = "/" + Request.RawUrl.ToString();
                Response.Redirect("/LoginNew.aspx");
            }
            Response.Redirect("http://" + defaultPort + "/Default.aspx");
        }

        if (Request.QueryString["KeyNo"] != null)
        {
            //  RemarkType = Request.QueryString["RemarkType"].ToString();
            KeyNo = Request.QueryString["KeyNo"].ToString();

            var StyleID = "";
            var Fab_Acc_ID = "";
            if (Request.QueryString["StyleID"] != null)
                StyleID = Request.QueryString["StyleID"].ToString();
            if (Request.QueryString["Fab_Acc_ID"] != null)
                Fab_Acc_ID = Request.QueryString["Fab_Acc_ID"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + KeyNo + "','" + RemarkType + "','" + StyleID + "','" + Fab_Acc_ID + "','" + Avg_type + "');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Not Found');", true);
        }
    }
    #region "Bind" "Details"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindShipDetails(string KeyNo, string DDate, string RemarkType, string StyleID, string Fab_Acc_ID,string Avg_type)
    {
        StringBuilder Ret = new StringBuilder();
        string strget = " [Sp_Cutting_Bom_FF_Avg] '" + KeyNo + "'  ";
        strget += "  Select U.LOGIN ProdMerchant,B.Alias Buyer,S.STYLENO,EO.Key_number,EOD.STYLE StyleID,sum(EOD.QUANTITY) QUANTITY ";
        strget += " 	,Case when Min(SSD.FIRST_DELIVERY_DATE) = Max(SSD.FIRST_DELIVERY_DATE)  ";
        strget += " 		then CONVERT(varchar,Min(SSD.FIRST_DELIVERY_DATE),106)";
        strget += " 		else CONVERT(varchar,Min(SSD.FIRST_DELIVERY_DATE),106) + ' - ' + CONVERT(varchar,Max(SSD.FIRST_DELIVERY_DATE),106) end ExFactory";
        strget += " into #StyleDetail	";
        strget += " from EXPORT_ORDER Eo  ";
        strget += " 	Left Join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER";
        strget += " 	Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER";
        strget += " 	Left Join STYLE S on S.id =EOD.STYLE";
        strget += " 	Left join PTY_MT B on  B.Id = EO.BUYER_NAME";
        strget += " 	Left Join USER_RIGHT U on U.id = Eo.prodMerchandiser";
        strget += " Where SSD.STATUS <> 'Cancelled' and EO.Key_number = '" + KeyNo + "'  ";
        strget += " Group by U.LOGIN,B.Alias,S.STYLENO,EO.Key_number,EOD.STYLE";

        strget += " Select S.ProdMerchant,S.Buyer,S.STYLENO,S.QUANTITY,S.ExFactory,F.*,isnull(R.id,0) VC_id,R.FabricRemark,SA.Grn_Qty,SA.Po_Qty" +
            ",SA.Required_Extra_GRN,SA.Required_Extra_per_GRN,SA.Required_Extra_PO,SA.Required_Extra_per_PO" +
            ",SA.PP_Required_Extra_GRN,SA.PP_Required_Extra_per_GRN,SA.PP_Required_Extra_PO,SA.PP_Required_Extra_per_PO" +
            ",R.Mail_Priority, round(case when SA.Po_Qty > 0 then SA.Total_GRn_Qty*100/SA.Po_Qty else 0 end,2) Grn_Per,isnull(R.Extra_Cut_Per,0) Extra_Cut_Per ";
        strget += " from ol_StyleFinalAvg F  ";
        strget += "     Left Join #StyleDetail S on S.Key_number = F.Key_number and S.StyleID = F.StyleID ";
        strget += "     Left Join Ol_VarianceCutting_Remark R  on R.Key_number = F.Key_number  ";
        strget += "         and R.matType = F.matType and isnull(R.Fab_ID,0) = isnull(F.Fab_ID,0)  and isnull(R.Prn_ID,0) = isnull(F.Prn_ID,0) ";
        strget += "         and isnull(R.Clr_ID,0) = isnull(F.Clr_ID ,0)and isnull(R.Qul_ID,0) = isnull(F.Qul_ID,0) and isnull(R.Acc_ID,0) = isnull(F.Acc_ID,0) ";
        strget += "         and isnull(R.Typ_ID,0) = isnull(F.Typ_ID,0) and isnull(R.Siz_ID,0) = isnull(F.Siz_ID,0) and R.Process = F.Process ";
        strget += "         and R.Fabric_type = F.Fabric_type  and R.StyleID = F.StyleID   and isnull(R.Avg_type,'') = '" + Avg_type + "' ";
        strget += "     Left Join Ol_StyleAvg SA  on SA.Key_number = F.Key_number  ";
        strget += "          and isnull(SA.Fabric,0) = isnull(F.Fab_ID,0)  and isnull(SA.[Print],0) = isnull(F.Prn_ID,0) ";
        strget += "         and isnull(SA.Colour,0) = isnull(F.Clr_ID ,0)and isnull(SA.Quality,0) = isnull(F.Qul_ID,0)  ";
        strget += "         and SA.Fabric_type = F.Fabric_type  and SA.StyleID = F.StyleID  and SA.Style_Fab_ID = F.Fab_Acc_ID  ";

        strget += "     Where F.Key_number = '" + KeyNo + "' " ;
        if (StyleID != "")
            strget += "       and F.StyleID = '" + StyleID + "' ";

        if (Fab_Acc_ID != "")
            strget += "       and F.Fab_Acc_ID = '" + Fab_Acc_ID + "' ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        //Ret.Append("<table id='tblMain' style='border-collapse: collapse; margin-left: 0px;width:100%; font: 12px/21px 'HelveticaNeue','Helvetica Neue',Helvetica,Arial,sans-serif;' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e' border='1' >");
        Ret.Append(" <table id='tblMain' border=1 cellpadding=3 width=100% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");

        Ret.Append("<thead><tr style='background-color: #c0c0c0;font-weight:bold;font-size:12px; border-bottom: solid 1px #000000;height:25px;'>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Merchant</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Buyer</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Style No</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Key number</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Order Qty</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Fabric Details <br/>Delivery Date</th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Type</th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'> </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Sample </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>FIT </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>PP </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>CUT </th>");
        Ret.Append("<th style='text-align:right;padding-left:2px;'>Extra CUT% </th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Remark </th>");
        Ret.Append("<th style='text-align:left;padding-left:2px;'>Mail Priority</th>");
        Ret.Append("</tr></thead><tbody>");

        int Cnt = 0;
        foreach (DataRow dtrow in dt.Rows)
        {
            Cnt++;
            Ret.Append("<tr>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["ProdMerchant"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["Buyer"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["STYLENO"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["Key_number"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-right:2px;' rowspan='5' >" + dtrow["QUANTITY"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["Fabric"].ToString() + " <br/>" + dtrow["Print"].ToString()
                + "<br/> " + dtrow["Colour"].ToString() + " <br/>" + dtrow["Quality"].ToString() + "<br/> " + dtrow["Process"].ToString()
                + "<br/><br/>  " + dtrow["ExFactory"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' rowspan='5' >" + dtrow["Fabric_Type"].ToString() + "</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >Width</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["width"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Fit_width"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["PP_width"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["FA_width"].ToString() + "</td>");

            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;'  rowspan='5' >");            
            Ret.Append("<input id='txtExtra_Cut_Per-" + Cnt + "' type='text' style='width: 50px;text-align: right;' onkeypress='return restrictInput(this, event, integerOnly);' value='" + dtrow ["Extra_Cut_Per"].ToString() +"' />"); 
            Ret.Append("</td>");

            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;'  rowspan='5' >");

            var dis = "";
            if (dtrow["FabricRemark"].ToString() == "")
            {
                if (Avg_type == "CUT")
                {
                    if (CommonModule.ConvertStringToFloat(dtrow["Grn_Qty"].ToString()) != 0 && CommonModule.ConvertStringToFloat(dtrow["Grn_Per"].ToString()) > 50)
                    {
                        dis = Math.Round(CommonModule.ConvertStringToFloat(dtrow["Required_Extra_GRN"].ToString()), 0) >= 0 ? ("   To be Excess by " + dtrow["Required_Extra_GRN"].ToString() + " (" + dtrow["Required_Extra_per_GRN"].ToString() + "%) as per CUT Avg. based on Inhouse Fabric  ") : (" <span style='color:red'> To be Short by " + dtrow["Required_Extra_GRN"].ToString() + " (" + dtrow["Required_Extra_per_GRN"].ToString() + "%) as per CUT Avg. based on Inhouse Fabric </span> ");
                    }
                    if (CommonModule.ConvertStringToFloat(dtrow["Po_Qty"].ToString()) > CommonModule.ConvertStringToFloat(dtrow["Grn_Qty"].ToString()))//Row["ShippedStatus_EOD"].ToString()
                        dis += Math.Round(CommonModule.ConvertStringToFloat(dtrow["Required_Extra_PO"].ToString()), 0) >= 0 ? ("  To be Excess by " + dtrow["Required_Extra_PO"].ToString() + " (" + dtrow["Required_Extra_per_PO"].ToString() + "%) as per CUT Avg. based on Purchase Order ") : (" <span style='color:red'>  To be Short by " + dtrow["Required_Extra_PO"].ToString() + " (" + dtrow["Required_Extra_per_PO"].ToString() + "%) as per CUT Avg. based on Purchase Order  </span> ");
                }
                else if (Avg_type == "PP")
                {
                    if (CommonModule.ConvertStringToFloat(dtrow["Grn_Qty"].ToString()) != 0 && CommonModule.ConvertStringToFloat(dtrow["Grn_Per"].ToString()) > 50)
                    {
                        dis = Math.Round(CommonModule.ConvertStringToFloat(dtrow["PP_Required_Extra_GRN"].ToString()), 0) >= 0 ? ("   To be Excess by " + dtrow["PP_Required_Extra_GRN"].ToString() + " (" + dtrow["PP_Required_Extra_per_GRN"].ToString() + "%) as per PP Avg. based on Inhouse Fabric  ") : (" <span style='color:red'> To be Short by " + dtrow["PP_Required_Extra_GRN"].ToString() + " (" + dtrow["PP_Required_Extra_per_GRN"].ToString() + "%) as per PP Avg. based on Inhouse Fabric </span> ");
                    }
                    if (CommonModule.ConvertStringToFloat(dtrow["Po_Qty"].ToString()) > CommonModule.ConvertStringToFloat(dtrow["Grn_Qty"].ToString()))//Row["ShippedStatus_EOD"].ToString()
                        dis += Math.Round(CommonModule.ConvertStringToFloat(dtrow["PP_Required_Extra_PO"].ToString()), 0) >= 0 ? ("  To be Excess by " + dtrow["PP_Required_Extra_PO"].ToString() + " (" + dtrow["PP_Required_Extra_per_PO"].ToString() + "%) as per PP Avg. based on Purchase Order ") : (" <span style='color:red'>  To be Short by " + dtrow["Required_Extra_PO"].ToString() + " (" + dtrow["Required_Extra_per_PO"].ToString() + "%) as per PP Avg. based on Purchase Order  </span> ");
                }
            }
            else
            {
                dis = dtrow["FabricRemark"].ToString();
            }

            Ret.Append("<textarea id='txtFabricRemark-" + Cnt + "' cols='28' rows='5' class='csremark' style='resize: none' title='' >" + dis + "</textarea>");
            Ret.Append("<input id='hdKeyNo-" + Cnt + "' type='hidden' value='" + dtrow["Key_number"].ToString() + "' /> ");
            Ret.Append("<input id='hdMatType-" + Cnt + "' type='hidden' value='" + dtrow["matType"].ToString() + "' /> ");
            Ret.Append("<input id='hdFab_ID-" + Cnt + "' type='hidden' value='" + dtrow["Fab_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdPrn_ID-" + Cnt + "' type='hidden' value='" + dtrow["Prn_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdClr_ID-" + Cnt + "' type='hidden' value='" + dtrow["Clr_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdQul_ID-" + Cnt + "' type='hidden' value='" + dtrow["Qul_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdAcc_ID-" + Cnt + "' type='hidden' value='" + dtrow["Acc_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdTyp_ID-" + Cnt + "' type='hidden' value='" + dtrow["Typ_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdSiz_ID-" + Cnt + "' type='hidden' value='" + dtrow["Siz_ID"].ToString() + "' /> ");
            Ret.Append("<input id='hdProcess-" + Cnt + "' type='hidden' value='" + dtrow["Process"].ToString() + "' /> ");
            Ret.Append("<input id='hdFabric_type-" + Cnt + "' type='hidden' value='" + dtrow["Fabric_type"].ToString() + "' /> ");
            Ret.Append("<input id='hdStyleID-" + Cnt + "' type='hidden' value='" + dtrow["StyleID"].ToString() + "' /> ");
            Ret.Append("<input id='hdFab_Acc_Id-" + Cnt + "' type='hidden' value='" + dtrow["Fab_Acc_Id"].ToString() + "' /> ");
            Ret.Append("<input id='hdVC_id-" + Cnt + "' type='hidden' value='" + dtrow["VC_id"].ToString() + "' /> ");
            Ret.Append("</td>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;'  rowspan='5' >");
            //            Ret.Append("<select id='ddlMail_Priority-" + Cnt + "' ><option value='0'>No Mail</option><option value='1'> Low</option><option  value='2' selected> Medium</option><option  value='3'> High</option></select>");
            Ret.Append("<select id='ddlMail_Priority-" + Cnt + "' >");

            Ret.Append("<option value='0' " + (dtrow["VC_id"].ToString() == "0" ? "selected" : "") + " >No Mail</option> ");
            Ret.Append("<option value='1' " + (dtrow["VC_id"].ToString() == "1" ? "selected" : "") + " > Send mail </option>");
            Ret.Append("<option value='3'  " + (dtrow["VC_id"].ToString() == "3" ? "selected" : "") + " > To Costing </option> ");
            Ret.Append("</select>");
            Ret.Append("</td>");
            Ret.Append("</tr>");

            Ret.Append("<tr>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >AVG. (MTR)</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Cutting_avg"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Fit_AVG"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Revised_Cutting_Avg"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Final_AVg"].ToString() + "</td>");
            Ret.Append("</tr>");


            Ret.Append("<tr>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >Layer/Wastage (%)</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Lyr_Wastage"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["FIT_Wastage"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["PP_Wastage"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["FF_Cut_Wastage"].ToString() + "</td>");
            Ret.Append("</tr>");


            Ret.Append("<tr>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >CPL/Shr (%)</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["CPL_Wastage"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["FIT_CPL_Per"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["PP_CPL_Per"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["FF_CPL_Wastage"].ToString() + "</td>");
            Ret.Append("</tr>");


            Ret.Append("<tr style='background-color: lightgray;'>");
            Ret.Append("<td style='text-align:left;font-size:12px;padding-left:2px;' >Total (MTR)</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Final_Cutting_avg"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Final_FIT_Avg"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Final_PP_Avg"].ToString() + "</td>");
            Ret.Append("<td style='text-align:right;font-size:12px;padding-left:2px;' >" + dtrow["Final_Avg_Total"].ToString() + "</td>");
            Ret.Append("</tr>");

        }
        Ret.Append("</tbody></table>");
        return Ret.ToString();
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string Save(CommonClass[] GridJdata)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;

        ip = addr[1].ToString();
        General objG = new General();
        //string User = HttpContext.Current.Session["LoginName"].ToString();

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (CommonClass row in GridJdata.ToList())
                {
                    string str = " Select id from Ol_VarianceCutting_Remark where Key_number = '" + row.hdKeyNo + "' and matType ='" + row.hdMatType + "' ";
                    str += " and Fab_ID " + (row.hdFab_ID == "" ? "is null" : "=" + row.hdFab_ID) + " and Prn_ID " + (row.hdPrn_ID == "" ? "is null" : "=" + row.hdPrn_ID) + "";
                    str += " and Clr_ID " + (row.hdClr_ID == "" ? "is null" : "=" + row.hdClr_ID) + " and Qul_ID " + (row.hdQul_ID == "" ? "is null" : "=" + row.hdQul_ID) + " ";
                    str += " and Acc_ID " + (row.hdAcc_ID == "" ? "is null" : "=" + row.hdAcc_ID) + "  and Typ_ID " + (row.hdTyp_ID == "" ? "is null" : "=" + row.hdTyp_ID) + "  and Siz_ID " + (row.hdSiz_ID == "" ? "is null" : "=" + row.hdSiz_ID) + "  and Process ='" + row.hdProcess + "' ";
                    str += " and Fabric_type ='" + row.hdFabric_type + "'  and StyleID ='" + row.hdStyleID + "'   and Fab_Acc_Id ='" + row.hdFab_Acc_Id + "' and Avg_type ='" + row.Avg_type + "' ";
                    DataTable dt = SqlHelper.ExecuteDataset(trans, CommandType.Text, str).Tables[0];

                    if (dt.Rows.Count > 0)
                    {
                        str = "update Ol_VarianceCutting_Remark Set  FabricRemark='" + row.txtFabricRemark + "',Extra_Cut_Per='" + row.Extra_Cut_Per + "',UpdateBy='" + objG.GetUser() + "',UpdateDt=Getdate(),UpdateType=1,Mail_Priority=" + row.Mail_Priority + " where id =  " + dt.Rows[0][0].ToString();
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                    }
                    else
                    {
                        str = " insert into Ol_VarianceCutting_Remark(Key_number,matType,Fab_ID,Prn_ID,Clr_ID,Qul_ID,Acc_ID,Typ_ID,Siz_ID,Process,Fabric_type,StyleID,FabricRemark,UpdateBy,UpdateDt,UpdateType,Fab_Acc_Id,Mail_Priority,Avg_type,Extra_Cut_Per) ";
                        str += " values('" + row.hdKeyNo + "','" + row.hdMatType + "',";
                        str += "" + (row.hdFab_ID == "" ? "null" : row.hdFab_ID) + "," + (row.hdPrn_ID == "" ? "null" : row.hdPrn_ID) + "," + (row.hdClr_ID == "" ? "null" : row.hdClr_ID) + "," + (row.hdQul_ID == "" ? "null" : row.hdQul_ID) + ",";
                        str += "" + (row.hdAcc_ID == "" ? "null" : row.hdAcc_ID) + "," + (row.hdTyp_ID == "" ? "null" : row.hdTyp_ID) + ",'" + (row.hdSiz_ID == "" ? "null" : row.hdSiz_ID) + "','" + row.hdProcess + "',";
                        str += "'" + row.hdFabric_type + "','" + (row.hdStyleID == "" ? "null" : row.hdStyleID) + "','" + row.txtFabricRemark + "','" + objG.GetUser() + "',Getdate(),1,'" + row.hdFab_Acc_Id + "','" + row.Mail_Priority + "','" + row.Avg_type + "','" + row.Extra_Cut_Per + "')";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                    }

                    if (row.Mail_Priority != "0")
                    {
                        if (row.Avg_type.ToUpper() == "CUT")
                        {
                            if (row.hdMatType == "A")
                            {
                                str = " update Style_Accessory Set LLock=1,LLock_DTTM=getdate(),LLock_User='" + objG.GetUser() + "' where id = " + row.hdFab_Acc_Id;
                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                            }
                            else if (row.hdMatType == "F")
                            {
                                str = " update Style_fabric Set LLock=1,LLock_DTTM=getdate(),LLock_User='" + objG.GetUser() + "' where id = " + row.hdFab_Acc_Id;
                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                            }
                        }
                        else if (row.Avg_type.ToUpper() == "PP")
                        {
                            if (row.hdMatType == "A")
                            {
                                str = " update Style_Accessory Set PLock=1,PLock_DTTM=getdate(),PLock_User='" + objG.GetUser() + "' where id = " + row.hdFab_Acc_Id;
                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                            }
                            else if (row.hdMatType == "F")
                            {
                                str = " update Style_fabric Set PLock=1,PLock_DTTM=getdate(),PLock_User='" + objG.GetUser() + "' where id = " + row.hdFab_Acc_Id;
                                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                            }
                        }
                    }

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

        public string hdKeyNo { get; set; }
        public string hdMatType { get; set; }
        public string hdFab_ID { get; set; }
        public string hdPrn_ID { get; set; }
        public string hdClr_ID { get; set; }
        public string hdQul_ID { get; set; }
        public string hdAcc_ID { get; set; }
        public string hdTyp_ID { get; set; }
        public string hdSiz_ID { get; set; }
        public string hdVC_id { get; set; }
        public string hdProcess { get; set; }
        public string hdFabric_type { get; set; }
        public string hdStyleID { get; set; }
        public string txtFabricRemark { get; set; }
        public string hdFab_Acc_Id { get; set; }
        public string Mail_Priority { get; set; }
        public string Avg_type { get; set; }
        public string Extra_Cut_Per { get; set; }

    }
    #endregion

    //#region Bind:Debit Party
    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static CommonClass[] BindDebitParty(string KeyNo)
    //{

    //    DataTable dt = new DataTable();
    //    List<CommonClass> details = new List<CommonClass>();

    //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
    //    {
    //        string strbind = "";

    //        strbind = "  Select Id DataId,NAME DataValue from PTY_MT Where Id in(";
    //        strbind += "  Select distinct vendor from Grn_Fab where Key_Number in(select item from dbo.Split('" + KeyNo + "',','))";
    //        strbind += "  Union ";
    //        strbind += "  Select distinct vendor from Grn_Acc where Key_Number in(select item from dbo.Split('" + KeyNo + "',','))";
    //        strbind += " Union ";
    //        strbind += " Select distinct party from Production where keyNo in(select item from dbo.Split('" + KeyNo + "',','))";
    //        strbind += " ) and isnull(UnitInHouse,0)=0  Order BY 2";

    //        //strbind = " SELECT  Distinct P.ID DataId, P.NAME DataValue ";
    //        //strbind += " From PTY_MT                   P ";
    //        //strbind += " Left join pty_mt_type   T On P.ID = t.Pty_mtID ";
    //        //strbind += " Left Join JobberPro         J On P.ID = j.Ptyname ";
    //        //strbind += " Where (T.Type = 'Fabric Supplier' Or ( t.Type = 'Jobber' And J.JobType = 'Dyer/Printers')) And p.Type <> 'NOT IN USE' ";
    //        //strbind += " ORDER BY 2 ";

    //        using (SqlCommand cmd = new SqlCommand(strbind, con))
    //        {
    //            con.Open();
    //            SqlDataAdapter da = new SqlDataAdapter(cmd);
    //            da.Fill(dt);
    //            foreach (DataRow dtrow in dt.Rows)
    //            {
    //                CommonClass user = new CommonClass();
    //                user.DataId = dtrow["DataId"].ToString();
    //                user.DataValue = dtrow["DataValue"].ToString();
    //                details.Add(user);
    //            }
    //        }
    //    }
    //    return details.ToArray();
    //}

    //#endregion
}