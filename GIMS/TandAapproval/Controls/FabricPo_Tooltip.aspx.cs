using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_FabricPo_Tooltip : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            string BO = Request.QueryString["BO"].ToString();
            string Avg = Request.QueryString["Avg"].ToString();
            string Req = Request.QueryString["Req"].ToString();
            string Extra = Request.QueryString["Extra"].ToString();
            string ExtraQty = Request.QueryString["ExtraQty"].ToString();
            string Total = Request.QueryString["Total"].ToString();

            lbl_BO.Text = BO ;
            lbl_Avg.Text = Avg ;
            lbl_Req.Text = Req ;
            lbl_Extra.Text = Extra ;
            lbl_ExtraQty.Text = ExtraQty;
            lbl_TotalQty.Text = Total;
        

        }
    }
}