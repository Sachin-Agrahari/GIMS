using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;


public partial class ExportOrder_UpDation_FOBUpdation_FOBUpdation : System.Web.UI.UserControl
{
    public static string Compcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Compcode = Session["CookieConnection"].ToString();
            BindGrid();
        }
    }
    public void BindGrid()
    {
        string str = string.Empty;
        str = "[SP_OLFOB_Updation] '" + Compcode + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        GVFOBUpdattion.DataSource = dt;
        ViewState["Datatable"] = dt;
        GVFOBUpdattion.DataBind();



    }
    protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {
        try
        {
            int ret = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GVFOBUpdattion.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                RadTextBox TB_EDP_WISE_RATE = (RadTextBox)rw.FindControl("TB_EDP_WISE_RATE");
                DropDownList ddlApprox = (DropDownList)rw.FindControl("ddlApprox");
                Label lblEDPNO = (Label)rw.FindControl("lblEDPNO");
                Label lblKEY_NUMBER = (Label)rw.FindControl("lblKEY_NUMBER");
                if (_chkSelect.Checked)
                {
                    string str = string.Empty;
                    str = "[SP_OL_FOBUPdate] '" + lblKEY_NUMBER.Text + "','" + lblEDPNO.Text + "'," + TB_EDP_WISE_RATE.Text + ",'" + ddlApprox.SelectedValue + "'";
                    ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
                }
            }
            if (ret > 0)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record updated successfully.');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert(Some Error Occur please try again!.');", true);
            }
        }
        catch
        {

        }

    }
    protected void GVFOBUpdattion_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GVFOBUpdattion.DataSource = (DataTable)ViewState["Datatable"];

    }
    protected void GVFOBUpdattion_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if ((e.Item.FindControl("ddlApprox") != null) && (e.Item.FindControl("lblApprox") != null))
        {
            DropDownList _ddlStatus = e.Item.FindControl("ddlApprox") as DropDownList;
            Label _lblApprox = e.Item.FindControl("lblApprox") as Label;
            if (_lblApprox.Text != "")
            {
                _ddlStatus.Items.FindByValue(_lblApprox.Text).Selected = true;
            }
        }


    }
    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);

        ClientScriptManager objScript = Page.ClientScript;
        if (GVFOBUpdattion.MasterTableView.Items.Count > 0)
        { }
    }
    #region GetSelected BuyerMax Rate
    public decimal getBuyerMaxRate(string BuyerID, string Compcode)
    {
       

        DataTable dt = new DataTable();

        SqlParameter[] paramsToStore = new SqlParameter[2];

        paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
        paramsToStore[0].Size = 15;
        paramsToStore[0].Value = BuyerID;

        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 15;
        paramsToStore[1].Value = "GG236";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_CheckBuyerOrderQty", paramsToStore).Tables[0];      
        return (Convert.ToDecimal(dt.Rows[0]["Ord_rate"].ToString()));
     


    }
    #endregion
    protected void TB_EDP_WISE_RATE_TextChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal MaxRAte = 0;

            RadTextBox TB_EDP_WISE_RATE = (RadTextBox)sender;
            GridDataItem gvItem = (GridDataItem)TB_EDP_WISE_RATE.NamingContainer;
            CheckBox CHK_Select = (CheckBox)gvItem.FindControl("CHK_Select");
            Label lblBuyer = (Label)gvItem.FindControl("lblBuyer");
            HiddenField HBuyerID = (HiddenField)gvItem.FindControl("HBuyerID");       

         
            MaxRAte = getBuyerMaxRate(HBuyerID.Value, Compcode);

            if (Convert.ToDecimal(TB_EDP_WISE_RATE.Text) > MaxRAte)
            {
               
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Maximum Rate of Existing Orders is " + MaxRAte + ".');", true);
            }
            CHK_Select.Checked = true;
        }
        catch { }
    }
}