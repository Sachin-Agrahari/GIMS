using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_UCStyleWisePopup : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public void _OnStyleEntering(string style)
    {
        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[0].Size = 50;
        paramsToStore[0].Value = style;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOnStyleEntering", paramsToStore).Tables[0];

        if (dt.Rows.Count > 0)
        {

            ViewState["StylePopopDt"] = dt;
            RadGrid_Popup.DataSource = dt;
            RadGrid_Popup.DataBind();
            //     ModalPopupExtender1.Show();

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Not Found');", true);
        }
    }
    protected void btn_Show_Click(object sender, EventArgs e)
    {

        this.Page.GetType().InvokeMember("CallChildButton", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { GetKeynumber(), GetBuyer(), GetStyle() });

    }

    public string GetKeynumber()
    {
        string AllKeys = string.Empty;
        for (int i = 0; i < RadGrid_Popup.Items.Count; i++)
        {
            CheckBox cb_Row = (CheckBox)RadGrid_Popup.Items[i].FindControl("cb_Row");
            if (cb_Row.Checked)
            {
                Label lbl_KEyNumber = (Label)RadGrid_Popup.Items[i].FindControl("lbl_KEyNumber");

                AllKeys += (lbl_KEyNumber.Text == "" ? "" : lbl_KEyNumber.Text) + ",";
            }
        }
        return AllKeys;
    }

    public string GetStyle()
    {
        string AllStyle = string.Empty;
        for (int i = 0; i < RadGrid_Popup.Items.Count; i++)
        {
            CheckBox cb_Row = (CheckBox)RadGrid_Popup.Items[i].FindControl("cb_Row");
            if (cb_Row.Checked)
            {
                HiddenField HStyleID = (HiddenField)RadGrid_Popup.Items[i].FindControl("HStyleID");
                AllStyle += HStyleID.Value + ",";
            }
        }
        return AllStyle;
    }

    public string GetBuyer()
    {
        string AllBuyer = string.Empty;
        for (int i = 0; i < RadGrid_Popup.Items.Count; i++)
        {
            CheckBox cb_Row = (CheckBox)RadGrid_Popup.Items[i].FindControl("cb_Row");
            if (cb_Row.Checked)
            {
                HiddenField HBuyerID = (HiddenField)RadGrid_Popup.Items[i].FindControl("HBuyerID");
                AllBuyer += HBuyerID.Value + ",";
            }
        }
        return AllBuyer;
    }
}