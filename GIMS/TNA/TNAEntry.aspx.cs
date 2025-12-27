using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using DataAccess;
using System.Globalization;
using System.Web.Services;
using System.Web.Script.Services;
using EntityClass;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Text;

public partial class TNA_TNAEntry : System.Web.UI.Page
{
    #region Load Event
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Compcode = string.Empty;
            string UserGroupPremises = string.Empty;
            string UserProfile = string.Empty;
            string LoginName = string.Empty;
            Compcode = Session["CookieConnection"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
            UserProfile = Session["UserProfile"].ToString().ToUpper();
            LoginName = Session["LoginName"].ToString();
            string KeyNo = Request.QueryString["KeyNo"].ToString();//"16-3165";//"16-3165";// "16-5881";//
            string LoginID = Session["UID"].ToString();

            string Style = Request.QueryString["Style"].ToString();


            string Flat = "";
            if (Request.QueryString["Flat"] != null)
                Flat = Request.QueryString["Flat"].ToString();

            string CurrentDate = DateTime.Now.ToString("dd-MM-yyyy");
            DataTable dt = new DataTable();
            int ClearCompletionDate = 0;
            int ClearExpectedDate = 0;

            dt = WService.GetPermissions("TNA UPDATION", Session["LoginName"].ToString());
            DataView Dv = dt.DefaultView;
            DataView Dv1 = dt.DefaultView;

            Dv.RowFilter = "PermissionName = 'CLEAR COMPLETION DT' ";
            if (Dv.Count > 0)
                ClearCompletionDate = 1;

            Dv1.RowFilter = " PermissionName = 'CLEAR EXPECTED DT' ";
            if (Dv1.Count > 0)
                ClearExpectedDate = 1;

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + UserGroupPremises + "','" + UserProfile + "','" + LoginName + "','" + KeyNo + "','" + LoginID + "','" + Flat + "','" + CurrentDate + "','" + ClearCompletionDate + "','" + ClearExpectedDate +
                "','" + Style + "');", true);

            // ((HiddenField)Order_Detail_TNA1.FindControl("HKey_Number")).Value = "16-3096";
        }
    }
    #endregion
    #region Bind Status
    public static string BindStatus(string rowid, string Selected, int ActId, string css, string DependAct)
    {
        //480 ---DOCKET \ PROD FILE H/O 824--PCD DATE
        //if ((Selected != "Not Started" && Selected != "") || ActId == 480 || ActId == 824)
        //    css = "disabled ='disabled'";

        if ((Selected == "Complete") || ActId == 480 || ActId == 824 )
            css = "disabled ='disabled'";
        else
            css = "";
        string DependAct_Css = "";
        if (DependAct == "1")
            DependAct_Css = "disabled ='disabled'";

        StringBuilder ddlString = new StringBuilder();
        ddlString.Append(" <select id='ddlComplete-" + rowid + "' style='font-size:X-small;' " + css + " onchange='StatusChange(this," + rowid + ",\"" + Selected + "\")' >");
        if (Selected == "Complete")
            ddlString.Append(" <option value ='Complete' selected ='selected' " + DependAct_Css + " >Complete</option> ");
        else
            ddlString.Append(" <option value ='Complete'  " + DependAct_Css + " >Complete</option> ");

        if (Selected == "Not Started" || Selected == "")
            ddlString.Append(" <option value ='Not Started' selected ='selected'>Not Started</option> ");
        else
            ddlString.Append(" <option value ='Not Started' >Not Started</option> ");

        if (Selected == "N/A")
            ddlString.Append(" <option value ='N/A' selected ='selected'>N/A</option> ");
        else
            ddlString.Append(" <option value ='N/A'>N/A</option> ");

        ddlString.Append(" </select> ");
        return ddlString.ToString();

    }
    #endregion
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Key_Number, string userName, string Screen, string Flat, string Style)
    {
        Globle Gobj = new Globle();
        CultureInfo ci = new CultureInfo("en-GB");
        //string strBuyerOrder = "";
        DataTable ds = new DataTable();

        string strQuery = "SP_TNA_Colordata '" + Key_Number + "','" + Style + "'";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strQuery).Tables[0];

        StringBuilder strBuyerOrder = new StringBuilder();

        strBuyerOrder.Append("<div id='DvStyleDet'> ");
        strBuyerOrder.Append("<table border='1'  width='100%'  cellspacing='3' cellpadding='3'  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
        strBuyerOrder.Append("<tr>");
        strBuyerOrder.Append("<td style='width:435px' Rowspan='" + (ds.Rows.Count + 1) + "'></td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;border-left:2px solid black;width:179px'>Colour</td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;border-right:2px solid;width:179px'>Qty</td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;'>Po Number</td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;'>Ex-Factory Dt.</td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;'>Mode</td>");
        strBuyerOrder.Append("<td style='background-color: #dfeffc;'>Qty</td>");
        strBuyerOrder.Append("</tr> ");

        for (int i = 0; i < ds.Rows.Count; i++)
        {
            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>" + ds.Rows[i]["PrintColour"] + "</td>");
            strBuyerOrder.Append("<td Style='border-right:2px solid'>" + ds.Rows[i]["Quantity"] + "</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[i]["PoNumber"] + "</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[i]["ExfactDt"] + "</td>");

            if (ds.Rows[i]["First_Mode"].ToString().ToLower().Equals("air"))
                strBuyerOrder.Append("<td Style='color:red;font-weight:bold;background-color:silver;font-size:12px'>" + ds.Rows[i]["First_Mode"] + "</td>");
            else
                strBuyerOrder.Append("<td>" + ds.Rows[i]["First_Mode"] + "</td>");

            strBuyerOrder.Append("<td>" + ds.Rows[i]["PoQty"] + "</td>");
            strBuyerOrder.Append("</tr>");
        }
        strBuyerOrder.Append("</table>  ");

        ds = GetBOMDtls(Key_Number, Style);
        if (ds.Rows.Count > 0)
        {

            strBuyerOrder.Append("<table border='1'  width='100%'  cellspacing='5' cellpadding='5'  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td style='width:220px'>Style </td>");

            if (ds.Rows[0]["STYLENO"].ToString() == ds.Rows[0]["FR_StyleNO"].ToString())
                strBuyerOrder.Append("<td style='width:200px' ><Label id='StyleNo'> " + ds.Rows[0]["STYLENO"].ToString() + "</Label></td>");
            else
                strBuyerOrder.Append("<td style='width:200px' ><Label id='StyleNo'> " + ds.Rows[0]["STYLENO"].ToString() + " (" + ds.Rows[0]["FR_StyleNO"].ToString() + ") </Label></td>");

            strBuyerOrder.Append("<td style='width:175px;border-left:2px solid black' > Qty </td>");



            strBuyerOrder.Append("<td style='width:175px' >" + ds.Rows[0]["StyleQty"].ToString() + " PCS</td>");

            string strMaterial = "SELECT Fabric,  isnull([Print],'') +''+isnull(Colour,'')   AS Color FROM Vw_EOD_FPCQ_Style";
            strMaterial += " WHERE key_number = '" + Key_Number + "' and  Style='" + Style + "'   Order By Lin";

            DataTable dsmat = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strMaterial).Tables[0];

            strBuyerOrder.Append("<td Rowspan=11 style='border-left:2px solid black' >");
            strBuyerOrder.Append("<table width='100%' cellspacing='2' cellpadding='2' style='margin-top: -38px;'> <tr><td align='center'>");
            if (ds.Rows[0]["SpecSheetID"].ToString() != "")
            {
                strBuyerOrder.Append("<img class='MousOverImage' id='img1-1' src='/ShippedOrders/Report/UnShippedOrders_StyleWise/ImageHander.ashx?");
                strBuyerOrder.Append("ImgID=" + ds.Rows[0]["SpecSheetID"].ToString() + "' ");
            }
            else
            {
                strBuyerOrder.Append("<img class='MousOverImage' id='img1-1' src='/images/NoImageAvailable.jpg'");
            }


            strBuyerOrder.Append(" style='width:120px;height:100px'/> </td>");
            strBuyerOrder.Append("</tr>");
            strBuyerOrder.Append("<tr><td>");
            strBuyerOrder.Append("<table border='1'  width='100%'  cellspacing='0' cellpadding='0'  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");

            strBuyerOrder.Append("<tr style='background-color:Silver;border-color:White;'>");
            strBuyerOrder.Append("<th style='width:60%; '>Fabric</th>");
            strBuyerOrder.Append("<th style='width:40%;'>Print/Color</th>");
            strBuyerOrder.Append("</tr>");

            for (int m = 0; m < dsmat.Rows.Count; m++)
            {
                strBuyerOrder.Append("<tr>");
                strBuyerOrder.Append("<td style='width:60%;'>" + dsmat.Rows[m]["Fabric"].ToString() + "</td>");
                strBuyerOrder.Append("<td style='width:40%;'>" + dsmat.Rows[m]["Color"].ToString() + "</td>");
                strBuyerOrder.Append("</tr>");
            }
            strBuyerOrder.Append("</table>");
            strBuyerOrder.Append("</td></tr>");
            strBuyerOrder.Append("</table></td></tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Description</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["long_description"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Season</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["season"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Key Number</td>");
            strBuyerOrder.Append("<td>" + Key_Number + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Age group</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["AGDesc"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Buyer</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["Buyer_Name"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Brand</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["brand"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Fabric</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["FABRIC"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Quality</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["QUALITY"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            string approx = "";
            if (ds.Rows[0]["Approx"].ToString().Trim() == "0")
            {
                approx = "Cnfmd.";
            }
            else if (ds.Rows[0]["Approx"].ToString().Trim() == "1")
            {
                approx = "Approx";
            }

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Order Confirmed</td>");
            strBuyerOrder.Append("<td> " + ds.Rows[0]["ORDER_DATE1"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Avg. Rate</td>");
            strBuyerOrder.Append("<td> " + ds.Rows[0]["Avg_Rate"].ToString() + " " + ds.Rows[0]["Currency_Type"].ToString() + "  " + approx + "</td>");
            strBuyerOrder.Append("</tr>");

            string str = "  Select cast(" + ds.Rows[0]["SMVN"].ToString() + " as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %',' Target = '+ cast(Round(Cast((((Per_MIN_Cost / FR_EFF) * 100) * " + ds.Rows[0]["SMVN"].ToString() + ")as decimal),1) as varchar(10))    from Premises  where Premises = '" + ds.Rows[0]["Premises"].ToString() + "' ";
            DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Order Confirm T&A Date</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["ORDER_DATE1"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>SMV</td>");
            strBuyerOrder.Append("<td>" + dtSMV.Rows[0][0].ToString() + " " + dtSMV.Rows[0][1].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Sampling</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["Merchant"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Delivery Date</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["ex_factory_date1"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Production</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["ProdMerchant"].ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>PCD</td>");
            strBuyerOrder.Append("<td>" + ds.Rows[0]["PCD1"].ToString() + "</td>");
            strBuyerOrder.Append("</tr>");

            //str = "Select  KeyNo,InvNo,Qty,convert(varchar(15),inv_DT,106) inv_DT,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle,convert(varchar(15),Pcd_Bulk,106) Pcd_Bulk,convert(varchar(15),Ex_Factory_Bulk,106) Ex_Factory_Bulk  from Vw_NDOC_Ship inner join  ORDERWISE on ORDERWISE.KEY_NO=Vw_NDOC_Ship.KeyNo where KeyNo = '" + Key_Number + "' group by KeyNo,InvNo,Qty, inv_DT   ,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle ,Pcd_Bulk,Ex_Factory_Bulk ";

            str = " select convert(varchar(15),Ex_Factory_Bulk,106) Ex_Factory_Bulk, convert(varchar(15),PCD_Bulk,106) PCD_Bulk  ";
            str += "  from EXPORT_ORDER_detail  where KEY_NUMBER =  '" + Key_Number + "'  and Style='" + Style + "' ";

            DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

            string Ex_Factory_Bulk = "", Pcd_Bulk = "";
            if (DTShip.Rows.Count > 0)
            {
                Ex_Factory_Bulk = DTShip.Rows[0]["Ex_Factory_Bulk"].ToString();
                Pcd_Bulk = DTShip.Rows[0]["Pcd_Bulk"].ToString();
            }

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td>Total Lead Time Avaliable</td>");
            strBuyerOrder.Append("<td>" + (Convert.ToDateTime(ds.Rows[0]["ex_factory_date"]).Subtract(Convert.ToDateTime(ds.Rows[0]["ORDER_DATE"]))).TotalDays.ToString() + "</td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>Ex-Fac Dt. For Bulk</td>");
            strBuyerOrder.Append("<td>" + Ex_Factory_Bulk + "</td>");
            strBuyerOrder.Append("</tr>");

            TimeSpan ts = new TimeSpan();
            ts = Convert.ToDateTime(ds.Rows[0]["ex_factory_date1"].ToString()) - DateTime.Now;

            strBuyerOrder.Append("<tr>");
            strBuyerOrder.Append("<td Colspan=2>" + ts.Days.ToString() + " Days Left For Shipment </td>");
            strBuyerOrder.Append("<td style='border-left:2px solid black'>PCD For Bulk</td>");
            strBuyerOrder.Append("<td>" + Pcd_Bulk + "</td>");
            strBuyerOrder.Append("</tr>");

            strBuyerOrder.Append("</table> </div> ");
        }

        DataTable dtta = new DataTable();

        string strMain = "USP_GET_T_AND_A_BuyerWise '" + DateTime.Now.AddYears(1).ToString("dd-MMM-yyyy") + "','','" + Key_Number + "','','" + Style + "'";
        dtta = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
           CommandType.Text, strMain).Tables[0];

        if (dtta.Rows.Count > 0)
        {
            string actgroup = "a";
            for (int i = 0; i < dtta.Rows.Count; i++)
            {
                #region Without Color & Print
                if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                {
                    if (i == 0)
                    {
                        strBuyerOrder.Append(" <table id='TblTNA'  style='background-color: #dfeffc;'  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'  class='cell-border tblGD' width='100%'  cellspacing='0'> ");

                        strBuyerOrder.Append("<thead> <tr >");
                        strBuyerOrder.Append("<th style='text-align:left;' ></th>");
                        strBuyerOrder.Append("<th style='text-align:left;' ></th>");
                        strBuyerOrder.Append("<th style='text-align:left;' ></th>");
                        strBuyerOrder.Append("<th style='text-align:left;'></th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px' >Target Date</th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px' >Expected Date</th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px' >Comp. Date</th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px' >Status</th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px' >Remark</th>");
                        strBuyerOrder.Append("<th style='text-align:center;'>Delayed  Days</th>");
                        strBuyerOrder.Append("<th style='text-align:right;'>Expected Delay</th>");
                        strBuyerOrder.Append("<th style='text-align:center;padding-left:10px'>Closure Remark</th>");
                        strBuyerOrder.Append("<th style='text-align:right;'></th>");
                        strBuyerOrder.Append("</tr></thead> ");
                        strBuyerOrder.Append("<tbody>");
                    }

                }

                string css = string.Empty;
                string TRcss = string.Empty;
                //   string CssAct = string.Empty;
                // if (dtta.Rows[i]["ActivityID"].ToString() == "480")
                // CssAct = "disabled ='disabled'";

                ////if (dtta.Rows[i]["StatusComplete"].ToString() != "Not Started" || dtta.Rows[i]["StatusComplete"].ToString() != "" || dtta.Rows[i]["ActivityID"].ToString() == "824" || dtta.Rows[i]["ActivityID"].ToString() == "480")
                ////{
                ////    css = "disabled ='disabled'";
                ////    TRcss = "background-color: white;";
                ////}
                ////else
                ////    TRcss = "TblRowHighlight";

                if (dtta.Rows[i]["act_name1"].ToString() == "INITIAL BULK FABRIC APPROV")
                  //  TRcss = TRcss;

                if (int.Parse(dtta.Rows[i]["PendingDays"].ToString()) > 0)
                    TRcss = "TblRowHighlightRed";
                else if (int.Parse(dtta.Rows[i]["PendingDays"].ToString()) <= 0)
                    TRcss = "TblRowHighlight";
                else
                {
                    css = "disabled ='disabled'";
                    TRcss = "";
                }



                strBuyerOrder.Append("<tr class='" + TRcss + "'><td style='width:10px'><input type='checkbox' id='ChkSelect-" + i + "'  ></td>");

                if (Flat == "1")
                {
                    if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                    {
                        DataView dv;
                        dv = dtta.AsDataView();
                        actgroup = dtta.Rows[i]["act_group"].ToString();
                        dv.RowFilter = "act_group = '" + dtta.Rows[i]["act_group"] + "'";
                        strBuyerOrder.Append("<td style='width:350px' rowspan='" + dv.Count + "'>" + dtta.Rows[i]["act_group"] + "</td>");
                    }
                }
                else
                {
                    strBuyerOrder.Append("<td style='width:350px' >" + dtta.Rows[i]["act_group"] + "</td>");
                }

                strBuyerOrder.Append("<td style='width:350px' title='Dependent Activity : " + dtta.Rows[i]["Depend_ActName"] + "'>" + dtta.Rows[i]["act_name1"] + "</td>");

                string screen = Screen;

                if (dtta.Rows[i]["Login"].ToString().Length >= 10 && int.Parse(Screen) < 1100)
                    strBuyerOrder.Append("<td style='width:180px'>" + dtta.Rows[i]["Login"].ToString().Substring(0, 10) + "");
                else
                    strBuyerOrder.Append("<td style='width:180px'>" + dtta.Rows[i]["Login"].ToString() + "");


                strBuyerOrder.Append("<input type='hidden' id='txtOrderId-" + i + "' value='" + dtta.Rows[i]["id"].ToString() + "'> </input>");
                strBuyerOrder.Append("<input type='hidden' id='txtFit_Lock-" + i + "' value='" + dtta.Rows[i]["Fit_Lock"].ToString() + "'> </input>");


                strBuyerOrder.Append("<input type='hidden' id='txtColor-" + i + "' value='" + TRcss + "'> </input>");


                strBuyerOrder.Append("<input type='hidden' id='txtActId-" + i + "' value='" + dtta.Rows[i]["ActivityID"].ToString() + "'> </input></td>");



                string TargetCss = css;
                string ExpectedCss = "";
                //if (dtta.Rows[i]["DependAct"].ToString() == "1")
                //{
                //    TargetCss = "disabled ='disabled'";
                //    css = "disabled ='disabled'";
                //}

                //DataTable DTN = CommonFunction.GetAuthorityTNA(userName, "");
                //if (DTN.Rows.Count > 0)
                //{
                //    if (DTN.Rows[0][0].ToString() == "0")
                //    {
                //        TargetCss = "disabled ='disabled'";
                //    }
                //}

                if (dtta.Rows[i]["StatusComplete"].ToString() != "Not Started" && dtta.Rows[i]["StatusComplete"].ToString() != "")
                {
                    ExpectedCss = "disabled ='disabled'";
                }
                else
                {
                    ExpectedCss = "";
                }


                strBuyerOrder.Append("<td style='width:80px'><input type='text' style='font-size:X-small;width:70px;' id='TxtTargetDate-" + i + "' ");
                strBuyerOrder.Append(" onchange='TargetDateChange(this," + i + ")'");
                strBuyerOrder.Append("  value='" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "' class='CTargetDate' " + css + " disabled ='disabled'></input>  </td>");


                strBuyerOrder.Append("<td style='width:80px'><input type='text' style='font-size:X-small;width:70px;' id='TxtDateClosure-" + i + "' ");
                strBuyerOrder.Append(" onchange='ClosureDateChange(this," + i + ")'");
                strBuyerOrder.Append("value='" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "' class='CClosureDate' " + ExpectedCss + " readonly='readonly'></input>  </td>");


                if ((dtta.Rows[i]["StatusComplete"].ToString() != "Not Started" && dtta.Rows[i]["StatusComplete"].ToString() != "") || int.Parse(dtta.Rows[i]["ActivityID"].ToString()) == 480 || int.Parse(dtta.Rows[i]["ActivityID"].ToString()) == 824  || int.Parse(dtta.Rows[i]["ActivityID"].ToString()) == 1162|| dtta.Rows[i]["DependAct"].ToString() == "1")
                    css = "disabled ='disabled'";


                strBuyerOrder.Append("<td style='width:80px'> <input type='text'  style='font-size:X-small;width:70px;' id='TxtCompleteDt-" + i + "'");
                strBuyerOrder.Append("onchange='CompDtChange(this," + i + ")' ");
                strBuyerOrder.Append(" value='" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "' class='CDateRevised'  " + css + " readonly='readonly'> </input>  </td>");

                strBuyerOrder.Append("<td style='width:100px'>" + BindStatus(i.ToString(), dtta.Rows[i]["StatusComplete"].ToString(), int.Parse(dtta.Rows[i]["ActivityID"].ToString()), css, dtta.Rows[i]["DependAct"].ToString()) + "</td> ");// dtta.Rows[i]["StatusComplete"] + "</td>";                      

                strBuyerOrder.Append("<td style='width:120px'><input type='text' style='font-size:X-small;width:95%;' id='TxtRemark-" + i + "' ");
                strBuyerOrder.Append(" onchange='RemarkChange(this," + i + ")'");
                strBuyerOrder.Append("  value='" + (Convert.ToString(dtta.Rows[i]["Remark"])) + "' Title='" + (Convert.ToString(dtta.Rows[i]["Remark"])) + "' class='CRemarks' " + css + "></input>  </td>");

                if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "" && Convert.ToString(dtta.Rows[i]["statusDateRevised"]) != "" && dtta.Rows[i]["StatusComplete"].ToString() != "N/A")
                {
                    if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                    {
                        string str = string.Empty;
                        if (dtta.Rows[i]["Ex_Closure_dt"].ToString() == "")
                            str = ((Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        else
                            str = ((Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();

                        strBuyerOrder.Append("<td style='text-align:right; width:60px;color:red'>" + (Convert.ToInt32(str) > 0 ? str : "") + "</td>");


                    }
                    else
                    {
                        string str = string.Empty;
                        if (dtta.Rows[i]["Ex_Closure_dt"].ToString() == "")
                            str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        else
                            str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                        if (Convert.ToInt32(str) < 0)
                        {
                            strBuyerOrder.Append("<td style='text-align:right; width:60px'>" + Convert.ToInt32(str) * (-1) + "</td>");
                        }
                        else
                        {
                            strBuyerOrder.Append("<td style='text-align:right; width:60px'>" + str + "</td>");
                        }
                    }
                }
                else
                {
                    strBuyerOrder.Append("<td style='text-align:right; width:60px'>&nbsp;</td>");
                }

                //Expected Delay
                if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "" && dtta.Rows[i]["StatusComplete"].ToString() != "N/A")
                {

                    string str = ((Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                    if (Convert.ToInt32(str) < 0)
                    {
                        strBuyerOrder.Append("<td style='text-align:right;width:60px'>" + Convert.ToInt32(str) * (-1) + "</td>");
                    }
                    else
                    {
                        strBuyerOrder.Append("<td style='text-align:right;width:60px'>" + str + "</td>");
                    }


                    //if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done")
                    //{
                    //    string str = ((Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                    //    strBuyerOrder.Append("<td style='text-align:right;width:100px'>" + (Convert.ToInt32(str) > 0 ? str : "") + "</td>");                      
                    //}
                    //else
                    //{
                    //    string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                    //    if (Convert.ToInt32(str) < 0)
                    //    {
                    //        strBuyerOrder.Append("<td style='text-align:right;width:100px'>" + Convert.ToInt32(str) * (-1) + "</td>");
                    //    }
                    //    else
                    //    {
                    //        strBuyerOrder.Append("<td style='text-align:right;width:100px'>" + str + "</td>");
                    //    }
                    //}
                }
                else
                {
                    strBuyerOrder.Append("<td style='text-align:right;width:60px'> &nbsp;</td>");
                }

                strBuyerOrder.Append("<td style='width:100px'><input type='text' style='font-size:X-small;width:95%;' id='TxtClosureRemark-" + i + "' ");
                strBuyerOrder.Append(" onchange='ClosureRemarkChange(this," + i + ")'");
                strBuyerOrder.Append("  value='" + (Convert.ToString(dtta.Rows[i]["ClosureRemark"])) + "' class='CClosureRemark' " + css + " ></input>  </td>");



                strBuyerOrder.Append("<td style='text-align:right;width:20px'> <img src='/images/Log.png' style='text-align:right;width:25px;height:25px' ");
                strBuyerOrder.Append("onclick='OpenLog(this," + i + "," + dtta.Rows[i]["ActivityID"].ToString() + ",\"" + dtta.Rows[i]["act_name1"].ToString() + "\")' title='Click to see log'/></td>");
                strBuyerOrder.Append("</tr>");
                #endregion
            }
            strBuyerOrder.Append(" </tbody></table>");
            return strBuyerOrder.ToString();
        }
        else
            return "";

    }
    #endregion
    #region Bind TNA log
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLog[] BindTNALog(string Compcode, string Key_Number, string ActivityId, string Style)
    {

        DataTable dt = null;
        string str = "";
        List<CLog> details = new List<CLog>();

        str = " Select PreviousStatus,CONVERT(varchar(15),TargetDate,103) TargetDate ,CONVERT(varchar(15),ReviseDate,103) ReviseDate";
        str += " , CONVERT(varchar(15),StatusReviseDate,103) StatusReviseDate, CONVERT(varchar(15),StatusRevisedOn,103) StatusRevisedOn ";
        str += " from  TBL_T_AND_A_REVISED where Activity=" + ActivityId + " and Key_Number='" + Key_Number + "' and COMPCODE='" + Compcode + "' and StyleID='" + Style + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {
            CLog LogDetail = new CLog();
            LogDetail.PreStatus = dtrow["PreviousStatus"].ToString();
            LogDetail.TargetDate = dtrow["TargetDate"].ToString();
            LogDetail.RevisedDate = dtrow["ReviseDate"].ToString();
            LogDetail.CompleteDate = dtrow["StatusReviseDate"].ToString();
            LogDetail.UpdatedDate = dtrow["StatusRevisedOn"].ToString();

            details.Add(LogDetail);
        }


        return details.ToArray();
    }

    public class CLog
    {
        public string PreStatus { get; set; }
        public string TargetDate { get; set; }
        public string RevisedDate { get; set; }
        public string CompleteDate { get; set; }
        public string UpdatedDate { get; set; }
    }

    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string Key_number, string LoginID, string Compcode, string LoginName, string Style)
    {
        int ret = 0;
        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            SqlParameter[] paramsToMain = new SqlParameter[12];

            paramsToMain[0] = new SqlParameter("@Key_number", SqlDbType.VarChar);
            paramsToMain[0].Value = Key_number;

            paramsToMain[1] = new SqlParameter("@ActivityId", SqlDbType.Int);
            paramsToMain[1].Value = Mainrow.ActivityId;

            paramsToMain[2] = new SqlParameter("@TargetDate", SqlDbType.VarChar);
            paramsToMain[2].Value = Mainrow.TargetDate;

            paramsToMain[3] = new SqlParameter("@ExclosureDate", SqlDbType.VarChar);
            paramsToMain[3].Value = Mainrow.ClosureDate;

            paramsToMain[4] = new SqlParameter("@CompleteDate", SqlDbType.VarChar);
            paramsToMain[4].Value = Mainrow.CompleteDate;

            paramsToMain[5] = new SqlParameter("@Remark", SqlDbType.VarChar);
            paramsToMain[5].Value = Mainrow.Remark;

            paramsToMain[6] = new SqlParameter("@OrderId", SqlDbType.Int);
            paramsToMain[6].Value = Mainrow.OrderId;

            paramsToMain[7] = new SqlParameter("@Status", SqlDbType.VarChar);
            paramsToMain[7].Value = Mainrow.Status;

            paramsToMain[8] = new SqlParameter("@ClosureRemark", SqlDbType.VarChar);
            paramsToMain[8].Value = Mainrow.ClosureRemark;

            paramsToMain[9] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
            paramsToMain[9].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToMain[10] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToMain[10].Value = Compcode;

            paramsToMain[11] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToMain[11].Value = LoginName;


            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPUpdateTNA", paramsToMain).ToString());

        }
        return ret.ToString();
    }

    public class CMainGrid
    {
        public string ActivityId { get; set; }
        public string TargetDate { get; set; }
        public string ClosureDate { get; set; }
        public string CompleteDate { get; set; }
        public string Remark { get; set; }
        public string OrderId { get; set; }
        public string Status { get; set; }
        public string StatusId { get; set; }
        public string ClosureRemark { get; set; }

    }
    #endregion
    #region Removeh Ex closure Date
    [WebMethod]
    public static int DeleteExCloseDate(ClearMainGrid[] GridMaindata)
    {
        int outresult = 0;
     //   int LogID;
        foreach (ClearMainGrid Mainrow in GridMaindata.ToList())
        {
            outresult = ReviseTandA(Convert.ToInt32(Mainrow.RID), Mainrow.ExpDate, Mainrow.targetDate.ToString(), "01-Jan-2014",
                Mainrow.Statusremark, Mainrow.ClosureRemark.ToUpper(), Mainrow.CurrentStatus, Mainrow.CurrentStatus, false, Mainrow.Compcode, 0);
        }
        return outresult;
    }
    #endregion
    #region Remove Complete Date
    [WebMethod]
    public static int DeleteCompltionDate(ClearMainGrid[] GridMaindata)
    {
        int outresult = 0;
       // int LogID;
        foreach (ClearMainGrid Mainrow in GridMaindata.ToList())
        {
            outresult = ReviseTandA(Convert.ToInt32(Mainrow.RID), Mainrow.ExpDate
                , Mainrow.targetDate, "01-Jan-2014", Mainrow.Statusremark, Mainrow.ClosureRemark.ToUpper(), Mainrow.CurrentStatus, Mainrow.CurrentStatus, false, Mainrow.Compcode, 1);

        }
        return outresult;
    }

    public class ClearMainGrid
    {
        public string KeyNo { get; set; }
        public string ExpDate { get; set; }
        public string CurrentStatus { get; set; }
        public string Statusremark { get; set; }
        public string completionDt { get; set; }
        public string ClosureRemark { get; set; }
        public string activId { get; set; }
        public string RID { get; set; }
        public string targetDate { get; set; }
        public string Compcode { get; set; }
        public string LoginUser { get; set; }
    }

    #region Clear Main Function
    public static int ReviseTandA(int orderWiseID, string TarGetDate, string ReviseDate, string StatusReviseDate,
       string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode, int ClearFlag)
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[19];

            paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
            paramsToStore[0].Value = orderWiseID;
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
            paramsToStore[1].Value = 0;
            paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[2].Value = 0;
            paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[3].Size = 30;
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[4].Size = 30;
            paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.VarChar);
            paramsToStore[5].Value = TarGetDate;
            paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.VarChar);
            paramsToStore[6].Value = ReviseDate;
            paramsToStore[7] = new SqlParameter("@StatusReviseDate", SqlDbType.VarChar);
            paramsToStore[7].Value = DBNull.Value;

            //if (StatusReviseDate.ToString() == "1/1/0001 12:00:00 AM")
            //    paramsToStore[7].Value = DBNull.Value;
            //else
            //    paramsToStore[7].Value = StatusReviseDate;

            paramsToStore[8] = new SqlParameter("@ActivityID", SqlDbType.Int);
            paramsToStore[8].Value = 0;
            paramsToStore[9] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
            paramsToStore[9].Size = 500;
            paramsToStore[9].Value = "";
            paramsToStore[10] = new SqlParameter("@APDReason", SqlDbType.VarChar);
            paramsToStore[10].Size = 500;
            paramsToStore[10].Value = APDReason.Replace("'", "''");
            paramsToStore[11] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
            paramsToStore[11].Size = 50;
            paramsToStore[11].Value = CurrentStatus.Replace("'", "''");
            paramsToStore[12] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
            paramsToStore[12].Size = 50;
            paramsToStore[12].Value = CurrentUpdatedStatus.Replace("'", "''");
            paramsToStore[13] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
            paramsToStore[13].Value = StatusChanged;
            paramsToStore[14] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[14].Size = 50;
            paramsToStore[14].Value = compcode.Replace("'", "''");

            paramsToStore[15] = new SqlParameter("@PageURL", SqlDbType.VarChar);
            paramsToStore[15].Value = "";// HttpContext.Current.Request.Url.ToString();

            paramsToStore[16] = new SqlParameter("@IPaddress", SqlDbType.VarChar);
            paramsToStore[16].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[17] = new SqlParameter("@ClearFlag", SqlDbType.Int);
            paramsToStore[17].Value = ClearFlag;

            paramsToStore[18] = new SqlParameter("@id", SqlDbType.Int);
            paramsToStore[18].Direction = ParameterDirection.Output;

            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW1_test", paramsToStore);
            if (a > 0)
                return a;
            else
                return 0;
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
            return 0;
        }

    }
    #endregion
    #endregion
    #region Check Session
    [WebMethod]
    public static string CheckSession()
    {
        string retVal = "1";

        if (HttpContext.Current.Session.Count == 0 || HttpContext.Current.Session["UID"] == null || HttpContext.Current.Session["CookieConnection"] == null || HttpContext.Current.Session["LoginName"] == null || HttpContext.Current.Session["UserProfile"] == null)
        {
            retVal = "0";
        }

        return retVal;

    }
    #endregion
    public static DataTable GetBOMDtls(string KeyNo, string Style)
    {
        DataTable dt = new DataTable();
        try
        {
            //CONVERT(varchar(20),t1.PCD,106) as PCD1,
            string StrSelect = "select *,isnull(t1.SMV,0) as SMVN,style_size_delivery.Status,CONVERT(varchar(20),t1.ORDER_DATE,106) as ORDER_DATE1,CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                " CONVERT(varchar(20),t1.First_delivery_date,106) as First_delivery_date1," +
                                " CONVERT(varchar(20),t1.SECOND_DELIVERY_DATE,106) as SECOND_DELIVERY_DATE1," +
                                " CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                " CONVERT(varchar(20),(min(t1.PCD) Over (Partition by t1.StyleId)) ,106) as PCD1, " +
                                " t1.ord_rate+' '+t1.Currency_Type AS FOB,PONUMBER,case when t1.DELVERY_TERM ='FOB' then t1.ord_rate +' ' +t1.Currency_Type Else t1.DELVERY_TERM+' '+ t1.ord_rate +' ' +t1.Currency_Type end FOBC  " +
                                " ,sum(t1.FIRST_QUANTITY) Over (Partition by t1.StyleId) StyleQty " +
                                " from vwConsolidate_Export_Order as t1 inner join style_size_delivery on t1.Edp_Number= style_size_delivery.EDP_Number and t1.Key_Number= style_size_delivery.Key_Number where t1.key_number = '" + KeyNo + "' and  t1.StyleId='" + Style + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }
}