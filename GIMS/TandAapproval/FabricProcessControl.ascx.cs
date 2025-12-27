using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;

public partial class TandAapproval_FabricProcessControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Style_fab_acc_ID"] != null)
        Style_fab_acc_ID.Value = Session["Style_fab_acc_ID"].ToString();
            if (Style_fab_acc_ID.Value != "")
            {
                DataTable dt = new DataTable();
                string strSelect = " Select  ID,PRocess_type , Wastage , Rate , case when Colour_Req = 'Y' then '1' else '0' end Colour_Req , case when Print_Req  = 'Y' then '1' else '0' end Print_Req from dbo.PROCESS_WASTAGE where Style_fab_acc_ID=" + Style_fab_acc_ID.Value.ToString() + " Order By Style_fab_acc_ID ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),CommandType.Text, strSelect).Tables[0];

                int i = 10 - dt.Rows.Count;
                while (i > 0)
                {
                    dt.Rows.Add();
                    i--;
                }
                GV_Process.DataSource = dt;
                GV_Process.DataBind();
            } 

    }

  

    protected void BTN_Save_click(object sender, EventArgs e)
    {
        int rowindex = 0;
        string ColourReq = "No", PrintReq="No";
        foreach (GridDataItem row in GV_Process.Items)
        {
            rowindex += 1;

            if (((CheckBox)row.FindControl("CHKColourReq")).Checked == true)
                ColourReq= "Yes";

            if (((CheckBox)row.FindControl("CHKPrintReq")).Checked == true)
                PrintReq = "Yes";

            string str = string.Empty;
            if (((HiddenField)row.FindControl("ID")).Value == "" || ((HiddenField)row.FindControl("ID")).Value == null)
            {
                str = "insert into dbo.PROCESS_WASTAGE (Process_Type,Wastage,Rate,Style_fab_acc_iD,Row_id,Colour_Req,Print_Req,CompCode) ";
                str += " values('" + ((DropDownList)row.FindControl("ddlProcessType")).SelectedValue + "','" + ((TextBox)row.FindControl("Wastage")).Text + "','" + ((TextBox)row.FindControl("Rate")).Text + "'," + Style_fab_acc_ID.Value + ",";
                str += "" + rowindex + ",'" + ColourReq + "','" + PrintReq + "','" + Session["CompCode"].ToString() + "')";
            }
            else
            {
                str = "Update PROCESS_WASTAGE Set Process_Type= '" + ((DropDownList)row.FindControl("ddlProcessType")).SelectedValue + "', ";
                str += "Colour_Req ='" + ColourReq + "', Print_Req ='" + PrintReq + "'";
                str += "Wastage= '" + ((TextBox)row.FindControl("Wastage")).Text + "',Rate = '" + ((TextBox)row.FindControl("Rate")).Text + "' ";
                str += " where Style_fab_acc_iD = " + Style_fab_acc_ID.Value + " and ID = " + ((HiddenField)row.FindControl("ID")).Value + " ";
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str);
        }
    }
    protected void GV_Process_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;

            DataTable dt = new DataTable();
            string strSelect = " Select  Process_Type from dbo.Process";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, strSelect).Tables[0];

            DropDownList ddlProcessType = dataItem.FindControl("ddlProcessType") as DropDownList;
            ddlProcessType.DataSource = dt;
            ddlProcessType.DataTextField = "Process_Type";
            ddlProcessType.DataValueField = "Process_Type";
            ddlProcessType.DataBind();
            ddlProcessType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("", ""));

            ddlProcessType.SelectedValue = ((HiddenField)dataItem.FindControl("HidProcessType")).Value;

            if (((HiddenField)dataItem.FindControl("HidColor")).Value == "1")
                ((CheckBox)dataItem.FindControl("CHKColourReq")).Checked = true;
                else
                ((CheckBox)dataItem.FindControl("CHKColourReq")).Checked = false;

            if (((HiddenField)dataItem.FindControl("HidPrint")).Value == "1")
                ((CheckBox)dataItem.FindControl("CHKPrintReq")).Checked = true;
                else
                ((CheckBox)dataItem.FindControl("CHKPrintReq")).Checked = false;
            
        }
    }
}


