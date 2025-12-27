using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using AjaxControlToolkit;
//using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

public partial class Permission_GroupPermissions : System.Web.UI.Page
{
    private DataTable dtTable
    {
        get
        {
            return (DataTable)ViewState["dtTable"];
        }
        set
        {
            ViewState["dtTable"] = value;
        }
    }

    private static string PermissionIDs = "";
    private static string Status = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["GroupName"] != null)
                lbl_GroupName.Text = "Group Name : " + Request.QueryString["GroupName"].ToString();
            DataSet ds = BindData();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dd_PageName.DataSource = ds.Tables[0];
                dd_PageName.DataTextField = "PageName";
                dd_PageName.DataValueField = "PageID";
                dd_PageName.DataBind();
            }
            if (dd_PageName.SelectedValue == "0")
            {
                RadGrid_Permissions.Columns[1].Visible = true;
                RadGrid_Permissions.DataSource = ds.Tables[1];
            }
            else
            {
                RadGrid_Permissions.Columns[1].Visible = false;
                RadGrid_Permissions.DataSource = ds.Tables[1].Select("PageID=" + dd_PageName.SelectedValue + "");
            }
            RadGrid_Permissions.DataBind();
        }
    }

    public DataSet BindData()
    {
        string str = "sp_SelectGroupPermissions '" + Convert.ToInt32(Request.QueryString["GroupID"]) + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ds;
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        GetCommaSepratedValues();
        try
        {
            string str = "sp_InsertGroupPermissions '" + Convert.ToInt32(Request.QueryString["GroupID"]) + "','" + PermissionIDs + "','" + Status + "'";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                DataSet ds = BindData();
                if (dd_PageName.SelectedValue == "0")
                {
                    RadGrid_Permissions.Columns[1].Visible = true;
                    RadGrid_Permissions.DataSource = ds.Tables[1];
                }
                else
                {
                    RadGrid_Permissions.Columns[1].Visible = false;
                    RadGrid_Permissions.DataSource = ds.Tables[1].Select("PageID=" + dd_PageName.SelectedValue + "");
                }
                RadGrid_Permissions.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured,  Please Try Again.');", true);
            }
            PermissionIDs = "";
            Status = "";
        }
        catch
        {
            PermissionIDs = "";
            Status = "";
        }
    }

    public void GetCommaSepratedValues()
    {
        try
        {
            for (int i = 0; i < RadGrid_Permissions.Items.Count; i++)
            {
                Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[i].FindControl("lbl_PermissionID");
                CheckBox chkbox_Status = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_Status");

                PermissionIDs = PermissionIDs + lbl_PermissionID.Text + ",";
                if (chkbox_Status.Checked == true)
                    Status = Status + "1,";
                else
                    Status = Status + "0,";
            }
            PermissionIDs = PermissionIDs.TrimEnd(',');
            Status = Status.TrimEnd(',');
        }
        catch
        {

        }
    }

    protected void dd_PageName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds = BindData();         
        if (dd_PageName.SelectedValue == "0")
        {
            RadGrid_Permissions.Columns[1].Visible = true;
            RadGrid_Permissions.DataSource = ds.Tables[1];
        }
        else
        {
            RadGrid_Permissions.Columns[1].Visible = false;
            RadGrid_Permissions.DataSource = ds.Tables[1].Select("PageID=" + dd_PageName.SelectedValue + "");
        }
        RadGrid_Permissions.DataBind();
    }
}