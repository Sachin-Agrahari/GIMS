using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_MerchantPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                string str = "",str1="";
                if (Session["KeyNumbers"] != null)
                    str1 = "select Item from dbo.Split( '" + Session["KeyNumbers"] + "',',')";
                else
                    str1 = "select Item from dbo.Split( '" + Request.QueryString["KeyNumber"] + "',',')";

                str = "Select  S.STYLENO,EOD.KEY_NUMBER,EOD.STYLE StyleID ";
                str += "    from Export_Order_Detail EOD   ";
                str += "         Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.CompCode = SSD.CompCode		 ";
                str += "         Left Join STYLE S on EOD.STYLE = S.id ";
                str += "     where SSD.[STATUS] <> 'Cancelled' and EOD.KEY_NUMBER in (" + str1 + ")  ";
                str += "  Group by S.STYLENO,EOD.KEY_NUMBER,EOD.STYLE  ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                      CommandType.Text, str).Tables[0];
                DataList1.DataSource = dt;
                DataList1.DataBind();

                if (dt.Rows.Count > 0)
                {
                    HiddenField HMerchantKey = (HiddenField)MarchentUC.FindControl("HMerchantKey");
                    HMerchantKey.Value = dt.Rows[0]["KEY_NUMBER"].ToString();

                    HiddenField HMerchantStyle = (HiddenField)MarchentUC.FindControl("HMerchantStyle");
                    HMerchantStyle.Value = dt.Rows[0]["StyleID"].ToString();

                    MarchentUC.BindReport(dt.Rows[0]["KEY_NUMBER"].ToString());
                }



            }
            catch { }
        }
    }
    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LinkButton LnkKey_Number = (LinkButton)e.Item.FindControl("LnkKey_Number");
                HiddenField HMerchantKey = (HiddenField)MarchentUC.FindControl("HMerchantKey");
                HiddenField HMerchantStyle = (HiddenField)MarchentUC.FindControl("HMerchantStyle");

                if (e.CommandName == "Item")
                {
                    HMerchantStyle.Value = LnkKey_Number.ToolTip;
                    HMerchantKey.Value = LnkKey_Number.CssClass;
                    MarchentUC.BindReport(HMerchantKey.Value);
                }



            }
        }
        catch { }
    }
}