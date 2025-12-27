using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ServiceReference1;
using Telerik.Web.UI;
using System.Text.RegularExpressions;
using DataAccess;

public partial class Production_StyleWiseEntryProd : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1;
    string Styles = "";
    //string BalQty = "";
    //string CurrentQty = "";
    string ColorIDs = "";
    string PrintIDs = "";
    string StylesPrintColor = "";
    string Ponumber = "";
    GGWebService CompDet = new GGWebService();
    CommanClass commn = new CommanClass();
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                if (!IsPostBack)
                {
                    // gv_SearchStyle.Visible = false;
                    DataTable Dt = new DataTable();
                    Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
                    LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                    LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
                    lbl_Permises.Text = Request.QueryString["Premises"].ToString();
                    lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());

                    if (lbl_Permises.Text == "GG411")
                        lbl_Date.Text = "30-Jun-2017";
                    else
                        lbl_Date.Text = Request.QueryString["Date"].ToString();

                    if (Convert.ToDateTime(lbl_Date.Text) <= DateTime.Now)
                    {

                    }
                }
            }
            catch
            {
            }
        }

    }
    #endregion

    #region Methods : BindGrid
    public void BindGrid()
    {
        try
        {
            string DeptId = "0";
            if (Request.QueryString["DeptId"] != null)
                DeptId = Request.QueryString["DeptId"].ToString();
            
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[8];

            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = Request.QueryString["Department"].ToString();
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.Int);
            if (Request.QueryString["Type"].ToString() == "entry" || Request.QueryString["Type"].ToString() == "ViewFromLineGraph")
            {
                paramsToStore[5].Value = 0;
            }
            else
            {
                paramsToStore[5].Value = CommonModule.ConvertStringToInt(Request.QueryString["StyleID"].ToString());
                btn_Save.Visible = true;
                btn_View.Visible = true;
                gv_ProdHourEntry.Columns[4].Visible = true;
                gv_ProdHourEntry.Columns[5].Visible = true;
                gv_ProdHourEntry.Columns[11].Visible = true;
            }

            paramsToStore[6] = new SqlParameter("@DeptId", SqlDbType.VarChar);
            paramsToStore[6].Value = DeptId;

            string embtype = "";
            if (Request.QueryString["EmbType"] != null)
                embtype = Request.QueryString["EmbType"].ToString();
            paramsToStore[7] = new SqlParameter("@Emb_Type", SqlDbType.VarChar);
            paramsToStore[7].Value = embtype; 

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry", paramsToStore).Tables[0];

            ViewState["dt"] = dt;
            if (Request.QueryString["Type"].ToString() == "ViewFromLineGraph")
            {
                gv_ProdHourEntry.DataSource = dt.Select("CQty>0");
                gv_ProdHourEntry.DataBind();
                ViewState["CurrentTable"] = dt;
            }
            else
            {
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
                ViewState["CurrentTable"] = dt;
            }

        }
        catch
        {
        }
    }
    #endregion

    #region Methods : Get Comma Seprated Data
    public void GetCommaSepratedData()
    {
        Styles = "";
        //BalQty = "";
        //CurrentQty = "";
        ColorIDs = "";
        PrintIDs = "";
        StylesPrintColor = "";
        try
        {
            if (CheckGridIfBlank(gv_ProdHourEntry) == true)
            { }
            else
            { return; }

            int ret = 0;
            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                TextBox txt_CurrentQty = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty");
                if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
                {
                    Label lbl_CQTy = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_CQTy");
                    Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                    Label lbl_BalQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_BalQty");
                    Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                    Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                    Label lblPONUmber = (Label)gv_ProdHourEntry.Items[i].FindControl("lblPONUmber");
                    HiddenField hidPartyId = (HiddenField)gv_ProdHourEntry.Items[i].FindControl("hidPartyName");
                    try
                    {
                        if ((Convert.ToInt32(lbl_BalQty.Text) + Convert.ToInt32(lbl_CQTy.Text == "" ? "0" : lbl_CQTy.Text)) < Convert.ToInt32(txt_CurrentQty.Text))
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Balance Qty not match.');", true);
                            return;
                        }

                        ret += Insert(lbl_StyleID.Text, lbl_BalQty.Text, txt_CurrentQty.Text, lbl_ColorID.Text, lbl_PrintID.Text, lblPONUmber.Text, hidPartyId.Value);
                        Styles = Styles + lbl_StyleID.Text + ",";
                        // BalQty = BalQty + Convert.ToInt32(Convert.ToDecimal(lbl_BalQty.Text)).ToString() + ",";
                        // CurrentQty = CurrentQty + Convert.ToInt32(Convert.ToDecimal(txt_CurrentQty.Text)).ToString() + ",";


                        ColorIDs = ColorIDs + Convert.ToInt32(Convert.ToDecimal(lbl_ColorID.Text)).ToString() + ",";
                        PrintIDs = PrintIDs + Convert.ToInt32(Convert.ToDecimal(lbl_PrintID.Text)).ToString() + ",";
                        Ponumber = Ponumber + lblPONUmber.Text + ",";
                        StylesPrintColor += lbl_StyleID.Text + "/" + lbl_PrintID.Text + "/" + lbl_ColorID.Text + ",";
                    }
                    catch
                    {
                    }
                }

            }
            Styles = Styles.TrimEnd(',');
            //BalQty = BalQty.TrimEnd(',');
            //CurrentQty = CurrentQty.TrimEnd(',');
            ColorIDs = ColorIDs.TrimEnd(',');
            PrintIDs = PrintIDs.TrimEnd(',');
            StylesPrintColor = StylesPrintColor.TrimEnd(',');
            Ponumber = Ponumber.TrimEnd(',');
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                string url = "../ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + Styles + "&StylesPrintColor=" + StylesPrintColor + "&Color=" + ColorIDs + "&Print=" + PrintIDs + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize&PONUMBER=" + Ponumber + "";
                string s = "window.open('" + url + "', 'popup_window32ippedDetails', 'width=1250,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            }

        }
        catch
        {
        }
    }
    #endregion

    #region Methods : Insert
    public int Insert(string StyleID, string BalQty, string CurrentQty, string ColorID, string PrintID, string PONUMBER, string Party)
    {
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[13];

            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();

            paramsToStore[1] = new SqlParameter("@Styles", SqlDbType.VarChar);
            paramsToStore[1].Size = 4000;
            paramsToStore[1].Value = StyleID;

            paramsToStore[2] = new SqlParameter("@BalQtys", SqlDbType.VarChar);
            paramsToStore[2].Size = 4000;
            paramsToStore[2].Value = BalQty;

            paramsToStore[3] = new SqlParameter("@CurrentQty", SqlDbType.VarChar);
            paramsToStore[3].Size = 4000;
            paramsToStore[3].Value = CurrentQty;

            paramsToStore[4] = new SqlParameter("@Date", SqlDbType.NVarChar);
            paramsToStore[4].Size = 15;
            paramsToStore[4].Value = Request.QueryString["Date"].ToString();

            paramsToStore[5] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
            paramsToStore[5].Size = 10;
            paramsToStore[5].Value = Request.QueryString["LineNO"].ToString();

            paramsToStore[6] = new SqlParameter("@Hour_No", SqlDbType.Int);
            paramsToStore[6].Value = Request.QueryString["Hour"].ToString();

            paramsToStore[7] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[7].Size = 50;
            paramsToStore[7].Value = Session["LoginName"].ToString();

            paramsToStore[8] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
            paramsToStore[8].Size = 50;
            paramsToStore[8].Value = Request.UserHostAddress;

            paramsToStore[9] = new SqlParameter("@ColorIDs", SqlDbType.NVarChar);
            paramsToStore[9].Size = 50;
            paramsToStore[9].Value = ColorID;

            paramsToStore[10] = new SqlParameter("@PrintIDs", SqlDbType.NVarChar);
            paramsToStore[10].Size = 50;
            paramsToStore[10].Value = PrintID;
            paramsToStore[11] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[11].Value = PONUMBER;
            paramsToStore[12] = new SqlParameter("@Party", SqlDbType.VarChar);
            paramsToStore[12].Value = Party;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProduction_SizeWise", paramsToStore);

            ////if (ret != 0)
            ////{
            ////    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);

            ////    string url = "ProductionWiseEntryPopup.aspx?Type=Size_entry&Styles=" + Styles + "&StylesPrintColor=" + StylesPrintColor + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize";
            ////    string s = "window.open('" + url + "', 'popup_window32ippedDetails', 'width=1250,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            ////    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            ////}
            ////else
            ////{
            ////    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            ////}

        }
        catch
        {
        }
        return ret;
    }
    #endregion

    #region Button Click Event : Save & View
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        GetCommaSepratedData();
        //Insert();
    }
    bool CheckGridIfBlank(RadGrid grdGrid)
    {
        bool flag = false;
        for (int i = 0; i < grdGrid.Items.Count; i++)
        {
            TextBox txt_CurrentQty = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty");
            Label lbl_BalQty = (Label)grdGrid.Items[i].FindControl("lbl_BalQty");

            if ((txt_CurrentQty.Text != "0" && txt_CurrentQty.Text.Trim() != ""))
            {
                if ((Regex.IsMatch(txt_CurrentQty.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty.Text) > 0))
                {
                    flag = true;
                }
                else
                {
                    return false;
                }

            }
        }
        if (flag == false)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Order Can Not Be Saved,Current Qty must be greater than zero');", true);
            return false;
        }
        else
        {
            return flag;
        }
    }

    protected void btn_View_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["Type"] == null)
        {
            if (Request.QueryString["Type"].ToString() != "ViewFromLineGraph")
            {

                Styles = "";
                ColorIDs = "";
                PrintIDs = "";
                StylesPrintColor = "";
                try
                {
                    int ret = 0;
                    for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
                    {
                        TextBox txt_CurrentQty = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty");
                        if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
                        {
                            Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                            Label lbl_BalQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_BalQty");
                            Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                            Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                            try
                            {
                                Styles = Styles + lbl_StyleID.Text + ",";
                                ColorIDs = ColorIDs + Convert.ToInt32(Convert.ToDecimal(lbl_ColorID.Text)).ToString() + ",";
                                PrintIDs = PrintIDs + Convert.ToInt32(Convert.ToDecimal(lbl_PrintID.Text)).ToString() + ",";
                                StylesPrintColor += lbl_StyleID.Text + "/" + lbl_PrintID.Text + "/" + lbl_ColorID.Text + ",";
                            }
                            catch
                            {
                            }
                        }

                    }
                    Styles = Styles.TrimEnd(',');
                    ColorIDs = ColorIDs.TrimEnd(',');
                    PrintIDs = PrintIDs.TrimEnd(',');
                    StylesPrintColor = StylesPrintColor.TrimEnd(',');

                    string url = "../ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + Styles + "&StylesPrintColor=" + StylesPrintColor + "&Color=" + ColorIDs + "&Print=" + PrintIDs + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize&Check=1";
                    string s = "window.open('" + url + "', 'popup_window32ippedDetails', 'width=1250,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                }
                catch
                {
                }

            }
        }

    }
    #endregion

    #region Grid Event : Item Created
    protected void gv_ProdHourEntry_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty = (TextBox)itemS.FindControl("txt_CurrentQty");
            txt_CurrentQty.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");


        }
    }
    #endregion

    //************************************************************************//

    #region Commented Code
    //public void GetCommaSepratedDataGrid2()
    //{
    //    try
    //    {
    //        for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
    //        {
    //            TextBox txt_CurrentQty = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty");
    //            if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
    //            {
    //                Label lbl_BuyerID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_BuyerID");
    //                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
    //                Label lbl_PlanQTy = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PlanQTy");
    //                Label lbl_BalQty = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_BalQty");

    //                Buyers = Buyers + lbl_BuyerID.Text + ",";
    //                Styles = Styles + lbl_StyleID.Text + ",";
    //                PlanQty = PlanQty + lbl_PlanQTy.Text + ",";
    //                BalQty = BalQty + lbl_BalQty.Text + ",";
    //                CurrentQty = CurrentQty + txt_CurrentQty.Text + ",";
    //            }

    //        }
    //        Buyers = Buyers.TrimEnd(',');
    //        Styles = Styles.TrimEnd(',');
    //        PlanQty = PlanQty.TrimEnd(',');
    //        BalQty = BalQty.TrimEnd(',');
    //        CurrentQty = CurrentQty.TrimEnd(',');

    //    }
    //    catch
    //    {
    //    }
    //}

    //protected void BtnSearch_Click(object sender, EventArgs e)
    //{

    //    ////string url = "SearchStylePopup.aspx?StyleNo=" + txtSearch.Text + "";
    //    ////string s = "window.open('" + url + "', 'popup_New', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //    ////Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    //    //BindSecondGrid();
    //    //gv_SearchStyle.Visible = true;
    //}

    //public void AddNewRow()
    //{

    //    try
    //    {
    //        if (ViewState["CurrentTable"] != null)
    //        {

    //            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
    //            AddLastRow(dtCurrentTable);
    //        }
    //        else
    //        {
    //            Response.Write("");
    //        }
    //    }
    //    catch { }

    //}

    //public void AddLastRow(DataTable dt)
    //{
    //    DataRow drNewRow = dt.NewRow();

    //    #region Set Initial Value To Cells
    //    try
    //    {
    //        drNewRow["KeyNo"] = dt.Rows[0]["KeyNo"];
    //    }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["Buyer"] = dt.Rows[0]["Buyer"]; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["StyleNo"] = dt.Rows[0]["StyleNo"]; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["BuyerID"] = dt.Rows[0]["StyleNo"]; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["StyleID"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["PlanQty"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["DiffQty"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["OrderQty"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["RecQty"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["BalQty"] = "0"; }
    //    catch
    //    {
    //    }
    //    try
    //    { drNewRow["CurrentQty"] = "0"; }
    //    catch
    //    {
    //    }


    //    #endregion
    //    dt.Rows.InsertAt(drNewRow, dt.Rows.Count);

    //    gv_ProdHourEntry.DataSource = dt;
    //    gv_ProdHourEntry.DataBind();

    //}

    //public void BindSecondGrid()
    //{
    //    try
    //    {
    //        SqlParameter[] paramsToStore = new SqlParameter[5];

    //        paramsToStore[0] = new SqlParameter("@StyleNo", txtSearch.Text);
    //        paramsToStore[0].Size = 500;
    //        paramsToStore[0].Value = txtSearch.Text;

    //        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
    //        paramsToStore[1].Size = 500;
    //        paramsToStore[1].Value = Request.QueryString["Premises"].ToString();

    //        paramsToStore[2] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
    //        paramsToStore[2].Size = 100;
    //        paramsToStore[2].Value = Request.QueryString["Date"].ToString();

    //        paramsToStore[3] = new SqlParameter("@Dept", SqlDbType.Int);
    //        paramsToStore[3].Value = "5";

    //        paramsToStore[4] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
    //        paramsToStore[4].Size = 100;
    //        paramsToStore[4].Value = Request.QueryString["LineNO"].ToString();

    //        //paramsToStore[5] = new SqlParameter("@Hour_no", SqlDbType.Int);
    //        //paramsToStore[5].Value = Request.QueryString["Hour"].ToString();


    //        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SearchStyleWise", paramsToStore).Tables[0];
    //        ViewState["dt"] = dt;
    //        gv_SearchStyle.DataSource = dt;
    //        gv_SearchStyle.DataBind();

    //    }
    //    catch
    //    {
    //    }
    //}
    #endregion

    protected void lnkbtn_BalQty_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["Type"] != null)
        {

            if (Request.QueryString["Type"].ToString() != "ViewFromLineGraph")
            {

                TimeCheck("5", Request.QueryString["Premises"].ToString());
                if ( Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Request.QueryString["Date"].ToString()) || Convert.ToDateTime(Request.QueryString["Date"].ToString()) == Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")))
                {
                    LinkButton lnkbtn_BalQty = (LinkButton)sender;
                    GridDataItem gv_Item = (GridDataItem)lnkbtn_BalQty.NamingContainer;
                    Label lbl_StyleID = (Label)gv_Item.FindControl("lbl_StyleID");
                    string DeptId = "0";
                    if (Request.QueryString["DeptId"] != null)
                        DeptId = Request.QueryString["DeptId"].ToString();

                    string departName = "";
                    if (DeptId == "5")
                        departName = "SEWING";
                    if (DeptId == "13")
                        departName = "FINISHING";

                    string str = "";
                    if (departName != "")
                    {
                        str = "Select count(*) from LINKER..IE_CST where dt ='" + Request.QueryString["Date"].ToString()  + "' and dept = '" + departName
                                + "' and compCd = '" + Request.QueryString["Premises"].ToString() + "' ";
                        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                    }

                    if (Request.QueryString["LineNO"].ToString() != "0" && (str == "0" || departName == "") )
                    {
                        string url = string.Empty;
                        //if (Request.QueryString["Premises"].ToString() == "GG239" || Request.QueryString["Premises"].ToString() == "GG198" || Request.QueryString["Premises"].ToString() == "GG225")
                        url = "../../Entry/ProductionEntry_StyleWise/ProductionEntry_StyleWiseNw.aspx?Type=Style_entry&StyleID=" + lbl_StyleID.Text + "&Premises="
                            + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date="
                            + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour="
                            + Request.QueryString["Hour"].ToString() + "&DeptId=" + DeptId;
                            
                            if(Request.QueryString["EmbType"] != null)
                          url +=  "&EmbType=" + Request.QueryString["EmbType"].ToString();
                        //   else
                        //      url = "../../Entry/ProductionEntry_StyleWise/DefaultPopup.aspx?Type=Style_entry&StyleID=" + lbl_StyleID.Text + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "";

                        // string url = "../../Entry/ProductionEntry_StyleWise/DefaultPopup.aspx?Type=Style_entry&StyleID=" + lbl_StyleID.Text + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "";
                        string s = "window.open('" + url + "', 'popup_window322ippedDetails', 'width=1150,height=600,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('IE Data Generated.');", true);
                    }
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Quantity Can Not Be Saved!Please change Date.');", true);
                    return;
                }


            }
        }
    }
    #region TimeCheck
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = commn.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {

            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHolidayN(CDate);
                //txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;
            }

        }
    }

    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commn.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        string endTime = "";
        if (holidays != "")
        {
            DataTable dtholi = commn.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            endTime = "11:00 AM";
            string startTime = DateTime.Now.ToString("h:mm:ss tt");
            TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            if (duration <= TimeSpan.Parse("00:00:00"))
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            else
            {
                txtDate.Text = CDate.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;
                //Cal_DateTo.StartDate = CDate;
            }
        }
    }
    void chkHolidayN(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commn.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            DataTable dtholi = commn.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHolidayN(CDate);
        }
        else
        {
            txtDate.Text = txtDate.Text = CDate.ToString("dd-MMM-yyyy");
        }
    }
    #endregion

    protected void gv_ProdHourEntry_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lbl_CurrentQty = ((Label)e.Item.FindControl("lbl_CurrentQty"));
                if (lbl_CurrentQty.Text != "" && lbl_CurrentQty.Text != "0")
                {
                    if (btn_Save.Visible == false)
                        e.Item.ForeColor = System.Drawing.Color.Red; //System.Drawing.ColorTranslator.FromHtml("#fe9797");
                }
            }
        }
        catch
        { }
    }

    protected void gv_ProdHourEntry_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        gv_ProdHourEntry.DataSource = (DataTable)ViewState["dt"];
    }
}