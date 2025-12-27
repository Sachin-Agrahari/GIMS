using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;

public partial class Merchandising_SMVUpdation : System.Web.UI.Page
{
    public string TType = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                //getPermissions();
                bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString(),"Pending");
            }
            else
                Response.Redirect("../Default.aspx");
    
        }
    }

    protected void BtnPending_Click(object sender, EventArgs e)
    {
        TType = "Pending";

        Telerik.Web.UI.GridItem cmdItem = GV_SMVUpdate.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Button BtnPending = cmdItem.FindControl("BtnPending") as Button;
        BtnPending.Text = "●Pending";

        Button BtnAll = cmdItem.FindControl("BtnAll") as Button;
        BtnAll.Text = "All";
        hdnfilterType.Value = "pending";
        bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString(), TType);
    }
    protected void BtnAll_Click(object sender, EventArgs e)
    {
        TType = "All";

        Telerik.Web.UI.GridItem cmdItem = GV_SMVUpdate.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Button BtnPending = cmdItem.FindControl("BtnPending") as Button;
        BtnPending.Text = "Pending";

        Button BtnAll = cmdItem.FindControl("BtnAll") as Button;
        BtnAll.Text = "●All";
        hdnfilterType.Value = "All";
        bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString(), TType);
    }

    private void getPermissions()
    {
        DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if ((Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString()) == false) || (dt.Rows[0].ItemArray[0].ToString() == ""))
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_SMVUpdate.MasterTableView.Items)
            {
                CheckBox _chSelect = (CheckBox)rw.FindControl("CHK_Select");
                Telerik.Web.UI.RadTextBox _txtSMV = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_SMV");
                Telerik.Web.UI.RadTextBox _txtEffPer = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Eff");
                objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtxtSMV", String.Concat("'", _txtSMV.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtxtEffPer", String.Concat("'", _txtEffPer.ClientID, "'"));
                
            }
        }

    private void bindEmbroideryGrid(string compcode, string Key_Number,string Type)
    {
        try
        {
            List<merchandiseEntity> le = new List<merchandiseEntity>();
            le = merchandising.BIND_SMV_UPDATION_EMBROIDRYS(compcode, Key_Number, Type);            
            GV_Embroidery.AllowCustomPaging = false;
            GV_Embroidery.DataSource = le;
            GV_Embroidery.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }


    protected void GV_ChallanOut_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {

    }
    protected void GV_ChallanOut_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        //List<merchandiseEntity> le = new List<merchandiseEntity>();
        //if (Session["UserProfile"].ToString() == "ADMIN")
        //{
        //    le = merchandising.BIND_SMV_UPDATION(Session["CookieConnection"].ToString());
        //}
        //else
        //{
        //    le = merchandising.BIND_SMV_UPDATION_FOR_USER(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        //}
        //GV_ChallanOut.DataSource = le;      
    }
    protected void GV_ChallanOut_DataBound(object sender, EventArgs e)
    {

    }

    private void bindGrid(string compcode, string LoginName, string Type)
    {
        try
        {
            List<merchandiseEntity> le = new List<merchandiseEntity>();
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                le = merchandising.BIND_SMV_UPDATION(compcode);
            }
            else
            {
                le = merchandising.BIND_SMV_UPDATION_FOR_USER(compcode, LoginName);
            }

            if (Type != "All")
            {          
                GV_SMVUpdate.AllowCustomPaging = false;
                GV_SMVUpdate.DataSource = le.Where(x => x.SMV == "0") ;
                GV_SMVUpdate.DataBind();
                //GV_ChallanOut.AllowCustomPaging = false;
                //GV_ChallanOut.DataSource = le.Where(x => x.SMV == "0");
                //GV_ChallanOut.DataBind();
            }
            else
            {
                GV_SMVUpdate.AllowCustomPaging = false;
                GV_SMVUpdate.DataSource = le;
                GV_SMVUpdate.DataBind();
                //GV_ChallanOut.AllowCustomPaging = false;
                //GV_ChallanOut.DataSource = le;
                //GV_ChallanOut.DataBind();
            }

           
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }

    }
    protected void BTN_UpdateAcc_Click(object sender, EventArgs e)
    {
        string IPAdd = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (IPAdd == "")
            IPAdd = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        string USerName = System.Web.HttpContext.Current.Request.ServerVariables["LOGON_USER"];        
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Embroidery.MasterTableView.Items)
        {
            Telerik.Web.UI.RadTextBox TB_ERate = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_ERate");
            merchandising.Update_SMVAccessory(LblKeyNo.Text, rw.Cells[3].Text, Session["CookieConnection"].ToString(), Convert.ToDouble(TB_ERate.Text), USerName, IPAdd, IPAdd);            
        }

        bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString(), TType);
    }
    protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {

         int countUpdates = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_SMVUpdate.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                Telerik.Web.UI.RadTextBox _txtSMV = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_SMV");
                Telerik.Web.UI.RadTextBox _txtEffPer = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Eff");
                Telerik.Web.UI.RadTextBox TB_IE_Target = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_IE_Target");

                //Telerik.Web.UI.RadTextBox TB_Cutting = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Cutting");
                //Telerik.Web.UI.RadTextBox TB_Sewing = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Sewing");
                //Telerik.Web.UI.RadTextBox TB_EmbroideryMachine = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_EmbroideryMachine");
                //Telerik.Web.UI.RadTextBox TB_EmbroideryHAND = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_EmbroideryHAND");
                //Telerik.Web.UI.RadTextBox TB_EmbroideryCOMPUTER = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_EmbroideryCOMPUTER");
                //Telerik.Web.UI.RadTextBox TB_Finishing = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Finishing");
                //Telerik.Web.UI.RadTextBox TB_Washing = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Washing");
                //Telerik.Web.UI.RadTextBox TB_Packing = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Packing");


                TextBox TB_Cutting = (TextBox)rw.FindControl("TB_Cutting");
                TextBox TB_Sewing = (TextBox)rw.FindControl("TB_Sewing");
                TextBox TB_EmbroideryMachine = (TextBox)rw.FindControl("TB_EmbroideryMachine");
                TextBox TB_EmbroideryHAND = (TextBox)rw.FindControl("TB_EmbroideryHAND");
                TextBox TB_EmbroideryCOMPUTER = (TextBox)rw.FindControl("TB_EmbroideryCOMPUTER");
                TextBox TB_Finishing = (TextBox)rw.FindControl("TB_Finishing");
                TextBox TB_Washing = (TextBox)rw.FindControl("TB_Washing");
                TextBox TB_Packing = (TextBox)rw.FindControl("TB_Packing");

                Label _lbl_KeyNo = (Label)rw.FindControl("lbl_KeyNo");
                string IPAdd = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (IPAdd == "")
                    IPAdd = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                string USerName = System.Web.HttpContext.Current.Request.ServerVariables["LOGON_USER"];

                if (_chkSelect.Checked)
                {
                    countUpdates++;
                    merchandising.Update_SMV(Convert.ToDouble("0"), _lbl_KeyNo.Text, Convert.ToDouble(TB_IE_Target.Text), Convert.ToDouble("0"));
                    if (TB_Cutting.Text != "")
                    merchandising.Update_SMVAccessory(_lbl_KeyNo.Text, "CUTTING", Session["CookieConnection"].ToString(), Convert.ToDouble (TB_Cutting.Text), USerName, IPAdd, IPAdd);
                    if (TB_Sewing.Text != "")
                    merchandising.Update_SMVAccessory(_lbl_KeyNo.Text, "Sewing", Session["CookieConnection"].ToString(),Convert.ToDouble ( TB_Sewing.Text), USerName, IPAdd, IPAdd);
                    if (TB_Finishing.Text != "")
                    merchandising.Update_SMVAccessory(_lbl_KeyNo.Text, "Finishing", Session["CookieConnection"].ToString(), Convert.ToDouble (TB_Finishing.Text), USerName, IPAdd, IPAdd);
                    if (TB_Washing.Text != "")
                    merchandising.Update_SMVAccessory(_lbl_KeyNo.Text, "Washing", Session["CookieConnection"].ToString(), Convert.ToDouble (TB_Washing.Text), USerName, IPAdd, IPAdd);
                    if (TB_Packing.Text != "")
                    merchandising.Update_SMVAccessory(_lbl_KeyNo.Text, "Packing", Session["CookieConnection"].ToString(), Convert.ToDouble (TB_Packing.Text), USerName, IPAdd, IPAdd);                    
                }
           }

            if (countUpdates > 0)
            {
                bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString(), TType);
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('SMV Updated Successfully.');", true);                     
            }
       
    }    

    protected void GV_SMVUpdate_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<merchandiseEntity> le = new List<merchandiseEntity>();
        if (Session["UserProfile"].ToString() == "ADMIN")
        {

            GridColumn column = GV_SMVUpdate.MasterTableView.GetColumnSafe("styleNo");
            string ty =  column.CurrentFilterValue ;

            if (ty != "")
            {
                string str = "Select Distinct CompCode from Export_ORder inner Join Style on Style.Id = Export_ORder.Style where Style.StyleNO = '" + ty + "' and Key_Number Not like 'SO%'  and Key_Number Not like 'JO%' ";

                DropDownList DDL_Premisis = (DropDownList)Master.FindControl("DDL_Premisis"); ;

                Session["CookieConnection"] = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0].Rows[0][0].ToString();
                DDL_Premisis.SelectedValue = GetCompCode_PremisesID(Session["CookieConnection"].ToString()).Trim();

                Telerik.Web.UI.GridItem cmdItem = GV_SMVUpdate.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
                Button BtnPending = cmdItem.FindControl("BtnPending") as Button;
                BtnPending.Text = "Pending";

                Button BtnAll = cmdItem.FindControl("BtnAll") as Button;
                BtnAll.Text = "●All";
                hdnfilterType.Value = "All";
            }

            le = merchandising.BIND_SMV_UPDATION(Session["CookieConnection"].ToString());
        }
        else
        {
            le = merchandising.BIND_SMV_UPDATION_FOR_USER(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        }
        GV_SMVUpdate.DataSource = le;
    }

    public String GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and CompCode='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["ID"].ToString();
    }

    protected void GV_SMVUpdate_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            RadTextBox txtBx = (RadTextBox)dataItem.FindControl("TB_SMV");
            int index = dataItem.ItemIndex;
            if(txtBx != null)
            txtBx.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + txtBx.ClientID + "','" + index + "',number1);");

            RadTextBox TB_Eff = (RadTextBox)dataItem.FindControl("TB_Eff");
            if (TB_Eff != null)
                TB_Eff.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Eff.ClientID + "','" + index + "',number1);");

            RadTextBox TB_IE_Target = (RadTextBox)dataItem.FindControl("TB_IE_Target");
            if (TB_IE_Target != null)
                TB_IE_Target.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_IE_Target.ClientID + "','" + index + "',number1);");

            //RadTextBox TB_Cutting = (RadTextBox)dataItem.FindControl("TB_Cutting");
            TextBox TB_Cutting = (TextBox)dataItem.FindControl("TB_Cutting");
            if (TB_Cutting != null)
            TB_Cutting.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Cutting.ClientID + "','" + index + "',number1);");

            //RadTextBox TB_Sewing = (RadTextBox)dataItem.FindControl("TB_Sewing");
            TextBox TB_Sewing = (TextBox)dataItem.FindControl("TB_Sewing");
            if (TB_Sewing != null)
            TB_Sewing.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Sewing.ClientID + "','" + index + "',number1);");

            //RadTextBox TB_Finishing = (RadTextBox)dataItem.FindControl("TB_Finishing");
            TextBox TB_Finishing = (TextBox)dataItem.FindControl("TB_Finishing");
            if (TB_Finishing != null)
            TB_Finishing.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Finishing.ClientID + "','" + index + "',number1);");

            //RadTextBox TB_Washing = (RadTextBox)dataItem.FindControl("TB_Washing");
            TextBox TB_Washing = (TextBox)dataItem.FindControl("TB_Washing");
            if (TB_Washing != null)
            TB_Washing.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Washing.ClientID + "','" + index + "',number1);");

            //RadTextBox TB_Packing = (RadTextBox)dataItem.FindControl("TB_Packing");
            TextBox TB_Packing = (TextBox)dataItem.FindControl("TB_Packing");
            if (TB_Packing != null)
            TB_Packing.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + TB_Packing.ClientID + "','" + index + "',number1);");
            
        } 
        if (e.Item.FindControl("lbl_SampleSMV") != null)
        {
            Label _lbl_SampleSMV = (Label)e.Item.FindControl("lbl_SampleSMV");
            if (_lbl_SampleSMV.Text == "0")
                _lbl_SampleSMV.Text = "";
            else
            {
                _lbl_SampleSMV.Text = Convert.ToDouble(_lbl_SampleSMV.Text).ToString("0.00");
            }

        }
    }

    protected void GV_SMVUpdate_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {

        if (e.CommandName == "KeyNO")
        {
            string KeyNo = e.CommandArgument.ToString();
            bindEmbroideryGrid(Session["CookieConnection"].ToString(), KeyNo, "P");
            LblAccessory.Text = "Embroidery";
            LblKeyNo.Text = KeyNo;
            ModalPopupExtender1.Show();
        }
        else if (e.CommandName.ToUpper() == "OTHER")
        {
            string KeyNo = e.CommandArgument.ToString();
            bindEmbroideryGrid(Session["CookieConnection"].ToString(), KeyNo, "O");
            LblAccessory.Text = "Other";
            LblKeyNo.Text = KeyNo;
            ModalPopupExtender1.Show();
        }

    }
}
