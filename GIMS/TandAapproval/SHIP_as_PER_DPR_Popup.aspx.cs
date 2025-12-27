using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_SHIP_as_PER_DPR_Popup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Key = string.Empty;
            Key = Request.QueryString["Key_Number"];
            BindPopupGrid(Key);
        }
    }


    public void BindPopupGrid(string Key_Number)
    {
        try
        {
            string str1 = "sp_SelectOrderSummaryDetail '" + Key_Number + "'";
            DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

            GVShippingDetails.DataSource = DTShip;
            GVShippingDetails.DataBind();
        }
        catch
        {
        }
    }

}