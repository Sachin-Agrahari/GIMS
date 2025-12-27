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
using Telerik.Web.UI;

public partial class ExportOrder_Report_LeftOverMarking_LeftOverEntry_UC : System.Web.UI.UserControl
{
    #region Global Variable
    protected static string retCompcode = "";
    protected static string LoginName = "";
    DataTable dtParty = new DataTable();
    public static string str_CompCode;
    public static string PCompCode;
    GGWebService WService = new GGWebService();
    #endregion
    #region Load Events
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        if (Request.QueryString["rate"].ToString() == "0" || Request.QueryString["rate"].ToString() == "")
        {
            BtnSave.Visible = false;
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Rate Can't 0 Please Check');", true);
        }

        if (!IsPostBack)
        {
            if (HMatType.Value == "A")
                DvWidth.Visible = false;

        }
        SetPermissionWiseDisplay();

    }
    #endregion
    #region It is use for Calling Javascript Function
    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;

        //hdnTotalRecords.Value = "0";
        int count = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GVReuTransferOther.MasterTableView.Items)
        {
            ++count;
            TextBox TxtReusableQty = (TextBox)rw.FindControl("TxtReusableQty");
            Label LblBalanceQty = (Label)rw.FindControl("LblBalanceQty");

            objScript.RegisterArrayDeclaration("arrTxtReusableQty", String.Concat("'", TxtReusableQty.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrLblBalanceQty", String.Concat("'", LblBalanceQty.ClientID, "'"));
        }
        HcountGrid.Value = count.ToString();


        ClientScriptManager objScript2 = Page.ClientScript;


        int count2 = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in RDWithoutPO.MasterTableView.Items)
        {
            ++count2;
            TextBox TxtEnteredQty = (TextBox)rw.FindControl("TxtEnteredQty");
            DropDownList DDLKey_Number = (DropDownList)rw.FindControl("DDLKey_Number");
            Label LblWPOBalQty = (Label)rw.FindControl("LblWPOBalQty");
            Label LblQty = (Label)rw.FindControl("LblQty");

            objScript.RegisterArrayDeclaration("arrTxtEnteredQty", String.Concat("'", TxtEnteredQty.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrKeyNumber", String.Concat("'", DDLKey_Number.ClientID, "'"));

            objScript.RegisterArrayDeclaration("arrLblWPOBalQty", String.Concat("'", LblWPOBalQty.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrLblQty", String.Concat("'", LblQty.ClientID, "'"));

        }
        HcountGrid2.Value = count2.ToString();

    }
    #endregion
    #region Bind All dropdown And Grid
    public void BindControls(int MatId, int PrintID, int ColorId, int Quality, string Unit, int import, int Type, int size, string ProcessType, string MatType, int Data_Id, string key)
    {
        try
        {
            if (MatType == "A")
                BtnFabricDetail.Text = "Detail";

            //string str_CompCode = "select p_CompCode from EXPORT_ORDER where KEY_NUMBER='" + key + "'";
            //retCompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }


            LoginName = Session["LoginName"].ToString();

            Hkey_Number.Value = key;
            HMatid.Value = Convert.ToString(MatId);
            HPrintID.Value = Convert.ToString(PrintID);
            HcolourID.Value = Convert.ToString(ColorId);
            HQualityID.Value = Convert.ToString(Quality);
            Hunit.Value = Unit;
            Himport.Value = Convert.ToString(import);
            HType.Value = Convert.ToString(Type);
            HSize.Value = Convert.ToString(size);
            HProcess.Value = Convert.ToString(ProcessType);
            HMatType.Value = Convert.ToString(MatType);
            HDataID.Value = Convert.ToString(Data_Id);

            //DataTable DtBuyer = BindStyle("", "", MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType, 1, 0, 0);

            //ddBuyer.DataSource = DtBuyer;
            //ddBuyer.DataTextField = "Buyer";
            //ddBuyer.DataValueField = "ID";
            //ddBuyer.DataBind();
            //// ddBuyer.Items.Insert(0, "-Select-");
            //ddBuyer.SelectedIndex = 1;




            //DataTable dtt = BindStyle(ddBuyer.SelectedValue, "", MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType, 0, 1, 0);


            //ddStyle.DataSource = dtt;
            //ddStyle.DataTextField = "STYLENO";
            //ddStyle.DataValueField = "Id";
            //ddStyle.DataBind();
            ////  ddStyle.Items.Insert(0, "-Select-");
            //ddStyle.SelectedIndex = 1;




            //DataTable dtSelected = BindStyle("", ddStyle.SelectedValue, MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType, 0, 0, 1);

            //ddKeyNumber.DataSource = dtSelected;
            //ddKeyNumber.DataTextField = "Key_Number";
            //ddKeyNumber.DataValueField = "Key_Number";
            //ddKeyNumber.DataBind();
            //ddKeyNumber.Items.Insert(0, "-Select-");
            //ddKeyNumber.SelectedIndex = 1;

            string UOM = "select id  from UNIT where UNITS='" + Unit + "'";
            string UOMid = "0";
            DataTable DTUOM = new DataTable();
            DTUOM = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, UOM).Tables[0];
            UOMid = DTUOM.Rows[0]["id"].ToString();

            string strWidth = "";
            strWidth = "select distinct width from grn_fab where Key_Number='" + key + "' and Fabric=" + MatId + " and Colour=" + ColorId + " "
                + "and [Print]=" + PrintID + " and quality=" + Quality + " and case when isnull(Processwf,'')='' then Process else Processwf end ='" + ProcessType + "' and Import=" + import + " and uom=" + UOMid + "";

            DataTable dttW = new DataTable();
            dttW = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strWidth).Tables[0];
            DDLWidth.DataSource = dttW;
            DDLWidth.DataTextField = "width";
            DDLWidth.DataValueField = "width";
            DDLWidth.DataBind();
            DDLWidth.Items.Insert(0, new ListItem("-Select-", "0"));
            if (dttW.Rows.Count == 1)
            {
                DDLWidth.SelectedIndex = 1;
            }

            //-----------------------------------------------------------------------


            //try
            //{

            //    DataTable dt = new DataTable();
            //    dt = BindReqData(1, 1, 1, 1, Unit, import, Type, size, ProcessType, MatType, 0, 1, 1, 0, 0, "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            //    DDLReqBuyer.DataSource = dt;
            //    DDLReqBuyer.DataTextField = "Buyer";
            //    DDLReqBuyer.DataValueField = "BuyerID";
            //    DDLReqBuyer.DataBind();
            //    // DDLReqBuyer.Items.Insert(0, "-Select-");
            //    DDLReqBuyer.SelectedIndex = 1;

            //    dt = BindReqData(1, 1, 1, 1, Unit, import, Type, size, ProcessType, MatType, 1, 0, 1, int.Parse((DDLReqBuyer.SelectedValue == "" ? "0" : DDLReqBuyer.SelectedValue)), 0, "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            //    DDLReqStyle.DataSource = dt;
            //    DDLReqStyle.DataTextField = "STYLENO";
            //    DDLReqStyle.DataValueField = "StyleID";
            //    DDLReqStyle.DataBind();
            //    //   DDLReqStyle.Items.Insert(0, "-Select-");
            //    DDLReqStyle.SelectedIndex = 1;

            //    DDLReqStyle.SelectedIndex = 1;
            //    dt = BindReqData(1, 1, 1, 1, Unit, import, Type, size, ProcessType, MatType, 1, 1, 0, int.Parse((DDLReqBuyer.SelectedValue == "" ? "0" : DDLReqBuyer.SelectedValue)), int.Parse((DDLReqStyle.SelectedValue == "" ? "0" : DDLReqStyle.SelectedValue)), "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            //    DDLReqKey_No.DataSource = dt;
            //    DDLReqKey_No.DataTextField = "KEY_NUMBER";
            //    DDLReqKey_No.DataValueField = "KEY_NUMBER";
            //    DDLReqKey_No.DataBind();
            //    DDLReqKey_No.Items.Insert(0, "-Select-");
            //    DDLReqKey_No.SelectedIndex = 1;



            //}
            //catch { }
            //----------------------------------------------------------------------------------------------
            //try
            //{



            //    DataTable DTTarget = BindReQTargetGrid(MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType);
            //    if (DTTarget.Rows.Count > 0)
            //    {
            //        GVReuTransferOther.DataSource = DTTarget;
            //        GVReuTransferOther.DataBind();
            //        GVReuTransferOther.Visible = true;
            //    }
            //    else
            //    {
            //        GVReuTransferOther.Visible = false;
            //    }
            //}
            //catch { }


            if (MatType == "F")
            {
                strWidth = " Select PR.PREMISES,PR.CompCode from VW_Fabic_Stock F ";
                strWidth += "   Left join PREMISES PR on F.CompCode = PR.CompCode ";
                strWidth += " where Key_Number='" + key + "' and Fabric=" + MatId + "  and import=" + import + "  and [Print]=" + PrintID + " and COLOUR=" + ColorId + "  ";
                strWidth += " and Quality=" + Quality + " and Process='" + ProcessType + "'  and Qty > 0 ";
                strWidth += " Group by PR.PREMISES,PR.CompCode  ";
                strWidth += " Order by  PR.PREMISES ";
            }
            else
            {
                strWidth = " Select PR.PREMISES,PR.CompCode from VW_Acc_Stock F ";
                strWidth += "   Left join PREMISES PR on F.CompCode = PR.CompCode ";
                strWidth += " where Key_Number='" + key + "' and Accessory =" + MatId + "  and import=" + import + "  and [Type] =" + Type + " and COLOUR=" + ColorId + "  ";
                strWidth += " and Size=" + size + " and Process='" + ProcessType + "'  and Qty > 0 ";
                strWidth += " Group by PR.PREMISES,PR.CompCode  ";
                strWidth += " Order by  PR.PREMISES ";
            }


            dttW = new DataTable();
            dttW = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strWidth).Tables[0];
            DDLStockPremises.DataSource = dttW;
            DDLStockPremises.DataTextField = "PREMISES";
            DDLStockPremises.DataValueField = "CompCode";
            DDLStockPremises.DataBind();
            if (dttW.Rows.Count > 0)
                DDLStockPremises.SelectedIndex = 1;

            if (MatType == "F")
            {
                strWidth = " Select S.STYLENO,S.id from VW_Fabic_Stock F ";
                strWidth += "   	Left join Style S on S.id = F.Style ";
                strWidth += " where Key_Number='" + key + "' and Fabric=" + MatId + "  and import=" + import + "  and [Print]=" + PrintID + " and COLOUR=" + ColorId + "  ";
                strWidth += " and Quality=" + Quality + " and Process='" + ProcessType + "'  and Qty > 0 ";
                strWidth += " Group by S.STYLENO,S.id ";
                strWidth += " Order by S.STYLENO  ";
            }
            else
            {
                strWidth = " Select S.STYLENO,S.id from VW_Acc_Stock F ";
                strWidth += "   	Left join Style S on S.id = F.Style ";
                strWidth += " where Key_Number='" + key + "' and Accessory =" + MatId + "  and import=" + import + "  and [Type] =" + Type + " and COLOUR=" + ColorId + "  ";
                strWidth += " and Size=" + size + " and Process='" + ProcessType + "'  and Qty > 0 ";
                strWidth += " Group by S.STYLENO,S.id ";
                strWidth += " Order by S.STYLENO  ";
            }

            dttW = new DataTable();
            dttW = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strWidth).Tables[0];
            DDlKeyStyle.DataSource = dttW;
            DDlKeyStyle.DataTextField = "STYLENO";
            DDlKeyStyle.DataValueField = "id";
            DDlKeyStyle.DataBind();
            if (dttW.Rows.Count > 0)
                DDlKeyStyle.SelectedIndex = 1;




            BindPartyDropdown();
            // BindAllocateWithoutPO(key, MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType);

            //    LblBalQty.Text = GetProcessedQty(MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType, key);
            LblBalQty.Text = GetProcessedQty();

            //DataTable dtProcessed = GetProcessedQty(MatId, PrintID, ColorId, Quality, Unit, import, Type, size, ProcessType, MatType, key);

            DataTable dtSummary = new DataTable();
            dtSummary = GetDataByID(int.Parse(HDataID.Value));
            if (dtSummary.Rows.Count > 0)
            {
                //if (dtProcessed.Rows.Count > 0 && float.Parse((dtProcessed.Rows[0]["TotalQty"].ToString() == "" ? "0" : dtProcessed.Rows[0]["TotalQty"].ToString())) > 0)
                //{
                //    LblBalQty.Text = (float.Parse(dtSummary.Rows[0]["Act_LeftOver"].ToString()) - float.Parse(dtProcessed.Rows[0]["TotalQty"].ToString())).ToString();
                //}
                //else
                //{
                //    LblBalQty.Text = dtSummary.Rows[0]["Act_LeftOver"].ToString();
                //}



                LblAct_Grn_Qty.Text = dtSummary.Rows[0]["Act_Grn_Qty"].ToString();
                LblAct_Iss_Qty.Text = dtSummary.Rows[0]["Act_Iss_Qty"].ToString();
                LblReq_Raised.Text = dtSummary.Rows[0]["Req_Raised"].ToString();
                LblWithFab.Text = dtSummary.Rows[0]["with_Fab"].ToString();

                LblProcess.Text = dtSummary.Rows[0]["Process"].ToString();
                LblItem.Text = dtSummary.Rows[0]["Item"].ToString();
                retCompcode = DDLStockPremises.SelectedValue;  //Session["CookieConnection"].ToString();// dtSummary.Rows[0]["PO_Compcode"].ToString();
            }
        }
        catch { }
    }

    //public string GetProcessedQty(int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int size, string Process, string MatType, string Key)
    public string GetProcessedQty()
    {
        BindPartyDropdown();

        string str = string.Empty;
        DataTable dt = new DataTable();

        retCompcode = DDLStockPremises.SelectedValue;
        if (HMatType.Value == "F")
        {
            str = "Select isnull(Qty,0) TotalQty from VW_Fabic_Stock where Key_Number='" + Hkey_Number.Value + "' and Fabric=" + HMatid.Value + " and import=" + Himport.Value + " ";
            str += " and [Print]=" + HPrintID.Value + " and COLOUR=" + HcolourID.Value + " and Quality=" + HQualityID.Value + " and Process='" + HProcess.Value + "' ";
            str += " and CompCode='" + retCompcode + "'  and Style ='" + DDlKeyStyle.SelectedValue + "'  ";
        }
        else
        {
            str = "Select isnull(Qty,0) TotalQty from VW_Acc_Stock where Key_Number='" + Hkey_Number.Value + "' and ACCESSORY=" + HMatid.Value + "  and import=" + Himport.Value + " ";
            str += " and [Type]=" + HType.Value + " and COLOUR=" + HcolourID.Value + " and Size=" + HSize.Value + " and Process='" + HProcess.Value + "' ";
            str += " and CompCode='" + retCompcode + "'  and Style ='" + DDlKeyStyle.SelectedValue + "'  ";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
            str = dt.Rows[0][0].ToString();
        else
            str = "0";
        return str;
    }


    //public DataTable GetProcessedQty(int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int size, string Process, string MatType, string Key)
    //{
    //    string str = string.Empty;
    //    DataTable dt = new DataTable();

    //    if (MatType == "F")
    //        str = "Select isnull(Sum(Qty_Issue),0) TotalQty from Ol_IssueFApproval where Key_Number='" + Key + "' and Fabric=" + FabACC + " and [Print]=" + Prnt + " and Colour=" + color + " and Quality=" + Qlty + " and App_status='Pending'";
    //    else
    //        str = "Select isnull(Sum(Qty_Issue),0) TotalQty from Ol_IssueAApproval where Key_Number='" + Key + "' and Accessory=" + FabACC + " and [Type]=" + Type + " and Colour=" + color + " and Size=" + size + " and App_status='Pending'";
    //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

    //    return dt;
    //}

    #endregion
    #region BindTarget Grid
    public DataTable BindReQTargetGrid(int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType)
    {
        DataView dv = new DataView();
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@FabAcc", SqlDbType.Int);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = FabACC;

            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = Prnt;

            paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.Int);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = color;

            paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = Qlty;

            paramsToStore[4] = new SqlParameter("@UOM", SqlDbType.VarChar);
            paramsToStore[4].Size = 2000;
            paramsToStore[4].Value = Unit;

            paramsToStore[5] = new SqlParameter("@Import", SqlDbType.Int);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = Import;

            paramsToStore[6] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[6].Size = 2000;
            paramsToStore[6].Value = Type;

            paramsToStore[7] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[7].Size = 2000;
            paramsToStore[7].Value = Size;

            paramsToStore[8] = new SqlParameter("@process", SqlDbType.VarChar);
            paramsToStore[8].Size = 2000;
            paramsToStore[8].Value = Process;

            paramsToStore[9] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[9].Size = 2000;
            paramsToStore[9].Value = MatType;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPBindLeftoverGrid", paramsToStore).Tables[0];

            dv = dt.DefaultView;
            dv.RowFilter = "Key_NUmber<>'" + Hkey_Number.Value + "' ";
            return dv.ToTable();
        }
        catch
        {
            return dv.ToTable(); ;
        }
    }
    #endregion
    #region Bind Buyer Style Key_Number
    public DataTable BindStyle(string Buyerid, string styleno, int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType, int BindBuyer, int BindStyle, int BindKey)
    {
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[15];
            paramsToStore[0] = new SqlParameter("@FabAcc", SqlDbType.Int);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = FabACC;

            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = Prnt;

            paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.Int);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = color;

            paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = Qlty;

            paramsToStore[4] = new SqlParameter("@UOM", SqlDbType.VarChar);
            paramsToStore[4].Size = 2000;
            paramsToStore[4].Value = Unit;

            paramsToStore[5] = new SqlParameter("@Import", SqlDbType.Int);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = Import;

            paramsToStore[6] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[6].Size = 2000;
            paramsToStore[6].Value = Type;

            paramsToStore[7] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[7].Size = 2000;
            paramsToStore[7].Value = Size;

            paramsToStore[8] = new SqlParameter("@process", SqlDbType.VarChar);
            paramsToStore[8].Size = 2000;
            paramsToStore[8].Value = Process;

            paramsToStore[9] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[9].Size = 2000;
            paramsToStore[9].Value = MatType;

            paramsToStore[10] = new SqlParameter("@BindBuyer", SqlDbType.Int);
            paramsToStore[10].Size = 2000;
            paramsToStore[10].Value = BindBuyer;

            paramsToStore[11] = new SqlParameter("@BindStyle", SqlDbType.Int);
            paramsToStore[11].Size = 2000;
            paramsToStore[11].Value = BindStyle;

            paramsToStore[12] = new SqlParameter("@BindKey_Number", SqlDbType.Int);
            paramsToStore[12].Size = 2000;
            paramsToStore[12].Value = BindKey;


            paramsToStore[13] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[13].Size = 2000;
            paramsToStore[13].Value = Buyerid;


            paramsToStore[14] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[14].Size = 2000;
            paramsToStore[14].Value = styleno;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLBindBuyerStyleKeyNumber", paramsToStore).Tables[0];

            return dt;
        }
        catch
        {
            return dt;
        }
    }
    #endregion
    #region Buyer Dropdown selection index Change
    protected void ddBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dtt = BindStyle(ddBuyer.SelectedValue, "", int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 1, 0);

            ddStyle.DataSource = dtt;
            ddStyle.DataTextField = "STYLENO";
            ddStyle.DataValueField = "Id";
            ddStyle.DataBind();
            ddStyle.Items.Insert(0, "-Select-");
            ddStyle.SelectedIndex = 1;
        }
        catch { }
    }
    #endregion
    #region Style Selection index change
    protected void ddStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dtSelected = BindStyle("", ddStyle.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 0, 1);

            ddKeyNumber.DataSource = dtSelected;
            ddKeyNumber.DataTextField = "Key_Number";
            ddKeyNumber.DataValueField = "Key_Number";
            ddKeyNumber.DataBind();
            ddKeyNumber.Items.Insert(0, "-Select-");
        }
        catch { }

    }
    #endregion
    #region Without po Buyer dropdown selection index change
    protected void DDlBuyerWithoutPo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

        }
        catch { }
    }
    #endregion
    #region Without style Selection index change
    protected void DDlStyleWithoutPo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //DataTable dtSelected = BindStyle("", DDlStyleWithoutPo.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 0, 1);

            //DDlKeyNumberWithoutPo.DataSource = dtSelected;
            //DDlKeyNumberWithoutPo.DataTextField = "Key_Number";
            //DDlKeyNumberWithoutPo.DataValueField = "Key_Number";
            //DDlKeyNumberWithoutPo.DataBind();
        }
        catch { }
    }
    #endregion
    #region TransfertOother grid Itemcreated
    protected void GVReuTransferOther_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox TxtReusableQty = (TextBox)itemS.FindControl("TxtReusableQty");
            TxtReusableQty.Attributes.Add("onchange", "CheckValidData('" + itemS.ItemIndex + "')");
        }
    }
    #endregion
    #region Get Data from Table By ID Directlly
    public DataTable GetDataByID(int DataID)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        try
        {
            str = "Select * from view_OL_OrderSpecification where id='" + DataID + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            return dt;
        }
        catch
        {
            return dt;
        }
    }
    #endregion

    protected void BtnFabricDetail_Click(object sender, EventArgs e)
    {


        var url = "/ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + Hkey_Number.Value
            + "&Compcode=&MatType=F&fabric_ID=" + HMatid.Value + "&Print_ID=" + HPrintID.Value + "&Colour_ID=" + HcolourID.Value;
        if (HMatType.Value == "A")
        {
            url = "/TandAapproval/FabricPop.aspx?Key=" + Hkey_Number.Value + "&Key1=A&FitterMatID=" + HMatid.Value;
        }
        string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1100,height=800,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(update1, update1.GetType(), "script", s, true);


        return;

    }

    #region Save Button
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string Width = DDLWidth.SelectedValue;

        if (Width.ToUpper() == "-SELECT-" && HMatType.Value != "A")
        {
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Please Select Width');", true);
            return;
        }

        //    ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Allowed  Qty is: " + LblallowedValue.Text + "');", true);
        //return;
        if (validateMaxprodIssue() == false)
        {
            return;
        }

        if (txtIssueQty.Text != "")
        {
            InsertFreshIssue();
        }

        //if (TxtQtyWithPO.Text != "")
        //{
        //    InsertTo_OtherStyleWithPO();
        //}

        //if (TxtQtyWithoutPO.Text != "")
        //{
        //    InsertTo_OtherStyleWithOutPO();
        //}

        //if (TxtReqBreakQty.Text != "")
        //{

        //    try
        //    {
        //        //  DataTable dt = new DataTable();
        //        //   dt = GetAllowedQtytoTransferINRequision(DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), HMatType.Value);
        //        // LblallowedValue.Text = dt.Rows[0]["CalOrderQty"].ToString();


        //        if (float.Parse(LblallowedValue.Text) < float.Parse(TxtReqBreakQty.Text))
        //        {

        //            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Allowed  Qty is: " + LblallowedValue.Text + "');", true);
        //            return;
        //        }
        //        TransferToRequision();
        //    }
        //    catch { }
        //}

        ////if (TxtReqBreakQty.Text != "")
        ////{
        ////    TransferToRequision();
        ////}


        //if (TxtTrfGRN.Text != "" && GVReuTransferOther.Visible == true)
        //{

        //    //TransferTo_Reusable(TxtTrfGRN.Text);

        //    ReusableTransferTo_OtherStyle();
        //}

        //if (TxtTransferReusable.Text != "")
        //{
        //    TransferTo_Reusable(TxtTransferReusable.Text);
        //}

        //if (txtDeadLock.Text != "")
        //{
        //    TransferTo_DeadStock();
        //}
        ////Sur PLus Saving
        //if (txtSurplus.Text != "")
        //{
        //    InsertSurPlus();
        //}
        //if (TxtAssortedQty.Text != "")
        //{
        //    InsertAssortedQtyIssue();
        //}
        //DataTable DTTarget = BindReQTargetGrid(int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value);

        //GVReuTransferOther.DataSource = DTTarget;
        //GVReuTransferOther.DataBind();


        //  this.Page.GetType().InvokeMember("CommonMethodFab", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Hkey_Number.Value, "6", HMatType.Value, HMatid.Value, HcolourID.Value, HPrintID.Value });
        //   ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwin.close();</script>", false);        

        //  ScriptManager.RegisterStartupScript(this, GetType(), "scriptKey", " var x; parent.ajaxwin.close();  { window.location='../../../TandAapproval/FabricDetails.aspx?KeyNumber=" + Hkey_Number.Value + "&MatId=" + HMatid.Value + "&Colorid=" + HcolourID.Value + "&Print=" + HPrintID.Value + "&Size=" + HSize.Value + "&AccType=" + HType.Value + "&Type=" + HMatType.Value + "&Quality=" + HQualityID.Value + "&Process=" + HProcess.Value + "&Import=" + Himport.Value + "&Units=" + Hunit.Value + "&DataID=" + HDataID.Value + "&rebind=1';}", true);
        // ScriptManager.RegisterStartupScript(update1, update1.GetType(), "scriptKey", " var x; parent.parent.ajaxwinLeft.close();  { window.location='../../../TandAapproval/FabricDetails.aspx?KeyNumber=" + Hkey_Number.Value + "&MatId=" + HMatid.Value + "&Colorid=" + HcolourID.Value + "&Print=" + HPrintID.Value + "&Size=" + HSize.Value + "&AccType=" + HType.Value + "&Type=" + HMatType.Value + "&Quality=" + HQualityID.Value + "&Process=" + HProcess.Value + "&Import=" + Himport.Value + "&Units=" + Hunit.Value + "&DataID=" + HDataID.Value + "&rebind=1';}", true);

        ScriptManager.RegisterStartupScript(update1, update1.GetType(), "scriptKey", " var x; parent.parent.ajaxwin.close();  { window.location='../../../TandAapproval/FabricDetails.aspx?KeyNumber=" + Hkey_Number.Value + "&MatId=" + HMatid.Value + "&Colorid=" + HcolourID.Value + "&Print=" + HPrintID.Value + "&Size=" + HSize.Value + "&AccType=" + HType.Value + "&Type=" + HMatType.Value + "&Quality=" + HQualityID.Value + "&Process=" + HProcess.Value + "&Import=" + Himport.Value + "&Units=" + Hunit.Value + "&DataID=" + HDataID.Value + "&rebind=1';}", true);




    }
    #endregion
    #region Method : Insert All method here to save record

    public void InsertAssortedQtyIssue()
    {
        try
        {
            DataTable DTFressue = new DataTable();
            DTFressue = GetDataByID(int.Parse(HDataID.Value));

            string ret = string.Empty;

            try
            {
                if (TxtAssortedQty.Text != "" && DDLAssortedParty.SelectedValue != "0")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTFressue.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTFressue.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTFressue.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTFressue.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTFressue.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTFressue.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTFressue.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTFressue.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTFressue.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", DTFressue.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTFressue.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTFressue.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", txtRemark.Text);

                    cmd.Parameters.AddWithValue("@TargetBuyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@TargetStyle", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", DTFressue.Rows[0]["key_number"].ToString());
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@Buyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTFressue.Rows[0]["key_number"].ToString());
                    // cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                    if (txtIssueQty.Text != "")
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    }
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@AssortedQty", float.Parse(TxtAssortedQty.Text));
                    cmd.Parameters.AddWithValue("@AssortedParty", DDLAssortedParty.SelectedValue);
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }
            }
            catch
            {
            }
            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);
                string url = "";
                if (DTFressue.Rows[0]["materialtype"].ToString() == "A")
                    url = "/Reports/PrintReport.aspx?ChallanNo=" + ret + "&MatType=A&Compcode=" + retCompcode + "&ReportName=Accessory&Option=0&ReportType=Party Copy,Store Copy,Transporter Copy";
                else
                    url = "/Reports/PrintReport.aspx?ChallanNo=" + ret + "&MatType=F&Compcode=" + retCompcode + "&ReportName=Fabric&Option=0&ReportType=Party Copy,Store Copy,Transporter Copy";

                //string url = "/Reports/IssueChallan.aspx?ChallanNo=" + ret + "&MatType=" + DTFressue.Rows[0]["materialtype"].ToString() + "";
                string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1100,height=800,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "script", s, true);

                //string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=F";
                //string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

                //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }
    }

    public void InsertFreshIssue()
    {
        try
        {
            DataTable DTFressue = new DataTable();
            DTFressue = GetDataByID(int.Parse(HDataID.Value));

            string ret = string.Empty;

            //if (DTFressue.Rows[0]["Po_CompCode"].ToString() == "")
            //    ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Contact to EDP');", true);

            try
            {
                if (txtIssueQty.Text != "" && ddPartyName.SelectedValue != "0")// && DTFressue.Rows[0]["Po_CompCode"].ToString() != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTFressue.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTFressue.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTFressue.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTFressue.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTFressue.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTFressue.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTFressue.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTFressue.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTFressue.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", Request.QueryString["rate"].ToString()); //DTFressue.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTFressue.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTFressue.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", txtRemark.Text);

                    cmd.Parameters.AddWithValue("@TargetBuyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@TargetStyle", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", DTFressue.Rows[0]["key_number"].ToString());
                    cmd.Parameters.AddWithValue("@compcode", DDLStockPremises.SelectedValue);// DTFressue.Rows[0]["Po_CompCode"].ToString());
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@Buyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTFressue.Rows[0]["key_number"].ToString());
                    // cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                    if (txtIssueQty.Text != "")
                    {
                        cmd.Parameters.AddWithValue("@PartyName", ddPartyName.SelectedValue);
                        cmd.Parameters.AddWithValue("@FIssueQty", txtIssueQty.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    }
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);
                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }
            }
            catch
            {
            }

            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);

                string url = "../Issue_Challan/IssueChallan.aspx?ChallanNo=" + ret + "&MatType=" + DTFressue.Rows[0]["materialtype"].ToString() + "";
                string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1100,height=800,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(update1.GetType(), "script", s, true);

                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "scriptKey", " var x; parent.parent.ajaxwin.close();  { window.location='../../../TandAapproval/FabricDetails.aspx?KeyNumber=" + Hkey_Number.Value + "&MatId=" + HMatid.Value + "&Colorid=" + HcolourID.Value + "&Print=" + HPrintID.Value + "&Size=" + HSize.Value + "&AccType=" + HType.Value + "&Type=" + HMatType.Value + "&Quality=" + HQualityID.Value + "&Process=" + HProcess.Value + "&Import=" + Himport.Value + "&Units=" + Hunit.Value + "&DataID=" + HDataID.Value + "&rebind=1';}", true);

                //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }
    }

    public void InsertSurPlus()
    {
        try
        {
            DataTable DTFressue = new DataTable();
            DTFressue = GetDataByID(int.Parse(HDataID.Value));

            string ret = string.Empty;

            try
            {
                if (txtSurplus.Text != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertSurPlusChallan]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTFressue.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTFressue.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTFressue.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTFressue.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTFressue.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTFressue.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTFressue.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTFressue.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTFressue.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", DTFressue.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTFressue.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTFressue.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", TxtSurPlusRemarks.Text);

                    cmd.Parameters.AddWithValue("@TargetBuyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@TargetStyle", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", DTFressue.Rows[0]["key_number"].ToString());
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@Buyer", DTFressue.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTFressue.Rows[0]["key_number"].ToString());
                    // cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                    if (txtSurplus.Text != "")
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", txtSurplus.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PartyName", 0);
                        cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    }
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);
                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }
            }
            catch
            {
            }

            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);

                string url = "../Issue_Challan/IssueChallan.aspx?ChallanNo=" + ret + "&MatType=" + DTFressue.Rows[0]["materialtype"].ToString() + "";
                string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1100,height=800,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(update1.GetType(), "script", s, true);
                //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }
    }
    public void InsertTo_OtherStyleWithPO()
    {
        try
        {
            string StrNewpo = string.Empty;
            DataTable DTWithPO = new DataTable();
            DTWithPO = GetDataByID(int.Parse(HDataID.Value));
            string ret = string.Empty;

            try
            {
                if ((TxtQtyWithPO.Text != "") && (ddBuyer.SelectedValue != "0") && (ddBuyer.SelectedValue != "0") && (ddKeyNumber.SelectedValue != "0"))
                {
                    StrNewpo = GetPONo(DTWithPO.Rows[0]["Import"].ToString(), retCompcode, DTWithPO.Rows[0]["materialtype"].ToString());


                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTWithPO.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTWithPO.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTWithPO.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTWithPO.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTWithPO.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTWithPO.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTWithPO.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTWithPO.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTWithPO.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", DTWithPO.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTWithPO.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTWithPO.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", txtRemark.Text);
                    cmd.Parameters.AddWithValue("@TargetBuyer", ddBuyer.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetStyle", ddStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", ddKeyNumber.SelectedValue);
                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DTWithPO.Rows[0]["Style"].ToString());
                    cmd.Parameters.AddWithValue("@Buyer", DTWithPO.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTWithPO.Rows[0]["key_number"].ToString());

                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", TxtQtyWithPO.Text);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", StrNewpo);
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);
                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();
                    con.Close();


                }

            }
            catch
            {
            }

            //}

            if (ret != "")
            {
                // BreakRequision(DTWithPO.Rows[0]["key_number"].ToString(), int.Parse(DTWithPO.Rows[0]["Style"].ToString()), int.Parse(DTWithPO.Rows[0]["BuyerID"].ToString()), "", int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["PrintID"].ToString()), int.Parse(DTWithPO.Rows[0]["ColorID"].ToString()), int.Parse(DTWithPO.Rows[0]["QualityID"].ToString()), float.Parse(TxtQtyWithPO.Text), ddKeyNumber.SelectedValue, int.Parse(ddStyle.SelectedValue), int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["AccType"].ToString() == "" ? "0" : DTWithPO.Rows[0]["AccType"].ToString()), int.Parse(DTWithPO.Rows[0]["Size"].ToString()), DTWithPO.Rows[0]["materialtype"].ToString());

                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Data Submitted Successfully');", true);

                //   BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //  BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }

    public void TransferToRequision()
    {
        try
        {
            string StrNewpo = string.Empty;
            DataTable DTWithPO = new DataTable();
            DTWithPO = GetDataByID(int.Parse(HDataID.Value));
            int newP = 0;
            int newC = 0;
            int newQ = 0;
            //BreakRequision(DTWithPO.Rows[0]["key_number"].ToString(), int.Parse(DTWithPO.Rows[0]["Style"].ToString()), int.Parse(DTWithPO.Rows[0]["BuyerID"].ToString()), "", int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["PrintID"].ToString()), int.Parse(DTWithPO.Rows[0]["ColorID"].ToString()), int.Parse(DTWithPO.Rows[0]["QualityID"].ToString()), float.Parse(TxtReqBreakQty.Text), DDLReqKey_No.SelectedValue, int.Parse(DDLReqStyle.SelectedValue), int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["AccType"].ToString() == "" ? "0" : DTWithPO.Rows[0]["AccType"].ToString()), int.Parse(DTWithPO.Rows[0]["Size"].ToString()), DTWithPO.Rows[0]["materialtype"].ToString(), int.Parse(DDLReqBuyer.SelectedValue));
            if (DDLPrint.SelectedValue != "" && DDLPrint.SelectedValue != "-Select-")
            {
                newP = int.Parse(DDLPrint.SelectedValue);
            }
            else
            {
                newP = 0;
            }

            if (DDLPrint.SelectedValue != "" && DDLPrint.SelectedValue != "-Select-")
            {
                newC = int.Parse(DDLColor.SelectedValue);
            }
            else
            {
                newC = 0;
            }
            if (DDLPrint.SelectedValue != "" && DDLPrint.SelectedValue != "-Select-")
            {
                newQ = int.Parse(DDLQuality.SelectedValue);
            }
            else
            {
                newQ = 0;
            }

            BreakRequision(DTWithPO.Rows[0]["key_number"].ToString(), int.Parse(DTWithPO.Rows[0]["Style"].ToString()), int.Parse(DTWithPO.Rows[0]["BuyerID"].ToString()), "", int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["PrintID"].ToString()), int.Parse(DTWithPO.Rows[0]["ColorID"].ToString()), int.Parse(DTWithPO.Rows[0]["QualityID"].ToString()), float.Parse(TxtReqBreakQty.Text), DDLReqKey_No.SelectedValue, int.Parse(DDLReqStyle.SelectedValue), int.Parse(DTWithPO.Rows[0]["MaterialID"].ToString()), int.Parse(DTWithPO.Rows[0]["AccType"].ToString() == "" ? "0" : DTWithPO.Rows[0]["AccType"].ToString()), int.Parse(DTWithPO.Rows[0]["Size"].ToString()), DTWithPO.Rows[0]["materialtype"].ToString(), int.Parse(DDLReqBuyer.SelectedValue), newP, newC, newQ, DTWithPO.Rows[0]["Process"].ToString());

        }
        catch
        {


        }

    }

    public void BreakRequision(string Keyno, int Style, int Buyer, string EdpNo, int Fabric, int Print, int Color, int Quality, float Qty, string NewKeyNo, int NewStyle, int Acc, int Type, int Size, string Mattype, int NewBuyer, int NewPrint, int NewColor, int NewQuality, string OldProcess)
    {
        int ret = 0;
        SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlCommand cmd = new SqlCommand("OL_SP_OlBreak_Order", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cn.Open();
        cmd.Parameters.AddWithValue("@Key_Number", Keyno);
        cmd.Parameters.AddWithValue("@Style", Style);
        cmd.Parameters.AddWithValue("@Buyer", Buyer);
        cmd.Parameters.AddWithValue("@EDP_Number", EdpNo);
        cmd.Parameters.AddWithValue("@Fabric", Fabric);
        cmd.Parameters.AddWithValue("@Print", Print);
        cmd.Parameters.AddWithValue("@Color", Color);
        cmd.Parameters.AddWithValue("@Quality", Quality);
        cmd.Parameters.AddWithValue("@NewQty", Qty);
        cmd.Parameters.AddWithValue("@NewKey_Number", NewKeyNo);
        cmd.Parameters.AddWithValue("@NewStyle", NewStyle);
        cmd.Parameters.AddWithValue("@Accessory", Acc);
        cmd.Parameters.AddWithValue("@Type", Type);
        cmd.Parameters.AddWithValue("@Size", Size);
        cmd.Parameters.AddWithValue("@MatType", Mattype);
        cmd.Parameters.AddWithValue("@NewBuyer", NewBuyer);

        cmd.Parameters.AddWithValue("@NewPrint", NewPrint);
        cmd.Parameters.AddWithValue("@NewColor", NewColor);
        cmd.Parameters.AddWithValue("@NewQuality", NewQuality);
        cmd.Parameters.AddWithValue("@BreakType", int.Parse(RdBtnList.SelectedValue));
        cmd.Parameters.AddWithValue("@NewProcess", DDLProcess.SelectedValue);
        cmd.Parameters.AddWithValue("@OldProcess", OldProcess);

        ret = cmd.ExecuteNonQuery();
        cn.Close();


        if (ret != 0)
        {
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Data Submitted Successfully');", true);
            return;
        }
        else
        {
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);
            return;
        }

    }
    public void InsertTo_OtherStyleWithOutPO()
    {
        try
        {
            DataTable DTWithoutPO = new DataTable();
            DTWithoutPO = GetDataByID(int.Parse(HDataID.Value));

            int ret = 0;
            try
            {


                if (TxtQtyWithoutPO.Text != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    //  SqlCommand cmd = new SqlCommand("SP_OLinsertAllocateNewStyle", con);
                    //  cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    for (int i = 0; i < RDWithoutPO.Items.Count; i++)
                    {
                        SqlCommand cmd = new SqlCommand("SP_OLinsertAllocateNewStyle", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        DropDownList DDLKey_Number = (DropDownList)RDWithoutPO.Items[i].FindControl("DDLKey_Number");
                        HiddenField HVendor = (HiddenField)RDWithoutPO.Items[i].FindControl("HVendor");
                        Label LblBalQty = (Label)RDWithoutPO.Items[i].FindControl("LblBalQty");
                        HiddenField HTableID = (HiddenField)RDWithoutPO.Items[i].FindControl("HTableID");
                        DropDownList DDLStyle = (DropDownList)RDWithoutPO.Items[i].FindControl("DDLStyle");
                        DropDownList DDLBuyer = (DropDownList)RDWithoutPO.Items[i].FindControl("DDLBuyer");
                        TextBox TxtEnteredQty = (TextBox)RDWithoutPO.Items[i].FindControl("TxtEnteredQty");

                        if (TxtEnteredQty.Text != "")
                        {
                            cmd.Parameters.AddWithValue("@MaterialType", DTWithoutPO.Rows[0]["materialtype"].ToString());
                            cmd.Parameters.AddWithValue("@MaterialID", DTWithoutPO.Rows[0]["MaterialID"].ToString());

                            cmd.Parameters.AddWithValue("@AccType", DTWithoutPO.Rows[0]["AccType"].ToString());
                            cmd.Parameters.AddWithValue("@Size", DTWithoutPO.Rows[0]["Size"].ToString());

                            cmd.Parameters.AddWithValue("@PrintID", DTWithoutPO.Rows[0]["PrintID"].ToString());
                            cmd.Parameters.AddWithValue("@Quality", DTWithoutPO.Rows[0]["QualityID"].ToString());

                            cmd.Parameters.AddWithValue("@ColorID", DTWithoutPO.Rows[0]["ColorID"].ToString());
                            cmd.Parameters.AddWithValue("@Total_Qty", DTWithoutPO.Rows[0]["Qty_In_StockPer"].ToString());

                            cmd.Parameters.AddWithValue("@UOM", DTWithoutPO.Rows[0]["Pur_UOM"].ToString());
                            cmd.Parameters.AddWithValue("@Rate", DTWithoutPO.Rows[0]["Rate"].ToString());
                            cmd.Parameters.AddWithValue("@Process", DTWithoutPO.Rows[0]["Process"].ToString());
                            cmd.Parameters.AddWithValue("@Import", DTWithoutPO.Rows[0]["Import"].ToString());
                            cmd.Parameters.AddWithValue("@remark", txtRemark.Text);

                            cmd.Parameters.AddWithValue("@TargetBuyer", DDLBuyer.SelectedValue);
                            cmd.Parameters.AddWithValue("@TargetStyle", DDLStyle.SelectedValue);
                            cmd.Parameters.AddWithValue("@TargetKeyNumber", DDLKey_Number.SelectedValue);
                            cmd.Parameters.AddWithValue("@compcode", retCompcode);
                            cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));
                            cmd.Parameters.AddWithValue("@general", "G");
                            cmd.Parameters.AddWithValue("@vendor", 0);
                            cmd.Parameters.AddWithValue("@Order_type", "Ge");
                            cmd.Parameters.AddWithValue("@Status", "Fresh");
                            cmd.Parameters.AddWithValue("@PO_NO", "");
                            cmd.Parameters.AddWithValue("@sname", 0);
                            cmd.Parameters.AddWithValue("@company", 1);
                            cmd.Parameters.AddWithValue("@factory", 8);
                            cmd.Parameters.AddWithValue("@USERNM", LoginName);
                            cmd.Parameters.AddWithValue("@username", LoginName);
                            cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                            cmd.Parameters.AddWithValue("@Merchant", 0);
                            cmd.Parameters.AddWithValue("@STYLE", DTWithoutPO.Rows[0]["Style"].ToString());
                            cmd.Parameters.AddWithValue("@Buyer", DTWithoutPO.Rows[0]["BuyerID"].ToString());
                            cmd.Parameters.AddWithValue("@Key_number", DTWithoutPO.Rows[0]["key_number"].ToString());

                            cmd.Parameters.AddWithValue("@PartyName", 0);
                            cmd.Parameters.AddWithValue("@FIssueQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithoutPOQty", TxtQtyWithoutPO.Text);
                            cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                            cmd.Parameters.AddWithValue("@TransferReusable", 0);
                            cmd.Parameters.AddWithValue("@DeadStock", 0);
                            cmd.Parameters.AddWithValue("@PO_Number", "");
                            cmd.Parameters.AddWithValue("@GRNNo", "");

                            cmd.Parameters.AddWithValue("@GRNTblid", HTableID.Value);
                            cmd.Parameters.AddWithValue("@GRNDeductQty", TxtEnteredQty.Text);


                            ret = ret + cmd.ExecuteNonQuery();

                        }
                    }
                    con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Record Saved Successfully!');", true);
                // BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //   BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }

    public void ReusableTransferTo_OtherStyle()
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }
            DataTable DTReusable = new DataTable();
            DTReusable = GetDataByID(int.Parse(HDataID.Value));

            int ret = 0;
            try
            {
                string strPCompCode = string.Empty, str = string.Empty, StrNewpo = string.Empty, StrNewGRNNO = string.Empty;
                //    str = "Select P_Compcode from Export_Order where Key_number='" + DTReusable.Rows[0]["key_number"].ToString() + "'";
                //  strPCompCode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                StrNewpo = GetPONo(DTReusable.Rows[0]["Import"].ToString(), retCompcode, DTReusable.Rows[0]["materialtype"].ToString());
                StrNewGRNNO = GetGRNNo(DTReusable.Rows[0]["Import"].ToString(), retCompcode, DTReusable.Rows[0]["materialtype"].ToString());


                if (TxtTrfGRN.Text != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    con.Open();

                    for (int i = 0; i < GVReuTransferOther.Items.Count; i++)
                    {

                        SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        Label LblBalanceQty = (Label)GVReuTransferOther.Items[i].FindControl("LblBalanceQty");
                        Label LblKey_Number = (Label)GVReuTransferOther.Items[i].FindControl("LblKey_Number");
                        Label LblStyle = (Label)GVReuTransferOther.Items[i].FindControl("LblStyle");
                        Label LblBuyer = (Label)GVReuTransferOther.Items[i].FindControl("LblBuyer");
                        Label LblReq_no = (Label)GVReuTransferOther.Items[i].FindControl("LblReq_no");
                        HiddenField HBuyerId = (HiddenField)GVReuTransferOther.Items[i].FindControl("HBuyerId");
                        HiddenField HStyleId = (HiddenField)GVReuTransferOther.Items[i].FindControl("HStyleId");

                        TextBox TxtReusableQty = (TextBox)GVReuTransferOther.Items[i].FindControl("TxtReusableQty");


                        if (float.Parse((TxtReusableQty.Text == "" ? "0" : TxtReusableQty.Text)) > 0)
                        {

                            cmd.Parameters.AddWithValue("@MaterialType", DTReusable.Rows[0]["materialtype"].ToString());
                            cmd.Parameters.AddWithValue("@MaterialID", DTReusable.Rows[0]["MaterialID"].ToString());

                            cmd.Parameters.AddWithValue("@AccType", DTReusable.Rows[0]["AccType"].ToString());
                            cmd.Parameters.AddWithValue("@Size", DTReusable.Rows[0]["Size"].ToString());

                            cmd.Parameters.AddWithValue("@PrintID", DTReusable.Rows[0]["PrintID"].ToString());
                            cmd.Parameters.AddWithValue("@Quality", DTReusable.Rows[0]["QualityID"].ToString());

                            cmd.Parameters.AddWithValue("@ColorID", DTReusable.Rows[0]["ColorID"].ToString());
                            cmd.Parameters.AddWithValue("@Total_Qty", DTReusable.Rows[0]["Qty_In_StockPer"].ToString());

                            cmd.Parameters.AddWithValue("@UOM", DTReusable.Rows[0]["Pur_UOM"].ToString());
                            cmd.Parameters.AddWithValue("@Rate", DTReusable.Rows[0]["Rate"].ToString());
                            cmd.Parameters.AddWithValue("@Process", DTReusable.Rows[0]["Process"].ToString());
                            cmd.Parameters.AddWithValue("@Import", DTReusable.Rows[0]["Import"].ToString());
                            cmd.Parameters.AddWithValue("@remark", txtRemark.Text);

                            cmd.Parameters.AddWithValue("@TargetBuyer", int.Parse((HBuyerId.Value == "" ? "0" : HBuyerId.Value)));
                            cmd.Parameters.AddWithValue("@TargetStyle", int.Parse((HStyleId.Value == "" ? "0" : HStyleId.Value)));
                            cmd.Parameters.AddWithValue("@TargetKeyNumber", LblKey_Number.Text);


                            cmd.Parameters.AddWithValue("@compcode", retCompcode);
                            cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));

                            cmd.Parameters.AddWithValue("@general", "G");
                            cmd.Parameters.AddWithValue("@vendor", 0);
                            cmd.Parameters.AddWithValue("@Order_type", "Ge");
                            cmd.Parameters.AddWithValue("@Status", "Fresh");
                            cmd.Parameters.AddWithValue("@PO_NO", "");
                            cmd.Parameters.AddWithValue("@sname", 0);
                            cmd.Parameters.AddWithValue("@company", 1);
                            cmd.Parameters.AddWithValue("@factory", 8);
                            cmd.Parameters.AddWithValue("@USERNM", LoginName);
                            cmd.Parameters.AddWithValue("@username", LoginName);
                            cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                            cmd.Parameters.AddWithValue("@Merchant", 0);

                            cmd.Parameters.AddWithValue("@STYLE", DTReusable.Rows[0]["Style"].ToString());
                            cmd.Parameters.AddWithValue("@Buyer", DTReusable.Rows[0]["BuyerID"].ToString());
                            cmd.Parameters.AddWithValue("@Key_number", DTReusable.Rows[0]["key_number"].ToString());

                            cmd.Parameters.AddWithValue("@PartyName", 0);
                            cmd.Parameters.AddWithValue("@FIssueQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                            cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                            cmd.Parameters.AddWithValue("@RTransferStyle", TxtReusableQty.Text);
                            cmd.Parameters.AddWithValue("@TransferReusable", 0);
                            cmd.Parameters.AddWithValue("@DeadStock", 0);
                            cmd.Parameters.AddWithValue("@PO_Number", StrNewpo);
                            cmd.Parameters.AddWithValue("@GRNNo", StrNewGRNNO);
                            cmd.Parameters.AddWithValue("@Req_noD", LblReq_no.Text);
                            cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);
                            ret = ret + cmd.ExecuteNonQuery();
                        }
                    }

                    con.Close();
                    Insert_GRN(StrNewpo, StrNewGRNNO, DTReusable.Rows[0]["materialtype"].ToString());
                }

            }
            catch
            {
            }

            //}

            if (ret != 0)
            {
                //  string Pcompcode = string.Empty;
                // string str_CompCode = "select P_CompCode  from EXPORT_ORDER where KEY_NUMBER='" + DTReusable.Rows[0]["key_number"].ToString() + "'";
                // Pcompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                //   BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //  BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void Insert_GRN(string PO_No, string GRNNo, string MatType)
    {
        int ret = 0;
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();

            SqlCommand cmd = new SqlCommand("SP_OLINsertGRN", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaterialType", MatType);

            cmd.Parameters.AddWithValue("@PO_Number", PO_No);
            cmd.Parameters.AddWithValue("@GRNNo", GRNNo);

            ret = ret + cmd.ExecuteNonQuery();

            con.Close();


        }
        catch
        {
        }


    }
    public void TransferTo_Reusable(string TxtTransferReusable)
    {
        try
        {

            DataTable DTTransReusable = new DataTable();
            DTTransReusable = GetDataByID(int.Parse(HDataID.Value));

            string ret = string.Empty;

            try
            {
                if (TxtTransferReusable != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTTransReusable.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTTransReusable.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTTransReusable.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTTransReusable.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTTransReusable.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTTransReusable.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTTransReusable.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTTransReusable.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTTransReusable.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", DTTransReusable.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTTransReusable.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTTransReusable.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", txtRemarkReusable.Text);

                    cmd.Parameters.AddWithValue("@TargetBuyer", DTTransReusable.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@TargetStyle", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", DTTransReusable.Rows[0]["key_number"].ToString());

                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));

                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@Buyer", DTTransReusable.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTTransReusable.Rows[0]["key_number"].ToString());


                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", TxtTransferReusable);
                    cmd.Parameters.AddWithValue("@DeadStock", 0);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@Req_noD", "");
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();


                    //ret = ret + cmd.ExecuteNonQuery();
                    con.Close();

                    //  SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    // DataTable dt = new DataTable();
                    //   ad.Fill(dt);
                    //  ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();
                    //  con.Close();
                }

            }
            catch
            {
            }

            //}

            if (ret != "0")
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);
                //ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Record Successfully saved !');", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            //   BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    public void TransferTo_DeadStock()
    {
        try
        {

            DataTable DTTransDead = new DataTable();
            DTTransDead = GetDataByID(int.Parse(HDataID.Value));

            string ret = string.Empty;
            try
            {
                if (txtDeadLock.Text != "")
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("[sp_InsertTransferLeftOver]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    cmd.Parameters.AddWithValue("@MaterialType", DTTransDead.Rows[0]["materialtype"].ToString());
                    cmd.Parameters.AddWithValue("@MaterialID", DTTransDead.Rows[0]["MaterialID"].ToString());

                    cmd.Parameters.AddWithValue("@AccType", DTTransDead.Rows[0]["AccType"].ToString());
                    cmd.Parameters.AddWithValue("@Size", DTTransDead.Rows[0]["Size"].ToString());

                    cmd.Parameters.AddWithValue("@PrintID", DTTransDead.Rows[0]["PrintID"].ToString());
                    cmd.Parameters.AddWithValue("@Quality", DTTransDead.Rows[0]["QualityID"].ToString());

                    cmd.Parameters.AddWithValue("@ColorID", DTTransDead.Rows[0]["ColorID"].ToString());
                    cmd.Parameters.AddWithValue("@Total_Qty", DTTransDead.Rows[0]["Qty_In_StockPer"].ToString());

                    cmd.Parameters.AddWithValue("@UOM", DTTransDead.Rows[0]["Pur_UOM"].ToString());
                    cmd.Parameters.AddWithValue("@Rate", DTTransDead.Rows[0]["Rate"].ToString());
                    cmd.Parameters.AddWithValue("@Process", DTTransDead.Rows[0]["Process"].ToString());
                    cmd.Parameters.AddWithValue("@Import", DTTransDead.Rows[0]["Import"].ToString());
                    cmd.Parameters.AddWithValue("@remark", txtRemarkDead.Text);

                    cmd.Parameters.AddWithValue("@TargetBuyer", DTTransDead.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@TargetStyle", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@TargetKeyNumber", DTTransDead.Rows[0]["key_number"].ToString());


                    cmd.Parameters.AddWithValue("@compcode", retCompcode);
                    cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToString("dd-MMM-yyyy"));

                    cmd.Parameters.AddWithValue("@general", "G");
                    cmd.Parameters.AddWithValue("@vendor", 0);
                    cmd.Parameters.AddWithValue("@Order_type", "Ge");
                    cmd.Parameters.AddWithValue("@Status", "Fresh");
                    cmd.Parameters.AddWithValue("@PO_NO", "");
                    cmd.Parameters.AddWithValue("@sname", 0);
                    cmd.Parameters.AddWithValue("@company", 1);
                    cmd.Parameters.AddWithValue("@factory", 8);
                    cmd.Parameters.AddWithValue("@USERNM", LoginName);
                    cmd.Parameters.AddWithValue("@username", LoginName);
                    cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@Merchant", 0);
                    cmd.Parameters.AddWithValue("@STYLE", DDlKeyStyle.SelectedValue);
                    cmd.Parameters.AddWithValue("@Buyer", DTTransDead.Rows[0]["BuyerID"].ToString());
                    cmd.Parameters.AddWithValue("@Key_number", DTTransDead.Rows[0]["key_number"].ToString());
                    cmd.Parameters.AddWithValue("@PartyName", 0);
                    cmd.Parameters.AddWithValue("@FIssueQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithPOQty", 0);
                    cmd.Parameters.AddWithValue("@GRNwithoutPOQty", 0);
                    cmd.Parameters.AddWithValue("@RTransferStyle", 0);
                    cmd.Parameters.AddWithValue("@TransferReusable", 0);
                    cmd.Parameters.AddWithValue("@DeadStock", txtDeadLock.Text);
                    cmd.Parameters.AddWithValue("@PO_Number", "");
                    cmd.Parameters.AddWithValue("@GRNNo", "");
                    cmd.Parameters.AddWithValue("@Width", DDLWidth.SelectedValue);
                    //ret = ret + cmd.ExecuteNonQuery();
                    // con.Close();

                    SqlDataAdapter ad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    ret = dt.Rows.Count == 0 ? "0" : dt.Rows[0][0].ToString();

                    con.Close();
                }

            }
            catch
            {
            }



            if (ret != "0")
            {

                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('New Challan No Genrate : " + ret + "');", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            // BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    #endregion
    #region Bind Party
    public void BindPartyDropdown()
    {

        string str = "";
        if (HMatType.Value == "A")
            str = " Select Vendor from IssueA where Key_number ='" + Hkey_Number.Value + "' and Accessory ='" + HMatid.Value + "' and [Type] ='" + HType.Value + "' and Size ='" + HSize.Value + "' and Colour ='" + HcolourID.Value + "' ";
        else
            str = " Select Vendor from IssueF where Key_number ='" + Hkey_Number.Value + "' and Fabric ='" + HMatid.Value + "' and [Print] ='"
                + HPrintID.Value + "' and Colour ='" + HcolourID.Value + "' and Quality =   '" + HQualityID.Value
                + "' and case when isnull(ProcessWF,'') = '' then Process  else ProcessWF end =  '" + HProcess.Value + "'";

        str = " Select '0' as 'id','- Select -' as Party Union select id,Alias as Party from PTY_MT where isnull(UnitInHouse,0)=1 and id in ("+ str + ") and isnull([TYPE],'')<>'NOT IN USE'   ";
        str += "  order by Party asc";
        //and PREMISES in (Select PR.id from PREMISES C inner join PREMISES PR on PR.companyid = C.companyid   where C.CompCode = '" + DDLStockPremises.SelectedValue + "') ) 
        //str = "(Select '0' as 'id','- Select -' as Party Union select id,Alias as Party from PTY_MT where isnull(UnitInHouse,0)=1 and NAME Like 'Cutting%' and isnull([TYPE],'')<>'NOT IN USE'   ";
        //str += " and PREMISES in (Select PR.id from PREMISES C inner join PREMISES PR on PR.companyid = C.companyid   where C.CompCode = '" + DDLStockPremises.SelectedValue + "') )  order by Party asc";
        dtParty = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ddPartyName.DataSource = dtParty;
        ddPartyName.DataTextField = "Party";
        ddPartyName.DataValueField = "id";
        ddPartyName.DataBind();

        //str = "Select '0' as 'id','- Select -' as Party Union  Select Id,Name Party from PTY_MT where isnull(UnitInterTransfer,0)=1 and isnull([TYPE],'')<>'NOT IN USE'  order by Party asc";
        //dtParty = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //DDLAssortedParty.DataSource = dtParty;
        //DDLAssortedParty.DataTextField = "Party";
        //DDLAssortedParty.DataValueField = "id";
        //DDLAssortedParty.DataBind();




    }
    #endregion
    #region Get New PONO from Table
    public string GetPONo(string Import, string compcode, string MatType)
    {
        string str = string.Empty;
        string NewPONumber = string.Empty;
        try
        {

            str = "Select dbo.ol_GenratePoNo(" + Import + ",'" + compcode + "','" + MatType + "')";
            NewPONumber = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            return NewPONumber;
        }
        catch
        {
            return NewPONumber;
        }


    }
    #endregion
    #region Get New GRN from Table
    public string GetGRNNo(string Import, string compcode, string MatType)
    {
        string str = string.Empty;
        string NewGRNNo = string.Empty;
        try
        {

            str = "Select dbo.ol_GenrateGRN_No(" + Import + ",'" + compcode + "','" + MatType + "','')";
            NewGRNNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            return NewGRNNo;
        }
        catch
        {
            return NewGRNNo;
        }


    }
    #endregion
    #region Grid Without Po ItemCreated
    protected void RDWithoutPO_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox TxtEnteredQty = (TextBox)itemS.FindControl("TxtEnteredQty");
            DropDownList DDLKey_Number = (DropDownList)itemS.FindControl("DDLKey_Number");

            TxtEnteredQty.Attributes.Add("onchange", "CheckValidData2('" + itemS.ItemIndex + "')");
            DDLKey_Number.Attributes.Add("onchange", "CheckAlreadyselect('" + itemS.ItemIndex + "')");

        }
    }
    #endregion
    #region Grid Without Po ItemDataBound
    protected void RDWithoutPO_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            try
            {
                DataTable dt = new DataTable();
                HiddenField HVendor = (HiddenField)e.Item.FindControl("HVendor");
                DropDownList DDLBuyer = (DropDownList)e.Item.FindControl("DDLBuyer");
                DropDownList DDLStyle = (DropDownList)e.Item.FindControl("DDLStyle");
                Label LblBalQty = (Label)e.Item.FindControl("LblBalQty");
                HiddenField HTableID = (HiddenField)e.Item.FindControl("HTableID");

                DropDownList DDLKey_Number = (DropDownList)e.Item.FindControl("DDLKey_Number");

                dt = BindGridDropDownBuyerStyleKey("", "", int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 0, 0, Hkey_Number.Value, int.Parse(HVendor.Value), int.Parse(HTableID.Value));
                DDLBuyer.DataSource = dt;
                DDLBuyer.DataTextField = "Buyer";
                DDLBuyer.DataValueField = "id";
                DDLBuyer.DataBind();
                DDLBuyer.SelectedIndex = 0;

                dt = BindGridDropDownBuyerStyleKey(DDLBuyer.SelectedValue, "", int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 1, 0, Hkey_Number.Value, int.Parse(HVendor.Value), int.Parse(HTableID.Value));
                DDLStyle.DataSource = dt;
                DDLStyle.DataTextField = "StyleNo";
                DDLStyle.DataValueField = "id";
                DDLStyle.DataBind();
                DDLStyle.SelectedIndex = 0;

                dt = BindGridDropDownBuyerStyleKey("", DDLStyle.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 0, 1, Hkey_Number.Value, int.Parse(HVendor.Value), int.Parse(HTableID.Value));
                DDLKey_Number.DataSource = dt;
                DDLKey_Number.DataTextField = "Key_Number";
                DDLKey_Number.DataValueField = "Key_Number";
                DDLKey_Number.DataBind();
                DDLKey_Number.Items.Insert(0, "-Select-");




            }
            catch { }
        }
    }
    #endregion
    #region Bind Without PO Grid
    public void BindAllocateWithoutPO(string Key, int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType)
    {
        try
        {
            SqlParameter[] ParamWithout = new SqlParameter[11];
            ParamWithout[0] = new SqlParameter("@MatId", SqlDbType.Int);
            ParamWithout[0].Size = 2000;
            ParamWithout[0].Value = FabACC;

            ParamWithout[1] = new SqlParameter("@Printid", SqlDbType.Int);
            ParamWithout[1].Size = 2000;
            ParamWithout[1].Value = Prnt;

            ParamWithout[2] = new SqlParameter("@ColorID", SqlDbType.Int);
            ParamWithout[2].Size = 2000;
            ParamWithout[2].Value = color;

            ParamWithout[3] = new SqlParameter("@Quality", SqlDbType.Int);
            ParamWithout[3].Size = 2000;
            ParamWithout[3].Value = Qlty;

            ParamWithout[4] = new SqlParameter("@UOM", SqlDbType.VarChar);
            ParamWithout[4].Size = 2000;
            ParamWithout[4].Value = Unit;

            ParamWithout[5] = new SqlParameter("@Import", SqlDbType.Int);
            ParamWithout[5].Size = 2000;
            ParamWithout[5].Value = Import;

            ParamWithout[6] = new SqlParameter("@Type", SqlDbType.Int);
            ParamWithout[6].Size = 2000;
            ParamWithout[6].Value = Type;

            ParamWithout[7] = new SqlParameter("@Size", SqlDbType.Int);
            ParamWithout[7].Size = 2000;
            ParamWithout[7].Value = Size;

            ParamWithout[8] = new SqlParameter("@process", SqlDbType.VarChar);
            ParamWithout[8].Size = 2000;
            ParamWithout[8].Value = Process;

            ParamWithout[9] = new SqlParameter("@MatType", SqlDbType.VarChar);
            ParamWithout[9].Size = 2000;
            ParamWithout[9].Value = MatType;

            ParamWithout[10] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            ParamWithout[10].Size = 2000;
            ParamWithout[10].Value = Key;


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLSelectAlloWithoutPO", ParamWithout).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RDWithoutPO.DataSource = dt;
                RDWithoutPO.DataBind();
                RDWithoutPO.Visible = true;
            }
            else
            {
                RDWithoutPO.Visible = false;
            }
        }
        catch { }


    }
    #endregion
    #region BindGrid DropDown
    public DataTable BindGridDropDownBuyerStyleKey(string Buyerid, string styleno, int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType, int BindBuyer, int BindStyle, int BindKey, string KeyNumber, int vendor, int TblID)
    {
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[18];
            paramsToStore[0] = new SqlParameter("@FabAcc", SqlDbType.Int);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = FabACC;

            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = Prnt;

            paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.Int);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = color;

            paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = Qlty;

            paramsToStore[4] = new SqlParameter("@UOM", SqlDbType.VarChar);
            paramsToStore[4].Size = 2000;
            paramsToStore[4].Value = Unit;

            paramsToStore[5] = new SqlParameter("@Import", SqlDbType.Int);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = Import;

            paramsToStore[6] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[6].Size = 2000;
            paramsToStore[6].Value = Type;

            paramsToStore[7] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[7].Size = 2000;
            paramsToStore[7].Value = Size;

            paramsToStore[8] = new SqlParameter("@process", SqlDbType.VarChar);
            paramsToStore[8].Size = 2000;
            paramsToStore[8].Value = Process;

            paramsToStore[9] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[9].Size = 2000;
            paramsToStore[9].Value = MatType;

            paramsToStore[10] = new SqlParameter("@BindBuyer", SqlDbType.Int);
            paramsToStore[10].Size = 2000;
            paramsToStore[10].Value = BindBuyer;

            paramsToStore[11] = new SqlParameter("@BindStyle", SqlDbType.Int);
            paramsToStore[11].Size = 2000;
            paramsToStore[11].Value = BindStyle;

            paramsToStore[12] = new SqlParameter("@BindKey_Number", SqlDbType.Int);
            paramsToStore[12].Size = 2000;
            paramsToStore[12].Value = BindKey;


            paramsToStore[13] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[13].Size = 2000;
            paramsToStore[13].Value = Buyerid;


            paramsToStore[14] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[14].Size = 2000;
            paramsToStore[14].Value = styleno;


            paramsToStore[15] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            paramsToStore[15].Size = 2000;
            paramsToStore[15].Value = KeyNumber;


            paramsToStore[16] = new SqlParameter("@vendorId", SqlDbType.VarChar);
            paramsToStore[16].Size = 2000;
            paramsToStore[16].Value = vendor;


            paramsToStore[17] = new SqlParameter("@TblID", SqlDbType.Int);
            paramsToStore[17].Size = 2000;
            paramsToStore[17].Value = TblID;


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLBindGRIDBuyerStyleKeyNumber", paramsToStore).Tables[0];

            return dt;
        }
        catch
        {
            return dt;
        }
    }
    #endregion
    #region KeyNumber selectionchange
    protected void DDLKey_Number_TextChanged(object sender, EventArgs e)
    {
        try
        {

            DropDownList DDLKey_Number = (DropDownList)sender;

            GridDataItem gvItem = (GridDataItem)DDLKey_Number.NamingContainer;
            HiddenField HVendor = (HiddenField)gvItem.FindControl("HVendor");
            Label LblWPOBalQty = (Label)gvItem.FindControl("LblWPOBalQty");
            HiddenField HTableID = (HiddenField)gvItem.FindControl("HTableID");
            DropDownList DDLStyle = (DropDownList)gvItem.FindControl("DDLStyle");
            DropDownList DDLBuyer = (DropDownList)gvItem.FindControl("DDLBuyer");

            DataTable dt = new DataTable();
            if (DDLKey_Number.SelectedItem.Text.Trim().ToUpper() != "-SELECT-")
            {
                dt = BindGridDropDownBuyerStyleKey(DDLBuyer.SelectedValue, DDLStyle.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 0, 0, DDLKey_Number.SelectedValue, int.Parse(HVendor.Value), int.Parse(HTableID.Value));
                LblWPOBalQty.Text = dt.Rows[0]["BalQty"].ToString();
            }
            else
            {
                LblWPOBalQty.Text = "";
            }
        }
        catch { }
    }
    #endregion
    #region Style selection change
    protected void DDLStyle_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList DDLStyle = (DropDownList)sender;
            GridDataItem gvItem = (GridDataItem)DDLStyle.NamingContainer;
            HiddenField HVendor = (HiddenField)gvItem.FindControl("HVendor");
            Label LblBalQty = (Label)gvItem.FindControl("LblBalQty");
            HiddenField HTableID = (HiddenField)gvItem.FindControl("HTableID");
            DropDownList DDLBuyer = (DropDownList)gvItem.FindControl("DDLBuyer");
            DropDownList DDLKey_Number = (DropDownList)gvItem.FindControl("DDLKey_Number");

            DataTable dt = new DataTable();
            dt = BindGridDropDownBuyerStyleKey("", DDLStyle.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 0, 1, Hkey_Number.Value, int.Parse(HVendor.Value), int.Parse(HTableID.Value));
            DDLKey_Number.DataSource = dt;
            DDLKey_Number.DataTextField = "Key_Number";
            DDLKey_Number.DataValueField = "Key_Number";
            DDLKey_Number.DataBind();
            DDLKey_Number.Items.Insert(0, "-Select-");
        }
        catch { }
    }
    #endregion
    #region Set Permission on Page
    public void SetPermissionWiseDisplay()
    {

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }


        DataTable dt = new DataTable();
        dt = WService.GetPermissions("LEFT OVER", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'FRESHISSUE' ";
        if (Dv.Count != 0)
        {
            TRFreshIssueHead.Visible = true;
            TRFreshIssueData.Visible = true;
            TRFreshHR.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'GRNWITHPO' ";
        if (Dv.Count != 0)
        {
            //  TRGRNWITHPOHead.Visible = true;
            //   TRGRNWITHPOHR.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'GRNWITHREQUISION' ";
        if (Dv.Count != 0)
        {
            //  TRGRnBreakLine.Visible = true;
            // TRGRnBreak.Visible = true;
            //   TxtReqBreakQty.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'GRNWITHOUTPO' ";
        if (Dv.Count != 0)
        {
            // TRGRNWITHOUTPOHead.Visible = true;
            // TRGRNWITHOUTPOHead1.Visible = true;
            //  TRGRNWITHOUTPOData.Visible = true;
            // TRGRNWITHOUTPOHR.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'REUSABLEWITHSTYLE' ";
        if (Dv.Count != 0)
        {
            // TRReusableHead.Visible = true;
            // TRReusableHead1.Visible = true;
            // TRReusableData.Visible = true;
            // TRreusableHR.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'TRANSFERREUSABLE' ";
        if (Dv.Count != 0)
        {
            TRTransferReusableHead.Visible = true;
            TRTransferReusableHR.Visible = true;

        }
        Dv.RowFilter = " PermissionName = 'DEADSTOCK' ";
        if (Dv.Count != 0)
        {
            TRDeadStockData.Visible = true;
            TRDeadStockHR.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'LEFTOVERSURPLUS' ";
        if (Dv.Count != 0)
        {
            TR2.Visible = true;
            TR1.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'LEFTOVERASSORTED' ";
        if (Dv.Count != 0)
        {
            TRIssueToAssortedHead.Visible = true;
            TRIssueToAssortedContent.Visible = true;
            TRIssueToAssorted.Visible = true;
        }

    }
    #endregion
    #region Fire Trigger for refresh data
    public void Executetrigger(string Key_Number, string TransferKey_Number)
    {
        string str = "";
        int ret = 0;
        try
        {
            str = "TriggerKeyNoUpdatetion '" + Key_Number + "'";
            str += "TriggerKeyNoUpdatetion '" + TransferKey_Number + "'";

            ret = int.Parse(SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());

        }
        catch
        {

        }
    }
    #endregion
    #region Validate to maxvalue
    public Boolean validateMaxprodIssue()
    {
        float Total = 0;

        if (txtIssueQty.Text != "")
        {
            Total = float.Parse(txtIssueQty.Text);
        }

        if (TxtQtyWithPO.Text != "")
        {
            Total = Total + float.Parse(TxtQtyWithPO.Text);
        }
        if (TxtQtyWithoutPO.Text != "")
        {
            Total = Total + float.Parse(TxtQtyWithoutPO.Text);
        }

        if (TxtTrfGRN.Text != "")
        {
            Total = Total + float.Parse(TxtTrfGRN.Text);
        }

        if (TxtTransferReusable.Text != "")
        {
            Total = Total + float.Parse(TxtTransferReusable.Text);
        }
        if (txtDeadLock.Text != "")
        {
            Total = Total + float.Parse(txtDeadLock.Text);
        }
        if (float.Parse(LblBalQty.Text) < Total)
        {

            ScriptManager.RegisterStartupScript(update1, update1.GetType(), "Alert", "alert('Maximum Qty overflow  production Existing Qty is " + float.Parse(LblBalQty.Text) + "');", true);


            HcheckMaxQty.Value = "1";
            txtIssueQty.Text = "";
            TxtQtyWithPO.Text = "";
            TxtQtyWithoutPO.Text = "";
            TxtTrfGRN.Text = "";
            TxtTransferReusable.Text = "";
            txtDeadLock.Text = "";
            return false;
        }
        else
        {
            HcheckMaxQty.Value = "0";
            return true;
        }
    }
    #endregion
    #region Requision transfer Buyer Style change event
    protected void DDLReqBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = BindReqData(int.Parse(HMatid.Value), 1, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 0, 1, int.Parse(DDLReqBuyer.SelectedValue), 0, "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            DDLReqStyle.DataSource = dt;
            DDLReqStyle.DataTextField = "STYLENO";
            DDLReqStyle.DataValueField = "StyleID";
            DDLReqStyle.DataBind();
            DDLReqStyle.Items.Insert(0, "-Select-");
            // DDLReqStyle.SelectedIndex = 1;
            Divrequision.Attributes.Add("class", "dis");
        }
        catch { }
    }
    protected void DDLReqStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();

            dt = BindReqData(int.Parse(HMatid.Value), 1, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 0, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            DDLReqKey_No.DataSource = dt;
            DDLReqKey_No.DataTextField = "KEY_NUMBER";
            DDLReqKey_No.DataValueField = "KEY_NUMBER";
            DDLReqKey_No.DataBind();
            DDLReqKey_No.Items.Insert(0, "-Select-");
            Divrequision.Attributes.Add("class", "dis");
        }
        catch { }
    }
    #endregion

    #region Bind Buyer Style Key_Number
    public DataTable BindReqData(int FabACC, int Prnt, int color, int Qlty, string Unit, int Import, int Type, int Size, string Process, string MatType, int BindBuyer, int BindStyle, int BindKey, int BuyerId, int StyleID, string SelKeyNo, int MatVal, int PrintVal, int ColorVal, int BreakType)
    {
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[21];
            paramsToStore[0] = new SqlParameter("@FabAcc", SqlDbType.Int);
            paramsToStore[0].Value = FabACC;

            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
            paramsToStore[1].Value = Prnt;

            paramsToStore[2] = new SqlParameter("@Colour", SqlDbType.Int);
            paramsToStore[2].Value = color;

            paramsToStore[3] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[3].Value = Qlty;

            paramsToStore[4] = new SqlParameter("@UOM", SqlDbType.VarChar);
            paramsToStore[4].Value = Unit;

            paramsToStore[5] = new SqlParameter("@Import", SqlDbType.Int);
            paramsToStore[5].Value = Import;

            paramsToStore[6] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[6].Value = Type;

            paramsToStore[7] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[7].Value = Size;

            paramsToStore[8] = new SqlParameter("@process", SqlDbType.VarChar);
            paramsToStore[8].Value = Process;

            paramsToStore[9] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[9].Value = MatType;

            paramsToStore[10] = new SqlParameter("@BindBuyer", SqlDbType.Int);
            paramsToStore[10].Value = BindBuyer;

            paramsToStore[11] = new SqlParameter("@BindStyle", SqlDbType.Int);
            paramsToStore[11].Value = BindStyle;

            paramsToStore[12] = new SqlParameter("@BindKey_Number", SqlDbType.Int);
            paramsToStore[12].Value = BindKey;


            paramsToStore[13] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[13].Value = BuyerId;


            paramsToStore[14] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[14].Value = StyleID;

            paramsToStore[15] = new SqlParameter("@SelKey_Number", SqlDbType.VarChar);
            paramsToStore[15].Value = SelKeyNo;


            paramsToStore[16] = new SqlParameter("@MatId", SqlDbType.Int);
            paramsToStore[16].Value = HMatid.Value;

            paramsToStore[17] = new SqlParameter("@PrintId", SqlDbType.Int);
            paramsToStore[17].Value = HPrintID.Value;

            paramsToStore[18] = new SqlParameter("@ColorID", SqlDbType.Int);
            paramsToStore[18].Value = HcolourID.Value;

            paramsToStore[19] = new SqlParameter("@BreakType", SqlDbType.Int);
            paramsToStore[19].Value = BreakType;

            paramsToStore[20] = new SqlParameter("@QualityID", SqlDbType.Int);
            paramsToStore[20].Value = HQualityID.Value;



            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OLBindDropdown", paramsToStore).Tables[0];

            return dt;
        }
        catch
        {
            return dt;
        }
    }

    #endregion
    #region Requision Data
    public DataTable GetAllowedQtytoTransferINRequision(string Key_no, int FabACC, int Prnt, int color, int Qlty, string MatType)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            paramsToStore[0].Value = Key_no;

            paramsToStore[1] = new SqlParameter("@Fabric", SqlDbType.Int);
            paramsToStore[1].Value = FabACC;

            paramsToStore[2] = new SqlParameter("@Print", SqlDbType.Int);
            paramsToStore[2].Value = Prnt;

            paramsToStore[3] = new SqlParameter("@Color", SqlDbType.Int);
            paramsToStore[3].Value = color;

            paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
            paramsToStore[4].Value = Qlty;

            paramsToStore[5] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[5].Value = MatType;

            paramsToStore[6] = new SqlParameter("@OldKeyNo", SqlDbType.VarChar);
            paramsToStore[6].Value = Hkey_Number.Value;

            paramsToStore[7] = new SqlParameter("@BreakType", SqlDbType.Int);
            paramsToStore[7].Value = int.Parse(RdBtnList.SelectedValue);

            paramsToStore[8] = new SqlParameter("@Process", SqlDbType.VarChar);
            paramsToStore[8].Value = HProcess.Value;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_GetAllowedQtyReq", paramsToStore).Tables[0];
        }
        catch { }
        return dt;


    }
    protected void DDLReqKey_No_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = GetAllowedQtytoTransferINRequision(DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), HMatType.Value);
            if (dt.Rows.Count > 0)
            {
                LblallowedValue.Text = Math.Round(float.Parse(dt.Rows[0]["CalOrderQty"].ToString()), 0).ToString();
            }
            else
            { LblallowedValue.Text = "0"; }
            Divrequision.Attributes.Add("class", "dis");

            dt = BindReqData(0, 1, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));

            DDLFabric.DataSource = dt;
            DDLFabric.DataTextField = "FABRIC";
            DDLFabric.DataValueField = "ID";
            DDLFabric.DataBind();
            DDLFabric.Items.Insert(0, "-Select-");


            //DDLFabric.SelectedIndex = 1;

            DDLFabric.SelectedValue = HMatid.Value;
            // DDLFabric.Enabled = false;


            dt = BindReqData(1, 1, 0, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), 0, int.Parse(RdBtnList.SelectedValue));
            DDLColor.DataSource = dt;
            DDLColor.DataTextField = "NAME";
            DDLColor.DataValueField = "ID";
            DDLColor.DataBind();
            DDLColor.Items.Insert(0, "-Select-");

        }
        catch { }

    }
    protected void DDLFabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = BindReqData(1, 0, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
            DDLPrint.DataSource = dt;
            DDLPrint.DataTextField = "Print";
            DDLPrint.DataValueField = "ID";
            DDLPrint.DataBind();
            DDLPrint.Items.Insert(0, "-Select-");
        }
        catch { }

    }
    protected void DDLPrint_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = BindReqData(1, 1, 0, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), 0, int.Parse(RdBtnList.SelectedValue));
            DDLColor.DataSource = dt;
            DDLColor.DataTextField = "NAME";
            DDLColor.DataValueField = "ID";
            DDLColor.DataBind();
            DDLColor.Items.Insert(0, "-Select-");
        }
        catch { }

    }

    protected void DDLColor_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = BindReqData(1, 1, 1, 0, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), int.Parse(DDLColor.SelectedValue), int.Parse(RdBtnList.SelectedValue));
            DDLQuality.DataSource = dt;
            DDLQuality.DataTextField = "QUALITY";
            DDLQuality.DataValueField = "ID";
            DDLQuality.DataBind();
            ListItem item = new ListItem();
            item.Value = "0";
            item.Text = "-Select-";
            DDLQuality.Items.Insert(0, item);
        }
        catch { }

    }
    #endregion
    protected void RdBtnList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();

        dt = BindReqData(1, 1, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 0, 1, 1, 0, 0, "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));

        //dt = BindReqData(1, 1, 1, 1, Unit, import, Type, size, ProcessType, MatType, 0, 1, 1, 0, 0, "", int.Parse(HMatid.Value), 0, 0, int.Parse(RdBtnList.SelectedValue));
        DDLReqBuyer.DataSource = dt;
        DDLReqBuyer.DataTextField = "Buyer";
        DDLReqBuyer.DataValueField = "BuyerID";
        DDLReqBuyer.DataBind();
        DDLReqBuyer.Items.Insert(0, "-Select-");
        DDLReqBuyer.SelectedIndex = 0;
        Divrequision.Attributes.Add("class", "dis");
    }
    protected void DDLQuality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = BindReqData(1, 1, 1, 1, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), "0", HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), int.Parse(DDLColor.SelectedValue), int.Parse(RdBtnList.SelectedValue));
            //  dt = BindReqData(1, 1, 1, 0, Hunit.Value, int.Parse(Himport.Value), int.Parse(HType.Value), int.Parse(HSize.Value), HProcess.Value, HMatType.Value, 1, 1, 1, int.Parse(DDLReqBuyer.SelectedValue), int.Parse(DDLReqStyle.SelectedValue), DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), int.Parse(DDLColor.SelectedValue), int.Parse(RdBtnList.SelectedValue));
            DDLProcess.DataSource = dt;
            DDLProcess.DataTextField = "Process";
            DDLProcess.DataValueField = "Process";
            DDLProcess.DataBind();
            DDLProcess.Items.Insert(0, "-Select-");
        }
        catch { }
    }
    protected void DDLProcess_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        //dt = GetAllowedQtytoTransferINRequision(DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(HPrintID.Value), int.Parse(HcolourID.Value), int.Parse(HQualityID.Value), HMatType.Value);
        dt = GetAllowedQtytoTransferINRequision(DDLReqKey_No.SelectedValue, int.Parse(HMatid.Value), int.Parse(DDLPrint.SelectedValue), int.Parse(DDLColor.SelectedValue), int.Parse(DDLQuality.SelectedValue), HMatType.Value);

        if (dt.Rows.Count > 0)
        {
            LblallowedValue.Text = Math.Round(float.Parse(dt.Rows[0]["CalOrderQty"].ToString()), 0).ToString();
        }
        else
        { LblallowedValue.Text = "0"; }

    }

    protected void DDLStockPremises_SelectedIndexChanged(object sender, EventArgs e)
    {
        LblBalQty.Text = GetProcessedQty();
    }

    protected void DDlKeyStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        LblBalQty.Text = GetProcessedQty();
    }

}