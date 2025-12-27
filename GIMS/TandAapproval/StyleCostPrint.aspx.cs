using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;
using System.Web.Util;
using System.IO;
public partial class TandAapproval_StyleCostPrint : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        HiddenField KeyNumber = (HiddenField)StyleCostPrint1.FindControl("Key_Number");
        HiddenField HeadData = (HiddenField)StyleCostPrint1.FindControl("HeadData");
        KeyNumber.Value = Request.QueryString["Key"];
        HeadData.Value = "1";
        ViewState["KeyNumber"] = Request.QueryString["Key"];
        StyleCostPrint1.BindCosting();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
       // StyleCostPrint1.export();
        DataTable dt = new DataTable();
        string str = " Sp_ORderSummarydata '" + ViewState["KeyNumber"] +"'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),CommandType.Text , str).Tables[0];
        DataGrid1.DataSource = dt;
        DataGrid1.DataBind();

        if (DataGrid1.Rows.Count > 0)
        {       

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            DataGrid1.Visible = true;
            DataGrid1.AllowPaging = false;
            DataGrid1.HeaderRow.Style.Add("background-color", "#6B696B");
            DataGrid1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            DataGrid1.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }
    }



    protected void img_ShippedDetails_Click(object sender, ImageClickEventArgs e)
    {
        string url = "ShippedDetails.aspx?&Key_Number=" + ViewState["KeyNumber"].ToString() + "";
        string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void img_OCR_Click(object sender, ImageClickEventArgs e)
    {
        string url = "../ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + ViewState["KeyNumber"].ToString() + "";
        //string url = "ShippedDetails.aspx?&Key_Number=" + ViewState["KeyNumber"].ToString() + "";
        string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=880,height=630,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
}
