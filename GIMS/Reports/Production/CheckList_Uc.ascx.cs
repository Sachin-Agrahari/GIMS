using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
public partial class Reports_Production_CheckList_Uc : System.Web.UI.UserControl
{
    CommanClass cobj = new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            try
            {
                txtFromDt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtToDt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                FillJobber();
                FillBuyer();
                FillCOmpany(Session["CookieConnection"].ToString());
                FillParty();
            }
            catch { }
        }
    }
    #region BindMethods
    void FillJobber()
    {
        DataTable dt = cobj.FillJob_CheckList();
        if (dt.Rows.Count>0)
        {

            lstfirst.DataSource = dt;
            lstfirst.DataTextField = "JOB";
            lstfirst.DataValueField = "COde";
            lstfirst.DataBind();
        }
    }
    void FillBuyer()
    {
        DataTable dt = cobj.FillBuyer();
        if (dt.Rows.Count>0)
        {
            DataRow dr = dt.NewRow();
            dr["Alias"] = "-Select-";
            dr["id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddl_Buyer.DataSource = dt;
            ddl_Buyer.DataTextField = "Alias";
            ddl_Buyer.DataValueField = "Id";
            ddl_Buyer.DataBind();
        }  
    }
    void FillStyle(string Buyer)
    {
       
        DataTable dt = cobj.FillStyle(Buyer);
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr["STYLENO"] = "-Select-";
            dr["id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddl_Style.Items.Clear();
            ddl_Style.DataSource = dt;
            ddl_Style.DataTextField = "STYLENO";
            ddl_Style.DataValueField = "id";
            ddl_Style.DataBind();
        }
    }
#endregion
    protected void btnNext_Click(object sender, EventArgs e)
    {
        try
        {
            if (lstfirst.Items.Count>0)
            {
                lstTo.Items.Add(new ListItem(lstfirst.SelectedItem.Text,lstfirst.SelectedValue));
                lstfirst.Items.RemoveAt(lstfirst.SelectedIndex);
            }

        }
        catch { }
    }
    protected void btnNextMulti_Click(object sender, EventArgs e)
    {
        if (lstfirst.Items.Count>0)
        {
            lstTo.Items.Clear();
            for (int i = 0; i < lstfirst.Items.Count; i++)
            {
                // lstTo.Items.Add(lstfirst.Items[i].ToString());
                lstTo.Items.Add(new ListItem(lstfirst.Items[i].ToString(), lstfirst.Items[i].Value));

            }
            lstfirst.Items.Clear();
        }
    }
    protected void btnPrev_Click(object sender, EventArgs e)
    {
       try
       {
           if (lstTo.Items.Count > 0)
           {

               lstfirst.Items.Add(new ListItem(lstTo.SelectedItem.Text, lstTo.SelectedValue));
               lstTo.Items.RemoveAt(lstTo.SelectedIndex);
           }
       }
       catch { }
    }
    protected void btnPrevMulti_Click(object sender, EventArgs e)
    {
        try
        {
            if (lstTo.Items.Count > 0)
            {
                lstfirst.Items.Clear();
                for (int i = 0; i < lstTo.Items.Count; i++)
                {
                    //lstfirst.Items.Add(lstTo.Items[i].ToString());
                    lstfirst.Items.Add(new ListItem(lstTo.Items[i].ToString(), lstTo.Items[i].Value));
                }
                lstTo.Items.Clear();
            }  
        }
        catch { }
    }
    protected void btnExpand_Click(object sender, EventArgs e)
    {

        //if (panel1.CssClass == "Pnl_Show")
        //{
        //    panel1.CssClass = "Pnl";
        //    btnExpand.Text = "Expand";
        //}
            
        //else
        //{
        //    panel1.CssClass = "Pnl_Show";
        //    btnExpand.Text = "Hide";
        //}
          
    }
    protected void ddl_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {
       try
       {
           if (ddl_Buyer.SelectedValue != "0")
               FillStyle(ddl_Buyer.SelectedValue);
           else if (ddl_Buyer.SelectedValue == "0")
               ddl_Style.Items.Clear();
              
       }
       catch { }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtFromDt.Text.Trim()!="" && txtToDt.Text.Trim()!="" && lstTo.Items.Count>0)
            {
                string JobCode = string.Empty;
                string compcode = string.Empty;
              
                for (int i = 0; i < lstTo.Items.Count; i++)
                {
                    if (JobCode == "")
                        JobCode = lstTo.Items[i].Value;
                    else
                        JobCode = JobCode + "," + lstTo.Items[i].Value;
                }

                foreach(ListItem lst in chkcompany.Items)
                {
                    if (lst.Selected==true)
                    {
                        compcode = compcode + ","  + lst.Value;
                    }
                }
                compcode = compcode.TrimStart(',');
                compcode = compcode.Trim();
                string styleName,style,BuyerName,Buyer,Fabric,Print,Colour,Quality,key_Number,Edp_Number,Party,Unit=""; 
                styleName = ((ddl_Style.Text == "") ? "" : ddl_Style.SelectedItem.Text);
                style = ((ddl_Style.SelectedValue == "" || ddl_Style.SelectedValue=="0") ? "0" : ddl_Style.SelectedValue);
                BuyerName = ((ddl_Buyer.SelectedValue == "0") ? "" : ddl_Buyer.SelectedItem.Text);
                Buyer = ((ddl_Buyer.SelectedValue == "" || ddl_Buyer.SelectedValue=="0") ? "0" : ddl_Buyer.SelectedValue);
                Fabric = ((ddl_Fabric.SelectedValue == "" || ddl_Fabric.SelectedValue=="0") ? "0" : ddl_Fabric.SelectedValue);
                Print = ((ddl_Print.SelectedValue == "" || ddl_Print.SelectedValue=="0") ? "0" : ddl_Print.SelectedValue);
                Colour = ((ddl_Colour.SelectedValue == "" || ddl_Colour.SelectedValue=="0") ? "0" : ddl_Colour.SelectedValue);
                Quality = ((ddl_Quality.SelectedValue == "" || ddl_Quality.SelectedValue=="0") ? "0" : ddl_Quality.SelectedValue);
                key_Number = ((ddl_KeyNo.SelectedValue == "--Select--" || ddl_KeyNo.SelectedValue == "0") ? "0" : ddl_KeyNo.SelectedValue);
                Edp_Number = ((ddl_EdpNo.SelectedValue == "--Select--" || ddl_EdpNo.SelectedValue == "0") ? "0" : ddl_EdpNo.SelectedValue);
                Party = ((ddl_Party.SelectedValue == "" || ddl_Party.SelectedValue=="0") ? "0" : ddl_Party.SelectedValue);
                Unit = ((ddl_Unit.SelectedValue == "0" || ddl_Unit.SelectedValue=="") ? "0" : ddl_Unit.SelectedValue);
                Unit = Unit.Trim();
                string Url = string.Empty;
                string mode = string.Empty;
                if (style == "0" && Unit == "0" && Party=="0")
                    mode = "4";
                else if (style == "0" && Unit != "0")
                    mode = "2";
                else if (Party != "0" && style == "0" && Unit == "0")
                    mode = "5";
                else if (style != "0" && Edp_Number != "0")
                    mode = "6";
                else if (style != "0" && Fabric != "0" && Edp_Number != "0" && key_Number != "0" && Quality != "0")
                    mode = "1";
                else if (style != "0")
                    mode = "3";
                Url = "CheckListViewReport.aspx?Style=" + style + "&StyleNo=" + styleName + "&Buyer=" + Buyer + "&Buyer_name=" + BuyerName + " &DtFrom=" + txtFromDt.Text + "&DtTo=" + txtToDt.Text + "&JobCode=" + JobCode + "&compcode=" + compcode + "&Fabric=" + Fabric + "&Print=" + Print + "&Colour=" + Colour + "&Quality=" + Quality + "&Key_Number=" + key_Number + "&Edp_Number=" + Edp_Number + "&Party=" + Party + "&Unit=" + Unit + "&mode=" + mode + "";

                string s = "window.open('" + Url + "', 'popup_window32ippedDetailsSize2', 'width=850,height=1000,left=250,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
              //  ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true); //To Close Current Popup Windows

                ////Page.ClientScript.RegisterStartupScript(update1.GetType(), "Script", s, true);
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "Script", s, true);

            }
        }
        catch { }
    }
    public DataTable FillAdvanceDropDown(string compcode,string style,string Buyer,string Fabric,string Print, string COlour, string Quality,int mode)
    {
        SqlParameter[] param = new SqlParameter[8];
        param[0] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[0].Value = compcode;
        param[1] = new SqlParameter("@style", SqlDbType.VarChar);
        param[1].Value = style;
        param[2] = new SqlParameter("@buyer", SqlDbType.VarChar);
        param[2].Value = Buyer;
        param[3] = new SqlParameter("@Fabric", SqlDbType.VarChar);
        param[3].Value = Fabric;
        param[4] = new SqlParameter("@print", SqlDbType.VarChar);
        param[4].Value = Print;
        param[5] = new SqlParameter("@colour", SqlDbType.VarChar);
        param[5].Value = COlour;
        param[6] = new SqlParameter("@quality", SqlDbType.VarChar);
        param[6].Value = Quality;
        param[7] = new SqlParameter("@mode", SqlDbType.Int);
        param[7].Value = mode;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindCheckListItem", param).Tables[0];
        return dt;
    }
    protected void ddl_Style_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if ( ddl_Style.SelectedValue !="0")
            {
                string compcode = string.Empty;
                compcode = Session["CookieConnection"].ToString();
                DataTable dtfabric = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue,  ddl_Fabric.SelectedValue , ddl_Print.SelectedValue, ddl_Colour.SelectedValue,ddl_Colour.SelectedValue, 1);
                if (dtfabric.Rows.Count > 0)  //Fabric
                {
                    DataRow dr = dtfabric.NewRow();
                    dr["FABRIC"] = "--Select--";
                    dtfabric.Rows.InsertAt(dr, 0);
                    ddl_Fabric.Items.Clear();
                    ddl_Fabric.DataTextField = "FABRIC";
                    ddl_Fabric.DataValueField = "id";
                    ddl_Fabric.DataSource = dtfabric;
                    ddl_Fabric.DataBind();
                }
                else
                {
                    ddl_Fabric.Items.Clear();
                }
                DataTable dtPrint = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 2);
                if (dtPrint.Rows.Count > 0)  //Print
                {
                    DataRow dr = dtPrint.NewRow();
                    dr["Name"] = "--Select--";
                    dtPrint.Rows.InsertAt(dr, 0);
                    ddl_Print.Items.Clear();
                    ddl_Print.DataTextField = "Name";
                    ddl_Print.DataValueField = "id";
                    ddl_Print.DataSource = dtPrint;
                    ddl_Print.DataBind();
                }
                else
                {
                    ddl_Print.Items.Clear();
                }

                DataTable dtColour = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 3);
                if (dtColour.Rows.Count > 0)  //Colour
                {
                    DataRow dr = dtColour.NewRow();
                    dr["Name"] = "--Select--";
                    dtColour.Rows.InsertAt(dr, 0);
                    ddl_Colour.Items.Clear();
                    ddl_Colour.DataTextField = "Name";
                    ddl_Colour.DataValueField = "id";
                    ddl_Colour.DataSource = dtColour;
                    ddl_Colour.DataBind();
                }
                else
                {
                    ddl_Colour.Items.Clear();
                }

                DataTable dtQuality = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 4);
                if (dtQuality.Rows.Count > 0)  //Quality
                {

                    DataRow dr = dtQuality.NewRow();
                    dr["QUALITY"] = "--Select--";
                    dtQuality.Rows.InsertAt(dr, 0);
                    ddl_Quality.Items.Clear();
                    ddl_Quality.DataTextField = "QUALITY";
                    ddl_Quality.DataValueField = "id";
                    ddl_Quality.DataSource = dtQuality;
                    ddl_Quality.DataBind();
                }
                else
                {
                    ddl_Quality.Items.Clear();
                }
                DataTable dtKeyNumber = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 12);
                if (dtKeyNumber.Rows.Count > 0)  //KeyNumber
                {
                    DataRow dr = dtKeyNumber.NewRow();
                    dr["KEY_NUMBER"] = "--Select--";
                    dtKeyNumber.Rows.InsertAt(dr, 0);
                    ddl_KeyNo.Items.Clear();
                    ddl_KeyNo.DataTextField = "KEY_NUMBER";
                    ddl_KeyNo.DataValueField = "KEY_NUMBER";
                    ddl_KeyNo.DataSource = dtKeyNumber;
                    ddl_KeyNo.DataBind();
                }
                else
                {
                    ddl_KeyNo.Items.Clear();
                }
                DataTable dtedpNo = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 11);
                if (dtedpNo.Rows.Count > 0)  //EdpNumber
                {

                    DataRow dr = dtedpNo.NewRow();
                    dr["EDP_NUMBER"] = "--Select--";
                    dtedpNo.Rows.InsertAt(dr, 0);
                    ddl_EdpNo.Items.Clear();
                    ddl_EdpNo.DataTextField = "EDP_NUMBER";
                    ddl_EdpNo.DataValueField = "EDP_NUMBER";
                    ddl_EdpNo.DataSource = dtedpNo;
                    ddl_EdpNo.DataBind();
                }
                else
                {
                    ddl_EdpNo.Items.Clear();
                }

                DataTable dtParty = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 8);
                if (dtParty.Rows.Count > 0)  //Party
                {

                    DataRow dr = dtParty.NewRow();
                    dr["NAME"] = "--Select--";
                    dtParty.Rows.InsertAt(dr, 0);
                    ddl_Party.Items.Clear();
                    ddl_Party.DataTextField = "NAME";
                    ddl_Party.DataValueField = "id";
                    ddl_Party.DataSource = dtParty;
                    ddl_Party.DataBind();
                }
                else
                {
                    ddl_Party.Items.Clear();
                }

                DataTable dtUnit = FillAdvanceDropDown(compcode, ddl_Style.SelectedValue, ddl_Buyer.SelectedValue, ddl_Fabric.SelectedValue, ddl_Print.SelectedValue, ddl_Colour.SelectedValue, ddl_Colour.SelectedValue, 10);
                if (dtUnit.Rows.Count > 0)  //Unit
                {

                    DataRow dr = dtUnit.NewRow();
                    dr["PREMISES"] = "--Select--";
                    dtUnit.Rows.InsertAt(dr, 0);
                    ddl_Unit.Items.Clear();
                    ddl_Unit.DataTextField = "PREMISES";
                    ddl_Unit.DataValueField = "CompCode";
                    ddl_Unit.DataSource = dtUnit;
                    ddl_Unit.DataBind();
                }
                else
                {
                    ddl_Unit.Items.Clear();
                }
            }
            else
            {
                ddl_Fabric.Items.Clear();
                ddl_Print.Items.Clear();
                ddl_Colour.Items.Clear();
                ddl_Quality.Items.Clear();
                ddl_KeyNo.Items.Clear();
                ddl_EdpNo.Items.Clear();
                ddl_Party.Items.Clear();
                ddl_Unit.Items.Clear();
                FillCOmpany(Session["CookieConnection"].ToString());
                FillParty();
            }
        }
        catch { }
    }
    protected   void FillCOmpany(string compcode)
    {
        DataTable dt = FillAdvanceDropDown(compcode, "", "", "", "", "", "", 9);

        if (dt.Rows.Count>0)
        {
            chkcompany.DataTextField = "PREMISES";
            chkcompany.DataValueField = "CompCode";
            chkcompany.DataSource = dt;
            chkcompany.DataBind();
            foreach (ListItem item in chkcompany.Items)
            {
                if (item.Value.Trim() ==compcode.Trim())
                {
                    item.Selected = true;
                }
            }
            DataRow dr = dt.NewRow();
            dr["PREMISES"] = "--Select--";
            dt.Rows.InsertAt(dr, 0);
            ddl_Unit.DataTextField = "PREMISES";
            ddl_Unit.DataValueField = "CompCode";
            ddl_Unit.DataSource = dt;
            ddl_Unit.DataBind();
        }
       
    }
    protected void FillParty()
    {
         DataTable dt = FillAdvanceDropDown("", "", "", "", "", "", "", 7);

         if (dt.Rows.Count > 0)
         {
             ddl_Party.DataTextField = "NAME";
             ddl_Party.DataValueField = "party";
             DataRow dr = dt.NewRow();
             dr["NAME"] = "--Select--";
             dt.Rows.InsertAt(dr, 0);
             ddl_Party.Items.Clear();
             ddl_Party.DataSource = dt;
             ddl_Party.DataBind();
         }
    }

}