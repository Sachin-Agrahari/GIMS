using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Telerik.Web.UI;
public partial class Purchase_Entry_RequsitionDetail_Fab_MaterialReceived_DefaultUC : System.Web.UI.UserControl
{
    public static string LoginCompCode = "";
    public static string LoginName = "";
    public static string Buyer = "";
    public static string FabID = "";
    public static string PrintID = "";
    public static string ColorID = "";
    public static string QualityID = "";
    public static string Style = "";
    public static string Process = "";
    public static string Key_Number = "";
    public static string style_fab_id = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                LoginCompCode = Session["CookieConnection"].ToString();
                LoginName = Session["LoginName"].ToString();
                Buyer = Request.QueryString["Buyer"].ToString().Replace('/', '&');
                FabID = Request.QueryString["FabID"].ToString();
                PrintID = Request.QueryString["PrintID"].ToString();
                ColorID = Request.QueryString["ColorID"].ToString();
                QualityID = Request.QueryString["QualityID"].ToString();
                Style = Request.QueryString["Style"].ToString();
                Process = Request.QueryString["Process"].ToString();
                Key_Number = Request.QueryString["Key_Number"].ToString();
                style_fab_id = Request.QueryString["SF_ID"].ToString();
                BindGrid();

                lbl_Heading.Text = "Material Received";
                lbl_Style.Text = "<Span style='font-family:Calibri;font-size:14px;font-weight:bold'>Style : </span><Span style='font-family:Calibri;font-size:14px'>" + Style + "</span>";

            }

        }
    }


    private void BindGrid()
    {
        try
        {
            string str = "sp_selectMaterialRecived '" + Buyer + "','" + Style + "','" + LoginCompCode + "','" + Process + "','" + Key_Number + "','"
                + FabID + "','" + PrintID + "','" + ColorID + "','" + QualityID + "','" + style_fab_id + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ViewState["dt"] = dt;
            gv_MatRec.DataSource = dt;
            gv_MatRec.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void gv_MatRec_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        string str = "sp_selectMaterialRecived '" + Buyer + "','" + Style + "','" + LoginCompCode + "','" + Process + "','" + Key_Number + "','" + FabID
            + "','" + PrintID + "','" + ColorID + "','" + QualityID + "','" + style_fab_id + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        gv_MatRec.DataSource = dt;
    }
}