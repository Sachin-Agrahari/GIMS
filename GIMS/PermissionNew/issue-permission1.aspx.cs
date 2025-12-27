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
using DataAccess;

public partial class Permission_issue_permission1 : System.Web.UI.Page
{
    string s = string.Empty;

    int countPremises = 0;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if ((Session["LoginName"] != null) && (Session["LoginName"].ToString() == "AJAYGUPTA"))
            {
                string strSelect = "select id,login from user_right order by login";
                DataTable dts = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                ddl_users.DataSource = dts;
                ddl_users.DataTextField = "login";
                ddl_users.DataValueField = "id";
                ddl_users.DataBind();
                //ddl_users.SelectedIndex = 16;
                ddl_users.SelectedValue = Convert.ToString(dts.Compute("sum(id)", "login='AJAYGUPTA'"));

                strSelect = "Select FID,Form from MainForms Order By case when FID = 13 then 1 else 2 end";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                ddlLoginPage.DataSource = dt;
                ddlLoginPage.DataTextField = "Form";
                ddlLoginPage.DataValueField = "FID";
                ddlLoginPage.DataBind();

                GVForms.DataSource = CommonFunction.GetFormsList();
                GVForms.DataBind();
                fillPermission(ddl_users.SelectedItem.Text);
                fillPremises();
                Checkpremises();
            }
            else
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
    }

    private void fillPremises()
    {

        string strget = "select id,PREMISES , CompCode from PREMISES where Work_Online = 'Y' order by [select] desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        countPremises = dt.Rows.Count;
        ChkListPremises.DataSource = dt;
        ChkListPremises.DataValueField = "id";
        ChkListPremises.DataTextField = "Premises";
        ChkListPremises.DataBind();

    }

    protected void BTN_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            int a = 0;
            foreach (GridViewRow row in GVForms.Rows)
            {
                HiddenField Premission = (HiddenField)row.FindControl("Premission");
                HiddenField URL = (HiddenField)row.FindControl("URL");
                HiddenField Sub = (HiddenField)row.FindControl("Sub");
                CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                string Accessory = String.Empty;
                DropDownList ddlAccessory = (DropDownList)row.FindControl("ddlAccessory");
                if (ddlAccessory.Visible == true)
                    Accessory = ddlAccessory.Text;

                string Local = String.Empty;
                DropDownList ddlLocal = (DropDownList)row.FindControl("ddlLocal");
                if (ddlLocal.Visible == true)
                    Local = ddlLocal.Text;

                string Filter = String.Empty;
                DropDownList ddlFilter = (DropDownList)row.FindControl("ddlFilter");
                if (ddlFilter.Visible == true)
                    Filter = ddlFilter.Text;

                string strInsert = "";

                if (Sub.Value == "0")
                {
                    strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PARENT_NODE = '" + row.Cells[1].Text.Replace("amp;", "").Trim() + "' and PageText = '" + row.Cells[0].Text + "') ";
                    strInsert += "INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp],[BuyerwiseFillter]) ";
                    strInsert += " values ('" + ddl_users.SelectedItem.Text + "','" + URL.Value + "','" + row.Cells[1].Text.Replace("amp;", "").Trim() + "','" + row.Cells[0].Text + "','" + Convert.ToBoolean(ChkView.Checked) + "','" + Accessory + "','" + Local + "','" + Filter + "')";
                    strInsert += " else UPDATE [TBL_USER_Permissions_New] SET [VIEW_PAGE] ='" + Convert.ToBoolean((ChkView.Checked).ToString()) + "',[PAGE_URL] ='" + URL.Value + "' ,[FabAcc] = '" + Accessory + "' ,[LocalImp] = '" + Local + "' ,[BuyerwiseFillter] = '" + Filter + "'  WHERE id=" + Premission.Value + "   ";
                    a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);
                }
                else if (Sub.Value != "0")
                {
                    string per1 = "";
                    string PageText = "";

                    if (Convert.ToInt16(Sub.Value) <= 9)
                        PageText = "Menu";
                    if (Convert.ToInt16(Sub.Value) >= 10 && Convert.ToInt16(Sub.Value) <= 15)

                        PageText = "'ACTUAL v/s PLANNED'";

                    if (PageText == "Menu" || PageText == "'ACTUAL v/s PLANNED'")
                    {

                        bool vpage = false;
                        foreach (GridViewRow Subrow in GVForms.Rows)
                        {
                            CheckBox ChkSubView = (CheckBox)Subrow.FindControl("ChkView");
                            if (ChkSubView.Checked == true && Subrow.Cells[0].Text == row.Cells[0].Text)
                            {
                                per1 += ChkSubView.Text + ",";
                                vpage = true;
                            }
                        }
                        per1 = per1.ToString().Trim(',');


                        strInsert = "if not Exists (Select * from TBL_USER_Permissions_New where LOGIN_NAME = '" + ddl_users.SelectedItem.Text + "' and PageText = '" + PageText + "') ";
                        strInsert += " INSERT INTO [TBL_USER_Permissions_New] ([LOGIN_NAME],[PAGE_URL] ,[PARENT_NODE],[PageText],[VIEW_PAGE],[FabAcc],[LocalImp])  VALUES ('" + ddl_users.SelectedItem.Text + "','" + URL.Value + "','" + per1 + "','" + PageText + "','" + Convert.ToBoolean("true") + "',null,null)";
                        strInsert += " else UPDATE [TBL_USER_Permissions_New] SET [PARENT_NODE] ='" + per1 + "',VIEW_PAGE='" + vpage + "',PageText='" + PageText + "'  WHERE id=" + Premission.Value + " and PageText='" + PageText + "'";

                    }
                    a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strInsert);
                }



            }

            int PreChk = 0;
            if (ChksetPremises.Checked == true)
                PreChk = 1;

            string str = "Update User_Right Set TNADefaultPageID =" + ddlLoginPage.SelectedValue + ",PremisesR=" + PreChk + " where id =  '" + ddl_users.SelectedValue + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            if (a > 0)
            {
                this.Page.ClientScript.RegisterStartupScript(typeof(Permission_issue_permission1), "key", "javascript:alert('User Permissions Added');location.href='issue-permission1.aspx';", true);
            }


            for (int i = 0; i < ChkListPremises.Items.Count; i++)
            {
                if (ChkListPremises.Items[i].Selected == true)
                {
                    s = s + "," + "''" + ChkListPremises.Items[i].Value + "''";
                }
            }
            s = s.TrimStart(',');
            s = "'" + s + "'";
            string str1 = "Update User_Right Set UserGroupPremises=" + s + " where id =  '" + ddl_users.SelectedValue + "' ";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str1); ;
            #region CallIPAddress entry in table
            if (TxtIPAddress.Text != "")
                GetIPAddressID(ddl_users.SelectedItem.Text, TxtIPAddress.Text);
            #endregion

        }

        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void ddl_users_SelectedIndexChanged(object sender, EventArgs e)
    {

        fillPermission(ddl_users.SelectedItem.Text);
        Checkpremises();
    }

    public void fillPermission(string UserName)
    {
        GVForms.DataSource = CommonFunction.GetFormsList();
        GVForms.DataBind();
        string strSelect = String.Empty;
        strSelect = "Select TNADefaultPageID,isnull(PremisesR,0) PremisesR from User_Right where Login =  '" + UserName + "' ";
        DataTable Ddt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
        if (Ddt.Rows[0][0] != DBNull.Value)
            ddlLoginPage.SelectedValue = Ddt.Rows[0][0].ToString();

        if (Ddt.Rows[0][1].ToString() == "1")
            ChksetPremises.Checked = true;

        foreach (GridViewRow row in GVForms.Rows)
        {
            HiddenField Sub = (HiddenField)row.FindControl("Sub");
            if (Sub.Value == "0")
            {
                strSelect = "Select * from TBL_USER_Permissions_New where Login_Name = '" + UserName + "' and PageText ='" + row.Cells[0].Text + "' and Parent_Node = '" + row.Cells[1].Text.Replace("amp;", "").Trim() + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    HiddenField Premission = (HiddenField)row.FindControl("Premission");
                    Premission.Value = dt.Rows[0]["ID"].ToString();

                    CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                    ChkView.Checked = false;
                    if (dt.Rows[0]["View_page"].ToString() == "True")
                        ChkView.Checked = true;

                    DropDownList ddlAccessory = (DropDownList)row.FindControl("ddlAccessory");
                    if (dt.Rows[0]["fabacc"] != DBNull.Value)
                        ddlAccessory.Text = dt.Rows[0]["fabacc"].ToString();

                    DropDownList ddlLocal = (DropDownList)row.FindControl("ddlLocal");
                    if (dt.Rows[0]["LocalImp"] != DBNull.Value)
                        ddlLocal.Text = dt.Rows[0]["LocalImp"].ToString();

                    DropDownList ddlFilter = (DropDownList)row.FindControl("ddlFilter");
                    if (dt.Rows[0]["BuyerwiseFillter"] != DBNull.Value)
                        ddlFilter.Text = dt.Rows[0]["BuyerwiseFillter"].ToString();

                }
            }
            else
            {
                string PageText = "";

                if (Convert.ToInt16(Sub.Value) <= 9)
                    PageText = "Menu";
                if (Convert.ToInt16(Sub.Value) >= 10 && Convert.ToInt16(Sub.Value) <= 15)
                    PageText = "'ACTUAL v/s PLANNED'";


                CheckBox ChkView = (CheckBox)row.FindControl("ChkView");
                ChkView.Checked = false;
                strSelect = "Select * from TBL_USER_Permissions_New where Login_Name =  '" + UserName + "' and PageText = '" + PageText + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strSelect).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    HiddenField Premission = (HiddenField)row.FindControl("Premission");
                    Premission.Value = dt.Rows[0]["ID"].ToString();

                    string Node = dt.Rows[0]["Parent_Node"].ToString();
                    if (Node.Contains(ChkView.Text))
                        ChkView.Checked = true;

                }
            }
        }

    }

    protected void GVForms_RowDataBound(object sender, GridViewRowEventArgs e)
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

            if (((HiddenField)e.Row.FindControl("PFilter")).Value == "1")
            {
                DropDownList ddlFilter = (DropDownList)e.Row.FindControl("ddlFilter");
                ddlFilter.Visible = true;
            }
        }
    }

    protected void GVForms_DataBound(object sender, EventArgs e)
    {
        for (int rowIndex = GVForms.Rows.Count - 2; rowIndex >= 0; rowIndex--)
        {
            GridViewRow gvRow = GVForms.Rows[rowIndex];
            GridViewRow gvPreviousRow = GVForms.Rows[rowIndex + 1];

            for (int cellCount = 0; cellCount < 2; cellCount++)
            {
                if (gvRow.Cells[cellCount].Text == gvPreviousRow.Cells[cellCount].Text)
                {
                    if (gvPreviousRow.Cells[cellCount].RowSpan < 2)
                    {
                        gvRow.Cells[cellCount].RowSpan = 2;
                    }
                    else
                    {
                        gvRow.Cells[cellCount].RowSpan = gvPreviousRow.Cells[cellCount].RowSpan + 1;
                    }
                    gvPreviousRow.Cells[cellCount].Visible = false;
                }
            }
        }
    }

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
                    for (int i = 0; i < ChkListPremises.Items.Count; i++)
                    {
                        ChkListPremises.Items[i].Selected = false;
                    }

                }
            }
            else
            {
                for (int i = 0; i < ChkListPremises.Items.Count; i++)
                {
                    ChkListPremises.Items[i].Selected = false;
                }

            }


        }
        catch { }
    }

    #region call when UserDefined by IP Address
    public void GetIPAddressID(string HName, string IPAdd)
    {
        try
        {
            string str = string.Empty;
            int MaxID = 0;
            string StrMaxID = "select isnull(max(Id),0)Id from OL_IP_AddressTracer";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrMaxID).Tables[0];
            if (dt.Rows.Count > 0)
            {
                MaxID = Convert.ToInt16(dt.Rows[0]["Id"]) + 1;

            }
            else
            {
                MaxID = 1;
            }
            try
            {
                str = "Update User_Right Set IP_ID =" + MaxID + " where id =  '" + ddl_users.SelectedValue + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            catch { }
            try
            {
                str = "if not Exists (Select * from OL_IP_AddressTracer where Host_Name = '" + ddl_users.SelectedItem.Text + "' ) ";
                str += " INSERT INTO [OL_IP_AddressTracer] (ID,Host_Name,IP_Address)  VALUES (" + MaxID + ",'" + HName + "','" + IPAdd + "')";
                str += " else UPDATE [OL_IP_AddressTracer] SET [Host_Name] ='" + HName + "' , [IP_Address]='" + IPAdd + "'where id =  '" + MaxID + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            catch { }
        }
        catch { }


    }
    #endregion

}
