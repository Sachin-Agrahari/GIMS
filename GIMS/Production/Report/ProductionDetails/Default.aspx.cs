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

public partial class Production_Report_ProductionDetails_Default : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindBuyer();
        }
    }
    #endregion
    #region Display production on click of show button
    protected void BtnSow_Click(object sender, EventArgs e)
    {

        ProductionDetailsUC1.LodProduction(Rd_KeyNumber.Text);
    }
    #endregion
    #region Bind Buyer
    void BindBuyer()
    {
        try
        {
            string str = "select id BuyerID,BuyerID BuyerName from (Select 0 id,'- Select -' BuyerID union Select PTY_MT.id BuyerID,PTY_MT.Alias BuyerName from EXPORT_ORDER inner Join PTY_MT on EXPORT_ORDER.BUYER_NAME = PTY_MT.ID where Export_ORder.Job_Buyer = 'B' Group By PTY_MT.id ,PTY_MT.Alias ) p Order By 2";
            DataTable ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            Rd_Buyer.DataSource = ds;
            Rd_Buyer.DataTextField = "BuyerName";
            Rd_Buyer.DataValueField = "BuyerID";
            Rd_Buyer.DataBind();
        }
        catch { }
    }
    #endregion
    #region Bind Style
    void BindStyle(int BuyerId)
    {
        string str = "select Id,STYLENO  from (Select 0 id,'- Select -' STYLENO union Select Id,STYLENO from Style where Buyer=" + BuyerId + " )P  order by (case when id=0 then 1 else 2 end) ";
        DataTable ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        Rd_Style.DataSource = ds;
        Rd_Style.DataTextField = "STYLENO";
        Rd_Style.DataValueField = "ID";
        Rd_Style.DataBind();
        Rd_Style.SelectedValue = "0";
    }
    #endregion
    #region Buyer Selection change Bind style
    protected void Rd_Buyer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindStyle(int.Parse(Rd_Buyer.SelectedValue));
    }
    #endregion
    #region Bind Key_Number
    public void BindKeyNumber()
    {
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[2];


            paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.Int);
            paramsToStore[0].Size = 20;
            paramsToStore[0].Value = Rd_Buyer.SelectedValue;

            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.Int);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = Rd_Style.SelectedValue;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForProduction", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {

                Rd_KeyNumber.DataSource = dt;
                Rd_KeyNumber.DataTextField = "KEY_NUMBER";
                Rd_KeyNumber.DataValueField = "KEY_NUMBER";
                Rd_KeyNumber.DataBind();
                Rd_KeyNumber.SelectedValue = "- Select -";
              
            }


        }
        catch
        {
        }

    }
    #endregion
    #region Style change event bind KeyNumber
    protected void Rd_Style_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindKeyNumber();
    }
    #endregion
}