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

public partial class TandAapproval_Controls_ProductionHourWiseViewUC : System.Web.UI.UserControl
{
    int Permission = 1;

    string OrderNumber = "";
    string Style = "";
    string Color = "";
    string BalQty = "";
    string CurrentQty = "";

    decimal sum_OrderQty = 0, sum_RecQty = 0, sum_BalQty = 0, sum_CurrentQty = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                string str1 = string.Empty;

               // str1 = "select   COMPANY.COMPANY,COMPANY.ADDRESS1 from export_order inner join Company  on  Company.CompCode=export_order.CompCode where Company.CompCode='" + Request.QueryString["Premises"].ToString() + "' ";
                str1 = "Select C.Company, p.Address1 From Premises P inner Join Company    C  On p.CompanyID=  C.ID Where P.ComPCode = '" + Request.QueryString["Premises"].ToString() + "'";
                DataTable dtCompany = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];


                lbl_CompanyName.Text = dtCompany.Rows[0]["COMPANY"].ToString();
                lbl_Address.Text = dtCompany.Rows[0]["ADDRESS1"].ToString();
            }
            catch
            {
            }
            //string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and PageText = 'Menu2'";
            //string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');

            //if (ret_str.Contains("All"))
            //    btn_Save.Visible = true;
            //else if (ret_str.Contains("View"))
            //    btn_Save.Visible = false;
            //else
            //    btn_Save.Visible = false;

            try
            {
                lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
                if (Request.QueryString["Hour"].ToString() == "0")
                    lbl_Hourno.Text = "H1,H2,.....H12";
                else
                    lbl_Hourno.Text = "H" + Request.QueryString["Hour"].ToString();
                lbl_Date.Text = Request.QueryString["Date"].ToString();     

                lbl_Permises.Text = Request.QueryString["Premises"].ToString();

            }
            catch
            {
            }
        }

    }

    public void BindGrid()
    {
        Label lbl_Date = (Label)this.Parent.FindControl("lbl_Date");
        Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
        DataTable dt = new DataTable();
        try
        {

          
            SqlParameter[] paramsToStore = new SqlParameter[5];

            if (Request.QueryString["Premises"] != null)
            {
                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
                paramsToStore[1].Size = 100;
                paramsToStore[1].Value = Request.QueryString["Date"].ToString();
                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
                paramsToStore[2].Value = Convert.ToInt32(5);
                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.NVarChar);
                paramsToStore[4].Value = Request.QueryString["Hour"].ToString();

                Panal_Header.Visible = true;
                panel_Head.Visible = true;
                gv_ProdHourEntry.Columns[0].Visible = false;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProd", paramsToStore).Tables[0];

            }
            else
            {
                RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
                TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
                RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");



                lbl_Date.Visible = false;
                lbl_Dept.Visible = false;

                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = ddlPremises.SelectedValue;
                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
                paramsToStore[1].Size = 100;
                paramsToStore[1].Value = txtDate.Text;
                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
                paramsToStore[2].Value = Convert.ToInt32(5);
                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = "";
                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.NVarChar);
                paramsToStore[4].Value = "";

                Panal_Header.Visible = false;
                panel_Head.Visible = false;
                ImageButton1.Visible = false;

                lbl_Date.Text = txtDate.Text;
                lbl_Permises.Text = ddlPremises.SelectedValue;
                gv_ProdHourEntry.Width = 1000;
                if (ddlPremises.SelectedValue == "All")
                    gv_ProdHourEntry.Columns[0].Visible = true;
                else
                    gv_ProdHourEntry.Columns[0].Visible = false;

                gv_ProdHourEntry.Columns[1].Visible = false;
                lbl_Address.Visible = false;
                lbl_CompanyName.Visible = false;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdForGraph", paramsToStore).Tables[0];

            }
            ViewState["dt"] = dt;
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();

            GridHeaderItem HeaderItem = (GridHeaderItem)gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0];
            Label lblHeader = (Label)HeaderItem.FindControl("lblHeader");
            lblHeader.Text = "As on " + lbl_Date.Text;

        }
        catch
        {
        }
    }

    public void DirectBindGrid(string Depart)
    {

        Label lbl_Date = (Label)this.Parent.FindControl("lbl_Date");
        Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[5];

            if (Request.QueryString["Premises"] != null)
            {
                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
                paramsToStore[1].Size = 100;
                paramsToStore[1].Value = Request.QueryString["Date"].ToString();
                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
                paramsToStore[2].Value = Convert.ToInt32(5);
                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.NVarChar);
                paramsToStore[4].Value = Request.QueryString["Hour"].ToString();

                Panal_Header.Visible = true;
                panel_Head.Visible = true;
                gv_ProdHourEntry.Columns[0].Visible = false;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProd", paramsToStore).Tables[0];

            }
            else
            {
                RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
                TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
                RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");



                lbl_Date.Visible = false;
                lbl_Dept.Visible = false;

                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                paramsToStore[0].Size = 500;
                paramsToStore[0].Value = ddlPremises.SelectedValue;
                paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
                paramsToStore[1].Size = 100;
                paramsToStore[1].Value = txtDate.Text;
                paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
                paramsToStore[2].Value = Convert.ToInt32(Depart);
                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
                paramsToStore[3].Size = 100;
                paramsToStore[3].Value = "";
                paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.NVarChar);
                paramsToStore[4].Value = "";

                Panal_Header.Visible = false;
                panel_Head.Visible = false;
                ImageButton1.Visible = false;

                lbl_Date.Text = txtDate.Text;
                lbl_Permises.Text = ddlPremises.SelectedValue;
                gv_ProdHourEntry.Width = 1000;
                if (ddlPremises.SelectedValue == "All")
                    gv_ProdHourEntry.Columns[0].Visible = true;
                else
                    gv_ProdHourEntry.Columns[0].Visible = false;

                gv_ProdHourEntry.Columns[1].Visible = false;
                lbl_Address.Visible = false;
                lbl_CompanyName.Visible = false;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdForGraph", paramsToStore).Tables[0];

            }
            ViewState["dt"] = dt;
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();
            GridHeaderItem HeaderItem = (GridHeaderItem)gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0];
            Label lblHeader = (Label)HeaderItem.FindControl("lblHeader");

            lblHeader.Text = "As on " + lbl_Date.Text;
        }
        catch
        {
        }
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        Insert();
    }

    public void GetCommaSepratedData()
    {
        try
        {
            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                TextBox txt_CurrentQty = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty");
                if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
                {
                    Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                    Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                    Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                    Label lbl_OrderQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderQty");
                    Label lbl_PlanQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PlanQty");
                    Label lbl_RecQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_RecQty");
                    Label lbl_BalQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_BalQty");


                    OrderNumber = OrderNumber + lbl_OrderNo.Text + ",";
                    Style = Style + lbl_StyleID.Text + ",";
                    Color = Color + lbl_ColorID.Text + ",";
                    BalQty = BalQty + lbl_BalQty.Text + ",";
                    CurrentQty = CurrentQty + txt_CurrentQty.Text + ",";
                }

            }
            OrderNumber = OrderNumber.TrimEnd(',');
            Style = Style.TrimEnd(',');
            Color = Color.TrimEnd(',');
            BalQty = BalQty.TrimEnd(',');
            CurrentQty = CurrentQty.TrimEnd(',');

        }
        catch
        {
        }
    }

    public void Insert()
    {
        GetCommaSepratedData();
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[13];

            paramsToStore[0] = new SqlParameter("@OrderNo", SqlDbType.NVarChar);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = OrderNumber;
            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = Style;
            paramsToStore[2] = new SqlParameter("@Color", SqlDbType.VarChar);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = Color;
            paramsToStore[3] = new SqlParameter("@BalQty", SqlDbType.VarChar);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = BalQty;
            paramsToStore[4] = new SqlParameter("@CurrentQty", SqlDbType.VarChar);
            paramsToStore[4].Size = 2000;
            paramsToStore[4].Value = CurrentQty;
            paramsToStore[5] = new SqlParameter("@Dept", SqlDbType.Int);
            paramsToStore[5].Value = "0";
            paramsToStore[6] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[6].Size = 100;
            paramsToStore[6].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[7] = new SqlParameter("@HourNo", SqlDbType.NVarChar);
            paramsToStore[7].Size = 100;
            paramsToStore[7].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[8] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[8].Size = 100;
            paramsToStore[8].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[9] = new SqlParameter("@Party", SqlDbType.Int);
            paramsToStore[9].Value = "0";
            paramsToStore[10] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[10].Size = 100;
            paramsToStore[10].Value = Session["LoginName"].ToString();
            paramsToStore[11] = new SqlParameter("@CompName", SqlDbType.NVarChar);
            paramsToStore[11].Size = 100;
            paramsToStore[11].Value = Request.UserHostAddress;
            paramsToStore[12] = new SqlParameter("@OrderDate", SqlDbType.NVarChar);
            paramsToStore[12].Size = 15;
            paramsToStore[12].Value = Request.QueryString["Date"].ToString();

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd", paramsToStore);

            if (ret != 0)
            {
                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);

                string url = "ProductionWiseEntryPopup.aspx?OrderNo=" + OrderNumber + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize";
                string s = "window.open('" + url + "', 'popup_window32ippedDetails', 'width=1250,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);

                //string url = "../TandAapproval/Controls/ProductionHourWiseWithSize.aspx?Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date= " + Request.QueryString["Date"].ToString() + "  &LineNO= " + Request.QueryString["LineNO"].ToString() + " &Hour= " + Request.QueryString["Hour"].ToString() + "";
                //string s = "window.open('" + url + "', 'popup_window32ippedDetails', 'width=1300,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
            OrderNumber = "";
            Style = "";
            Color = "";
            BalQty = "";
            CurrentQty = "";
        }
        catch
        {
        }
    }

    protected void txt_CurrentQty_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox txt_CurrentQty = (TextBox)sender;
            GridDataItem gvitem = (GridDataItem)txt_CurrentQty.NamingContainer;
            Label lbl_BalQty = (Label)gvitem.FindControl("lbl_BalQty");
            if (Convert.ToInt32(txt_CurrentQty.Text) > Convert.ToInt32(lbl_BalQty.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Current Qty should be less then or equal to the Balance Qty.');", true);
                txt_CurrentQty.Text = "";
            }
        }
        catch
        {
        }
    }

    protected void gv_ProdHourEntry_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                sum_OrderQty = sum_OrderQty + Convert.ToDecimal(((Label)e.Item.FindControl("lbl_OrderQty")).Text);
                sum_RecQty = sum_RecQty + Convert.ToDecimal(((Label)e.Item.FindControl("lbl_RecQty")).Text);
                sum_BalQty = sum_BalQty + Convert.ToDecimal(((Label)e.Item.FindControl("lbl_BalQty")).Text);
                sum_CurrentQty = sum_CurrentQty + Convert.ToDecimal(((Label)e.Item.FindControl("lbl_CurrentQty")).Text);
            }
        }
        catch
        {
        }

        try
        {
            if (e.Item is GridFooterItem)
            {
                ((Label)e.Item.FindControl("lbl_TotalrderQty")).Text = Math.Round(sum_OrderQty, 0).ToString();
                ((Label)e.Item.FindControl("lbl_TotalRecQty")).Text = Math.Round(sum_RecQty).ToString();
                ((Label)e.Item.FindControl("lbl_TotalBalQty")).Text = Math.Round(sum_BalQty).ToString();
                ((Label)e.Item.FindControl("lbl_TotalCurrentQty")).Text = Math.Round(sum_CurrentQty).ToString();

                sum_OrderQty = 0; sum_RecQty = 0; sum_BalQty = 0; sum_CurrentQty = 0;
            }
        }
        catch
        {
        }
    }
}