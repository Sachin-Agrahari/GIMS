using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_Controls_OrderBreakUpUC : System.Web.UI.UserControl
{
    #region Global Variable
    string EDP_Number = "";
    string ExtraPer = "";
    #endregion
    #region Bind Header
    BuyerOrder buyer_order = new BuyerOrder();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

        }
    }

    #endregion
    #region BindGrid
    public void BindGrid(string Key_Number)
    {

        BuyerOrderHeader1.BindHeader(Key_Number);
        ViewState["KeyNUmber"] = Key_Number;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[1];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = Key_Number;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderBreakupDetail", paramsToStore).Tables[0];

            RadGrid_OrderBreakup.DataSource = dt;
            RadGrid_OrderBreakup.DataBind();
            SetVisiBilityAtShipped(dt);
            //for (int i = 0; i < RadGrid_OrderBreakup.Items.Count; i++)
            //{
            //    TextBox txt_Extra = (TextBox)RadGrid_OrderBreakup.Items[i].FindControl("txt_Extra");
            //    txt_Extra.Text = dt.Rows[i]["ExtraPer"].ToString();
            //}
            try
            {
                Session["Total"] = dt.Compute("SUM(Qty)", "").ToString();
            }
            catch
            {
            }
        }
        catch
        {
        }
    }
    #endregion
    #region Update
    protected void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {
          // string IsAllowed = "Yes";

            //for (int i = 0; i < RadGrid_OrderBreakup.Items.Count; i++)
            //{
            //    TextBox txt_Extra = (TextBox)RadGrid_OrderBreakup.Items[i].FindControl("txt_Extra");
            //    if (Session["LoginName"].ToString().Trim().ToUpper() != "ADMIN".ToUpper() && Convert.ToInt32(txt_Extra.Text) > 3)
            //    {
            //        IsAllowed = "No";
            //        break;
            //    }
            //}
            //if (IsAllowed == "Yes")
            //{
                GetCommaSepratedData();

                SqlParameter[] paramsToStore = new SqlParameter[5];

                paramsToStore[0] = new SqlParameter("@ExtraPer", SqlDbType.NVarChar);
                paramsToStore[0].Size = 2000;
                paramsToStore[0].Value = ExtraPer;
                paramsToStore[1] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                paramsToStore[1].Size = 15;
                paramsToStore[1].Value = ViewState["KeyNUmber"].ToString();
                paramsToStore[2] = new SqlParameter("@EDP_Number", SqlDbType.NVarChar);
                paramsToStore[2].Size = 2000;
                paramsToStore[2].Value = EDP_Number;

                paramsToStore[3] = new SqlParameter("@SUserName", SqlDbType.NVarChar);
                paramsToStore[3].Size = 2000;
                paramsToStore[3].Value = Session["LoginName"].ToString();

                paramsToStore[4] = new SqlParameter("@ComputrName", SqlDbType.NVarChar);
                paramsToStore[4].Size = 2000;
                paramsToStore[4].Value = Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString();


                int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateOrderBreakUpDetails", paramsToStore);

                if (ret != 0)
                {
                    try
                    {
                        int re2t = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_AutoEDPSizeBreakupWithRation '" + ViewState["KeyNUmber"].ToString() + "'");
                    }
                    catch { }
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "AlertRedirect", "<script>alert('Data Updated Successfully.');window.parent.location.href='../BuyerOrder_consolidate.aspx?Key_Number=" + ViewState["KeyNUmber"].ToString() + "'</script>", false);


                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Some Error Occured,Please Try Again.');", true);
                }
                EDP_Number = "";
                ExtraPer = "";
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('You Are Not Allowed to Enter Extra % greatter then 3.');", true);
            //}
        }
        catch
        {
            EDP_Number = "";
            ExtraPer = "";
        }
    }
    #endregion
    #region Select edp_Number and extra % Comma seprated
    public void GetCommaSepratedData()
    {
        try
        {
            for (int i = 0; i < RadGrid_OrderBreakup.Items.Count; i++)
            {

                Label lbl_EDPNo = (Label)RadGrid_OrderBreakup.Items[i].FindControl("lbl_EDPNo");
                TextBox txt_Extra = (TextBox)RadGrid_OrderBreakup.Items[i].FindControl("txt_Extra");

                if (txt_Extra.Text != "0" && txt_Extra.Text.Trim() != "" && txt_Extra.Enabled == true)
                {
                    EDP_Number = EDP_Number + lbl_EDPNo.Text + ',';
                    ExtraPer = ExtraPer + txt_Extra.Text + ',';
                }
            }
            EDP_Number = EDP_Number.TrimEnd(',');
            ExtraPer = ExtraPer.TrimEnd(',');
        }
        catch
        {
        }
    }
    #endregion
    #region ItemDataBound 
    protected void RadGrid_OrderBreakup_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            TextBox txt_Extra = (TextBox)e.Item.FindControl("txt_Extra");
            try
            {
                HiddenField HExtraper = (HiddenField)e.Item.FindControl("HExtraper");
                txt_Extra.Text = HExtraper.Value;
            }
            catch
            {
            }
            try
            {
                Label lbl_Shipped_Status = (Label)e.Item.FindControl("lbl_Shipped_Status");
                if (lbl_Shipped_Status.Text.Trim().ToUpper() == "SHIPPED" || lbl_Shipped_Status.Text.Trim().ToUpper() == "SHORT SHIPPED" || lbl_Shipped_Status.Text.Trim().ToUpper() == "CANCELLED")
                {
                    txt_Extra.Enabled = false;
                }
                else
                {
                    txt_Extra.Enabled = true;
                }
            }
            catch
            {
            }

        }


    }
    #endregion
    #region Set Buttons Visibility
    public void SetVisiBilityAtShipped(DataTable dttt)
    {

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }
        Boolean checkBOMPremises = buyer_order.CheckOtherPagePremises(ViewState["KeyNUmber"].ToString(), Session["CookieConnection"].ToString());

        Boolean ret = buyer_order.KeyNoStatus(ViewState["KeyNUmber"].ToString(), "");
         if (ret == false)
         {
             btn_Update.Visible = true;
         }
         else if (ret == true)
         {
              btn_Update.Visible = false;
         }

        //if (dttt.Rows[0]["Shipp_Status"].ToString().ToUpper().Trim() == "Shipped".ToUpper().Trim() || dttt.Rows[0]["Shipp_Status"].ToString().ToUpper().Trim() == "short shipped".ToUpper().Trim() || dttt.Rows[0]["Shipp_Status"].ToString().ToUpper().Trim() == "Cancelled".ToUpper().Trim())
        //{
        //    btn_Update.Visible = false;
        //}
        else
        {
            if (checkBOMPremises == true)
            {
                btn_Update.Visible = true;
            }
            else
            {
                btn_Update.Visible = false;
            }
        }

    }
    #endregion
}