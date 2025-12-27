using AjaxControlToolkit;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_Search_Default : System.Web.UI.Page
{
    GGWebService WService = new GGWebService();
    public static int PendingFlag = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            HLoginId.Value = Session["UID"].ToString();
            HCompcode.Value = Session["CookieConnection"].ToString();
            if (HLoginId.Value != "1019" && HLoginId.Value != "1089" && HLoginId.Value != "1025" && HLoginId.Value != "509")
            {
                Response.Redirect("UserRemarks.aspx");
                return;
            }

            CheckUser();
            BindPermisesCombobox();
            txt_DateFrom.Text = String.Format("{0:dd-MMM-yyyy}", DateTime.Now.AddDays(-5)); // "01-Aug-2015";// String.Format("{0:dd-MMM-yyyy}", DateTime.Now.AddDays(-1));
            txt_DateTo.Text = String.Format("{0:dd-MMM-yyyy}", DateTime.Now);
            BindBuyerComboBox();
            PendingFlag = 0;
            string KeyNumbers = string.Empty;
            KeyNumbers = GetKeyNumber();

            if(Request.QueryString["KeyNo"] != null)
            {
                KeyNumbers = Request.QueryString["KeyNo"].ToString();
            }

            SetPermission();
            BindUserList();
            BindGrid(KeyNumbers);

        }
    }
    private void BindPermisesCombobox()
    {

        string strget = String.Empty;
        if (Session["UserGroupPremises"] != null && Session["UserGroupPremises"].ToString() != "")
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + Session["UserGroupPremises"].ToString() + ") order by [select] desc";
        else
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        RCB_Premisis.DataSource = dt;
        RCB_Premisis.DataTextField = "PREMISES";
        RCB_Premisis.DataValueField = "id";
        RCB_Premisis.DataBind();
        for (int i = 0; i < RCB_Premisis.Items.Count; i++)
        {
            //if (RCB_Premisis.Items[i].Text == Session["CompanyUnit"].ToString())
            //{
            ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = true;
            //RCB_Premisis.SelectedValue = RCB_Premisis.Items.FindItemByText(Session["CompanyUnit"].ToString()).Value;
            //  break;
            //}
        }


    }
    public void BindBuyerComboBox()
    {
        string Str = string.Empty;
        string Premises = string.Empty;
        Premises = GetPermises();

        DataTable dtBuyer = new DataTable();
        RCB_Buyer.Items.Clear();

        if (RadioBtn_Buyer.SelectedValue == "0")
        {
            //Str = "Select Distinct Buyer,BuyerID ID   from View_CompleteStyleDetail VC Left Join VW_Prod_Premises     P on VC.Key_number = P.Key_number where ShippedStatus=" + RCB_ShippedStatus.SelectedValue + " and ShippedStatus='" + RCB_ShippedStatus.SelectedValue + "' ";
            //Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";
            //Str += " and  (Case When p.P_Count = 1 Then P.CompCode Else p.BookCompCode End ) in (Select compcode from PREMISES where id in(Select item from dbo.split('" + Premises + "',',')))";

            Str = "Select Distinct Buyer,BuyerID ID   from View_CompleteStyleDetail   where ShippedStatus=" + RCB_ShippedStatus.SelectedValue + " and ShippedStatus='" + RCB_ShippedStatus.SelectedValue + "' ";
            Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";

        }
        else
        {
            Str = "Select Distinct Merchant Buyer,MerchatID ID   from View_CompleteStyleDetail  where ShippedStatus=" + RCB_ShippedStatus.SelectedValue + "";
            Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";

            //Str = "Select Distinct Merchant Buyer,MerchatID ID   from View_CompleteStyleDetail VC Left Join VW_Prod_Premises     P on VC.Key_number = P.Key_number where ShippedStatus=" + RCB_ShippedStatus.SelectedValue + "";
            //Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";
            //Str += " and (Case When p.P_Count = 1 Then P.CompCode Else p.BookCompCode End )  in (Select compcode from PREMISES where id in(Select item from dbo.split('" + Premises + "',',')))";
        }
        dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

        if (dtBuyer.Rows.Count > 0)
        {
            RCB_Buyer.SelectedValue = null;

            RCB_Buyer.DataSource = dtBuyer;
            RCB_Buyer.DataTextField = "Buyer";
            RCB_Buyer.DataValueField = "id";

            RCB_Buyer.DataBind();


        }
    }
    public void BindBrandComboBox()
    {
        string Str = string.Empty;
        string BuyerName = string.Empty;
        string Premises = string.Empty;
        BuyerName = GetBuyers();
        Premises = GetPermises();
        DataTable dtBrand = new DataTable();
        RCB_Brand.Items.Clear();

        //Str = "Select Distinct  brand,BrandID ID  from View_CompleteStyleDetail VC Left Join VW_Prod_Premises     P on VC.Key_number = P.Key_number where BuyerID in(Select item from dbo.Split('" + BuyerName + "',','))";
        //Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";
        //Str += " and (Case When p.P_Count = 1 Then P.CompCode Else p.BookCompCode End ) in (Select compcode from PREMISES where id in(Select item from dbo.split('" + Premises + "',',')))";

        Str = "Select Distinct  brand,BrandID ID  from View_CompleteStyleDetail  where BuyerID in(Select item from dbo.Split('" + BuyerName + "',','))";
        Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";

        dtBrand = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

        if (dtBrand.Rows.Count > 0)
        {
            RCB_Brand.SelectedValue = null;
            RCB_Brand.DataSource = dtBrand;
            RCB_Brand.DataTextField = "brand";
            RCB_Brand.DataValueField = "id";

            RCB_Brand.DataBind();


        }
    }
    public void BindStyleComboBox()
    {
        string Str = string.Empty;

        string Premises = string.Empty;
        Premises = GetPermises();


        DataTable dtStyle = new DataTable();
        RCB_Style.Items.Clear();
        //Str = "Select Distinct StyleID ID, STYLENo  from View_CompleteStyleDetail VC Left Join VW_Prod_Premises     P on VC.Key_number = P.Key_number where brandID='" + RCB_Brand.SelectedValue + "'";
        //Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";
        //Str += " and   (Case When p.P_Count = 1 Then P.CompCode Else p.BookCompCode End ) in (Select compcode from PREMISES where id in(Select item from dbo.split('" + Premises + "',',')))";

        Str = "Select Distinct StyleID ID, STYLENo  from View_CompleteStyleDetail  where brandID='" + RCB_Brand.SelectedValue + "'";
        Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";

        dtStyle = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

        if (dtStyle.Rows.Count > 0)
        {
            RCB_Style.SelectedValue = null;
            RCB_Style.DataSource = dtStyle;
            RCB_Style.DataTextField = "STYLENo";
            RCB_Style.DataValueField = "id";

            RCB_Style.DataBind();


        }
    }

    public void BindKeyNumberComboBox()
    {
        string Str = string.Empty;
        string Premises = string.Empty;
        Premises = GetPermises();

        DataTable dtKeyNumber = new DataTable();
        RCB_KeyNumber.Items.Clear();

        //Str = "Select Distinct VC.KEY_NUMBER  from View_CompleteStyleDetail  VC Left Join VW_Prod_Premises     P on VC.Key_number = P.Key_number where StyleID='" + RCB_Style.SelectedValue + "'";
        //Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";
        //Str += " and   (Case When p.P_Count = 1 Then P.CompCode Else p.BookCompCode End ) in (Select compcode from PREMISES where id in(Select item from dbo.split('" + Premises + "',',')))";

        Str = "Select Distinct KEY_NUMBER  from View_CompleteStyleDetail   where StyleID='" + RCB_Style.SelectedValue + "'";
        Str += " and Final_Ship_Date between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "'";

        dtKeyNumber = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

        if (dtKeyNumber.Rows.Count > 0)
        {
            RCB_KeyNumber.SelectedValue = null;
            RCB_KeyNumber.DataSource = dtKeyNumber;
            RCB_KeyNumber.DataTextField = "KEY_NUMBER";
            RCB_KeyNumber.DataValueField = "KEY_NUMBER";

            RCB_KeyNumber.DataBind();


        }
    }
    public string GetPermises()
    {
        string s = "";
        string Premises = "";

        CheckBox Header_cbxItem = (CheckBox)RCB_Premisis.Header.FindControl("Header_cbxItem");
        Header_cbxItem.Checked = true;


        try
        {
            for (int i = 0; i < RCB_Premisis.Items.Count; i++)
            {
                if (((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Premisis.Items[i].Value + ",";
                    Premises = Premises + RCB_Premisis.Items[i].Text + ",";
                }
            }
            if (s == "")
            {
                for (int i = 0; i < RCB_Premisis.Items.Count; i++)
                {
                    //if (RCB_Premisis.Items[i].Text == Session["CompanyUnit"].ToString())
                    // {
                    ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = true;
                    RCB_Premisis.SelectedValue = RCB_Premisis.Items.FindItemByText(Session["CompanyUnit"].ToString()).Value;
                    // break;
                    //  }
                }
            }
        }
        catch
        {
        }

        RCB_Premisis.Text = Premises;
        return s.TrimEnd(',');
    }

    public string GetBuyers()
    {
        string s = "";
        try
        {
            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Buyer.Items[i].Value + ",";
                }
            }
            if (s == "")
            {
                string u = "";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs from tbl_DefaultBuyers where User_ID='" + Session["UID"] + "'").Tables[0];
                string[] str_BuyerList;
                if (RadioBtn_Buyer.SelectedValue == "0")
                    str_BuyerList = dt.Rows[0]["BuyerIDs"].ToString().Split(',');
                else
                    str_BuyerList = dt.Rows[0]["MerchantIDs"].ToString().Split(',');
                for (int i = 0; i < RCB_Buyer.Items.Count; i++)
                {
                    if (str_BuyerList.Contains(RCB_Buyer.Items[i].Value))
                    {
                        ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;
                        u = u + RCB_Buyer.Items.FindItemByValue(RCB_Buyer.Items[i].Value).Text + ",";
                    }
                }
                u = u.TrimEnd(',');
                RCB_Buyer.Text = u;
            }

        }
        catch
        {
        }
        return s.TrimEnd(',');
    }
    protected void RCB_KeyNumber_TextChanged(object sender, EventArgs e)
    {
        if (RCB_KeyNumber.Text.Trim() != "")
            BindGrid(RCB_KeyNumber.Text.Trim());
        else
        {
            string KeyNumbers = string.Empty;
            KeyNumbers = GetKeyNumber();
            BindGrid(KeyNumbers);
        }
        ExecuteCallColor();
    }
    protected void RCB_Style_TextChanged(object sender, EventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindKeyNumberComboBox();
        string KeyNumbers = string.Empty;
        KeyNumbers = GetKeyNumber();
        BindGrid(KeyNumbers);
        ExecuteCallColor();
    }
    protected void RCB_Brand_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindStyleComboBox();
        // string KeyNumbers = string.Empty;
        // KeyNumbers = GetKeyNumber();
        // BindGrid(KeyNumbers);
        ExecuteCallColor();
    }
    protected void RCB_Buyer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindBrandComboBox();
        // string KeyNumbers = string.Empty;
        // KeyNumbers = GetKeyNumber();
        // BindGrid(KeyNumbers);
        ExecuteCallColor();
    }
    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindBuyerComboBox();
        // string KeyNumbers = string.Empty;
        //  KeyNumbers = GetKeyNumber();
        //  BindGrid(KeyNumbers);
        ExecuteCallColor();
    }
    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindBuyerComboBox();
        //   string KeyNumbers = string.Empty;
        //   KeyNumbers = GetKeyNumber();
        //   BindGrid(KeyNumbers);
        ExecuteCallColor();
    }
    protected void RCBTNAStatus_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {

    }
    protected void RCB_ShippedStatus_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        ShippedStatusEvent();
        BindBuyerComboBox();
    }
    protected void RCB_Premisis_TextChanged(object sender, EventArgs e)
    {
        RCB_KeyNumber.Text = "";
        BindBuyerComboBox();
        ExecuteCallColor();
    }
    protected void RadioBtn_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindBuyerComboBox();
        ExecuteCallColor();
    }
    protected void btn_Execute_Click(object sender, EventArgs e)
    {
        string KeyNumbers = string.Empty;
        KeyNumbers = GetKeyNumber();
        BindGrid(KeyNumbers);
        ExecuteNormalCallColor();
    }
    #region Method: Shipped Status Change Method
    public void ShippedStatusEvent()
    {
        try
        {
            if (RCB_ShippedStatus.SelectedValue == "0")
            {
                txt_DateFrom.Text = "1-" + String.Format("{0:MMMM}", DateTime.Now.AddMonths(-1)) + "-" + DateTime.Now.Year;
                if (((DataTable)ViewState["dt_Setting"]).Rows.Count > 0 && ViewState["dt_Setting"] != null)
                {
                    int days = Convert.ToInt32(((DataTable)ViewState["dt_Setting"]).Rows[0]["Shipped_Days"]);
                    txt_DateTo.Text = Convert.ToDateTime(txt_DateFrom.Text).AddDays(days).ToString("dd-MMM-yyyy");
                }
                else
                {
                    txt_DateTo.Text = DateTime.Now.Day.ToString() + "-" + String.Format("{0:MMMM}", DateTime.Now) + "-" + DateTime.Now.Year;
                    TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - Convert.ToDateTime(txt_DateFrom.Text);
                }
            }
        }
        catch
        {
        }
    }
    #endregion

    public void BindGrid(string Key_Number)
    {
        try
        {
            string str = string.Empty;
            int UserFabLock = 0;
            int UserAccLock = 0;
            int UserProdLock = 0;
            UserFabLock = PendingFlag;
            UserAccLock = PendingFlag;
            UserProdLock = PendingFlag;

            if (GrdMasterSearch.MasterTableView.GetColumn("FabRemarksD").Display == true)
                str = "SP_OLBindMasterSeacrh '" + Key_Number + "'," + PendingFlag + ",1,'" + HLoginId.Value + "'," + UserFabLock + "," + UserAccLock + "," + UserProdLock + ",'" + HCompcode.Value + "' ";
            else if (GrdMasterSearch.MasterTableView.GetColumn("FabRemarksD").Display != true)
                str = "SP_OLBindMasterSeacrh '" + Key_Number + "'," + PendingFlag + ",0,'" + HLoginId.Value + "'," + UserFabLock + "," + UserAccLock + "," + UserProdLock + ",'" + HCompcode.Value + "' ";
            
            DataSet dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            DataView DtV = dt.Tables[0].DefaultView;

            //if (PendingFlag == 1)
            //{
            //    DtV.RowFilter = "LockRemark = false";
            //    dt = DtV.ToTable();
            //}


            // ViewState["MasterData"] = dt;
            GrdMasterSearch.DataSource = dt;
            GrdMasterSearch.DataBind();

            DataGrid2.DataSource = dt.Tables[1];
            DataGrid2.DataBind();

        }
        catch { }
    }
    public string GetKeyNumber()
    {
        DataTable dtKey = new DataTable();
        string BuyerName = string.Empty;
        string Premises = string.Empty;
        try
        {

            BuyerName = GetBuyers();
            Premises = GetPermises();

            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@ShippedStatus", SqlDbType.VarChar);
            param[0].Value = RCB_ShippedStatus.SelectedValue;

            param[1] = new SqlParameter("@Premisses", SqlDbType.NVarChar);
            param[1].Value = Premises;

            param[2] = new SqlParameter("@ToDate", SqlDbType.NVarChar);
            param[2].Value = txt_DateTo.Text;

            param[3] = new SqlParameter("@DateFrom", SqlDbType.NVarChar);
            param[3].Value = txt_DateFrom.Text;

            param[4] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
            param[4].Value = BuyerName;

            param[5] = new SqlParameter("@Brand", SqlDbType.NVarChar);
            param[5].Value = RCB_Brand.SelectedValue;

            param[6] = new SqlParameter("@Style", SqlDbType.NVarChar);
            param[6].Value = RCB_Style.Text.Trim();

            param[7] = new SqlParameter("@Key_NUmber", SqlDbType.NVarChar);
            param[7].Value = RCB_KeyNumber.Text.Trim();

            param[8] = new SqlParameter("@BuyerMerCheck", SqlDbType.NVarChar);
            if (RadioBtn_Buyer.SelectedValue == "0")
                param[8].Value = 1;
            else
                param[8].Value = 2;
            dtKey = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_GetAllKeys", param).Tables[0];


        }
        catch { }
        if (dtKey.Rows.Count > 0)
        {
            return dtKey.Rows[0][0].ToString();
        }
        else
            return "";
    }
    protected void GrdMasterSearch_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        //   GrdMasterSearch.DataSource = (DataTable)ViewState["MasterData"];
    }
    protected void BtUpdate_Click(object sender, EventArgs e)
    {
        int checkAny = 0;
        int ret = 0;
        try
        {

            foreach (Telerik.Web.UI.GridDataItem rw in GrdMasterSearch.MasterTableView.Items)
            {
                Label LblKey_Number = (Label)rw.FindControl("LblKey_Number");
                HiddenField HColorID = (HiddenField)rw.FindControl("HColorID");
                HiddenField HPrintID = (HiddenField)rw.FindControl("HPrintID");
                Label LblPONumber = (Label)rw.FindControl("LblPONumber");
                TextBox TxtProdRemarks = (TextBox)rw.FindControl("TxtProDremarks");
                TextBox TxtFabricRemarks = (TextBox)rw.FindControl("TxtFabricDremarks");
                CheckBox CheckSelect = (CheckBox)rw.FindControl("CheckSelect");
                LinkButton LnkProdRemarks = (LinkButton)rw.FindControl("LnkProdRemarks");
                LinkButton LnkFabricRemarks = (LinkButton)rw.FindControl("LnkFabricRemarks");
                CheckBox chkLockRemark = (CheckBox)rw.FindControl("CheckLock");
                Label LblpoType = (Label)rw.FindControl("LblpoType");
                FileUpload FileUpload1 = (FileUpload)rw.FindControl("FileUpload1");
                Label LblDesc = (Label)rw.FindControl("LblDesc");
                TextBox TxtFabricremarksD = (TextBox)rw.FindControl("TxtFabricremarksD");
                CheckBox CheckLockD = (CheckBox)rw.FindControl("CheckLockD");

                DropDownList DDLFabuserList = (DropDownList)rw.FindControl("DDLFabuserList");
                DropDownList DDLAccuserList = (DropDownList)rw.FindControl("DDLAccuserList");
                DropDownList DDLProduserList = (DropDownList)rw.FindControl("DDLProduserList");

                CheckBox CheckUserFabLock = (CheckBox)rw.FindControl("CheckUserFabLock");
                CheckBox CheckUserAccLock = (CheckBox)rw.FindControl("CheckUserAccLock");
                CheckBox CheckUserProdLock = (CheckBox)rw.FindControl("CheckUserProdLock");
                TextBox TxtAccRemarks = (TextBox)rw.FindControl("TxtAccRemarks");
                string NewFileName = string.Empty;

                //NewFileName = LblKey_Number.Text;
                NewFileName = "S" + LblKey_Number.Text + "_" + HColorID.Value;

                string virtualFolder = "~//OnLinePDF//";
                string physicalFolder = Server.MapPath(virtualFolder);

                //    string physicalFolder = "\\\\192.168.41.4:82\\OnLinePDF\\";
                string extension="";
                if(FileUpload1.PostedFile!=null)
                  extension = Path.GetExtension(FileUpload1.PostedFile.FileName);

                if (CheckSelect.Checked)
                {
                    string Filestring = string.Empty;
                    if (File.Exists(physicalFolder + NewFileName + extension))
                    {
                        File.Delete(physicalFolder + NewFileName + extension);
                    }

                    if (extension != "")
                    {
                        FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
                        Filestring = string.Empty;
                        Filestring = NewFileName + extension;
                    }
                    else
                    {
                        Filestring = "";
                    }

                    checkAny = 1;

                    SqlParameter[] param = new SqlParameter[20];
                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    param[0].Value = LblKey_Number.Text;
                    param[1] = new SqlParameter("@ColorId", SqlDbType.NVarChar);
                    param[1].Value = HColorID.Value;
                    param[2] = new SqlParameter("@ProdRemarks", SqlDbType.VarChar);
                    param[2].Value = TxtProdRemarks.Text;
                    param[3] = new SqlParameter("@FabricRemark", SqlDbType.VarChar);
                    param[3].Value = TxtFabricRemarks.Text;
                    param[4] = new SqlParameter("@lockRemark", SqlDbType.NVarChar);
                    param[4].Value = (chkLockRemark.Checked == true ? "1" : "0");

                    param[5] = new SqlParameter("@PO_type", SqlDbType.NVarChar);
                    param[5].Value = LblpoType.Text;

                    param[6] = new SqlParameter("@File1", SqlDbType.NVarChar);
                    param[6].Value = Filestring;

                    param[7] = new SqlParameter("@Desc", SqlDbType.NVarChar);
                    param[7].Value = LblDesc.Text;

                    param[8] = new SqlParameter("@FabricRemarksD", SqlDbType.NVarChar);
                    param[8].Value = TxtFabricremarksD.Text;

                    param[9] = new SqlParameter("@LockRemarksD", SqlDbType.NVarChar);
                    param[9].Value = (CheckLockD.Checked == true ? "1" : "0");

                    param[10] = new SqlParameter("@PrintId", SqlDbType.Int);
                    param[10].Value = (HPrintID.Value == "" ? "0" : HPrintID.Value);

                    param[11] = new SqlParameter("@AccessoryRemarks", SqlDbType.VarChar);
                    param[11].Value = TxtAccRemarks.Text;

                    param[12] = new SqlParameter("@FabUserID", SqlDbType.Int);
                    param[12].Value = DDLFabuserList.SelectedValue;

                    param[13] = new SqlParameter("@AccUserID", SqlDbType.Int);
                    param[13].Value = DDLAccuserList.SelectedValue;

                    param[14] = new SqlParameter("@ProdUserID", SqlDbType.Int);
                    param[14].Value = DDLProduserList.SelectedValue;

                    param[15] = new SqlParameter("@FinalUserID", SqlDbType.Int);
                    param[15].Value = 0;

                    param[16] = new SqlParameter("@LoginUserID", SqlDbType.Int);
                    param[16].Value = (HLoginId.Value == "" ? "0" : HLoginId.Value);

                    param[17] = new SqlParameter("@UserFabLock", SqlDbType.Int);
                    param[17].Value = (CheckUserFabLock.Checked == true ? "1" : "0");

                    param[18] = new SqlParameter("@UserAccLock", SqlDbType.Int);
                    param[18].Value = (CheckUserAccLock.Checked == true ? "1" : "0");

                    param[19] = new SqlParameter("@UserProdLock", SqlDbType.Int);
                    param[19].Value = (CheckUserProdLock.Checked == true ? "1" : "0");

                    ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLUpdateRemarks", param).ToString());
                }
            }
            if (checkAny == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Please Select a record to save.');", true);
                return;
            }
            if (ret > 0)
            {
                string KeyNumbers = string.Empty;
                KeyNumbers = GetKeyNumber();
                BindGrid(KeyNumbers);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Record Approved successfully.');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Some error occur please try later.');", true);
                return;
            }
        }
        catch { }
    }
    protected void GrdMasterSearch_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox TxtProDremarks = (TextBox)itemS.FindControl("TxtProDremarks");
            TextBox TxtFabricDremarks = (TextBox)itemS.FindControl("TxtFabricDremarks");
            CheckBox CheckLock = (CheckBox)itemS.FindControl("CheckLock");
            LinkButton LnkFabricRemarks = (LinkButton)itemS.FindControl("LnkFabricRemarks");
            LinkButton LnkProdRemarks = (LinkButton)itemS.FindControl("LnkProdRemarks");
            FileUpload FileUpload1 = (FileUpload)itemS.FindControl("FileUpload1");
            LinkButton LnkBrowse = (LinkButton)itemS.FindControl("LnkBrowse");
            TextBox TxtFabricremarksD = (TextBox)itemS.FindControl("TxtFabricremarksD");
            CheckBox CheckLockD = (CheckBox)itemS.FindControl("CheckLockD");

            DropDownList DDLFabuserList = (DropDownList)itemS.FindControl("DDLFabuserList");
            DropDownList DDLAccuserList = (DropDownList)itemS.FindControl("DDLAccuserList");
            DropDownList DDLProduserList = (DropDownList)itemS.FindControl("DDLProduserList");

            TextBox TxtAccRemarks = (TextBox)itemS.FindControl("TxtAccRemarks");

            ImageButton ImgButtonAssignTask = (ImageButton)itemS.FindControl("ImgButtonAssignTask");




            //LinkButton LnkAssignTask = (LinkButton)itemS.FindControl("LnkAssignTask");

            TxtProDremarks.Attributes.Add("onkeypress", " Chk_Select('" + itemS.ItemIndex + "','p')");
            TxtFabricDremarks.Attributes.Add("onkeypress", " Chk_Select('" + itemS.ItemIndex + "','f')");
            CheckLock.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");

            TxtFabricremarksD.Attributes.Add("onkeypress", " Chk_Select('" + itemS.ItemIndex + "','f')");
            CheckLockD.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");
            //LnkBrowse.Attributes.Add("onclick", "return showUpload('" + itemS.ItemIndex + "');");

            // LnkBrowse.Attributes.Add("onchange", "return CheckFile(this,'" + itemS.ItemIndex + "');");
            FileUpload1.Attributes.Add("onchange", "return CheckFile(this,'" + itemS.ItemIndex + "');");

            DDLFabuserList.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");
            DDLAccuserList.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");
            DDLProduserList.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");
            TxtAccRemarks.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");
            ImgButtonAssignTask.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "','f')");

        }
    }
    protected void BtnOk1_Click(object sender, EventArgs e)
    {
        Button BtnOk1 = (Button)sender;
        TextBox TxtFabricDremarks = (TextBox)BtnOk1.FindControl("TxtFabricDremarks");
        LinkButton LnkFabricRemarks = (LinkButton)BtnOk1.FindControl("LnkFabricRemarks");
        CheckBox CheckSelect = (CheckBox)BtnOk1.FindControl("CheckSelect");
        if (TxtFabricDremarks.Text.Length > 10)
        {
            LnkFabricRemarks.Text = TxtFabricDremarks.Text.Substring(0, 10) + "..";
        }
        else
        {
            LnkFabricRemarks.Text = TxtFabricDremarks.Text;
        }
        LnkFabricRemarks.ToolTip = TxtFabricDremarks.Text;
        CheckSelect.Checked = true;

    }
    protected void BtnOk_Click(object sender, EventArgs e)
    {
        Button BtnOk = (Button)sender;
        TextBox TxtProDremarks = (TextBox)BtnOk.FindControl("TxtProDremarks");
        LinkButton LnkProdRemarks = (LinkButton)BtnOk.FindControl("LnkProdRemarks");
        CheckBox CheckSelect = (CheckBox)BtnOk.FindControl("CheckSelect");

        if (TxtProDremarks.Text.Length > 10)
        {
            LnkProdRemarks.Text = TxtProDremarks.Text.Substring(0, 10) + "..";
        }
        else
        {
            LnkProdRemarks.Text = TxtProDremarks.Text;
        }
        LnkProdRemarks.ToolTip = TxtProDremarks.Text;
        CheckSelect.Checked = true;

    }
    protected void GrdMasterSearch_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            //ModalPopupExtender ModalPopUpextender = (ModalPopupExtender)e.Item.FindControl("ModalPopUpextender");
            //ModalPopupExtender ModalPopUpextender1 = (ModalPopupExtender)e.Item.FindControl("ModalPopUpextender1");
            //if (e.CommandName == "LnkProd")
            //{
            //    ModalPopUpextender.Show();
            //}
            //if (e.CommandName == "LnkFabric")
            //{
            //    ModalPopUpextender1.Show();
            //}
        }
    }
    protected void LnkFabricRemarks_Click(object sender, EventArgs e)
    {
        LinkButton LnkFabricRemarks = (LinkButton)sender;
        // TxtFabricDremarks.Text = LnkFabricRemarks.ToolTip;
        //ModalPopUpextender1.Show();
    }
    public void ExecuteCallColor()
    {

        btn_Execute.ForeColor = System.Drawing.Color.Red;
    }
    public void ExecuteNormalCallColor()
    {

        btn_Execute.ForeColor = System.Drawing.Color.White;
    }
    protected void BtnPending_Click(object sender, EventArgs e)
    {
        PendingFlag = 0;
        string KeyNumbers = string.Empty;
        KeyNumbers = GetKeyNumber();
        BindGrid(KeyNumbers);

        BtnPending.Style.Add("border", "1px solid #800000;");
        BtnAll.Style.Add("border", "0px solid");
        BtnComplete.Style.Add("border", "0px solid");

    }
    protected void BtnAll_Click(object sender, EventArgs e)
    {
        PendingFlag = 2;
        string KeyNumbers = string.Empty;
        KeyNumbers = GetKeyNumber();
        BindGrid(KeyNumbers);

        BtnAll.Style.Add("border", "1px solid #800000;");
        BtnPending.Style.Add("border", "0px solid");
        BtnComplete.Style.Add("border", "0px solid");
    }
    protected void GrdMasterSearch_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {



            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox TxtProDremarks = (TextBox)itemS.FindControl("TxtProDremarks");
            TextBox TxtFabricDremarks = (TextBox)itemS.FindControl("TxtFabricDremarks");
            CheckBox CheckLock = (CheckBox)itemS.FindControl("CheckLock");
            LinkButton LnkFabricRemarks = (LinkButton)itemS.FindControl("LnkFabricRemarks");
            LinkButton LnkProdRemarks = (LinkButton)itemS.FindControl("LnkProdRemarks");
            FileUpload FileUpload1 = (FileUpload)itemS.FindControl("FileUpload1");

            CheckBox CheckLockD = (CheckBox)itemS.FindControl("CheckLockD");
            TextBox TxtFabricremarksD = (TextBox)itemS.FindControl("TxtFabricremarksD");
            LinkButton LnkFabricRemarksD = (LinkButton)itemS.FindControl("LnkFabricRemarksD");
            DropDownList DDLAccuserList = (DropDownList)itemS.FindControl("DDLAccuserList");
            DropDownList DDLFabuserList = (DropDownList)itemS.FindControl("DDLFabuserList");
            DropDownList DDLProduserList = (DropDownList)itemS.FindControl("DDLProduserList");

            TextBox TxtAccRemarks = (TextBox)itemS.FindControl("TxtAccRemarks");

            HiddenField HFabricUserId = (HiddenField)itemS.FindControl("HFabricUserId");
            HiddenField HAccessoryUserId = (HiddenField)itemS.FindControl("HAccessoryUserId");
            HiddenField HProdUserId = (HiddenField)itemS.FindControl("HProdUserId");
            LinkButton LnkAccRemarks = (LinkButton)itemS.FindControl("LnkAccRemarks");
            CheckBox CheckUserFabLock = (CheckBox)itemS.FindControl("CheckUserFabLock");
            CheckBox CheckUserProdLock = (CheckBox)itemS.FindControl("CheckUserProdLock");
            CheckBox CheckUserAccLock = (CheckBox)itemS.FindControl("CheckUserAccLock");

            TextBox TxtFabric_UserRemarks = (TextBox)itemS.FindControl("TxtFabric_UserRemarks");

            HiddenField HStyleID = (HiddenField)itemS.FindControl("HStyleID");

            Label LblKey_Number = (Label)itemS.FindControl("LblKey_Number");
            Label lblAttLink = (Label)itemS.FindControl("lblAttLink");
            Label LblStyleNo = (Label)itemS.FindControl("LblStyleNo");

            string url = "../../../UploadDocument/UploadDocNew.aspx?KeyNo=" + LblKey_Number.Text.Trim() + "&StyleNo=" + HStyleID.Value.Trim() + "";
            url = "javascript:window.open('../../../UploadDocument/UploadDocNew.aspx?KeyNo=" + LblKey_Number.Text.Trim()
                + "&StyleNo=" + HStyleID.Value.Trim() + "&StyleName=" + LblStyleNo.Text.Trim() + "";
            string Linknew = " <a herf=\"#\" onClick=\"" + url + "','mywi2endow','width=610,height=430,Left=50, scrollbars=yes,resizable=yes')\">Attached </a> ";

            lblAttLink.Text = Linknew;


            DDLAccuserList.DataSource = ViewState["UserList"];
            DDLAccuserList.DataValueField = "Id";
            DDLAccuserList.DataTextField = "Name";
            DDLAccuserList.DataBind();
            DDLAccuserList.SelectedValue = HAccessoryUserId.Value;

            DDLFabuserList.DataSource = ViewState["UserList"];
            DDLFabuserList.DataValueField = "Id";
            DDLFabuserList.DataTextField = "Name";
            DDLFabuserList.DataBind();
            DDLFabuserList.SelectedValue = HFabricUserId.Value;

            DDLProduserList.DataSource = ViewState["UserList"];
            DDLProduserList.DataValueField = "Id";
            DDLProduserList.DataTextField = "Name";
            DDLProduserList.DataBind();
            DDLProduserList.SelectedValue = HProdUserId.Value;


            //  if (HLoginId.Value == "1019" || HLoginId.Value == "1089" || HLoginId.Value == "1025" || HLoginId.Value == "509")
            if (Usercheck.Value == "1")
            {
                if (GrdMasterSearch.MasterTableView.GetColumn("FabRemarksD").Display != true)
                {
                    if (CheckLock.Checked == true)
                    {
                        itemS.ForeColor = System.Drawing.Color.Green;
                        LnkFabricRemarks.ForeColor = System.Drawing.Color.Green;
                        LnkProdRemarks.ForeColor = System.Drawing.Color.Green;
                        CheckLock.ForeColor = System.Drawing.Color.Green;
                        CheckLock.Enabled = false;
                        TxtProDremarks.Enabled = false;
                        TxtFabricDremarks.Enabled = false;
                        FileUpload1.Visible = false;

                    }
                }
                else if (GrdMasterSearch.MasterTableView.GetColumn("FabRemarksD").Display == true)
                {
                    if (CheckLockD.Checked == true)
                    {
                        itemS.ForeColor = System.Drawing.Color.Green;
                        LnkFabricRemarksD.ForeColor = System.Drawing.Color.Green;
                        CheckLockD.ForeColor = System.Drawing.Color.Green;
                        CheckLockD.Enabled = false;
                        TxtFabricremarksD.Enabled = false;
                    }
                    TxtProDremarks.Enabled = false;
                    TxtFabricDremarks.Enabled = false;
                    TxtAccRemarks.Enabled = false;
                    //                    TxtFabric_UserRemarks.Enabled = false;
                    TxtFabric_UserRemarks.ReadOnly = true;
                }

            }
            else
            {
                if (HLoginId.Value == HFabricUserId.Value)
                {
                    GrdMasterSearch.MasterTableView.GetColumn("FabRemarks").Display = true;
                    GrdMasterSearch.MasterTableView.GetColumn("UserFabLock").Display = true;
                    if (CheckUserFabLock.Checked == true)
                    {
                        itemS.ForeColor = System.Drawing.Color.Green;
                        LnkFabricRemarks.ForeColor = System.Drawing.Color.Green;
                        CheckUserFabLock.ForeColor = System.Drawing.Color.Green;
                        CheckUserFabLock.Enabled = false;
                        TxtFabricDremarks.Enabled = false;
                    }

                }
                if (HLoginId.Value == HAccessoryUserId.Value)
                {
                    GrdMasterSearch.MasterTableView.GetColumn("AccRemarks").Display = true;
                    GrdMasterSearch.MasterTableView.GetColumn("UserAccLock").Display = true;
                    if (CheckUserAccLock.Checked == true)
                    {
                        itemS.ForeColor = System.Drawing.Color.Green;
                        LnkAccRemarks.ForeColor = System.Drawing.Color.Green;
                        CheckUserAccLock.ForeColor = System.Drawing.Color.Green;
                        CheckUserAccLock.Enabled = false;
                        TxtAccRemarks.Enabled = false;
                    }

                }
                if (HLoginId.Value == HProdUserId.Value)
                {
                    GrdMasterSearch.MasterTableView.GetColumn("ProdRemarks").Display = true;
                    GrdMasterSearch.MasterTableView.GetColumn("UserProdLock").Display = true;
                    if (CheckUserProdLock.Checked == true)
                    {
                        itemS.ForeColor = System.Drawing.Color.Green;
                        LnkProdRemarks.ForeColor = System.Drawing.Color.Green;
                        CheckUserProdLock.ForeColor = System.Drawing.Color.Green;
                        CheckUserProdLock.Enabled = false;
                        TxtProDremarks.Enabled = false;
                    }
                }


            }
        }
    }
    #region Set Permission
    void SetPermission()
    {

        DataTable dtt = new DataTable();
        dtt = WService.GetPermissions("SHIPPED REMARKS UPDATION", Session["LoginName"].ToString());
        DataView Dv = dtt.DefaultView;

        Dv.RowFilter = "PermissionName = 'PRODUCTION REMARKS' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("PRODREMARKS").Display = false;

        }
        Dv.RowFilter = "PermissionName = 'FABRIC REMARKS' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("FabRemarks").Display = false;
        }

        Dv.RowFilter = "PermissionName = 'ACCESSORY REMARKS' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("AccRemarks").Display = false;
        }


        Dv.RowFilter = "PermissionName = 'LOCK REMARKS' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("LockRemarks").Display = false;

        }

        Dv.RowFilter = "PermissionName = 'UPLOAD' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("Attach").Display = false;

        }

        Dv.RowFilter = "PermissionName = 'SPECIALPERMISSION' ";
        if (Dv.Count > 0)
        {
            LblHeader.Text = "FABRIC REMARKS";
            GrdMasterSearch.MasterTableView.GetColumn("PRODREMARKS").Display = true;
            GrdMasterSearch.MasterTableView.GetColumn("FabRemarks").Display = true;
            GrdMasterSearch.MasterTableView.GetColumn("FabRemarksD").Display = true;
            GrdMasterSearch.MasterTableView.GetColumn("Fabric_UserRemarks").Display = true;

            GrdMasterSearch.MasterTableView.GetColumn("LockRemarksD").Display = true;
            GrdMasterSearch.MasterTableView.GetColumn("AssignTask").Display = true;
        }

        Dv.RowFilter = "PermissionName = 'USERFABLOCK' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("UserFabLock").Display = false;

        }

        Dv.RowFilter = "PermissionName = 'USERACCLOCK' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("UserAccLock").Display = false;

        }

        Dv.RowFilter = "PermissionName = 'USERPRODLOCK' ";
        if (Dv.Count == 0)
        {
            GrdMasterSearch.MasterTableView.GetColumn("UserProdLock").Display = false;

        }


    }
    #endregion
    protected void BtnShow_Click(object sender, EventArgs e)
    {
        Button BtnShow = (Button)sender;

        HiddenField HFilePath = (HiddenField)BtnShow.FindControl("HFilePath");
        //  Response.Redirect(HFilePath.Value);

        Response.Write("<script>");
        Response.Write("window.open('" + HFilePath.Value + "','_blank')");
        Response.Write("</script>");

    }
    protected void BtnComplete_Click(object sender, EventArgs e)
    {
        PendingFlag = 1;

        string KeyNumbers = string.Empty;
        KeyNumbers = GetKeyNumber();
        BindGrid(KeyNumbers);
        BtnComplete.Style.Add("border", "1px solid #800000;");
        BtnPending.Style.Add("border", "0px solid");
        BtnAll.Style.Add("border", "0px solid");
    }
    public void BindUserList()
    {
        DataTable dt = new DataTable();
        string str = "Select * from (  Select 0 id,'-Select-'  Name union Select U.id,U.[USER] Name from USER_RIGHT U  Inner Join TBL_USER_Permissions_New TUP on U.[LOGIN]=TUP.LOGIN_NAME where TUP.MenuID=149 and U.id not in(1019,509)) P";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ViewState["UserList"] = dt;
    }
    public void CheckUser()
    {

        string str = string.Empty;
        str = "select isnull(stuff((Select ',' +  cast(U.id as varchar(10)) from Ol_UserPermissions UP inner join Ol_PagePermissions PP on UP.PermissionID=PP.PermissionID";
        str += " Left join Ol_Page Page on Page.PageID=PP.PageID ";
        str += " Left Join USER_RIGHT U on UP.UserName=U.[User]";
        str += " where  U.id='" + HLoginId.Value + "' and PP.Is_Deleted=0 AND Page.Is_Deleted=0  AND Page.PageID=20";
        str += " Group by  cast(U.id as varchar(10))";
        str += " for xml path ('')),1,1,''),0)";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows[0][0].ToString() != "0")
            Usercheck.Value = "1";
        else
            Usercheck.Value = "0";


    }

    protected void btn_Export_Click(object sender, EventArgs e)
    {
        if (DataGrid2.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "CutToShip.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            DataGrid2.Visible = true;
            DataGrid2.AllowPaging = false;
            DataGrid2.HeaderRow.Style.Add("background-color", "#6B696B");
            DataGrid2.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            DataGrid2.Visible = false;
        }
    }


    #region Rendering Method for Export
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    #endregion
    protected void Linkattached_Click(object sender, EventArgs e)
    {

        //LinkButton Linkattached = (LinkButton)sender;
        //Label LblKey_Number = (Label)Linkattached.FindControl("LblKey_Number");
        //Label LblStyleNo = (Label)Linkattached.FindControl("LblStyleNo");

        //string url = "../../../UploadDocument/UploadDocNew.aspx?KeyNo=" + LblKey_Number.Text.Trim() + "&StyleNo=" + LblStyleNo.Text.Trim() + "";
        //string s = "window.open('" + url + "', 'popup_window', 'width=610,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);

    }
}