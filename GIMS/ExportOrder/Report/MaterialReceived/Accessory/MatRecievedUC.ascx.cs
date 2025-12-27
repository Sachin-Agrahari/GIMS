using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_MaterialReceived_Accessory_MatRecievedUC : System.Web.UI.UserControl
{
    public static string compcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                compcode = Session["CookieConnection"].ToString();
            }

        }
    }

    public void BindGrid(int Buyer, int style, string Process, int SFabID, int AccId, int TypeID, int SizeID, int ColorID)
    {
        try
        {            

            string str = "sp_selectAccMaterialRecived " + Buyer + "," + style + ",'" + compcode + "','" + Process + "'," + SFabID + "," + AccId + "," + TypeID + "," + SizeID + "," + ColorID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ViewState["dt"] = dt;

            GVAccMatRec.DataSource = dt;
            GVAccMatRec.DataBind();
            lbl_Heading.Text = "Accessory Material Received";
            lbl_Style.Text = "<Span style='font-family:Calibri;font-size:14px;font-weight:bold'>Style : </span><Span style='font-family:Calibri;font-size:14px'>" + dt.Rows[0]["STYLENO"].ToString() + "</span>";

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
}