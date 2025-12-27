using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
public partial class Permission_edit_permission : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["usrname"] != null)
            {
                LBL_User.Text = Request.QueryString["usrname"].ToString();
                string strSelect = "Select [ID],isnull(VIEW_PAGE,'False') as VIEW_PAGE,[FabAcc],[LocalImp],[PARENT_NODE] from [TBL_USER_Permissions_New] where LOGIN_NAME='" + Request.QueryString["usrname"].ToString() + "' order by ID";
                
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    LBL1.Text = dt.Rows[0].ItemArray[0].ToString();
                    LBL2.Text = dt.Rows[1].ItemArray[0].ToString();
                    LBL3.Text = dt.Rows[2].ItemArray[0].ToString();
                    LBL4.Text = dt.Rows[3].ItemArray[0].ToString();
                    LBL5.Text = dt.Rows[4].ItemArray[0].ToString();
                    LBL6.Text = dt.Rows[5].ItemArray[0].ToString();
                    LBL7.Text = dt.Rows[6].ItemArray[0].ToString();
                    LBL8.Text = dt.Rows[7].ItemArray[0].ToString();
                    LBL9.Text = dt.Rows[8].ItemArray[0].ToString();
                    LBL10.Text = dt.Rows[9].ItemArray[0].ToString();
                    LBL11.Text = dt.Rows[10].ItemArray[0].ToString();
                    LBL12.Text = dt.Rows[11].ItemArray[0].ToString();
                    LBL13.Text = dt.Rows[12].ItemArray[0].ToString();
                    LBL14.Text = dt.Rows[13].ItemArray[0].ToString();
                //    LBL16.Text = dt.Rows[15].ItemArray[0].ToString();

                    lbl15.Text = dt.Rows[14].ItemArray[0].ToString();
                    if (dt.Rows[13]["PARENT_NODE"].ToString() != "")
                    {
                        string[] Menu = dt.Rows[14]["PARENT_NODE"].ToString().Split(',');
                        foreach (ListItem li in CheckBoxList1.Items)
                        {
                            if (Menu.Contains(li.Value))
                            {
                                li.Selected = true;
                            }
                        }
                    }

                    chk1.Checked = Convert.ToBoolean(dt.Rows[0].ItemArray[1].ToString());
                    chk2.Checked = Convert.ToBoolean(dt.Rows[1].ItemArray[1].ToString());
                    chk3.Checked = Convert.ToBoolean(dt.Rows[2].ItemArray[1].ToString());
                    chk4.Checked = Convert.ToBoolean(dt.Rows[3].ItemArray[1].ToString());
                    chk5.Checked = Convert.ToBoolean(dt.Rows[4].ItemArray[1].ToString());
                    chk6.Checked = Convert.ToBoolean(dt.Rows[5].ItemArray[1].ToString());
                    chk7.Checked = Convert.ToBoolean(dt.Rows[6].ItemArray[1].ToString());
                    chk8.Checked = Convert.ToBoolean(dt.Rows[7].ItemArray[1].ToString());
                    chk9.Checked = Convert.ToBoolean(dt.Rows[8].ItemArray[1].ToString());
                    chk10.Checked = Convert.ToBoolean(dt.Rows[9].ItemArray[1].ToString());
                    chk11.Checked = Convert.ToBoolean(dt.Rows[10].ItemArray[1].ToString());
                    chk12.Checked = Convert.ToBoolean(dt.Rows[11].ItemArray[1].ToString());
                    chk13.Checked = Convert.ToBoolean(dt.Rows[12].ItemArray[1].ToString());
                    chk14.Checked = Convert.ToBoolean(dt.Rows[13].ItemArray[1].ToString());
                  //  chk15.Checked = Convert.ToBoolean(dt.Rows[15].ItemArray[1].ToString());


                    DDL_Type3.SelectedValue = dt.Rows[2].ItemArray[2].ToString();
                    DDL_Type4.SelectedValue = dt.Rows[3].ItemArray[2].ToString();
                    DDL_Type5.SelectedValue = dt.Rows[4].ItemArray[2].ToString();
                    DDL_Type6.SelectedValue = dt.Rows[5].ItemArray[2].ToString();
                    DDL_Type8.SelectedValue = dt.Rows[7].ItemArray[2].ToString();
                    DDL_Type9.SelectedValue = dt.Rows[8].ItemArray[2].ToString();

                    DDL_item3.SelectedValue = dt.Rows[2].ItemArray[3].ToString();
                    DDL_item4.SelectedValue = dt.Rows[3].ItemArray[3].ToString();
                    DDL_item6.SelectedValue = dt.Rows[5].ItemArray[3].ToString();

                }
                else
                {
                    this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('No Permissions issued to this user');", true);
                }
            }
            else
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        
    }

    protected void lnk1_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk1.Checked).ToString()) + "' WHERE id=" + LBL1.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString ()+"'", true);
           // Response.Redirect("edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString () + "");
        }
    }

    protected void lnk2_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk2.Checked).ToString()) + "' WHERE id=" + LBL2.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
           
        }
    }

    protected void lnk3_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk3.Checked).ToString()) + "' ,[FabAcc] ='" + DDL_Type3.SelectedItem.Text + "'  ,[LocalImp] ='" + DDL_item3.SelectedItem.Text + "' WHERE id=" + LBL3.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }

    protected void lnk4_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk4.Checked).ToString()) + "' ,[FabAcc] = '" + DDL_Type4.SelectedItem.Text + "' ,[LocalImp] ='" + DDL_item4.SelectedItem.Text + "' WHERE id=" + LBL4.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk5_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk5.Checked).ToString()) + "' ,[FabAcc] ='" + DDL_Type5.SelectedItem.Text + "'   WHERE id=" + LBL5.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk6_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk6.Checked).ToString()) + "' ,[FabAcc] ='" + DDL_Type6.SelectedItem.Text + "'  ,[LocalImp] ='" + DDL_item6.SelectedItem.Text + "'  WHERE id=" + LBL6.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk7_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk7.Checked).ToString()) + "' WHERE id=" + LBL7.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk8_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk8.Checked).ToString()) + "' ,[FabAcc] = '" + DDL_Type8.SelectedItem.Text + "'  WHERE id=" + LBL8.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk9_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk9.Checked).ToString()) + "' ,[FabAcc] = '" + DDL_Type9.SelectedItem.Text + "'  WHERE id=" + LBL9.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk10_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk10.Checked).ToString()) + "'  WHERE id=" + LBL10.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk11_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] = '" + Convert.ToBoolean((chk11.Checked).ToString()) + "'  WHERE id=" + LBL11.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk12_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk12.Checked).ToString()) + "'  WHERE id=" + LBL12.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk13_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk13.Checked).ToString()) + "'  WHERE id=" + LBL13.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }
    protected void lnk14_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk14.Checked).ToString()) + "'  WHERE id=" + LBL14.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }

    protected void lnk16_Click(object sender, EventArgs e)
    {
        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((chk15.Checked).ToString()) + "'  WHERE id=" + LBL16.Text + "";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }

    protected void lnk15_Click(object sender, EventArgs e)
    {
        //Checkbox list
        string per1 = "";
        int a = 0;
        bool vpage = false;
        foreach (ListItem li in CheckBoxList1.Items)
        {
            if (li.Selected == true)
            {
                per1 += li.Value + ",";
                vpage = true;
            }
        }
        per1 = per1.ToString().Trim(',');
       
        //strInsert = "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TIME & ACTION MENU','Menu','" + per1 + "','" + Convert.ToBoolean("true") + "',null,null)";
        //a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

        string strUpdate = "UPDATE [TBL_USER_Permissions_New] SET [PARENT_NODE] ='" + per1 + "',VIEW_PAGE='"+ vpage +"'  WHERE id=" + lbl15.Text + "";
        a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUpdate);
       


        
        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_edit_permission), "key", "javascript:alert('Permission  Updated Successfully');location.href='edit-permission.aspx?usrname=" + Request.QueryString["usrname"].ToString() + "'", true);
        }
    }

}
