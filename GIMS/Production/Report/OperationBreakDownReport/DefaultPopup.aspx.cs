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

public partial class Production_Popup_OprBreakDownReportPageWithoutPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                string Key_Numbers = Request.QueryString["Key_number"].ToString();

                string str = "Select p.Name  BUYER_NAME,S.STYLENO ,(select Top 1 DESCRIPTION from Export_Order_Detail  where Key_Number in(Select item from Dbo.Split('" + Key_Numbers + "',','))) Garmets from Export_Order EO Inner Join Pty_Mt P  on Eo.BUYER_NAME=P.Id Inner Join Style S  on Eo.Style=S.Id where Eo.Key_Number in(Select item from Dbo.Split('" + Key_Numbers + "',',')) ";

                //string str = "Select BUYER_NAME,Style from Export_Order where Key_Number in(Select item from Dbo.Split('" + Key_Numbers + "',','))";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                string BuyerNAme = dt.Rows[0]["BUYER_NAME"].ToString();
                string StyleNo = dt.Rows[0]["STYLENO"].ToString();
                string Garmets = dt.Rows[0]["Garmets"].ToString();

                OperationBreakDownReportUC1.BindBuyer();
                DropDownList dd_Buyer = (DropDownList)OperationBreakDownReportUC1.FindControl("dd_Buyer");
                DropDownList dd_Style = (DropDownList)OperationBreakDownReportUC1.FindControl("dd_Style");
                DropDownList dd_Garment = (DropDownList)OperationBreakDownReportUC1.FindControl("dd_Garment");
                //dd_Buyer.SelectedItem.Text = BuyerNAme;
                dd_Buyer.SelectedValue = BuyerNAme;
                OperationBreakDownReportUC1.BindStyle();
                // dd_Style.SelectedItem.Text = StyleNo;
                dd_Style.SelectedValue = StyleNo;

                OperationBreakDownReportUC1.BindGarment();
                dd_Garment.SelectedValue = Garmets;

                OperationBreakDownReportUC1.BindData();
            }
           
        }
        catch { }

    }
}