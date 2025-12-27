using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Net;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Data;


public partial class ExportOrder_UpDation_FabricCPLAvgUpdation_FabrciAvgCplWUpdation : System.Web.UI.UserControl
{
    public Globle Gr = new Globle();
    CommanClass commanclass = new CommanClass();
    static string Key_number = "";
    static string Challan_number = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            string Style = "0";
            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();

            if (Request.QueryString["keyNo"] != null)
                BindGrid_FF(Request.QueryString["keyNo"].ToString(), "", "", Style);
        }  
    }

    protected void grd_ProductionAvg_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
         ///   DropDownList ddl = (DropDownList)e.Item.FindControl("ddl_CutUom");
          //  Label lblcutuom = (Label)e.Item.FindControl("lblcutuom");
          //  ddl.SelectedValue = lblcutuom.Text;
         //   DropDownList ddl_CutPalla = (DropDownList)e.Item.FindControl("ddl_Palla");
          //  Label lblEndPalla = (Label)e.Item.FindControl("lblEndPalla");
          //  ddl_CutPalla.SelectedValue = ((lblEndPalla.Text == "") ? "0" : "1");
            string str = string.Empty;
        }
    }

    protected void LblChallanNo_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton ll = (LinkButton)sender;
            GridDataItem Index = (GridDataItem)ll.NamingContainer;
            LinkButton LblChallanNo = (LinkButton)Index.FindControl("LblChallanNo");
            HiddenField hidkeyNo = (HiddenField)Index.FindControl("hidkeyNo");
            // BindGrid_FF(lblkeyNo.Text, lblordername.Text, ch_ord_no);
            BindGrid_FF(hidkeyNo.Value, "cutting order", LblChallanNo.Text,"0");
            Key_number = hidkeyNo.Value;
            Challan_number = LblChallanNo.Text;
            pnlmain.CssClass = "display";          
        }
        catch { }
    }

    #region BindANdSaveFinalAvg
    public void BindGrid_FF(string key_number, string OrderName, string Ch_ord_no, string Style)
    {       
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = key_number;
        param[1] = new SqlParameter("@Ch_ord_no", SqlDbType.VarChar);
        param[1].Value = Ch_ord_no;
        param[2] = new SqlParameter("@Style", SqlDbType.VarChar);
        param[2].Value = Style;

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Cutting_Bom_Show_FIT]", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            grd_ProductionAvg.DataSource = dt;
            grd_ProductionAvg.DataBind();
            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Not Found, BOM not saved Properly.');", true);
            DataTable dtempty = new DataTable();
            grd_ProductionAvg.DataSource = dtempty;
            grd_ProductionAvg.Rebind();
        }
    }

    bool Save_AfterFF()
    {
       
        int checkPp = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        string softUserName = Request.UserHostAddress; //commanclass.GetComputer_LanIP();
        try
        {
            for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
            {
                Label id = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyle_fab_ID");

                Label lblStyleID = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleID");

                TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
                TextBox lblFIT_Width = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblFIT_Width");
               // DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
                TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
                Label lblFinalAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblFinalAvg");
               // Label lbl_RevisedCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lbl_RevisedCutAvg"); //Prod Avg
              //  Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
                Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
                Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
                Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
                Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
                Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
                Label lblkeyNoFF = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoFF");
                Label lblMatType = (Label)grd_ProductionAvg.Items[i].FindControl("lblMatType");
                Label lblSizeID = (Label)grd_ProductionAvg.Items[i].FindControl("lblSizeID");
             //   Label lblPP_Width = (Label)grd_ProductionAvg.Items[i].FindControl("lblPP_Width");
          //      Label lblcutuom = (Label)grd_ProductionAvg.Items[i].FindControl("lblcutuom"); //final UOM
                Label lblunitId = (Label)grd_ProductionAvg.Items[i].FindControl("lblunitId");  //UOM
                TextBox txtWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtWastage");
                TextBox txt_cplwastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txt_cplwastage");
                //************************************************************************Update Into Style_Fabric
                //if (ChkLock.Checked == true)
              //  {
                   
                //}

                SqlParameter[] param = new SqlParameter[16];                

                param[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param[0].Value = lblkeyNoFF.Text;

                param[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));

                param[2] = new SqlParameter("@CPl_Wastage", SqlDbType.Float);
                param[2].Value = Convert.ToDecimal((txt_cplwastage.Text == "") ? 0 : Convert.ToDecimal(txt_cplwastage.Text));

                param[3] = new SqlParameter("@CutWastage", SqlDbType.Float);
                param[3].Value = Convert.ToDecimal((txtWastage.Text == "") ? 0 : Convert.ToDecimal(txtWastage.Text));
                
                param[4] = new SqlParameter("@fabric", SqlDbType.Int);
                param[4].Value = Convert.ToInt32((lblfabid.Text == "") ? 0 : Convert.ToInt32(lblfabid.Text));

                param[5] = new SqlParameter("@print", SqlDbType.Int);
                param[5].Value = Convert.ToInt32((lblprintid.Text == "") ? 0 : Convert.ToInt32(lblprintid.Text));

                param[6] = new SqlParameter("@colour", SqlDbType.Int);
                param[6].Value = Convert.ToInt32((lblcolourid.Text == "") ? 0 : Convert.ToInt32(lblcolourid.Text));

                param[7] = new SqlParameter("@quality", SqlDbType.Int);
                param[7].Value = Convert.ToInt32((lblqualityId.Text == "") ? 0 : Convert.ToInt32(lblqualityId.Text));

                param[8] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param[8].Value = lblProcessFabric.Text ;
                
                param[9] = new SqlParameter("@uom", SqlDbType.Int);
                param[9].Value = Convert.ToInt32((lblunitId.Text == "") ? 0 : Convert.ToInt32(lblunitId.Text));

                param[10] = new SqlParameter("@Fin_Width", SqlDbType.VarChar);
                param[10].Value = lblFIT_Width.Text;

                param[11] = new SqlParameter("@mode", SqlDbType.Int);
                param[11].Value = "1";

                param[12] = new SqlParameter("@matType", SqlDbType.VarChar);
                param[12].Value = lblMatType.Text;

                param[13] = new SqlParameter("@SizeID", SqlDbType.VarChar);
                param[13].Value = lblSizeID.Text;

                param[14] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param[14].Value = id.Text;

                param[15] = new SqlParameter("@StyleID", SqlDbType.Int);
                param[15].Value = lblStyleID.Text;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFITAvg", param);
             
                //************************************************************************Insert Into Style_Fabric_Avg_log
                SqlParameter[] param5 = new SqlParameter[23];
                param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param5[0].Value = id.Text;
                param5[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param5[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));
                param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param5[2].Value = Convert.ToInt32(lblFIT_Width.Text);

                param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param5[3].Value = Convert.ToInt32(lblunitId.Text);

                param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
                param5[4].Value = UserName;

                param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
                param5[5].Value = Session["LoginName"].ToString();

                param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
                param5[6].Value = softUserName;

                param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param5[7].Value = lblkeyNoFF.Text;
                param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
                param5[8].Value = "";
                param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
                param5[9].Value = lbltimecheck.Text;

                param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
                param5[10].Value = Convert.ToInt32(lblfabid.Text);

                param5[11] = new SqlParameter("@print", SqlDbType.Int);
                param5[11].Value = Convert.ToInt32(lblprintid.Text);

                param5[12] = new SqlParameter("@colour", SqlDbType.Int);
                param5[12].Value = Convert.ToInt32(lblcolourid.Text);

                param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
                param5[13].Value = Convert.ToInt32(lblqualityId.Text);

                param5[14] = new SqlParameter("@uom", SqlDbType.Int);
                param5[14].Value = Convert.ToInt32(lblunitId.Text);

                param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param5[15].Value = lblProcessFabric.Text;

                param5[16] = new SqlParameter("@mode", SqlDbType.Int);
                param5[16].Value = "13";
                param5[17] = new SqlParameter("@CutWastage", SqlDbType.Decimal);
                param5[17].Value = Convert.ToDecimal(((txtWastage.Text.Trim() == "") ? "0" : txtWastage.Text.Trim()));

                param5[18] = new SqlParameter("@CPl_Wastage", SqlDbType.Decimal);
                param5[18].Value = Convert.ToDecimal((txt_cplwastage.Text.Trim() == "") ? "0" : txt_cplwastage.Text.Trim());

                param5[19] = new SqlParameter("@Average_Status", SqlDbType.VarChar);
                param5[19].Value = "FIT";

                param5[20] = new SqlParameter("@matType", SqlDbType.VarChar);
                param5[20].Value = lblMatType.Text;

                param5[21] = new SqlParameter("@SizeID", SqlDbType.VarChar);
                param5[21].Value = lblSizeID.Text;

                param5[22] = new SqlParameter("@StyleID", SqlDbType.Int);
                param5[22].Value = lblStyleID.Text;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFITAvg", param5);
                //}
                //**********************Check If Cutting_Details_PP Record Found

                String str = "update Export_ORder Set Fit_Lock = 'Y' where Key_NUmber = '" + lblkeyNoFF.Text + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }
        }
        catch { }
        if (checkPp > 0)
            return true;
        else
            return false;
    }
    #endregion
    protected void btnFinalSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (SessionCheck() == true)
            {

            }
            else
            {
                return;
            }
            

            if (CheckAfterFFBlank(grd_ProductionAvg) == true)
            {
                if (Save_AfterFF() == true)
                {                    
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Saved Successfully.');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", " $('#divFitClosuer').dialog('close');", true);

                      //  BindGridAfterSave();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Some Error Occured!Please Try Again.');", true);

                }
            }
            else
            {
                return;
            }

        }
        catch { }

    }

    bool SaveAfterChallanFF(string Challan_Number, string Key_Number, string Type)
    {
        int res = 0;
        try
        {
            string Style = "0";
            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();

            res = commanclass.Update_StyleAvgLog_new(lbltimecheck.Text, Challan_Number, Key_Number, Type, Style);
            for (int i = 0; i < lstStyle_fabId_y.Items.Count; i++)
            {
                SqlParameter[] param1 = new SqlParameter[3];
                param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param1[0].Value = Convert.ToInt32(lstStyle_fabId_y.Items[i].ToString());
                param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                param1[1].Value = "4";
                param1[2] = new SqlParameter("@StyleID", SqlDbType.Int);
                param1[2].Value = Style;
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
            }

            for (int i = 0; i < lstStyle_fabId_N.Items.Count; i++)
            {
                SqlParameter[] param1 = new SqlParameter[3];
                param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param1[0].Value = Convert.ToInt32(lstStyle_fabId_N.Items[i].ToString());
                param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                param1[1].Value = "2";
                param1[2] = new SqlParameter("@StyleID", SqlDbType.Int);
                param1[2].Value = Style;
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
            }
            SqlParameter[] param2 = new SqlParameter[4];
            param2[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param2[0].Value = Key_Number;
            param2[1] = new SqlParameter("@dep_id", SqlDbType.Int);
            param2[1].Value = 3;
            param2[2] = new SqlParameter("@mode", SqlDbType.Int);
            param2[2].Value = "9";
            param2[3] = new SqlParameter("@StyleID", SqlDbType.Int);
            param2[3].Value = Style;
            res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param2);
            //Update Min Avg

            string str = string.Empty;
            str = " Sp_Cutting_Mean_Avg '" + Challan_Number + "', 'FINAL_AVG' ";
            res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //end Min Avg
            //Final Insert into Production_key_number
            SqlParameter[] param3 = new SqlParameter[5];
            param3[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param3[0].Value = Key_Number;
            param3[1] = new SqlParameter("@dep_id", SqlDbType.Int);
            param3[1].Value = "3";
            param3[2] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            param3[2].Value = Challan_Number;
            param3[3] = new SqlParameter("@mode", SqlDbType.Int);
            param3[3].Value = "10";
            param3[4] = new SqlParameter("@StyleID", SqlDbType.Int);
            param3[4].Value = Style;
            res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param3);
        }
        catch { }
        if (res > 0)
            return true;
        else
            return false;
    }
    bool CheckAfterFFBlank(RadGrid grd)
    {
        bool flag = false;
        for (int i = 0; i < grd.Items.Count; i++)
        {
            TextBox txtwidth = (TextBox)grd.Items[i].FindControl("lblwidth");
           // DropDownList ddl_cutUOM = (DropDownList)grd.Items[i].FindControl("ddl_cutUOM");
            TextBox txtFinalAvg = (TextBox)grd.Items[i].FindControl("txtFinalAvg");
            TextBox txtWastage = (TextBox)grd.Items[i].FindControl("txtWastage");
          //  DropDownList ddl_endPalla = (DropDownList)grd.Items[i].FindControl("ddl_Palla");
           // Label lblCutAvg = (Label)grd.Items[i].FindControl("lbl_RevisedCutAvg");
            TextBox txt_cplwastage = (TextBox)grd.Items[i].FindControl("txt_cplwastage");

            HiddenField HCheckWastage = (HiddenField)grd.Items[i].FindControl("HCheckWastage");
            HiddenField HCheckcplWastage = (HiddenField)grd.Items[i].FindControl("HCheckcplWastage");
           // Label lblPurchaseUnit = (Label)grd.Items[i].FindControl("lblPurchaseUnit");
            if (txt_cplwastage.Text.Trim() == "0" || txt_cplwastage.Text.Trim() == "")
                txt_cplwastage.Text = "0";
            if (txtWastage.Text.Trim() == "0" || txtWastage.Text.Trim() == "")
                txtWastage.Text = "0";
            //if ((Regex.IsMatch(txtFinalAvg.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtWastage.Text, "[ ^ 0-9]")) )
            //{
            //    flag = true;
            //}
            //else
            //{
            //    return false;
            //}
           // if (lblPurchaseUnit.Text != "KGS")
            //{
            //    if (txtwidth.Text.Trim() == "" || txtwidth.Text.Trim() == "0" || Convert.ToInt32(txtwidth.Text) < 0)
            //    {
            //        flag = false;
            //        return false;
            //    }
            //}
            //else if (ddl_cutUOM.SelectedValue == "0")
            //{
            //    flag = false;
            //    return false;
            //}
            if (txtFinalAvg.Text.Trim() == "0" || txtFinalAvg.Text.Trim() == "")
            {
                flag = false;
                return false;
            }
            if (Convert.ToDecimal(txtWastage.Text.Trim()) < 1)
            {
                if (Convert.ToDecimal(HCheckWastage.Value) < 1)
                    txtWastage.Text = "1";
            }

            if (Convert.ToDecimal(txtWastage.Text.Trim()) > 30)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Layer/Fabric Wastage cant`t be greater than 30 % ');", true);

                flag = false;
                return false;
            }
            
            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) < 0)
            {
                if (Convert.ToDecimal(HCheckcplWastage.Value) < 1)
                    txt_cplwastage.Text = "1";
            }

            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) > 30)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CPL/Shrinkage Wastage cant`t be greater than 30 % ');", true);
                flag = false;
                return false;
            }
            else
                flag = true;

            //int result;   
        }
        if (flag == true)
            return true;
        else
            return false;

    }

    bool SessionCheck()
    {
        bool flag = false;
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expires!Please Re-Login To Continue');", true);
            flag = false;
        }
        else
        {
            flag = true;
        }
        return flag;
    }

    protected void btnclose_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close", " $('#divFitClosuer').dialog('close');", true);
    }
}