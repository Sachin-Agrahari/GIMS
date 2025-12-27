using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;

public partial class TandAapproval_TNA_logDetails : System.Web.UI.Page
{
    public int logID
    {
        get
        {
            if (ViewState["logID"] == null)
            {
                return 0;
            }
            return (int)ViewState["logID"];
        }
        set
        {
            if (this.logID != value)
            {

            }
            ViewState["logID"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["logID"] != null)
        {
            if (Request.QueryString["logID"].Contains("~"))
            {
                string[] str = Request.QueryString["logID"].Split('~');
                logID = Convert.ToInt32(str[0].ToString());
                lblName.Text = str[1].ToString();
            }
            else
            {
                logID = Convert.ToInt32(Request.QueryString["logID"].ToString());
            }
        }

        if (!IsPostBack)
        {
            //bindGrid_GV_PlannedDateLog();
            bindGrid_GV_StatusChangeLog();
        }
    }
    //private void bindGrid_GV_PlannedDateLog()
    //{
    //    try
    //    {

    //        List<TandAentity> le = new List<TandAentity>();
    //        le = TimeNAction.Get_TandA_Revise_Log(this.logID);
    //        GV_PlannedDateLog.DataSource = le;
    //        GV_PlannedDateLog.DataBind();

    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write(ex.ToString());
    //    }
    //}

    private void bindGrid_GV_StatusChangeLog()
    {
        try
        {

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Log_Status(this.logID);
            GV_StatusChangeLog.DataSource = le;
            GV_StatusChangeLog.DataBind();

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}
