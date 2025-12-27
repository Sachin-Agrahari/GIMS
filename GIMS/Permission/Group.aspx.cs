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

public partial class Permission_Group : System.Web.UI.Page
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

    private static string GroupIDs = "";
    private static string GroupNames = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            DataTable dt = BindData();
            if (dt.Rows.Count > 0 && dt != null)
            {
                dtTable = dt;
                RadGrid_Group.DataSource = dtTable;
                RadGrid_Group.DataBind();
                SetPreviousData();
            }
            else
            {
                SetInitialRow();
            }
        }
    }

    public DataTable BindData()
    {
        string str = "sp_SelectGroup";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dt;
    }

    public void SetInitialRow()
    {
        try
        {
            DataTable dtInitialTable = new DataTable();
            DataRow dr = null;
            dtInitialTable.Columns.Add(new DataColumn("RowNumber", typeof(int)));
            dtInitialTable.Columns.Add(new DataColumn("GroupID", typeof(int)));
            dtInitialTable.Columns.Add(new DataColumn("GroupName", typeof(string)));
            dr = dtInitialTable.NewRow();
            dr["RowNumber"] = 1;
            dr["GroupID"] = 0;
            dr["GroupName"] = string.Empty;
            dtInitialTable.Rows.Add(dr);

            dtTable = dtInitialTable;
            RadGrid_Group.DataSource = dtTable;
            RadGrid_Group.DataBind();
        }
        catch
        {
        }
    }

    private void AddNewRow()
    {
        int rowIndex = 0;

        if (dtTable != null)
        {
            DataTable dtCurrentTable = dtTable;
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    Label lbl_GroupID = (Label)RadGrid_Group.Items[rowIndex].Cells[1].FindControl("lbl_GroupID");
                    TextBox txt_GroupName = (TextBox)RadGrid_Group.Items[rowIndex].Cells[1].FindControl("txt_GroupName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;

                    if (lbl_GroupID.Text == "" || lbl_GroupID.Text == "0")
                        dtCurrentTable.Rows[i - 1]["GroupID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["GroupID"] = Convert.ToInt32(lbl_GroupID.Text);
                    dtCurrentTable.Rows[i - 1]["GroupName"] = txt_GroupName.Text;

                    rowIndex++;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtTable = dtCurrentTable;

                RadGrid_Group.DataSource = dtCurrentTable;
                RadGrid_Group.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        try
        {
            int rowIndex = 0;
            if (dtTable != null)
            {
                DataTable dt = dtTable;
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Label lbl_GroupID = (Label)RadGrid_Group.Items[rowIndex].Cells[1].FindControl("lbl_GroupID");
                        TextBox txt_GroupName = (TextBox)RadGrid_Group.Items[rowIndex].Cells[2].FindControl("txt_GroupName");

                        lbl_GroupID.Text = dt.Rows[i]["GroupID"].ToString();
                        txt_GroupName.Text = dt.Rows[i]["GroupName"].ToString();



                        LinkButton lnkbtn_AddPermissions = (LinkButton)RadGrid_Group.Items[rowIndex].Cells[2].FindControl("lnkbtn_AddPermissions");
                        if (lbl_GroupID.Text == "0" || lbl_GroupID.Text.Trim() == "")
                        {
                            lnkbtn_AddPermissions.ForeColor = System.Drawing.Color.LightGray;
                            lnkbtn_AddPermissions.Enabled = false;
                        }
                        else
                        {
                            lnkbtn_AddPermissions.ForeColor = System.Drawing.Color.Blue;
                            lnkbtn_AddPermissions.Enabled = true;
                        }

                        rowIndex++;
                    }
                }
            }
        }
        catch
        {
        }
    }

    protected void btn_AddRow_Click(object sender, EventArgs e)
    {
        AddNewRow();
    }

    private void DeleteRow(int index)
    {
        SetRowData();
        if (dtTable != null)
        {
            DataTable dt = dtTable;
            DataRow drCurrentRow = null;
            int rowIndex = Convert.ToInt32(index);
            if (dt.Rows.Count > 1)
            {
                dt.Rows.Remove(dt.Rows[rowIndex]);
                drCurrentRow = dt.NewRow();
                dtTable = dt;
                RadGrid_Group.DataSource = dt;
                RadGrid_Group.DataBind();

                for (int i = 0; i < RadGrid_Group.Items.Count - 1; i++)
                {
                    RadGrid_Group.Items[i].Cells[0].Text = Convert.ToString(i + 1);
                }
                SetPreviousData();
            }
        }
    }

    private void SetRowData()
    {
        int rowIndex = 0;

        if (dtTable != null)
        {
            DataTable dtCurrentTable = dtTable;
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    Label lbl_GroupID = (Label)RadGrid_Group.Items[rowIndex].Cells[1].FindControl("lbl_GroupID");
                    TextBox txt_GroupName = (TextBox)RadGrid_Group.Items[rowIndex].Cells[2].FindControl("txt_GroupName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;
                    if (lbl_GroupID.Text == "")
                        dtCurrentTable.Rows[i - 1]["GroupID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["GroupID"] = Convert.ToInt32(lbl_GroupID.Text);
                    dtCurrentTable.Rows[i - 1]["GroupName"] = txt_GroupName.Text;

                    rowIndex++;
                }

                dtTable = dtCurrentTable;
                //grvStudentDetails.DataSource = dtCurrentTable;
                //grvStudentDetails.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        //SetPreviousData();
    }

    protected void imgbtn_Delete_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton imgbtn_Delete = (ImageButton)sender;
        GridDataItem RadItem = (GridDataItem)imgbtn_Delete.NamingContainer;
        DeleteRow(RadItem.ItemIndex);
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        GetCommaSepratedValues();
        try
        {
            string str = "sp_InsertGroup '" + GroupIDs + "','" + GroupNames.Trim().ToUpper() + "'";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                DataTable dt = BindData();
                if (dt.Rows.Count > 0 && dt != null)
                {
                    dtTable = dt;
                    RadGrid_Group.DataSource = dtTable;
                    RadGrid_Group.DataBind();
                    SetPreviousData();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured,  Please Try Again.');", true);
            }
            GroupIDs = "";
            GroupNames = "";
        }
        catch
        {
            GroupIDs = "";
            GroupNames = "";
        }
    }

    public void GetCommaSepratedValues()
    {
        try
        {
            for (int i = 0; i < RadGrid_Group.Items.Count; i++)
            {
                Label lbl_GroupID = (Label)RadGrid_Group.Items[i].FindControl("lbl_GroupID");
                TextBox txt_GroupName = (TextBox)RadGrid_Group.Items[i].FindControl("txt_GroupName");


                if (txt_GroupName.Text.Trim() != "")
                {
                    if (lbl_GroupID.Text.Trim() == "")
                        lbl_GroupID.Text = "0";

                    GroupIDs = GroupIDs + lbl_GroupID.Text + ",";
                    GroupNames = GroupNames + txt_GroupName.Text + ",";
                }
            }
            GroupIDs = GroupIDs.TrimEnd(',');
            GroupNames = GroupNames.TrimEnd(',');
        }
        catch
        {

        }
    }

    protected void lnkbtn_AddPermissions_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtn_AddPermissions = (LinkButton)sender;
            GridDataItem RadItem = (GridDataItem)lnkbtn_AddPermissions.NamingContainer;
            Label lbl_GroupID = (Label)RadItem.FindControl("lbl_GroupID");
            TextBox txt_GroupName = (TextBox)RadItem.FindControl("txt_GroupName");

            string url = "GroupPermissions.aspx?GroupID=" + lbl_GroupID.Text + "&GroupName=" + txt_GroupName.Text + "";
            string s = "window.open('" + url + "', 'Popup', 'width=575,height=500,left=150,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }
}