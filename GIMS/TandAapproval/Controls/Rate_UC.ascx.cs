using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;

public partial class TandAapproval_Controls_Rate_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string[] str_Key_Numbers = (string[])Session["Ratepath"];

        string str = "Select distinct Rate from grn_fab where Key_Number = '" + str_Key_Numbers[0] + "' and fabric ='" + str_Key_Numbers[1] + "' ";
        str += " and [Print]='" + str_Key_Numbers[2] + "' and Colour='" + str_Key_Numbers[3] + "'  and quality='" + str_Key_Numbers[4] + "' and [status] in('Fresh','Cash','')";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataList1.DataSource = dt;
        DataList1.DataBind();

    }
}