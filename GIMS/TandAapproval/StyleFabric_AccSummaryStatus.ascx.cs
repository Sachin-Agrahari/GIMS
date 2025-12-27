using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Reflection;
using System.IO;
using AjaxControlToolkit;
using System.Web.UI.HtmlControls;
using DataAccess;
using System.Collections;

public partial class StyleFabric_AccSummaryStatus : System.Web.UI.UserControl
{
    #region Globle
    string validation = "";
    string strSumValidation = "";

    decimal SumReceived = 0,
    sumConsumed = 0,
    sumInStock = 0,
    sumLeftQty = 0,
    SumRequired_Qty = 0,
    sumRequisition = 0,
    sumMOQ = 0,
    SumReOrder_Qty = 0,
    SumPO_Qty = 0,
    SumRec_Qty = 0,
    SumFOC_Qty = 0,
    SumExtra_Qty = 0,
    SumGRN_Qty = 0,
    SumCon_Qty = 0,
     SumTransfer_Qty = 0,
    SumTransfer_Amt = 0,
     SumBal_Qty_Rec = 0;

    DataTable dtParty = new DataTable();
    DataTable dtBuyer = new DataTable();
    public Globle GBmethod = new Globle();
    GGWebService WService = new GGWebService();
    protected static string retCompcode = "";
    protected static string LoginName = "";    

    #endregion

    #region Pageload
   
    protected void Page_Load(object sender, EventArgs e)
    {


      

        //if (Page.IsPostBack)
        //{
        //    BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        //}

        ViewState["MaterialType"] = "F";
        if (Request.QueryString["SecurityType"] == null)
        {
            RfshSpace.Visible = true;
            if (Session["LoginName"] == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            ViewState["Sort"] = null;
            if (Session["LoginName"] == null)
                LoginName = "ADMIN";
            else
                LoginName = Session["LoginName"].ToString();
        }
        else
        {
            RfshSpace.Visible = false;
        }
    }
    #endregion

    public void SetConfirmStatus(string KeyNumber)
    {
        int Checkfab = 0;
        int CheckAcc = 0;
        int CheckBoth = 0;
        int CountRights = 0;

        DataTable dtt = new DataTable();


        dtt = WService.GetPermissions("OCR", Session["LoginName"].ToString());
        ViewState["IsFabric"] = "Yes";
        DataView Dv = dtt.DefaultView;
        ImgConfirm.Enabled = false;
        Dv.RowFilter = " PermissionName = 'UPDATION' ";
        ImgConfirm.Enabled = Dv.Count == 0 ? false : true;

        lnkbtn_Accessory.Visible = false;
        lnkbtn_Both.Visible = false;
        lnkbtn_Fabric.Visible = false;

        Dv.RowFilter = " PermissionName = 'FABRICUPDATION' ";
        lnkbtn_Fabric.Visible = Dv.Count == 0 ? false : true;
        if (Dv.Count != 0)
        {
            CountRights += 1;
            Checkfab = 1;
        }

        Dv.RowFilter = " PermissionName = 'ACCESSORYUPDATION' ";
        lnkbtn_Accessory.Visible = Dv.Count == 0 ? false : true;
        if (Dv.Count != 0)
        {
            CountRights += 1;
            CheckAcc = 1;
        }

        Dv.RowFilter = " PermissionName = 'BOTHUPDATION' ";
        lnkbtn_Both.Visible = Dv.Count == 0 ? false : true;
        if (Dv.Count != 0)
        {
            CountRights += 1;
            CheckBoth = 1;
        }

        Dv.RowFilter = " PermissionName = 'FABRICATIONAVG' ";
        if (Dv.Count != 0)
        {
            gvStyleFabric_Acc.Columns[13].Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'FINALRATEUPDATION' ";
        HFinalRateUpdationPer.Value = (Dv.Count == 0 ? "False" : "True");


        if (Checkfab == 1 && CheckAcc == 1 && CheckBoth == 1 && CountRights >= 1)
        {
            ViewState["MaterialType"] = "";
            ViewState["Type"] = "";
        }
        else if (Checkfab == 0 && CheckAcc == 0 && CheckBoth == 0 && CountRights == 1)
        {
            ViewState["MaterialType"] = "F";
            ViewState["Type"] = "F";
            //ViewState["IsFabric"] = "Yes";
        }


        if (Checkfab == 1 && CountRights == 1)
        {
            ViewState["MaterialType"] = "F";
            ViewState["Type"] = "F";
            //ViewState["IsFabric"] = "Yes";
        }

        if (CheckAcc == 1 && CountRights >= 1)
        {
            ViewState["MaterialType"] = "A";
            ViewState["Type"] = "A";
            // ViewState["IsFabric"] = null;
        }

        if (Request.QueryString["MatType"] != null)
        {
            ViewState["MaterialType"] = Request.QueryString["MatType"].ToString();
            ViewState["Type"] = Request.QueryString["MatType"].ToString();
        }

    }

    #region BindGrid
    public void BindGrid(string KeyNumber, string stage, string MaterialType, string MatID, string ColorId, string PrintID)
    {
     

        string ItemType = DDLItemType.SelectedValue;

        if (Session["IsFabric"] != null)
        {
            ViewState["IsFabric"] = Session["IsFabric"].ToString();
            // ViewState["Type"] = (ViewState["Type"] == "" ? MaterialType : ViewState["Type"]);
            Session["IsFabric"] = null;
        }

        //SqlConnection con2 = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        //SqlCommand cmd2 = new SqlCommand("Get_OL_OrderSpecification_Issue", con2);
        //SqlCommand cmd2 = new SqlCommand("TriggerKeyNoUpdatetion", con2);
        //cmd2.CommandType = CommandType.StoredProcedure;
        //con2.Open();
        //cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
        //cmd2.Parameters.AddWithValue("@Key_number", KeyNumber);
        //cmd2.ExecuteNonQuery();
        //con2.Close();

        //cmd2 = new SqlCommand("Get_OL_OrderSpecification_Receive", con2);
        //cmd2.CommandType = CommandType.StoredProcedure;
        //con2.Open();
        ////cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
        //cmd2.Parameters.AddWithValue("@Key_number", KeyNumber);
        //cmd2.ExecuteNonQuery();
        //con2.Close();

        string str_CompCode = "select p_CompCode from EXPORT_ORDER where KEY_NUMBER in (Select item from Split('" + KeyNumber + "',','))  ";
        retCompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

        // BindBuyerDropDown();


        //  BindPartyDropdown();
        if (stage == "6")
        {
            gvStyleFabric_Acc.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Top;
        }
        try
        {

            //  if (MaterialType != "" && ViewState["MaterialType"] == MaterialType)
            //     ViewState["MaterialType"] = MaterialType;

            gvStyleFabric_Acc.AllowFilteringByColumn = false;
            ViewState["KeyNumber"] = KeyNumber;
            ViewState["stage"] = stage;

            ViewState["MatID"] = MatID;
            ViewState["ColorId"] = ColorId;
            ViewState["PrintID"] = PrintID;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectFabAccStatus", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataSet ds = new DataSet();
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            //=============================================================
            if (stage == "5")
                cmd.Parameters.AddWithValue("@Stage", 3);
            else if (stage == "6")
                cmd.Parameters.AddWithValue("@Stage", 4);
            else
                cmd.Parameters.AddWithValue("@Stage", stage);
            //=============================================================
            cmd.Parameters.AddWithValue("@MaterialType", ViewState["MaterialType"].ToString());
            if (MatID == "0")
                cmd.Parameters.AddWithValue("@MaterialID", "");
            else
                cmd.Parameters.AddWithValue("@MaterialID", MatID);
            if (ColorId == "0")
                cmd.Parameters.AddWithValue("@ColorID", "");
            else
                cmd.Parameters.AddWithValue("@ColorID", ColorId);
            if (PrintID == "0")
                cmd.Parameters.AddWithValue("@PrintID", "");
            else
                cmd.Parameters.AddWithValue("@PrintID", PrintID);

            cmd.Parameters.AddWithValue("@ItemType", ItemType);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
        

            if (ds.Tables[0].Rows.Count > 0)
            {

                ViewState["dt"] = ds.Tables[0];
                if (stage == "5" || stage == "6")
                {
                    tbl_Filter.Visible = true;
                    DataView dvA;
                    if (ViewState["Sort"] != null)
                    {
                        if (ViewState["Type"].ToString() != "")
                            dvA = new DataView(ds.Tables[0], "Qty_In_Stock <> 0 AND materialtype='" + ViewState["Type"].ToString() + "'", "Qty_In_Stock " + ViewState["Sort"].ToString() + "", DataViewRowState.CurrentRows);
                        else
                            dvA = new DataView(ds.Tables[0], "Qty_In_Stock <> 0 ", "Qty_In_Stock " + ViewState["Sort"].ToString() + "", DataViewRowState.CurrentRows);


                        gvStyleFabric_Acc.DataSource = dvA;   //1
                        gvStyleFabric_Acc.DataBind();
                        ViewState["Type"] = dvA.ToTable().Rows[0]["materialtype"].ToString();
                    }
                    else
                    {
                        if (ViewState["Type"].ToString() != "")
                            dvA = new DataView(ds.Tables[0], "Qty_In_Stock <> 0 AND materialtype='" + ViewState["Type"].ToString() + "'", "materialtype desc", DataViewRowState.CurrentRows);
                        else
                            dvA = new DataView(ds.Tables[0], "Qty_In_Stock <> 0 ", "materialtype desc", DataViewRowState.CurrentRows);


                        gvStyleFabric_Acc.DataSource = dvA; ///2
                        gvStyleFabric_Acc.DataBind();
                        ViewState["Type"] = dvA.ToTable().Rows[0]["materialtype"].ToString();
                    }


                }
                else
                {
                    if (ViewState["Sort"] != null)
                    {
                        DataView dv;
                        dv = new DataView(ds.Tables[0], "", "Qty_In_Stock " + ViewState["Sort"].ToString() + "", DataViewRowState.CurrentRows);

                        gvStyleFabric_Acc.DataSource = dv; ///3
                        gvStyleFabric_Acc.DataBind();
                        ViewState["Type"] = dv.ToTable().Rows[0]["materialtype"].ToString();
                    }
                    else
                    {

                        gvStyleFabric_Acc.DataSource = ds.Tables[0]; ///4
                        gvStyleFabric_Acc.DataBind();
                        ViewState["Type"] = ds.Tables[0].Rows[0]["materialtype"].ToString();
                    }

                    hd_Style.Value = ds.Tables[0].Rows[0]["StyleNo"].ToString();
                }

                if (stage == "6")
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        foreach (GridCommandItem cmdItem in gvStyleFabric_Acc.MasterTableView.GetItems(GridItemType.CommandItem))
                        {
                            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                            {
                                if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() == "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "LeftOver")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabLeftProcess")).Text = "Fabric (L,P) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() == "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "DeadStock")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabDeadProcess")).Text = "Fabric (D,P) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() == "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "Party")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabIssueProcess")).Text = "Fabric (I,P) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() != "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "LeftOver")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabLeftNonProcess")).Text = "Fabric (L,NP) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() != "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "DeadStock")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabDeadNonProcess")).Text = "Fabric (D,NP) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Fab" && ds.Tables[1].Rows[i]["Process"].ToString() != "Process" && ds.Tables[1].Rows[i]["Type"].ToString() == "Party")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_FabIssueNonProcess")).Text = "Fabric (I,NP) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Acc" && ds.Tables[1].Rows[i]["Type"].ToString() == "LeftOver")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_AccLeft")).Text = "Accessory (L) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Acc" && ds.Tables[1].Rows[i]["Type"].ToString() == "DeadStock")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_AccDead")).Text = "Accessory (D) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                                else if (ds.Tables[1].Rows[i]["ItemType"].ToString() == "Acc" && ds.Tables[1].Rows[i]["Type"].ToString() == "Party")
                                {
                                    ((LinkButton)cmdItem.FindControl("lnbtn_AccIssue")).Text = "Accessory (I) : " + ds.Tables[1].Rows[i]["ChallanNo"].ToString();
                                }
                            }
                        }
                    }
                    gvStyleFabric_Acc.Columns[0].Visible = true;


                    gvStyleFabric_Acc.Columns[15].Visible = true;

                }
                //  ViewState["Type"] = ds.Tables[0].Rows[0]["materialtype"].ToString();           



                if (HFinalRateUpdationPer.Value == "True")
                {
                    // gvStyleFabric_Acc.Columns[13].Visible = true;
                    gvStyleFabric_Acc.Columns[14].Visible = true;
                    BtnSave.Visible = true;
                }

                str_CompCode = "Select OCR_Fab,OCR_acc,isnull(OCR_ACC_USER,'') OCR_ACC_USER,isnull(OCR_FAB_USER,'') OCR_FAB_USER,OCR_Fab_Date,OCR_ACC_Date from Export_Order where Key_Number ='" + KeyNumber + "'";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).Tables[0];

                ImgConfirm.ImageUrl = "../images/Deactive.jpg";
                if (ViewState["Type"].ToString() == "F")
                {
                    if (dt.Rows[0]["OCR_Fab"].ToString() == "Y")
                    {
                        ImgConfirm.ImageUrl = "../images/Active.png";

                        ImgConfirm.Enabled = false;
                        ImgConfirm.ToolTip = "OCR Updated By :- " + dt.Rows[0]["OCR_FAB_USER"].ToString() + " (" + dt.Rows[0]["OCR_Fab_Date"].ToString() + ")";
                    }
                }
                else
                {
                    if (dt.Rows[0]["OCR_acc"].ToString() == "Y")
                    {
                        ImgConfirm.ImageUrl = "../images/Active.png";
                        ImgConfirm.Enabled = false;
                        ImgConfirm.ToolTip = "OCR Updated By :- " + dt.Rows[0]["OCR_acc_USER"].ToString() + " (" + dt.Rows[0]["OCR_acc_Date"].ToString() + ")";
                    }
                }



            }
            else
            {
                gvStyleFabric_Acc.DataSource = null; //5
                gvStyleFabric_Acc.DataBind();
                // Panel1.Visible = false;
            }

        }
        catch
        {
        }
    }
    #endregion
    #region Grid Event
    protected void gvStyleFabric_Acc_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridHeaderItem)
            {
                ImageButton imgbtn_Sort = ((ImageButton)e.Item.FindControl("imgbtn_Sort"));



                if (ViewState["Sort"] == "asc")
                {
                    imgbtn_Sort.ImageUrl = "~/images/SortDesc.png";
                }
                else
                {
                    imgbtn_Sort.ImageUrl = "~/images/SortAsc.png";
                }
            }
        }
        catch
        {
        }
        try
        {

            if (e.Item is GridDataItem)
            {
                #region Get Sum




                HiddenField hdSize = (HiddenField)e.Item.FindControl("hdSize");
                HiddenField hdAccType = (HiddenField)e.Item.FindControl("hdAccType");



                Label lblRecAmount = ((Label)e.Item.FindControl("lblRecAmount"));
                Label lblConAmount = ((Label)e.Item.FindControl("lblConAmount"));
                Label lblInStockAmount = ((Label)e.Item.FindControl("lblInStockAmount"));
                Label lblInStockQty = ((Label)e.Item.FindControl("lblInStockQty"));
                Label lblReqQTY = ((Label)e.Item.FindControl("lblReqQTY"));
                Label lblReqRaiesed = ((Label)e.Item.FindControl("lblReqRaiesed"));
                Label lblMoq = ((Label)e.Item.FindControl("lblMoq"));
                LinkButton lblReorderQty = ((LinkButton)e.Item.FindControl("Label2"));
                LinkButton lblPOQTY = ((LinkButton)e.Item.FindControl("lblPOQTY"));
                LinkButton lblRecQty = ((LinkButton)e.Item.FindControl("lblRecQty"));
                Label lblHandlingCharges = ((Label)e.Item.FindControl("lblHandlingCharges"));
                Label lblRecAgReqQty = ((Label)e.Item.FindControl("lblRecAgReqQty"));
                Label lblGrnQty = ((Label)e.Item.FindControl("lblGrnQty"));
                LinkButton lblConsumedQty = ((LinkButton)e.Item.FindControl("lblIssueQty"));
                Label lblTransferQty = ((Label)e.Item.FindControl("lblTransferQty"));
                Label lblTransferAmt = ((Label)e.Item.FindControl("lblTransferAmt"));
                Label lblBal_Qty_Rec = ((Label)e.Item.FindControl("lblBal_Qty_Rec"));
                //  Label LblBalQty = ((Label)e.Item.FindControl("LblBalQty"));
                Label lblNet = ((Label)e.Item.FindControl("lblNet"));
                HiddenField hdMaterialID = (HiddenField)e.Item.FindControl("hdMaterialID");
                HiddenField hdPrintID = (HiddenField)e.Item.FindControl("hdPrintID");
                HiddenField hdColorID = (HiddenField)e.Item.FindControl("hdColorID");
                HiddenField hdQuaityID = (HiddenField)e.Item.FindControl("hdQuaityID");
                Label lblConUOM = (Label)e.Item.FindControl("lblConUOM");
                HiddenField hdMType = (HiddenField)e.Item.FindControl("hdMType");
                HiddenField hdProcess = (HiddenField)e.Item.FindControl("hdProcess");


                HiddenField HImgID = (HiddenField)e.Item.FindControl("HImgID");


                LinkButton Lnbtn = (LinkButton)e.Item.FindControl("Lnbtn");

                if (HImgID.Value == "" || HImgID.Value == "0")
                {

                    Lnbtn.Visible = false;
                }
                else
                {
                    Lnbtn.Visible = true;
                }


                #region BindAll DropDownList

                #endregion
                try
                {
                    lblNet.Text = (Convert.ToInt32(lblRecQty.Text) - Convert.ToInt32(lblHandlingCharges.Text)).ToString();

                    //    LblBalQty.Text = (Convert.ToInt32(lblRecQty.Text) - (Convert.ToInt32(lblHandlingCharges.Text) + Convert.ToInt32(lblConsumedQty.Text))).ToString();

                }
                catch
                {
                    lblNet.Text = "0";
                }

                if (lblRecAmount.Text != null && lblRecAmount.Text != "")
                {
                    SumReceived = SumReceived + Convert.ToDecimal(lblRecAmount.Text);
                }

                if (lblConAmount.Text != null && lblConAmount.Text != "")
                {
                    sumConsumed = sumConsumed + Convert.ToDecimal(lblConAmount.Text);
                }

                if (lblInStockAmount.Text != null && lblInStockAmount.Text != "")
                {
                    sumInStock = sumInStock + Convert.ToDecimal(lblInStockAmount.Text);
                }
                if (lblInStockQty.Text != null && lblInStockQty.Text != "")
                {
                    sumLeftQty = sumLeftQty + Convert.ToDecimal(lblInStockQty.Text);
                }
                if (lblReqQTY.Text != null && lblReqQTY.Text != "")
                {
                    SumRequired_Qty = SumRequired_Qty + Convert.ToDecimal(lblReqQTY.Text);
                }
                if (lblReqRaiesed.Text != null && lblReqRaiesed.Text != "")
                {
                    sumRequisition = sumRequisition + Convert.ToDecimal(lblReqRaiesed.Text);
                }
                if (lblMoq.Text != null && lblMoq.Text != "")
                {
                    sumMOQ = sumMOQ + Convert.ToDecimal(lblMoq.Text);
                }
                if (lblReorderQty.Text != null && lblReorderQty.Text != "")
                {
                    SumReOrder_Qty = SumReOrder_Qty + Convert.ToDecimal(lblReorderQty.Text);
                }
                if (lblPOQTY.Text != null && lblPOQTY.Text != "")
                {
                    SumPO_Qty = SumPO_Qty + Convert.ToDecimal(lblPOQTY.Text);
                }
                if (lblRecQty.Text != null && lblRecQty.Text != "")
                {
                    SumRec_Qty = SumRec_Qty + Convert.ToDecimal(lblRecQty.Text);
                }
                if (lblHandlingCharges.Text != null && lblHandlingCharges.Text != "")
                {
                    SumFOC_Qty = SumFOC_Qty + Convert.ToDecimal(lblHandlingCharges.Text);
                }
                if (lblRecAgReqQty.Text != null && lblRecAgReqQty.Text != "")
                {
                    SumExtra_Qty = SumExtra_Qty + Convert.ToDecimal(lblRecAgReqQty.Text);
                }
                if (lblGrnQty.Text != null && lblHandlingCharges.Text != "")
                {
                    SumGRN_Qty = SumGRN_Qty + Convert.ToDecimal(lblGrnQty.Text);
                }
                if (lblConsumedQty.Text != null && lblConsumedQty.Text != "")
                {
                    SumCon_Qty = SumCon_Qty + Convert.ToDecimal(lblConsumedQty.Text);
                }
                if (lblTransferQty.Text != null && lblTransferQty.Text != "")
                {
                    SumTransfer_Qty = SumTransfer_Qty + Convert.ToDecimal(lblTransferQty.Text);
                }
                //if (lblTransferAmt.Text != null && lblTransferAmt.Text != "")
                //{
                //    SumTransfer_Amt = SumTransfer_Amt + Convert.ToDecimal(lblTransferAmt.Text);
                //}
                if (lblBal_Qty_Rec.Text != null && lblBal_Qty_Rec.Text != "")
                {
                    SumBal_Qty_Rec = SumBal_Qty_Rec + Convert.ToDecimal(lblBal_Qty_Rec.Text);
                }
                #endregion

                #region Set Selected Row Color & FOC Color
                HiddenField HMatID = (HiddenField)e.Item.FindControl("hdOlID");
                if (Session["UID"] == null)
                    Session["UID"] = "27";

                if (Session["UID"] != null)
                {
                    if (Session["UID"].ToString() == HMatID.Value)
                    {
                        e.Item.BackColor = System.Drawing.Color.SkyBlue;
                    }
                }
                string foc_clr = ((DataTable)ViewState["dt"]).Rows[e.Item.ItemIndex]["FOC_CLR"].ToString();
                string cutwaste_clr = ((DataTable)ViewState["dt"]).Rows[e.Item.ItemIndex]["CutAndWaste_CLR"].ToString();
                string debitmark_clr = ((DataTable)ViewState["dt"]).Rows[e.Item.ItemIndex]["Debit_Mark_CLR"].ToString();

                foc_clr = foc_clr.Trim();
                cutwaste_clr = cutwaste_clr.Trim();
                debitmark_clr = debitmark_clr.Trim();
                LinkButton lnkbtn_FOC = (LinkButton)e.Item.FindControl("lnkbtn_FOC");

                if (foc_clr == "N" && cutwaste_clr == "N" && debitmark_clr == "N")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "N" && cutwaste_clr == "N" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "N" && cutwaste_clr == "" && debitmark_clr == "N")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "" && cutwaste_clr == "N" && debitmark_clr == "N")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "" && cutwaste_clr == "" && debitmark_clr == "N")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "N" && cutwaste_clr == "" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "" && cutwaste_clr == "N" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Red;
                else if (foc_clr == "Y" && cutwaste_clr == "Y" && debitmark_clr == "Y")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "Y" && cutwaste_clr == "Y" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "Y" && cutwaste_clr == "" && debitmark_clr == "Y")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "" && cutwaste_clr == "Y" && debitmark_clr == "Y")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "" && cutwaste_clr == "" && debitmark_clr == "Y")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "Y" && cutwaste_clr == "" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                else if (foc_clr == "" && cutwaste_clr == "Y" && debitmark_clr == "")
                    lnkbtn_FOC.ForeColor = System.Drawing.Color.Green;
                #endregion

                #region Bind Dropdown


                #endregion

                #region FOC column Tooltip
                Control FOC = e.Item.FindControl("lnkbtn_FOC");
                if (!Object.Equals(FOC, null))
                {
                    if (!Object.Equals(this.RadTooTip_FOC, null))
                    {
                        HiddenField Index = (HiddenField)e.Item.FindControl("hd_Index");
                        this.RadTooTip_FOC.TargetControls.Add(FOC.ClientID, Index.Value, true);

                    }
                }
                #endregion

                #region rate column Tooltip
                Control Rate = e.Item.FindControl("lblRate");
                if (!Object.Equals(FOC, null))
                {
                    if (!Object.Equals(this.RadTooTip_FOC, null))
                    {
                        HiddenField Index = (HiddenField)e.Item.FindControl("hd_Index");
                        this.RadToolTipRec_Rate.TargetControls.Add(Rate.ClientID, Index.Value, true);

                    }
                }
                #endregion
            }
        }
        catch
        {
        }
        try
        {
            if (e.Item is GridFooterItem)
            {
                #region Set Footer Sum
                GridFooterItem item = (GridFooterItem)e.Item;

                // e.Item.BackColor = System.Drawing.Color.LightGray;

                //GetSum();
                ((Label)e.Item.FindControl("lblRecTotalAmount")).Text = SumReceived.ToString();
                ((Label)e.Item.FindControl("lblConTotalAmount")).Text = sumConsumed.ToString();
                ((Label)e.Item.FindControl("lblInStockTotalAmount")).Text = sumInStock.ToString();
                ((Label)e.Item.FindControl("LblLeftOverQty")).Text = sumLeftQty.ToString();
                ((Label)e.Item.FindControl("lblTotalReqQTY")).Text = SumRequired_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotalReq_Raiesed")).Text = sumRequisition.ToString();
                ((Label)e.Item.FindControl("lblTotal_Moq")).Text = sumMOQ.ToString();
                ((Label)e.Item.FindControl("lblTotalReorder_Qty")).Text = SumReOrder_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_POQTY")).Text = SumPO_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_RecQty")).Text = SumRec_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_HandlingCharges")).Text = SumFOC_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_RecAgReqQty")).Text = SumExtra_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotalGrnQty")).Text = SumGRN_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_Con_Qty")).Text = SumCon_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_TransferQty")).Text = SumTransfer_Qty.ToString();
                //((Label)e.Item.FindControl("lblTotal_TransferAmt")).Text = SumTransfer_Amt.ToString();
                ((Label)e.Item.FindControl("lblTotal_Bal_Qty_Rec")).Text = SumBal_Qty_Rec.ToString();

                ((Label)e.Item.FindControl("lblTotalNet")).Text = (Convert.ToInt32(SumRec_Qty - SumFOC_Qty)).ToString();
                ((Label)e.Item.FindControl("lblTotal_RecAgReqQtyPer")).Text = Convert.ToInt32(((SumExtra_Qty * 100) / SumGRN_Qty)).ToString();

                SumReceived = 0;
                sumConsumed = 0;
                sumInStock = 0;
                sumLeftQty = 0;
                SumRequired_Qty = 0;
                sumRequisition = 0;
                sumMOQ = 0;
                SumReOrder_Qty = 0;
                SumPO_Qty = 0;
                SumRec_Qty = 0;
                SumFOC_Qty = 0;
                SumExtra_Qty = 0;
                SumGRN_Qty = 0;
                SumCon_Qty = 0;
                SumTransfer_Qty = 0;
                SumTransfer_Amt = 0;
                SumBal_Qty_Rec = 0;
                #endregion
            }
        }
        catch
        {
        }
    }

    protected void gvStyleFabric_Acc_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        if (ViewState["KeyNumber"] != null)
        {
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        }
    }
    #endregion
    #region Method: Get Sum, Export
    public void GetSum()
    {
        try
        {
            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                Label lblRecAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRecAmount"));
                Label lblConAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblConAmount"));
                Label lblInStockAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockAmount"));
                Label lblInStockQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty"));
                Label lblReqQTY = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblReqQTY"));
                Label lblReqRaiesed = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblReqRaiesed"));
                Label lblMoq = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblMoq"));
                Label lblReorderQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("Label2"));
                LinkButton lblPOQTY = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblPOQTY"));
                LinkButton lblRecQty = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblRecQty"));
                Label lblHandlingCharges = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblHandlingCharges"));
                Label lblRecAgReqQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRecAgReqQty"));
                Label lblGrnQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblGrnQty"));
                LinkButton lblConsumedQty = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblIssueQty"));
                Label lblTransferQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblTransferQty"));
                Label lblTransferAmt = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblTransferAmt"));
                Label lblBal_Qty_Rec = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblBal_Qty_Rec"));

                if (lblRecAmount.Text != null && lblRecAmount.Text != "")
                {
                    SumReceived = SumReceived + Convert.ToDecimal(lblRecAmount.Text);
                }

                if (lblConAmount.Text != null && lblConAmount.Text != "")
                {
                    sumConsumed = sumConsumed + Convert.ToDecimal(lblConAmount.Text);
                }

                if (lblInStockAmount.Text != null && lblInStockAmount.Text != "")
                {
                    sumInStock = sumInStock + Convert.ToDecimal(lblInStockAmount.Text);
                }
                if (lblInStockQty.Text != null && lblInStockQty.Text != "")
                {
                    sumLeftQty = sumLeftQty + Convert.ToDecimal(lblInStockQty.Text);
                }
                if (lblReqQTY.Text != null && lblReqQTY.Text != "")
                {
                    SumRequired_Qty = SumRequired_Qty + Convert.ToDecimal(lblReqQTY.Text);
                }
                if (lblReqRaiesed.Text != null && lblReqRaiesed.Text != "")
                {
                    sumRequisition = sumRequisition + Convert.ToDecimal(lblReqRaiesed.Text);
                }
                if (lblMoq.Text != null && lblMoq.Text != "")
                {
                    sumMOQ = sumMOQ + Convert.ToDecimal(lblMoq.Text);
                }
                if (lblReorderQty.Text != null && lblReorderQty.Text != "")
                {
                    SumReOrder_Qty = SumReOrder_Qty + Convert.ToDecimal(lblReorderQty.Text);
                }
                if (lblPOQTY.Text != null && lblPOQTY.Text != "")
                {
                    SumPO_Qty = SumPO_Qty + Convert.ToDecimal(lblPOQTY.Text);
                }
                if (lblRecQty.Text != null && lblRecQty.Text != "")
                {
                    SumRec_Qty = SumRec_Qty + Convert.ToDecimal(lblRecQty.Text);
                }
                if (lblHandlingCharges.Text != null && lblHandlingCharges.Text != "")
                {
                    SumFOC_Qty = SumFOC_Qty + Convert.ToDecimal(lblHandlingCharges.Text);
                }
                if (lblRecAgReqQty.Text != null && lblRecAgReqQty.Text != "")
                {
                    SumExtra_Qty = SumExtra_Qty + Convert.ToDecimal(lblRecAgReqQty.Text);
                }
                if (lblGrnQty.Text != null && lblHandlingCharges.Text != "")
                {
                    SumGRN_Qty = SumGRN_Qty + Convert.ToDecimal(lblGrnQty.Text);
                }
                if (lblConsumedQty.Text != null && lblConsumedQty.Text != "")
                {
                    SumCon_Qty = SumCon_Qty + Convert.ToDecimal(lblConsumedQty.Text);
                }
                if (lblTransferQty.Text != null && lblTransferQty.Text != "")
                {
                    SumTransfer_Qty = SumTransfer_Qty + Convert.ToDecimal(lblTransferQty.Text);
                }
                if (lblTransferAmt.Text != null && lblTransferAmt.Text != "")
                {
                    SumTransfer_Amt = SumTransfer_Amt + Convert.ToDecimal(lblTransferAmt.Text);
                }
                if (lblBal_Qty_Rec.Text != null && lblBal_Qty_Rec.Text != "")
                {
                    SumBal_Qty_Rec = SumBal_Qty_Rec + Convert.ToDecimal(lblBal_Qty_Rec.Text);
                }
            }
        }
        catch
        {

        }
    }

    public void Export()
    {
        try
        {
            //Response.Clear();
            //Response.AddHeader("content-disposition", "attachment;filename=Left_Over_Invetory.xls");
            //Response.Charset = "";
            //Response.ContentType = "application/vnd.xls";
            //System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            //System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            //for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            //{
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdOlID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMaterialID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMType"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdColorID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdPrintID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdSize"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdProcess"));

            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdImport"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdComapnyID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdAccType"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdQuaityID"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdstyle"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_Index"));
            //    Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_BuyerID"));
            //    Page.Form.Controls.Add((Label)gvStyleFabric_Acc.Items[i].FindControl("lblPOQTY"));
            //    Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
            //    Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable"));
            //    //Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("ddReuseableStyle"));
            //    Page.Form.Controls.Add((AjaxControlToolkit.FilteredTextBoxExtender)gvStyleFabric_Acc.Items[i].FindControl("ft_txtDeadLock"));
            //    Page.Form.Controls.Add((AjaxControlToolkit.FilteredTextBoxExtender)gvStyleFabric_Acc.Items[i].FindControl("ft_txtReuseable"));
            //}

            //gvStyleFabric_Acc.RenderControl(htmlWrite);
            //Response.Write(stringWrite.ToString());
            //Response.End();

            string str = "Sp_SelectFabAccPoDetailExcel '" + ViewState["Key_number"].ToString() + "','" + ViewState["MaterialType"].ToString() + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            GridView DataGrid1 = new GridView();
            DataGrid1.DataSource = dt;
            DataGrid1.DataBind();
            if (DataGrid1.Rows.Count > 0)
            {
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "EXCELACCFAB.xls"));
                Response.ContentType = "application/ms-excel";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                DataGrid1.Visible = true;
                DataGrid1.AllowPaging = false;
                DataGrid1.HeaderRow.Style.Add("background-color", "#6B696B");
                DataGrid1.RenderControl(htw);
                Response.Write(sw.ToString());
                Response.End();
                DataGrid1.Visible = false;
            }


        }
        catch
        {
        }
    }
    #endregion
    #region Methods : Bind Dropdowns
    public void BindBuyerDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateBuyer", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            cmd.Parameters.AddWithValue("@Permises", retCompcode);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtBuyer);
            con.Close();
        }
        catch
        {
        }
    }
    public void BindPartyDropdown()
    {
        string str = "(Select '0' as 'id','- Select -' as Party Union select id,Alias as Party from PTY_MT where isnull(UnitInHouse,0)=1) order by Party asc";
        dtParty = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
    }
    public void BindStyleDropDown(DropDownList ddBuyer, DropDownList ddStyle)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateStyle", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dtStyle = new DataTable();
            cmd.Parameters.AddWithValue("@BuyerID", ddBuyer.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtStyle);
            con.Close();
            if (dtStyle.Rows.Count > 0)
            {
                ddStyle.DataSource = dtStyle;
                ddStyle.DataValueField = "id";
                ddStyle.DataTextField = "Style";
                ddStyle.DataBind();
            }
        }
        catch
        {
        }
    }
    public void BindKeyNumberDropDown(DropDownList ddStyle, DropDownList ddKeyNumber)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@StyleID", ddStyle.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                ddKeyNumber.DataSource = dt;
                ddKeyNumber.DataValueField = "id";
                ddKeyNumber.DataTextField = "Key_Number";
                ddKeyNumber.DataBind();
            }
        }
        catch
        {
        }
    }
    #endregion

    //#region Method : Insert
    //    public void Insert()
    //{
    //    try
    //    {
    //        int ret = 0;
    //        for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
    //        {
    //            try
    //            {
    //                if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
    //                {
    //                    if ((((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text != "") ||
    //                        (((((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text != "")) &&
    //                        (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue != "0") &&
    //                        (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue != "0") &&
    //                        (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber")).SelectedValue != "0")) ||
    //                        (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text != "" &&
    //                        ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName")).SelectedValue != "0"))
    //                    {
    //                        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
    //                        SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
    //                        cmd.CommandType = CommandType.StoredProcedure;
    //                        con.Open();

    //                        cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMType")).Value);
    //                        cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMaterialID")).Value);

    //                        cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdAccType")).Value);
    //                        cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdSize")).Value);

    //                        cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdPrintID")).Value);
    //                        cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdQuaityID")).Value);

    //                        cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdColorID")).Value);
    //                        cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty")).Text);

    //                        if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text != "")
    //                        {
    //                            cmd.Parameters.AddWithValue("@Qty_Issued", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text);
    //                        }
    //                        else
    //                        {
    //                            cmd.Parameters.AddWithValue("@Qty_Issued", 0);
    //                        }
    //                        cmd.Parameters.AddWithValue("@UOM", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblConUOM")).Text);
    //                        cmd.Parameters.AddWithValue("@Rate", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRate")).Text);
    //                        cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdProcess")).Value);
    //                        cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdImport")).Value);
    //                        cmd.Parameters.AddWithValue("@remark", "");


    //                        if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text != "")
    //                        {
    //                            cmd.Parameters.AddWithValue("@DeadStock", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text);
    //                        }
    //                        else
    //                        {
    //                            cmd.Parameters.AddWithValue("@DeadStock", 0);
    //                        }

    //                        cmd.Parameters.AddWithValue("@TargetBuyer", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue);
    //                        cmd.Parameters.AddWithValue("@TargetStyle", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddStyle")).SelectedValue);
    //                        cmd.Parameters.AddWithValue("@TargetKeyNumber", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber")).SelectedItem.Text);

    //                        // cmd.Parameters.AddWithValue("@challanno", "P14");
    //                        cmd.Parameters.AddWithValue("@compcode", retCompcode);
    //                        cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToShortDateString());

    //                        cmd.Parameters.AddWithValue("@general", "G");
    //                        cmd.Parameters.AddWithValue("@vendor", 0);
    //                        cmd.Parameters.AddWithValue("@Order_type", "Ge");
    //                        cmd.Parameters.AddWithValue("@Status", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_ShippedStatus")).SelectedItem.Text);
    //                        cmd.Parameters.AddWithValue("@PO_NO", "");
    //                        cmd.Parameters.AddWithValue("@sname", 0);
    //                        cmd.Parameters.AddWithValue("@company", 1);
    //                        cmd.Parameters.AddWithValue("@factory", 8);
    //                        cmd.Parameters.AddWithValue("@USERNM", LoginName);
    //                        cmd.Parameters.AddWithValue("@username", LoginName);
    //                        cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
    //                        cmd.Parameters.AddWithValue("@Merchant", 0);
    //                        cmd.Parameters.AddWithValue("@STYLE", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_Style")).SelectedValue);
    //                        cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_BuyerID")).Value);
    //                        cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
    //                        if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text != "")
    //                        {
    //                            cmd.Parameters.AddWithValue("@IssueQty", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text);
    //                        }
    //                        else
    //                        {
    //                            cmd.Parameters.AddWithValue("@PartyName", 0);
    //                        }
    //                        cmd.Parameters.AddWithValue("@PartyName", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName")).SelectedValue);

    //                        ret = ret + cmd.ExecuteNonQuery();
    //                        con.Close();
    //                    }
    //                }
    //            }
    //            catch
    //            {
    //            }

    //        }

    //        if (ret != 0)
    //        {
    //            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
    //            //Refress Data of cuurent keyNumber
    //            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
    //            SqlCommand cmd = new SqlCommand("Get_OL_OrderSpecification", con);
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            con.Open();
    //            cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
    //            cmd.ExecuteNonQuery();
    //            con.Close();
    //            //Bind Grid
    //            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

    //        }
    //        else
    //        {
    //            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

    //        }
    //    }
    //    catch
    //    {
    //        //Bind Grid
    //        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

    //    }

    //}
    //#endregion

    #region Method : Insert
    public void InsertFreshIssue(GridDataItem gvItem)
    {
        try
        {
            string ret = string.Empty;

            try
            {
                if ((((TextBox)gvItem.FindControl("txtIssueQty")).Text != "" &&
                    ((DropDownList)gvItem.FindControl("ddPartyName")).SelectedValue != "0")
                    )
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                    cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                    cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                    cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                    cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                    cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                    cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                    cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);



                    cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                    cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                    cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                    cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                    cmd.Parameters.AddWithValue("@remark", ((TextBox)gvItem.FindControl("txtRemark")).Text);



                    cmd.Parameters.AddWithValue("@TargetBuyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@TargetStyle", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    // cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                    if (((TextBox)gvItem.FindControl("txtIssueQty")).Text != "")
                    {
                        cmd.Parameters.AddWithValue("@PartyName", ((DropDownList)gvItem.FindControl("ddPartyName")).SelectedValue);
                        cmd.Parameters.AddWithValue("@FIssueQty", ((TextBox)gvItem.FindControl("txtIssueQty")).Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", 0);

                    }
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    // ret = ret + cmd.ExecuteNonQuery();

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }

            }
            catch
            {
            }

            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);

                string url = "../ExportOrder/Report/Issue_Challan/IssueChallan.aspx?ChallanNo=" + ret + "&MatType=" + ((HiddenField)gvItem.FindControl("hdMType")).Value + "";
                string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1100,height=800,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }
    }
    public void InsertTo_OtherStyleWithPO(GridDataItem gvItem)
    {
        try
        {
            string ret = string.Empty;

            try
            {
                if (
                    (((((TextBox)gvItem.FindControl("TxtQtyWithPO")).Text != "")) &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddKeyNumber")).SelectedValue != "0"))
                    )
                {



                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                    cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                    cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                    cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                    cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                    cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                    cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                    cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);



                    cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                    cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                    cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                    cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                    cmd.Parameters.AddWithValue("@remark", ((TextBox)gvItem.FindControl("txtRemark")).Text);



                    cmd.Parameters.AddWithValue("@TargetBuyer", ((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetStyle", ((DropDownList)gvItem.FindControl("ddStyle")).SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ((DropDownList)gvItem.FindControl("ddKeyNumber")).SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);


                    cmd.Parameters.AddWithValue("@GRNwithPOQty", ((TextBox)gvItem.FindControl("TxtQtyWithPO")).Text);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();
                    con.Close();


                }

            }
            catch
            {
            }

            //}

            if (ret != "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);

                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void InsertTo_OtherStyleWithOutPO(GridDataItem gvItem)
    {
        try
        {
            string ret = String.Empty;
            try
            {

                if ((((TextBox)gvItem.FindControl("TxtQtyWithoutPO")).Text != "")
                    )
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                    cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                    cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                    cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                    cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                    cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                    cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                    cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);
                    //  cmd.Parameters.AddWithValue("@Qty_Issued", 0);

                    cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                    cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                    cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                    cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                    cmd.Parameters.AddWithValue("@remark", "");



                    cmd.Parameters.AddWithValue("@TargetBuyer", ((DropDownList)gvItem.FindControl("DDlBuyerWithoutPo")).SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetStyle", ((DropDownList)gvItem.FindControl("DDlStyleWithoutPo")).SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ((DropDownList)gvItem.FindControl("DDlKeyNumberWithoutPo")).SelectedItem.Text);

                    // cmd.Parameters.AddWithValue("@challanno", "P14");
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);

                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);


                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", ((TextBox)gvItem.FindControl("TxtQtyWithoutPO")).Text);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");

                    // ret = ret + cmd.ExecuteNonQuery();

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('New Challan No Genrated : " + ret + "');", true);
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void ReusableTransferTo_OtherStyle(GridDataItem gvItem)
    {
        try
        {
            int ret = 0;
            try
            {
                string strPCompCode = string.Empty, str = string.Empty, StrNewpo = string.Empty;
                str = "Select P_Compcode from Export_Order where Key_number='" + ((HiddenField)gvItem.FindControl("HKey_Number")).Value + "'";
                strPCompCode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                StrNewpo = GetPONo(((HiddenField)gvItem.FindControl("hdImport")).Value, strPCompCode, ((HiddenField)gvItem.FindControl("hdMType")).Value);

                RadGrid GVReuTransferOther = (RadGrid)gvItem.FindControl("GVReuTransferOther");



                if ((((TextBox)gvItem.FindControl("TxtTrfGRN")).Text != "") ||

                    (((((TextBox)gvItem.FindControl("TxtQtyWithPO")).Text != "")) &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddKeyNumber")).SelectedValue != "0")) ||
                    (((TextBox)gvItem.FindControl("txtIssueQty")).Text != "" &&
                    ((DropDownList)gvItem.FindControl("ddPartyName")).SelectedValue != "0")
                    || (((TextBox)gvItem.FindControl("txtProdIssueQty")).Text != "")
                    )
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    con.Open();

                    for (int i = 0; i < GVReuTransferOther.Items.Count; i++)
                    {

                        SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        Label LblBalanceQty = (Label)GVReuTransferOther.Items[i].FindControl("LblBalanceQty");
                        Label LblKey_Number = (Label)GVReuTransferOther.Items[i].FindControl("LblKey_Number");
                        Label LblStyle = (Label)GVReuTransferOther.Items[i].FindControl("LblStyle");
                        Label LblBuyer = (Label)GVReuTransferOther.Items[i].FindControl("LblBuyer");
                        HiddenField HBuyerId = (HiddenField)GVReuTransferOther.Items[i].FindControl("HBuyerId");
                        HiddenField HStyleId = (HiddenField)GVReuTransferOther.Items[i].FindControl("HStyleId");

                        TextBox TxtReusableQty = (TextBox)GVReuTransferOther.Items[i].FindControl("TxtReusableQty");


                        if (float.Parse(TxtReusableQty.Text) > 0)
                        {
                            cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                            cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                            cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                            cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                            cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                            cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                            cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                            cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);


                            cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                            cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                            cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                            cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                            cmd.Parameters.AddWithValue("@remark", "");

                            cmd.Parameters.AddWithValue("@TargetBuyer", int.Parse((HBuyerId.Value == "" ? "0" : HBuyerId.Value)));
                            cmd.Parameters.AddWithValue("@TargetStyle", int.Parse((HStyleId.Value == "" ? "0" : HStyleId.Value)));
                            cmd.Parameters.AddWithValue("@TargetKeyNumber", LblKey_Number.Text);


                            cmd.Parameters.AddWithValue("@compcode", retCompcode);
                            cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);

                            cmd.Parameters.AddWithValue("@general", "G");
                            cmd.Parameters.AddWithValue("@vendor", 0);
                            cmd.Parameters.AddWithValue("@Order_type", "Ge");
                            cmd.Parameters.AddWithValue("@Status", "Fresh");
                            cmd.Parameters.AddWithValue("@PO_NO", "");
                            cmd.Parameters.AddWithValue("@sname", 0);
                            cmd.Parameters.AddWithValue("@company", 1);
                            cmd.Parameters.AddWithValue("@factory", 8);
                            cmd.Parameters.AddWithValue("@USERNM", LoginName);
                            cmd.Parameters.AddWithValue("@username", LoginName);
                            cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                            cmd.Parameters.AddWithValue("@Merchant", 0);
                            cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                            cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                            cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                            // cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                            cmd.Parameters.AddWithValue("@PartyName", 0);
                            cmd.Parameters.AddWithValue("@FIssueQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                            cmd.Parameters.AddWithValue("@RTransferStyle", ((TextBox)gvItem.FindControl("TxtTrfGRN")).Text);
                            cmd.Parameters.AddWithValue("@TransferReusable", 0);
                            cmd.Parameters.AddWithValue("@DeadStock", 0);
                            cmd.Parameters.AddWithValue("@PO_Number", StrNewpo);

                            ret = ret + cmd.ExecuteNonQuery();
                        }
                    }
                    con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != 0)
            {
                string Pcompcode = string.Empty;
                string str_CompCode = "select P_CompCode  from EXPORT_ORDER where KEY_NUMBER='" + ((HiddenField)gvItem.FindControl("HKey_Number")).Value + "'";
                Pcompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void TransferTo_Reusable(GridDataItem gvItem, string TxtTransferReusable)
    {
        try
        {
            int ret = 0;

            try
            {
                if ((TxtTransferReusable != "") ||

                    (((((TextBox)gvItem.FindControl("TxtQtyWithPO")).Text != "")) &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddKeyNumber")).SelectedValue != "0")) ||
                    (((TextBox)gvItem.FindControl("txtIssueQty")).Text != "" &&
                    ((DropDownList)gvItem.FindControl("ddPartyName")).SelectedValue != "0")
                    || (((TextBox)gvItem.FindControl("txtProdIssueQty")).Text != "")
                    )
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                    cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                    cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                    cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                    cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                    cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                    cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                    cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);

                    cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                    cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                    cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                    cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                    cmd.Parameters.AddWithValue("@remark", "");

                    cmd.Parameters.AddWithValue("@TargetBuyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@TargetStyle", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);

                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);

                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", TxtTransferReusable);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");



                    ret = ret + cmd.ExecuteNonQuery();
                    con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != 0)
            {
                string Pcompcode = string.Empty;
                string str_CompCode = "select P_CompCode  from EXPORT_ORDER where KEY_NUMBER='" + ((HiddenField)gvItem.FindControl("HKey_Number")).Value + "'";
                Pcompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void TransferTo_DeadStock(GridDataItem gvItem)
    {
        try
        {
            int ret = 0;
            try
            {
                if ((((TextBox)gvItem.FindControl("txtDeadLock")).Text != "") ||

                    (((((TextBox)gvItem.FindControl("TxtQtyWithPO")).Text != "")) &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddBuyer")).SelectedValue != "0") &&
                    (((DropDownList)gvItem.FindControl("ddKeyNumber")).SelectedValue != "0")) ||
                    (((TextBox)gvItem.FindControl("txtIssueQty")).Text != "" &&
                    ((DropDownList)gvItem.FindControl("ddPartyName")).SelectedValue != "0")
                    || (((TextBox)gvItem.FindControl("txtProdIssueQty")).Text != "")
                    )
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvItem.FindControl("hdMType")).Value);
                    cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvItem.FindControl("hdMaterialID")).Value);

                    cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvItem.FindControl("hdAccType")).Value);
                    cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvItem.FindControl("hdSize")).Value);

                    cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvItem.FindControl("hdPrintID")).Value);
                    cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvItem.FindControl("hdQuaityID")).Value);

                    cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvItem.FindControl("hdColorID")).Value);
                    cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvItem.FindControl("lblInStockQty")).Text);




                    cmd.Parameters.AddWithValue("@UOM", ((Label)gvItem.FindControl("lblPURUOM")).Text);
                    cmd.Parameters.AddWithValue("@Rate", ((Label)gvItem.FindControl("lblRate")).Text);
                    cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvItem.FindControl("hdProcess")).Value);
                    cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvItem.FindControl("hdImport")).Value);
                    cmd.Parameters.AddWithValue("@remark", "");


                    cmd.Parameters.AddWithValue("@TargetBuyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@TargetStyle", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now);

                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", ((HiddenField)gvItem.FindControl("hdstyle")).Value);
                    cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvItem.FindControl("hd_BuyerID")).Value);
                    cmd.Parameters.AddWithValue("@Key_number", ((HiddenField)gvItem.FindControl("HKey_Number")).Value);
                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", ((TextBox)gvItem.FindControl("TxtTransferReusable")).Text);
                    cmd.Parameters.AddWithValue("@PO_Number", "");

                    ret = ret + cmd.ExecuteNonQuery();
                    con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != 0)
            {
                string Pcompcode = string.Empty;
                string str_CompCode = "select P_CompCode  from EXPORT_ORDER where KEY_NUMBER='" + ((HiddenField)gvItem.FindControl("HKey_Number")).Value + "'";
                Pcompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);

                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    #endregion
    #region Submit Button Event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        _Validation();
        if (validation != "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Fill Data.');", true);

        }
        else if (strSumValidation != "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Sum 0f issued qty should be less then the left over qty.');", true);

        }
        else
        {
            // Insert();

        }

    }
    #endregion
    #region Validations
    protected void _Validation()
    {
        validation = "";
        strSumValidation = "";

        #region Required conditions
        for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
        {
            try
            {
                if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
                {
                    TextBox txtDeadLock = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
                    TextBox TxtQtyWithPO = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("TxtQtyWithPO"));
                    TextBox txtIssueQty = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty"));
                    DropDownList ddBuyer = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer"));
                    DropDownList ddStyle = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddStyle"));
                    DropDownList ddKeyNumber = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber"));
                    DropDownList ddPartyName = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName"));
                    ImageButton imgbtn_OpenPopup = ((ImageButton)gvStyleFabric_Acc.Items[i].FindControl("imgbtn_OpenPopup"));

                    if (TxtQtyWithPO.Text != "" || ddBuyer.SelectedValue != "0" || ddStyle.SelectedValue != "0" || ddKeyNumber.SelectedValue != "0")
                    {
                        if (TxtQtyWithPO.Text == "" || TxtQtyWithPO.Text == "0")
                        {
                            //txtReuseable.Style.Add("Border-Color", "Red");
                            validation = "Exists";
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                        }
                        else if (ddBuyer.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                        else if (ddStyle.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                        else if (ddKeyNumber.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                    }
                    else
                    {
                        imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                    }
                    if (validation == "")
                    {
                        if (txtIssueQty.Text != "" || ddPartyName.SelectedValue != "0")
                        {
                            if (txtIssueQty.Text == "" || txtIssueQty.Text == "0")
                            {
                                //txtReuseable.Style.Add("Border-Color", "Red");
                                validation = "Exists";
                                imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            }
                            else if (ddPartyName.SelectedValue == "0")
                            {
                                imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                                validation = "Exists";
                            }
                        }
                        else
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                        }
                    }
                }
            }
            catch
            {
            }

        }
        #endregion

        #region Sum Condition
        if (validation == "")
        {
            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                try
                {
                    if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
                    {
                        TextBox txtDeadLock = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
                        TextBox TxtQtyWithPO = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("TxtQtyWithPO"));
                        TextBox txtIssueQty = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty"));
                        Label lblInStockQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty"));
                        ImageButton imgbtn_OpenPopup = ((ImageButton)gvStyleFabric_Acc.Items[i].FindControl("imgbtn_OpenPopup"));

                        int deadstock = 0;
                        int Reuseable = 0;
                        int Issue = 0;
                        if (txtDeadLock.Text == "")
                            deadstock = 0;
                        else
                            deadstock = Convert.ToInt32(txtDeadLock.Text);

                        if (TxtQtyWithPO.Text == "")
                            Reuseable = 0;
                        else
                            Reuseable = Convert.ToInt32(TxtQtyWithPO.Text);

                        if (txtIssueQty.Text == "")
                            Issue = 0;
                        else
                            Issue = Convert.ToInt32(txtIssueQty.Text);

                        if (deadstock + Reuseable + Issue > Convert.ToInt32(lblInStockQty.Text))
                        {
                            txtDeadLock.Style.Add("Border-Color", "Red");
                            TxtQtyWithPO.Style.Add("Border-Color", "Red");
                            txtIssueQty.Style.Add("Border-Color", "Red");
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            strSumValidation = "Exists";
                        }
                        else
                        {
                            txtDeadLock.Style.Add("Border-Color", "#CCC");
                            TxtQtyWithPO.Style.Add("Border-Color", "#CCC");
                            txtIssueQty.Style.Add("Border-Color", "#CCC");
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                        }
                    }
                }
                catch
                {
                }
            }
        }
        #endregion

    }
    #endregion

    protected void lnkbtnInStockTransferQty(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtnInStockQty = (LinkButton)sender;
            GridDataItem gvItem = (GridDataItem)lnkbtnInStockQty.NamingContainer;
            HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
            HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");

            HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
            HiddenField hdSize = (HiddenField)gvItem.FindControl("hdSize");
            HiddenField hdAccType = (HiddenField)gvItem.FindControl("hdAccType");
            HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
            HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");
            Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
            HiddenField HKey_Number = (HiddenField)gvItem.FindControl("HKey_Number");

            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + HKey_Number.Value + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType= " + hdAccType.Value + "&Filter=&Process=" + hdProcess.Value + "&Import=" + hdImport.Value + "&Units=" + lblPURUOM2.Text + "&TransferStock=1";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }
        catch
        { }
    }

    protected void lnkbtnInStockQty_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtnInStockQty = (LinkButton)sender;
            GridDataItem gvItem = (GridDataItem)lnkbtnInStockQty.NamingContainer;
            HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
            HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");

            HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
            HiddenField hdSize = (HiddenField)gvItem.FindControl("hdSize");
            HiddenField hdAccType = (HiddenField)gvItem.FindControl("hdAccType");
            HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
            HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");
            Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
            HiddenField HKey_Number = (HiddenField)gvItem.FindControl("HKey_Number");

            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + HKey_Number.Value + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType= " + hdAccType.Value + "&Filter=&Process=" + hdProcess.Value + "&Import=" + hdImport.Value + "&Units=" + lblPURUOM2.Text + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        { }
    }
    protected void lnkbtnInFabric_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtnInStockQty = (LinkButton)sender;
            GridDataItem gvItem = (GridDataItem)lnkbtnInStockQty.NamingContainer;
            HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
            HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");

            HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
            HiddenField hdSize = (HiddenField)gvItem.FindControl("hdSize");
            HiddenField hdAccType = (HiddenField)gvItem.FindControl("hdAccType");
            HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
            HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

            Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
            string url = "../Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=&Key_Number=&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType= " + hdAccType.Value + "&Filter=&Process=" + hdProcess.Value + "&Import=" + hdImport.Value + "&Units=" + lblPURUOM2.Text + "";
            string s = "window.open('" + url + "', 'popup_MaterialCompleteDetail', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        { }
    }
    protected void lnkbtn_FOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_FOC = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)lnkbtn_FOC.NamingContainer;
        HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
        HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
    }
    protected void RadTooTip_Rec_Rate(object sender, ToolTipUpdateEventArgs e)
    {

        UpdateToolTipRate(e.Value, e.UpdatePanel);
    }
    private void UpdateToolTipRate(string Index, UpdatePanel panel)
    {

        string MaterialID = "";
        string MType = "";
        string ColorID = "";
        string PrintID = "";
        string Process = "";
        string QuaityID = "";
        string Key_Number = "";
        string AccType = "";
        string Style = "";
        string Buyer = "";


        MType = (gvStyleFabric_Acc.Items[Index].FindControl("hdMType") as HiddenField).Value;
        Style = (gvStyleFabric_Acc.Items[Index].FindControl("hdstyle") as HiddenField).Value;
        Key_Number = ViewState["KeyNumber"].ToString();
        MaterialID = (gvStyleFabric_Acc.Items[Index].FindControl("hdMaterialID") as HiddenField).Value;
        PrintID = (gvStyleFabric_Acc.Items[Index].FindControl("hdPrintID") as HiddenField).Value;
        QuaityID = (gvStyleFabric_Acc.Items[Index].FindControl("hdQuaityID") as HiddenField).Value;
        AccType = (gvStyleFabric_Acc.Items[Index].FindControl("hdAccType") as HiddenField).Value;
        ColorID = (gvStyleFabric_Acc.Items[Index].FindControl("hdColorID") as HiddenField).Value;
        Process = (gvStyleFabric_Acc.Items[Index].FindControl("hdProcess") as HiddenField).Value;
        Buyer = (gvStyleFabric_Acc.Items[Index].FindControl("hd_BuyerID") as HiddenField).Value;

        string[] path = new string[5];
        path[0] = Key_Number;
        path[1] = MaterialID;
        path[2] = PrintID;
        path[3] = ColorID;
        path[4] = QuaityID;

        Session["Ratepath"] = path;

        Control ctrl = Page.LoadControl("Controls/Rate_UC.ascx");
        ctrl.ID = "UC_Rate";
        panel.ContentTemplateContainer.Controls.Add(ctrl);

    }
    protected void RadTooTip_FOC_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {
        UpdateToolTip(e.Value, e.UpdatePanel);
    }
    private void UpdateToolTip(string Index, UpdatePanel panel)
    {
        string MaterialID = "";
        string MType = "";
        string ColorID = "";
        string PrintID = "";
        string Process = "";
        string QuaityID = "";
        string Key_Number = "";
        string AccType = "";
        string Style = "";
        string Buyer = "";

        string CompCode = "";
        try
        {
            MType = (gvStyleFabric_Acc.Items[Index].FindControl("hdMType") as HiddenField).Value;

            Style = (gvStyleFabric_Acc.Items[Index].FindControl("hdstyle") as HiddenField).Value;
            Key_Number = ViewState["KeyNumber"].ToString();
            CompCode = retCompcode;
            MaterialID = (gvStyleFabric_Acc.Items[Index].FindControl("hdMaterialID") as HiddenField).Value;
            PrintID = (gvStyleFabric_Acc.Items[Index].FindControl("hdPrintID") as HiddenField).Value;
            QuaityID = (gvStyleFabric_Acc.Items[Index].FindControl("hdQuaityID") as HiddenField).Value;
            AccType = (gvStyleFabric_Acc.Items[Index].FindControl("hdAccType") as HiddenField).Value;
            ColorID = (gvStyleFabric_Acc.Items[Index].FindControl("hdColorID") as HiddenField).Value;
            Process = (gvStyleFabric_Acc.Items[Index].FindControl("hdProcess") as HiddenField).Value;
            Buyer = (gvStyleFabric_Acc.Items[Index].FindControl("hd_BuyerID") as HiddenField).Value;

            Session["FOC_URL"] = "FOC_Large_UC.aspx?MaterialType=" + MType + "&CompCode=" + CompCode + "&Style=" + Style + "&Key_Number=" + Key_Number + "&MaterialID=" + MaterialID + "&Print=" + PrintID + "&Quality=" + QuaityID + "&AccType=" + AccType + "&ColorID=" + ColorID + "&Process=" + Process + "&Buyer=" + Buyer + "";

            Control ctrl = Page.LoadControl("Controls/FOC_Small_UC.ascx");
            ctrl.ID = "UC_FOCSmall";
            panel.ContentTemplateContainer.Controls.Add(ctrl);
            //  (ctrl.FindControl("hdMaterialID") as HiddenField).Value = KeyNo;

            string str = "select max(isnull(Debit_Mark_CLR,'')) Debit_Mark_CLR, max(Isnull(FOC_CLR,'')) FOC_CLR, max(Isnull(CutAndWaste_CLR,'')) CutAndWaste_CLR, ";
            str = str + " (Cast(Round(sum(isnull(Debit_Mark,0)),0) as int)) Debit_Qty, (Cast(Round(SUM(Isnull(FOC,0)),0) as int)) FOC, (Cast(Round(Sum(Isnull(CutAndWaste,0)),0) as int)) CutAndWaste from OL_OrderSpecification ";
            str = str + "where Key_Number='" + Key_Number + "' ";
            str = str + "AND MaterialID=" + MaterialID + " ";
            str = str + "AND ColorID=" + ColorID + " ";
            str = str + "AND PrintID=" + PrintID + " ";
            str = str + "AND QualityID=" + QuaityID + " ";
            str = str + "AND Process='" + Process + "' ";
            str = str + "AND materialType='" + MType + "' ";
            //str = str + "Group By  Debit_Mark_CLR, FOC_CLR, CutAndWaste_CLR  "; //, Debit_Qty , FOC , CutAndWaste";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                LinkButton lnkbtn_DebitQty = ((LinkButton)ctrl.FindControl("lnkbtn_DebitQty"));
                LinkButton lnkbtn_FOCQty = ((LinkButton)ctrl.FindControl("lnkbtn_FOCQty"));
                LinkButton lnkbtn_Cut_Waste = ((LinkButton)ctrl.FindControl("lnkbtn_Cut_Waste"));

                lnkbtn_DebitQty.Text = dt.Rows[0]["Debit_Qty"].ToString();
                lnkbtn_FOCQty.Text = dt.Rows[0]["FOC"].ToString();
                lnkbtn_Cut_Waste.Text = dt.Rows[0]["CutAndWaste"].ToString();

                if (dt.Rows[0]["Debit_Mark_CLR"].ToString().Trim() == "N")
                    lnkbtn_DebitQty.ForeColor = System.Drawing.Color.Red;
                if (dt.Rows[0]["Debit_Mark_CLR"].ToString().Trim() == "Y")
                    lnkbtn_DebitQty.ForeColor = System.Drawing.Color.Green;

                if (dt.Rows[0]["FOC_CLR"].ToString().Trim() == "N")
                    lnkbtn_FOCQty.ForeColor = System.Drawing.Color.Red;
                if (dt.Rows[0]["FOC_CLR"].ToString().Trim() == "Y")
                    lnkbtn_FOCQty.ForeColor = System.Drawing.Color.Green;

                if (dt.Rows[0]["CutAndWaste_CLR"].ToString().Trim() == "N")
                    lnkbtn_Cut_Waste.ForeColor = System.Drawing.Color.Red;
                if (dt.Rows[0]["CutAndWaste_CLR"].ToString().Trim() == "Y")
                    lnkbtn_Cut_Waste.ForeColor = System.Drawing.Color.Green;

                //panel.ID = "Update_Panel";

                //if (lnkbtn_DebitQty.Text != "")
                //{
                //    UpdatePanelControlTrigger trigger = new PostBackTrigger();
                //    trigger.ControlID = lnkbtn_DebitQty.UniqueID;
                //    panel.Triggers.Add(trigger);
                //}
                //if (lnkbtn_FOCQty.Text != "")
                //{
                //    UpdatePanelControlTrigger trigger2 = new PostBackTrigger();
                //    trigger2.ControlID = lnkbtn_FOCQty.UniqueID;
                //    panel.Triggers.Add(trigger2);
                //}
                //if (lnkbtn_Cut_Waste.Text != "")
                //{
                //    UpdatePanelControlTrigger trigger3 = new PostBackTrigger();
                //    trigger3.ControlID = lnkbtn_Cut_Waste.UniqueID;
                //    panel.Triggers.Add(trigger3);
                //}


            }
        }
        catch
        {
        }
    }
    protected void gvStyleFabric_Acc_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            FileUpload FileUpload1 = (FileUpload)itemS.FindControl("FileUpload1");
            FileUpload1.Attributes.Add("onchange", "CallServer('" + itemS.ItemIndex + "')");


            //TextBox txtDeadLock = (TextBox)itemS.FindControl("txtDeadLock");
            //// txtDeadLock.Attributes.Add("onchange", "validateMaxprodDead('" + itemS.ItemIndex + "')");
            //txtDeadLock.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");

            //TextBox txtIssueQty = (TextBox)itemS.FindControl("txtIssueQty");
            //txtIssueQty.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");
            //txtIssueQty.Attributes.Add("onKeyUp", "ShowFreshQty('" + itemS.ItemIndex + "')");
            ////txtIssueQty.Attributes.Add("onchange", "validateMaxprodFree('" + itemS.ItemIndex + "')");
            //txtIssueQty.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");

            //TextBox TxtQtyWithPO = (TextBox)itemS.FindControl("TxtQtyWithPO");
            ////txtReuseable.Attributes.Add("onchange", "validateMaxprodReuse('" + itemS.ItemIndex + "')");
            //TxtQtyWithPO.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");
            //TxtQtyWithPO.Attributes.Add("onKeyUp", "display('" + itemS.ItemIndex + "')");
            //TextBox TxtTrfGRN = (TextBox)itemS.FindControl("TxtTrfGRN");
            //TxtTrfGRN.Attributes.Add("onKeyUp", "displayGRN('" + itemS.ItemIndex + "')");
            //TxtTrfGRN.Attributes.Add("onchange", "validateMaxGRNQty('" + itemS.ItemIndex + "')");

            //DropDownList ddPartyName = (DropDownList)itemS.FindControl("ddPartyName");
            ////ddPartyName.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");
            //ddPartyName.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");

            //// DropDownList ddBuyer = (DropDownList)itemS.FindControl("ddBuyer");
            ////ddBuyer.Attributes.Add("onchange", "ShowReuseable('" + itemS.ItemIndex + "')");

            //// DropDownList ddStyle = (DropDownList)itemS.FindControl("ddStyle");
            //// ddStyle.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            ////  DropDownList ddKeyNumber = (DropDownList)itemS.FindControl("ddKeyNumber");
            ////  ddKeyNumber.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");



            //TextBox txtProdIssueQty = (TextBox)itemS.FindControl("txtProdIssueQty");
            //txtProdIssueQty.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");
            //// onKeyup="validateMaxprodIssue(this);"

            //TextBox TxtQtyWithoutPO = (TextBox)itemS.FindControl("TxtQtyWithoutPO");
            //TxtQtyWithoutPO.Attributes.Add("onKeyUp", "displayWithoutPO('" + itemS.ItemIndex + "')");
            //TxtQtyWithoutPO.Attributes.Add("onchange", "validateMaxprodIssue('" + itemS.ItemIndex + "')");
        }
    }

    protected void gvStyleFabric_Acc_ItemCommand(object source, GridCommandEventArgs e)
    {
        HiddenField hdMaterialID = (HiddenField)e.Item.FindControl("hdMaterialID");
        HiddenField hdColorID = (HiddenField)e.Item.FindControl("hdColorID");
        HiddenField hdPrintID = (HiddenField)e.Item.FindControl("hdPrintID");
        HiddenField hdQuaityID = (HiddenField)e.Item.FindControl("hdQuaityID");
        HiddenField hdMType = (HiddenField)e.Item.FindControl("hdMType");
        HiddenField hdSize = (HiddenField)e.Item.FindControl("hdSize");
        HiddenField hdAccType = (HiddenField)e.Item.FindControl("hdAccType");
        HiddenField hdstyle = (HiddenField)e.Item.FindControl("hdstyle");
        HiddenField hdMaterialType = (HiddenField)e.Item.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)e.Item.FindControl("hdProcess");
        HiddenField Import = (HiddenField)e.Item.FindControl("hdImport");
        Label lblPURUOM2 = (Label)e.Item.FindControl("lblPURUOM2");
        HiddenField hdOlID = (HiddenField)e.Item.FindControl("hdOlID");
        HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");

        //Label lblRate = (Label)e.Item.FindControl("lblRate");

        //HiddenField txtFinalRate = (HiddenField)e.Item.FindControl("txtFinalRate");

        string Key = HKey_Number.Value; //ViewState["KeyNumber"].ToString();

        if (e.CommandName == "POQty")
        {
            string url = "POStatusPopUp.aspx?KeyNumber=" + Key + "&MatId=" + hdMaterialID.Value + "&Colorid=" + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Quality=" + hdQuaityID.Value + "&Type=" + hdMType.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Process=" + hdProcess.Value + "&Import=" + Import.Value + "&Units=" + lblPURUOM2.Text + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1390,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "lblRecQty")
        {
            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + Key + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Filter=GRN&Process=" + hdProcess.Value + "&Import=" + Import.Value + "&Units=" + lblPURUOM2.Text + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "lblIssueQty")
        {
            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + Key + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Filter=Issue&Process=" + hdProcess.Value + "&Import=" + Import.Value + "&Units=" + lblPURUOM2.Text + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        if (e.CommandName == "ReqRaised")
        {
            string url = "Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key + "&MatId=" + hdMaterialID.Value + " &Colorid=" + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Type=" + hdMType.Value + "&Quality=" + hdQuaityID.Value + "&Process=" + hdProcess.Value + "&Import=" + Import.Value + "&Units=" + lblPURUOM2.Text + "&Reorder=0";
            string s = "window.open('" + url + "', 'RecievedPopup', 'width=1380,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        if (e.CommandName == "ReqRaisedReorder")
        {
            string url = "Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key + "&MatId=" + hdMaterialID.Value + " &Colorid=" + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Type=" + hdMType.Value + "&Quality=" + hdQuaityID.Value + "&Process=" + hdProcess.Value + "&Import=" + Import.Value + "&Units=" + lblPURUOM2.Text + "&Reorder=1";
            string s = "window.open('" + url + "', 'RecievedPopup', 'width=1380,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }


        if (e.CommandName == "LeftOverEntry")
        {
            //if ((lblRate.Text == "" || lblRate.Text == "0") && (txtFinalRate.Value == "" || txtFinalRate.Value == "0"))
            //{
            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", "Alert(Please Check Rate)", true);
            //}
            //else
            //{
            //    string rate = txtFinalRate.Value;
            //    if (rate == "" || rate == "0")
            //        rate = lblRate.Text;

            string url = "../ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Key_Number=" + Key + "&MatId=" + hdMaterialID.Value + " &Colorid="
                + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Type=" + hdMType.Value
                + "&Quality=" + hdQuaityID.Value + "&Process=" + hdProcess.Value + "&Import=" + Import.Value
                + "&Units=" + lblPURUOM2.Text + "&DataID=" + hdOlID.Value + "";
            string s = "window.open('" + url + "', 'LeftOverPopUp', 'width=600,height=700,left=250,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            // }
        }



    }
    protected void UpdatePanel_Unload(object sender, EventArgs e)
    {
        MethodInfo methodInfo = typeof(ScriptManager).GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(i => i.Name.Equals("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel")).First();
        methodInfo.Invoke(ScriptManager.GetCurrent(Page),
            new object[] { sender as UpdatePanel });
    }
    protected void imgbtn_Sort_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton imgbtn_Sort = (ImageButton)sender;
        if (ViewState["KeyNumber"] != null)
        {
            if (imgbtn_Sort.ImageUrl == "~/images/SortAsc.png")
                ViewState["Sort"] = "asc";
            else
            {
                ViewState["Sort"] = "desc";

            }
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        }
    }
    protected void lnkbtn_Fabric_Click(object sender, EventArgs e)
    {
        ViewState["IsFabric"] = "Yes";
        FilterLinkColor(1);
        ViewState["Type"] = "F";
        ViewState["MaterialType"] = "F";
        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        ViewState["IsFabric"] = null;
    }
    protected void lnkbtn_Accessory_Click(object sender, EventArgs e)
    {
        FilterLinkColor(2);
        ViewState["Type"] = "A";
        ViewState["MaterialType"] = "A";
        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
    }
    protected void lnkbtn_Both_Click(object sender, EventArgs e)
    {
        FilterLinkColor(3);
        ViewState["Type"] = "";
        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

    }
    public void FilterLinkColor(int index)
    {
        if (index == 1)
        {
            lnkbtn_Fabric.ForeColor = System.Drawing.Color.Red;
            lnkbtn_Accessory.ForeColor = System.Drawing.Color.Violet;
            lnkbtn_Both.ForeColor = System.Drawing.Color.Violet;
        }
        else if (index == 2)
        {
            lnkbtn_Fabric.ForeColor = System.Drawing.Color.Violet;
            lnkbtn_Accessory.ForeColor = System.Drawing.Color.Red;
            lnkbtn_Both.ForeColor = System.Drawing.Color.Violet;
        }
        else if (index == 3)
        {
            lnkbtn_Fabric.ForeColor = System.Drawing.Color.Violet;
            lnkbtn_Accessory.ForeColor = System.Drawing.Color.Violet;
            lnkbtn_Both.ForeColor = System.Drawing.Color.Red;
        }

    }
    protected void btn_ClosePopup_Click(object sender, EventArgs e)
    {
        GridDataItem gvitem = (GridDataItem)((Button)sender).Parent.Parent.Parent;

        if (((TextBox)gvitem.FindControl("txtIssueQty")).Text != "")
        {
            InsertFreshIssue(gvitem);
        }

        if ((((TextBox)gvitem.FindControl("TxtQtyWithPO")).Text != ""))
        {
            InsertTo_OtherStyleWithPO(gvitem);
        }

        if ((((TextBox)gvitem.FindControl("TxtQtyWithoutPO")).Text != ""))
        {
            InsertTo_OtherStyleWithOutPO(gvitem);
        }

        if ((((TextBox)gvitem.FindControl("TxtTrfGRN")).Text != ""))
        {
            TransferTo_Reusable(gvitem, ((TextBox)gvitem.FindControl("TxtTrfGRN")).Text);

            ReusableTransferTo_OtherStyle(gvitem);
        }

        if ((((TextBox)gvitem.FindControl("TxtTransferReusable")).Text != ""))
        {
            TransferTo_Reusable(gvitem, ((TextBox)gvitem.FindControl("TxtTransferReusable")).Text);
        }

        if ((((TextBox)gvitem.FindControl("txtDeadLock")).Text != ""))
        {
            TransferTo_DeadStock(gvitem);
        }

        SqlConnection con2 = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

        SqlCommand cmd2 = new SqlCommand("TriggerKeyNoUpdatetion", con2);
        cmd2.CommandType = CommandType.StoredProcedure;
        con2.Open();
        //cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
        cmd2.Parameters.AddWithValue("@Key_number", ViewState["KeyNumber"]);
        cmd2.ExecuteNonQuery();
        con2.Close();
    }
    #region Get Datatable of Key_Number and style
    // public DataTable BindStyle(string Buyerid, string styleno, string Fab, string Prnt, string color, string Qlty, int BindBuyer, int BindStyle, int BindKey)
    public DataTable BindStyle(string Buyerid, string styleno, int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType, int BindBuyer, int BindStyle, int BindKey)
    {
        DataTable dtStyle = new DataTable();
        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("SP_OLBindBuyerStyleKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            //cmd.Parameters.AddWithValue("@Fabric", Fab);
            //cmd.Parameters.AddWithValue("@Print", Prnt);
            //cmd.Parameters.AddWithValue("@Colour", color);
            //cmd.Parameters.AddWithValue("@Quality", Qlty);
            //cmd.Parameters.AddWithValue("@Buyer", Buyerid);
            //cmd.Parameters.AddWithValue("@Style", styleno);
            //cmd.Parameters.AddWithValue("@BindBuyer", BindBuyer);
            //cmd.Parameters.AddWithValue("@BindStyle", BindStyle);
            //cmd.Parameters.AddWithValue("@BindKey_Number", BindKey);

            cmd.Parameters.AddWithValue("@FabAcc", FabACC);
            cmd.Parameters.AddWithValue("@Print", Prnt);
            cmd.Parameters.AddWithValue("@Colour", color);
            cmd.Parameters.AddWithValue("@Quality", Qlty);
            cmd.Parameters.AddWithValue("@UOM", Unit);
            cmd.Parameters.AddWithValue("@Import", Import);
            cmd.Parameters.AddWithValue("@Type", Type);
            cmd.Parameters.AddWithValue("@Size", Size);
            cmd.Parameters.AddWithValue("@process", Process);
            cmd.Parameters.AddWithValue("@MatType", MatType);
            cmd.Parameters.AddWithValue("@BindBuyer", BindBuyer);
            cmd.Parameters.AddWithValue("@BindStyle", BindStyle);
            cmd.Parameters.AddWithValue("@BindKey_Number", BindKey);
            cmd.Parameters.AddWithValue("@BuyerID", Buyerid);
            cmd.Parameters.AddWithValue("@StyleID", styleno);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtStyle);
            con.Close();
            return dtStyle;
        }
        catch
        {
            return dtStyle;
        }
    }
    #endregion
    #region Bind RequireRargetGrid
    public DataTable BindReQTargetGrid(int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType)
    {
        DataTable dt = new DataTable();
        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("OL_SPBindLeftoverGrid", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            cmd.Parameters.AddWithValue("@FabAcc", FabACC);
            cmd.Parameters.AddWithValue("@Print", Prnt);
            cmd.Parameters.AddWithValue("@Colour", color);
            cmd.Parameters.AddWithValue("@Quality", Qlty);
            cmd.Parameters.AddWithValue("@UOM", Unit);
            cmd.Parameters.AddWithValue("@Import", Import);
            cmd.Parameters.AddWithValue("@Type", Type);
            cmd.Parameters.AddWithValue("@Size", Size);
            cmd.Parameters.AddWithValue("@process", Process);
            cmd.Parameters.AddWithValue("@MatType", MatType);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            return dt;

        }
        catch
        {
            return dt;
        }
    }
    #endregion
    #region All Buyers And Styles Selection Index Change
    protected void ddBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownList ddBuyer = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)ddBuyer.NamingContainer;

        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        DropDownList ddStyle = (DropDownList)gvItem.FindControl("ddStyle");
        HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
        HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

        DataTable dtt = BindStyle(ddBuyer.SelectedValue, "", int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 1, 0);
        //  DataTable dtt = BindStyle(ddBuyer.SelectedValue, "", hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 1, 0);

        ddStyle.DataSource = dtt;
        ddStyle.DataTextField = "STYLENO";
        ddStyle.DataValueField = "Id";
        ddStyle.DataBind();
        ddStyle.Items.Insert(0, "-Select-");



    }
    protected void DDlBuyerWithoutPo_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList DDlBuyerWithoutPo = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)DDlBuyerWithoutPo.NamingContainer;
        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
        HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

        DropDownList DDlStyleWithoutPo = (DropDownList)gvItem.FindControl("DDlStyleWithoutPo");

        //DataTable dtt = BindStyle(DDlBuyerWithoutPo.SelectedValue, "", hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 1, 0);
        DataTable dtt = BindStyle(DDlBuyerWithoutPo.SelectedValue, "", int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 1, 0);

        DDlStyleWithoutPo.DataSource = dtt;
        DDlStyleWithoutPo.DataTextField = "STYLENO";
        DDlStyleWithoutPo.DataValueField = "Id";
        DDlStyleWithoutPo.DataBind();
        DDlStyleWithoutPo.Items.Insert(0, "-Select-");
    }
    protected void DropTrsfBuyer_SelectedIndexChanged1(object sender, EventArgs e)
    {
        DropDownList DropTrsfBuyer = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)DropTrsfBuyer.NamingContainer;
        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        DropDownList DropTrsfStyle = (DropDownList)gvItem.FindControl("DropTrsfStyle");
        HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
        HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

        //DataTable dtt = BindStyle(DropTrsfBuyer.SelectedValue, "", hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 1, 0);
        DataTable dtt = BindStyle(DropTrsfBuyer.SelectedValue, "", int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 1, 0);
        DropTrsfStyle.DataSource = dtt;
        DropTrsfStyle.DataTextField = "STYLENO";
        DropTrsfStyle.DataValueField = "Id";
        DropTrsfStyle.DataBind();
        DropTrsfStyle.Items.Insert(0, "-Select-");
    }
    protected void ddStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddStyle = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)ddStyle.NamingContainer;
        DropDownList ddKeyNumber = ((DropDownList)gvItem.FindControl("ddKeyNumber"));

        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
        HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

        // DataTable dtt = BindStyle("", ddStyle.SelectedValue, hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 0, 1);

        DataTable dtt = BindStyle("", ddStyle.SelectedValue, int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 0, 1);
        ddKeyNumber.DataSource = dtt;
        ddKeyNumber.DataTextField = "Key_Number";
        ddKeyNumber.DataValueField = "Key_Number";
        ddKeyNumber.DataBind();

    }
    protected void DDlStyleWithoutPo_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList DDlStyleWithoutPo = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)DDlStyleWithoutPo.NamingContainer;
        DropDownList DDlKeyNumberWithoutPo = ((DropDownList)gvItem.FindControl("DDlKeyNumberWithoutPo"));
        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
        HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");

        //DataTable dtt = BindStyle("", DDlStyleWithoutPo.SelectedValue, hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 0, 1);

        DataTable dtt = BindStyle("", DDlStyleWithoutPo.SelectedValue, int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 0, 1);

        DDlKeyNumberWithoutPo.DataSource = dtt;
        DDlKeyNumberWithoutPo.DataTextField = "Key_Number";
        DDlKeyNumberWithoutPo.DataValueField = "Key_Number";
        DDlKeyNumberWithoutPo.DataBind();
    }
    protected void DropTrsfStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList DropTrsfStyle = (DropDownList)sender;
            GridDataItem gvItem = (GridDataItem)DropTrsfStyle.NamingContainer;
            HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
            DropDownList DropTrsfKeyNo = ((DropDownList)gvItem.FindControl("DropTrsfKeyNo"));
            HiddenField hdMType = (HiddenField)gvItem.FindControl("hdMType");
            HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
            Label lblPURUOM2 = (Label)gvItem.FindControl("lblPURUOM2");
            HiddenField hdImport = (HiddenField)gvItem.FindControl("hdImport");


            //  DataTable dtt = BindStyle("", DropTrsfStyle.SelectedValue, hdMaterialID.Value, hdPrintID.Value, hdColorID.Value, hdQuaityID.Value, 0, 0, 1);
            DataTable dtt = BindStyle("", DropTrsfStyle.SelectedValue, int.Parse(hdMaterialID.Value), int.Parse(hdPrintID.Value), int.Parse(hdColorID.Value), int.Parse(hdQuaityID.Value), lblPURUOM2.Text, int.Parse(hdImport.Value), 0, 0, hdProcess.Value, hdMType.Value, 0, 0, 1);

            DropTrsfKeyNo.DataSource = dtt;
            DropTrsfKeyNo.DataTextField = "Key_Number";
            DropTrsfKeyNo.DataValueField = "Key_Number";
            DropTrsfKeyNo.DataBind();
        }
        catch { }



    }
    #endregion
    protected void GVReuTransferOther_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem GridItems = (GridDataItem)e.Item.Parent.Parent.Parent.Parent.Parent.Parent.Parent;

            var r = sender as RadGrid;

            TextBox TxtReusableQty = (TextBox)e.Item.FindControl("TxtReusableQty");
            TxtReusableQty.Attributes.Add("onchange", "TotalReusableTransfer('" + GridItems.ItemIndex + "',r)");
        }
    }
    public string GetPONo(string Import, string compcode, string MatType)
    {
        string str = string.Empty;
        string NewPONumber = string.Empty;
        try
        {

            str = "Select dbo.ol_GenratePoNo(" + Import + ",'" + compcode + "','" + MatType + "')";
            NewPONumber = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            return NewPONumber;
        }
        catch
        {
            return NewPONumber;
        }
    }
    public static void CommonMethodFab(string Key_Number, string Stage, string MatType, string MatId, string colorid, string PrintID)
    {
        // User_DetailedSummary1.BindGrid(Key_Number, Stage, MatType, MatId, colorid, PrintID);
    }
    protected void ImgConfirm_Click(object sender, ImageClickEventArgs e)
    {
        ImgConfirm.ImageUrl = "../images/Active.png";
        ImgConfirm.Enabled = false;
        string str_CompCode = string.Empty;

        if (ViewState["Type"].ToString() == "F")
        {
            str_CompCode = "Update Export_Order Set OCR_Fab = 'Y',OCR_Fab_Date=getdate(),OCR_FAB_USER='" + Session["LoginName"] + "'   where Key_Number ='" + ViewState["KeyNumber"] + "'";
        }
        else
        {
            str_CompCode = "Update Export_Order Set OCR_acc = 'Y',OCR_acc_Date=getdate(),OCR_ACC_USER='" + Session["LoginName"] + "'  where Key_Number ='" + ViewState["KeyNumber"] + "'";
        }

        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode);

        str_CompCode = "Update export_order Set OCR_Mail_Flag='Y', OCR_Mail_Flag_Date = Getdate() Where Isnull(OCR_Mail_Flag,'') <> 'Y' And OCR_Fab = 'Y' And OCR_Acc = 'Y' And OCR_IE = 'Y' And OCR_Prod = 'Y' And Key_number ='" + ViewState["KeyNumber"] + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode);

        string url = "";
        if (Session["UID"].ToString() == "1019" || Session["UID"].ToString() == "1025")
        {
            url = "../ExportOrder/UpDation/ShippedRemarksUpdation/Default.aspx?KeyNo=" + ViewState["KeyNumber"] + "";
        }
        else
        {
            url = "../ExportOrder/UpDation/ShippedRemarksUpdation/UserRemarks.aspx?KeyNo=" + ViewState["KeyNumber"] + "";
        }
        string s = "window.open('" + url + "', 'FinalFabric', 'width=1100,height=600,left=250,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }
    protected void ImgRefresh_Click(object sender, ImageClickEventArgs e)
    {
        ViewState["IsFabric"] = "Yes";
        FilterLinkColor(1);
        // ViewState["Type"] = "F";
        //  ViewState["MaterialType"] = "F";
        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        ViewState["IsFabric"] = null;

        string str_CompCode = string.Empty;

        str_CompCode = "TriggerKeyNoUpDatetion '" + ViewState["KeyNumber"] + "'";

        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode);

    }

    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LinkButton LnkKey_Number = (LinkButton)e.Item.FindControl("LnkKey_Number");

                if (e.CommandName == "Item")
                {
                    BindGrid(LnkKey_Number.Text, "6", "", "", "", "");
                }
            }
        }
        catch { }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {

        ExportToExcel(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
    }

    protected void btn_All_Click(object sender, EventArgs e)
    {
        BindGrid(Request.QueryString["KeyNumber"].ToString(), "3", "A", "", "", "");
        BindGrid(Request.QueryString["KeyNumber"].ToString(), "3", "A", "", "", "");
    }

    public void ExportToExcel(string KeyNumber, string Type, string MaterialType, string MatID, string ColorId, string PrintID)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

            SqlCommand cmd = new SqlCommand("Sp_SelectFabAccPoDetailExcel", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            if (MaterialType == "F")
                cmd.Parameters.AddWithValue("@Stage", 7);
            else
                cmd.Parameters.AddWithValue("@Stage", 7);
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            cmd.Parameters.AddWithValue("@MaterialType", MaterialType);
            if (MatID == "0")
                cmd.Parameters.AddWithValue("@MaterialID", "");
            else
                cmd.Parameters.AddWithValue("@MaterialID", MatID);
            if (ColorId == "0")
                cmd.Parameters.AddWithValue("@ColorID", "");
            else
                cmd.Parameters.AddWithValue("@ColorID", ColorId);
            if (PrintID == "0")
                cmd.Parameters.AddWithValue("@PrintID", "");
            else
                cmd.Parameters.AddWithValue("@PrintID", PrintID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            if (MaterialType == "")
                GridView1.DataSource = dt.Select("InStockQty>0");
            else
                GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=FabricDetail(Key_Number=" + KeyNumber + ").xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");

            GridView1.RenderControl(hw);
            string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch
        {

        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        foreach (GridDataItem cmdItem in gvStyleFabric_Acc.MasterTableView.Items)
        {
            HiddenField hdMaterialID = (HiddenField)cmdItem.FindControl("hdMaterialID");
            HiddenField hdColorID = (HiddenField)cmdItem.FindControl("hdColorID");
            HiddenField hdPrintID = (HiddenField)cmdItem.FindControl("hdPrintID");
            HiddenField hdQuaityID = (HiddenField)cmdItem.FindControl("hdQuaityID");
            TextBox txtFinalRate = (TextBox)cmdItem.FindControl("txtFinalRate");
            HiddenField hdProcess = (HiddenField)cmdItem.FindControl("hdProcess");
            string str = " ";

            if (txtFinalRate.Text != "" && txtFinalRate.Text != "0")
            {
                str = " update Grn_Fab set FinalRate = '" + txtFinalRate.Text + "' where Key_NUmber = '" + lblKeyNum.Text + "' and Fabric = " + hdMaterialID.Value + " ";
                str += " and [Print] = " + hdPrintID.Value + " and [Colour] = " + hdColorID.Value + " and [Quality] = " + hdQuaityID.Value + "  ";
                str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + hdProcess.Value + "'";
            }
            else
            {
                str = " update Grn_Fab set FinalRate =null where Key_NUmber = '" + lblKeyNum.Text + "' and Fabric = " + hdMaterialID.Value + " ";
                str += " and [Print] = " + hdPrintID.Value + " and [Colour] = " + hdColorID.Value + " and [Quality] = " + hdQuaityID.Value + "  ";
                str += " and case when isnull(ProcessWF,'') = '' then Process else ProcessWF end = '" + hdProcess.Value + "'";
            }
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Rate Updated Successfully....');", true);
    }

    protected void btn_upload_FILE_Click(object sender, EventArgs e)
    {
    }

    protected void UploadFile_Click(object sender, EventArgs e)
    {
    }
    protected void BtnSaveImage_Click(object sender, EventArgs e)
    {

        string NewFileName = string.Empty;

        string virtualFolder = "~//Attachment//";
        string physicalFolder = Server.MapPath(virtualFolder);


        GridDataItem gvitem = (GridDataItem)((Button)sender).Parent.Parent;

        HiddenField hdMaterialID = (HiddenField)gvitem.FindControl("hdMaterialID");
        HiddenField hdMType = (HiddenField)gvitem.FindControl("hdMType");
        HiddenField hdPrintID = (HiddenField)gvitem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvitem.FindControl("hdColorID");
        HiddenField hdAccType = (HiddenField)gvitem.FindControl("hdAccType");
        HiddenField hdSize = (HiddenField)gvitem.FindControl("hdSize");
        HiddenField HUnitID = (HiddenField)gvitem.FindControl("HUnitID");
        Label lblPURUOM2 = (Label)gvitem.FindControl("lblPURUOM2");
        HiddenField hdProcess = (HiddenField)gvitem.FindControl("hdProcess");
        HiddenField HImgID = (HiddenField)gvitem.FindControl("HImgID");
        HiddenField hdImport = (HiddenField)gvitem.FindControl("hdImport");

        HiddenField hdQuaityID = (HiddenField)gvitem.FindControl("hdQuaityID");

        FileUpload FileUpload1 = (FileUpload)gvitem.FindControl("FileUpload1");
        int length = 0;
        string extension = System.IO.Path.GetExtension(FileUpload1.FileName);
        // || extension.Trim() != ".bmp"
        if (extension.Trim().ToUpper() != ".JPG" && extension.Trim().ToUpper() != ".PNG" && extension.Trim().ToUpper() != ".BMP")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Only JPG & PNG & BMP')", true);

        }
        else
        {
            if (FileUpload1.HasFile)
            {
                //getting length of uploaded file
                length = FileUpload1.PostedFile.ContentLength;
            }
            byte[] imgbyte = new byte[length];
            //store the currently selected file in memeory
            HttpPostedFile img = FileUpload1.PostedFile;
            //set the binary data
            img.InputStream.Read(imgbyte, 0, length);


            System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
            System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
            System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
            System.IO.MemoryStream myResult = new System.IO.MemoryStream();
            newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
            imgbyte = myResult.ToArray();

            var KeyNumber = ViewState["KeyNumber"].ToString();
            string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            SqlConnection connection = new SqlConnection(strcon);
            connection.Open();
            SqlCommand cmd = new SqlCommand("SP_ol_StyleMaterialImage", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Key_Number", KeyNumber);
            cmd.Parameters.AddWithValue("@hdMType", hdMType.Value);
            cmd.Parameters.AddWithValue("@hdMaterialID", hdMaterialID.Value);
            cmd.Parameters.AddWithValue("@hdPrintID", hdPrintID.Value);
            cmd.Parameters.AddWithValue("@hdColorID", hdColorID.Value);
            cmd.Parameters.AddWithValue("@hdAccType", (hdAccType.Value == "" ? "0" : hdAccType.Value));
            cmd.Parameters.AddWithValue("@hdSize", (hdSize.Value == "" ? "0" : hdSize.Value));
            cmd.Parameters.AddWithValue("@lblPURUOM2", HUnitID.Value);
            cmd.Parameters.AddWithValue("@hdProcess", hdProcess.Value);
            cmd.Parameters.AddWithValue("@LoginName", LoginName);
            cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("dd-MMM-yyyy"));
            cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
            cmd.Parameters.AddWithValue("@QuaityID", (hdQuaityID.Value == "" ? "0" : hdQuaityID.Value));
            cmd.Parameters.AddWithValue("@ID", (HImgID.Value == "" ? "0" : HImgID.Value));
            cmd.Parameters.AddWithValue("@Import", hdImport.Value);

            int count = cmd.ExecuteNonQuery();
            connection.Close();
            if (count == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Upload Successfully')", true);
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Try Again')", true);
            }
        }
    }
    protected void Lnbtn_Click1(object sender, EventArgs e)
    {
        GridDataItem gvitem = (GridDataItem)((LinkButton)sender).Parent.Parent;
        HiddenField HImgID = (HiddenField)gvitem.FindControl("HImgID");
        string url = "MaterialImage.aspx?ImgID=" + HImgID.Value + "";
        string s = "window.open('" + url + "', 'LeftOverPopUp', 'width=400,height=400,left=250,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }
    protected void DDLItemType_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
    }
}
