using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Net;

public partial class ExportOrder_Controls_Budgeting_Insert_UC : System.Web.UI.UserControl
{
   // string IP;
    int ShippedStatus = 1;
    BuyerOrder buyer_Order = new BuyerOrder();
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
              //  LnkBtnAccessory.Attributes.Add("Class", "ActiveMenu");
                if (Session.Count == 0)
                {
                    ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                    return;
                }

                if (Request.QueryString["KeyNo"] != null)
                {
                    ViewState["keynumber"] = Request.QueryString["KeyNo"].ToString();
                    BindGrid(ViewState["keynumber"].ToString());
                    BuyerOrder_Header.BindHeader(ViewState["keynumber"].ToString());
                }
                SetVisiblityOfRecord("A");
                if (Request.QueryString["Type"] != null && Request.QueryString["Type"].ToString() == "A")
                {
                    SetVisiblityOfRecord("A");
                }
                else if (Request.QueryString["Type"] != null && Request.QueryString["Type"].ToString() == "F")
                {
                    SetVisiblityOfRecord("F");
                }
                else if (Request.QueryString["Type"] != null && Request.QueryString["Type"].ToString() == "O")
                {
                    SetVisiblityOfRecord("O");
                }
                else if (Request.QueryString["Type"] != null && Request.QueryString["Type"].ToString() == "P")
                {
                    SetVisiblityOfRecord("P");
                }
            
             
                if (buyer_Order.KeyNoStatus(ViewState["keynumber"].ToString(), "") == false)
                {
                    btnadd.Visible = true;
                    btnDelete.Visible = true;
                    BtnMulUpdate.Visible = true;
                    btnFinalSave.Visible = true;
                    btnrefresh.Visible = true;

                }
                else
                {
                    btnadd.Visible = false;
                    btnDelete.Visible = false;
                    BtnMulUpdate.Visible = false;
                    btnFinalSave.Visible = false;
                    btnrefresh.Visible = false;
                }

                BOMPremisescheck();
            }
        }
        catch
        {

        }

    }
    #endregion
    #region BindGrid
    public void BindGrid(string Key_Number)
    {

        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[1];
            paramsToStore[0] = new SqlParameter("@keyNumber", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = Key_Number;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_sp_export_Bom_FabricView", paramsToStore).Tables[0];
            DropDownBind();
            dt.Columns.Add(new DataColumn("Status", typeof(int)));


            DataView view = new DataView(dt);
            view.RowFilter = "MatType  = '" + LnkBtnAccessory.Text + "'";

            LnkBtnAccessory.Attributes.Add("Class", "tabrowActive");
            LnkBtnOther.Attributes.Add("Class", "");
            LnkBtnProd.Attributes.Add("Class", "");
            LnkBtnFabric.Attributes.Add("Class", "");

            ViewState["Maindt"] = dt;
            BindGridWithViewState(view.ToTable());

        }
        catch
        {
        }
    }
    #endregion
    #region GridEvents
    protected void Grd_Budgeting_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            pnlDetails.CssClass = "Pnl_Show";
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            if (((Label)e.Item.FindControl("lbltype")).Text == "ACCESSORY")
                rdtype.SelectedValue = "2";
            if (((Label)e.Item.FindControl("lbltype")).Text == "FABRIC")
                rdtype.SelectedValue = "1";
            if (((Label)e.Item.FindControl("lbltype")).Text == "PRODUCTION")
                rdtype.SelectedValue = "3";
            if (((Label)e.Item.FindControl("lbltype")).Text == "OTHER")
                rdtype.SelectedValue = "4";
            BindItem("Search");
            int index = 0;
            index = e.Item.ItemIndex;
            ViewState["curindex"] = index;
            try
            {
                txtBudgeted_Qty_Per_Garment.Text = ((Label)e.Item.FindControl("lbl_Bud_Qty_PGarment")).Text;
                rdUOM.SelectedValue = ((HiddenField)e.Item.FindControl("HUOMID")).Value;
                rdFreeOfCost.SelectedValue = ((Label)e.Item.FindControl("lblFreeOfCost")).Text;
                txtRate.Text = ((Label)e.Item.FindControl("lblRate")).Text;
                txtBudgeted_rate_Allowed_Per_unit.Text = ((Label)e.Item.FindControl("lbl_Bd_Allowed_PGmt")).Text;
                txtCost.Text = ((Label)e.Item.FindControl("lblcost")).Text;
                txtLeadTime.Text = ((Label)e.Item.FindControl("lbl_LeadTime")).Text;
                txtpcdDate.Text = ((Label)e.Item.FindControl("lbl_PCD")).Text;
                txtRIH_Days.Text = ((Label)e.Item.FindControl("lbl_Rih_Days")).Text;
                txtRequired_In_house_Date.Text = ((Label)e.Item.FindControl("lbl_Required_HDate")).Text;
                txtMustOrderDate.Text = ((Label)e.Item.FindControl("lbl_mustOrderDate")).Text;
                rdRIH_Days_Type.Items.Clear();
                rdRIH_Days_Type.Items.Add(new ListItem("BEFORE", "1"));
                rdRIH_Days_Type.Items.Add(new ListItem("AFTER", "2"));
                if (((Label)e.Item.FindControl("lbl_RihD_Type")).Text.ToUpper() == "BEFORE")
                    rdRIH_Days_Type.SelectedValue = "1";
                else
                    rdRIH_Days_Type.SelectedValue = "2";
                rdItem.SelectedValue = ((HiddenField)e.Item.FindControl("hiddenItemId")).Value;
                ViewState["itemname"] = ((HiddenField)e.Item.FindControl("hiddenItemId")).Value;
                rdTBC.SelectedItem.Text = ((((Label)e.Item.FindControl("lblTBC")).Text == "") ? "- Select -" : ((Label)e.Item.FindControl("lblTBC")).Text);
                if (rdTBC.SelectedItem.Text == "TBC")
                {
                    rdTBC.Items.Clear();
                    rdTBC.Items.Add(new ListItem("- Select -", "0"));
                    rdTBC.Items.Add(new ListItem("TBC", "1"));
                    rdTBC.SelectedValue = "1";

                }
                else
                {
                    rdTBC.Items.Clear();
                    rdTBC.Items.Add(new ListItem("- Select -", "0"));
                    rdTBC.Items.Add(new ListItem("TBC", "1"));
                    rdTBC.SelectedValue = "0";
                }
                rdpurchasetype.SelectedValue = ((HiddenField)e.Item.FindControl("HimportID")).Value;
                rdAuthorizedPerson.SelectedValue = ((HiddenField)e.Item.FindControl("HAuthorised_By")).Value;
                HFabric.Value = ((HiddenField)e.Item.FindControl("HFabricAccID")).Value;
                HImport.Value = ((HiddenField)e.Item.FindControl("HimportID")).Value;
                HUOM.Value = ((HiddenField)e.Item.FindControl("HUOMID")).Value;
                HAuthID.Value = ((HiddenField)e.Item.FindControl("HAuthorised_By")).Value;
                HRate.Value = ((HiddenField)e.Item.FindControl("Hrate")).Value;
                hmainId.Value = ((HiddenField)e.Item.FindControl("hidden_id")).Value;
                if (txtRate.Text != "" && txtRate.Text != "0")
                {
                    rdFreeOfCost.SelectedValue = "0";
                    txtRate.Enabled = true;
                }
                else
                {
                    rdFreeOfCost.SelectedValue = "1";
                    txtRate.Enabled = false;
                }
                HiddenField HShippedStatus = (HiddenField)e.Item.FindControl("HShippedStatus");
                ShippedStatus = Convert.ToInt16(HShippedStatus.Value);
                if (buyer_Order.KeyNoStatus(ViewState["keynumber"].ToString(), "") == false)
                {

                    btnDelete.Visible = true;
                    BtnMulUpdate.Visible = true;
                    btnFinalSave.Visible = true;
                    btnrefresh.Visible = true;
                    pnlDetails.Visible = true;
                }
                else
                {
                    btnadd.Visible = false;
                    btnDelete.Visible = false;
                    BtnMulUpdate.Visible = false;
                    btnFinalSave.Visible = false;
                    btnrefresh.Visible = false;
                    pnlDetails.Visible = true;
                    SetAttribute(1);
                    return;
                }
                if (ShippedStatus == 0)
                {
                    SetAttribute(0);
                    BtnMulUpdate.Visible = true;
                    pnlDetails.Visible = true;
                    btnadd.Visible = false;
                    btnDelete.Visible = true;
                }
                else
                {
                    SetAttribute(1);
                    rdAuthorizedPerson.Enabled = false;
                    txtRate.Enabled = false;
                    pnlDetails.Visible = true;
                    btnadd.Visible = false;
                }

                BOMPremisescheck();

            }
            catch { }
        }
    }
    #endregion
    #region DropDownBind
    void DropDownBind()
    {
        rdRIH_Days_Type.Items.Clear();
        rdRIH_Days_Type.Items.Add(new ListItem("BEFORE", "1"));
        rdRIH_Days_Type.Items.Add(new ListItem("AFTER", "2"));
        rdTBC.SelectedValue = "0";
        string strpurchasetype = string.Empty;
        strpurchasetype = "select * from(Select '0' as id,'- Select -' as purchase_type union select id,Purchase_type from purchase_Type )p order by Purchase_type asc";
        fillDropDown(rdpurchasetype, strpurchasetype, "purchase_type", "id", "purchase_type");
        //fill Authorized Person
        rdAuthorizedPerson.Items.Clear();
        string strAuthorizedPerson = string.Empty;
        strAuthorizedPerson = "Select * from (Select '0' as id,'- Select -' as LOGIN Union Select id,LOGIN from User_right) p order by LOGIN asc";
        fillDropDown(rdAuthorizedPerson, strAuthorizedPerson, "LOGIN", "id", "LOGIN");
        //fill UOM
        string strUOM = string.Empty;
        strUOM = "select * from (Select distinct '0' as id,'- Select -' as   Units union select  Unit.ID,Units from Fabric inner Join Unit on Unit.Units = Fabric.UOM)p order by Units asc  ";
        fillDropDown(rdUOM, strUOM, "UNITS", "id", "iUnit");

    }
    void fillDropDown(DropDownList ddl, string str, string DisplayMember, string ValueMember, string DataField)
    {

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];
        ddl.DataSource = dt;
        ddl.DataTextField = DisplayMember;
        if (ValueMember == "")
            ddl.DataValueField = DisplayMember;
        else
            ddl.DataValueField = ValueMember;
        ddl.DataBind();
        // ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("- Select -"));
    }
    void BindItem(string condition)
    {

        if (rdtype.SelectedValue == "0")
        {
            rdItem.Items.Clear();

            txtBudgeted_Qty_Per_Garment.Text = "";
            txtRate.Text = "";
            txtBudgeted_rate_Allowed_Per_unit.Text = "";
            txtCost.Text = "";
            txtLeadTime.Text = "";
            txtRIH_Days.Text = "";
            txtMustOrderDate.Text = "";
            txtRequired_In_house_Date.Text = "";
            DropDownBind();
        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "1")
        {
            string strvalt = string.Empty;
            strvalt = " select * from(select '0' as id,'- Select -' as fabric  union select id,fabric from fabric)p order by fabric asc ";
            fillDropDown(rdItem, strvalt, "fabric", "ID", "fabric");
            BindCost();
            BindExportOrderItem("FABRIC");
        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "2")
        {
            string strvalt = string.Empty;
            strvalt = "select * from(select '0' as id,'- Select -' as ACCESSORY  union select id,ACCESSORY from ACCESSORY where BudGroup='A')p order by ACCESSORY asc ";
            fillDropDown(rdItem, strvalt, "ACCESSORY", "ID", "ACCESSORY");
            BindCost();
            BindExportOrderItem("ACCESSORY");

        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "3" && condition == "Search")
        {
            string strvalt = string.Empty;
            strvalt = "select * from(select '0' as id,'- Select -' as ACCESSORY  union select id,ACCESSORY from ACCESSORY where BudGroup='G' and BudGroup_Prod='p')p order by ACCESSORY asc ";
            fillDropDown(rdItem, strvalt, "Accessory", "ID", "Accessory");
            BindExportOrderItem("PRODUCTION");
        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "4" && condition == "Search")
        {
            string strvalt = string.Empty;
            strvalt = "select * from(select '0' as id,'- Select -' as ACCESSORY  union select id,ACCESSORY from ACCESSORY where BudGroup='G' and BudGroup_Prod='o')p order by ACCESSORY asc ";
            fillDropDown(rdItem, strvalt, "Accessory", "ID", "Accessory");
            BindExportOrderItem("OTHER");
        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "3" && condition == "New")
        {
            string strvalt = string.Empty;
            strvalt = "select * from(select '0' as id,'- Select -' as ACCESSORY  union select id,ACCESSORY from ACCESSORY where BudGroup='G' and BudGroup_Prod='p')p order by ACCESSORY asc ";
            fillDropDown(rdItem, strvalt, "Accessory", "ID", "Accessory");
            rdUOM.SelectedValue = rdUOM.Items.FindByText("PCS").Value;
            txtCost.Text = "0";
            txtRate.Text = "0";
            rdRIH_Days_Type.SelectedValue = "1";
            txtRIH_Days.Text = "0";
            txtLeadTime.Text = "0";
            rdpurchasetype.SelectedValue = "2";
            BindCost();
            BindExportOrderItem("PRODUCTION");

        }
        else if (rdtype.SelectedValue != "0" && rdtype.SelectedValue == "4" && condition == "New")
        {
            string strvalt = string.Empty;
            strvalt = "select * from(select '0' as id,'- Select -' as ACCESSORY  union select id,ACCESSORY from ACCESSORY where BudGroup='G' and BudGroup_Prod='o')p order by ACCESSORY asc ";
            fillDropDown(rdItem, strvalt, "Accessory", "ID", "Accessory");
            rdUOM.SelectedValue = rdUOM.Items.FindByText("PCS").Value;
            txtCost.Text = "0";
            txtRate.Text = "0";
            rdRIH_Days_Type.SelectedValue = "1";
            txtRIH_Days.Text = "0";
            rdpurchasetype.SelectedValue = "2";
            txtLeadTime.Text = "0";
            BindExportOrderItem("OTHER");
        }

    }


    #endregion
    #region AddRecord
    protected void btnadd_Click(object sender, EventArgs e)
    {
        try
        {
            InsertRecord();
        }
        catch { }

    }
    private void InsertRecord()
    {
        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }

        DataTable dt = (DataTable)ViewState["dtfinal"];
        if (rdFreeOfCost.SelectedValue == "1")
        {
            txtRate.Text = "0";
        }

        if (rdTBC.SelectedItem.Text.Trim().ToUpper() != "TBC")
        {
            rdAuthorizedPerson.Enabled = false;
            rdAuthorizedPerson.SelectedItem.Text = ((rdAuthorizedPerson.SelectedItem.Text == "- Select -") ? "" : rdAuthorizedPerson.SelectedItem.Text);
            rdTBC.SelectedItem.Text = ((rdTBC.SelectedItem.Text == "- Select -") ? "" : rdTBC.SelectedItem.Text);

        }

        if (checkTotalCost() == true)
        {

            if (checkItem() == true)
            {

            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Already Saved Selected Item.Please Choose Another One.');</script>", false);
                return;
            }
            rdUOM.SelectedItem.Text = ((rdUOM.SelectedItem.Text == "- Select -") ? "" : rdUOM.SelectedItem.Text);
            dt.Rows.Add(txtpcdDate.Text, rdtype.SelectedItem.Text.ToUpper(), "0", rdItem.SelectedItem.Text, rdItem.SelectedValue, rdpurchasetype.SelectedItem.Text, rdAuthorizedPerson.SelectedItem.Text, txtBudgeted_Qty_Per_Garment.Text, rdUOM.SelectedItem.Text, txtRate.Text, txtBudgeted_rate_Allowed_Per_unit.Text, rdFreeOfCost.SelectedValue, txtCost.Text, txtLeadTime.Text, txtpcdDate.Text, rdRIH_Days_Type.SelectedItem.Text, txtRIH_Days.Text, txtRequired_In_house_Date.Text, txtMustOrderDate.Text, "0", rdpurchasetype.SelectedValue, rdUOM.SelectedValue, rdAuthorizedPerson.SelectedValue, "0", rdTBC.SelectedItem.Text, "3");
            dt.AcceptChanges();
            BindGridWithViewState(dt);
            foreach (TextBox tb in pnlDetails.Controls.OfType<TextBox>())
            {
                tb.Enabled = true;
                tb.Text = String.Empty;
            }
            if (rdFreeOfCost.SelectedValue == "0")
            {
                txtRate.Enabled = true;
            }
            else
            {
                txtRate.Enabled = false;
            }
            txtMustOrderDate.Enabled = false;
            txtpcdDate.Enabled = false;
            txtRequired_In_house_Date.Enabled = false;
            LoadPcdValue();
            txtCost.Enabled = true;
            foreach (DropDownList rb in pnlDetails.Controls.OfType<DropDownList>())
            {
                rb.Enabled = true;
            }
            rdtype.SelectedValue = "0";
            rdItem.Items.Clear();
            rdTBC.Items.Clear();
            rdTBC.Items.Add(new ListItem("- Select -", "0"));
            rdTBC.Items.Add(new ListItem("TBC", "1"));
            rdTBC.SelectedValue = "0";
            DropDownBind();
            rdRIH_Days_Type.Items.Clear();
            rdRIH_Days_Type.Items.Add(new ListItem("BEFORE", "1"));
            rdRIH_Days_Type.Items.Add(new ListItem("AFTER", "2"));
            rdRIH_Days_Type.SelectedValue = "1";
            // GridDataItem grItem = (GridDataItem)((Label)Grd_Budgeting.Items[dt.Rows.Count - 1].FindControl("lbltype")).NamingContainer;
            // grItem.ForeColor = System.Drawing.Color.Blue;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('TOTAL  OF  " + rdtype.SelectedItem.Text + " COST CAN NOT BE MORE THAN " + lblcost.Text + "%" + ".');</script>", false);
            return;
        }

    }
    #endregion
    #region UpdateRecord
    protected void BtnMulUpdate_Click(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        UpdateRecord();

    }
    protected void UpdateRecord()
    {
        try
        {

            if (checkTotalCost() == true)
            {
                if (checkItemUpdate() == true)
                {

                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Already Saved Selected Item.Please Choose Another One.');</script>", false);
                    return;
                }
                int index = int.Parse(ViewState["curindex"].ToString());
                DataTable dt = (DataTable)ViewState["dtfinal"];
                dt.Rows[index]["MatType"] = rdtype.SelectedItem.Text.ToUpper();
                dt.Rows[index]["FABRIC"] = rdItem.SelectedItem.Text;
                dt.Rows[index]["itemid"] = rdItem.SelectedValue;
                dt.Rows[index]["Import"] = rdpurchasetype.SelectedItem.Text;
                dt.Rows[index]["importid"] = rdpurchasetype.SelectedValue;
                dt.Rows[index]["Authorised_By"] = ((rdAuthorizedPerson.SelectedItem.Text == "- Select -") ? "" : rdAuthorizedPerson.SelectedItem.Text);
                if (rdAuthorizedPerson.SelectedValue != "0")
                {
                    dt.Rows[index]["AuthId"] = rdAuthorizedPerson.SelectedValue;
                }
                else
                {
                    dt.Rows[index]["AuthId"] = "0";
                }

                dt.Rows[index]["Consumption"] = Math.Round(float.Parse(txtBudgeted_Qty_Per_Garment.Text), 2);
                dt.Rows[index]["UOM"] = ((rdUOM.SelectedItem.Text == "- Select -") ? "" : rdUOM.SelectedItem.Text);
                dt.Rows[index]["UOMID"] = rdUOM.SelectedValue;
                dt.Rows[index]["ItemRate"] = Math.Round(float.Parse(txtRate.Text), 2);

                if (rdFreeOfCost.SelectedValue == "0")
                {
                    dt.Rows[index]["Rate_FOC"] = "0";
                }
                else
                {
                    dt.Rows[index]["Rate_FOC"] = "1";
                }
                dt.Rows[index]["Cost"] = Math.Round(float.Parse(txtCost.Text), 2);
                dt.Rows[index]["LeadTime"] = txtLeadTime.Text;
                dt.Rows[index]["pcd"] = txtpcdDate.Text;
                dt.Rows[index]["RIH"] = txtRequired_In_house_Date.Text;
                dt.Rows[index]["DaysType"] = rdRIH_Days_Type.SelectedItem.Text;
                dt.Rows[index]["FabricDays"] = txtRIH_Days.Text;
                dt.Rows[index]["rate"] = Math.Round(float.Parse(txtBudgeted_rate_Allowed_Per_unit.Text), 2);
                dt.Rows[index]["MOD"] = txtMustOrderDate.Text;
                dt.Rows[index]["Confirmed"] = ((rdTBC.SelectedItem.Text == "- Select -") ? "" : rdTBC.SelectedItem.Text);
                dt.Rows[index]["Status"] = 3;
                Grd_Budgeting.Items[index].ForeColor = System.Drawing.Color.Orange;
                dt.AcceptChanges();
                BindGridWithViewState(dt);
                // GridDataItem grItem = (GridDataItem)((Label)Grd_Budgeting.Items[index].FindControl("lbltype")).NamingContainer;
                //  grItem.ForeColor = System.Drawing.Color.Orange;
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('TOTAL  OF  " + rdtype.SelectedItem.Text + " COST CAN NOT BE MORE THAN " + lblcost.Text + "%" + ".');</script>", false);
                ////  ScriptManager.RegisterStartupScript(UPnewpopup, UPnewpopup.GetType(), "confirm", "return confirm('Do you want to delete it from runtime too? Click OK to proceed.');", true);
                //  //Response.Write("<script>confirm('Are you sure you want to delete? This action cannot be undone.');</script>"); 

                // // type =  ScriptManager.RegisterStartupScript.RegisterStartupScript(typeof(Page), "exampleScript", "if(confirm('are you confirm?')) { document.getElementById('btn').click(); } ", true);

                //  ScriptManager.RegisterStartupScript(UPnewpopup, UPnewpopup.GetType(), "script", "var yes = confirm('You are want to stop this ?'); if (yes )   alert('Some Yes code');    else alert('Some No code');", true); 

                return;
            }

        }
        catch { }
    }
    #endregion
    #region DeleteRecord
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        DataTable dt = (DataTable)ViewState["dtfinal"];
        int index = int.Parse(ViewState["curindex"].ToString());
        dt.Rows[index]["Status"] = 2;
        dt.AcceptChanges();
        BindGridWithViewState(dt);
        //GridDataItem grItem = (GridDataItem)((Label)Grd_Budgeting.Items[index].FindControl("lbltype")).NamingContainer;
        // grItem.ForeColor = System.Drawing.Color.Red;
        //grItem.Font.Strikeout = true;
    }
    #endregion
    #region FinalSaveRecord
    protected void btnFinalSave_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dt = new DataTable();
            dt = ((DataTable)ViewState["dtfinal"]);//.Select("isnull(RowColor,'0') <> 2").CopyToDataTable();
            DataView view = new DataView(dt);
            DataTable distinctValues = view.ToTable(true, "matType");
            if (distinctValues.Rows.Count == 4)
            {
                int ret = 0;
                for (int i = 0; i < Grd_Budgeting.Items.Count; i++)
                {
                    try
                    {
                        if (dt.Rows[i]["id"].ToString() == "0")
                        {
                            finalInsert(i);
                            ret = 1;

                        }
                        //insert record
                        else if (dt.Rows[i]["id"].ToString() != "")
                        {

                            if (dt.Rows[i]["Status"].ToString() == "3")
                            {
                                finalInsert(i);
                                ret = 1;
                            }
                            //update record
                            if (dt.Rows[i]["Status"].ToString() == "1")
                            {
                                FinalUpdate(i);
                                ret = 1;

                            }
                            //delete record
                            if (dt.Rows[i]["Status"].ToString() == "2")
                            {
                                finalDelete(i);
                                ret = 1;
                            }
                        }
                    }
                    catch { }
                }
                //save Item: Factory OverHead -Other case
                if (checkFactoryOverHead() == true)
                {
                    string str = string.Empty;
                    string cal_cost = string.Empty;
                    str = "select  (Avg_Rate* CCurr_Conv)*15/100  cal_amt  from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "' ";
                    DataTable dtcost = new DataTable();
                    dtcost = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    if (dtcost.Rows.Count > 0)
                        cal_cost = Math.Round(Convert.ToDecimal(dtcost.Rows[0]["cal_amt"].ToString()), 2).ToString();
                    rdRIH_Days_Type.SelectedValue = "1";
                    LoadPcdValue();
                    SetMUstOrderDate();
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "SP_OlBudgetingIU '" + ViewState["keynumber"].ToString() + "',861,'1','" + cal_cost + "','BEFORE','0','" + Session["CookieConnection"].ToString() + "','15','" + ViewState["PCDVALUE"].ToString() + "','2','0','" + txtRequired_In_house_Date.Text + "','" + txtMustOrderDate.Text + "','0','0','0','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + Session["LoginName"].ToString() + "','" + System.Security.Principal.WindowsIdentity.GetCurrent().Name + "','" + Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString() + "','','0','6','" + cal_cost + "','2' ");
                }

                if (ret > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Record Saved successfully');</script>", false);
                    pnlDetails.Visible = false;
                    BindGrid(ViewState["keynumber"].ToString());
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Please Add All Four Item (Fabric,Accessory,Production,Other))');</script>", false);
                return;
            }
        }
        catch { }
    }
    #endregion
    #region RefreshRecord
    protected void btnrefresh_Click(object sender, EventArgs e)
    {



        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        if (buyer_Order.KeyNoStatus(ViewState["keynumber"].ToString(), "") == false)
        {
            btnadd.Visible = true;
            btnDelete.Visible = true;
            BtnMulUpdate.Visible = true;
            btnFinalSave.Visible = true;
            pnlDetails.Visible = true;
        }
        else
        {
            btnadd.Visible = false;
            btnDelete.Visible = false;
            BtnMulUpdate.Visible = false;
            btnFinalSave.Visible = false;
            pnlDetails.Visible = false;
            return;
        }
        foreach (TextBox tb in pnlDetails.Controls.OfType<TextBox>())
        {
            tb.Enabled = true;
            tb.Text = String.Empty;
        }
        if (rdFreeOfCost.SelectedValue == "0")
        {
            txtRate.Enabled = true;
        }
        else
        {
            txtRate.Enabled = false;
            txtRate.Text = "0";
        }
        txtpcdDate.Enabled = false;
        txtRequired_In_house_Date.Enabled = false;
        txtMustOrderDate.Enabled = false;
        txtCost.Enabled = false;
        LoadPcdValue();
        foreach (DropDownList rb in pnlDetails.Controls.OfType<DropDownList>())
        {
            rb.Enabled = true;
        }
        rdItem.Items.Clear();
        rdTBC.Items.Clear();
        rdTBC.Items.Add(new ListItem("- Select -", "0"));
        rdTBC.Items.Add(new ListItem("TBC", "1"));
        rdTBC.SelectedValue = "0";
        rdAuthorizedPerson.Enabled = false;
        rdtype.SelectedValue = "0";
        DropDownBind();
        rdRIH_Days_Type.Items.Clear();
        rdRIH_Days_Type.Items.Add(new ListItem("BEFORE", "1"));
        rdRIH_Days_Type.Items.Add(new ListItem("AFTER", "2"));
        BtnMulUpdate.Visible = false;
        btnadd.Visible = true;
        pnlDetails.Visible = true;
        btnDelete.Visible = true;

        pnlDetails.CssClass = "Pnl_Show";

        rdtype.Focus();


    }
    #endregion
    #region DropDownSelectedValue
    protected void rdtype_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownBind();
        txtBudgeted_Qty_Per_Garment.Text = "";
        txtRate.Text = "";
        txtBudgeted_rate_Allowed_Per_unit.Text = "";
        txtCost.Text = "";
        txtLeadTime.Text = "";
        txtRIH_Days.Text = "";
        txtMustOrderDate.Text = "";
        txtRequired_In_house_Date.Text = "";
        BindItem("New");
        rdItem.Focus();
    }
    protected void rdItem_SelectedIndexChanged(object sender, EventArgs e)
    {
        rdpurchasetype.Focus();

        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        if (rdtype.SelectedValue == "1" && rdItem.SelectedValue != "0")
        {
            string strbuddays = string.Empty;
            strbuddays = "select Fab_Acc , LeadTime, RIHType, RIHDays from Budgeted_Days where CompCode='" + Session["CookieConnection"].ToString() + "' And Type = 'F'  And Vendor = 0 and Import=2  and fab_acc='" + rdItem.SelectedValue + "'";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbuddays).Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtLeadTime.Text = dt.Rows[0]["LeadTime"].ToString();
                rdRIH_Days_Type.SelectedItem.Text = dt.Rows[0]["RIHType"].ToString();
                txtRIH_Days.Text = dt.Rows[0]["RIHDays"].ToString();
                SetMUstOrderDate();
            }
            else
            {
                txtLeadTime.Text = "0";
                rdRIH_Days_Type.SelectedValue = "1";
                txtRIH_Days.Text = "0";
                SetMUstOrderDate();
            }

        }

        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        if (rdItem.SelectedValue != "0" && rdtype.SelectedValue == "2" || rdtype.SelectedValue == "3" || rdtype.SelectedValue == "4")
        {
            string strbuddays = string.Empty;
            strbuddays = "select Fab_Acc , LeadTime, RIHType, RIHDays from Budgeted_Days where CompCode='" + Session["CookieConnection"].ToString() + "' And Type = 'A'  And Vendor = 0 and Import=2  and fab_acc='" + rdItem.SelectedValue + "'";
            DataTable dt1 = new DataTable();
            dt1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strbuddays).Tables[0];
            if (dt1.Rows.Count > 0)
            {
                txtLeadTime.Text = dt1.Rows[0]["LeadTime"].ToString();
                rdRIH_Days_Type.SelectedItem.Text = dt1.Rows[0]["RIHType"].ToString();
                txtRIH_Days.Text = dt1.Rows[0]["RIHDays"].ToString();
                SetMUstOrderDate();
            }
            else
            {
                txtLeadTime.Text = "0";
                txtRIH_Days.Text = "0";
                rdRIH_Days_Type.SelectedValue = "1";
            }
            if (rdtype.SelectedValue == "4" && rdItem.SelectedValue != "0")
            {
                rdRIH_Days_Type.SelectedValue = "1";
                if (rdItem.SelectedItem.Text == "FACTORY OVERHEAD")
                {
                    string str = string.Empty;
                    str = "select  (Avg_Rate* CCurr_Conv)*15/100  cal_amt  from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "' ";
                    DataTable dtcost = new DataTable();
                    dtcost = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    if (dtcost.Rows.Count > 0)
                    {

                        txtCost.Text = "15";
                        string cal_cost = Math.Round(Convert.ToDecimal(dtcost.Rows[0]["cal_amt"].ToString()), 2).ToString();
                        txtRate.Text = cal_cost;
                        txtBudgeted_rate_Allowed_Per_unit.Text = cal_cost;
                        txtBudgeted_Qty_Per_Garment.Text = "1";
                        BindCost();
                    }
                    else
                    {
                        txtCost.Text = "0";
                    }

                }
            }
            SetMUstOrderDate();



        }
    }
    protected void rdTBC_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdTBC.SelectedItem.Text.Trim().ToUpper() != "TBC")
        {

            rdAuthorizedPerson.Items.Clear();
            string strAuthorizedPerson = string.Empty;
            strAuthorizedPerson = "Select * from (Select '0' as id,'- Select -' as LOGIN Union Select id,LOGIN from User_right) p order by LOGIN asc";
            fillDropDown(rdAuthorizedPerson, strAuthorizedPerson, "LOGIN", "id", "LOGIN");
            rdAuthorizedPerson.Enabled = false;
            rdAuthorizedPerson.SelectedValue = "0";
        }
        else
        {
            rdAuthorizedPerson.Enabled = true;

        }
        rdAuthorizedPerson.Focus();
    }
    protected void rdFreeOfCost_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ShippedStatus == 0)
        {
            SetAttribute(0);
            return;
        }

        if (rdFreeOfCost.SelectedValue == "1")
        {
            txtRate.Enabled = false;
            txtRate.Text = "0";
        }
        else
        {
            txtRate.Enabled = true;
            txtRate.Text = "";
        }
    }
    protected void rdRIH_Days_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetMUstOrderDate();
    }
    #endregion
    #region EnableDisableBasedOnShippedUnshipped
    public void SetAttribute(int arg)
    {
        if (arg == 0)
        {
            rdtype.Enabled = false;
            rdItem.Enabled = true;
            rdpurchasetype.Enabled = true;
            rdTBC.Enabled = true;
            if (rdTBC.SelectedValue == "0")
            {
                rdAuthorizedPerson.Enabled = false;
            }
            else
            {
                rdAuthorizedPerson.Enabled = true;
            }


            txtLeadTime.Enabled = true;
            txtBudgeted_Qty_Per_Garment.Enabled = true;
            rdUOM.Enabled = true;
            rdFreeOfCost.Enabled = true;
            txtBudgeted_rate_Allowed_Per_unit.Enabled = true;
            txtCost.Enabled = false;
            rdRIH_Days_Type.Enabled = true;
            txtRIH_Days.Enabled = true;
            BtnMulUpdate.Visible = true;
            btnDelete.Visible = true;
            txtMustOrderDate.Enabled = false;
            txtpcdDate.Enabled = false;
            txtRequired_In_house_Date.Enabled = false;
            txtRate.Enabled = true;
        }
        else
        {

            rdtype.Enabled = false;
            rdItem.Enabled = false;
            rdpurchasetype.Enabled = false;
            rdTBC.Enabled = false;
            rdAuthorizedPerson.Enabled = false;
            txtLeadTime.Enabled = false;
            txtBudgeted_Qty_Per_Garment.Enabled = false;
            rdUOM.Enabled = false;
            rdFreeOfCost.Enabled = false;
            txtRequired_In_house_Date.Enabled = false;
            txtBudgeted_rate_Allowed_Per_unit.Enabled = false;
            txtCost.Enabled = false;
            txtMustOrderDate.Enabled = false;
            txtpcdDate.Enabled = false;
            rdRIH_Days_Type.Enabled = false;
            txtRIH_Days.Enabled = false;
            BtnMulUpdate.Visible = false;
            btnDelete.Visible = false;
            txtRate.Enabled = false;
        }

    }
    #endregion
    #region TextBox Events
    protected void txtRIH_Days_TextChanged(object sender, EventArgs e)
    {
        SetMUstOrderDate();
    }
    protected void txtRate_TextChanged(object sender, EventArgs e)
    {
        float result = float.Parse((txtBudgeted_Qty_Per_Garment.Text == "") ? "0" : txtBudgeted_Qty_Per_Garment.Text) * float.Parse((txtRate.Text == "") ? "0" : txtRate.Text);
        txtBudgeted_rate_Allowed_Per_unit.Text = Math.Round(result, 2).ToString();
        BindCost();
    }
    protected void txtBudgeted_rate_Allowed_Per_unit_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtRate.Text.Trim() == "")
                txtRate.Text = "0";
            BindCost();
            if (txtBudgeted_Qty_Per_Garment.Text.Trim() == "")
                txtBudgeted_Qty_Per_Garment.Text = "1";
            float result = float.Parse((txtBudgeted_rate_Allowed_Per_unit.Text == "") ? "0" : txtBudgeted_rate_Allowed_Per_unit.Text) / float.Parse((txtBudgeted_Qty_Per_Garment.Text == "") ? "1" : txtBudgeted_Qty_Per_Garment.Text);
            txtRate.Text = Math.Round(result, 2).ToString();
            txtCost.Focus();
        }
        catch { }


    }
    protected void txtBudgeted_Qty_Per_Garment_TextChanged(object sender, EventArgs e)
    {
        try
        {
            float result = float.Parse((txtBudgeted_Qty_Per_Garment.Text == "") ? "0" : txtBudgeted_Qty_Per_Garment.Text) * float.Parse((txtRate.Text == "") ? "0" : txtRate.Text);
            txtBudgeted_rate_Allowed_Per_unit.Text = Math.Round(result, 2).ToString();
            SetMUstOrderDate();
            rdUOM.Focus();
        }
        catch { }

    }
    protected void txtLeadTime_TextChanged(object sender, EventArgs e)
    {
        SetMUstOrderDate();
    }

    #endregion
    #region FinalSaveMethods
    void finalInsert(int RowIndex)
    {

        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[25];
            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = ViewState["keynumber"].ToString();

            paramsToStore[1] = new SqlParameter("@Fabric", SqlDbType.BigInt);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("hiddenItemId")).Value;

            paramsToStore[2] = new SqlParameter("@Consumption", SqlDbType.Decimal);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Bud_Qty_PGarment")).Text;


            paramsToStore[3] = new SqlParameter("@Rate", SqlDbType.Decimal);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Bd_Allowed_PGmt")).Text;

            paramsToStore[4] = new SqlParameter("@DaysType", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_RihD_Type")).Text;

            paramsToStore[5] = new SqlParameter("@FabricDays", SqlDbType.Int);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Rih_Days")).Text;


            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            paramsToStore[6] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[6].Size = 200;
            paramsToStore[6].Value = Session["CookieConnection"].ToString();

            paramsToStore[7] = new SqlParameter("@Cost", SqlDbType.Decimal);
            paramsToStore[7].Size = 20;
            paramsToStore[7].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblcost")).Text;
            paramsToStore[8] = new SqlParameter("@PCD", SqlDbType.DateTime);
            paramsToStore[8].Size = 30;
            paramsToStore[8].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_PCD")).Text;

            paramsToStore[9] = new SqlParameter("@Import", SqlDbType.VarChar);
            paramsToStore[9].Size = 5;
            paramsToStore[9].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HimportID")).Value;

            paramsToStore[10] = new SqlParameter("@LeadTime", SqlDbType.Decimal);
            paramsToStore[10].Size = 20;
            paramsToStore[10].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_LeadTime")).Text;

            paramsToStore[11] = new SqlParameter("@RIH", SqlDbType.DateTime);
            paramsToStore[11].Size = 30;
            paramsToStore[11].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Required_HDate")).Text;

            paramsToStore[12] = new SqlParameter("@MOD", SqlDbType.DateTime);
            paramsToStore[12].Size = 30;
            paramsToStore[12].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_mustOrderDate")).Text;

            paramsToStore[13] = new SqlParameter("@Extra_Per", SqlDbType.Decimal);
            paramsToStore[13].Size = 10;
            paramsToStore[13].Value = 0;

            paramsToStore[14] = new SqlParameter("@Style_Fab_ID", SqlDbType.NVarChar);
            paramsToStore[14].Size = 10;
            paramsToStore[14].Value = 0;

            paramsToStore[15] = new SqlParameter("@Rate_FOC", SqlDbType.Decimal);
            paramsToStore[15].Size = 10;

            string freeofcost = string.Empty;
            freeofcost = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblFreeOfCost")).Text;
            if (freeofcost == "No")
            {
                paramsToStore[15].Value = 0;
            }
            else
            {
                paramsToStore[15].Value = 1;
            }

            paramsToStore[16] = new SqlParameter("@U_DTTM", SqlDbType.DateTime);
            paramsToStore[16].Size = 30;
            paramsToStore[16].Value = DateTime.Now.ToString("dd-MMM-yyyy");
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            paramsToStore[17] = new SqlParameter("@U_CUserName", SqlDbType.NVarChar);
            paramsToStore[17].Size = 2000;
            paramsToStore[17].Value = Session["LoginName"].ToString();

            paramsToStore[18] = new SqlParameter("@U_SUserName", SqlDbType.NVarChar);
            paramsToStore[18].Size = 2000;
            paramsToStore[18].Value = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }

            paramsToStore[19] = new SqlParameter("@U_CompName", SqlDbType.NVarChar);
            paramsToStore[19].Size = 2000;
            paramsToStore[19].Value = Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString();

            paramsToStore[20] = new SqlParameter("@Confirmed", SqlDbType.VarChar);
            paramsToStore[20].Size = 20;

            if (((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblTBC")).Text == "TBC")
            {
                paramsToStore[20].Value = "TBC";
            }
            else
            {
                paramsToStore[20].Value = "";
            }

            paramsToStore[21] = new SqlParameter("@Authorised_By", SqlDbType.BigInt);
            paramsToStore[21].Size = 20;
            paramsToStore[21].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HAuthorised_By")).Value;

            paramsToStore[22] = new SqlParameter("@UOM", SqlDbType.Int);
            paramsToStore[22].Size = 20;
            paramsToStore[22].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HUOMID")).Value;

            paramsToStore[23] = new SqlParameter("@ItemRate", SqlDbType.Decimal);
            paramsToStore[23].Size = 20;
            paramsToStore[23].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblRate")).Text;


            paramsToStore[24] = new SqlParameter("@MatType", SqlDbType.Int);
            paramsToStore[24].Size = 5;
            string type = string.Empty;
            type = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbltype")).Text;
            if (type == "FABRIC")
                paramsToStore[24].Value = 1;
            else
                paramsToStore[24].Value = 2;

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OlBudgetingIU", paramsToStore);

        }
        catch { }
    }
    void FinalUpdate(int RowIndex)
    {
        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[26];
            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = ViewState["keynumber"].ToString();

            paramsToStore[1] = new SqlParameter("@Fabric", SqlDbType.NVarChar);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("hiddenItemId")).Value;

            paramsToStore[2] = new SqlParameter("@Consumption", SqlDbType.Decimal);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Bud_Qty_PGarment")).Text;


            paramsToStore[3] = new SqlParameter("@Rate", SqlDbType.Decimal);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Bd_Allowed_PGmt")).Text;

            paramsToStore[4] = new SqlParameter("@DaysType", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_RihD_Type")).Text;

            paramsToStore[5] = new SqlParameter("@FabricDays", SqlDbType.Int);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Rih_Days")).Text;

            if (Session.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            paramsToStore[6] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[6].Size = 200;
            paramsToStore[6].Value = Session["CookieConnection"].ToString();

            paramsToStore[7] = new SqlParameter("@Cost", SqlDbType.Decimal);
            paramsToStore[7].Size = 20;
            paramsToStore[7].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblcost")).Text;

            paramsToStore[8] = new SqlParameter("@PCD", SqlDbType.DateTime);
            paramsToStore[8].Size = 30;
            paramsToStore[8].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_PCD")).Text;

            paramsToStore[9] = new SqlParameter("@Import", SqlDbType.Int);
            paramsToStore[9].Size = 5;
            paramsToStore[9].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HimportID")).Value;

            paramsToStore[10] = new SqlParameter("@LeadTime", SqlDbType.Int);
            paramsToStore[10].Size = 20;
            paramsToStore[10].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_LeadTime")).Text;

            paramsToStore[11] = new SqlParameter("@RIH", SqlDbType.DateTime);
            paramsToStore[11].Size = 30;
            paramsToStore[11].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_Required_HDate")).Text;

            paramsToStore[12] = new SqlParameter("@MOD", SqlDbType.DateTime);
            paramsToStore[12].Size = 30;
            paramsToStore[12].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbl_mustOrderDate")).Text;

            paramsToStore[13] = new SqlParameter("@Extra_Per", SqlDbType.Decimal);
            paramsToStore[13].Size = 10;
            paramsToStore[13].Value = 0;

            paramsToStore[14] = new SqlParameter("@Style_Fab_ID", SqlDbType.Decimal);
            paramsToStore[14].Size = 10;
            paramsToStore[14].Value = 0;

            paramsToStore[15] = new SqlParameter("@Rate_FOC", SqlDbType.Decimal);
            paramsToStore[15].Size = 10;

            string freeofcost = string.Empty;
            freeofcost = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblFreeOfCost")).Text;
            if (freeofcost == "0")
            {
                paramsToStore[15].Value = 0;
            }
            else
            {
                paramsToStore[15].Value = 1;
            }


            //string freeofcost = string.Empty;
            //freeofcost = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblFreeOfCost")).Text;
            //if (freeofcost == "No")
            //{
            //    paramsToStore[15].Value = 0;
            //}
            //else
            //{
            //    paramsToStore[15].Value = 1;
            //}

            paramsToStore[16] = new SqlParameter("@U_DTTM", SqlDbType.DateTime);
            paramsToStore[16].Size = 30;
            paramsToStore[16].Value = DateTime.Now.ToString("dd-MMM-yyyy");
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            paramsToStore[17] = new SqlParameter("@U_CUserName", SqlDbType.NVarChar);
            paramsToStore[17].Size = 2000;
            paramsToStore[17].Value = Session["LoginName"].ToString();

            paramsToStore[18] = new SqlParameter("@U_SUserName", SqlDbType.NVarChar);
            paramsToStore[18].Size = 2000;
            paramsToStore[18].Value = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }

            paramsToStore[19] = new SqlParameter("@U_CompName", SqlDbType.NVarChar);
            paramsToStore[19].Size = 2000;
            paramsToStore[19].Value = Session["CookieConnection"].ToString() + "-" + Session["IPAddress"].ToString();

            paramsToStore[20] = new SqlParameter("@Confirmed", SqlDbType.VarChar);
            paramsToStore[20].Size = 20;

            if (((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblTBC")).Text == "TBC")
            {
                paramsToStore[20].Value = "TBC";
            }
            else
            {
                paramsToStore[20].Value = "";
            }

            paramsToStore[21] = new SqlParameter("@Authorised_By", SqlDbType.BigInt);
            paramsToStore[21].Size = 20;
            paramsToStore[21].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HAuthorised_By")).Value;

            paramsToStore[22] = new SqlParameter("@UOM", SqlDbType.BigInt);
            paramsToStore[22].Size = 20;
            paramsToStore[22].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("HUOMID")).Value;

            paramsToStore[23] = new SqlParameter("@ItemRate", SqlDbType.Decimal);
            paramsToStore[23].Size = 20;
            paramsToStore[23].Value = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lblRate")).Text;

            paramsToStore[24] = new SqlParameter("@MatType", SqlDbType.Int);
            paramsToStore[24].Size = 5;
            string type = string.Empty;
            type = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbltype")).Text;
            if (type == "FABRIC")
                paramsToStore[24].Value = 1;
            else
                paramsToStore[24].Value = 2;
            paramsToStore[25] = new SqlParameter("@Main_Id", SqlDbType.BigInt);
            paramsToStore[25].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("hidden_id")).Value;

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_Export_BomUpdate", paramsToStore);
        }
        catch { }
    }
    void finalDelete(int RowIndex)
    {
        if (Session.Count == 0)
        {

            ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
            return;
        }
        try
        {

            int ret = 0;
            if (Session.Count == 0)
            {

                ScriptManager.RegisterClientScriptBlock(UPnewpopup, UPnewpopup.GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
                return;
            }
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Value = ViewState["keynumber"].ToString();//LblKey_Number.Text;
            paramsToStore[1] = new SqlParameter("@id", SqlDbType.BigInt);
            paramsToStore[1].Value = ((HiddenField)Grd_Budgeting.Items[RowIndex].FindControl("hidden_id")).Value;
            paramsToStore[2] = new SqlParameter("@MatType", SqlDbType.Int);
            string type = string.Empty;
            type = ((Label)Grd_Budgeting.Items[RowIndex].FindControl("lbltype")).Text;
            if (type == "FABRIC")
                paramsToStore[2].Value = 1;
            else
                paramsToStore[2].Value = 2;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_OlBudgetingDelete", paramsToStore);
        }
        catch
        {

        }
    }
    #endregion
    #region Methods
    void BindGridWithViewState(DataTable dt)
    {
        try
        {
            ViewState["dtfinal"] = dt;
            Grd_Budgeting.DataSource = (DataTable)ViewState["dtfinal"];
            Grd_Budgeting.DataBind();
        }
        catch { }

    }
    void BindCost()
    {
        try
        {
            string str = string.Empty;
            str = "select  (Avg_Rate* CCurr_Conv)  cal_amt  from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "' ";
            DataTable dtcost = new DataTable();
            dtcost = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dtcost.Rows.Count > 0)
            {

                float cost_per = float.Parse(dtcost.Rows[0]["cal_amt"].ToString());
                if (txtBudgeted_rate_Allowed_Per_unit.Text == "")
                {
                    txtBudgeted_rate_Allowed_Per_unit.Text = "0";
                }
                float Bud_Qty_Rs = float.Parse(txtBudgeted_rate_Allowed_Per_unit.Text);
                float result = (Bud_Qty_Rs * 100) / cost_per;

                txtCost.Text = Math.Round(Convert.ToDecimal(result), 2).ToString();
            }

        }
        catch { }

    }
    public bool checkTotalCost()
    {
        DataTable dt = (DataTable)ViewState["dtfinal"];
        decimal tot_cost = 0;
        try
        {
            tot_cost = Convert.ToDecimal(dt.Compute("Sum(Cost)", " itemid <> '" + rdItem.SelectedValue + "' and matType='" + rdtype.SelectedItem.Text + "' "));
        }
        catch
        {
        }
        decimal final_cost = tot_cost + decimal.Parse(txtCost.Text);
        if (final_cost <= Convert.ToDecimal(lblcost.Text))
        {
            return true;
        }
        else
            return false;
    }

    void BindExportOrderItem(string type)
    {
        lblcost.Text = "";
        string str = string.Empty;
        DataTable dtitem = new DataTable();
        switch (type)
        {
            case "FABRIC":
                str = "select   Fabric_Cost from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "'  ";
                dtitem = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dtitem.Rows.Count > 0)
                    lblcost.Text = dtitem.Rows[0]["Fabric_Cost"].ToString();
                break;
            case "ACCESSORY":
                str = "select   Accessory_Cost from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "'  ";
                dtitem = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dtitem.Rows.Count > 0)
                    lblcost.Text = dtitem.Rows[0]["Accessory_Cost"].ToString();
                break;
            case "PRODUCTION":
                str = "select   Production_Cost from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "'  ";
                dtitem = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dtitem.Rows.Count > 0)
                    lblcost.Text = dtitem.Rows[0]["Production_Cost"].ToString();
                break;
            case "OTHER":
                str = "select  Other_Cost from EXPORT_ORDER where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "'  ";
                dtitem = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dtitem.Rows.Count > 0)
                    lblcost.Text = dtitem.Rows[0]["Other_Cost"].ToString();
                break;
        }
    }
    void LoadPcdValue()
    {
        try
        {
            string strpcd = string.Empty;
            strpcd = "select   CONVERT(varchar(15),min(pcd),106)pcd,status from  STYLE_SIZE_DELIVERY where KEY_NUMBER='" + ViewState["keynumber"].ToString() + "' and STATUS <> 'Cancelled' group by status";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strpcd).Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtpcdDate.Text = dt.Rows[0]["pcd"].ToString();
                ViewState["PCDVALUE"] = dt.Rows[0]["pcd"].ToString();
            }
        }
        catch { }

    }
    public void SetMUstOrderDate()
    {
        try
        {
            if (rdRIH_Days_Type.SelectedValue == "1")
            {

                txtRequired_In_house_Date.Text = Convert.ToDateTime(txtpcdDate.Text).AddDays(-(Convert.ToDouble(Convert.ToDouble((txtRIH_Days.Text == "") ? "0" : txtRIH_Days.Text)))).ToString("dd-MMM-yyyy");
                txtMustOrderDate.Text = Convert.ToDateTime(txtRequired_In_house_Date.Text).AddDays(-(Convert.ToDouble(Convert.ToDouble((txtLeadTime.Text == "") ? "0" : txtLeadTime.Text)))).ToString("dd-MMM-yyyy");
            }
            else if (rdRIH_Days_Type.SelectedValue == "2")
            {
                txtRequired_In_house_Date.Text = Convert.ToDateTime(txtpcdDate.Text).AddDays(+(Convert.ToDouble(Convert.ToDouble((txtRIH_Days.Text == "") ? "0" : txtRIH_Days.Text)))).ToString("dd-MMM-yyyy");
                txtMustOrderDate.Text = Convert.ToDateTime(txtRequired_In_house_Date.Text).AddDays(-(Convert.ToDouble(Convert.ToDouble((txtLeadTime.Text == "") ? "0" : txtLeadTime.Text)))).ToString("dd-MMM-yyyy");
            }
        }
        catch { }
        if (txtpcdDate.Text == "")
        {
            return;
        }


    }
    public bool checkItem()
    {
        DataTable dt = new DataTable();
        dt = ((DataTable)ViewState["dtfinal"]);
        DataView view = new DataView(dt);
        // view.RowFilter = "Fabric  = '" + rdItem.SelectedItem.Text + "'";
        view.RowFilter = "";
        view.Sort = "itemid";
        int record = -1;
        record = view.Find(rdItem.SelectedValue);
        if (record > -1)
            return false;
        else
            return true;

    }
    public bool checkItemUpdate()
    {
        int record = -1;
        if (rdItem.SelectedValue != ViewState["itemname"].ToString())
        {
            DataTable dt = new DataTable();
            dt = ((DataTable)ViewState["dtfinal"]);
            DataView view = new DataView(dt);
            // view.RowFilter = "Fabric  = '" + rdItem.SelectedItem.Text + "'";
            view.RowFilter = "";
            view.Sort = "itemid";
            record = view.Find(rdItem.SelectedValue);
        }
        if (record > -1)
            return false;
        else
            return true;

    }

    public bool checkFactoryOverHead()
    {
        DataTable dt = new DataTable();
        dt = ((DataTable)ViewState["dtfinal"]);
        DataView view = new DataView(dt);
        view.RowFilter = "";
        view.Sort = "itemid";
        int record = -1;
        record = view.Find(861);
        if (record > -1)
            return false;
        else
            return true;

    }


    #endregion
    public void BOMPremisescheck()
    {
        Boolean checkBOMPremises = buyer_Order.CheckOtherPagePremises(ViewState["keynumber"].ToString(), Session["CookieConnection"].ToString());
        if (checkBOMPremises == true && btnrefresh.Visible != false)
        {
            //  btnadd.Visible = true;
            btnDelete.Visible = true;
            BtnMulUpdate.Visible = true;
            btnFinalSave.Visible = true;
            btnrefresh.Visible = true;
            ImgBtnPrint.Visible = true;
            SetAttribute(0);
        }
        else
        {
            btnadd.Visible = false;
            btnDelete.Visible = false;
            BtnMulUpdate.Visible = false;
            btnFinalSave.Visible = false;
            btnrefresh.Visible = false;
            ImgBtnPrint.Visible = false;
            SetAttribute(1);
        }

    }
    protected void Grd_Budgeting_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            HiddenField HStatus = (HiddenField)e.Item.FindControl("HStatus");
            if (HStatus.Value == "3")
            {
                e.Item.ForeColor = System.Drawing.Color.Orange;
            }

            if (HStatus.Value == "2")
            {
                e.Item.ForeColor = System.Drawing.Color.Red;
                e.Item.Font.Strikeout = true;
            }
        }
    }
    protected void ImgBtnPrint_Click(object sender, ImageClickEventArgs e)
    {
        string url = "../../../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + ViewState["keynumber"] + "";
        string s = "window.open('" + url + "', 'popup_windowPro', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(UPnewpopup, UPnewpopup.GetType(), "script", s, true);


    }
    protected void LnkBtnAccessory_Click(object sender, EventArgs e)
    {
        SetVisiblityOfRecord("A");
    }
    protected void LnkBtnFabric_Click(object sender, EventArgs e)
    {
        SetVisiblityOfRecord("F");
    }
    protected void LnkBtnProd_Click(object sender, EventArgs e)
    {
        SetVisiblityOfRecord("P");
    }
    protected void LnkBtnOther_Click(object sender, EventArgs e)
    {
        SetVisiblityOfRecord("O");
    }

    public void SetVisiblityOfRecord(string MatType)
    {
        DataTable dt = ((DataTable)ViewState["Maindt"]);
        DataView view = new DataView(dt);
        if (MatType == "A")
        {
            view.RowFilter = "MatType  = '" + LnkBtnAccessory.Text + "'";
            BindGridWithViewState(view.ToTable());
            LnkBtnAccessory.Attributes.Add("Class", "ActiveMenu");
            LnkBtnOther.Attributes.Add("Class", "");
            LnkBtnProd.Attributes.Add("Class", "");
            LnkBtnFabric.Attributes.Add("Class", "");
        }
        else if (MatType == "F")
        {
            //  DataTable dt = ((DataTable)ViewState["Maindt"]);
            //DataView view = new DataView(dt);
            view.RowFilter = "MatType  = '" + LnkBtnFabric.Text + "'";

            BindGridWithViewState(view.ToTable());

            LnkBtnFabric.Attributes.Add("Class", "ActiveMenu");
            LnkBtnAccessory.Attributes.Add("Class", "");
            LnkBtnOther.Attributes.Add("Class", "");
            LnkBtnProd.Attributes.Add("Class", "");

        }
        else if (MatType == "P")
        {

            view.RowFilter = "MatType  = '" + LnkBtnProd.Text + "'";
            BindGridWithViewState(view.ToTable());
            LnkBtnProd.Attributes.Add("Class", "ActiveMenu");
            LnkBtnAccessory.Attributes.Add("Class", "");
            LnkBtnFabric.Attributes.Add("Class", "");
            LnkBtnOther.Attributes.Add("Class", "");

     
        }
        else if (MatType == "O")
        {
            view.RowFilter = "MatType  = '" + LnkBtnOther.Text + "'";
            BindGridWithViewState(view.ToTable());
            LnkBtnOther.Attributes.Add("Class", "ActiveMenu");
            LnkBtnAccessory.Attributes.Add("Class", "");
            LnkBtnFabric.Attributes.Add("Class", "");
            LnkBtnProd.Attributes.Add("Class", "");

     
        }
    }
}
