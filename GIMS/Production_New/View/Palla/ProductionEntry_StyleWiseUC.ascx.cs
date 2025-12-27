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
//using ServiceReference1;
using Telerik.Web.UI;
using System.Text.RegularExpressions;

public partial class Production_New_View_Palla_ProductionEntry_StyleWiseUC : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1;
    string Styles = "";
    //string BalQty = "";
    //string CurrentQty = "";
    string ColorIDs = "";
    string PrintIDs = "";
    string StylesPrintColor = "";
    string Ponumber = "";
    GGWebService CompDet = new GGWebService();
    CommanClass commn = new CommanClass();
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                if (!IsPostBack)
                {
                    // gv_SearchStyle.Visible = false;
                    DataTable Dt = new DataTable();
                    Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
                    LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                    LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
                    lbl_Permises.Text = Request.QueryString["Premises"].ToString();
                    lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                    lbl_Date.Text = Request.QueryString["Date"].ToString();

                    if (Convert.ToDateTime(lbl_Date.Text) <= DateTime.Now)
                    {

                    }
                }
            }
            catch
            {
            }
        }

    }
    #endregion

    #region Methods : BindGrid
    public void BindGrid()
    {
        try
        {
            string DeptId = "0";
            if (Request.QueryString["DeptId"] != null)
                DeptId = Request.QueryString["DeptId"].ToString();


            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[7];

            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = Request.QueryString["Department"].ToString();
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);          
            paramsToStore[5].Value = Request.QueryString["StyleID"].ToString();
         
         

            paramsToStore[6] = new SqlParameter("@DeptId", SqlDbType.VarChar);
            paramsToStore[6].Value = DeptId;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry", paramsToStore).Tables[0];

            ViewState["dt"] = dt;          
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();
            ViewState["CurrentTable"] = dt;
            
        }
        catch
        {
        }
    }
    #endregion

    #region Grid Event : Item Created
   

    protected void lnkbtn_BalQty_Click(object sender, EventArgs e)
    {           
        LinkButton lnkbtn_BalQty = (LinkButton)sender;
        GridDataItem gv_Item = (GridDataItem)lnkbtn_BalQty.NamingContainer;
        Label lbl_StyleID = (Label)gv_Item.FindControl("lbl_StyleID");
        Label lblKey_Number = (Label)gv_Item.FindControl("lblKey_Number");

        string DeptId = "0";
        if (Request.QueryString["DeptId"] != null)
            DeptId = Request.QueryString["DeptId"].ToString();

        if (Request.QueryString["LineNO"].ToString() != "0")
        {
            string url = string.Empty;                        
            url = "../../Entry/ProductionEntry_StyleWise/ProductionEntry_StyleWiseNw.aspx?Type=Style_entry&StyleID=" + lbl_StyleID.Text + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&DeptId=" + DeptId + "&Key_number=" + lblKey_Number.Text + "";                        
            string s = "window.open('" + url + "', 'popup_window322ippedDetails', 'width=1150,height=600,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        }               
    }

    protected void gv_ProdHourEntry_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label lbl_CurrentQty = ((Label)e.Item.FindControl("lbl_CurrentQty"));
            if (lbl_CurrentQty.Text != "" && lbl_CurrentQty.Text != "0")
            {                
                    e.Item.ForeColor = System.Drawing.Color.Red; //System.Drawing.ColorTranslator.FromHtml("#fe9797");
            }
        }       
    }

    protected void gv_ProdHourEntry_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        gv_ProdHourEntry.DataSource = (DataTable)ViewState["dt"];
    }
    #endregion
}