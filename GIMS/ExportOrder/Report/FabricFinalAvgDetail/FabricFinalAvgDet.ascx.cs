using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Net;
using System.Text.RegularExpressions;

public partial class ExportOrder_Report_FabricFinalAvgDetail_FabricFinalAvgDet_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public Globle Gr = new Globle();
    CommanClass commanclass = new CommanClass();
    static string Key_number = "";
    static string Challan_number = "";

    public void BinDGrid(string StyleFabId, string Avg_type, int fabric, int print, int color, int quality, string process, string StyleId)
    {
        try
        {
            //string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //DataView dv = dt.AsDataView();
            //dv.RowFilter = "Fabricid = " + fabric + " and Printid = " + print + " and Colorid  = " + color + " and Qualityid  = " + quality + " and Process = '" + process + "'";
            //GvFabFinalDet.DataSource = dv.ToTable(); 
            //GvFabFinalDet.DataBind();

            HFabric.Value = fabric.ToString();
            HPrint.Value = print.ToString();
            Hcolor.Value = color.ToString();
            HQuality.Value = quality.ToString();

            string str = " Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'," + StyleId + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            DataView dv = dt.AsDataView();
            string filtter = "Fabricid = " + fabric + " and Printid = " + print + " and Colorid  = " + color + " and Qualityid  = " + quality
                + " and Process = '" + process + "'";
            dv.RowFilter = filtter;

            GvFabFinalDet.DataSource = dv.ToTable();
            GvFabFinalDet.DataBind();

            // lblTotalQty.Text = dt.Compute("sum(Qty)", filtter).ToString();
            Single QtyAvg = Convert.ToSingle(dt.Compute("sum(QtyAvg)", filtter).ToString());


            GridFooterItem footerItem = (GridFooterItem)GvFabFinalDet.MasterTableView.GetItems(GridItemType.Footer)[0];
            Label lblTotal_Bal_Qty_Rec = (Label)footerItem.FindControl("lblTotal_Bal_Qty_Rec");
            Label lblTotalQtyAvg = (Label)footerItem.FindControl("lblTotalQtyAvg");
            Label lblTotalWastage = (Label)footerItem.FindControl("lblTotalWastage");
            Label lblTotalFabWastage = (Label)footerItem.FindControl("lblTotalFabWastage");
            Label lblTotalCPl_Qty = (Label)footerItem.FindControl("lblTotalCPl_Qty");
            Label LblMinWastage = (Label)footerItem.FindControl("LblMinWastage");
            Label LblMinCPL = (Label)footerItem.FindControl("LblMinCPL");
            Label lblMeanAvg = (Label)footerItem.FindControl("lblMeanAvg");


            //  lbl_TSalary.Text = dt.Compute("sum(Salary)", "1=1").ToString();
            lblTotal_Bal_Qty_Rec.Text = Gr.ConvertToFloat(dt.Compute("sum(Qty)", filtter).ToString(), 1);
            lblTotalQtyAvg.Text = Gr.ConvertToFloat(dt.Compute("sum(QtyAvg)", filtter).ToString(), 1);
            lblTotalWastage.Text = Gr.ConvertToFloat(dt.Compute("sum(WastageQty)", filtter).ToString(), 1);
            lblTotalFabWastage.Text = Gr.ConvertToFloat(dt.Compute("sum(FabricQtyWithWastage)", filtter).ToString(), 1);
            lblTotalCPl_Qty.Text = Gr.ConvertToFloat(dt.Compute("sum(CPLQty)", filtter).ToString(), 1);

            LblMinCPL.Text = Gr.ConvertToFloat((float.Parse(Gr.ConvertToFloat(dt.Compute("sum(CPLWasteQty)", filtter).ToString(), 2)) / float.Parse(lblTotal_Bal_Qty_Rec.Text)).ToString(), 1);
            //  LblMeanAvgWastage.Text =(float.Parse(lblTotalQtyAvg.Text) /float.Parse(lblTotal_Bal_Qty_Rec.Text)).ToString();
            lblMeanAvg.Text = (Gr.ConvertToFloat((QtyAvg / Convert.ToSingle(lblTotal_Bal_Qty_Rec.Text)).ToString(), 2)).ToString();
            LblMinWastage.Text = Gr.ConvertToFloat((float.Parse(Gr.ConvertToFloat(dt.Compute("sum(WasteQty)", filtter).ToString(), 2)) / float.Parse(lblTotal_Bal_Qty_Rec.Text)).ToString(), 1);

        }
        catch { }
    }

    public void BinDGrid(string StyleFabId, string Avg_type)
    {
        try
        {
            string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            GvFabFinalDet.DataSource = dt;
            GvFabFinalDet.DataBind();

            //  lblTotalQty.Text = dt.Compute("sum(Qty)", "").ToString();
            // Single QtyAvg = Convert.ToSingle(dt.Compute("sum(QtyAvg)", "").ToString());
            // lblMeanAvg.Text = (Math.Round(QtyAvg / Convert.ToSingle(lblTotalQty.Text), 2)).ToString();
        }
        catch { }

    }

    protected void grd_ProductionAvg_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            DropDownList ddl = (DropDownList)e.Item.FindControl("ddl_CutUom");
            Label lblcutuom = (Label)e.Item.FindControl("lblcutuom");
            ddl.SelectedValue = lblcutuom.Text;
            DropDownList ddl_CutPalla = (DropDownList)e.Item.FindControl("ddl_Palla");
            Label lblEndPalla = (Label)e.Item.FindControl("lblEndPalla");
            ddl_CutPalla.SelectedValue = ((lblEndPalla.Text == "") ? "0" : "1");
            string str = string.Empty;
        }
    }

    protected void LblChallanNo_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please login first to update record');", true);
                return;
            }
            LinkButton ll = (LinkButton)sender;
            GridDataItem Index = (GridDataItem)ll.NamingContainer;
            LinkButton LblChallanNo = (LinkButton)Index.FindControl("LblChallanNo");
            HiddenField hidkeyNo = (HiddenField)Index.FindControl("hidkeyNo");

            // BindGrid_FF(lblkeyNo.Text, lblordername.Text, ch_ord_no);
            BindGrid_FF(hidkeyNo.Value, "cutting order", LblChallanNo.Text);
            Key_number = hidkeyNo.Value;
            Challan_number = LblChallanNo.Text;
            pnlmain.CssClass = "display";
            ShowUserInfoModalPopUp.Show();
        }
        catch { }
    }


    protected void lblQty_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please login first to update record');", true);
                return;
            }
            LinkButton ll = (LinkButton)sender;
            GridDataItem Index = (GridDataItem)ll.NamingContainer;
            LinkButton LblChallanNo = (LinkButton)Index.FindControl("LblChallanNo");

            string str = "Select top 1 party,CompCode from Production where Ch_Ord_No ='" + LblChallanNo.Text + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (ds.Tables[0].Rows.Count > 0)
            {
                string StyleId = "0";
                if (Request.QueryString["StyleId"] != null)
                    StyleId = Request.QueryString["StyleId"].ToString();

                string ppt = Request.Url.Authority;
                
                //string url = "http://" + ppt + "/Production_New/Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=3&ProcessName=CUTTINGRECEIVED&Jobber=" + ds.Tables[0].Rows[0]["party"].ToString() + "&ChOrdNo=" + LblChallanNo.Text + "&Premises=" + ds.Tables[0].Rows[0]["CompCode"].ToString() + "&Process_code=2,493,494,3,34,36&pr_ordercode=2,493,494&pr_recieveall=3,34,36&style=" + StyleId + "&ExtraChk=1";
                string url = "http://" + ppt + "/Production_New/Entry/Received/CuttingEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=3&ProcessName=CUTTINGRECEIVED&Jobber=" + ds.Tables[0].Rows[0]["party"].ToString() + "&ChOrdNo=" + LblChallanNo.Text + "&Premises=" + ds.Tables[0].Rows[0]["CompCode"].ToString() + "&Process_code=2,493,494,3,34,36&pr_ordercode=2,493,494&pr_recieveall=3,34,36&style=" + StyleId + "&ExtraChk=1";
                string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
            }

        }
        catch { }
    }

    #region BindANdSaveFinalAvg
    public void BindGrid_FF(string key_number, string OrderName, string Ch_ord_no)
    {
        string StyleId = "0";
        if (Request.QueryString["StyleId"] != null)
            StyleId = Request.QueryString["StyleId"].ToString();

        SqlParameter[] param = new SqlParameter[7];
        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = key_number;
        param[1] = new SqlParameter("@Ch_ord_no", SqlDbType.VarChar);
        param[1].Value = Ch_ord_no;
        param[2] = new SqlParameter("@Fabric", SqlDbType.Int);
        param[2].Value = int.Parse(HFabric.Value == "" ? "0" : HFabric.Value);

        param[3] = new SqlParameter("@Print", SqlDbType.Int);
        param[3].Value = int.Parse(HPrint.Value == "" ? "0" : HPrint.Value);

        param[4] = new SqlParameter("@Colour", SqlDbType.Int);
        param[4].Value = int.Parse(Hcolor.Value == "" ? "0" : Hcolor.Value);

        param[5] = new SqlParameter("@Quality", SqlDbType.Int);
        param[5].Value = int.Parse(HQuality.Value == "" ? "0" : HQuality.Value);

        param[6] = new SqlParameter("@StyleID", SqlDbType.Int);
        param[6].Value = int.Parse(StyleId);

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_FF", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            grd_ProductionAvg.DataSource = dt;
            grd_ProductionAvg.DataBind();
        }
        else
        {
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
        bool MvDataFound = false;

        try
        {
            for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
            {
                Label lblStyleId = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleId");
                Label lblStyle_Fab_ID = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyle_Fab_ID");
                TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
                DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
                TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
                Label lblFinalAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblFinalAvg");
                Label lbl_RevisedCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lbl_RevisedCutAvg"); //Prod Avg
                Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
                Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
                Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
                Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
                Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
                Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
                Label lblkeyNoFF = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoFF");
                Label lblPP_Width = (Label)grd_ProductionAvg.Items[i].FindControl("lblPP_Width");
                Label lblcutuom = (Label)grd_ProductionAvg.Items[i].FindControl("lblcutuom"); //final UOM
                Label lbluom = (Label)grd_ProductionAvg.Items[i].FindControl("lbluom");  //UOM
                TextBox txtWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtWastage");
                DropDownList ddl_EndPalla = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_Palla");
                TextBox txt_cplwastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txt_cplwastage");

                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
                param[0].Value = lblStyle_Fab_ID.Text;

                param[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));

                param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param[2].Value = Convert.ToInt32((lblWidth.Text == "") ? 0 : Convert.ToInt32(lblWidth.Text));

                param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);
                param[4] = new SqlParameter("@mode", SqlDbType.Int);
                param[4].Value = "1";

                param[5] = new SqlParameter("@EffAll", SqlDbType.Int);
                param[5].Value = (ChkExfectinAll.Checked == true ? 1 : 0);

                param[6] = new SqlParameter("@StyleID", SqlDbType.Int);
                param[6].Value = Convert.ToInt32(lblStyleId.Text);

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param);
                if (Convert.ToDecimal(txtFinalAvg.Text.Trim()) == Convert.ToDecimal(lblCutAvg.Text.Trim()))
                {
                    for (int j = 0; j < lstStyle_fabId_y.Items.Count - 1; j++)
                    {
                        if (lblStyle_Fab_ID.Text == lstStyle_fabId_y.Items[j].ToString())
                        {
                            MvDataFound = true;
                        }

                    }
                    if (MvDataFound == false)
                        lstStyle_fabId_N.Items.Add(lblStyle_Fab_ID.Text);
                }
                else
                {
                    if (Convert.ToDecimal(txtFinalAvg.Text.Trim()) == Convert.ToDecimal(lblFinalAvg.Text.Trim()))
                    {
                        lstStyle_fabId_y.Items.Add(lblStyle_Fab_ID.Text);
                    }
                    else
                    {
                        lstStyle_fabId_y.Items.Add(lblStyle_Fab_ID.Text);
                    }
                }
                //************************************************************************Insert
                SqlParameter[] param5 = new SqlParameter[21];
                param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param5[0].Value = lblStyle_Fab_ID.Text;
                param5[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param5[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));
                param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param5[2].Value = Convert.ToInt32(lblWidth.Text);

                param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param5[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);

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
                param5[14].Value = Convert.ToInt32(lbluom.Text);

                param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param5[15].Value = lblProcessFabric.Text;

                param5[16] = new SqlParameter("@mode", SqlDbType.Int);
                param5[16].Value = "5";
                param5[17] = new SqlParameter("@CutWastage", SqlDbType.Decimal);
                param5[17].Value = Convert.ToDecimal(((txtWastage.Text.Trim() == "") ? "0" : txtWastage.Text.Trim()));
                param5[18] = new SqlParameter("@cut_Type", SqlDbType.VarChar);
                param5[18].Value = ((ddl_EndPalla.SelectedItem.Text == "--Select--") ? "" : ddl_EndPalla.SelectedItem.Text);
                param5[19] = new SqlParameter("@CPl_Wastage", SqlDbType.Decimal);
                param5[19].Value = Convert.ToDecimal((txt_cplwastage.Text.Trim() == "") ? "0" : txt_cplwastage.Text.Trim());
                param5[20] = new SqlParameter("@StyleID", SqlDbType.Int);
                param5[20].Value = Convert.ToInt32(lblStyleId.Text);

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param5);
                //}
                //**********************Check If Cutting_Details_PP Record Found

                SqlParameter[] param6 = new SqlParameter[9];
                param6[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param6[0].Value = lblkeyNoFF.Text;
                param6[1] = new SqlParameter("@fabric", SqlDbType.Int);
                param6[1].Value = Convert.ToInt32(lblfabid.Text);
                param6[2] = new SqlParameter("@print", SqlDbType.Int);
                param6[2].Value = Convert.ToInt32(lblprintid.Text);
                param6[3] = new SqlParameter("@colour", SqlDbType.Int);
                param6[3].Value = Convert.ToInt32(lblcolourid.Text);
                param6[4] = new SqlParameter("@quality", SqlDbType.Int);
                param6[4].Value = Convert.ToInt32(lblqualityId.Text);
                param6[5] = new SqlParameter("@uom", SqlDbType.Int);
                param6[5].Value = Convert.ToInt32(lbluom.Text);
                param6[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param6[6].Value = lblProcessFabric.Text;
                param6[7] = new SqlParameter("@mode", SqlDbType.Int);
                param6[7].Value = "6";
                param6[8] = new SqlParameter("@StyleID", SqlDbType.Int);
                param6[8].Value = Convert.ToInt32(lblStyleId.Text);

                DataTable dtCutPP = new DataTable();
                dtCutPP = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param6).Tables[0];
                if (dtCutPP.Rows.Count > 0)  //If Found Then Update
                {
                    SqlParameter[] param7 = new SqlParameter[11];
                    param7[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param7[0].Value = lblkeyNoFF.Text;
                    param7[1] = new SqlParameter("@fabric", SqlDbType.Int);
                    param7[1].Value = Convert.ToInt32(lblfabid.Text);
                    param7[2] = new SqlParameter("@print", SqlDbType.Int);
                    param7[2].Value = Convert.ToInt32(lblprintid.Text);
                    param7[3] = new SqlParameter("@colour", SqlDbType.Int);
                    param7[3].Value = Convert.ToInt32(lblcolourid.Text);
                    param7[4] = new SqlParameter("@quality", SqlDbType.Int);
                    param7[4].Value = Convert.ToInt32(lblqualityId.Text);
                    param7[5] = new SqlParameter("@uom", SqlDbType.Int);
                    param7[5].Value = Convert.ToInt32(lbluom.Text);
                    param7[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param7[6].Value = lblProcessFabric.Text;
                    param7[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param7[7].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));
                    param7[8] = new SqlParameter("@mode", SqlDbType.Int);
                    param7[8].Value = "7";
                    param7[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                    param7[9].Value = Convert.ToDecimal((txtWastage.Text == "") ? 0 : Convert.ToDecimal(txtWastage.Text));
                    param7[10] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param7[10].Value = Convert.ToInt32(lblStyleId.Text);
                    int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param7);
                }
                else   //Insert Into Cutting_Details_PP 
                {
                    SqlParameter[] param8 = new SqlParameter[11];
                    param8[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param8[0].Value = lblkeyNoFF.Text;
                    param8[1] = new SqlParameter("@fabric", SqlDbType.Int);
                    param8[1].Value = Convert.ToInt32(lblfabid.Text);
                    param8[2] = new SqlParameter("@print", SqlDbType.Int);
                    param8[2].Value = Convert.ToInt32(lblprintid.Text);
                    param8[3] = new SqlParameter("@colour", SqlDbType.Int);
                    param8[3].Value = Convert.ToInt32(lblcolourid.Text);
                    param8[4] = new SqlParameter("@quality", SqlDbType.Int);
                    param8[4].Value = Convert.ToInt32(lblqualityId.Text);
                    param8[5] = new SqlParameter("@uom", SqlDbType.Int);
                    param8[5].Value = Convert.ToInt32(lbluom.Text);
                    param8[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param8[6].Value = lblProcessFabric.Text;
                    param8[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param8[7].Value = Convert.ToDecimal(txtFinalAvg.Text);
                    param8[8] = new SqlParameter("@mode", SqlDbType.Int);
                    param8[8].Value = "8";
                    param8[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                    param8[9].Value = Convert.ToDecimal((txtWastage.Text == "") ? 0 : Convert.ToDecimal(txtWastage.Text));
                    param8[10] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param8[10].Value = Convert.ToInt32(lblStyleId.Text);
                    int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param8);
                }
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
                SubmitAllRecord();
                //if (Save_AfterFF() == true)
                //{
                //    if (SaveAfterChallanFF(Challan_number, Key_number, "FINAL_AVG") == true)
                //    {
                //  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Saved Successfully.');", true);
                //BindGridAfterSave();
                // }
                // }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Some Error Occured!Please Try Again.');", true);

                //}



                ShowUserInfoModalPopUp.Hide();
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
            string StyleId = "0";
            if (Request.QueryString["StyleId"] != null)
                StyleId = Request.QueryString["StyleId"].ToString();

            res = commanclass.Update_StyleAvgLog_new(lbltimecheck.Text, Challan_Number, Key_Number, Type, StyleId);
            for (int i = 0; i < lstStyle_fabId_y.Items.Count; i++)
            {
                SqlParameter[] param1 = new SqlParameter[3];
                param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param1[0].Value = Convert.ToInt32(lstStyle_fabId_y.Items[i].ToString());
                param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                param1[1].Value = "4";
                param1[2] = new SqlParameter("@StyleID", SqlDbType.Int);
                param1[2].Value = Convert.ToInt32(StyleId);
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
                param1[2].Value = Convert.ToInt32(StyleId);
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
            param2[3].Value = Convert.ToInt32(StyleId);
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
            param3[1].Value = Request.QueryString["dep_id"].ToString();
            param3[2] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            param3[2].Value = Challan_Number;
            param3[3] = new SqlParameter("@mode", SqlDbType.Int);
            param3[3].Value = "10";
            param3[4] = new SqlParameter("@StyleID", SqlDbType.Int);
            param3[4].Value = Convert.ToInt32(StyleId);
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
            DropDownList ddl_cutUOM = (DropDownList)grd.Items[i].FindControl("ddl_cutUOM");
            TextBox txtFinalAvg = (TextBox)grd.Items[i].FindControl("txtFinalAvg");
            TextBox txtWastage = (TextBox)grd.Items[i].FindControl("txtWastage");
            DropDownList ddl_endPalla = (DropDownList)grd.Items[i].FindControl("ddl_Palla");
            Label lblCutAvg = (Label)grd.Items[i].FindControl("lbl_RevisedCutAvg");
            TextBox txt_cplwastage = (TextBox)grd.Items[i].FindControl("txt_cplwastage");
            Label lblPurchaseUnit = (Label)grd.Items[i].FindControl("lblPurchaseUnit");
            if (txt_cplwastage.Text.Trim() == "0" || txt_cplwastage.Text.Trim() == "")
                txt_cplwastage.Text = "0";
            if (txtWastage.Text.Trim() == "0" || txtWastage.Text.Trim() == "")
                txtWastage.Text = "0";
            if ((Regex.IsMatch(txtFinalAvg.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtWastage.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtwidth.Text, "[ ^ 0-9]")))
            {
                flag = true;
            }
            else
            {
                return false;
            }
            if (lblPurchaseUnit.Text != "KGS")
            {
                if (txtwidth.Text.Trim() == "" || txtwidth.Text.Trim() == "0" || Convert.ToSingle(txtwidth.Text) < 0)
                {
                    flag = false;
                    return false;
                }
            }
            else if (ddl_cutUOM.SelectedValue == "0")
            {
                flag = false;
                return false;
            }
            else if (txtFinalAvg.Text.Trim() == "0" || txtFinalAvg.Text.Trim() == "")
            {
                flag = false;
                return false;
            }
            else if (ddl_endPalla.SelectedValue == "0")
            {
                //  var cut_avg = parseFloat(Cutting_Avg.innerHTML);
                //  var per = cut_avg - ((cut_avg * 25) / 100);
                //var perGreater = cut_avg + ((cut_avg * 25) / 100);


                float cut_avg = float.Parse(((lblCutAvg.Text == "") ? "0" : lblCutAvg.Text));
                float Per = cut_avg - ((cut_avg * 25) / 100);
                float perGreater = cut_avg + ((cut_avg * 25) / 100);

                if (float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text) > Per)
                {

                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Final Avg Not Less Than'" + Per + ");", true);
                    //flag = false;
                    //return false;
                }
                if (float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text) < perGreater)
                {

                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Final Avg Not Greaterthan'" + perGreater + ");", true);
                    //flag = false;
                    //return false;
                }
            }

            //if (txtWastage.Text.Trim() == "" || txtWastage.Text.Trim() == "0" || Convert.ToDecimal(txtWastage.Text.Trim()) < 0)
            //{
            //    flag = false;
            //    return false;
            //}

            if (Convert.ToDecimal(txtWastage.Text.Trim()) < 0)
            {
                flag = false;
                return false;
            }

            if (Convert.ToDecimal(txtWastage.Text.Trim()) > 20)
            {
                flag = false;
                return false;
            }
            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) < 0)
            {
                flag = false;
                return false;
            }
            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) > 20)
            {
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

    void BindGridAfterSave()
    {
        string ID = Request.QueryString["StyleFabID"].ToString();
        string AvgType = Request.QueryString["AvGType"].ToString();
        int fabric = 0, print = 0, color = 0, quality = 0;
        string process = "", StyleId = "0";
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

        BinDGrid(ID, AvgType, fabric, print, color, quality, process, StyleId);
    }

    public void SubmitAllRecord()
    {
        int ret = 0;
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

        for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
        {

            Label lblStyleId = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleId");
            Label lblStyle_Fab_ID = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyle_Fab_ID");
            TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
            DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
            TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
            Label lblFinalAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblFinalAvg");
            Label lbl_RevisedCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lbl_RevisedCutAvg"); //Prod Avg
            Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
            Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
            Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
            Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
            Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
            Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
            Label lblkeyNoFF = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoFF");
            Label lblPP_Width = (Label)grd_ProductionAvg.Items[i].FindControl("lblPP_Width");
            Label lblcutuom = (Label)grd_ProductionAvg.Items[i].FindControl("lblcutuom"); //final UOM            
            TextBox txtWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtWastage");
            DropDownList ddl_EndPalla = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_Palla");
            TextBox txt_cplwastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txt_cplwastage");
            Label lbluom = (Label)grd_ProductionAvg.Items[i].FindControl("lbluom");  //UOM

            SqlParameter[] param = new SqlParameter[20];

            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = lblkeyNoFF.Text;

            param[1] = new SqlParameter("@Style_Fab_ID", SqlDbType.VarChar);
            param[1].Value = lblStyle_Fab_ID.Text;

            param[2] = new SqlParameter("@Fabric", SqlDbType.VarChar);
            param[2].Value = Convert.ToInt32(lblfabid.Text);

            param[3] = new SqlParameter("@Print", SqlDbType.VarChar);
            param[3].Value = Convert.ToInt32(lblprintid.Text);

            param[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
            param[4].Value = int.Parse(Hcolor.Value == "" ? "0" : Hcolor.Value);

            param[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
            param[5].Value = int.Parse(HQuality.Value == "" ? "0" : HQuality.Value);

            param[6] = new SqlParameter("@Process", SqlDbType.VarChar);
            param[6].Value = lblProcessFabric.Text;

            param[7] = new SqlParameter("@Ch_Order_No", SqlDbType.VarChar);
            if (ChkExfectinAll.Checked)
                param[7].Value = 0;
            else
                param[7].Value = Challan_number;

            param[8] = new SqlParameter("@Final_Avg", SqlDbType.VarChar);
            param[8].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));

            param[9] = new SqlParameter("@CutWastage", SqlDbType.VarChar);
            param[9].Value = Convert.ToDecimal(((txtWastage.Text.Trim() == "") ? "0" : txtWastage.Text.Trim()));

            param[10] = new SqlParameter("@CPl_Wastage", SqlDbType.VarChar);
            param[10].Value = Convert.ToDecimal((txt_cplwastage.Text.Trim() == "") ? "0" : txt_cplwastage.Text.Trim());

            param[11] = new SqlParameter("@cUserName", SqlDbType.VarChar);
            param[11].Value = UserName;

            param[12] = new SqlParameter("@sUserName", SqlDbType.VarChar);
            param[12].Value = Session["LoginName"].ToString();

            param[13] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
            param[13].Value = softUserName;

            param[14] = new SqlParameter("@Fin_Width", SqlDbType.Float);
            param[14].Value = Convert.ToSingle((lblWidth.Text == "") ? 0 : Convert.ToSingle(lblWidth.Text)); ;

            param[15] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            param[15].Value = Convert.ToInt32(ddl_CutUom.SelectedValue); ;

            param[16] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
            param[16].Value = lbltimecheck.Text; ;

            param[17] = new SqlParameter("@uom", SqlDbType.Int);
            param[17].Value = Convert.ToInt32(lbluom.Text); ;

            param[18] = new SqlParameter("@cut_Type", SqlDbType.VarChar);
            param[18].Value = ((ddl_EndPalla.SelectedItem.Text == "--Select--") ? "" : ddl_EndPalla.SelectedItem.Text);

            param[19] = new SqlParameter("@StyleID", SqlDbType.Int);
            param[19].Value = Convert.ToInt32(lblStyleId.Text);

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPUpdateFinalAvg", param).ToString());

            if (ChkCloseAvg.Checked)
            {
                var str = " update Ol_StyleAvg Set  Cut_Close ='Y',Cut_Close_DTTM=GETDATE(),Cut_Close_By='" + Session["LoginName"].ToString() + "'  where Cut_Close ='N'   and StyleID= " + lblStyleId.Text
                    + "and Fabric = " + lblfabid.Text + " and [Print]=  " + lblprintid.Text + " and Colour=  " + Hcolor.Value + " and Quality=  " + HQuality.Value + " and Fab_Acc_Process =  '" + lblProcessFabric.Text + "'  and Style_Fab_ID = " + lblStyle_Fab_ID.Text;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

        }

        

        if (ret > 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Saved Successfully.');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Some Error Occured!Please Try Again.');", true);

        }

    }
}