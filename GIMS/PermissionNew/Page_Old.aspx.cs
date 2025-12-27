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

public partial class Permission_Page : System.Web.UI.Page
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

    private static string PageIDs = "";
    private static string PageNames = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            DataTable dt = BindData();
            if (dt.Rows.Count > 0 && dt != null)
            {
                dtTable = dt;
                RadGrid_Page.DataSource = dtTable;
                RadGrid_Page.DataBind();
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
        string str = "sp_SelectPage";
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
            dtInitialTable.Columns.Add(new DataColumn("PageID", typeof(int)));
            dtInitialTable.Columns.Add(new DataColumn("PageName", typeof(string)));
            dr = dtInitialTable.NewRow();
            dr["RowNumber"] = 1;
            dr["PageID"] = 0;
            dr["PageName"] = string.Empty;
            dtInitialTable.Rows.Add(dr);

            dtTable = dtInitialTable;
            RadGrid_Page.DataSource = dtTable;
            RadGrid_Page.DataBind();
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
                    Label lbl_PageID = (Label)RadGrid_Page.Items[rowIndex].Cells[1].FindControl("lbl_PageID");
                    TextBox txt_PageName = (TextBox)RadGrid_Page.Items[rowIndex].Cells[1].FindControl("txt_PageName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;

                    if (lbl_PageID.Text == "" || lbl_PageID.Text == "0")
                        dtCurrentTable.Rows[i - 1]["PageID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["PageID"] = Convert.ToInt32(lbl_PageID.Text);
                    dtCurrentTable.Rows[i - 1]["PageName"] = txt_PageName.Text;

                    rowIndex++;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtTable = dtCurrentTable;

                RadGrid_Page.DataSource = dtCurrentTable;
                RadGrid_Page.DataBind();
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
                        Label lbl_PageID = (Label)RadGrid_Page.Items[rowIndex].Cells[1].FindControl("lbl_PageID");
                        TextBox txt_PageName = (TextBox)RadGrid_Page.Items[rowIndex].Cells[2].FindControl("txt_PageName");

                        lbl_PageID.Text = dt.Rows[i]["PageID"].ToString();
                        txt_PageName.Text = dt.Rows[i]["PageName"].ToString();



                        LinkButton lnkbtn_AddPermissions = (LinkButton)RadGrid_Page.Items[rowIndex].Cells[2].FindControl("lnkbtn_AddPermissions");
                        if (lbl_PageID.Text == "0" || lbl_PageID.Text.Trim() == "")
                        {
                            lnkbtn_AddPermissions.ForeColor = System.Drawing.Color.LightGray;
                        }
                        else
                        {
                            lnkbtn_AddPermissions.ForeColor = System.Drawing.Color.Blue;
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
                RadGrid_Page.DataSource = dt;
                RadGrid_Page.DataBind();

                for (int i = 0; i < RadGrid_Page.Items.Count - 1; i++)
                {
                    RadGrid_Page.Items[i].Cells[0].Text = Convert.ToString(i + 1);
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
                    Label lbl_PageID = (Label)RadGrid_Page.Items[rowIndex].Cells[1].FindControl("lbl_PageID");
                    TextBox txt_PageName = (TextBox)RadGrid_Page.Items[rowIndex].Cells[2].FindControl("txt_PageName");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = i + 1;
                    if (lbl_PageID.Text == "")
                        dtCurrentTable.Rows[i - 1]["PageID"] = 0;
                    else
                        dtCurrentTable.Rows[i - 1]["PageID"] = Convert.ToInt32(lbl_PageID.Text);
                    dtCurrentTable.Rows[i - 1]["PageName"] = txt_PageName.Text;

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
            string str = "sp_InsertPage '" + PageIDs + "','" + PageNames.Trim().ToUpper() + "'";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                DataTable dt = BindData();
                if (dt.Rows.Count > 0 && dt != null)
                {
                    dtTable = dt;
                    RadGrid_Page.DataSource = dtTable;
                    RadGrid_Page.DataBind();
                    SetPreviousData();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured,  Please Try Again.');", true);
            }
            PageIDs = "";
            PageNames = "";
        }
        catch
        {
            PageIDs = "";
            PageNames = "";
        }
    }

    public void GetCommaSepratedValues()
    {
        try
        {
            for (int i = 0; i < RadGrid_Page.Items.Count; i++)
            {
                Label lbl_PageID = (Label)RadGrid_Page.Items[i].FindControl("lbl_PageID");
                TextBox txt_PageName = (TextBox)RadGrid_Page.Items[i].FindControl("txt_PageName");

                if (txt_PageName.Text.Trim() != "")
                {
                    if (lbl_PageID.Text.Trim() == "")
                        lbl_PageID.Text = "0";

                    PageIDs = PageIDs + lbl_PageID.Text + ",";
                    PageNames = PageNames + txt_PageName.Text + ",";
                }
            }
            PageIDs = PageIDs.TrimEnd(',');
            PageNames = PageNames.TrimEnd(',');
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
            Label lbl_PageID = (Label)RadItem.FindControl("lbl_PageID");
            TextBox txt_PageName = (TextBox)RadItem.FindControl("txt_PageName");

            if (lbl_PageID.Text != "0" && lbl_PageID.Text != "")
            {
                string url = "PagePermissions.aspx?PageID=" + lbl_PageID.Text + "&PageName=" + txt_PageName.Text + "";
                string s = "window.open('" + url + "', 'Popup', 'width=575,height=500,left=150,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
            }
        }
        catch
        {
        }
    }

}