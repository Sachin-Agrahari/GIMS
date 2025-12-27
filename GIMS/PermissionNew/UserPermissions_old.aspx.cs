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


public partial class Permission_UserPermissions : System.Web.UI.Page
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
    private static string PremisesStr = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["UserName"] != null)
                lbl_UserName.Text = "User Name : " + Request.QueryString["UserName"].ToString();
            DataSet ds = BindData();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dd_GroupName.DataSource = ds.Tables[0];
                dd_GroupName.DataTextField = "GroupName";
                dd_GroupName.DataValueField = "GroupID";
                dd_GroupName.DataBind();
            }
            if (Request.QueryString["GroupID"].ToString() != "0")
                dd_GroupName.SelectedValue = Request.QueryString["GroupID"].ToString();

            RadGrid_Permissions.DataSource = ds.Tables[1];
            RadGrid_Permissions.DataBind();
        }
    }

    public DataSet BindData()
    {
        string str = "";

        str = "sp_SelectGroupForUserPermission '" + Convert.ToInt32(Request.QueryString["GroupID"].ToString()) + "','" + Request.QueryString["UserName"].ToString() + "'";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return ds;
    }

    public void GetPremises()
    {
        try
        {
            string str = "Select   id,'<br>'+PREMISES PREMISES,CompCode,'   ' as p from PREMISES where Work_Online='Y'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ViewState["dt_Premises"] = dt;
        }
        catch
        {
        }
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        GetCommaSepratedValues();
        try
        {
            string str = "";
            //if (Request.QueryString["GroupID"].ToString() != "0")
            //    str = "sp_InsertUserPermissions '" + Request.QueryString["UserName"] + "','" + Convert.ToInt32(Request.QueryString["GroupID"]) + "','" + PermissionIDs + "','" + Status + "','" + PremisesStr + "'";
            //else
            str = "sp_InsertUserPermissions '" + Request.QueryString["UserName"] + "','" + Convert.ToInt32(dd_GroupName.SelectedValue) + "','" + PermissionIDs + "','" + Status + "','" + PremisesStr + "'";

            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);

                string str2 = "sp_SelectGroupForUserPermission '" + Convert.ToInt32(dd_GroupName.SelectedValue) + "','" + Request.QueryString["UserName"].ToString() + "'";
                DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2);

                RadGrid_Permissions.DataSource = ds.Tables[1];
                RadGrid_Permissions.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured,  Please Try Again.');", true);
            }
            PermissionIDs = "";
            Status = "";
            PremisesStr = "";
        }
        catch
        {
            PermissionIDs = "";
            Status = "";
            PremisesStr = "";
        }
    }

    public void GetCommaSepratedValues()
    {
        try
        {
            for (int i = 0; i < RadGrid_Permissions.Items.Count; i++)
            {
                #region
                Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[i].FindControl("lbl_PermissionID");
                CheckBox chkbox_Status = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_Status");
                CheckBox chkbox_225 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_225");
                CheckBox chkbox_236 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_236");
                CheckBox chkbox_506 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_506");
                CheckBox chkbox_208 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_208");
                CheckBox chkbox_239 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_239");
                CheckBox chkbox_193 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_193");
                CheckBox chkbox_192 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_192");
                CheckBox chkbox_B34 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_B34");
                CheckBox chkbox_22 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_22");
                CheckBox chkbox_198 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_198");
                CheckBox chkbox_MAYAPURI = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_MAYAPURI");
                CheckBox chkbox_MANESAR = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_MANESAR");
                CheckBox chkbox_165 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_165");
                CheckBox chkbox_411 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_411");
                CheckBox chkbox_389 = (CheckBox)RadGrid_Permissions.Items[i].FindControl("chkbox_389");
                #endregion

                PermissionIDs = PermissionIDs + lbl_PermissionID.Text + ",";
                if (chkbox_Status.Checked == true)
                    Status = Status + "1,";
                else
                    Status = Status + "0,";

                string strPrem = " ";

                if (chkbox_225.Checked == true)
                    strPrem = strPrem + chkbox_225.Text + "/";
                if (chkbox_236.Checked == true)
                    strPrem = strPrem + chkbox_236.Text + "/";
                if (chkbox_506.Checked == true)
                    strPrem = strPrem + chkbox_506.Text + "/";
                if (chkbox_208.Checked == true)
                    strPrem = strPrem + chkbox_208.Text + "/";
                if (chkbox_239.Checked == true)
                    strPrem = strPrem + chkbox_239.Text + "/";
                if (chkbox_193.Checked == true)
                    strPrem = strPrem + chkbox_193.Text + "/";
                if (chkbox_192.Checked == true)
                    strPrem = strPrem + chkbox_192.Text + "/";
                if (chkbox_B34.Checked == true)
                    strPrem = strPrem + chkbox_B34.Text + "/";
                if (chkbox_22.Checked == true)
                    strPrem = strPrem + chkbox_22.Text + "/";
                if (chkbox_198.Checked == true)
                    strPrem = strPrem + chkbox_198.Text + "/";
                if (chkbox_MAYAPURI.Checked == true)
                    strPrem = strPrem + chkbox_MAYAPURI.Text + "/";
                if (chkbox_MANESAR.Checked == true)
                    strPrem = strPrem + chkbox_MANESAR.Text + "/";
                if (chkbox_165.Checked == true)
                    strPrem = strPrem + chkbox_165.Text + "/";
                if (chkbox_411.Checked == true)
                    strPrem = strPrem + chkbox_411.Text + "/";
                if (chkbox_389.Checked == true)
                    strPrem = strPrem + chkbox_389.Text + "/";

                strPrem = strPrem.TrimEnd('/');

                PremisesStr = PremisesStr + strPrem + ",";
            }
            PermissionIDs = PermissionIDs.TrimEnd(',');
            Status = Status.TrimEnd(',');
            PremisesStr = PremisesStr.TrimEnd(',');
        }
        catch
        {

        }
    }

    protected void dd_GroupName_SelectedIndexChanged(object sender, EventArgs e)
    {
        string str = "";
        str = "sp_SelectGroupForUserPermission '" + Convert.ToInt32(dd_GroupName.SelectedValue) + "','" + Request.QueryString["UserName"].ToString() + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        RadGrid_Permissions.DataSource = ds.Tables[1];
        RadGrid_Permissions.DataBind();

    }

    protected void RadGrid_Permissions_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {


            if (e.Item is GridDataItem)
            {
                CheckBox chkbox_225 = (CheckBox)e.Item.FindControl("chkbox_225");
                CheckBox chkbox_236 = (CheckBox)e.Item.FindControl("chkbox_236");
                CheckBox chkbox_506 = (CheckBox)e.Item.FindControl("chkbox_506");
                CheckBox chkbox_208 = (CheckBox)e.Item.FindControl("chkbox_208");
                CheckBox chkbox_239 = (CheckBox)e.Item.FindControl("chkbox_239");
                CheckBox chkbox_193 = (CheckBox)e.Item.FindControl("chkbox_193");
                CheckBox chkbox_192 = (CheckBox)e.Item.FindControl("chkbox_192");
                CheckBox chkbox_B34 = (CheckBox)e.Item.FindControl("chkbox_B34");
                CheckBox chkbox_22 = (CheckBox)e.Item.FindControl("chkbox_22");
                CheckBox chkbox_198 = (CheckBox)e.Item.FindControl("chkbox_198");
                CheckBox chkbox_MAYAPURI = (CheckBox)e.Item.FindControl("chkbox_MAYAPURI");
                CheckBox chkbox_MANESAR = (CheckBox)e.Item.FindControl("chkbox_MANESAR");
                CheckBox chkbox_165 = (CheckBox)e.Item.FindControl("chkbox_165");
                CheckBox chkbox_411 = (CheckBox)e.Item.FindControl("chkbox_411");
                CheckBox chkbox_389 = (CheckBox)e.Item.FindControl("chkbox_389");

                Label lbl_Premises = (Label)e.Item.FindControl("lbl_Premises");
                if (lbl_Premises.Text.Trim() != "")
                {
                    string[] str = lbl_Premises.Text.Trim().Split(',');

                    if (str.Contains(chkbox_225.Text))
                        chkbox_225.Checked = true;
                    if (str.Contains(chkbox_236.Text))
                        chkbox_236.Checked = true;
                    if (str.Contains(chkbox_506.Text))
                        chkbox_506.Checked = true;
                    if (str.Contains(chkbox_208.Text))
                        chkbox_208.Checked = true;
                    if (str.Contains(chkbox_239.Text))
                        chkbox_239.Checked = true;
                    if (str.Contains(chkbox_193.Text))
                        chkbox_193.Checked = true;
                    if (str.Contains(chkbox_192.Text))
                        chkbox_192.Checked = true;
                    if (str.Contains(chkbox_B34.Text))
                        chkbox_B34.Checked = true;
                    if (str.Contains(chkbox_22.Text))
                        chkbox_22.Checked = true;
                    if (str.Contains(chkbox_198.Text))
                        chkbox_198.Checked = true;
                    if (str.Contains(chkbox_MAYAPURI.Text))
                        chkbox_MAYAPURI.Checked = true;
                    if (str.Contains(chkbox_MANESAR.Text))
                        chkbox_MANESAR.Checked = true;
                    if (str.Contains(chkbox_165.Text))
                        chkbox_165.Checked = true;
                    if (str.Contains(chkbox_411.Text))
                        chkbox_411.Checked = true;
                    if (str.Contains(chkbox_389.Text))
                        chkbox_389.Checked = true;
                }
            }
        }
        catch
        {
        }
    }
}