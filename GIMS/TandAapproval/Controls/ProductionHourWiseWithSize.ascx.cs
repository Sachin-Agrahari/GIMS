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

public partial class TandAapproval_Controls_ProductionHourWiseWithSize : System.Web.UI.UserControl
{
   // int Permission = 1;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and PageText = 'ACTUAL v/s PLANNED' ";
                string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');

                if (ret_str.Contains("All"))
                    btn_Save.Visible = true;
                else if (ret_str.Contains("View"))
                    btn_Save.Visible = false;
                else
                    btn_Save.Visible = false;



                lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
                lbl_Hourno.Text = "H" + Request.QueryString["Hour"].ToString();
            }
            catch
            {
            }
        }
    }

    public void BindGrid()
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("@ComoCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString().Trim();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString().Trim();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
            paramsToStore[2].Value = "5";
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString().Trim();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString().Trim();
            paramsToStore[5] = new SqlParameter("@OrderNo", SqlDbType.NVarChar);
            paramsToStore[5].Size = 300;
            paramsToStore[5].Value = Request.QueryString["OrderNo"].ToString().Trim();

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdWithSize", paramsToStore).Tables[0];
            ViewState["dt"] = dt;
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();
        }
        catch
        {
        }
    }

    protected void gv_ProdHourEntry_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                int i = e.Item.ItemIndex;


                //GridDataItem dataItem = (GridDataItem)e.Item;

                //dataItem["Style"].RowSpan = 2;



                //((TextBox)e.Item.FindControl("txt_CurrentQty1")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s1"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty2")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s2"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty3")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s3"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty4")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s4"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty5")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s5"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty6")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s6"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty7")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s7"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty8")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s8"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty9")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s9"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty10")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s10"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty11")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s11"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty12")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s12"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty13")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s13"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty14")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s14"].ToString();
                //((TextBox)e.Item.FindControl("txt_CurrentQty15")).Text = ((DataTable)ViewState["dt"]).Rows[i]["CurrentQty_s15"].ToString();
            }
        }
        catch
        {
        }
    }

    public void Insert()
    {
        int ret = 0;
        try
        {
            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");

                try
                {
                    SqlParameter[] paramsToStore = new SqlParameter[22];

                    paramsToStore[0] = new SqlParameter("@OrderNo", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = lbl_OrderNo.Text;
                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.Int);
                    paramsToStore[1].Value = lbl_StyleID.Text;
                    paramsToStore[2] = new SqlParameter("@Color", SqlDbType.Int);
                    paramsToStore[2].Value = lbl_ColorID.Text;
                    paramsToStore[3] = new SqlParameter("@s1", SqlDbType.Int);
                    paramsToStore[3].Value = txt_CurrentQty1.Text;
                    paramsToStore[4] = new SqlParameter("@s2", SqlDbType.Int);
                    paramsToStore[4].Value = txt_CurrentQty2.Text;
                    paramsToStore[5] = new SqlParameter("@s3", SqlDbType.Int);
                    paramsToStore[5].Value = txt_CurrentQty3.Text;
                    paramsToStore[6] = new SqlParameter("@s4", SqlDbType.Int);
                    paramsToStore[6].Value = txt_CurrentQty4.Text;
                    paramsToStore[7] = new SqlParameter("@s5", SqlDbType.Int);
                    paramsToStore[7].Value = txt_CurrentQty5.Text;
                    paramsToStore[8] = new SqlParameter("@s6", SqlDbType.Int);
                    paramsToStore[8].Value = txt_CurrentQty6.Text;
                    paramsToStore[9] = new SqlParameter("@s7", SqlDbType.Int);
                    paramsToStore[9].Value = txt_CurrentQty7.Text;
                    paramsToStore[10] = new SqlParameter("@s8", SqlDbType.Int);
                    paramsToStore[10].Value = txt_CurrentQty8.Text;
                    paramsToStore[11] = new SqlParameter("@s9", SqlDbType.Int);
                    paramsToStore[11].Value = txt_CurrentQty9.Text;
                    paramsToStore[12] = new SqlParameter("@s10", SqlDbType.Int);
                    paramsToStore[12].Value = txt_CurrentQty10.Text;
                    paramsToStore[13] = new SqlParameter("@s11", SqlDbType.Int);
                    paramsToStore[13].Value = txt_CurrentQty11.Text;
                    paramsToStore[14] = new SqlParameter("@s12", SqlDbType.Int);
                    paramsToStore[14].Value = txt_CurrentQty12.Text;
                    paramsToStore[15] = new SqlParameter("@s13", SqlDbType.Int);
                    paramsToStore[15].Value = txt_CurrentQty13.Text;
                    paramsToStore[16] = new SqlParameter("@s14", SqlDbType.Int);
                    paramsToStore[16].Value = txt_CurrentQty14.Text;
                    paramsToStore[17] = new SqlParameter("@s15", SqlDbType.Int);
                    paramsToStore[17].Value = txt_CurrentQty15.Text;

                    paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[18].Size = 50;
                    paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();
                    paramsToStore[19] = new SqlParameter("@Premises", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();
                    paramsToStore[20] = new SqlParameter("@LineNO", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 10;
                    paramsToStore[20].Value = Request.QueryString["LineNO"].ToString().Trim();
                    paramsToStore[21] = new SqlParameter("@Hour", SqlDbType.Int);
                    paramsToStore[21].Value = Request.QueryString["Hour"].ToString().Trim();

                    int ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size", paramsToStore);

                    ret = ret + ret2;
                }
                catch
                {
                }
            }
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            }
        }
        catch
        {
        }
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        Insert();
    }

    protected void gv_ProdHourEntry_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");


        }
    }
}