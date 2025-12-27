using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;


public partial class ExportOrder_Report_RCM_RCM : System.Web.UI.Page
{
    #region Gloable
    BuyerOrder buyer_order = new BuyerOrder();

    Globle Globle = new Globle();

    GGWebService WService = new GGWebService();
    //string Prod_IDs = "";
    //string Prod_Types = "";
    //string Prod_Cost = "";
    //string Other_IDs = "";
    //string Other_Types = "";
    //string Other_Cost = "";
    // bool PermissionExtraPer = false;        
    System.Data.DataTable dt_GarmentDress = new System.Data.DataTable();
    //string str_Garments = "";
    public static string StyleEntryPermission = "Yes";
    public static string LoginCompCode = "";
    #endregion

    public static string GetCompCode_PremisesID(string premisesid)
    {

        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        LoginCompCode = Session["CookieConnection"].ToString();

        if (!IsPostBack)
        {
            txtFDate.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
            txtTDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            TxtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            Session["LastCompCode"] = Session["CookieConnection"].ToString();
            //  SetPermision();
            PageLoadFunction();
            BindAllControlLoad(0);
        }
        //else
        //{
        //    try
        //    {
        //        DropDownList DDL_Premisis = (DropDownList)Master.FindControl("DDL_Premisis"); ;
        //        Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();

        //        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + DDL_Premisis.SelectedValue.ToString().Trim() + "'";
        //        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        //        Session["CompanyUnit"] = dt.Rows[0]["PREMISES"].ToString();
        //    }
        //    catch
        //    { }
        //    if (Session["LastCompCode"].ToString() != Session["CookieConnection"].ToString())
        //    {
        //        LoginCompCode = Session["CookieConnection"].ToString();

        //        SetPermision();
        //        PageLoadFunction();
        //        BindAllControlLoad(0);
        //        Session["LastCompCode"] = Session["CookieConnection"].ToString();
        //    }
        //}
    }

    void PageLoadFunction()
    {
        BindYear();
        ddl_Year.Focus();
        BindBuyerForSearch(ddl_BuyerSearch, LoginCompCode.ToString(), ddl_Year.SelectedValue);
    }

    void SetPermision()
    {
        //DataTable dt = new DataTable();
        //dt = WService.GetPermissions("TP", Session["LoginName"].ToString());

        //DataView Dv = dt.DefaultView;

        //Dv.RowFilter = " PermissionName = 'DETAIL' ";
        //GrdBuyerOrderManage.MasterTableView.Columns.FindByUniqueName("Detail").Display = Dv.Count == 0 ? false : true;

        //Dv.RowFilter = "PermissionName = 'BILL SUMMARY' ";
        //GrdBuyerOrderManage.MasterTableView.Columns.FindByUniqueName("BillSummary").Display = Dv.Count == 0 ? false : true;
    }

    #region Rendering Method for Export
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    #endregion

    protected void GrdBuyerOrderManage_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {

        if (e.CommandName.Equals("Detail") || e.CommandName.Equals("BillSummary") || e.CommandName.Equals("ShipDetail")
            || e.CommandName.Equals("TPNO") || e.CommandName.Equals("BeforeFabric") || e.CommandName.Equals("AfterFabric")
            || e.CommandName.Equals("AfterAcc") || e.CommandName.Equals("BeforeAcc") || e.CommandName.Equals("TP_Testing") || e.CommandName.Equals("TP_Prod"))
        {
            System.Web.UI.WebControls.Label lblkey_Number = (System.Web.UI.WebControls.Label)e.Item.FindControl("lblKeyNumber");
            System.Web.UI.WebControls.LinkButton lnkTP_No = (System.Web.UI.WebControls.LinkButton)e.Item.FindControl("lnkTP_No");
            string str = string.Empty;
            if (e.CommandName.Equals("ShipDetail"))
            {
                string url = "/TandAapproval/SHIP_as_PER_DPR_Popup.aspx?Key_Number=" + lblkey_Number.Text + "";
                string s = "window.open('" + url + "', 'popup_windowShipp', 'width=880,height=390,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", s, true);
            }
            else
            {

                if (e.CommandName.Equals("BeforeFabric"))
                    str = "SP_TP_Data '" + lblkey_Number.Text + "','F','1'";
                else if (e.CommandName.Equals("AfterFabric"))
                    str = "SP_TP_Data '" + lblkey_Number.Text + "','F','2'";
                else if (e.CommandName.Equals("BeforeAcc"))
                    str = "SP_TP_Data '" + lblkey_Number.Text + "','A','1'";
                else if (e.CommandName.Equals("AfterAcc"))
                    str = "SP_TP_Data '" + lblkey_Number.Text + "','A','2'";
                else if (e.CommandName.Equals("Detail"))
                    str = "Sp_SelectFabAccPoDetail '" + lblkey_Number.Text + "'";
                else if (e.CommandName.Equals("TP_Prod"))
                    str = "SP_TP_Prod '" + lblkey_Number.Text + "'";
                else if (e.CommandName.Equals("TP_Testing"))
                    str = "SP_TP_Testing '" + lblkey_Number.Text + "'";
                else
                    str = "Sp_SelectFabAccBillSummary '" + lblkey_Number.Text + "',''";

                DataSet ds = new DataSet();
                ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                System.Data.DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


                DataGrid1.DataSource = dt;
                DataGrid1.DataBind();

                if (DataGrid1.Rows.Count > 0)
                {
                    Response.ClearContent();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", e.CommandName + ".xls"));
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
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
                }
            }
        }
    }

    public DataTable StudentData
    {
        get { return (DataTable)(ViewState["StudentData"] ?? null); }
        set { ViewState["StudentData"] = value; }
    }

    private DataTable GetStudentData()
    {
        // Here we create a DataTable with four columns.
        DataTable table = new DataTable("Students");
        table.Columns.Add("SrNo", typeof(int));
        table.Columns.Add("FirstName", typeof(string));
        table.Columns.Add("LastName", typeof(string));
        table.Columns.Add("Age", typeof(int));

        // Here we add five DataRows.
        table.Rows.Add(1, "Sandeep", "Ramani", 29);
        table.Rows.Add(2, "Kapil", "Bhaai", 28);
        table.Rows.Add(3, "Vinit", "Shah", 28);
        table.Rows.Add(4, "Samir", "Bhaai", 30);
        table.Rows.Add(5, "Umang", "Samani", 29);
        return table;
    }


    void BindGrid(string compcode)
    {

    }

    protected void btn_Done_Click(object sender, EventArgs e)
    {
        BindAllControlLoad(0);
    }

    public string GetSelectedChkBox()
    {
        string KeyFinder = "";
        try
        {
            foreach (GridItem Grd in GrdBuyerOrderManage.Items)
            {
                if (((CheckBox)Grd.FindControl("chk")).Checked == true)
                {
                    Label HKey = (Label)Grd.FindControl("lblKeyNumber");
                    KeyFinder += HKey.Text + ",";
                }
            }
        }
        catch
        {
        }
        return KeyFinder;
    }

    public void GetKeyNumber()
    {
        DataTable dt = new DataTable();
        try
        {
            ViewState["KeyNumber"] = txt_KeyNoSearch.Text;
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("@Premisses", SqlDbType.NVarChar);
            paramsToStore[0].Size = 20;
            paramsToStore[0].Value = LoginCompCode.ToString();
            paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = "";
            if (ddl_BuyerSearch.SelectedValue != "0")
            {
                paramsToStore[1].Value = ddl_BuyerSearch.SelectedItem.Text;
            }
            paramsToStore[2] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            paramsToStore[2].Value = "";

            if (ddl_StyleSearch.Text != "" && ddl_StyleSearch.Text != "- Select -")
            {
                paramsToStore[2].Value = txt_StyleSearch.Text;
            }
            paramsToStore[3] = new SqlParameter("@Key_NUmber", SqlDbType.NVarChar);
            paramsToStore[3].Size = 20;
            paramsToStore[3].Value = "";

            if (txt_KeyNoSearch.Text != "" && txt_KeyNoSearch.Text != "- Select -")
            {
                paramsToStore[3].Value = ViewState["KeyNumber"].ToString();
            }
            paramsToStore[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = ddl_Year.SelectedValue;

            paramsToStore[5] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
            paramsToStore[5].Size = 20;
            paramsToStore[5].Value = Session["LoginName"].ToString();



            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BuyerOrderFilterCase", paramsToStore).Tables[0];

            GrdBuyerOrderManage.Visible = true;
            GrdBuyerOrderManage.DataSource = dt;
            ViewState["olddt"] = dt;
            GrdBuyerOrderManage.DataBind();
        }
        catch
        {
        }
    }
    protected void ddl_BuyerSearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_StyleSearch.Items.Clear();
        BindStyleSearching(ddl_StyleSearch, ddl_BuyerSearch.SelectedValue, ddl_Year.SelectedValue, LoginCompCode.ToString());
        ddl_StyleSearch.SelectedValue = "0";
        txt_StyleSearch.Text = ddl_StyleSearch.SelectedItem.Text;
        ddl_StyleSearch.Focus();
        GetKeyNumber();
    }
    protected void txt_StyleSearch_TextChanged(object sender, EventArgs e)
    {
        GetKeyNumber();
    }
    protected void ddl_Year_SelectedIndexChanged(object sender, EventArgs e)
    {
        buyer_order.BindBuyerForSearch(ddl_BuyerSearch, LoginCompCode.ToString(), ddl_Year.SelectedValue);
        GetKeyNumber();

    }
    protected void ddl_StyleSearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_KeyNoSearch.Items.Clear();
        BindKeyNoSearching(ddl_KeyNoSearch, ddl_BuyerSearch.SelectedValue, ddl_StyleSearch.SelectedValue, ddl_Year.SelectedValue);
        ddl_KeyNoSearch.Focus();
        txt_KeyNoSearch.Text = "- Select -";
        GetKeyNumber();
    }
    public void BindBuyerForSearch(DropDownList ddl, string Permises, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[2];

            paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = Permises;
            paramsToStore[1] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = Year;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateBuyerForSearch", paramsToStore).Tables[0];
            BindDropDown(dt, ddl, "Buyer", "id");

        }
        catch
        {
        }
    }
    public void BindStyleSearching(DropDownList ddl, string BuyerID, string Year, string Compcode)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = BuyerID;
            paramsToStore[1] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = Year;
            paramsToStore[2] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            paramsToStore[2].Value = Compcode;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyleForSearch", paramsToStore).Tables[0];
            BindDropDown(dt, ddl, "StyleNo", "id");

        }
        catch
        {
        }

    }
    public void BindKeyNoSearching(DropDownList ddl, string BuyerID, string StyleID, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = BuyerID;
            paramsToStore[1] = new SqlParameter("@StyleID", SqlDbType.NVarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = StyleID;
            paramsToStore[2] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[2].Size = 15;
            paramsToStore[2].Value = Year;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateKeyNumber", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = "Key_Number";
                ddl.DataValueField = "Key_Number";
                ddl.DataBind();
            }
        }
        catch
        {
        }

    }
    public void BindYear()
    {
        try
        {
            ddl_Year.DataSource = null;
            ddl_Year.DataBind();

            for (int i = 2010; i <= DateTime.Now.Year; i++)
            {
                ListItem LI_Item = new ListItem(i.ToString(), i.ToString().Substring(2) + "-");
                ddl_Year.Items.Add(LI_Item);
            }
            ddl_Year.SelectedValue = "17-";
        }
        catch
        { }

    }
    public void BindDropDown(DataTable dt, DropDownList ddl, string Text, string Value)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = Text;
                ddl.DataValueField = Value;
                ddl.DataBind();
            }
        }
        catch
        {
        }
    }
    protected void GrdBuyerOrderManage_PageIndexChanged(object source, GridPageChangedEventArgs e)
    {

        GrdBuyerOrderManage.CurrentPageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["olddt"];
        GrdBuyerOrderManage.DataSource = dt;
        GrdBuyerOrderManage.DataBind();
    }
    public void BindAllControlLoad(int TP)
    {
        divUpdate.Visible = true;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];
            paramsToStore[0] = new SqlParameter("@Premisses", SqlDbType.NVarChar);
            paramsToStore[0].Size = 20;
            paramsToStore[0].Value = LoginCompCode.ToString();
            paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = ddl_BuyerSearch.SelectedValue;
            paramsToStore[2] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            if (ddl_StyleSearch.Text != "0")
                paramsToStore[2].Value = ddl_StyleSearch.Text;
            else
                paramsToStore[2].Value = "";

            paramsToStore[3] = new SqlParameter("@Key_NUmber", SqlDbType.NVarChar);
            paramsToStore[3].Size = 20;
            if (ddl_KeyNoSearch.Text != "0")
                paramsToStore[3].Value = ddl_KeyNoSearch.Text;
            else
                paramsToStore[3].Value = "";

            paramsToStore[4] = new SqlParameter("@Year", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = txtFDate.Text;// ddl_Year.SelectedItem.Text;

            paramsToStore[5] = new SqlParameter("@LoginUser", SqlDbType.NVarChar);
            paramsToStore[5].Size = 20;
            paramsToStore[5].Value = Session["LoginName"].ToString();

            paramsToStore[6] = new SqlParameter("@TP", SqlDbType.Int);
            paramsToStore[6].Value = TP;

            paramsToStore[7] = new SqlParameter("@TDate", SqlDbType.NVarChar);
            paramsToStore[7].Value = txtTDate.Text;

            paramsToStore[8] = new SqlParameter("@DateType", SqlDbType.NVarChar);
            paramsToStore[8].Value = ddlDateType.SelectedValue;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[sp_BindRCMData]", paramsToStore).Tables[0];

            if (dt.Rows.Count < 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('No Record Found.');", true);
                return;
            }

            GrdBuyerOrderManage.Visible = true;
            GrdBuyerOrderManage.DataSource = dt;
            ViewState["olddt"] = dt;
            GrdBuyerOrderManage.DataBind();



            GridViewExport.DataSource = dt;
            GridViewExport.DataBind();
        }
        catch
        {
        }
        divUpdate.Visible = false;
    }
    protected void btnNew_Click(object sender, EventArgs e)
    {
        //Response.Redirect("/ExportOrder/Entry/Main/BuyerOrder_Consolidate.aspx");
    }
    protected void ddl_KeyNoSearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetKeyNumber();
    }
    protected void txt_KeyNoSearch_TextChanged(object sender, EventArgs e)
    {
        GetKeyNumber();
    }
    protected void GrdBuyerOrderManage_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (ddlDateType.SelectedValue == "Shipped")
        {
            GrdBuyerOrderManage.MasterTableView.Columns[13].Visible = false;
            GrdBuyerOrderManage.MasterTableView.Columns[12].Visible = true;
            GrdBuyerOrderManage.MasterTableView.Columns[10].Visible = true;
        }
        else if (ddlDateType.SelectedValue == "FinalShipped")
        {
            GrdBuyerOrderManage.MasterTableView.Columns[13].Visible = true;
            GrdBuyerOrderManage.MasterTableView.Columns[12].Visible = false;
            GrdBuyerOrderManage.MasterTableView.Columns[10].Visible = false;
        }
        else if (ddlDateType.SelectedValue == "Unshipped")
        {
            GrdBuyerOrderManage.MasterTableView.Columns[13].Visible = false;
            GrdBuyerOrderManage.MasterTableView.Columns[12].Visible = true;
            GrdBuyerOrderManage.MasterTableView.Columns[10].Visible = true;
        }
        else
        {
            GrdBuyerOrderManage.MasterTableView.Columns[10].Visible = true;
            GrdBuyerOrderManage.MasterTableView.Columns[12].Visible = true;
            GrdBuyerOrderManage.MasterTableView.Columns[13].Visible = false;
        }

        //if (e.Item is GridHeaderItem)
        //{
        //    GridHeaderItem item = e.Item as GridHeaderItem;

        //    item["CustomerID"].Text = combo.SelectedValue;
        //}

        if (e.Item.ItemType == GridItemType.Item)
        {
            //  ((Label)e.Item.FindControl("lnkDetail")).Visible = PermissionOrderEdit ? true : false;

            LinkButton lb = (e.Item.FindControl("lnkDetail")) as LinkButton;
            ScriptManager.GetCurrent(this).RegisterAsyncPostBackControl(lb);

        }
    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {

        if (txtTPNo.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Enter Ref. No');", true);
            return;
        }

        if (Globle.ChkRMGNo(txtTPNo.Text))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Ref No. Already Exist');", true);
            return;
        }

        string str = "Sp_InsertTPBillSummary '" + txtTPNo.Text + "','" + TxtDate.Text + "','" + GetSelectedChkBox() + "'";
        string val = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString();
        GetKeyNumber();
        if (val == "1")
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Key Number Already Exist');", true);
        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Saved Successfully');", true);
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        BindAllControlLoad(1);
    }
    protected void btn_Export_Click(object sender, EventArgs e)
    {

        if (GridViewExport.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridViewExport.Visible = true;
            GridViewExport.AllowPaging = false;
            GridViewExport.HeaderRow.Style.Add("background-color", "#6B696B");
            GridViewExport.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            GridViewExport.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }
    }
}
