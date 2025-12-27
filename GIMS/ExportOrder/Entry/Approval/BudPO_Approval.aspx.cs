using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using GIMS.Models;

public partial class ExportOrder_Entry_Approval_BudPO_Approval : System.Web.UI.Page
{
    static string MatType = "";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.RawUrl.ToString().Contains("raghav@richagroup.com"))
        {
            Session.Abandon();
            Session["LoginName"] = "RAGHAV";
        }
        else
        {
            if (Session["LoginName"] == null)
            {
                string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
                Response.Redirect("/LoginNew.aspx");
            }
        }


        var KeyNo = "";
        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
            var MatType = "A";
            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();

            if (MatType == "F")
                BindData_Fab(KeyNo);
            else
                BindData(KeyNo);

        }
        else
        {
            BindData("");
        }
    }

    void BindData(string keyno)
    {
        General objGen = new General();
        MatType = "A";
        string sql = "";

        if (keyno == "")
        {
            sql = "    Select stuff( (Select ','+ KEY_NUMBER From PO_Acc ";
            sql += "    Where ( ";
            sql += "   RateApproval IN (1) and RowQtyLock = 1    ";
            sql += "        And PO_Date >= '2020-04-01'  ";
            sql += "        AND  KEY_NUMBER iN (  ";
            sql += "        SELECT KEY_NUMBER FROM EXPORT_ORDER WHERE  ShippedStatus = 0 ";
            //sql += "        SELECT KEY_NUMBER FROM EXPORT_ORDER WHERE MERCHANDISER IN (  ";
            //sql += "        SELECT MERCHANDISER FROM EXPORT_ORDER WHERE KEY_NUMBER = '" + keyno + "' AND JOB_BUYER = 'b')  ";
            sql += "        )  ";
            sql += "    ) or KEY_NUMBER = '" + keyno + "'  ";
            sql += "      Group by KEY_NUMBER For Xml path('')),1,1,'') KeyNO  ";
            DataTable DtKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
            foreach (DataRow row_K in DtKey.Rows)
            {
                // keyno = row_K["keyno"].ToString();
            }
        }

        var MatID = "";
        if (Request.QueryString["MatID"] != null)
            MatID = Request.QueryString["MatID"].ToString();

        sql = "Sp_Bud_LockMail '" + keyno + "','A','" + MatID + "','',1,1,'" + keyno + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[1];

        string mystrHTML_Approval = "";
        mystrHTML_Approval = "<table id='tblReport' border=1 cellpadding=3 style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

        mystrHTML_Approval += "<thead> <TR>";
        mystrHTML_Approval += "<TH Width = 30px nowrap align=left ></TH>";
        mystrHTML_Approval += "<TH Width = 80px nowrap align=left >Buyer</TH>";
        mystrHTML_Approval += "<TH Width = 200px nowrap align=left >Style</TH>";
        mystrHTML_Approval += "<TH Width = 70px nowrap align=left >Key#</TH>";
        mystrHTML_Approval += "<TH Width = 70px nowrap align=Right >Order Qty</TH>";
        mystrHTML_Approval += "<TH  style='Width:180px' nowrap align=left >Accessory</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Allocated</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >PO</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Diff</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Extra Value</TH>";
        mystrHTML_Approval += "<TH Width = 100px nowrap align=left >Status</TH>";
        mystrHTML_Approval += "<TH Width = 100px nowrap align=left >Reason</TH>";
        mystrHTML_Approval += "<TH nowrap align=left Style='width: 331px;'>Po Detail</TH>";

        mystrHTML_Approval += "<TH nowrap align=left Style='width: 150px;' >Remark</TH>";

        mystrHTML_Approval += "<th style='text-align:left;padding-left:2px;'> </th>";
        mystrHTML_Approval += "<th id='CQtyHead' style='text-align:left;padding-left:2px'> Lib. Qty</th>";
        mystrHTML_Approval += "<th id='CAmtHead' style='text-align:left;padding-left:2px'> Debit Amt.</th>";
        mystrHTML_Approval += "<th id='CpartyHead' style='text-align:left;padding-left:2px'> Debit Party</th>";

        //   mystrHTML_Approval += "<TH Width = 100px nowrap align=left ></TH>";
        mystrHTML_Approval += "</TR> </thead> <tbody>";

        int row = 1;
        int Cnt = 0;
        int BlockApproval = 0;
        int ProdMerchant_Mail = 0;
        int DebitFlag = 0;
        float DiffValue = 0;
        float MaxDiffPer = 0;
        float TotalBudPer = 0;
        string KeyNo = "";
        foreach (DataRow dr in dt.Rows)
        {
            var url = "";
            var URL_Detail = "";
            var cssStyle = "";
            if (dr["BudGroup"].ToString() == "G")
                cssStyle = "style='display:none;'";

            if (dr["BlockApproval"].ToString() == "1")
                BlockApproval = 1;

            mystrHTML_Approval += "<TR " + (dr["BudGroup"].ToString() == "G" ? "Style='background-color: #c5d7ea;'" : "") + " >";
            mystrHTML_Approval += "<TD align=center ><input type='checkbox' " + cssStyle + " id='chk-" + row + "' " + (dr["RateApproval"].ToString() != "1" || dr["BudGroup"].ToString() == "G" ? "style='display:none;'" : "") + "  /><input type='hidden' id='hdAccessoryID-" + row + "' value='" + dr["AccessoryID"].ToString() + "' /></TD>";
            if (row == 1 || KeyNo != dr["Key_number"].ToString())
            {
                mystrHTML_Approval += "<TD align=Left >" + dr["Buyer"].ToString() + "</TD>";

                // mystrHTML_Approval += "<TD align=Left>" + dr["StyleNo"].ToString() + "</TD>";

                if (Session["LoginName"].ToString().ToUpper() == "RAGHAV" || Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA" || Session["LoginName"].ToString().ToUpper() == "DEVELOPER")
                {
                    url = @"/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + dr["Key_number"].ToString() + "";//&NReport=1&shipped=0
                    URL_Detail = "javascript:window.open('" + url + "";
                    mystrHTML_Approval += "<TD nowrap align=Left  > <a herf=\"#\" onClick=\"" + URL_Detail + "','POwi2ndow','width=850,height=600,scrollbars=1')\"> <u>" + dr["StyleNo"].ToString() + "</u></a> " + "</TD>";
                }
                else
                    mystrHTML_Approval += "<TD nowrap align=Left  > " + dr["StyleNo"].ToString() + "</TD>";

                mystrHTML_Approval += "<TD align=Left><label id='lblkey-" + row + "'> " + dr["Key_number"].ToString() + " </label> </TD>";
                mystrHTML_Approval += "<TD align=Right>" + dr["OrderQty"].ToString() + "</TD>";
                KeyNo = dr["Key_number"].ToString();
            }
            else
            {
                mystrHTML_Approval += "<TD align=Left></TD>";
                mystrHTML_Approval += "<TD align=Left></TD>";
                mystrHTML_Approval += "<TD align=Left><label id='lblkey-" + row + "' style='display:none;'> " + dr["Key_number"].ToString() + " </label> </TD>";
                mystrHTML_Approval += "<TD align=Left></TD>";
            }

            if (dr["BudGroup"].ToString() != "G" && (Session["LoginName"].ToString().ToUpper() == "RAGHAV" || Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA" || Session["LoginName"].ToString().ToUpper() == "DEVELOPER"))
            {
                url = @"/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + dr["Key_number"].ToString() + "&AccID=" + dr["AccessoryID"].ToString() + "&Type=2";///TandAapproval/FabricPop.aspx?Key=" + dr["Key_number"].ToString() + "&Key1=A&FitterMatID=" + dr["GroupAccessory"].ToString();
                URL_Detail = "javascript:window.open('" + url + "";
                mystrHTML_Approval += "<TD nowrap align=Left  > <a herf=\"#\" onClick=\"" + URL_Detail + "','POwi2ndow','width=600,height=400,scrollbars=1')\"> <u>" + dr["FabAcc"].ToString() + "</u></a> " + "</TD>";
            }
            else
                mystrHTML_Approval += "<TD align=Left style='" + (dr["BudGroup"].ToString() == "G" ? "font-weight: bold;" : "padding-left:20px;") + ";height: 50px;' >" + dr["FabAcc"].ToString() + "</TD>";


            if (dr["RowSrn"].ToString() == "1")// rowspan=" + dr["RowCnt"].ToString() + "
            {
                if (Session["LoginName"].ToString().ToUpper() == "RAGHAV" || Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA" || Session["LoginName"].ToString().ToUpper() == "DEVELOPER")
                {
                    url = @"/TandAapproval/FabricPop.aspx?Key=" + dr["Key_number"].ToString() + "&Key1=A&FitterMatID=" + dr["GroupAccessory"].ToString();
                    URL_Detail = "javascript:window.open('" + url + "";
                    mystrHTML_Approval += "<TD nowrap align=Right  > <a herf=\"#\" onClick=\"" + URL_Detail + "','POwi2ndow','width=600,height=400,scrollbars=1')\"> <u>" + dr["Allocated"].ToString() + "</u></a> " + "</TD>";
                }
                else
                    mystrHTML_Approval += "<TD nowrap align=Right  > " + dr["Allocated"].ToString() + "</TD>";
            }
            else
                mystrHTML_Approval += "<TD nowrap align=Right ></TD>";

            mystrHTML_Approval += "<TD nowrap align=Right  >" + dr["POValue"].ToString() + "</TD>";

            if (dr["RowSrn"].ToString() == "1")//rowspan=" + dr["RowCnt"].ToString() + " 
            {
                mystrHTML_Approval += "<TD nowrap align=Right >  " + dr["Diff"].ToString() + "</TD>";
                mystrHTML_Approval += "<TD nowrap align=Right Style='font-size: 12px;'  >" + String.Format("{0:n0}", Convert.ToDouble(dr["DiffValue"].ToString())) + "</TD>";// Convert.ToSingle(dr["DiffValue"].ToString()).ToString("########")
            }
            else
            {
                mystrHTML_Approval += "<TD nowrap align=Right ></TD>";
                mystrHTML_Approval += "<TD nowrap align=Right ></TD>";
            }

            if (dr["ApproveStatus"].ToString() == "Reject")
                mystrHTML_Approval += "<TD nowrap align=Left> <span " + (dr["RateApproval"].ToString() != "1" ? "" : "Style='display:none;'") + " >Approved</span> <select id='ddlStatus-" + row + "' " + cssStyle + "  onchange='ChangeRemarks(this," + row + ");' " + (dr["RateApproval"].ToString() != "1" ? "Style='display:none;'" : "") + "  > <option value='Approved' >Approve</option>  <option value='Reject' selected='selected' >Reject</option>  </select> </TD>";
            else
                mystrHTML_Approval += "<TD nowrap align=Left> <span " + (dr["RateApproval"].ToString() != "1" ? "" : "Style='display:none;'") + " >Approved</span> <select id='ddlStatus-" + row + "' " + cssStyle + "   onchange='ChangeRemarks(this," + row + ");'  " + (dr["RateApproval"].ToString() != "1" ? "Style='display:none;'" : "") + "  > <option value='Approved' selected='selected' >Approve</option>  <option value='Reject'  >Reject</option>  </select> </TD>";

            mystrHTML_Approval += "<TD align=center ><textarea rows='3' " + cssStyle + "  cols='20' " + (dr["RateApproval"].ToString() != "1" || dr["BudGroup"].ToString() == "G" ? "disabled" : "") + " id='txtRemarks-" + row + "'  onkeypress='ChangeRemarks(this," + row + ");'></textarea> </TD>";//" + dr["ApprovedRemark"].ToString() + "

            //mystrHTML_Approval += " <TD nowrap align=Left colspan='2'> <label>" + dr["po_no"].ToString().Replace(",", "<br/>") + "</label></td>";

            string[] PODetal;
            PODetal = dr["po_no"].ToString().Split(',');
            string str_PoDetail;
            str_PoDetail = "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' cellpadding='3' border='1'> ";
            for (int p = 0; p < PODetal.Length; p++)
            {
                string[] PODetal_Col;
                PODetal_Col = PODetal[p].Split('*');

                if (PODetal_Col.Length > 1)
                {
                    str_PoDetail += "<tr>";
                    str_PoDetail += "<td Style='width: 210px;'>" + PODetal_Col[0] + "</td>";
                    str_PoDetail += "<td Style='width: 150px;'>" + PODetal_Col[1] + "</td>";
                    str_PoDetail += "</tr>";
                }
            }
            str_PoDetail += "</table>";
            mystrHTML_Approval += " <TD nowrap align=Left colspan='2' style='vertical-align: top;'> <label>" + str_PoDetail + "</label></td>";
            //if (dr["BudGroup"].ToString() == "G")
            //    mystrHTML_Approval += "<TD nowrap align=Left> </TD>";
            //else
            //    mystrHTML_Approval += "<TD nowrap align=Left>" + dr["Bud_Unlock_User"].ToString() + "<br/><br/>" + dr["Bud_Unlock_DTTM"].ToString() + "</TD>";

            mystrHTML_Approval += "<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:30px;white-space:nowrap;'>";
            mystrHTML_Approval += "<input type='hidden' id='hdDebitParty-" + row + "' value=" + dr["DebitParty"].ToString() + ">";
            mystrHTML_Approval += "<input type='hidden' id='hdAllPONo-" + row + "' value=" + dr["PO_no"].ToString() + ">";


            mystrHTML_Approval += "<label> <select id='ddlDebitType-" + row + "' style='display:" + (dr["BudGroup"].ToString() == "G" ? "none" : "block") + "' onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' > <option value='No Debit' >No Debit</option><option value='Y'>Debit To Party</option><option value='Pending To Debit'>Pending To Debit</option><option value='Buyer Liability' >Buyer Liability</option><option value='Merchant Liability' >Merchant Liability</option><option value='FOC' >FOC</option> </select> ";
            mystrHTML_Approval += "<input type='hidden' id='hdDebitType-" + row + "' value='" + dr["DebitFlag"].ToString() + "' /> ";
            mystrHTML_Approval += " <input type='checkbox' id='ChkDebit-" + row + "' style='display:none'  title='Mark if Debit !'";

            if (dr["DebitFlag"].ToString() == "Y")
            {
                mystrHTML_Approval += " checked='checked' onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' /> </lable>";
            }
            else
            {
                mystrHTML_Approval += " onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' /> </lable>";
            }
            mystrHTML_Approval += "</td>";


            if (dr["BudGroup"].ToString() == "G")
            {
                mystrHTML_Approval += "<TD nowrap style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none' > </TD>";
                mystrHTML_Approval += "<TD nowrap style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none' > </TD>";
                mystrHTML_Approval += "<TD nowrap style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'> </TD>";
            }
            else
            {
                //if (dr["DebitFlag"].ToString() == "Y")
                //{
                //    mystrHTML_Approval += "<td id='CAmt-" + row + "' class='CDebitAmt' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;'>";

                //    mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value=" + dr["DebitAmt"].ToString() + " ";
                //    mystrHTML_Approval += "  style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
                //    mystrHTML_Approval += " onkeypress='return restrictInput(this, event,  integerOnly,3);' /> ";

                //    mystrHTML_Approval += "</td>";

                //    mystrHTML_Approval += "<td id='Cparty-" + row + "' class='CDebitParty' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;'>";
                //    mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='vertical-align: bottom;'> </div>";
                //    mystrHTML_Approval += "</td>";
                //}
                //else
                //{
                //    mystrHTML_Approval += "<td id='CAmt-" + row + "' class='CDebitAmt' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'>";

                //    mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value=" + dr["DebitAmt"].ToString() + " ";
                //    mystrHTML_Approval += "  style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
                //    mystrHTML_Approval += " onkeypress='return restrictInput(this, event,  integerOnly,3);' /> ";

                //    mystrHTML_Approval += "</td>";
                //    mystrHTML_Approval += "<td id='Cparty-" + row + "' class='CDebitParty' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;display:none'>";
                //    mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='vertical-align: bottom;'> </div>";
                //    mystrHTML_Approval += "</td>";
                //}
                string css = "";
                if (dr["DebitFlag"].ToString() != "Y")
                    css = "display:none";

                mystrHTML_Approval += "<td id='CQty-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'>";
                mystrHTML_Approval += "<input id='txtLibQty-" + row + "' type='text' value='" + dr["Lib_Qty"].ToString() + "' ";
                mystrHTML_Approval += " style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
                mystrHTML_Approval += " onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
                mystrHTML_Approval += "</td>";

                mystrHTML_Approval += "<td id='CAmt-" + row + "' class='CDebitAmt' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;" + css + "'>";
                mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value=" + dr["DebitAmt"].ToString() + " ";
                mystrHTML_Approval += "  style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
                mystrHTML_Approval += " onkeypress='return restrictInput(this, event,  integerOnly,3);' /> ";

                mystrHTML_Approval += "</td>";
                mystrHTML_Approval += "<td id='Cparty-" + row + "' class='CDebitParty' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;" + css + "'>";
                mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='vertical-align: bottom;'> </div>";
                mystrHTML_Approval += "</td>";


            }

            //mystrHTML_Approval += "<TD nowrap align=Right>" + dr["Bud_Unlock_DTTM"].ToString() + "</TD>";
            mystrHTML_Approval += "</TR>";
            row++;

            if (dr["RateApproval"].ToString() == "1")
            {
                Cnt++;
                if (dr["RowSrn"].ToString() == "1")
                    DiffValue += CommonModule.ConvertStringToFloat(dr["DiffValue"].ToString());

                if(MaxDiffPer < CommonModule.ConvertStringToFloat(dr["DiffPer"].ToString()))
                {
                    MaxDiffPer = CommonModule.ConvertStringToFloat(dr["DiffPer"].ToString());
                }

                TotalBudPer = CommonModule.ConvertStringToFloat(dr["TotalBudPer"].ToString());
            }

            if (dr["ProdMerchant_Mail"].ToString() == "1")
                ProdMerchant_Mail++;

            if (dr["DebitFlag"].ToString() == "Y")
                DebitFlag++;
        }

        if (Cnt == 0)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); ", true);

        //if (DebitFlag == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#CAmtHead').hide();$('#CpartyHead').hide(); $('.CDebitAmt').hide();$('.CDebitParty').hide(); ", true);
        //}

        var UserName = Session["LoginName"].ToString();
        string str = " Select M.[LOGIN] ,PROD.[Login] ProdLogin,isnull(PROD.Merchant_head,'') ProdMerchant_head,isnull(M.Merchant_head,'') Merchant_head,M.PD_Head,M.PD_Head_mail ";
        str += "  from EXPORT_ORDER EO  ";
        str += "      Left join USER_RIGHT M on EO.MERCHANDISER = M.id ";
        str += " Left join USER_RIGHT PROD on EO.PRODMERCHANDISER = PROD.id ";
        //  str += " left Join USER_RIGHT M_mail on M.mail2 = M_mail.mail1 ";
        // str += " left Join USER_RIGHT PROD_mail on PROD.mail2 = PROD_mail.mail1 ";
        str += " where KEY_NUMBER = '" + keyno + "' ";

        //str += "  and ( ";
        //if (ProdMerchant_Mail > 0)
        //    str += " ( isnull(PROD.Merchant_head,'') = '' and (PROD.[Login] = '" + UserName + "' Or PROD_mail.[Login] = '" + UserName + "' ) ) OR (  isnull(PROD.Merchant_head,'') <> '' and isnull(PROD.Merchant_head,'') = '" + UserName + "'  )  ";
        //else
        //    str += " ( isnull(M.Merchant_head,'') = '' and (M.[LOGIN] = '" + UserName + "' Or M_mail.[Login] = '" + UserName + "' ) ) OR (  isnull(M.Merchant_head,'') <> '' and isnull(M.Merchant_head,'') = '" + UserName + "'  )  ";
        //str += "  )";
        int PD_Head = 0;
        int Allow_Head = 0;
        string PD_HeadMsg = "";
        var Merchant_head = "";
        DataTable DT_Login = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (DT_Login.Rows.Count > 0)
        {
            Merchant_head = DT_Login.Rows[0]["Merchant_head"].ToString();
            int ValidCount = 0;
            string Msg = "";
            if (ProdMerchant_Mail > 0)
            {
                if (DT_Login.Rows[0]["ProdMerchant_head"].ToString() != "")
                {
                    if (DT_Login.Rows[0]["ProdMerchant_head"].ToString() == UserName)
                    {
                        Allow_Head++;
                        ValidCount++;
                    }
                    else
                        Msg = DT_Login.Rows[0]["ProdMerchant_head"].ToString();
                }
                else
                {
                    if (DT_Login.Rows[0]["ProdLogin"].ToString() == UserName)
                        ValidCount++;
                    else
                        Msg = DT_Login.Rows[0]["ProdLogin"].ToString();
                }

            }

            if (DT_Login.Rows[0]["PD_Head"].ToString().ToUpper() == UserName.ToUpper() || DT_Login.Rows[0]["PD_Head_mail"].ToString().ToUpper() == UserName.ToUpper())
            {
                Allow_Head++;
                PD_Head++;
            }
            else
            {
                if (DT_Login.Rows[0]["PD_Head"].ToString() != "")
                    PD_HeadMsg = DT_Login.Rows[0]["PD_Head"].ToString();
            }

            if (ValidCount == 0)
            {
                if (DT_Login.Rows[0]["Merchant_head"].ToString() == UserName)
                {
                    ValidCount++;
                    Allow_Head++;
                }
                else if (DT_Login.Rows[0]["Login"].ToString() == UserName)
                    ValidCount++;
                else
                {
                    if (Msg == "")
                        Msg = DT_Login.Rows[0]["Login"].ToString();
                }

                //if (DT_Login.Rows[0]["Merchant_head"].ToString() != "")
                //{
                //    if (DT_Login.Rows[0]["Merchant_head"].ToString() == UserName)
                //        ValidCount++;
                //    else
                //    {
                //        if (Msg == "")
                //            Msg = DT_Login.Rows[0]["Merchant_head"].ToString();
                //    }
                //}
                //else
                //{
                //    if (DT_Login.Rows[0]["Login"].ToString() == UserName)
                //        ValidCount++;
                //    else
                //    {
                //        if (Msg == "")
                //            Msg = DT_Login.Rows[0]["Login"].ToString();
                //    }
                //}
            }

            if (((ValidCount == 0 && Cnt > 0) || BlockApproval == 1) && UserName != "AJAYGUPTA" && UserName != "RAGHAV" && UserName != "DILLIP" && objGen.GetUserID() != "2084" && PD_Head == 0 && Allow_Head == 0)
            {
                if (BlockApproval == 1)
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Budgeting above 100%.'); ", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Budgeting above 100%. Please Contact " + PD_HeadMsg + " for Approval '); ", true);
                }
                else
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Please Contact " + Msg + " for Approval '); ", true);
            }
            else
            {
                if (Allow_Head == 0 && (DiffValue > 5000 || MaxDiffPer > 15) && objGen.GetUserID() != "2084")
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Please Contact " + Merchant_head + " for Approval '); ", true);
                else if (Allow_Head > 0 && (DiffValue > 15000 || MaxDiffPer > 15) && objGen.GetUserID() != "2084")//&&  TotalBudPer > 102
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Send relevant documents for price budget increase/approval to costing@richagroup.com '); ", true);
                }
            }

            str = "Select U.* from UserAllowPer U inner join EXPORT_ORDER EO on U.Buyer = EO.BUYER_NAME and U.Segments = EO.SEGMENTS where U.UserID = '" + objGen.GetUserID() + "' and EO.KEY_NUMBER = '" + keyno + "'";

            DataTable dtUserAllow = SqlConnect.ExecuteData(str).Tables[0];
            if (dtUserAllow.Rows.Count > 0)
            {
                if (DiffValue > CommonModule.ConvertStringToFloat(dtUserAllow.Rows[0]["Amount"].ToString()))
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Please Contact " + Merchant_head + " for Approval '); ", true);
            }

            // if (General.GetUserID() == "2084" && DiffValue > 50000)
            // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('A'); alert('Please Contact " + Merchant_head + " for Approval '); ", true);
        }
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "  alert('You are not authorize for Approval.Please check budgeting. '); ", true);
        mystrHTML_Approval += "</tbody></table>";
        ltrReport.Text = mystrHTML_Approval;

        ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:LoadCompleteEvent(); ", true);
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "$('#hdMatType').val('A');  ", true);
    }

    #region Bind:Debit Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Grddata[] BindDebitParty(string PO_No, string Mattype)
    {

        DataTable dt = new DataTable();
        List<Grddata> details = new List<Grddata>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (Mattype == "F")
            {
                strbind = "  Select Id DataId,NAME DataValue from PTY_MT Where Id in(";
                strbind += "  Select distinct vendor from Po_Fab where PO_No in(select item from dbo.Split('" + PO_No + "',',')))";
                strbind += " Order BY 2";
            }
            else if (Mattype == "A")
            {
                strbind = "  Select Id DataId,NAME DataValue from PTY_MT Where Id in(";
                strbind += "  Select distinct vendor from Po_Acc where PO_No in(select item from dbo.Split('" + PO_No + "',',')))";
                strbind += " Order BY 2";

            }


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
                    Grddata user = new Grddata();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion

    void BindData_Fab(string keyno)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "$('#hdMatType').val('F');  ", true);
        General objGen = new General();
        MatType = "F";
        string sql = "    Select stuff( (Select ','+ KEY_NUMBER From PO_fab ";
        sql += "    Where ( ";
        sql += "   RateApproval IN (1)  ";
        sql += "        And PO_Date >= '2020-04-01'  ";
        sql += "        AND  KEY_NUMBER iN (  ";
        sql += "        SELECT KEY_NUMBER FROM EXPORT_ORDER WHERE MERCHANDISER IN (  ";
        sql += "        SELECT MERCHANDISER FROM EXPORT_ORDER WHERE KEY_NUMBER = '" + keyno + "' AND JOB_BUYER = 'b'  ";
        sql += "        ))  ";
        sql += "    ) or KEY_NUMBER = '" + keyno + "'  ";
        sql += "      Group by KEY_NUMBER For Xml path('')),1,1,'') KeyNO  ";
        var KeyNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).ToString();

        sql = "Sp_Bud_LockMail '" + keyno + "','F','','',1,1,'" + keyno + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];

        string mystrHTML_Approval = "";
        mystrHTML_Approval = "<table id='tblReport' border=1 cellpadding=3 style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

        mystrHTML_Approval += "<thead> <TR>";
        mystrHTML_Approval += "<TH Width = 30px nowrap align=left ></TH>";
        mystrHTML_Approval += "<TH Width = 80px nowrap align=left >Buyer</TH>";
        mystrHTML_Approval += "<TH Width = 80px nowrap align=left >Style</TH>";
        mystrHTML_Approval += "<TH Width = 80px nowrap align=left >Key#</TH>";
        mystrHTML_Approval += "<TH Width = 80px nowrap align=Right >Order Qty</TH>";
        mystrHTML_Approval += "<TH Width = 150px nowrap align=left >Fabric</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Allocated</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >PO</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Diff</TH>";
        mystrHTML_Approval += "<TH Width = 50px nowrap align=right >Extra Value</TH>";
        mystrHTML_Approval += "<TH Width = 100px nowrap align=left >Status</TH>";
        mystrHTML_Approval += "<TH Width = 100px nowrap align=left >Reason</TH>";
        mystrHTML_Approval += "<TH Width = 100px nowrap align=left >Approved/Reject By</TH>";
        mystrHTML_Approval += "<th style='text-align:left;padding-left:2px;'> </th>";
        mystrHTML_Approval += "<th id='CQtyHead' style='text-align:left;padding-left:2px;'> Lib. Qty</th>";
        mystrHTML_Approval += "<th id='CAmtHead' style='text-align:left;padding-left:2px;'> Debit Amt.</th>";
        mystrHTML_Approval += "<th id='CpartyHead' style='text-align:left;padding-left:2px;'> Debit Party</th>";

        mystrHTML_Approval += "</TR> </thead> <tbody>";
        float DiffValue = 0;
        int row = 1;
        int Cnt = 0;
        foreach (DataRow dr in dt.Rows)
        {
            var url = "";
            var URL_Detail = "";

            mystrHTML_Approval += "<TR>";
            mystrHTML_Approval += "<TD align=center ><input type='checkbox' id='chk-" + row + "' " + (dr["RateApproval"].ToString() != "1" ? "disabled" : "") + "  /><input type='hidden' id='hdAccessoryID-" + row + "' value='" + dr["MaterialID"].ToString() + "' /></TD>";
            mystrHTML_Approval += "<TD align=Left>" + dr["Buyer"].ToString() + "</TD>";

            if (Session["LoginName"].ToString().ToUpper() == "RAGHAV" || Session["LoginName"].ToString().ToUpper() == "AJAYGUPTA" || Session["LoginName"].ToString().ToUpper() == "DEVELOPER")
            {
                url = @"/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + dr["Keynumber"].ToString() + "";//&NReport=1&shipped=0
                URL_Detail = "javascript:window.open('" + url + "";
                mystrHTML_Approval += "<TD nowrap align=Left  > <a herf=\"#\" onClick=\"" + URL_Detail + "','POwi2ndow','width=850,height=600,scrollbars=1')\"> <u>" + dr["StyleNo"].ToString() + "</u></a> " + "</TD>";
            }
            else
                mystrHTML_Approval += "<TD nowrap align=Left  > " + dr["StyleNo"].ToString() + "</TD>";

            //  mystrHTML_Approval += "<TD align=Left>" + dr["StyleNo"].ToString() + "</TD>";
            mystrHTML_Approval += "<TD align=Left><label id='lblkey-" + row + "'> " + dr["Keynumber"].ToString() + " </label> </TD>";
            mystrHTML_Approval += "<TD align=Right>" + dr["OrderQty"].ToString() + "</TD>";
            mystrHTML_Approval += "<TD align=Left onclick=\"window.open('/TandAapproval/FabricPop.aspx?Key=" + dr["Keynumber"].ToString() + "&Key1=F','_Popop', 'height=500,width=800,scrollbars=1')\"><u>" + dr["Fabric"].ToString() + "<br/>" + dr["Process"].ToString() + "</u></TD>";
            if (dr["RowSrn"].ToString() == "1")
            {
                mystrHTML_Approval += "<TD nowrap align=Right rowspan=" + dr["RowCnt"].ToString() + " >" + dr["BudRate"].ToString() + "</TD>";
            }
            mystrHTML_Approval += "<TD nowrap align=Right>" + dr["PoCost"].ToString() + "</TD>";
            if (dr["RowSrn"].ToString() == "1")
            {
                mystrHTML_Approval += "<TD nowrap align=Right rowspan=" + dr["RowCnt"].ToString() + " >" + dr["Diff"].ToString() + "</TD>";
                mystrHTML_Approval += "<TD nowrap align=Right rowspan=" + dr["RowCnt"].ToString() + ">" + Convert.ToSingle(dr["DiffValue"].ToString()).ToString("########") + "</TD>";
            }
            //if (dr["ApproveStatus"].ToString() == "Reject")
            //    mystrHTML_Approval += "<TD nowrap align=Left><span " + (dr["RateApproval"].ToString() != "1" ? "" : "Style='display:none;'") + " >" + dr["PO_no"].ToString().Replace(",", "<br/>") + "</span>  <select id='ddlStatus-" + row + "' " + (dr["RateApproval"].ToString() != "1" ? "style='display:none;'" : "") + "  > <option value='Approved' >Approve</option>  <option value='Reject' Selected='selected' >Reject</option>  </select> </TD>";
            //else
            //    mystrHTML_Approval += "<TD nowrap align=Left><span " + (dr["RateApproval"].ToString() != "1" ? "" : "Style='display:none;'") + " >" + dr["PO_no"].ToString().Replace(",", "<br/>") + "</span>  <select id='ddlStatus-" + row + "' " + (dr["RateApproval"].ToString() != "1" ? "style='display:none;'" : "") + "  > <option value='Approved' Selected='selected' >Approve</option>  <option value='Reject' >Reject</option>  </select> </TD>";

            if (dr["ApproveStatus"].ToString() == "Reject")
                mystrHTML_Approval += "<TD nowrap align=Left>  <select id='ddlStatus-" + row + "' " + (dr["RateApproval"].ToString() != "1" ? "style='display:none;'" : "") + "  > <option value='Approved' >Approve</option>  <option value='Reject' Selected='selected' >Reject</option>  </select> </TD>";
            else
                mystrHTML_Approval += "<TD nowrap align=Left>  <select id='ddlStatus-" + row + "' " + (dr["RateApproval"].ToString() != "1" ? "style='display:none;'" : "") + "  > <option value='Approved' Selected='selected' >Approve</option>  <option value='Reject' >Reject</option>  </select> </TD>";


            mystrHTML_Approval += "<TD align=center ><textarea rows='3' cols='20' " + (dr["RateApproval"].ToString() != "1" ? "disabled" : "") + " id='txtRemarks-" + row + "'  onkeypress='ChangeRemarks(this," + row + ");'>" + dr["ApprovedRemark"].ToString() + "</textarea> </TD>";

            string[] PODetal;
            PODetal = dr["po_no_Remark"].ToString().Split(',');
            string str_PoDetail;
            str_PoDetail = "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' cellpadding='3' border='1'> ";
            for (int p = 0; p < PODetal.Length; p++)
            {
                string[] PODetal_Col;
                PODetal_Col = PODetal[p].Split('*');

                if (PODetal_Col.Length > 1)
                {
                    str_PoDetail += "<tr>";
                    str_PoDetail += "<td Style='width: 210px;'>" + PODetal_Col[0] + "</td>";
                    str_PoDetail += "<td Style='width: 150px;'>" + PODetal_Col[1] + "</td>";
                    str_PoDetail += "</tr>";
                }
            }
            str_PoDetail += "</table>";

            mystrHTML_Approval += "<TD nowrap align=Left>" + str_PoDetail + "</TD>";

            //mystrHTML_Approval += "<TD nowrap align=Left>" + dr["Bud_Unlock_User"].ToString() + "<br/><br/>" + dr["Bud_Unlock_DTTM"].ToString() + "</TD>";

            mystrHTML_Approval += "<td  style='text-align:left;font-size:12px;padding-left:2px;min-width:30px;white-space:nowrap;'>";
            mystrHTML_Approval += "<input type='hidden' id='hdDebitParty-" + row + "' value=" + dr["DebitParty"].ToString() + ">";
            mystrHTML_Approval += "<input type='hidden' id='hdAllPONo-" + row + "' value=" + dr["PO_no"].ToString() + ">";
            mystrHTML_Approval += "<label> <select id='ddlDebitType-" + row + "'  onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' > <option value='No Debit' >No Debit</option><option value='Y'>Debit To Party</option><option value='Pending To Debit'>Pending To Debit</option><option value='Buyer Liability' >Buyer Liability</option><option value='Merchant Liability' >Merchant Liability</option><option value='FOC' >FOC</option> </select> ";
            mystrHTML_Approval += "<input type='hidden' id='hdDebitType-" + row + "' value='" + dr["DebitFlag"].ToString() + "' /> ";
            mystrHTML_Approval += " <input type='checkbox' id='ChkDebit-" + row + "' Style='Display:none;'   title='Mark if Debit !'";

            if (dr["DebitFlag"].ToString() == "Y")
            {
                mystrHTML_Approval += " checked='checked' onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' /> </label>";
            }
            else
            {
                mystrHTML_Approval += " onchange='ShowDebitParty(this," + row + ",\"" + dr["PO_no"].ToString() + "\");' /> </lable>";
            }
            mystrHTML_Approval += "</td>";


            //if (dr["BudGroup"].ToString() == "G")
            //{
            //    mystrHTML_Approval += "<TD nowrap style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none' > </TD>";
            //    mystrHTML_Approval += "<TD nowrap style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'> </TD>";
            //}
            //else
            //{

            //if (dr["DebitFlag"].ToString() == "Y")
            //{
            //    mystrHTML_Approval += "<td id='CAmt-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;'>";
            //    mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value='" + dr["DebitAmt"].ToString() + "' ";
            //    mystrHTML_Approval += " style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
            //    mystrHTML_Approval += "onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
            //    mystrHTML_Approval += "</td>";
            //    mystrHTML_Approval += "<td id='Cparty-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;'>";
            //    mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='vertical-align: bottom;'> </div>";
            //    mystrHTML_Approval += "</td>";
            //}
            //else
            //{
            //    mystrHTML_Approval += "<td id='CAmt-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'>";
            //    mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value='" + dr["DebitAmt"].ToString() + "' ";
            //    mystrHTML_Approval += " style='width:95%;text-align:right;display:none;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
            //    mystrHTML_Approval += "onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
            //    mystrHTML_Approval += "</td>";
            //    mystrHTML_Approval += "<td id='Cparty-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;display:none;'>";
            //    mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='display:none;vertical-align: bottom;'> </div>";
            //    mystrHTML_Approval += "</td>";

            //}
            string css = "";
            if (dr["DebitFlag"].ToString() != "Y")
                css = "display:none";

            mystrHTML_Approval += "<td id='CQty-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;display:none'>";
            mystrHTML_Approval += "<input id='txtLibQty-" + row + "' type='text' value='" + dr["Lib_Qty"].ToString() + "' ";
            mystrHTML_Approval += " style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
            mystrHTML_Approval += "onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
            mystrHTML_Approval += "</td>";

            mystrHTML_Approval += "<td id='CAmt-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;width:70px;white-space:nowrap;" + css + "'>";
            mystrHTML_Approval += "<input id='txtDebitAmt-" + row + "' type='text' value='" + dr["DebitAmt"].ToString() + "' ";
            mystrHTML_Approval += " style='width:95%;text-align:right;height: 23px;border: 1px solid #c5dbec;border-radius: 3px;'";
            mystrHTML_Approval += "onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
            mystrHTML_Approval += "</td>";
            mystrHTML_Approval += "<td id='Cparty-" + row + "' style='text-align:left;font-size:12px;padding-left:2px;min-width:70px;white-space:nowrap;" + css + "'>";
            mystrHTML_Approval += " <div class='CDebitParty'  id='DDLDebitParty-" + row + "'  title='Select Debit Party !' style='vertical-align: bottom;'> </div>";
            mystrHTML_Approval += "</td>";
            // }

            mystrHTML_Approval += "</TR>";
            row++;



            if (dr["RateApproval"].ToString() == "1")
            {
                Cnt++;

                if (dr["RowSrn"].ToString() == "1")
                    DiffValue += CommonModule.ConvertStringToFloat(dr["DiffValue"].ToString());
            }


        }
        if (Cnt == 0)
            ScriptManager.RegisterStartupScript(this, GetType(), "AlertSet", " $('#btnApproved').hide(); $('#hdMatType').val('F'); ", true);

        var UserName = Session["LoginName"].ToString();
        var Merchant_head = "";
        string str = " Select M.[LOGIN] ,PROD.[Login],M.Merchant_head ";
        str += "  from EXPORT_ORDER EO  ";
        str += "      Left join USER_RIGHT M on EO.MERCHANDISER = M.id ";
        str += " Left join USER_RIGHT PROD on EO.ProdMERCHANDISER = PROD.id ";
        //  str += " left Join USER_RIGHT M_mail on M.mail2 = M_mail.mail1 ";
        //   str += " left Join USER_RIGHT PROD_mail on PROD.mail2 = PROD_mail.mail1 ";
        str += " where KEY_NUMBER = '" + keyno + "'  ";
        //   str += " and ( M.[LOGIN] = '" + UserName + "' Or PROD.[Login] = '" + UserName + "' Or  M_mail.[LOGIN] = '" + UserName + "' Or PROD_mail.[Login] = '" + UserName + "' ) ";
        DataTable DT_Login = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (DT_Login.Rows.Count > 0)
        {
            Merchant_head = DT_Login.Rows[0]["Merchant_head"].ToString();
            int ValidCount = 0;
            int MarchantHeadCnt = 0;
            string Msg = "";

            if (ValidCount == 0)
            {
                if (DT_Login.Rows[0]["Merchant_head"].ToString() == UserName)
                {
                    ValidCount++;
                    MarchantHeadCnt++;
                }
                else if (DT_Login.Rows[0]["Login"].ToString() == UserName)
                    ValidCount++;
                else
                    Msg = DT_Login.Rows[0]["Login"].ToString();


                //if (DT_Login.Rows[0]["Merchant_head"].ToString() != "")
                //{
                //    if (DT_Login.Rows[0]["Merchant_head"].ToString() == UserName)
                //        ValidCount++;
                //    else
                //        Msg = DT_Login.Rows[0]["Merchant_head"].ToString();
                //}
                //else
                //{
                //    if (DT_Login.Rows[0]["Login"].ToString() == UserName)
                //        ValidCount++;
                //    else
                //        Msg = DT_Login.Rows[0]["Login"].ToString();
                //}
            }
            //ValidCount == 0 &&  && 

            if (UserName != "AJAYGUPTA" && objGen.GetUserID() != "2084" && MarchantHeadCnt > 0)
            {
                if (DiffValue > 50000)
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('F'); alert('Send relevant documents for price budget increase/approval to costing@richagroup.com ');  ", true);
            }
            else if (UserName != "AJAYGUPTA" && objGen.GetUserID() != "2084")
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('F'); alert('Please Contact " + Msg + " for Approval '); ", true);




            str = "Select U.* from UserAllowPer U inner join EXPORT_ORDER EO on U.Buyer = EO.BUYER_NAME and U.Segments = EO.SEGMENTS where U.UserID = '" + objGen.GetUserID() + "' and EO.KEY_NUMBER = '" + keyno + "'";

            DataTable dtUserAllow = SqlConnect.ExecuteData(str).Tables[0];
            if (dtUserAllow.Rows.Count > 0)
            {
                if (DiffValue > CommonModule.ConvertStringToFloat(dtUserAllow.Rows[0]["Amount"].ToString()))
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('F'); alert('Please Contact " + Merchant_head + " for Approval '); ", true);
            }


            //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('F'); ", true);
        }
        //   if (General.GetUserID() == "2084" && DiffValue > 50000)
        // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#btnApproved').hide(); $('#hdMatType').val('F'); alert('Please Contact " + Merchant_head + " for Approval '); ", true);

        mystrHTML_Approval += "</tbody></table>";
        ltrReport.Text = mystrHTML_Approval;

        ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:LoadCompleteEvent(); ", true);
     
    }

    public class Grddata
    {
        public string keyNo { get; set; }
        public string AccessoryID { get; set; }
        public string Remarks { get; set; }
        public string MatType { get; set; }
        public string ApproveStatus { get; set; }
        public string DataId { get; set; }
        public string DataValue { get; set; }

        public string Debit { get; set; }
        public string DebitParty { get; set; }
        public string DebitAmt { get; set; }
        public string LibQty { get; set; }
    }

    [WebMethod]
    public static string ApprovePORecord(Grddata[] Grddata)
    {
        int ret = 0;
        string str = "";
        var UserName = HttpContext.Current.Session["LoginName"].ToString();

        foreach (Grddata row in Grddata.ToList())
        {
            if (MatType != "")
            {
                str = " Sp_UnlockPO '" + row.keyNo.ToString().Trim() + "','" + row.AccessoryID + "','" + UserName + "'";
                str += ",'" + row.Remarks + "','" + HttpContext.Current.Request.UserHostAddress + "','" + MatType + "','" + row.ApproveStatus.ToString().Trim() + "'";
                str += ",'" + row.Debit + "','" + row.DebitParty + "','" + row.DebitAmt + "','" + row.LibQty + "'";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
        }



        return ret.ToString();
    }

}