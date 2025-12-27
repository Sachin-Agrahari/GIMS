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

public partial class Permission_PagePermissions : System.Web.UI.Page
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
    private static string PermissionNames = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["PageName"] != null)
                lbl_PageName.Text = "Page Name : " + Request.QueryString["PageName"].ToString();
            DataTable dt = BindData();
            if (dt.Rows.Count > 0 && dt != null)
            {
                dtTable = dt;
                RadGrid_Permissions.DataSource = dtTable;
                RadGrid_Permissions.DataBind();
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
        string str = "sp_SelectPagePermissions '" + Convert.ToInt32(Request.QueryString["PageID"]) + "'";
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
            dtInitialTable.Columns.Add(new DataColumn("PermissionID", typeof(int)));
            dtInitialTable.Columns.Add(new DataColumn("PermissionName", typeof(string)));
            dr = dtInitialTable.NewRow();
            dr["RowNumber"] = 1;
            dr["PermissionID"] = 0;
            dr["PermissionName"] = string.Empty;
            dtInitialTable.Rows.Add(dr);

            dtTable = dtInitialTable;
            RadGrid_Permissions.DataSource = dtTable;
            RadGrid_Permissions.DataBind();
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
                    Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[rowIndex].Cells[1].FindControl("lbl_PermissionID");
                    TextBox txt_PermissionName = (TextBox)RadGrid_Permissions.Items[rowIndex].Cells[1].FindControl("txt_PermissionName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;

                    if (lbl_PermissionID.Text == "" || lbl_PermissionID.Text == "0")
                        dtCurrentTable.Rows[i - 1]["PermissionID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["PermissionID"] = Convert.ToInt32(lbl_PermissionID.Text);
                    dtCurrentTable.Rows[i - 1]["PermissionName"] = txt_PermissionName.Text;

                    rowIndex++;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtTable = dtCurrentTable;

                RadGrid_Permissions.DataSource = dtCurrentTable;
                RadGrid_Permissions.DataBind();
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
                        Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[rowIndex].Cells[1].FindControl("lbl_PermissionID");
                        TextBox txt_PermissionName = (TextBox)RadGrid_Permissions.Items[rowIndex].Cells[2].FindControl("txt_PermissionName");

                        lbl_PermissionID.Text = dt.Rows[i]["PermissionID"].ToString();
                        txt_PermissionName.Text = dt.Rows[i]["PermissionName"].ToString();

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
                RadGrid_Permissions.DataSource = dt;
                RadGrid_Permissions.DataBind();

                for (int i = 0; i < RadGrid_Permissions.Items.Count - 1; i++)
                {
                    RadGrid_Permissions.Items[i].Cells[0].Text = Convert.ToString(i + 1);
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
                    Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[rowIndex].Cells[1].FindControl("lbl_PermissionID");
                    TextBox txt_PermissionName = (TextBox)RadGrid_Permissions.Items[rowIndex].Cells[2].FindControl("txt_PermissionName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;
                    if (lbl_PermissionID.Text == "")
                        dtCurrentTable.Rows[i - 1]["PermissionID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["PermissionID"] = Convert.ToInt32(lbl_PermissionID.Text);
                    dtCurrentTable.Rows[i - 1]["PermissionName"] = txt_PermissionName.Text;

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
            string str = "sp_InsertPagePermissions '" + Convert.ToInt32(Request.QueryString["PageID"]) + "','" + PermissionIDs + "','" + PermissionNames.Trim().ToUpper() + "'";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                DataTable dt = BindData();
                if (dt.Rows.Count > 0 && dt != null)
                {
                    dtTable = dt;
                    RadGrid_Permissions.DataSource = dtTable;
                    RadGrid_Permissions.DataBind();
                    SetPreviousData();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured,  Please Try Again.');", true);
            }
            PermissionIDs = "";
            PermissionNames = "";
        }
        catch
        {
            PermissionIDs = "";
            PermissionNames = "";
        }
    }

    public void GetCommaSepratedValues()
    {
        try
        {
            for (int i = 0; i < RadGrid_Permissions.Items.Count; i++)
            {
                Label lbl_PermissionID = (Label)RadGrid_Permissions.Items[i].FindControl("lbl_PermissionID");
                TextBox txt_PermissionName = (TextBox)RadGrid_Permissions.Items[i].FindControl("txt_PermissionName");

                if (txt_PermissionName.Text.Trim() != "")
                {
                    if (lbl_PermissionID.Text.Trim() == "")
                        lbl_PermissionID.Text = "0";

                    PermissionIDs = PermissionIDs + lbl_PermissionID.Text + ",";
                    PermissionNames = PermissionNames + txt_PermissionName.Text + ",";
                }
            }
            PermissionIDs = PermissionIDs.TrimEnd(',');
            PermissionNames = PermissionNames.TrimEnd(',');
        }
        catch
        {

        }
    }

}