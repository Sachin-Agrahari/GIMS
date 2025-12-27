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

public partial class ReportView_TrimMaterial : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetTrimDrill("12-3269");
            grv_MS.DataBind();
        }
    }
    public DataTable GetTrimDrill(string keynumber)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "Select * from tbl_BuyerWisePerformance where compcode='" + keynumber + "' and isnull(REVISEDATE, TARGETDATE)<= GETDATE()";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringLin"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }

    public static DataTable GetTrimStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select distinct * from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
}
