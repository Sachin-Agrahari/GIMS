using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data;

public partial class TandAapproval_ExpectedCloserDate : System.Web.UI.Page
{
    public int OrderID
    {
        get
        {
            if (ViewState["ID"] == null)
            {
                return 0;
            }
            return (int)ViewState["ID"];
        }
        set
        {
            if (this.OrderID != value)
            {
            }
            ViewState["ID"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["ID"] != null)
        {
            OrderID = Convert.ToInt32(Request.QueryString["ID"].ToString());
        }
        if (!IsPostBack)
        {
            getRemarks();
        }
    }
    private void getRemarks()
    {
        try
        {
            DataTable dt = GetExpectedCloserDate(this.OrderID);
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["Ex_Closure_dt"].ToString().Trim() != "01/01/1900 12:00:00 AM" && dt.Rows[0]["Ex_Closure_dt"].ToString().Trim()!="1/1/1900 12:00:00 AM")
                {
                    DP_HDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["Ex_Closure_dt"]);
                }
                
                lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
                lblActivity.Text = dt.Rows[0]["act_name"].ToString();
            }
        }
        catch (Exception ex)
        {            
            Response.Write(ex.ToString());
        }
    }

    protected void BTN_Save_Click(object sender, EventArgs e)
    {
        if (DP_HDate.SelectedDate ==null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "javascript:alert('Please Select Expected Cliser Date');", true);
            return;
        }
        int i1 = Update_TandA_ExpectedCloserDate(this.OrderID, DP_HDate.SelectedDate.Value);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "self.parent.deactivateWindow();", true);
    }

    public int Update_TandA_ExpectedCloserDate(int ID, DateTime ExpectedCloserdt)
    {
        string qry = "update ORDERWISE set Ex_Closure_dt='" + ExpectedCloserdt + "' where ID='" + ID + "'";
        int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry);
        return a;
    }
    public static DataTable GetExpectedCloserDate(int ID)
    {
        string strget = "select ORDERWISE.ID,style.STYLENO,Activity.act_name,isnull(ORDERWISE.Ex_Closure_dt,'1/1/1900') as Ex_Closure_dt from  ORDERWISE INNER JOIN ACTIVITY ON ORDERWISE.ACT_NAME=ACTIVITY.ID INNER JOIN STYLE ON ORDERWISE.style_nO=Style.ID  ";
        strget += " where ORDERWISE.ID='" + ID + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;
    }
}
