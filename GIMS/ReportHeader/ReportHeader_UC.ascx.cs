using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
public partial class ExportOrder_ReportHeader_ReportHeader_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public void BindReportHeader(string compcode, string Repname)
    {
        DataTable dt = new DataTable();
        string str = "select C.COMPANY,P.Address1,* from premises P inner join company C on p.companyid =C.id where p.compcode='" + compcode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];

        LblCompName.Text = dt.Rows[0]["COMPANY"].ToString();
        LblCompAddress.Text = dt.Rows[0]["Address1"].ToString();
        LblReportName.Text = Repname;

    }
}