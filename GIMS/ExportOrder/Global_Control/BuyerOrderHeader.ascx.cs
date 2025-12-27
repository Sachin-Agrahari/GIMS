using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Controls_BuyerOrderHeader : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

        }
    }
    public void BindHeader(string Key_Number)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            str = " select P.Alias Buyer,S.STYLENO Style,Sum(EOD.QUANTITY) Order_Qty,eo.Currency_Type CurrencyType  from EXPORT_ORDER EO";
            str += " inner join PTY_MT P on EO.BUYER_NAME=P.Id";
            str += " inner join style S on S.id=EO.Style  ";
            str += " Inner join Export_Order_Detail EOD on EOD.KEY_NUMBER =EO.KEY_NUMBER ";
            str += " where EO.key_number='" + Key_Number + "'";
            str += " group by  P.Alias,S.STYLENO,eo.Currency_Type";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str).Tables[0];


            if (Session.Count != 0)
            {


                LblBuyer.Text = dt.Rows[0]["Buyer"].ToString();
                LblStyle.Text = dt.Rows[0]["Style"].ToString();
                LblKey_Number.Text = Key_Number;
                LblQty.Text = dt.Rows[0]["Order_Qty"].ToString();
                lblCurrency.Text = dt.Rows[0]["CurrencyType"].ToString();
            }
        }
        catch { }
    }
    public void BindHeader(string Key_Number, string Style, string StyleType)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            str = "SP_OLGetGHeaderDetail '" + Key_Number + "'," + Style + " ,'" + StyleType + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str).Tables[0];


            if (Session.Count != 0)
            {


                LblBuyer.Text = dt.Rows[0]["Buyer"].ToString();
                LblStyle.Text = dt.Rows[0]["Style"].ToString();
                LblKey_Number.Text = Key_Number;
                LblQty.Text = dt.Rows[0]["Order_Qty"].ToString();
                lblCurrency.Text = dt.Rows[0]["CurrencyType"].ToString();
            }
        }
        catch { }
    }

}