using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_Ordered_Detail : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindTable(string KeyNo,string Rate)
    {
        DataTable dt = TimeNAction.GetBOMDtls(KeyNo);


        //if (dt.Rows[0]["SpecSheetID"].ToString() != "")
        //{
        //    imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //    imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";

        //}
        GV__BOM.DataSource = dt;
        GV__BOM.DataBind();

    }
}