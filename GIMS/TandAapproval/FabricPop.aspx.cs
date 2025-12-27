using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class TandAapproval_FabricPop : System.Web.UI.Page
{

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["MailEnable"] == null)
            {
                var Username = Session["LoginName"].ToString();

                DataTable dtt = WService.GetPermissions("ADMIN", Username);

                DataView Dv = dtt.DefaultView;
                Dv.RowFilter = " PermissionName = 'COSTING' ";
                if (Dv.Count == 0)
                {
                    return;
                }
            }

            //Control ctrl = LoadControl("~\\TandAapproval\\FabricPop.aspx");

            if (Request.QueryString["Key1"].ToString() == "F")
            {

                DvdPop.Style.Add("Width", "700px");
                User_FabricSummary1.BindGrid(Request.QueryString["Key"].ToString());
                Production1.Visible = false;
                User_FabricSummary1.Visible = true;
                User_AccSummary1.Visible = false;
                Title1.Text = "Facric Summary";
                lbl_Style.Text = ((HiddenField)User_FabricSummary1.FindControl("hd_Style")).Value;
            }
            else if (Request.QueryString["Key1"].ToString() == "A")
            {
                DvdPop.Style.Add("Width", "610px");
                User_AccSummary1.BindGrid(Request.QueryString["Key"].ToString(), "A");
                Production1.Visible = false;
                User_FabricSummary1.Visible = false;
                User_AccSummary1.Visible = true;
                Title1.Text = "Accessory Summary";
                lbl_Style.Text = ((HiddenField)User_AccSummary1.FindControl("hd_Style")).Value;
            }
            else
            {
                HiddenField HProd_Key = (HiddenField)Production1.FindControl("HProd_Key");
                HProd_Key.Value = Request.QueryString["Key"].ToString();
                Production1.LodProduction(Request.QueryString["Key"].ToString());
                Production1.Visible = true;
                User_FabricSummary1.Visible = false;
                User_AccSummary1.Visible = false;
                Title1.Text = "Production Summary";
                lbl_Style.Text = ((HiddenField)Production1.FindControl("hd_Style")).Value;
            }

            lblKeyNum.Text = Request.QueryString["Key"].ToString();

            //lblBoQty.Text = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
            //    , " Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + lblKeyNum.Text + "'").ToString();

            lblBoQty.Text = "0";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                , " Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + lblKeyNum.Text + "'").Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                lblBoQty.Text = row["OrderQty"].ToString();
            }

        }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["Key1"].ToString() == "F")
        {
            User_FabricSummary1.ExportToExcel(Request.QueryString["Key"].ToString());


        }
        else if (Request.QueryString["Key1"].ToString() == "A")
        {
            User_AccSummary1.ExportToExcel(Request.QueryString["Key"].ToString(), "A");

        }
        else
        {
            Production1.ExportToExcel(Request.QueryString["Key"].ToString());

        }
    }
}
