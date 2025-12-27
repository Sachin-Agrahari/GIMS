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

public partial class Permission_issue_permission1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["LoginName"] != null) && (Session["LoginName"].ToString() == "AJAYGUPTA"))
            {
                string strSelect = "select id,login from user_right order by login";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                ddl_users.DataSource = dt;
                ddl_users.DataTextField = "login";
                ddl_users.DataValueField = "id";
                ddl_users.DataBind();
                
                //ddl_users.Items.Insert(0, new ListItem("-Select-", "0"));

                LBL_Edit.Text = "Edit User Permissions";
                //LBL_Edit.Text = "<a href='edit-permission.aspx?usrname=" + ddl_users.SelectedItem.Text + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=851,lightwindow_height=390,lightwindow_type=external'>Edit User Permissions</a>";

            }
            else
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
    }
    protected void BTN_Submit_Click(object sender, EventArgs e)
    {
        bool isusrExist=false;
        try
        {
            //string strSelectUser = "Select count(*) as usrcount from TBL_USER_Permissions_New where LOGIN_NAME= '" + ddl_users.SelectedItem.Text + "'";
            //SqlDataReader dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelectUser);
            //while (dr.Read())
            //{
            //    if (Convert.ToInt16(dr["usrcount"].ToString()) > 0)
            //    {
            //        isusrExist = true;
            //        this.Page.ClientScript.RegisterStartupScript(typeof(Permission_issue_permission1), "key", "javascript:alert('User Permissions already issued');", true);
            //    }

            //}
            //if (isusrExist == false)
            //{
                string strInsert = "";
                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'MERCHANDISING' and PageText = 'PO NUMBER UPDATION') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Merchandising/PoNumberUpdation.aspx','MERCHANDISING','PO NUMBER UPDATION','" + Convert.ToBoolean(chk1.Checked) + "',null,null)";
                int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'MERCHANDISING' and PageText = 'SMV UPDATION') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Merchandising/SMVUpdation.aspx','MERCHANDISING','SMV UPDATION','" + Convert.ToBoolean(chk2.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'MERCHANDISING' and PageText = 'PO CLOSURE APPROVAL') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Purchase/po-close-approval.aspx','MERCHANDISING','PO CLOSURE APPROVAL','" + Convert.ToBoolean(chk3.Checked) + "','" + DDL_Type3.SelectedItem.Text + "','" + DDL_item3.SelectedItem.Text + "')";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'MERCHANDISING' and PageText = 'PO DATE REVISION APPROVAL') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Purchase/po-date-revision-approval.aspx','MERCHANDISING','PO DATE REVISION APPROVAL','" + Convert.ToBoolean(chk4.Checked) + "','" + DDL_Type4.SelectedItem.Text + "','" + DDL_item4.SelectedItem.Text + "')";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'MERCHANDISING' and PageText = 'PO QTY. AMMENDMENT APPROVAL') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Purchase/po-qty-amend-approval.aspx','MERCHANDISING','PO QTY. AMMENDMENT APPROVAL','" + Convert.ToBoolean(chk5.Checked) + "','" + DDL_Type5.SelectedItem.Text + "',null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'PURCHASE' and PageText = 'PURCHASE ORDER AMENDMENT') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','Purchase/PoDateRevision.aspx','PURCHASE','PURCHASE ORDER AMENDMENT','" + Convert.ToBoolean(chk6.Checked) + "','" + DDL_Type6.SelectedItem.Text + "','" + DDL_item6.SelectedItem.Text + "' )";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'PPC' and PageText = 'PCD/SMV/EFF./PROD.END.DT. APPROVAL FORM') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','PPC/combined.aspx','PPC','PCD/SMV/EFF./PROD.END.DT. APPROVAL FORM','" + Convert.ToBoolean(chk7.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'PPC' and PageText = 'CLOSE REQUISITION TO RAISE') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','PPC/close-pending-req.aspx','PPC','CLOSE REQUISITION TO RAISE','" + Convert.ToBoolean(chk8.Checked) + "','" + DDL_Type8.SelectedItem.Text + "',null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'PPC' and PageText = 'CLOSE PO TO RAISE') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','PPC/close-PO-raised.aspx','PPC','CLOSE PO TO RAISE','" + Convert.ToBoolean(chk9.Checked) + "','" + DDL_Type9.SelectedItem.Text + "',null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'TIME & ACTION UPDATION' and PageText = 'USER TNA APPROVAL') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/UsertnaApproval.aspx','TIME & ACTION UPDATION','USER TNA APPROVAL','" + Convert.ToBoolean(chk10.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'TIME & ACTION UPDATION' and PageText = 'APPROVE TNA BY MERCHANT') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/approvetnabymerchant.aspx','TIME & ACTION UPDATION','APPROVE TNA BY MERCHANT','" + Convert.ToBoolean(chk11.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'TIME & ACTION UPDATION' and PageText = 'TNA UPDATION') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/TnAupdation.aspx','TIME & ACTION UPDATION','TNA UPDATION','" + Convert.ToBoolean(chk12.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'TIME & ACTION MONITORING' and PageText = 'BUYERWISE PERFORMANCE') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/buyerwise-performance.aspx','TIME & ACTION MONITORING','BUYERWISE PERFORMANCE','" + Convert.ToBoolean(chk13.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'TIME & ACTION MONITORING' and PageText = 'MERCHANTWISE PERFORMANCE') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/MerchantWise-performance.aspx','TIME & ACTION MONITORING','MERCHANTWISE PERFORMANCE','" + Convert.ToBoolean(chk14.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);

                strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = 'PPC' and PageText = 'PURCHASE ORDER') ";
                strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','PPC/PoDateRevision.aspx','PPC','PURCHASE ORDER','" + Convert.ToBoolean(chk15.Checked) + "',null,null)";
                a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);



                //Checkbox list
                string per1 = "";
                foreach(ListItem li in CheckBoxList1.Items)
                {
                    if (li.Selected == true)
                    {
                        per1 += li.Value + ",";
                    }
                }
                per1 = per1.ToString().Trim(',');
                if (per1 != "")
                {
                    strInsert = "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/buyerwise-performance.aspx','" + per1 + "','Menu','" + Convert.ToBoolean("true") + "',null,null)";
                    a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);
                }
                else
                {
                    strInsert = "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','TandAapproval/buyerwise-performance.aspx','" + per1 + "','Menu','" + Convert.ToBoolean("False") + "',null,null)";
                    a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);
                }
                if (a > 0)
                {
                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('User Permissions Added')", true);  
                    this.Page.ClientScript.RegisterStartupScript(typeof(Permission_issue_permission1), "key", "javascript:alert('User Permissions Added');location.href='issue-permission1.aspx';", true);

                }

            }
        //}

        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void ddl_users_SelectedIndexChanged(object sender, EventArgs e)
    {
        LBL_Edit.Text = "<a href='edit-permission.aspx?usrname=" + ddl_users.SelectedItem.Text + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=851,lightwindow_height=390,lightwindow_type=external'>Edit User Permissions</a>";
    }
    protected void LBL_Edit_Click(object sender, EventArgs e)
    {
//        Response.Redirect("edit-permission.aspx?usrname=" + ddl_users.SelectedItem.Text + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=851,lightwindow_height=390,lightwindow_type=external");

        LBL_Edit.OnClientClick = "edit-permission.aspx?usrname=" + ddl_users.SelectedItem.Text + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=851,lightwindow_height=390,lightwindow_type=external";

    }
}
