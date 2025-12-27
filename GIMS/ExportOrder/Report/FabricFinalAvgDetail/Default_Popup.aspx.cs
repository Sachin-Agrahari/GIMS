using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_FabricFinalAvgDetail_Default_Popup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string ID = Request.QueryString["StyleFabID"].ToString();
            string AvgType = Request.QueryString["AvGType"].ToString();
            int fabric = 0, print = 0, color = 0, quality = 0; string process = "", StyleId = "0";
            if (Request.QueryString["fabric"] != null)
                fabric = int.Parse(Request.QueryString["fabric"].ToString());
            if (Request.QueryString["print"] != null)
                print = int.Parse(Request.QueryString["print"].ToString());
            if (Request.QueryString["color"] != null)
                color = int.Parse(Request.QueryString["color"].ToString());
            if (Request.QueryString["quality"] != null)
                quality = int.Parse(Request.QueryString["quality"].ToString());

            if (Request.QueryString["process"] != null)
                process = Request.QueryString["process"].ToString();

            if (Request.QueryString["StyleId"] != null)
                StyleId = Request.QueryString["StyleId"].ToString();

            FabricFinalAvgDet1.BinDGrid(ID, AvgType, fabric, print, color, quality, process, StyleId);
        }
    }
}