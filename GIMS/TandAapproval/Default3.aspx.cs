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
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;


public partial class TandAapproval_Default3 : System.Web.UI.Page
{
    ////protected void Page_Load(object sender, EventArgs e)
    ////{

      
    ////        textBox.Attributes.Add("onfocus", "Chk_Select()");
       
    ////    //    string str = "Select R.ReqID,R.Req_no,Convert(varchar(50),R.Req_date,106) Req_date,R.Buyer,R.Merchant,R.StyleNO, R.Key_number, R.item,Sum(r.EDP_Qty) As BO_Qty,cast( round((Sum((r.Total_Qty - r.Total1)) * 100) / Sum(r.Consumption),2) as numeric(10,2)) As Extra,cast(Sum(R.Ordered_Qty) as numeric(10,2)) As Req_Qty, ";
    ////    //    str += " r.Width, rm.Remark,cast(r.Cutting_avg as  numeric(10,2)) Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process From New_reqUe  R Left join req_remark_Fabric                       rm On R.Req_no = rm.Req_no And R.ComPCode = Rm.CompCode ";
    ////    //    str += " where R.CompCode = 'GG236'  Group By R.ReqID,r.Req_no,r.Req_date,r.Buyer,R.Merchant,r.StyleNO, r.key_number,r.item, r.Width, rm.Remark, r.Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process  ";
    ////    //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
    ////    //        CommandType.Text, str).Tables[0];

    ////    //    RadGrid1.DataSource = dt;
    ////    //    RadGrid1.DataBind();
    ////    //}
    ////   // ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "MyFun1", "ShowTimePopup();", true);
    ////   // Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "ShowDatePopup()", true);
    ////    //RadDatePicker1.Focus();
    ////   // rdpMinDate.DatePopupButton.Focus();
    ////  //  rdpMinDate.Calendar.Visible = true;
        
    ////   // rdpMinDate.ShowPopupOnFocus = chkShowPopupOnFocus.Checked;
        

    ////        //   DP_StatusDate.DatePopupButton.Visible = true;
    ////    //

    ////    //LiteralControl literal = new LiteralControl();

    ////    //literal.Text = "<iframe name='we' id='12'  frameborder='no' scrolling='no' onload='javascript:resizeIframe(this);'  width='1180px'  src='StyleCostPrint.aspx?HeadData=0' style='left:0; '></iframe>";

    ////    //div1.Controls.Add(literal);

    //// //   EDPSize1.keyID = 1;
    ////  //  iframe.Attributes.Add("src", "StyleCostPrint.aspx");
    ////}

    protected int NumberOfControls
    {
        get { return (int)ViewState["NumControls"]; }
        set { ViewState["NumControls"] = value; }
    }

    private void Page_Load(object sender, System.EventArgs e)
    {
        if (!Page.IsPostBack)
            //Initiate the counter of dynamically added controls
            this.NumberOfControls = 0;
        else
            //Controls must be repeatedly be created on postback
            this.createControls();
    }

    // This routine creates the controls and assigns a generic ID
    private void createControls()
    {
        int count = this.NumberOfControls;

        for (int i = 0; i < count; i++)
        {
            TextBox tx = new TextBox();
            tx.ID = "ControlID_" + i.ToString();
            //Add the Controls to the container of your choice
            Page.Controls.Add(tx);
        }
    }

    // example of dynamic addition of controls
    // note the use of the ViewState variable
    private void addSomeControl()
    {
        TextBox tx = new TextBox();
        tx.ID = "ControlID_" + NumberOfControls.ToString();

        Page.Controls.Add(tx);
        this.NumberOfControls++;
    }


    //protected override void OnPreRender(EventArgs e)
    //{
    //    base.OnPreRender(e);
    //    ClientScriptManager objScript = Page.ClientScript;

    //    //hdnTotalRecords.Value = "0";


    //        //objScript.RegisterArrayDeclaration("arrStatusDt", String.Concat("'", _DP_StatusDate.ClientID, "'"));
    //    objScript.RegisterArrayDeclaration("arrTargetDt", String.Concat("'", rdpMinDate.ClientID, "'"));
       
     
  
    //}
    protected void LnkPReq_Click(object sender, EventArgs e)
    {
      //  RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
        //windowProcess.VisibleOnPageLoad = true;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
     
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "ShowDatePopup()", true);
        //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "MyFun1", "ShowDatePopup();", true);
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
