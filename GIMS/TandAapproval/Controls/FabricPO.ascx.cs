using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_FabricPO : System.Web.UI.UserControl
{
    GGWebService WService = new GGWebService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //string str = "Select R.ReqID,R.Req_no,Convert(varchar(50),R.Req_date,106) Req_date,R.Buyer,R.Merchant,R.StyleNO, R.Key_number, R.item,Sum(r.EDP_Qty) As BO_Qty,cast( round((Sum((r.Total_Qty - r.Total1)) * 100) / Sum(r.Consumption),2) as numeric(10,2)) As Extra,cast(Sum(R.Ordered_Qty) as numeric(10,2)) As Req_Qty, ";
            //str += " r.Width, rm.Remark,cast(r.Cutting_avg as  numeric(10,2)) Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,case when r.ProcessWF is null Or r.ProcessWF = '' then r.Process else r.ProcessWF end Process,R.CompCode,R.StyleID,
            // (Select Convert(varchar(15),min(First_Delivery_Date),106) FDD from STYLE_SIZE_DELIVERY inner Join Export_Order on Export_Order.KEY_NUMBER = STYLE_SIZE_DELIVERY.KEY_NUMBER  where Export_Order.Style  = R.StyleID) DeliveryDate From New_reqUe  R Left join req_remark_Fabric                       rm On R.Req_no = rm.Req_no And R.ComPCode = Rm.CompCode ";
            ////str += " where R.CompCode = '" + Session["CookieConnection"].ToString() + "' 
            //str += " Group By R.ReqID,r.Req_no,r.Req_date,r.Buyer,R.Merchant,r.StyleNO, r.key_number,r.item, r.Width, rm.Remark, r.Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process,r.ProcessWF,R.StyleID,R.CompCode Order BY  r.Req_date,R.ReqID,r.Req_no";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            //    CommandType.Text, str).Tables[0];

            hdnfilterType.Value = "P";
            bindGrid(hdnfilterType.Value);
            GV_Req.DataBind();

        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int a = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {

                TextBox txtacceptablewidth = rw.FindControl("txtacceptablewidth") as TextBox;
                TextBox txtGreywidth = rw.FindControl("txtGreywidth") as TextBox;
                TextBox txtComments = rw.FindControl("txtComments") as TextBox;
                TextBox txtFin_Width = rw.FindControl("txtFin_Width") as TextBox;
                HiddenField HReqID = rw.FindControl("HReqID") as HiddenField;
                TextBox TXTCPL = (TextBox)rw.FindControl("TXTCPL");
                Label LblCPL = (Label)rw.FindControl("lblCPLReq");
                HiddenField HFabId = (HiddenField)rw.FindControl("HFabId");
                HSelFabID.Value = HFabId.Value;
                HSelCPLValue.Value = TXTCPL.Text;
                HiddenField HHoldCPL = (HiddenField)rw.FindControl("HHoldCPL");
                HOldCpl.Value = HHoldCPL.Value;

                if (LblCPL.Text.ToUpper() == "YES" && Convert.ToDecimal(TXTCPL.Text == "" ? "0" : TXTCPL.Text) == 0)
                {
                    this.Page.ClientScript.RegisterStartupScript(typeof(TandAapproval_Controls_FabricPO), "key", "javascript:alert('Enter Shrinkage ');location.href='FabricAcceptableWidth.aspx';", true);
                    return;
                }

                string w = "N";
                if (rw["CutableWidth"].Text == txtacceptablewidth.Text)
                    w = "Y";

                if (txtacceptablewidth.Text != "" && txtFin_Width.Text != "")
                {
                    //string str = "Update req_fab Set CPL_Per=" + float.Parse(TXTCPL.Text) + ",QtyApproval = case when (isnull(Allow_Per, 0) + ISNULL(" + float.Parse(TXTCPL.Text) + ",0)) > [Extra%] and QtyApproval = 7 then 8 else QtyApproval end, ACP_MAil_flag = null,ACP_MAil_flag_Date = null, Acp_Width = '" + txtacceptablewidth.Text + "' , Acp_Width_Comments = '" + txtComments.Text + "',Acp_Grey_Width = '" + txtGreywidth.Text + "',Fin_Width = '" + txtFin_Width.Text + "' , Acp_Width_Confirm = '" + w + "', ";
                    //str += " [Extra%] = (isnull(" + float.Parse(TXTCPL.Text) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ), ";
                    //str += "  Extra_Qty = Ceiling( (Consumption + (Consumption * ((isnull(" + float.Parse(TXTCPL.Text) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) -  ((Consumption + (Consumption * ((isnull(" + float.Parse(TXTCPL.Text) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) ,"; ;
                    //str += " Total_Qty = round(Total_Qty  +  ((Consumption + (Consumption * ((isnull(" + float.Parse(TXTCPL.Text) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) -(Consumption + (Consumption * ((isnull(CPL_Per,0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) ),0)  where ID in (" + HReqID.Value + ") ";


                    string str = "Update req_fab Set CPL_Per=" + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + ", ACP_MAil_flag = null,ACP_MAil_flag_Date = null,";
                    str += " Acp_Width = '" + txtacceptablewidth.Text + "' , Acp_Width_Comments = '" + txtComments.Text + "',";
                    str += " Acp_Grey_Width = '" + txtGreywidth.Text + "',Fin_Width = '" + txtFin_Width.Text + "' , Acp_Width_Confirm = '" + w + "', ";

                    str += " [Extra%] = (isnull(" + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ), ";
                    str += "  Extra_Qty = Ceiling( (Consumption + (Consumption * ((isnull(" + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) -  ((Consumption + (Consumption * ((isnull(" + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)) + Sample_Qty) ,";
                    str += " Total_Qty = round(Total_Qty  +  ((Consumption + (Consumption * ((isnull(" + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + ",0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) -(Consumption + (Consumption * ((isnull(CPL_Per,0)  + isnull(Extra_Per,0)  + isnull(LYR_Per,0) ))/100)  + Sample_Qty) ),0)  where ID in (" + HReqID.Value + ") ";


                    a += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    str = "insert into Log_req_fab_For_Width  (EntryDate,ReqID,Acp_Width,Grey_Width,Acp_Width_Comments,Acp_Width_Confirm,UserID,Fin_Width,CPL_Per)";
                    str += " (Select GetDate(),ID,Acp_Width,Acp_Grey_Width,Acp_Width_Comments,Acp_Width_Confirm, " + Session["UID"] + ",Fin_Width ," + float.Parse((TXTCPL.Text == "" ? "0" : TXTCPL.Text)) + " from req_fab  where ID in (" + HReqID.Value + "))";
                    a += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                }

            }
        }

        // ModalPopupExtender1.Show();

        if (a > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(typeof(TandAapproval_Controls_FabricPO), "key", "javascript:alert('Updated Successfully');location.href='FabricAcceptableWidth.aspx';", true);
        }
    }
    protected void GV_Req_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox txtacceptablewidth = (TextBox)itemS.FindControl("txtacceptablewidth");
            txtacceptablewidth.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");

            TextBox txtGreywidth = (TextBox)itemS.FindControl("txtGreywidth");
            txtGreywidth.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");
            txtGreywidth.Attributes.Add("onBlur", "Chk_GreyWidth('" + itemS.ItemIndex + "')");

            TextBox txtFin_Width = (TextBox)itemS.FindControl("txtFin_Width");
            txtFin_Width.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");


            TextBox txtComments = (TextBox)itemS.FindControl("txtComments");
            TextBox TXTCPL = (TextBox)itemS.FindControl("TXTCPL");

            txtComments.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");
            TXTCPL.Attributes.Add("onchange", "ChkCPlShrinkage('" + itemS.ItemIndex + "')");

            txtComments.Attributes.Add("onfocus", "KeyP('" + itemS.ItemIndex + "')");
            txtacceptablewidth.Attributes.Add("onfocus", "KeyP('" + itemS.ItemIndex + "')");


        }
    }
    protected void GV_Req_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        bindGrid(hdnfilterType.Value);
    }
    protected void BtnDue_Click(object sender, EventArgs e)
    {

        bindGrid("N");
        hdnfilterType.Value = "N";
        BtnSave.Visible = false;
        GV_Req.DataBind();
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        {
            TextBox txtacceptablewidth = rw.FindControl("txtacceptablewidth") as TextBox;
            txtacceptablewidth.Visible = false;
            Label lblacceptablewidth = rw.FindControl("lblacceptablewidth") as Label;
            lblacceptablewidth.Visible = true;

            TextBox txtGreywidth = rw.FindControl("txtGreywidth") as TextBox;
            txtGreywidth.Visible = false;
            Label lblGreywidth = rw.FindControl("lblGreywidth") as Label;
            lblGreywidth.Visible = true;

            TextBox txtFin_Width = rw.FindControl("txtFin_Width") as TextBox;
            txtFin_Width.Visible = false;
            Label lblFinalwidth = rw.FindControl("lblFinalwidth") as Label;
            lblFinalwidth.Visible = true;

            TextBox txtComments = rw.FindControl("txtComments") as TextBox;
            txtComments.Visible = false;
            Label lblComments = rw.FindControl("lblComments") as Label;
            lblComments.Visible = true;

        }

    }
    protected void BtnDelayed_Click(object sender, EventArgs e)
    {
        bindGrid("P");
        hdnfilterType.Value = "P";
        BtnSave.Visible = true;
        GV_Req.DataBind();

        foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        {
            TextBox txtacceptablewidth = rw.FindControl("txtacceptablewidth") as TextBox;
            txtacceptablewidth.Visible = true;
            Label lblacceptablewidth = rw.FindControl("lblacceptablewidth") as Label;
            lblacceptablewidth.Visible = false;

            TextBox txtGreywidth = rw.FindControl("txtGreywidth") as TextBox;
            txtGreywidth.Visible = true;
            Label lblGreywidth = rw.FindControl("lblGreywidth") as Label;
            lblGreywidth.Visible = false;

            TextBox txtFin_Width = rw.FindControl("txtFin_Width") as TextBox;
            txtFin_Width.Visible = true;
            Label lblFinalwidth = rw.FindControl("lblFinalwidth") as Label;
            lblFinalwidth.Visible = false;

            TextBox txtComments = rw.FindControl("txtComments") as TextBox;
            txtComments.Visible = true;
            Label lblComments = rw.FindControl("lblComments") as Label;
            lblComments.Visible = false;

        }


    }
    protected void BtnComplete_Click(object sender, EventArgs e)
    {
        bindGrid("Y");
        hdnfilterType.Value = "Y";
        BtnSave.Visible = false;
        GV_Req.DataBind();
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        {
            TextBox txtacceptablewidth = rw.FindControl("txtacceptablewidth") as TextBox;
            txtacceptablewidth.Visible = false;
            Label lblacceptablewidth = rw.FindControl("lblacceptablewidth") as Label;
            lblacceptablewidth.Visible = true;

            TextBox txtGreywidth = rw.FindControl("txtGreywidth") as TextBox;
            txtGreywidth.Visible = false;
            Label lblGreywidth = rw.FindControl("lblGreywidth") as Label;
            lblGreywidth.Visible = true;

            TextBox txtFin_Width = rw.FindControl("txtFin_Width") as TextBox;
            txtFin_Width.Visible = false;
            Label lblFinalwidth = rw.FindControl("lblFinalwidth") as Label;
            lblFinalwidth.Visible = true;

            TextBox txtComments = rw.FindControl("txtComments") as TextBox;
            txtComments.Visible = false;
            Label lblComments = rw.FindControl("lblComments") as Label;
            lblComments.Visible = true;

        }
    }
    protected void All_Click(object sender, EventArgs e)
    {
        bindGrid("P,Y,N");
        hdnfilterType.Value = "P,Y,N";
        BtnSave.Visible = false;
        GV_Req.DataBind();

        foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        {
            TextBox txtacceptablewidth = rw.FindControl("txtacceptablewidth") as TextBox;
            txtacceptablewidth.Visible = false;

            Label lblacceptablewidth = rw.FindControl("lblacceptablewidth") as Label;
            lblacceptablewidth.Visible = true;

            TextBox txtGreywidth = rw.FindControl("txtGreywidth") as TextBox;
            txtGreywidth.Visible = false;

            Label lblGreywidth = rw.FindControl("lblGreywidth") as Label;
            lblGreywidth.Visible = true;

            TextBox txtFin_Width = rw.FindControl("txtFin_Width") as TextBox;
            txtFin_Width.Visible = false;

            Label lblFinalwidth = rw.FindControl("lblFinalwidth") as Label;
            lblFinalwidth.Visible = true;

            TextBox txtComments = rw.FindControl("txtComments") as TextBox;
            txtComments.Visible = false;

            Label lblComments = rw.FindControl("lblComments") as Label;
            lblComments.Visible = true;

        }
    }
    private void bindGrid(string FilterType)
    {
        //string str = "Select R.ReqID,R.Req_no,Convert(varchar(50),R.Req_date,106) Req_date,R.Buyer,R.Merchant,R.StyleNO, R.Key_number, R.item,Sum(r.EDP_Qty) As BO_Qty,cast( round((Sum((r.Total_Qty - r.Total1)) * 100) / Sum(r.Consumption),2) as numeric(10,2)) As Extra,cast(Sum(R.Ordered_Qty) as numeric(10,2)) As Req_Qty, ";
        //str += " r.Width, rm.Remark,cast(r.Cutting_avg as  numeric(10,2)) Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process From New_reqUe  R Left join req_remark_Fabric                       rm On R.Req_no = rm.Req_no And R.ComPCode = Rm.CompCode ";
        //if (FilterType != "all")
        //  str += "  and Acp_Width_Confirm = '" + FilterType  + "' ";
        //str += "   Group By R.ReqID,r.Req_no,r.Req_date,r.Buyer,R.Merchant,r.StyleNO, r.key_number,r.item, r.Width, rm.Remark, r.Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process,r.ProcessWF,R.StyleID,R.CompCode Order BY  r.Req_date,R.ReqID,r.Req_no ";

        //String str = "Select R.ReqID,R.Req_no,Convert(varchar(50),R.Req_date,106) Req_date,R.Buyer,R.Merchant,R.StyleNO, R.Key_number, R.item,Sum(r.EDP_Qty) As BO_Qty,cast( round((Sum((r.Total_Qty - r.Total1)) * 100) / Sum(r.Consumption),2) as numeric(10,2)) As Extra,cast(Sum(R.Ordered_Qty) as numeric(10,2)) As Req_Qty, ";
        //str += " r.Width, rm.Remark,cast(r.Cutting_avg as  numeric(10,2)) Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,case when r.ProcessWF is null Or r.ProcessWF = '' then r.Process else r.ProcessWF end Process,R.CompCode,R.StyleID,(Select Convert(varchar(15),min(First_Delivery_Date),106) FDD from STYLE_SIZE_DELIVERY inner Join Export_Order on Export_Order.KEY_NUMBER = STYLE_SIZE_DELIVERY.KEY_NUMBER  where Export_Order.Style  = R.StyleID) DeliveryDate From New_reqUe  R Left join req_remark_Fabric                       rm On R.Req_no = rm.Req_no And R.ComPCode = Rm.CompCode ";
        //if (FilterType != "all")
        //    str += "  where Acp_Width_Confirm = '" + FilterType + "' ";
        //str += " Group By R.ReqID,r.Req_no,r.Req_date,r.Buyer,R.Merchant,r.StyleNO, r.key_number,r.item, r.Width, rm.Remark, r.Cutting_avg, R.Fabric_type, R.Acp_Width, r.Acp_Width_Comments,r.cplReq,r.Process,r.ProcessWF,R.StyleID,R.CompCode Order BY  r.Req_date,R.ReqID,r.Req_no";

        string str = "Sp_SelectReqWidth '" + Session["CookieConnection"].ToString() + "','" + FilterType + "'";

        DataTable dtPermission = new DataTable();
        dtPermission = WService.GetPermissions("FABRICRATEUPDATION", Session["LoginName"].ToString());

        DataView Dv = dtPermission.DefaultView;

        Dv.RowFilter = " PermissionName = 'ALL' ";
        str = Dv.Count == 0 ? "Sp_SelectReqWidth '" + Session["CookieConnection"].ToString() + "','" + FilterType + "'" : "Sp_SelectReqWidth '','" + FilterType + "'";


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

        GV_Req.DataSource = dt;
    }
    protected void BtnYes_Click(object sender, EventArgs e)
    {
        //int a = 0;
        //foreach (Telerik.Web.UI.GridDataItem rw in GV_Req.MasterTableView.Items)
        //{
        //    CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
        //    if (_chkSelect.Checked)
        //    {
        //        TextBox TXTCPL = (TextBox)rw.FindControl("TXTCPL");
        //        Label LblCPL = (Label)rw.FindControl("LblCPL");
        //        HiddenField HFabId = (HiddenField)rw.FindControl("HFabId");
        //        HSelFabID.Value = HFabId.Value;
        //        HSelCPLValue.Value = TXTCPL.Text;
        //        HiddenField HHoldCPL = (HiddenField)rw.FindControl("HHoldCPL");
        //        HOldCpl.Value = HHoldCPL.Value;


        //        string str = "if exists(Select * from Fabric_Cpl where Fabric = " + HSelFabID.Value + ") update  Fabric_Cpl set CPL_Per=" + HSelCPLValue.Value + " where Fabric = " + HSelFabID.Value + " else insert into Fabric_Cpl (Fabric,CPL_Per) values( " + HSelFabID.Value + "," + HSelCPLValue.Value + ")";
        //        a += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        //        this.Page.ClientScript.RegisterStartupScript(typeof(TandAapproval_Controls_FabricPO), "key", "javascript:alert('Master Updated Successfully');location.href='FabricAcceptableWidth.aspx';", true);

        //    }
        //}
    }


}