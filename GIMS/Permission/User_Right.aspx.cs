using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;

public partial class Permission_User_Right : System.Web.UI.Page
{
    #region Global Variable
    int countPremises = 0;
    string s = string.Empty;
    #endregion
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["LoginName"] != null))
            {
                BindData();
            }
            else
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
    }
    #endregion
    void BindData()
    {
        string strSelect = "select id,login from user_right  where isnull(USER_STATUS,0) = 0  order by login";
        DataTable dts = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
        ddl_users.DataSource = dts;
        ddl_users.DataTextField = "login";
        ddl_users.DataValueField = "id";
        ddl_users.DataBind();
        //  ddl_users.SelectedValue = Convert.ToString(dts.Compute("sum(id)", "login='ADMIN'"));
        ddl_users.SelectedValue = "1019";

        strSelect = "   SELECT id, View_MenuName Menu_Name FROM OL_TBLMainMenu where isnull(URL,'') <> '' and [Type] ='" + ddl_RightsType.SelectedValue + "' order by View_MenuName";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
        ddlLoginPage.DataSource = dt;
        ddlLoginPage.DataTextField = "Menu_Name";
        ddlLoginPage.DataValueField = "ID";
        ddlLoginPage.DataBind();

        //strSelect = "  Select * from ( Select 0 Id,'-Select-' Menu_name   union   Select ID,Menu_name from OL_TBLMainMenu where Parent_Id=0  )P order by case when Menu_name='-Select-' then cast(Id as varchar(20)) else Menu_name end ";
        strSelect = "Select * from ( Select '0' Id,'-Select-' Menu_name   union   Select Show+','+cast(id as varchar(5)) ,Menu_name from OL_TBLMainMenu where  [Type] ='" + ddl_RightsType.SelectedValue + "' and isnull(URL,'') =''   )P order by case when Menu_name='-Select-' then cast(Id as varchar(20)) else Menu_name end";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
        DDLParentsMenu.DataSource = dt;
        DDLParentsMenu.DataTextField = "Menu_name";
        DDLParentsMenu.DataValueField = "ID";
        DDLParentsMenu.DataBind();

        FillFormsList();
        fillPermission(ddl_users.SelectedItem.Text);
        fillPremises();
        Checkpremises();
    }

    #region Submit selected record in table
    protected void BTN_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            int ret = 0;
            string str = string.Empty;
            foreach (GridViewRow row in GVForms.Rows)
            {
                HiddenField HFID = (HiddenField)row.FindControl("HFID");
                HiddenField HUrl = (HiddenField)row.FindControl("HUrl");
                CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                DropDownList ddlAccessory = (DropDownList)row.FindControl("ddlAccessory");
                DropDownList ddlLocal = (DropDownList)row.FindControl("ddlLocal");

                if (ChkView.Checked == true)
                {
                    str = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and MenuID = '" + HFID.Value + "') ";
                    str += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],View_Page,Fabacc,Localimp,MenuID) ";
                    str += " values ('" + ddl_users.SelectedItem.Text + "',1,'" + ddlAccessory.SelectedItem.Text + "','" + ddlLocal.SelectedItem.Text + "','" + HFID.Value + "')";
                    str += " else Update TBL_USER_Permissions_New set View_Page=1  where LOGIN_NAME='" + ddl_users.SelectedItem.Text + "' and  MenuID = '" + HFID.Value + "'";

                }
                else
                {
                    str = "Update TBL_USER_Permissions_New set View_Page=0  where LOGIN_NAME='" + ddl_users.SelectedItem.Text + "' and  MenuID = '" + HFID.Value + "'";
                }

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }

            //if (ret != 0)
            //{
            this.Page.ClientScript.RegisterStartupScript(typeof(Permission_User_Right), "key", "javascript:alert('User Permissions Added');", true);
            // }
            //else
            //{
            //    this.Page.ClientScript.RegisterStartupScript(typeof(Permission_User_Right), "key", "javascript:alert('Some Error occur please try again Later);", true);
            //}

            for (int i = 0; i < ChkListPremises.Items.Count; i++)
            {
                if (ChkListPremises.Items[i].Selected == true)
                {
                    s = s + "," + "''" + ChkListPremises.Items[i].Value + "''";
                }
            }
            s = s.TrimStart(',');
            s = "'" + s + "'";
            int PremisesR = 0;
            if (ChksetPremises.Checked == true)
            {
                PremisesR = 1;
            }
            else
            {
                PremisesR = 0;
            }
            string str1 = "";

            if (ddl_RightsType.SelectedValue != "GIMS_Pending")
            {
                if (ddl_RightsType.SelectedValue == "Finance")
                    str1 = "Update User_Right Set UserGroupPremises=" + s + ",PremisesR=" + PremisesR + " where id =  '" + ddl_users.SelectedValue + "' ";
                else
                {
                    str1 = "Update User_Right Set UserGroupPremises=" + s + ",PremisesR=" + PremisesR + ",TNADefaultPageID =" + ddlLoginPage.SelectedValue + " where id =  '" + ddl_users.SelectedValue + "' ";
                }
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str1);
            }

           // string strUserPermis = "Update Ol_UserPermissions Set PremisesIDs='" + s.Replace("'", "") + "' where UserName =  '" + ddl_users.SelectedItem.Text + "' ";
          //  ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strUserPermis);

            //str = "Update User_Right Set TNADefaultPageID =" + ddlLoginPage.SelectedValue + "  where id =  '" + ddl_users.SelectedValue + "' ";
            //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            //#region CallIPAddress entry in table
            //if (TxtIPAddress.Text != "")
            //    //  GetIPAddressID(ddl_users.SelectedItem.Text, TxtIPAddress.Text);
            //#endregion


            FillFormsList();
            fillPermission(ddl_users.SelectedItem.Text);
        }
        catch { }

    }
    #endregion
    #region User Change event for apply user Permission
    protected void ddl_users_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillPermission(ddl_users.SelectedItem.Text);
        Checkpremises();

    }

    protected void ddl_RightsType_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindData();

    }
    #endregion
    #region Fill Form List
    public void FillFormsList()
    {
        try
        {
            string str = string.Empty;
            // str = "Select C.ID FID, isnull(p.Form,'') + '- ' + C.Menu_Name  Form,C.Accessory,C.LocalImp,C.URL from  (  (select * from OL_TBLMainMenu  where Parent_Id <>0 and URl is not  Null  )C   Left join  ( select id FID ,Menu_Name Form,'' Accessory,'' LocalImp,URL         from OL_TBLMainMenu  where Parent_Id=0 ) p  on P.FID =C.Parent_Id )";



            if (DDLParentsMenu.SelectedValue != "0")
            {
                str = "SELECT id FID, View_MenuName Form,Accessory,LocalImp,URL, ";
                str += " case when (select Count(*) from TBL_USER_Permissions_New T where LOGIN_NAME ='" + ddl_users.SelectedItem.Text + "' and VIEW_PAGE = 1 and T.MenuID = O.ID) >0  then 1  else 0 end PER ";
                str += " FROM OL_TBLMainMenu O where  [Type] ='" + ddl_RightsType.SelectedValue + "' and  Show +',' like '" + DDLParentsMenu.SelectedValue + ",%' ORder BY 6 ,Parent_id,Show";
            }
            else
            {
                str = "SELECT id FID, View_MenuName Form,Accessory,LocalImp,URL, ";
                str += " case when (select Count(*) from TBL_USER_Permissions_New T where LOGIN_NAME ='" + ddl_users.SelectedItem.Text + "' and VIEW_PAGE = 1 and T.MenuID = O.ID) >0  then 1  else 0 end PER ";
                str += " FROM OL_TBLMainMenu O where [Type] ='" + ddl_RightsType.SelectedValue + "' and  URL <> '' ORder BY  6 ,Parent_id,Show";
            }

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            GVForms.DataSource = dt;
            GVForms.DataBind();
        }
        catch { }


    }
    #endregion
    #region Checked Selected Permission
    public void fillPermission(string UserName)
    {
        FillFormsList();
        try
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "select View_Page,MenuId from TBL_USER_Permissions_New where LOGIN_NAME ='" + UserName + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    foreach (GridViewRow row in GVForms.Rows)
                //    {
                //        HiddenField HFID = (HiddenField)row.FindControl("HFID");
                //        CheckBox ChkView = (CheckBox)row.FindControl("ChkView");

                //        if (dt.Rows[i]["MenuId"].ToString() == HFID.Value)
                //        {
                //            if (dt.Rows[i]["View_Page"].ToString().Trim().ToUpper() == "TRUE")
                //            {
                //                ChkView.Checked = true;
                //            }
                //            else
                //            {
                //                ChkView.Checked = false;
                //            }
                //        }

                //    }
                //}

                foreach (GridViewRow row in GVForms.Rows)
                {
                    CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                    ChkView.Checked = false;
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    foreach (GridViewRow row in GVForms.Rows)
                    {
                        HiddenField HFID = (HiddenField)row.FindControl("HFID");
                        CheckBox ChkView = (CheckBox)row.FindControl("ChkView");

                        if (dt.Rows[i]["MenuId"].ToString() == HFID.Value)
                        {
                            if (dt.Rows[i]["View_Page"].ToString().Trim().ToUpper() == "TRUE")
                            {
                                ChkView.Checked = true;
                            }
                        }

                    }
                }


            }
            else
            {
                foreach (GridViewRow row in GVForms.Rows)
                {
                    CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                    ChkView.Checked = false;
                }
            }
            string strSelect = String.Empty;
            strSelect = "Select isnull(TNADefaultPageID,0),isnull(PremisesR,0) PremisesR from User_Right where Login =  '" + ddl_users.SelectedItem.Text + "' ";
            DataTable Ddt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
            if (Ddt.Rows[0][0] != DBNull.Value)
                ddlLoginPage.SelectedValue = Ddt.Rows[0][0].ToString();
        }
        catch { }
    }
    #endregion
    #region  Accessory and LocalImp Visibility itemdataBound
    protected void GVForms_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((HiddenField)e.Row.FindControl("PAcc")).Value == "1")
                {
                    DropDownList ddlAccessory = (DropDownList)e.Row.FindControl("ddlAccessory");
                    ddlAccessory.Visible = true;
                }

                if (((HiddenField)e.Row.FindControl("PLocal")).Value == "1")
                {
                    DropDownList ddlLocal = (DropDownList)e.Row.FindControl("ddlLocal");
                    ddlLocal.Visible = true;
                }

                //if (((HiddenField)e.Row.FindControl("PFilter")).Value == "1")
                //{
                //    DropDownList ddlFilter = (DropDownList)e.Row.FindControl("ddlFilter");
                //    ddlFilter.Visible = true;
                //}
            }
        }
        catch { }
    }
    #endregion
    #region Fill Premises
    private void fillPremises()
    {
        try
        {
            string strget = "select id,PREMISES , CompCode from PREMISES where Work_Online = 'Y' order by [select] desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            countPremises = dt.Rows.Count;
            ChkListPremises.DataSource = dt;
            ChkListPremises.DataValueField = "id";
            ChkListPremises.DataTextField = "Premises";
            ChkListPremises.DataBind();
        }
        catch { }

    }
    #endregion
    #region GetSelected Premises
    public void Checkpremises()
    {
        try
        {
            string str = "Select replace(UserGroupPremises,'''','') UserGroupPremises  from User_Right where Login =  '" + ddl_users.SelectedItem.Text + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["UserGroupPremises"].ToString() != "" && dt.Rows[0]["UserGroupPremises"].ToString() != null)
                {
                    ChksetPremises.Checked = true;
                    int per = dt.Rows[0]["UserGroupPremises"].ToString().Length;
                    string s = dt.Rows[0]["UserGroupPremises"].ToString();
                    string[] values = s.Split(',');


                    for (int i = 0; i < ChkListPremises.Items.Count; i++)
                    {
                        if (values.Contains(ChkListPremises.Items[i].Value) == true)
                        {
                            ChkListPremises.Items[i].Selected = true;
                        }
                        else
                        {
                            ChkListPremises.Items[i].Selected = false;
                        }
                    }

                }
                else
                {
                    ChksetPremises.Checked = false;
                    for (int i = 0; i < ChkListPremises.Items.Count; i++)
                    {
                        ChkListPremises.Items[i].Selected = false;
                    }

                }
            }
            else
            {
                ChksetPremises.Checked = false;
                for (int i = 0; i < ChkListPremises.Items.Count; i++)
                {
                    ChkListPremises.Items[i].Selected = false;
                }

            }


        }
        catch { }
    }
    #endregion
    #region Bind SubPermission
    protected void GVForms_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string str = string.Empty;
            DataTable dt = new DataTable();

            if (e.CommandName == "URight")
            {
                int MenuID = Convert.ToInt32(e.CommandArgument);
                str = "Select distinct GroupID from Ol_UserPermissions where UserName='" + ddl_users.SelectedItem.Text + "' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string url = "UserPermissions.aspx?UserName=" + ddl_users.SelectedItem.Text + "&GroupID=" + int.Parse(dt.Rows[0]["GroupID"].ToString()) + "&menuiD=" + MenuID + "";
                    string s = "window.open('" + url + "', 'Popup', 'width=1350,height=500,left=25,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
                }
            }
        }
        catch { }
    }
    #endregion

    protected void DDLParentsMenu_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillFormsList();
        fillPermission(ddl_users.SelectedItem.Text);
        fillPremises();
        Checkpremises();

    }
    protected void txtPayCode_TextChanged(object sender, EventArgs e)
    {
        string str = "Select * from USER_RIGHT where PayCode = '" + txtPayCode.Text + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ddl_users.SelectedValue = dt.Rows[0]["id"].ToString();
            fillPermission(ddl_users.SelectedItem.Text);
            Checkpremises();
        }
    }
}