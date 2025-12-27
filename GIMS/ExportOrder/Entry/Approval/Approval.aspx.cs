using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.IO;
public partial class ExportOrder_Approval_Approval : System.Web.UI.Page
{
    #region Globle
    GGWebService WService = new GGWebService();
    string[] Permissions;
    string ImageBlankPath = "~/ExportOrder/Approval/Image/Blank.jpg";
    string ImageFillPath = "~/ExportOrder/Approval/Image/Tick.jpg";
    string Req_No = "";
    string IP = "";
    #endregion
    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        var ChangeMasterPage="";
        if (!IsPostBack)
        {
            if (Request.QueryString["Req_No"] != null)
            {
                Req_No = Request.QueryString["Req_No"];
            }

            if (Request.QueryString["ChangeMasterPage"] != null)
            {
                ChangeMasterPage = Request.QueryString["ChangeMasterPage"].ToString();
            }

            if (ChangeMasterPage == "true")
            {
                tdHeader.Visible = false;
                tdHeader2.Visible = false;
            }
            DataTable dt = new DataTable();
            dt = WService.GetPermissions("Approval", Session["LoginName"].ToString());
            string str = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += dt.Rows[i]["PermissionName"].ToString().Trim().ToUpper() + ",";
            }
            str = str.TrimEnd(',');
            Permissions = str.Split(',');

            if (dt.Rows.Count > 0)
            {
                #region Set Permissions
                for (int i = 0; i < DropSelection.Items.Count; i++)
                {
                    if (Permissions.Contains(DropSelection.Items[i].Text.Trim().ToUpper()) || DropSelection.Items[i].Text.Contains("Select"))
                    {
                    }
                    else
                    {
                        DropSelection.Items.RemoveAt(i);
                        i = i - 1;
                    }
                }
                #endregion

                if (Session["ApprovalType"] != null)
                {
                    DropSelection.SelectedValue = Session["ApprovalType"].ToString().Trim();
                    BindGridOnDDSelection();
                    //  DropSelection.Enabled = false;
                }
                else if (Request.QueryString["ReportType"] != null)
                {
                    DropSelection.SelectedValue = Request.QueryString["ReportType"].ToString().Trim();
                    BindGridOnDDSelection();
                    //  DropSelection.Enabled = false;
                }
                else
                {
                    //  dispAssessoryApproval();
                    AGRNApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivAccReq.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReqBudget.Visible = false;
                    AApproval.Visible = false;
                }
            }
            else
            {
                if (Session["ApprovalType"] != null)
                {
                    DropSelection.SelectedValue = Session["ApprovalType"].ToString().Trim();
                    BindGridOnDDSelection();
                    //  DropSelection.Enabled = false;
                }
                else if (Request.QueryString["ReportType"] != null)
                {
                    DropSelection.SelectedValue = Request.QueryString["ReportType"].ToString().Trim();
                    BindGridOnDDSelection();
                    //  DropSelection.Enabled = false;
                }
                else
                {
                    dispAssessoryApproval();
                    AGRNApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivAccReq.Visible = false;
                    DivFabReq.Visible = false;
                }
                //Response.Redirect("../../errorpage.aspx", true);
            }



        }

    }
    #endregion
    #region Bind Dropdown & Select Index Change Event
    void fillDropDown(DropDownList ddl, string str, string DisplayMember, string ValueMember, string DataField)
    {
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        ddl.DataSource = dt;
        ddl.DataTextField = DisplayMember;
        if (ValueMember == "")
            ddl.DataValueField = DisplayMember;
        else
            ddl.DataValueField = ValueMember;
        ddl.DataBind();
        ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
    }
    protected void DropSelection_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridOnDDSelection();
    }
    #endregion
    #region Get IP Address
    private void GetComputer_LanIP()
    {
        string strHostName = System.Net.Dns.GetHostName();

        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);

        foreach (IPAddress ipAddress in ipEntry.AddressList)
        {
            if (ipAddress.AddressFamily.ToString() == "InterNetwork")
            {
                IP = ipAddress.ToString();
            }
        }


    }
    #endregion

    #region Bind Grid
    public void BindGridOnDDSelection()
    {
        try
        {
            switch (DropSelection.SelectedValue)
            {
                case "0":
                    AApproval.Visible = false;
                    //AGRNApproval.Visible = false;
                    //DivAccessoryPurchaseApproval.Visible = false;
                    //DivBOMRateUpdation.Visible = false;
                    //DivAccReq.Visible = false;
                    //DivAccessoryPurchaseApproval.Visible = false;
                    //DivFabReq.Visible = false;
                    //dispAssessoryApproval();
                    DivAccReqBudget.Visible = false;
                    Response.Write("<script>");
                    Response.Write("window.open('../../UpDation/AccessoryRequisitionApproval/AccessoryRequisitionApproval.aspx','_blank')");
                    Response.Write("</script>");

                    break;
                case "1":
                    AApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    dispAssessoryPurchaseOrderpproval("SP_AccPurchaseOrderAprval", Session["CookieConnection"].ToString(), Session["LoginName"].ToString());  //Accessory purchase Order Approval
                    break;
                case "2":
                    AApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivFabReq.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivAccReq.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    dispFabricPurchaseOrderpproval("SP_FabricPurchaseOrderAprval", Session["CookieConnection"].ToString(), Session["LoginName"].ToString());  //Fabric Purchase Order Approval
                    break;
                case "3":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    Response.Redirect("Grn_Approval.aspx?ReportType=3");
                    //dispAssessoryGRNApproval("Sp_AccGRNAprvl", Session["CookieConnection"].ToString());  //Accessory GRN Approval
                    break;

                case "4":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    //Response.Write("<script>");
                    //Response.Write("window.open('Grn_Approval.aspx')");
                    //Response.Write("</script>");
                    Response.Redirect("Grn_Approval.aspx?ReportType=4");


                    //dispAssessoryGRNApproval("Sp_FabGRNAprvl", Session["CookieConnection"].ToString());  //Fabric GRN Approval

                    // dispAssessoryGRNApproval("Sp_FabGRNAprvl", "");  //Fabric GRN Approval 
                    break;

                case "5":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    DivBOMRateUpdation.Visible = true;
                    DivAccReqBudget.Visible = false;
                    dispBOMRateUpdation("Sp_BOMRateUpdation", Session["CookieConnection"].ToString());  //BOM Rate Updation
                    break;
                case "6":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivAccReq.Visible = false;
                    DivFabReq.Visible = true;
                    DivAccReqBudget.Visible = false;
                    // BindFabrequisionGrid("Sp_FabrequisionApproval", Session["CookieConnection"].ToString(), Session["UID"].ToString());  //Fabric Requision Updation

                    Response.Write("<script>");
                    Response.Write("window.open('../../UpDation/FabricReqApproval/FabReqApproval.aspx','_blank')");
                    Response.Write("</script>");
                    break;

                case "7":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = true;
                    DivAccReqBudget.Visible = false;
                    BindAccrequisionExtraGrid("Sp_AccrequisionApproval", Session["CookieConnection"].ToString());  //Accessory Requision Updation

                    //Response.Write("<script>");
                    //Response.Write("window.open('../../UpDation/AccessoryRequisitionApproval/AccessoryRequisitionApproval.aspx','_blank')");
                    //Response.Write("</script>");
                    break;
                case "10":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    AGRNApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    DivAccReqBudget.Visible = true;
                    BindAccrequisionExtraGrid("Sp_AccrequisionApproval", Session["CookieConnection"].ToString());  //Accessory Requision Budgeting Updation

                    //Response.Write("<script>");
                    //Response.Write("window.open('../../UpDation/AccessoryRequisitionApproval/AccessoryRequisitionApproval.aspx','_blank')");
                    //Response.Write("</script>");
                    break;
                case "8":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    Response.Redirect("Grn_Approval.aspx?ReportType=8");
                    break;
                case "9":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    Response.Redirect("Grn_Approval.aspx?ReportType=9");
                    break;
                case "11":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    Response.Redirect("Grn_Approval.aspx?ReportType=11");
                    break;
                case "12":
                    AApproval.Visible = false;
                    DivAccessoryPurchaseApproval.Visible = false;
                    DivBOMRateUpdation.Visible = false;
                    DivFabReq.Visible = false;
                    DivAccReq.Visible = false;
                    AGRNApproval.Visible = true;
                    DivAccReqBudget.Visible = false;
                    Response.Redirect("Grn_Approval.aspx?ReportType=12");
                    break;
            }
        }

        catch
        { }
    }
    #endregion
    #region Acc Req Approval (0)
    private void dispAssessoryApproval()
    {

        try
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            param[0].Value =   Session["CookieConnection"].ToString();

            param[1] = new SqlParameter("@UID", SqlDbType.Int);
            param[1].Value = Session["UID"].ToString();

            param[2] = new SqlParameter("@Req_No", SqlDbType.VarChar);
            param[2].Value = Req_No;

            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "sp_AssessoryReQusitionApproval", param).Tables[0];

            if (dtt.Rows.Count > 0)
            {
                GridAccessoryAproval.DataSource = dtt;
                ViewState["AccReqApproval"] = dtt;
                GridAccessoryAproval.DataBind();
            }
            else
            {
                dtt.Rows.Add(dtt.NewRow());
                GridAccessoryAproval.DataSource = dtt;
                GridAccessoryAproval.DataBind();
                int totalcolums = GridAccessoryAproval.Rows[0].Cells.Count;
                GridAccessoryAproval.Rows[0].Cells.Clear();
                GridAccessoryAproval.Rows[0].Cells.Add(new TableCell());
                GridAccessoryAproval.Rows[0].Cells[0].ColumnSpan = totalcolums;
                GridAccessoryAproval.Rows[0].Cells[0].Text = "No Data Found";

            }
        }
        catch { }
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {

        try
        {
            if (GridAccessoryAproval.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('No Any Record Left To Approve.')", true);
                return;
            }
            int ret = 0;
            int Isapproved = 0;
            string Winusername = "";
            Winusername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;

            foreach (GridViewRow row in GridAccessoryAproval.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField compcode = (HiddenField)row.Cells[0].FindControl("HiddenCompCode");
                    Label PoNo = (Label)row.Cells[0].FindControl("lblreqno");
                    HiddenField delDate = (HiddenField)row.Cells[0].FindControl("HiddenDTTM");
                    // ImageButton img = (ImageButton)row.Cells[18].FindControl("chkblank");
                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {
                        GetComputer_LanIP();
                        Isapproved = 1;
                        SqlParameter[] param = new SqlParameter[7];
                        param[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        param[0].Value = compcode.Value;
                        param[1] = new SqlParameter("@Is_Approved", SqlDbType.Int);
                        param[1].Value = Isapproved;
                        param[2] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                        param[2].Value = PoNo.Text;
                        param[3] = new SqlParameter("@UserName", SqlDbType.VarChar);
                        param[3].Value = Winusername;
                        param[4] = new SqlParameter("@SUserName", SqlDbType.VarChar);
                        param[4].Value = Session["LoginName"].ToString();
                        param[5] = new SqlParameter("@ComputerIP", SqlDbType.VarChar);
                        param[5].Value = IP;
                        param[6] = new SqlParameter("@DelDate", SqlDbType.VarChar);
                        param[6].Value = delDate.Value;
                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "sp_UpdateAccReqApprovalStatus", param);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Please Check Any Record To Approve.')", true);
                    }
                }
            }

            if (ret != 0)
            {
                dispAssessoryApproval();
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Accessory Requsition Approved Successfully.')", true);
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
                BindGridOnDDSelection();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Approval.Please Try Again..')", true);
            }
        }
        catch
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Some Error Occured.Please Try Again.')", true);
        }

    }

    protected void GrdAccRequision_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GrdAccRequision.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["Accreq"];
            GrdAccRequision.DataSource = dt;
            GrdAccRequision.DataBind();
        }
        catch { }
    }

    protected void GridAccessoryAproval_RowCommand(object sender, GridViewCommandEventArgs e)
    { }

    protected void GridAccessoryAproval_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int index = 0;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            index = GridAccessoryAproval.SelectedIndex;
            DropDownList dropremarks = (DropDownList)e.Row.FindControl("dropRemarks");
            string remarks = string.Empty;
            remarks = "select * from Extra_Req_Rmks"; //extra_reason";
            fillDropDown(dropremarks, remarks, "extra_reason", "ID", "extra_reason");


            Label lbl_Total = (Label)e.Row.FindControl("lbl_Total");
            Label lblAlreadyMade = (Label)e.Row.FindControl("lblAlreadyMade");
            Label lblCurrentReqQty = (Label)e.Row.FindControl("lblCurrentReqQty");

            if (lblAlreadyMade.Text == "")
                lblAlreadyMade.Text = "0";

            if (lblCurrentReqQty.Text == "")
                lblCurrentReqQty.Text = "0";

            lbl_Total.Text = Math.Round((Convert.ToDecimal(lblAlreadyMade.Text) + Convert.ToDecimal(lblCurrentReqQty.Text))).ToString();
        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
            //e.Row.Cells[7].Visible = false;
            //e.Row.Cells[8].Visible = false;
            //e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            //e.Row.Cells[11].Visible = false;
            // e.Row.Cells[12].Visible = false;
            //e.Row.Cells[13].Visible = false;
            //e.Row.Cells[14].Visible = false;
            //e.Row.Cells[15].Visible = false;
            //e.Row.Cells[16].Visible = false;
            e.Row.Cells[17].Visible = false;
            e.Row.Cells[18].Visible = false;
            e.Row.Cells[19].Visible = false;


        }
    }

    protected void chkblank_Click(object sender, ImageClickEventArgs e)
    {
        AApproval.Visible = true;
        ImageButton chkrow = (ImageButton)sender;
        GridViewRow gv_Item = (GridViewRow)chkrow.NamingContainer;
        int index = gv_Item.RowIndex;
        HiddenField buyerid = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("hiddenBuyerid");
        HiddenField hiddenStyleId = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("hiddenStyleId");
        HiddenField hiddenDTTM = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("HiddenDTTM");
        Label lblkeyNumber = (Label)GridAccessoryAproval.Rows[index].FindControl("lblkeyNumber");
        HiddenField HiddenAcc_id = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("HiddenACCessoryId");
        Label reason = (Label)GridAccessoryAproval.Rows[index].FindControl("lblReason");
        HiddenField HReq_No = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("HReq_No");
        Label lblCurrentReqQty = (Label)GridAccessoryAproval.Rows[index].FindControl("lblCurrentReqQty");
        HiddenField HGroupAccessory = (HiddenField)GridAccessoryAproval.Rows[index].FindControl("HGroupAccessory");

        if (chkrow.ImageUrl == ImageFillPath)
        {
            chkrow.ImageUrl = ImageBlankPath;
        }
        else
        {
            chkrow.ImageUrl = ImageFillPath;
            if (reason.Text == "Extra Order")
            {
                //string url = "/ExportOrder/Popup/BudgetingGrid_BuyerOrder.aspx?Buyer=" + buyerid.Value + "&StyleNo=" + hiddenStyleId.Value + "&KeyNo=" + lblkeyNumber.Text + "&Acc_id=" + HiddenAcc_id.Value + "&Type=A&mode=Update &Req_No=" + HReq_No.Value + "&EcurQty=" + lblCurrentReqQty.Text + "&GroupAccessory=" + HGroupAccessory.Value + "";
                //string s = "window.open('" + url + "', 'popup_window', 'width=1260,height=200,left=100,top=300,resizable=yes');";
                //ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                string[] ArrVal = new string[] { buyerid.Value, hiddenStyleId.Value, lblkeyNumber.Text, HiddenAcc_id.Value, "A", "Update", HReq_No.Value, lblCurrentReqQty.Text, HGroupAccessory.Value };
                Session["AprVal"] = ArrVal;
                RadWindowManager5.Windows[0].VisibleOnPageLoad = true;

            }
        }

    }

    protected void btnQuit_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterClientScriptBlock(Page.GetType(), "script", "window.close();", true);
    }

    protected void GridAccessoryAproval_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Build custom header.
                GridView oGridView = (GridView)sender;
                GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell oTableCell = new TableCell();

                //Add Select 
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Select</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Req No.<br>Req Date</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Buyer</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Style</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Item</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Order Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Avg.</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Budget</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Conv. Unit</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Extra Above Prescribe Limit</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Requisition Qty</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Extra Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Reason</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Remarks</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);


                oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
            }
        }
        catch
        {
        }
    }

    protected void GridAccessoryAproval_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridAccessoryAproval.PageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["AccReqApproval"];
        GridAccessoryAproval.DataSource = dt;
        GridAccessoryAproval.DataBind();
    }
    #endregion
    #region Accessory Purchase Order Approval(1) & Fabric Purchase Order Approval(2)
    private void dispAssessoryPurchaseOrderpproval(string ProcName, string CompCode, string Uname)
    {

        try
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            param[0].Value = CompCode;
            param[1] = new SqlParameter("@Username", SqlDbType.VarChar);
            param[1].Value = Uname;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
            if (dt.Rows.Count > 0)
            {

                GridAccessoryPOA.DataSource = dt;
                ViewState["AccPurchaseOrderApproval"] = dt;
                GridAccessoryPOA.DataBind();
            }
            else
            {
                AApproval.Visible = false;
                AGRNApproval.Visible = false;
                DivAccessoryPurchaseApproval.Visible = true;
                dt.Rows.Add(dt.NewRow());
                GridAccessoryPOA.DataSource = dt;
                GridAccessoryPOA.DataBind();
                int totalcolums = GridAccessoryPOA.Rows[0].Cells.Count;
                GridAccessoryPOA.Rows[0].Cells.Clear();
                GridAccessoryPOA.Rows[0].Cells.Add(new TableCell());
                GridAccessoryPOA.Rows[0].Cells[0].ColumnSpan = totalcolums;
                GridAccessoryPOA.Rows[0].Cells[0].Text = "No Data Found";

            }
        }
        catch
        { }
    }

    private void dispFabricPurchaseOrderpproval(string ProcName, string CompCode, string Username)
    {

        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Value = CompCode;
        param[1] = new SqlParameter("@Username", SqlDbType.VarChar);
        param[1].Value = Username;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
        if (dt.Rows.Count > 0)
        {

            GridAccessoryPOA.DataSource = dt;
            ViewState["FabricPurchaseOrderApproval"] = dt;
            GridAccessoryPOA.DataBind();
        }
        else
        {
            AApproval.Visible = false;
            AGRNApproval.Visible = false;
            DivAccessoryPurchaseApproval.Visible = true;
            dt.Rows.Add(dt.NewRow());
            GridAccessoryPOA.DataSource = dt;
            GridAccessoryPOA.DataBind();
            int totalcolums = GridAccessoryPOA.Rows[0].Cells.Count;
            GridAccessoryPOA.Rows[0].Cells.Clear();
            GridAccessoryPOA.Rows[0].Cells.Add(new TableCell());
            GridAccessoryPOA.Rows[0].Cells[0].ColumnSpan = totalcolums;
            GridAccessoryPOA.Rows[0].Cells[0].Text = "No Data Found";

        }
    }

    protected void btnAccessoryPOA_Click(object sender, EventArgs e)
    {
        try
        {
            if (GridAccessoryPOA.Rows.Count == 1)
            {
                DivAccessoryPurchaseApproval.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('No Any Record Left To Approve.')", true);
                return;
            }
            if (DropSelection.SelectedValue == "1")
            {
                ApprovalAccessoryOrderFabricOrderApprovalUpdate("SP_AccPurOrderUpdate");
                AApproval.Visible = false;
                AGRNApproval.Visible = false;
                DivBOMRateUpdation.Visible = false;
                DivAccessoryPurchaseApproval.Visible = true;
                dispAssessoryPurchaseOrderpproval("SP_AccPurchaseOrderAprval", Session["CookieConnection"].ToString(), Session["LoginName"].ToString());  //Accessory purchase Order Approval


            }
            else if (DropSelection.SelectedValue == "2")
            {
                ApprovalAccessoryOrderFabricOrderApprovalUpdate("SP_FabPurOrderUpdate");
                AApproval.Visible = false;
                AGRNApproval.Visible = false;
                DivBOMRateUpdation.Visible = false;
                DivAccessoryPurchaseApproval.Visible = true;
                dispFabricPurchaseOrderpproval("SP_FabricPurchaseOrderAprval", Session["CookieConnection"].ToString(), Session["LoginName"].ToString());  //Fabric Purchase Order Approval
            }

        }
        catch
        { }



    }

    protected void ApprovalAccessoryOrderFabricOrderApprovalUpdate(string procname)
    {
        try
        {
            int ret = 0;

            string Winusername = "";
            Winusername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            GetComputer_LanIP();
            foreach (GridViewRow row in GridAccessoryPOA.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {

                    Label PoNo = (Label)row.Cells[0].FindControl("lblPONOFPP");
                    //ImageButton img = (ImageButton)row.Cells[15].FindControl("imgACCPOA");
                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {
                        SqlParameter[] param = new SqlParameter[5];
                        param[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        param[0].Value = Session["CookieConnection"].ToString();

                        param[1] = new SqlParameter("@Po_No", SqlDbType.VarChar);
                        param[1].Value = PoNo.Text;

                        param[2] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                        param[2].Value = Winusername;

                        param[3] = new SqlParameter("@UserName", SqlDbType.VarChar);
                        param[3].Value = Session["LoginName"].ToString();

                        param[4] = new SqlParameter("@CompCodeIP", SqlDbType.VarChar);
                        param[4].Value = IP;


                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, procname, param);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Please Check Any Record To Approve.')", true);
                    }

                }
            }

            if (ret != 0)
            {
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Accessory Requsition Approved Successfully.')", true);              
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Approval.Please Try Again..')", true);
            }
        }
        catch
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Updating Record.Please Try Again..')", true);
        }

    }

    //Image Button Cilck Event
    protected void imgACCPOA_Click(object sender, ImageClickEventArgs e)
    {

        DivAccessoryPurchaseApproval.Visible = true;
        ImageButton imgGrnl = (ImageButton)sender;
        GridViewRow GvGRnItem = (GridViewRow)imgGrnl.NamingContainer;
        int index = GvGRnItem.RowIndex;
        if (imgGrnl.ImageUrl == ImageFillPath)
        {
            imgGrnl.ImageUrl = ImageBlankPath;
        }
        else
        {
            imgGrnl.ImageUrl = ImageFillPath;
        }

    }
    //Page Index Evnet
    protected void GridAccessoryPOA_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        if (DropSelection.SelectedValue == "1")
        {
            GridAccessoryPOA.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["AccPurchaseOrderApproval"];
            GridAccessoryPOA.DataSource = dt;
            GridAccessoryPOA.DataBind();
        }
        if (DropSelection.SelectedValue == "2")
        {
            GridAccessoryPOA.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["FabricPurchaseOrderApproval"];
            GridAccessoryPOA.DataSource = dt;
            GridAccessoryPOA.DataBind();
        }

    }
    //Quit Button Event
    protected void btnQuitPOA_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterClientScriptBlock(Page.GetType(), "script", "window.close();", true);
    }
    #endregion
    #region Accessory GRN Approval(3) & Fabric GRN Approval(4)
    private void dispAssessoryGRNApproval(string ProcName, string CompCode)
    {

        try
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            param[0].Value = CompCode;
            param[1] = new SqlParameter("@UserName", SqlDbType.VarChar);
            param[1].Value = Session["LoginName"].ToString();

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
            if (dt.Rows.Count > 0)
            {
                GridAccessoryGRNApproval.DataSource = dt;
                ViewState["AcFabGRN"] = dt;
                GridAccessoryGRNApproval.DataBind();
            }
            else
            {
                AApproval.Visible = false;
                DivAccessoryPurchaseApproval.Visible = false;
                AGRNApproval.Visible = true;
                dt.Rows.Add(dt.NewRow());
                GridAccessoryGRNApproval.DataSource = dt;
                GridAccessoryGRNApproval.DataBind();
                int totalcolums = GridAccessoryGRNApproval.Rows[0].Cells.Count;
                GridAccessoryGRNApproval.Rows[0].Cells.Clear();
                GridAccessoryGRNApproval.Rows[0].Cells.Add(new TableCell());
                GridAccessoryGRNApproval.Rows[0].Cells[0].ColumnSpan = totalcolums;
                GridAccessoryGRNApproval.Rows[0].Cells[0].Text = "No Data Found";
            }
        }
        catch { }
    }

    protected void btnAccessoryGRNApproval_Click(object sender, EventArgs e)
    {
        try
        {
            if (DropSelection.SelectedValue == "3")// For Accessory Grn Approval          
            {
                AccGRNApproval();
            }
            else if (DropSelection.SelectedValue == "4") ///*************Fabric GRN Aproval
            {
                FabricApproval();
            }
        }
        catch
        { }
    }

    public void AccGRNApproval()
    {
        int mvQty = 0, mvCurrQty = 0;
        try
        {
            int ret = 0;
            string mvPo_Id, mvPo_no;
            string Winusername = "";
            Boolean QtyReuseType, QtyDebitType;
            string mvProcess = "Accessory";
            string MvDebitChallanNo, MvGrn_no = "";
            string New_ChallanNo, strissue, Tr, Tr01;
            DataTable Dtissues = new DataTable();
            Winusername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            //IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(Winusername);
            //IPAddress[] addr = ipEntry.AddressList;
            // IP = addr[1].ToString();
            GetComputer_LanIP();
            QtyReuseType = false;
            QtyDebitType = false;
            foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
            {
                //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                if (chk_Row.Checked == true)
                {
                    Label lblReuseQtyGRNA = (Label)row.FindControl("lblReuseQtyGRNA");
                    Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                    if (Convert.ToInt16(lblReuseQtyGRNA.Text) > 0)
                        QtyReuseType = true;
                    if (Convert.ToInt16(lblDebitQtyGRNA.Text) > 0)
                        QtyDebitType = true;
                }
            }
            if (QtyDebitType == true)
                MvDebitChallanNo = AddNewRecord_Accessory(mvProcess, Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")), "DEBIT");
            else
                MvDebitChallanNo = AddNewRecord_Accessory(mvProcess, Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")), "REUSE");
            New_ChallanNo = "";
            if (QtyReuseType == true)
            {
                while ((New_ChallanNo).Trim() == "")
                {
                    strissue = "SELECT * FROM IssueA_M WHERE  compcode='" + Session["CookieConnection"].ToString() + "' and challanno='" + MvDebitChallanNo + "' ";
                    Dtissues = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                    CommandType.Text, strissue).Tables[0];
                    if (Dtissues.Rows.Count > 0)
                    {
                        Tr = MvDebitChallanNo.Substring(0, 5);
                        Tr01 = (MvDebitChallanNo.Substring(6, MvDebitChallanNo.Length - 4)) + 1;

                        Tr = Tr + String.Format(Tr01, "00000");
                        MvDebitChallanNo = Tr;
                    }
                    New_ChallanNo = Check_New_Challan_No((MvDebitChallanNo).Trim(), "Accessory");
                }
                MvDebitChallanNo = New_ChallanNo;
                New_ChallanNo = "";
                DataTable dt = new DataTable();
                int i = 0;

                foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
                {
                    //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                    Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                    HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");
                    Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                    Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                    Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");

                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {
                        mvQty = Convert.ToInt16(lblDebitQtyGRNA.Text);
                        String MvQry = " Select g.po_id, g.PO_NO, sum(isnull(p.rec_qty,0) - isnull(i.Iss_qty,0)) As Qty ";
                        MvQry += " From grn_ACC      G ";
                        MvQry += " Left Join (Select PO_ID, PO_NO, CompCode, Sum(Recvd_qty) As Rec_Qty From grn_Acc Group by PO_ID, PO_NO, CompCode) As P On G.PO_ID = p.po_ID And G.po_no = p.po_no And G.CompCode = p.CompCode ";
                        MvQry += " Left Join (Select PO_ID, PO_NO, CompCode, Sum(qty_Issue) As Iss_Qty From IssueA Where Status In ('Debit Note', 'Reject') Group by PO_ID, PO_NO, CompCode) As I On G.PO_ID = I.po_ID And G.po_no = I.po_no And G.CompCode = I.CompCode ";
                        MvQry += " Where g.GRN_NO = '" + lblGrNOA.Text + "' ";
                        MvQry += " And g.CompCode = '" + Session["CookieConnection"].ToString() + "' ";
                        MvQry += " And g.Id In (" + Hgrnid.Value + ") ";
                        MvQry += " group by g.po_id, g.PO_NO";

                        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                      CommandType.Text, MvQry).Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            while (i < dt.Rows.Count)
                                if (mvQty > 0)
                                    if (Convert.ToInt16(dt.Rows[i]["Qty"].ToString()) > mvQty)
                                    {
                                        mvCurrQty = mvQty;
                                        mvQty = 0;
                                    }
                                    else
                                    {
                                        mvCurrQty = Convert.ToInt16(dt.Rows[i]["Qty"].ToString());
                                        mvQty = mvQty - Convert.ToInt16(dt.Rows[i]["Qty"].ToString());
                                    }
                            mvPo_Id = dt.Rows[i]["po_id"].ToString();
                            mvPo_no = dt.Rows[i]["po_no"].ToString();

                            if (dt.Rows.Count > 0)
                            {
                                mvCurrQty = Convert.ToInt16(mvCurrQty) + Convert.ToInt16(mvQty);
                            }
                            SaveChallan_Accessory(i, MvDebitChallanNo, Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")), mvCurrQty.ToString(), mvPo_no, mvPo_Id, lblVenderGRNA.Text, "Reject", lblGrNOA.Text, Convert.ToDateTime(lblGrnDateA.Text));
                        }

                    }
                }
            }

            foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {

                    //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                    Label lblPOGrnA = (Label)row.FindControl("lblPOGrnA");
                    HiddenField HPOID = (HiddenField)row.FindControl("HPOID");
                    Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                    Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");
                    Label lblFOCQtyA = (Label)row.FindControl("lblFOCQtyA");
                    Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                    Label lblReasonGRnA = (Label)row.FindControl("lblReasonGRnA");
                    Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                    HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");

                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {

                        SqlParameter[] param = new SqlParameter[12];
                        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                        param[0].Value = Session["CookieConnection"].ToString();
                        param[1] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        param[1].Value = Session["CookieConnection"].ToString();
                        param[2] = new SqlParameter("@UserName", SqlDbType.VarChar);
                        param[2].Value = Session["LoginName"].ToString();
                        param[3] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                        param[3].Value = Winusername;
                        param[4] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                        param[4].Value = lblPOGrnA.Text;
                        param[5] = new SqlParameter("@po_ID", SqlDbType.VarChar);
                        param[5].Value = HPOID.Value;
                        param[6] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
                        param[6].Value = lblGrNOA.Text;
                        param[7] = new SqlParameter("@Foc_Qty", SqlDbType.VarChar);
                        param[7].Value = lblFOCQtyA.Text;
                        param[8] = new SqlParameter("@D_Qty", SqlDbType.VarChar);
                        param[8].Value = lblDebitQtyGRNA.Text;
                        param[9] = new SqlParameter("@F_Qty", SqlDbType.VarChar);
                        param[9].Value = lblFOCQtyA.Text;
                        param[10] = new SqlParameter("@Extra_reason", SqlDbType.VarChar);
                        param[10].Value = lblReasonGRnA.Text;
                        param[11] = new SqlParameter("@IdGroup", SqlDbType.VarChar);
                        param[11].Value = Hgrnid.Value;
                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_AccGRNUpdate", param);
                        MvGrn_no = lblPOGrnA.Text;
                    }
                }
            }
            if (MvGrn_no != "")
            {
                GrnUnlockExtra("Accessory", MvGrn_no);
            }
            if (ret != 0)
            {
                dispAssessoryGRNApproval("Sp_AccGRNAprvl", Session["CookieConnection"].ToString());  //Accessory GRN Approval
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);

            }
        }
        catch
        { }
    }

    protected void FabricApproval()
    {
        try
        {
            int ret = 0;
            string Winusername = "";
            Boolean QtyReuseType, QtyDebitType;
            string mvProcess = "Fabric";
            string MvDebitChallanNo, MvGrn_no = "";
            string New_ChallanNo, strissue, Tr, Tr01;
            DataTable DtSelect = new DataTable();
            Decimal mvQty;
            Decimal mvCurrQty = 0;
            string mvPo_Id, mvPo_no;
            DataTable Dtissues = new DataTable();
            Winusername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            //  IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(Winusername);
            // IPAddress[] addr = ipEntry.AddressList;
            //  IP = addr[1].ToString();

            GetComputer_LanIP();
            QtyReuseType = false;
            QtyDebitType = false;
            foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
            {
                //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                if (chk_Row.Checked == true)
                {
                    Label lblReuseQtyGRNA = (Label)row.FindControl("lblReuseQtyGRNA");
                    Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                    if (Convert.ToInt16(lblReuseQtyGRNA.Text) > 0)
                        QtyReuseType = true;
                    if (Convert.ToInt16(lblDebitQtyGRNA.Text) > 0)
                        QtyDebitType = true;
                }
            }
            if (QtyDebitType == true)
                MvDebitChallanNo = AddNewRecord_Fabric(mvProcess, Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")), "DEBIT");
            else
                MvDebitChallanNo = AddNewRecord_Fabric(mvProcess, Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")), "REUSE");
            New_ChallanNo = "";
            if (QtyReuseType == true)
            {
                while ((New_ChallanNo).Trim() == "")
                {
                    strissue = "SELECT * FROM IssueF_M WHERE  compcode='" + Session["CookieConnection"].ToString() + "' and challanno='" + MvDebitChallanNo + "' ";
                    Dtissues = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                    CommandType.Text, strissue).Tables[0];
                    if (Dtissues.Rows.Count > 0)
                    {
                        Tr = MvDebitChallanNo.Substring(0, 5);
                        Tr01 = (MvDebitChallanNo.Substring(6, MvDebitChallanNo.Length - 4)) + 1;
                        Tr = Tr + String.Format(Tr01, "00000");
                        MvDebitChallanNo = Tr;
                    }

                    New_ChallanNo = Check_New_Challan_No((MvDebitChallanNo).Trim(), "Accessory");
                }
                MvDebitChallanNo = New_ChallanNo;
                New_ChallanNo = "";

                foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
                {
                    //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                    Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                    Label lblPOGrnA = (Label)row.FindControl("lblPOGrnA");
                    HiddenField HPOID = (HiddenField)row.FindControl("HPOID");
                    Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                    Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");
                    Label lblFOCQtyA = (Label)row.FindControl("lblFOCQtyA");
                    Label lblReasonGRnA = (Label)row.FindControl("lblReasonGRnA");
                    Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                    HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");

                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {
                        if (Convert.ToInt16(lblDebitQtyGRNA.Text) > 0)
                        {
                            mvQty = Convert.ToDecimal(((Label)row.FindControl("lblDebitQtyGRNA")).Text);
                            String MvQry = "Select g.po_id, g.PO_NO, sum(isnull(p.rec_qty,0) - isnull(i.Iss_qty,0)) As Qty ";
                            MvQry += " From grn_Fab G ";
                            MvQry += " Left Join (Select PO_ID, PO_NO, CompCode, Sum(Recvd_qty) As Rec_Qty From grn_Fab Group by PO_ID, PO_NO, CompCode) As P On G.PO_ID = p.po_ID And G.po_no = p.po_no And G.CompCode = p.CompCode ";
                            MvQry += " Left Join (Select PO_ID, PO_NO, CompCode, Sum(qty_Issue) As Iss_Qty From IssueF Where Status In ('Debit Note', 'Reject') Group by PO_ID, PO_NO, CompCode) As I On G.PO_ID = I.po_ID And G.po_no = I.po_no And G.CompCode = I.CompCode ";
                            MvQry += "Where g.GRN_NO = '" + ((Label)row.FindControl("lblGrNOA")).Text + "' ";
                            MvQry += " And g.CompCode = '" + Session["CookieConnection"].ToString() + "' ";
                            MvQry += " And g.Id In (" + ((HiddenField)row.FindControl("Hgrnid")).Value + ") ";
                            MvQry += " group by g.po_id, g.PO_NO";
                            DtSelect = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                        CommandType.Text, MvQry).Tables[0];
                            int i = 0;
                            while (i < DtSelect.Rows.Count)
                            {
                                if (Convert.ToInt16(mvQty) > 0)
                                    if (Convert.ToDecimal(DtSelect.Rows[i]["Qty"].ToString()) > Convert.ToInt16(mvQty))
                                    {
                                        mvCurrQty = mvQty;
                                        mvQty = 0;
                                    }
                                    else
                                    {
                                        mvCurrQty = Convert.ToDecimal(DtSelect.Rows[i]["Qty"].ToString());
                                        mvQty = mvQty - Convert.ToInt16(DtSelect.Rows[i]["Qty"].ToString());
                                    }
                                mvPo_Id = DtSelect.Rows[i]["po_id"].ToString().Trim();
                                mvPo_no = DtSelect.Rows[i]["po_no"].ToString();
                                SaveChallan_Fabric(i, Winusername, MvDebitChallanNo, mvCurrQty);
                                i++;
                            }
                        }

                    }
                }
            }

            foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
            {
                //ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                Label lblPOGrnA = (Label)row.FindControl("lblPOGrnA");
                HiddenField HPOID = (HiddenField)row.FindControl("HPOID");
                Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");
                Label lblFOCQtyA = (Label)row.FindControl("lblFOCQtyA");
                Label lblReasonGRnA = (Label)row.FindControl("lblReasonGRnA");
                Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");

                CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                if (chk_Row.Checked == true)
                {

                    SqlParameter[] param = new SqlParameter[13];
                    param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    param[0].Value = Session["CookieConnection"].ToString();
                    param[1] = new SqlParameter("@Compname", SqlDbType.VarChar);
                    param[1].Value = Session["CookieConnection"].ToString();
                    param[2] = new SqlParameter("@UserName", SqlDbType.VarChar);
                    param[2].Value = Session["LoginName"].ToString();
                    param[3] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                    param[3].Value = Winusername;
                    param[4] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                    param[4].Value = MvDebitChallanNo;
                    param[5] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                    param[5].Value = lblPOGrnA.Text;
                    param[6] = new SqlParameter("@po_ID", SqlDbType.VarChar);
                    param[6].Value = HPOID.Value;
                    param[7] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
                    param[7].Value = lblGrNOA.Text;
                    param[8] = new SqlParameter("@Foc_Qty", SqlDbType.VarChar);
                    param[8].Value = lblFOCQtyA.Text;
                    param[9] = new SqlParameter("@D_Qty", SqlDbType.VarChar);
                    param[9].Value = lblDebitQtyGRNA.Text;
                    param[10] = new SqlParameter("@F_Qty", SqlDbType.VarChar);
                    param[10].Value = lblFOCQtyA.Text;
                    param[11] = new SqlParameter("@Extra_reason", SqlDbType.VarChar);
                    param[11].Value = lblReasonGRnA.Text;
                    param[12] = new SqlParameter("@IdGroup", SqlDbType.VarChar);
                    param[12].Value = Hgrnid.Value;
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_FabGRNUpdate", param);
                    MvGrn_no = lblPOGrnA.Text;

                }
            }

            if (MvGrn_no != "")
            {
                GrnUnlockExtra("Fabric", MvGrn_no);
            }
            if (ret != 0)
            {
                dispAssessoryGRNApproval("Sp_FabGRNAprvl", Session["CookieConnection"].ToString());  //Fabric GRN Approval
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
            }
        }
        catch
        { }
    }

    protected void imgeAGrnApproval_Click(object sender, ImageClickEventArgs e)
    {

        AGRNApproval.Visible = true;
        ImageButton imgGrnl = (ImageButton)sender;
        GridViewRow GvGRnItem = (GridViewRow)imgGrnl.NamingContainer;
        int index = GvGRnItem.RowIndex;
        Label lblGrNOA = (Label)GridAccessoryGRNApproval.Rows[index].FindControl("lblGrNOA");


        foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
        {

            Label lblGrNOA1 = (Label)row.FindControl("lblGrNOA");
            ImageButton imgeAGrnApproval = (ImageButton)row.FindControl("imgeAGrnApproval");

            if (lblGrNOA.Text == lblGrNOA1.Text)
            {
                if (imgeAGrnApproval.ImageUrl == ImageFillPath)
                    imgeAGrnApproval.ImageUrl = ImageBlankPath;
                else
                    imgeAGrnApproval.ImageUrl = ImageFillPath;
            }
            else
                imgeAGrnApproval.ImageUrl = ImageBlankPath;
        }


    }

    protected void GridAccessoryGRNApproval_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridAccessoryGRNApproval.PageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["AcFabGRN"];
        GridAccessoryGRNApproval.DataSource = dt;
        GridAccessoryGRNApproval.DataBind();
    }

    protected void btnAccessoryGRNApprovalQuit_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterClientScriptBlock(Page.GetType(), "script", "window.close();", true);
    }

    public void GrnUnlockExtra(string MvType, string Grn_no)
    {
        try
        {
            int ret;
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            param[0].Value = Session["CookieConnection"].ToString();
            param[1] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
            param[1].Value = Grn_no;
            param[2] = new SqlParameter("@Type", SqlDbType.VarChar);
            param[2].Value = MvType;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_AccGrnUnlockExtraUpDate", param);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Accessory Requsition Approved Successfully.')", true);
            }
        }
        catch (Exception EX)
        {
            Console.Write(EX.ToString());
        }
    }

    public string AddNewRecord_Accessory(string mvProcess, DateTime DD, string MvType)
    {

        string ReqNo_Start, Opl = "", Pre_Fix, ComVal, ip, str;
        DataTable dt = new DataTable();

        if (DD.Month > 3)
        {
            Opl = (DD.Year - 1).ToString().Substring(2);
        }

        if (Opl.Length == 1)
        {
            Opl = "0" + Opl;
        }

        if (rdGRNApproval.SelectedValue == "1")
        {
            if (mvProcess == "GREY")
            {
                Pre_Fix = "DG" + Opl + "-";

            }
            else
            {
                Pre_Fix = "DP" + Opl + "-";
            }

            ip = "0";
            dt = new DataTable();
            str = "select challanno from IssueA where  compcode = '" + Session["CookieConnection"].ToString() + "' and left(challanno,5) = '" + Pre_Fix + "' order by challanno desc";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                            CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ip = dt.Rows[0]["challanno"].ToString().Substring(5);
            }

            if (Convert.ToInt16(ip) == 0)
            {
                ReqNo_Start = "0";
                str = "";
                str = "Select Issue_No_Start As ReqNo_Start From Premises Where ID = 1";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                  CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    ReqNo_Start = dt.Rows[0]["ReqNo_Start"].ToString();
                }

                ip = dt.Rows[0]["ReqNo_Start"].ToString();
            }
            else
            {
                ip = ip + 1;
            }
            ComVal = Pre_Fix + string.Format(ip, "00000");
            return ComVal;
        }
        else
            if (mvProcess == "GREY")
            {
                Pre_Fix = "G" + Opl + "-";
            }
            else
            {
                Pre_Fix = "P" + Opl + "-";
            }

        ip = "0";
        str = "select challanno from IssueA where  compcode = '" + Session["CookieConnection"].ToString() + "' and left(challanno,4) = '" + Pre_Fix + "' order by challanno desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                   CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ip = dt.Rows[0]["challanno"].ToString().Substring(5);
        }

        if (ip == "0")
        {
            ReqNo_Start = "0";

            str = "Select Issue_No_Start As ReqNo_Start From Premises Where ID = '" + Session["PrmisesID"].ToString() + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                     CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["ReqNo_Start"] != null)
                {
                    ReqNo_Start = dt.Rows[0]["ReqNo_Start"].ToString();
                }

                ip = dt.Rows[0]["ReqNo_Start"].ToString();
            }
        }
        else
        {
            ip = (Convert.ToInt16(ip) + 1).ToString();
        }

        ComVal = Pre_Fix + ip;
        return ComVal;

    }

    public string Check_New_Challan_No(string Challan_No, string MatType)
    {
        string str;

        if (MatType == "Fabric")
        {

            str = "if not Exists (Select * from IssueF_M where ChallanNo = '" + (Challan_No).Trim() + "' and CompCode = '" + Session["CookieConnection"].ToString() + "'";
            str += "Insert Into IssueF_M (ChallanNo, CompCode) Values ('" + (Challan_No).Trim() + "','" + Session["CookieConnection"].ToString() + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }
        else
        {
            str = "if not Exists (Select * from IssueA_M where ChallanNo = '" + (Challan_No).Trim() + "' and CompCode = '" + Session["CookieConnection"].ToString() + "'";
            str = "Insert Into IssueA_M (ChallanNo, CompCode) Values ('" + (Challan_No).Trim() + "','" + Session["CookieConnection"].ToString() + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }
        return Challan_No;

    }

    public void SaveChallan_Fabric(int i, string Winusername, string MvDebitChallanNo, Decimal mvCurrQty)
    {

        int ret = 0;
        foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {

                ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                Label lblPOGrnA = (Label)row.FindControl("lblPOGrnA");
                HiddenField HPOID = (HiddenField)row.FindControl("HPOID");
                Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");
                Label lblFOCQtyA = (Label)row.FindControl("lblFOCQtyA");
                Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                Label lblReasonGRnA = (Label)row.FindControl("lblReasonGRnA");
                Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");
                HiddenField HKey_Number = (HiddenField)row.FindControl("HKey_Number");
                HiddenField HFid = (HiddenField)row.FindControl("HFid");
                HiddenField HPid = (HiddenField)row.FindControl("HPid");
                HiddenField Hcid = (HiddenField)row.FindControl("Hcid");
                HiddenField Hqid = (HiddenField)row.FindControl("Hqid");
                HiddenField Himport = (HiddenField)row.FindControl("Himport");
                HiddenField HUOMID = (HiddenField)row.FindControl("HUOMID");
                HiddenField HBuyerID = (HiddenField)row.FindControl("HBuyerID");
                HiddenField HSty_id = (HiddenField)row.FindControl("HSty_id");
                Label lblUOMGRNA = (Label)row.FindControl("lblUOMGRNA");
                Label lblrate = (Label)row.FindControl("lblrate");
                Label lblProcessGRNA = (Label)row.FindControl("lblProcessGRNA");
                Label lblStyleNoGRNA = (Label)row.FindControl("lblStyleNoGRNA");
                Label lblBuyerGRNA = (Label)row.FindControl("lblBuyerGRNA");

                SqlParameter[] param = new SqlParameter[27];
                param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                param[0].Value = Session["CookieConnection"].ToString();
                param[1] = new SqlParameter("@Compname", SqlDbType.VarChar);
                param[1].Value = Session["CookieConnection"].ToString();
                param[2] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                param[2].Value = HFid.Value;
                param[3] = new SqlParameter("@Print", SqlDbType.VarChar);
                param[3].Value = HPid.Value;
                param[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                param[4].Value = Hcid.Value;
                param[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
                param[5].Value = Hqid.Value;
                param[6] = new SqlParameter("@Import", SqlDbType.VarChar);
                param[6].Value = Himport.Value;
                param[7] = new SqlParameter("@UOM", SqlDbType.VarChar);
                param[7].Value = HUOMID.Value;
                param[8] = new SqlParameter("@Rate", SqlDbType.VarChar);
                param[8].Value = lblrate.Text;
                param[9] = new SqlParameter("@Process", SqlDbType.VarChar);
                param[9].Value = lblProcessGRNA.Text;
                param[10] = new SqlParameter("@ProcessWF", SqlDbType.VarChar);
                param[10].Value = "";
                param[11] = new SqlParameter("@grn_NO", SqlDbType.VarChar);
                param[11].Value = lblGrNOA.Text;
                param[12] = new SqlParameter("@STYLE", SqlDbType.VarChar);
                param[12].Value = HSty_id.Value;
                param[13] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                param[13].Value = HBuyerID.Value;
                param[14] = new SqlParameter("@Company", SqlDbType.VarChar);
                param[14].Value = Session["CompanyID"].ToString();
                param[15] = new SqlParameter("@Premises", SqlDbType.VarChar);
                param[15].Value = Session["PremisesR"].ToString();
                param[16] = new SqlParameter("@UserName", SqlDbType.VarChar);
                param[16].Value = Session["LoginName"].ToString();
                param[17] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                param[17].Value = Winusername;
                param[18] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[18].Value = MvDebitChallanNo;
                param[19] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                param[19].Value = lblPOGrnA.Text;
                param[20] = new SqlParameter("@po_ID", SqlDbType.VarChar);
                param[20].Value = HPOID.Value;
                param[21] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
                param[21].Value = lblGrNOA.Text;
                param[22] = new SqlParameter("@D_Grn_dt", SqlDbType.DateTime);
                param[22].Value = lblGrnDateA.Text;
                param[23] = new SqlParameter("@sname", SqlDbType.VarChar);
                param[23].Value = 0;
                param[24] = new SqlParameter("@l_size", SqlDbType.VarChar);
                param[24].Value = 0;
                param[25] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param[25].Value = HKey_Number.Value;
                param[26] = new SqlParameter("@mvCurrQty", SqlDbType.VarChar);
                param[26].Value = mvCurrQty;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_FabGRNUSaveChallan", param);

            }
        }
    }

    public string AddNewRecord_Fabric(string mvProcess, DateTime DD, string MvType)
    {
        string str;
        string Opl = "", Pre_Fix, ComVal;
        string ip, ReqNo_Start;
        if ((DD).Month > 3)
        {
            Opl = (DD.Year - 1).ToString().Substring(2);
        }
        if ((Opl).Length == 1)
            Opl = "0" + Opl;
        if ((MvType).Trim() == "DEBIT")
        {
            if ((mvProcess).Trim().ToUpper() == "GREY")
                Pre_Fix = "DG" + Opl + "-";
            else
                Pre_Fix = "DP" + Opl + "-";
            ip = "0";
            DataTable dt = new DataTable();
            str = "select challanno from IssueF where  compcode = '" + Session["CookieConnection"].ToString() + "' and left(challanno,5) = '" + Pre_Fix + "' order by challanno desc";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                      CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ip = dt.Rows[0]["challanno"].ToString().Substring(5);
            }
            ReqNo_Start = "0";
            if (ip == "0")
            {
                str = "Select Issue_No_Start As ReqNo_Start From Premises  Where ID =" + Session["CompanyID"].ToString() + "";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                     CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["ReqNo_Start"] != null)
                        ReqNo_Start = dt.Rows[0]["ReqNo_Start"].ToString();
                }
                ip = ReqNo_Start;
            }
            else
            {
                ip = (Convert.ToInt16(ip) + 1).ToString();
            }
            ComVal = Pre_Fix + string.Format(ip, "00000");
            return ComVal;
        }

        else
        {
            if (mvProcess.Trim().ToUpper() == "GREY")
                Pre_Fix = "G" + Opl + "-";
            else
                Pre_Fix = "P" + Opl + "-";
            ip = "0";
            DataTable dt = new DataTable();
            str = "select challanno from IssueF where  compcode = '" + Session["CookieConnection"].ToString() + "' and left(challanno,4) = '" + Pre_Fix + "' order by challanno desc";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                         CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                ip = dt.Rows[0]["challanno"].ToString().Substring(5);
            if (ip == "0")
            {
                ReqNo_Start = "0";
                str = "Select Issue_No_Start As ReqNo_Start From Premises Where ID = " + Session["CompanyID"].ToString() + " ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                                       CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                    if (dt.Rows[0]["ReqNo_Start"] != null)
                    {
                        ReqNo_Start = dt.Rows[0]["ReqNo_Start"].ToString();
                    }
                ip = ReqNo_Start;
            }
            else
                ip = (Convert.ToInt16(ip) + 1).ToString();
            ComVal = Pre_Fix + String.Format(ip, "00000");
            return ComVal;

        }

    }

    public void SaveChallan_Accessory(int MvRow, string MvChallanNo, DateTime DD, string mvQty, string mvPo_no, string mvPo_Id, string MvVendor, string MvStatus, string MvGrn_no, DateTime MvGrn_dt)
    {
        string mvCurrQty = mvQty;
        int ret = 0;
        foreach (GridViewRow row in GridAccessoryGRNApproval.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {

                ImageButton img = (ImageButton)row.FindControl("imgeAGrnApproval");
                Label lblPOGrnA = (Label)row.FindControl("lblPOGrnA");
                HiddenField HPOID = (HiddenField)row.FindControl("HPOID");
                Label lblGrNOA = (Label)row.FindControl("lblGrNOA");
                Label lblGrnDateA = (Label)row.FindControl("lblGrnDateA");
                Label lblFOCQtyA = (Label)row.FindControl("lblFOCQtyA");
                Label lblDebitQtyGRNA = (Label)row.FindControl("lblDebitQtyGRNA");
                Label lblReasonGRnA = (Label)row.FindControl("lblReasonGRnA");
                Label lblVenderGRNA = (Label)row.FindControl("lblVenderGRNA");
                HiddenField Hgrnid = (HiddenField)row.FindControl("Hgrnid");
                HiddenField HKey_Number = (HiddenField)row.FindControl("HKey_Number");
                HiddenField HFid = (HiddenField)row.FindControl("HFid");
                HiddenField HPid = (HiddenField)row.FindControl("HPid");
                HiddenField Hcid = (HiddenField)row.FindControl("Hcid");
                HiddenField Hqid = (HiddenField)row.FindControl("Hqid");
                HiddenField Himport = (HiddenField)row.FindControl("Himport");
                HiddenField HUOMID = (HiddenField)row.FindControl("HUOMID");
                HiddenField HBuyerID = (HiddenField)row.FindControl("HBuyerID");
                HiddenField HSty_id = (HiddenField)row.FindControl("HSty_id");
                Label lblUOMGRNA = (Label)row.FindControl("lblUOMGRNA");
                Label lblrate = (Label)row.FindControl("lblrate");
                Label lblProcessGRNA = (Label)row.FindControl("lblProcessGRNA");
                Label lblStyleNoGRNA = (Label)row.FindControl("lblStyleNoGRNA");
                Label lblBuyerGRNA = (Label)row.FindControl("lblBuyerGRNA");

                SqlParameter[] param = new SqlParameter[25];
                param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                param[0].Value = Session["CookieConnection"].ToString();
                param[1] = new SqlParameter("@Compname", SqlDbType.VarChar);
                param[1].Value = Session["CookieConnection"].ToString();
                param[2] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                param[2].Value = HFid.Value;
                param[3] = new SqlParameter("@Type", SqlDbType.VarChar);
                param[3].Value = HPid.Value;
                param[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                param[4].Value = Hqid.Value;
                param[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                param[5].Value = Hcid.Value;
                param[6] = new SqlParameter("@Import", SqlDbType.VarChar);
                param[6].Value = Himport.Value;
                param[7] = new SqlParameter("@UOM", SqlDbType.VarChar);
                param[7].Value = HUOMID.Value;
                param[8] = new SqlParameter("@Rate", SqlDbType.VarChar);
                param[8].Value = lblrate.Text;
                param[9] = new SqlParameter("@Process", SqlDbType.VarChar);
                param[9].Value = lblProcessGRNA.Text;
                param[10] = new SqlParameter("@grn_NO", SqlDbType.VarChar);
                param[10].Value = lblGrNOA.Text;
                param[11] = new SqlParameter("@STYLE", SqlDbType.VarChar);
                param[11].Value = HSty_id.Value;
                param[12] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                param[12].Value = HBuyerID.Value;
                param[13] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                param[13].Value = HBuyerID.Value;
                param[14] = new SqlParameter("@Status", SqlDbType.VarChar);
                param[14].Value = MvStatus;
                param[15] = new SqlParameter("@Company", SqlDbType.VarChar);
                param[15].Value = Session["CompanyID"].ToString();
                param[16] = new SqlParameter("@Premises", SqlDbType.VarChar);
                param[16].Value = Session["PremisesR"].ToString();
                param[17] = new SqlParameter("@UserName", SqlDbType.VarChar);
                param[17].Value = Session["LoginName"].ToString();
                param[18] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                param[18].Value = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                param[19] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[19].Value = MvChallanNo;
                param[20] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                param[20].Value = lblPOGrnA.Text;
                param[21] = new SqlParameter("@po_ID", SqlDbType.VarChar);
                param[21].Value = HPOID.Value;
                param[22] = new SqlParameter("@D_Grn_no", SqlDbType.VarChar);
                param[22].Value = lblGrNOA.Text;
                param[23] = new SqlParameter("@D_Grn_dt", SqlDbType.DateTime);
                param[23].Value = lblGrnDateA.Text;
                param[24] = new SqlParameter("@mvCurrQty", SqlDbType.VarChar);
                param[24].Value = mvCurrQty;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_AccGRNUSaveChallan", param);

            }
        }


    }

    protected void RadAjaxManager1_AjaxRequest(object sender, AjaxRequestEventArgs e)
    {
        dispAssessoryApproval();
    }
    #endregion
    #region BOM Rate Updation(5)
    private void dispBOMRateUpdation(string ProcName, string CompCode)
    {

        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Value = CompCode;
        param[1] = new SqlParameter("@UserName", SqlDbType.VarChar);
        param[1].Value = Session["LoginName"].ToString();

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
        if (dt.Rows.Count > 0)
        {

            GridBOMRateUpdation.DataSource = dt;
            ViewState["BOM"] = dt;
            GridBOMRateUpdation.DataBind();
        }
        else
        {
            AApproval.Visible = false;
            AGRNApproval.Visible = false;
            DivAccessoryPurchaseApproval.Visible = false;
            dt.Rows.Add(dt.NewRow());
            GridBOMRateUpdation.DataSource = dt;
            GridBOMRateUpdation.DataBind();
            int totalcolums = GridBOMRateUpdation.Rows[0].Cells.Count;
            GridBOMRateUpdation.Rows[0].Cells.Clear();
            GridBOMRateUpdation.Rows[0].Cells.Add(new TableCell());
            GridBOMRateUpdation.Rows[0].Cells[0].ColumnSpan = totalcolums;
            GridBOMRateUpdation.Rows[0].Cells[0].Text = "No Data Found";

        }
    }

    protected void BtnBOMApproval_Click(object sender, EventArgs e)
    {
        try
        {
            if (GridBOMRateUpdation.Rows.Count == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('No Any Record Left To Approve.')", true);
                return;
            }
            int ret = 0;
            string Winusername = "";
            Winusername = System.Security.Principal.WindowsIdentity.GetCurrent().Name;

            GetComputer_LanIP();
            foreach (GridViewRow row in GridBOMRateUpdation.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    Label lblVender = (Label)row.Cells[0].FindControl("lblVendorBOMUP");
                    Label lblrate = (Label)row.Cells[0].FindControl("lblRateBOmUP");
                    HiddenField HiddenBOMID = (HiddenField)row.Cells[0].FindControl("HiddenBOMID");
                    //ImageButton img = (ImageButton)row.Cells[12].FindControl("imgBOMrateUpdation");
                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    if (chk_Row.Checked == true)
                    {
                        SqlParameter[] param = new SqlParameter[6];

                        param[0] = new SqlParameter("@UserName", SqlDbType.VarChar);
                        param[0].Value = Session["LoginName"].ToString();

                        param[1] = new SqlParameter("@WinUserName", SqlDbType.VarChar);
                        param[1].Value = Winusername;

                        param[2] = new SqlParameter("@CompCodeIP", SqlDbType.VarChar);
                        param[2].Value = IP;

                        param[3] = new SqlParameter("@ID", SqlDbType.VarChar);
                        param[3].Value = HiddenBOMID.Value;

                        param[4] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        param[4].Value = lblrate.Text;

                        param[5] = new SqlParameter("@Rate_Vendor", SqlDbType.VarChar);
                        param[5].Value = lblVender.Text;




                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_BomUpdate", param);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Please Check Any Record To Approve.')", true);
                    }

                }
            }

            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Accessory Requsition Approved Successfully.')", true);
                AApproval.Visible = false;
                DivAccessoryPurchaseApproval.Visible = false;
                AGRNApproval.Visible = false;
                DivBOMRateUpdation.Visible = true;
                dispBOMRateUpdation("Sp_BOMRateUpdation", Session["CookieConnection"].ToString());  //BOM Rate Updation
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Approval.Please Try Again..')", true);
            }
        }
        catch
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Updating Record.Please Try Again..')", true);
        }

    }

    protected void BtnBOmQuitApproval_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterClientScriptBlock(Page.GetType(), "script", "window.close();", true);
    }

    protected void imgBOMrateUpdation_Click(object sender, ImageClickEventArgs e)
    {

        DivBOMRateUpdation.Visible = true;
        ImageButton imgGrnl = (ImageButton)sender;
        GridViewRow GvGRnItem = (GridViewRow)imgGrnl.NamingContainer;
        int index = GvGRnItem.RowIndex;
        if (imgGrnl.ImageUrl == ImageFillPath)
        {
            imgGrnl.ImageUrl = ImageBlankPath;
        }
        else
        {
            imgGrnl.ImageUrl = ImageFillPath;
        }


    }

    protected void GridBOMRateUpdation_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridBOMRateUpdation.PageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["BOM"];
        GridBOMRateUpdation.DataSource = dt;
        GridBOMRateUpdation.DataBind();
    }
    #endregion
    #region Fab Req Approval(6)
    protected void BtnApproveFabReq_Click(object sender, EventArgs e)
    {
        int ret = 0;
        try
        {
            string str;
            foreach (GridViewRow row in GrdFabRequision.Rows)
            {
                //ImageButton img = (ImageButton)row.FindControl("ImgFabReq");
                Label LblReq_No = (Label)row.FindControl("LblReq_No");
                CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");

                TextBox Txt_BudRate = (TextBox)row.FindControl("Txt_BudRate");
                TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                HiddenField HFabID = (HiddenField)row.FindControl("HFabID");
                HiddenField HPrint = (HiddenField)row.FindControl("HPrint");
                HiddenField HColour = (HiddenField)row.FindControl("HColour");
                HiddenField HQuality = (HiddenField)row.FindControl("HQuality");
                Label LblAllowedPer = (Label)row.FindControl("LblAllowedPer");
                TextBox txtExtraPer = (TextBox)row.FindControl("txtExtraPer");
                Label lbl_BudRate = (Label)row.FindControl("lbl_BudRate");


                if (chk_Row.Checked == true)
                {


                    str = "Update req_Fab Set QtyApproval =8 ,Bud_Rate=" + Txt_BudRate.Text + ", Approval_Remark='" + txtRemarks.Text + "' ,[Extra%]=" + txtExtraPer.Text + " where Req_No =  '" + LblReq_No.Text + "' AND CompCode='" + Session["CookieConnection"].ToString() + "' ";
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    SqlParameter[] paramsToStore = new SqlParameter[15];

                    paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
                    paramsToStore[0].Value = LblReq_No.Text;

                    paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
                    paramsToStore[1].Size = 50;
                    paramsToStore[1].Value = HFabID.Value;

                    paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
                    paramsToStore[2].Size = 50;
                    paramsToStore[2].Value = HPrint.Value;
                    paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
                    paramsToStore[3].Size = 50;
                    paramsToStore[3].Value = HColour.Value;
                    paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
                    paramsToStore[4].Size = 50;
                    paramsToStore[4].Value = HQuality.Value;

                    paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[5].Size = 50;
                    paramsToStore[5].Value = 0;

                    paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
                    paramsToStore[6].Size = 50;
                    paramsToStore[6].Value = 0;

                    paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                    paramsToStore[7].Size = 50;
                    paramsToStore[7].Value = "F";

                    paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
                    paramsToStore[8].Size = 50;
                    paramsToStore[8].Value = LblAllowedPer.Text;

                    paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
                    paramsToStore[9].Size = 50;
                    paramsToStore[9].Value = txtExtraPer.Text;

                    paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
                    paramsToStore[10].Size = 50;
                    paramsToStore[10].Value = lbl_BudRate.Text;

                    paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
                    paramsToStore[11].Size = 50;
                    paramsToStore[11].Value = Txt_BudRate.Text;

                    paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
                    paramsToStore[12].Size = 50;
                    paramsToStore[12].Value = txtRemarks.Text;

                    paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[13].Size = 50;
                    paramsToStore[13].Value = Session["LoginName"].ToString();

                    paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
                    paramsToStore[14].Size = 50;
                    paramsToStore[14].Value = Session["CurrentIP"].ToString();

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

                }
            }

            if (ret != 0)
            {
                BindFabrequisionGrid("Sp_FabrequisionApproval", Session["CookieConnection"].ToString(), Session["UID"].ToString());  ///Fabric Requision Updation      
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
            }

        }
        catch { }
    }

    private void BindFabrequisionGrid(string ProcName, string CompCode, string UserID)
    {

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Size = 50;
        param[0].Value = CompCode;
        param[1] = new SqlParameter("@UID", SqlDbType.NVarChar);
        param[1].Size = 50;
        param[1].Value = UserID;
        param[2] = new SqlParameter("@Req_No", SqlDbType.NVarChar);
        param[2].Size = 50;
        param[2].Value = Req_No;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            GrdFabRequision.DataSource = dt;
            ViewState["Fabreq"] = dt;
            GrdFabRequision.DataBind();
        }
        else
        {
            dt.Rows.Add(dt.NewRow());
            GrdFabRequision.DataSource = dt;
            GrdFabRequision.DataBind();
            int totalcolums = GrdFabRequision.Rows[0].Cells.Count;
            GrdFabRequision.Rows[0].Cells.Clear();
            GrdFabRequision.Rows[0].Cells.Add(new TableCell());
            GrdFabRequision.Rows[0].Cells[0].ColumnSpan = totalcolums;
            GrdFabRequision.Rows[0].Cells[0].Text = "No Data Found";

        }
    }

    protected void GrdFabRequision_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
                //e.Row.Cells[10].Visible = false;
                //e.Row.Cells[11].Visible = false;
                //e.Row.Cells[12].Visible = false;
                //e.Row.Cells[13].Visible = false;
                //e.Row.Cells[14].Visible = false;
                e.Row.Cells[16].Visible = false;
                //e.Row.Cells[16].Visible = false;
                //e.Row.Cells[17].Visible = false;
                //e.Row.Cells[18].Visible = false;
                e.Row.Cells[20].Visible = false;
                e.Row.Cells[21].Visible = false;


            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label LblReq_Qty = (Label)e.Row.FindControl("LblReq_Qty");
                Label LblAllowedPer = (Label)e.Row.FindControl("LblAllowedPer");
                Label LblExtraAllowedQty = (Label)e.Row.FindControl("LblExtraAllowedQty");
                Label LblTotalReq_QtyFirst = (Label)e.Row.FindControl("LblTotalReq_QtyFirst");
                Label LblExtraReqAboveAllowed = (Label)e.Row.FindControl("LblExtraReqAboveAllowed");
                Label LblExtraper = (Label)e.Row.FindControl("LblExtraper");
                TextBox Txt_BudRate = (TextBox)e.Row.FindControl("Txt_BudRate");


                if ((Convert.ToDecimal(LblExtraper.Text) - Convert.ToDecimal(LblAllowedPer.Text)) > 0)
                    LblExtraper.Text = (Convert.ToDecimal(LblExtraper.Text) - Convert.ToDecimal(LblAllowedPer.Text)).ToString();
                else
                    LblExtraper.Text = "0";

                LblExtraAllowedQty.Text = Math.Round((Convert.ToDecimal(LblAllowedPer.Text) / 100) * Convert.ToDecimal(LblReq_Qty.Text), 2).ToString();
                LblTotalReq_QtyFirst.Text = (Convert.ToDecimal(LblReq_Qty.Text) + Convert.ToDecimal(LblExtraAllowedQty.Text)).ToString();
                LblExtraReqAboveAllowed.Text = Math.Round((Convert.ToDecimal(LblExtraper.Text) / 100) * Convert.ToDecimal(LblTotalReq_QtyFirst.Text), 2).ToString();

                Label lbl_BudRate = (Label)e.Row.FindControl("lbl_BudRate");
                Label LblApproxValue = (Label)e.Row.FindControl("LblApproxValue");
                LblApproxValue.Text = Math.Round((Convert.ToDecimal(LblExtraReqAboveAllowed.Text) * Convert.ToDecimal(Txt_BudRate.Text))).ToString();

                Label LblTotalAlreadyMadePlusCurrent = (Label)e.Row.FindControl("LblTotalAlreadyMadePlusCurrent");
                Label LblAlreadyMade = (Label)e.Row.FindControl("LblAlreadyMade");
                Label LblTotalReq_Qty = (Label)e.Row.FindControl("LblTotalReq_Qty");

                if (LblAlreadyMade.Text == "")
                    LblAlreadyMade.Text = "0";

                if (LblTotalReq_Qty.Text == "")
                    LblTotalReq_Qty.Text = "0";

                LblTotalAlreadyMadePlusCurrent.Text = Math.Round((Convert.ToDecimal(LblAlreadyMade.Text) + Convert.ToDecimal(LblTotalReq_Qty.Text))).ToString();

            }
        }
        catch
        {
        }
    }

    protected void GrdFabRequision_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Build custom header.
                GridView oGridView = (GridView)sender;
                GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell oTableCell = new TableCell();

                //Add Select 
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Select</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Req No.<br>Req Date</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Buyer</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Style</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Item</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Process</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Order Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Avg.</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Required<br>Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>UOM</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:15px '>Extra<br>&nbsp;&nbsp;&nbsp;&nbsp;Allowed</span>";
                oTableCell.ColumnSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                //Add Extra
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:3px;color:Red '>Extra Above Prescribed Limit</span>";
                oTableCell.ColumnSpan = 4;
                oGridViewRow.Cells.Add(oTableCell);



                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Sample<br>Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:17px '>Requisition Qty</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Reason</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Remarks</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);




                oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
            }
        }
        catch
        {
        }
    }

    protected void ImgFabReq_Click(object sender, ImageClickEventArgs e)
    {

        ImageButton imgGrnl = (ImageButton)sender;
        GridViewRow GvGRnItem = (GridViewRow)imgGrnl.NamingContainer;
        int index = GvGRnItem.RowIndex;
        if (imgGrnl.ImageUrl == ImageFillPath)
        {
            imgGrnl.ImageUrl = ImageBlankPath;
        }
        else
        {
            imgGrnl.ImageUrl = ImageFillPath;
        }
    }

    protected void GrdFabRequision_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GrdFabRequision.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["Fabreq"];
            GrdFabRequision.DataSource = dt;
            GrdFabRequision.DataBind();
        }
        catch { }
    }

    #endregion

    #region Acc Req Approval Extra Budgeting Extra(7,10)
    private void BindAccrequisionExtraGrid(string ProcName, string CompCode)
    {
        string LockType = "7";
        if (DropSelection.SelectedValue == "7")
            LockType = "7";
        else if (DropSelection.SelectedValue == "10")
            LockType = "9";

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Value = "";// CompCode;
        param[1] = new SqlParameter("@UserName", SqlDbType.VarChar);
        param[1].Value = Session["LoginName"].ToString();
        param[2] = new SqlParameter("@LockType", SqlDbType.VarChar);
        param[2].Value = LockType;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, ProcName, param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ViewState["Accreq"] = dt;
            if (LockType == "7")
            {
                GrdAccRequision.DataSource = dt;
                GrdAccRequision.DataBind();
            }
            else
            {
                GrdAccReq_Budget.DataSource = dt;
                GrdAccReq_Budget.DataBind();
            }
        }
        else
        {
            dt.Rows.Add(dt.NewRow());
            GrdAccRequision.DataSource = dt;
            GrdAccRequision.DataBind();
            int totalcolums = GrdAccRequision.Rows[0].Cells.Count;
            GrdAccRequision.Rows[0].Cells.Clear();
            GrdAccRequision.Rows[0].Cells.Add(new TableCell());
            GrdAccRequision.Rows[0].Cells[0].ColumnSpan = totalcolums;
            GrdAccRequision.Rows[0].Cells[0].Text = "No Data Found";

        }
    }
    protected void BtnAccreqApproval_Click(object sender, EventArgs e)
    {

        int ret = 0;
        string str = ""; ;

        string LockType = "7";
        if (DropSelection.SelectedValue == "7")
            LockType = "7";
        else if (DropSelection.SelectedValue == "10")
            LockType = "9";

        try
        {
            if (LockType == "7")
            {
                foreach (GridViewRow row in GrdAccRequision.Rows)
                {
                    //ImageButton img = (ImageButton)row.FindControl("ImgAccreq");
                    Label LblReq_No = (Label)row.FindControl("LblReq_No");
                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    TextBox txtAppRate = (TextBox)row.FindControl("txtAppRate");
                    TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                    HiddenField HAccID = (HiddenField)row.FindControl("HAccID");
                    HiddenField HType = (HiddenField)row.FindControl("HType");
                    HiddenField HSize = (HiddenField)row.FindControl("HSize");
                    HiddenField Hcolour = (HiddenField)row.FindControl("Hcolour");
                    TextBox txtExtraPer = (TextBox)row.FindControl("txtExtraPer");
                    Label LblExtraper = (Label)row.FindControl("LblExtraper");
                    Label lbl_BudRate = (Label)row.FindControl("lbl_BudRate");


                    if (chk_Row.Checked == true)
                    {
                        if (Convert.ToSingle(txtAppRate.Text) <= 0)
                        {  
                            string script = String.Format("alert('{0}');", "Enter Valid Rate");
                            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
                            break;
                        }

                        str = "Update req_Acc Set QtyApproval =8,Bud_Rate=" + txtAppRate.Text + ", Approval_Remark='" + txtRemarks.Text + "',[Extra%]=" + txtExtraPer.Text + " where Req_No =  '" + LblReq_No.Text + "' and Accessory=" + HAccID.Value + " and Type=" + HType.Value + " and Size=" + HSize.Value + " and colour=" + Hcolour.Value + "";

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                        SqlParameter[] paramsToStore = new SqlParameter[15];

                        paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
                        paramsToStore[0].Value = LblReq_No.Text;

                        paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
                        paramsToStore[1].Size = 50;
                        paramsToStore[1].Value = HAccID.Value;

                        paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
                        paramsToStore[2].Size = 50;
                        paramsToStore[2].Value = 0;
                        paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
                        paramsToStore[3].Size = 50;
                        paramsToStore[3].Value = Hcolour.Value;
                        paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
                        paramsToStore[4].Size = 50;
                        paramsToStore[4].Value = 0;

                        paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
                        paramsToStore[5].Size = 50;
                        paramsToStore[5].Value = HType.Value;

                        paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
                        paramsToStore[6].Size = 50;
                        paramsToStore[6].Value = HSize.Value;

                        paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                        paramsToStore[7].Size = 50;
                        paramsToStore[7].Value = "A";

                        paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
                        paramsToStore[8].Size = 50;
                        paramsToStore[8].Value = LblExtraper.Text;

                        paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
                        paramsToStore[9].Size = 50;
                        paramsToStore[9].Value = txtExtraPer.Text;

                        paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
                        paramsToStore[10].Size = 50;
                        paramsToStore[10].Value = lbl_BudRate.Text;

                        paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
                        paramsToStore[11].Size = 50;
                        paramsToStore[11].Value = txtAppRate.Text;

                        paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
                        paramsToStore[12].Size = 50;
                        paramsToStore[12].Value = txtRemarks.Text;

                        paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[13].Size = 50;
                        paramsToStore[13].Value = Session["LoginName"].ToString();

                        paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
                        paramsToStore[14].Size = 50;
                        paramsToStore[14].Value = Request.UserHostAddress;// Session["CurrentIP"].ToString();

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

                    }
                }
            }
            else if (LockType == "9")
            {
                foreach (GridViewRow row in GrdAccReq_Budget.Rows)
                {
                    Label LblReq_No = (Label)row.FindControl("LblReq_No");
                    CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                    TextBox txtAppRate = (TextBox)row.FindControl("txtAppRate");
                    TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                    HiddenField HAccID = (HiddenField)row.FindControl("HAccID");
                    HiddenField HType = (HiddenField)row.FindControl("HType");
                    HiddenField HSize = (HiddenField)row.FindControl("HSize");
                    HiddenField Hcolour = (HiddenField)row.FindControl("Hcolour");
                    TextBox txtExtraPer = (TextBox)row.FindControl("txtExtraPer");
                    Label LblExtraper = (Label)row.FindControl("LblExtraper");
                    Label lbl_BudRate = (Label)row.FindControl("lbl_BudRate");
                    FileUpload FileUpload1 = (FileUpload)row.FindControl("ImgUploadBud");


                    string NewFileName = string.Empty;

                    if (chk_Row.Checked == true)
                    {

                        NewFileName = LblReq_No.Text;

                        string virtualFolder = "~//Documents//";
                        string physicalFolder = Server.MapPath(virtualFolder);


                        string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                        string Filestring = string.Empty;
                        if (File.Exists(physicalFolder + NewFileName + extension))
                        {
                            File.Delete(physicalFolder + NewFileName + extension);
                        }
                        if (extension != "")
                        {
                            FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
                            Filestring = string.Empty;
                            Filestring = NewFileName + extension;
                        }
                        else
                        {
                            Filestring = "";
                        }


                        str = "Update req_Acc Set QtyApproval =10, Approval_Remark='" + txtRemarks.Text + "' where Req_No =  '" + LblReq_No.Text + "' and Accessory=" + HAccID.Value + " and Type=" + HType.Value + " and Size=" + HSize.Value + " and colour=" + Hcolour.Value + "";


                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                        SqlParameter[] paramsToStore = new SqlParameter[15];

                        paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
                        paramsToStore[0].Value = LblReq_No.Text;

                        paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
                        paramsToStore[1].Size = 50;
                        paramsToStore[1].Value = HAccID.Value;

                        paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
                        paramsToStore[2].Size = 50;
                        paramsToStore[2].Value = 0;
                        paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
                        paramsToStore[3].Size = 50;
                        paramsToStore[3].Value = Hcolour.Value;
                        paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
                        paramsToStore[4].Size = 50;
                        paramsToStore[4].Value = 0;

                        paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
                        paramsToStore[5].Size = 50;
                        paramsToStore[5].Value = HType.Value;

                        paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
                        paramsToStore[6].Size = 50;
                        paramsToStore[6].Value = HSize.Value;

                        paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                        paramsToStore[7].Size = 50;
                        paramsToStore[7].Value = "A";

                        paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
                        paramsToStore[8].Size = 50;
                        paramsToStore[8].Value = 0;

                        paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
                        paramsToStore[9].Size = 50;
                        paramsToStore[9].Value = 0;

                        paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
                        paramsToStore[10].Size = 50;
                        paramsToStore[10].Value = 0;

                        paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
                        paramsToStore[11].Size = 50;
                        paramsToStore[11].Value = 0;

                        paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
                        paramsToStore[12].Size = 50;
                        paramsToStore[12].Value = txtRemarks.Text;

                        paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[13].Size = 50;
                        paramsToStore[13].Value = Session["LoginName"].ToString();

                        paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
                        paramsToStore[14].Size = 50;
                        paramsToStore[14].Value = Request.UserHostAddress;// Session["CurrentIP"].ToString();

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

                    }
                }
            }


            if (ret != 0)
            {
                BindAccrequisionExtraGrid("Sp_AccrequisionApproval", Session["CookieConnection"].ToString());  ///Accessory Requision Updation      
                string script = String.Format("alert('{0}');", "Record Approved successfully");
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
            }

        }
        catch
        {
        }
    }
    protected void GrdAccRequision_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Build custom header.
                GridView oGridView = (GridView)sender;
                GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell oTableCell = new TableCell();

                //Add Select 
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Select</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Req No.<br>Req Date</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Buyer</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Style</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Item</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Process</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Order Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Avg.</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Required<br>Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>UOM</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:15px '>Extra<br>&nbsp;&nbsp;&nbsp;&nbsp;Allowed</span>";
                oTableCell.ColumnSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                //Add Extra
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;;padding-left:3px;color:Red '>Extra Above Prescribed Limit</span>";
                oTableCell.ColumnSpan = 4;
                oTableCell.Width = 140;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Sample<br>Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:17px '>Requisition Qty</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Reason</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);


                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Remarks</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;


                oGridViewRow.Cells.Add(oTableCell);

                oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
            }
        }
        catch
        {
        }
    }
    protected void GrdAccRequision_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[4].Visible = false;
                e.Row.Cells[5].Visible = false;
                e.Row.Cells[6].Visible = false;
                e.Row.Cells[7].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
                //e.Row.Cells[10].Visible = false;
                //e.Row.Cells[11].Visible = false;
                //e.Row.Cells[12].Visible = false;
                //e.Row.Cells[13].Visible = false;
                e.Row.Cells[16].Visible = false;
                //e.Row.Cells[15].Visible = false;
                //e.Row.Cells[16].Visible = false;
                //e.Row.Cells[17].Visible = false;
                e.Row.Cells[20].Visible = false;
                e.Row.Cells[21].Visible = false;
                //e.Row.Cells[20].Visible = false;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label LblReq_Qty = (Label)e.Row.FindControl("LblreqQty");
                Label LblAllowedPer = (Label)e.Row.FindControl("LblAllowed");
                Label LblExtraAllowedQty = (Label)e.Row.FindControl("LblExtraAllowedQty");
                Label LblTotalReq_QtyFirst = (Label)e.Row.FindControl("LblTotalReq_QtyFirst");
                TextBox txtAppRate = (TextBox)e.Row.FindControl("txtAppRate");
                Label LblAppValue = (Label)e.Row.FindControl("LblAppValue");

                Label LblExtraper = (Label)e.Row.FindControl("LblExtraper");
                Label LblExtraReqAboveAllowed = (Label)e.Row.FindControl("LblExtraReqAboveAllowed");

                if ((Convert.ToDecimal((LblExtraper.Text == "" ? "0" : LblExtraper.Text)) - Convert.ToDecimal((LblAllowedPer.Text == "" ? "0" : LblAllowedPer.Text))) > 0)
                    LblExtraper.Text = (Convert.ToDecimal((LblExtraper.Text == "" ? "0" : LblExtraper.Text)) - Convert.ToDecimal((LblAllowedPer.Text == "" ? "0" : LblAllowedPer.Text))).ToString();
                else
                    LblExtraper.Text = "0";

                LblExtraAllowedQty.Text = Math.Round((Convert.ToDecimal((LblAllowedPer.Text == "" ? "0" : LblAllowedPer.Text)) / 100) * Convert.ToDecimal((LblReq_Qty.Text == "" ? "0" : LblReq_Qty.Text)), 2).ToString();
                LblTotalReq_QtyFirst.Text = (Convert.ToDecimal((LblReq_Qty.Text == "" ? "0" : LblReq_Qty.Text)) + Convert.ToDecimal((LblExtraAllowedQty.Text == "" ? "0" : LblExtraAllowedQty.Text))).ToString();
                LblExtraReqAboveAllowed.Text = Math.Round((Convert.ToDecimal((LblExtraper.Text == "" ? "0" : LblExtraper.Text)) / 100) * Convert.ToDecimal((LblTotalReq_QtyFirst.Text == "" ? "0" : LblTotalReq_QtyFirst.Text)), 2).ToString();

                LblAppValue.Text = (Convert.ToDecimal((txtAppRate.Text == "" ? "0" : txtAppRate.Text)) + Convert.ToDecimal((LblExtraReqAboveAllowed.Text == "" ? "0" : LblExtraReqAboveAllowed.Text))).ToString();
                Label LblTotalAlreadyMadePlusCurrent = (Label)e.Row.FindControl("LblTotalAlreadyMadePlusCurrent");
                Label LblAlreadyMade = (Label)e.Row.FindControl("LblAlreadyMade");
                Label LblTotReqQty = (Label)e.Row.FindControl("LblTotReqQty");

                if (LblAlreadyMade.Text == "")
                    LblAlreadyMade.Text = "0";

                if (LblTotReqQty.Text == "")
                    LblTotReqQty.Text = "0";

                LblTotalAlreadyMadePlusCurrent.Text = Math.Round((Convert.ToDecimal(LblAlreadyMade.Text) + Convert.ToDecimal(LblTotReqQty.Text))).ToString();

            }
        }
        catch
        {
        }
    }
    protected void GrdAccReq_Budget_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GrdAccReq_Budget.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["Accreq"];
            GrdAccReq_Budget.DataSource = dt;
            GrdAccReq_Budget.DataBind();
        }
        catch { }
    }
    protected void GrdAccReq_Budget_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Build custom header.
                GridView oGridView = (GridView)sender;
                GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell oTableCell = new TableCell();

                //Add Select 
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Select</span>";
                //  oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Req No.<br>Req Date</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Buyer</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Style</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Item</span>";
                //  oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Process</span>";
                //oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Order Qty</span>";
                //  oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>Avg.</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Required<br>Qty</span>";
                oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;  text-align:center;'>UOM</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:17px '>Requisition Qty</span>";
                oTableCell.ColumnSpan = 3;
                oGridViewRow.Cells.Add(oTableCell);


                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;padding-left:15px '>Budgeting</span>";
                oTableCell.ColumnSpan = 2;
                oGridViewRow.Cells.Add(oTableCell);

                //Add Extra
                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center;;padding-left:3px;color:Red '>Prescribed Limit</span>";
                //oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oTableCell.Width = 100;
                oTableCell.HorizontalAlign = HorizontalAlign.Center;
                oGridViewRow.Cells.Add(oTableCell);

                //oTableCell = new TableCell();
                //oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold; text-align:center; '>Reason</span>";
                //oTableCell.ColumnSpan = 1;
                //oTableCell.RowSpan = 2;
                //oGridViewRow.Cells.Add(oTableCell);


                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Approval Remarks</span>";
                // oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oTableCell.HorizontalAlign = HorizontalAlign.Center;
                oGridViewRow.Cells.Add(oTableCell);

                oTableCell = new TableCell();
                oTableCell.Text = "<span Style='font-size:11px; font-family:Calibri;font-weight:bold;text-align:center;  '>Upload</span>";
                //oTableCell.ColumnSpan = 1;
                oTableCell.RowSpan = 2;
                oTableCell.HorizontalAlign = HorizontalAlign.Center;
                oGridViewRow.Cells.Add(oTableCell);


                oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
            }
        }
        catch
        {
        }
    }
    protected void GrdAccReq_Budget_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            //  e.Row.Cells[10].Visible = false;
            e.Row.Cells[15].Visible = false;
            e.Row.Cells[16].Visible = false;
            e.Row.Cells[17].Visible = false;
            e.Row.Cells[18].Visible = false;


        }


    }
    #endregion

}
