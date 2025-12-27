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
using System.IO;

public partial class ReportView_Process : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
            {
                Response.Redirect("../Default.aspx");
            }

            if (Convert.ToString(Request.QueryString["ID"]) != "")
            {
                BindProcess(Convert.ToString(Request.QueryString["ID"]));
            }
        }
    }

    private void BindProcess(string KeyID)
    {
        DataTable dtProc = GetProcess(KeyID);
        if (dtProc.Rows.Count > 0)
        {
            //trProcess.Visible = true;
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strTable = "";
            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none;font-size:14px;'>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Qty</strong></td>";
            strTable += "</tr>";


            for (int i = 0; i < dtProc.Rows.Count; i++)
            {
                strTable += "<tr style='border-left:none;border-right:none;font-size:14px'>";
                strTable += "<td>" + dtProc.Rows[i]["PoProcessType"] + "</td>";
                strTable += "<td>&nbsp;</td>";
                strTable += "<td align='center'>" + dtProc.Rows[i]["Qty"] + "</td>";
                strTable += "</tr>";
            }

            litProcess.Text = strTable;
        }
    }

    public static DataTable GetProcess(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select * from vwConsolidate_PROC where KeyNo = '" + KeyNo + "' order by id";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        tblReport.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
}
