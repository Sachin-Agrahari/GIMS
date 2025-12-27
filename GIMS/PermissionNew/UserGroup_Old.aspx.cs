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

public partial class Permission_UserGroup : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            DataTable dt = BindData();
            RadGrid_User.DataSource = dt;
            RadGrid_User.DataBind();
          
        }
    }

    public DataTable BindData()
    {
        string str = "sp_SelectUserGroup";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dt;
    }

    protected void lnkbtn_AddPermissions_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtn_AddPermissions = (LinkButton)sender;
            GridDataItem RadItem = (GridDataItem)lnkbtn_AddPermissions.NamingContainer;
            Label lbl_UserName = (Label)RadItem.FindControl("lbl_UserName");
            Label lbl_GroupID = (Label)RadItem.FindControl("lbl_GroupID");

            string url = "UserPermissions.aspx?UserName=" + lbl_UserName.Text + "&GroupID=" + lbl_GroupID.Text + "";
            string s = "window.open('" + url + "', 'Popup', 'width=1350,height=600,left=25,top=100,resizable=0,scrollbars=0,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }

    protected void RadGrid_User_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        DataTable dt = BindData();
        RadGrid_User.DataSource = dt;
        
    }
}