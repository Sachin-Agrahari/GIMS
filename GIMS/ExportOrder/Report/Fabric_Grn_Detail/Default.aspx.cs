using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Telerik.Web.UI;

public partial class Purchase_Entry_RequsitionDetail_Default : System.Web.UI.Page
{
    public static string LoginCompCode = "";
    public static string LoginName = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                ViewState["txt_Buyer"] = string.Empty;
                ViewState["txt_Style"] = string.Empty;
                ViewState["txt_Item"] = string.Empty;
                ViewState["txt_Print"] = string.Empty;
                ViewState["txt_Color"] = string.Empty;

                LoginCompCode = Session["CookieConnection"].ToString();
                LoginName = Session["LoginName"].ToString();
                //getPermissions();
                BindGrid();
            }
            else
                Response.Redirect("../Default.aspx");
        }
    }

    private void getPermissions()
    {
        DataTable dt = CommonFunction.GetAuthority(LoginName, Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if ((Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString()) == false) || (dt.Rows[0].ItemArray[0].ToString() == ""))
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }

    private void BindGrid()
    {
        try
        {
            string str = "sp_SelectRequsitionDetail_Fab '" + LoginCompCode + "','" + ViewState["txt_Buyer"].ToString().Trim() + "','" + ViewState["txt_Style"].ToString().Trim() + "','" + ViewState["txt_Item"].ToString().Trim() + "','" + ViewState["txt_Print"].ToString().Trim() + "','" + ViewState["txt_Color"].ToString().Trim() + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ViewState["dt"] = dt;

            gv_ReqDetail.DataSource = dt;
            gv_ReqDetail.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void gv_ReqDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        try
        {
            string str = "sp_SelectRequsitionDetail_Fab '" + LoginCompCode + "','" + ViewState["txt_Buyer"].ToString().Trim() + "','" + ViewState["txt_Style"].ToString().Trim() + "','" + ViewState["txt_Item"].ToString().Trim() + "','" + ViewState["txt_Print"].ToString().Trim() + "','" + ViewState["txt_Color"].ToString().Trim() + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            gv_ReqDetail.DataSource = dt;
        }
        catch
        { }
    }

    protected void gv_ReqDetail_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "ShowRadWinndow")
            {
                if (e.Item is GridDataItem)
                {
                    int rowindex = e.Item.ItemIndex;
                    string Buyer = ((Label)e.Item.FindControl("lbl_Buyer")).Text;
                    string Item = ((Label)e.Item.FindControl("lbl_Item")).Text;
                    string Style = ((Label)e.Item.FindControl("lbl_Style")).Text;
                    string Process = ((Label)e.Item.FindControl("lbl_Process")).Text;

                    Session["Buyer"] = Buyer;
                    Session["Item"] = Item;
                    Session["Style"] = Style;
                    Session["Process"] = Process;
                    Session["Mode"] = e.CommandArgument;
                    RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
                }
            }
        }
        catch
        {
        }
    }

    protected void btn_Refress_Click(object sender, EventArgs e)
    {
        ViewState["txt_Buyer"] = string.Empty;
        ViewState["txt_Style"] = string.Empty;
        ViewState["txt_Item"] = string.Empty;
        ViewState["txt_Print"] = string.Empty;
        ViewState["txt_Color"] = string.Empty;

        BindGrid();
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn_Search = (Button)sender;
            GridCommandItem cmdItem = (GridCommandItem)btn_Search.NamingContainer;
            ViewState["txt_Buyer"] = ((TextBox)cmdItem.FindControl("txt_Buyer")).Text;
            ViewState["txt_Style"] = ((TextBox)cmdItem.FindControl("txt_Style")).Text;
            ViewState["txt_Item"] = ((TextBox)cmdItem.FindControl("txt_Item")).Text;
            ViewState["txt_Print"] = ((TextBox)cmdItem.FindControl("txt_Print")).Text;
            ViewState["txt_Color"] = ((TextBox)cmdItem.FindControl("txt_Color")).Text;
            BindGrid();
        }
        catch
        {

        }

    }

    protected void gv_ReqDetail_ItemDataBound(object sender, GridItemEventArgs e)
    {
        #region GridCommandItem
        try
        {
            if (e.Item is GridCommandItem)
            {
                try
                {
                    ((TextBox)e.Item.FindControl("txt_Buyer")).Text = ViewState["txt_Buyer"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Style")).Text = ViewState["txt_Style"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Item")).Text = ViewState["txt_Item"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Print")).Text = ViewState["txt_Print"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Color")).Text = ViewState["txt_Color"].ToString();
                }
                catch
                {
                }

            }
        }
        catch
        { }
        #endregion
    }
}