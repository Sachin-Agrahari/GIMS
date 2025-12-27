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

public partial class ExportOrder_Report_Issue_Challan_IssueChallan : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string MatType = Request.QueryString["MatType"].ToString();
            string challno = Request.QueryString["ChallanNo"].ToString();

            Issue_ChallanUC1.BindPrintCopy(MatType, challno);
          

        }
    }


}