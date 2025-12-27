using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Production_New_Entry_Order_Production_Order_Style_Wise_Entry_ShipmentOrder : System.Web.UI.Page
{
    CommanClass commanclass = new CommanClass();
    public static DataTable dtAll = new DataTable();
    public static DataTable dtPremises = new DataTable();
    GGWebService WService = new GGWebService();
    public static DataTable dt = new DataTable();
    public static string CurrRow = "";
    //public static int LOAd = 0;
    public static string Staticcompcode = "";
    public static string StaticProcesscode = "";
    public static string StaticOrderDate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        //int totalCount = gv_ProdSizeEntry.MasterTableView.Items.Count;

        Session["lblchallanno"] = lblchallanno;

        //if (totalCount > 0)
          //  ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "RebindOnLoad();", true);
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Session["CookieConnection"].ToString() + "','" + Request.QueryString["Dept_Id"].ToString() + "','" + lblOrderDt.Text + "');", true);

        
        
        // LOAd = LOAd + 1;

        HCompcode.Value = Session["CookieConnection"].ToString();
        Staticcompcode = HCompcode.Value;
        HLoginName.Value = Session["LoginName"].ToString();
        lblOrderDt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        StaticOrderDate = lblOrderDt.Text;
       

        if (!IsPostBack)
        {

            HDate.Value = lblOrderDt.Text;



            if (Request.QueryString["Dept_Id"] != null)
            {
                HDept.Value = Request.QueryString["Dept_Id"].ToString();
                StaticProcesscode = Request.QueryString["Dept_Id"].ToString();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }
            GetAllData();
            FillJobber();
            BindBuyers();
            BindShipedPremises();
            BindGrid();
            BindBuyerAddress();
            BindCurrency();
            BindCountry();
            BindChallanNo();

            SetPermision();
            BindHeader(int.Parse(HDept.Value));

            if (Request.QueryString["Dept_Id"].ToString() == "490")
            {
                LnkMore.ImageUrl = "~/images/ImportData.jpg";
                LnkMore.Height = 25;
                LnkMore.Width = 40;
                LnkMore.ToolTip = "Import Shipment Data";
                ImgMerchantSearch.Visible = true;
            }
            else
            {
                LnkMore.ImageUrl = "~/images/searchicon.png";
                LnkMore.Height = 25;
                LnkMore.Width = 40;
                LnkMore.ToolTip = "Search Existing Challan";
                ImgMerchantSearch.Visible = false;
            }

        }




    }
    #region Methods
    void FillJobber()
    {
        //SqlParameter[] param = new SqlParameter[1];
        //param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        //param[0].Value = jobType;

        DataTable dt = new DataTable();
        string str = " Select * from (Select 0 Id,'-Select-' Alias Union ";
        str += "SELECT PTY_MT.ID,PTY_MT.Alias FROM PTY_MT INNER JOIN jobberPro ON PTY_MT.Id = jobberPro.ptyName INNER JOIN PTY_MT_Type ";
        str += " ON PTY_MT.Id = PTY_MT_Type.PTY_MTID WHERE jobberPro.jobType = 'Packer' AND (PTY_MT.TYPE = 'Jobber' Or Pty_Mt_Type.Type= 'Jobber') ";
        str += " GROUP BY PTY_MT.ID,PTY_MT.Alias)P  Order by CASE WHEN Id <> 0 then Alias end  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        if (dt.Rows.Count > 0)
        {
            ddlJobber.DataTextField = "Alias";
            ddlJobber.DataValueField = "ID";
            ddlJobber.DataSource = dt;
            ddlJobber.DataBind();
            ddlJobber.SelectedValue = "0";
        }



    }

    #endregion
    protected override void OnPreRender(EventArgs e)
    {


        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;
        int count = 0;

        int ActQty = 0;
        RadComboBoxItem Item = new RadComboBoxItem();
        RCBDescription.Items.Clear();
        RadComboBoxItem Item1 = new RadComboBoxItem();

        RCBInvoiceNo.Items.Clear();
        string AllInvoice = "";
        string AllDesc = "";

        foreach (Telerik.Web.UI.GridDataItem rw in gv_ProdSizeEntry.MasterTableView.Items)
        {
            ++count;

            Label lbl_Bal1 = (Label)rw.FindControl("lbl_Bal1");
            TextBox txt_CurrentQty1 = (TextBox)rw.FindControl("txt_CurrentQty1");
            Label lbl_Bal2 = (Label)rw.FindControl("lbl_Bal2");
            Label lbl_Bal3 = (Label)rw.FindControl("lbl_Bal3");
            Label lbl_Bal4 = (Label)rw.FindControl("lbl_Bal4");
            Label lbl_Bal5 = (Label)rw.FindControl("lbl_Bal5");
            Label lbl_Bal6 = (Label)rw.FindControl("lbl_Bal6");
            Label lbl_Bal7 = (Label)rw.FindControl("lbl_Bal7");
            Label lbl_Bal8 = (Label)rw.FindControl("lbl_Bal8");
            Label lbl_Bal9 = (Label)rw.FindControl("lbl_Bal9");
            Label lbl_Bal10 = (Label)rw.FindControl("lbl_Bal10");
            Label lbl_Bal11 = (Label)rw.FindControl("lbl_Bal11");
            Label lbl_Bal12 = (Label)rw.FindControl("lbl_Bal12");
            Label lbl_Bal13 = (Label)rw.FindControl("lbl_Bal13");
            Label lbl_Bal14 = (Label)rw.FindControl("lbl_Bal14");
            Label lbl_Bal15 = (Label)rw.FindControl("lbl_Bal15");

            Label lblkeyNo = (Label)rw.FindControl("lblkeyNo");
            Label lbl_StyleID = (Label)rw.FindControl("lbl_StyleID");
            Label lbl_ColorID = (Label)rw.FindControl("lbl_ColorID");
            Label lbl_PrintID = (Label)rw.FindControl("lbl_PrintID");
            HiddenField HRow = (HiddenField)rw.FindControl("HRow");
            TextBox txt_CurrentQty2 = (TextBox)rw.FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)rw.FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)rw.FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)rw.FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)rw.FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)rw.FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)rw.FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)rw.FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)rw.FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)rw.FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)rw.FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)rw.FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)rw.FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)rw.FindControl("txt_CurrentQty15");
            RadMaskedTextBox Txtinvoice = (RadMaskedTextBox)rw.FindControl("Txtinvoice");

            Label LblDESCRIPTION = (Label)rw.FindControl("LblDESCRIPTION");

            objScript.RegisterArrayDeclaration("ArrCurrValue1", String.Concat("'", txt_CurrentQty1.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal1", String.Concat("'", lbl_Bal1.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrKeyNo", String.Concat("'", HRow.Value, "'"));


            objScript.RegisterArrayDeclaration("ArrCurrValue2", String.Concat("'", txt_CurrentQty2.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal2", String.Concat("'", lbl_Bal2.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue3", String.Concat("'", txt_CurrentQty3.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal3", String.Concat("'", lbl_Bal3.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue4", String.Concat("'", txt_CurrentQty4.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal4", String.Concat("'", lbl_Bal4.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue5", String.Concat("'", txt_CurrentQty5.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal5", String.Concat("'", lbl_Bal5.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue6", String.Concat("'", txt_CurrentQty6.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal6", String.Concat("'", lbl_Bal6.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue7", String.Concat("'", txt_CurrentQty7.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal7", String.Concat("'", lbl_Bal7.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue8", String.Concat("'", txt_CurrentQty8.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal8", String.Concat("'", lbl_Bal8.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue9", String.Concat("'", txt_CurrentQty9.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal9", String.Concat("'", lbl_Bal9.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue10", String.Concat("'", txt_CurrentQty10.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal10", String.Concat("'", lbl_Bal10.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue11", String.Concat("'", txt_CurrentQty11.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal11", String.Concat("'", lbl_Bal11.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue12", String.Concat("'", txt_CurrentQty12.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal12", String.Concat("'", lbl_Bal12.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue13", String.Concat("'", txt_CurrentQty13.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal13", String.Concat("'", lbl_Bal13.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue14", String.Concat("'", txt_CurrentQty14.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal14", String.Concat("'", lbl_Bal14.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrCurrValue15", String.Concat("'", txt_CurrentQty15.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrBal15", String.Concat("'", lbl_Bal15.Text, "'"));

            objScript.RegisterArrayDeclaration("ArrAllinvoiceNo", String.Concat("'", Txtinvoice.Text, "'"));
            objScript.RegisterArrayDeclaration("ArrDesc", String.Concat("'", LblDESCRIPTION.Text, "'"));

            CheckBox chkselect = (CheckBox)rw.FindControl("chkselect");

            if (chkselect.Checked)
            {
                HServerClient.Value = "1";
                HInvoiceCount.Value = "1";
                Item = new RadComboBoxItem();
                Item.Text = LblDESCRIPTION.Text;
                Item.Value = LblDESCRIPTION.Text;

                //if (!RCBDescription.Items.Contains(Item))
                if (!AllDesc.Contains(LblDESCRIPTION.Text.Trim()))
                {
                    AllDesc += LblDESCRIPTION.Text.Trim() + ",";
                    RCBDescription.Items.Add(Item);
                }

                Item1 = new RadComboBoxItem();
                Item1.Text = Txtinvoice.TextWithLiterals;
                Item1.Value = Txtinvoice.TextWithLiterals;

                //if (!RCBInvoiceNo.Items.Contains(Item1))
                if (!AllInvoice.Contains(Txtinvoice.TextWithLiterals))
                {
                    AllInvoice += Txtinvoice.TextWithLiterals + ",";
                    RCBInvoiceNo.Items.Add(Item1);
                }

            }

        }

        HCountGrdProd.Value = count.ToString();

    }
    public void BindStyle()
    {
        try
        {
            RCB_Styles.Text = "";
            RCB_Styles.Items.Clear();

            string query = "BuyerID ='" + RCBBuyer.SelectedValue + "'";
            DataView view = new DataView(dtAll);
            view.RowFilter = query;
            view.Sort = "STYLENO";
            DataTable distinctValues = view.ToTable(true, "STYLENO", "StyleID");

            RCB_Styles.DataTextField = "STYLENO";
            RCB_Styles.DataValueField = "StyleID";
            RCB_Styles.DataSource = distinctValues;
            RCB_Styles.DataBind();
        }
        catch { }
    }
    public void BindKeyNumbers()
    {
        try
        {
            RCB_KeyNumber.Text = "";
            RCB_KeyNumber.Items.Clear();

            string Styles = string.Empty;
            Styles = GetStyles();

            string query = "StyleID in (" + Styles + ")";

            DataView view = new DataView(dtAll);
            view.RowFilter = query;
            view.Sort = "KeyNo";
            DataTable distinctValues = view.ToTable(true, "KeyNo");

            RCB_KeyNumber.DataTextField = "KeyNo";
            RCB_KeyNumber.DataValueField = "KeyNo";
            RCB_KeyNumber.DataSource = distinctValues;
            RCB_KeyNumber.DataBind();
        }
        catch { }


    }
    public void BindBuyers()
    {
        try
        {
            DataView view = new DataView(dtAll);
            view.Sort = "Buyer";
            DataTable distinctValues = view.ToTable(true, "Buyer", "BuyerId");



            RCBBuyer.DataTextField = "Buyer";
            RCBBuyer.DataValueField = "BuyerId";
            RCBBuyer.DataSource = distinctValues;
            RCBBuyer.DataBind();
        }
        catch { }

        //RadComboBoxItem Item1 = new RadComboBoxItem();
        //Item1.Text = "-Select-";
        //Item1.Value = "0";
        //RCBBuyer.Items.Add(Item1);


    }
    public void BindPOno()
    {
        try
        {
         

              string AllSelKeyNo=GetKeys();

              string query = "KeyNo in (" + AllSelKeyNo + ")";
              DataView view = new DataView(dtAll);
              view.RowFilter = query;
              view.Sort = "PONUMBER";
              DataTable distinctValues = view.ToTable(true, "PONUMBER");          



            RCB_PONO.DataTextField = "PONUMBER";
            RCB_PONO.DataValueField = "PONUMBER";
            RCB_PONO.DataSource = distinctValues;
            RCB_PONO.DataBind();
        }
        catch { }

        //RadComboBoxItem Item1 = new RadComboBoxItem();
        //Item1.Text = "-Select-";
        //Item1.Value = "0";
        //RCBBuyer.Items.Add(Item1);


    }
    protected void RCBBuyer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        try
        {

            ((CheckBox)RCB_Styles.Header.FindControl("Header_cbxItem")).Checked = false;
            BindStyle();
            GenerateChallanNo(HCompcode.Value, HDate.Value, RCBBuyer.SelectedItem.Text, "");
        }
        catch { }



    }
    protected void RCB_Styles_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        ((CheckBox)RCB_KeyNumber.Header.FindControl("Header_cbxItem")).Checked = false;
        BindKeyNumbers();
    }
    public string GetStyles()
    {
        string s = "";
        try
        {
            for (int i = 0; i < RCB_Styles.Items.Count; i++)
            {
                if (((CheckBox)RCB_Styles.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Styles.Items[i].Value + ",";
                }
            }

        }
        catch
        {
        }
        return s.TrimEnd(',').TrimStart(',');
    }
    public string GetStylesText()
    {
        string s = "";
        try
        {
            for (int i = 0; i < RCB_Styles.Items.Count; i++)
            {
                if (((CheckBox)RCB_Styles.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Styles.Items[i].Text + ",";
                }
            }

        }
        catch
        {
        }
        return s.TrimEnd(',');
    }
    public string GetKeys()
    {
        string sKeys = "";
        try
        {
            for (int i = 0; i < RCB_KeyNumber.Items.Count; i++)
            {
                if (((CheckBox)RCB_KeyNumber.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    sKeys = sKeys + "'" + RCB_KeyNumber.Items[i].Value + "',";
                }
            }

        }
        catch
        {
        }
        return sKeys.TrimEnd(',').TrimStart(',');
    }
    public string GetPONOs()
    {
        string sPONo = "";
        try
        {
            for (int i = 0; i < RCB_PONO.Items.Count; i++)
            {
                if (((CheckBox)RCB_PONO.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    sPONo = sPONo + "'" + RCB_PONO.Items[i].Value + "',";
                }
            }

        }
        catch
        {
        }
        return sPONo.TrimEnd(',').TrimStart(',');
    }
    public void BindGrid()
    {

        try
        {
            DataTable dtt = new DataTable();
            string Keys = string.Empty;
            Keys = GetKeys();
            string query = "";
            if (Keys != "")
            {
                query = "KeyNo in (" + Keys + ")";
            }
            else
            {
                query = "KeyNo ='ABC'";
            }

            DataView view = new DataView(dtAll);
            view.RowFilter = query;

            gv_ProdSizeEntry.DataSource = view;
            gv_ProdSizeEntry.DataBind();
            int MaxLavel = 12;
            dtt = view.ToTable();

            if (dtt.Rows.Count > 0)
            {

                MaxLavel = Convert.ToInt32(dtt.Compute("Max(NoOfSize)", string.Empty));
            }
            for (int i = 1; i <= MaxLavel; i++)
            {
                gv_ProdSizeEntry.MasterTableView.GetColumn("h_S" + i).Display = true;

            }
            // TextBox txt_CurrentQty1 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty1");
            //  Label lblkeynumber = (Label)gv_ProdSizeEntr
            //for (int i = 0; i < RCB_KeyNumber.Items.Count; i++)
            //{
            //    if (Keys.Contains(RCB_KeyNumber.Items[i].Value))
            //        ((CheckBox)RCB_KeyNumber.Items[i].FindControl("cbxItem")).Checked = true;
            //}
        }
        catch { }

    }

    public void BindGridByPONo()
    {

        try
        {
            DataTable dtt = new DataTable();
            string PONos = string.Empty;
            PONos = GetPONOs();
            string query = "";
            if (PONos != "")
            {
                query = "PONUMBER in (" + PONos + ")";
            }
            else
            {
                BindGrid();
                return;
                
            }

            DataView view = new DataView(dtAll);
            view.RowFilter = query;

            gv_ProdSizeEntry.DataSource = view;
            gv_ProdSizeEntry.DataBind();
            int MaxLavel = 12;
            dtt = view.ToTable();

            if (dtt.Rows.Count > 0)
            {

                MaxLavel = Convert.ToInt32(dtt.Compute("Max(NoOfSize)", string.Empty));
            }
            for (int i = 1; i <= MaxLavel; i++)
            {
                gv_ProdSizeEntry.MasterTableView.GetColumn("h_S" + i).Display = true;

            }
        
        }
        catch { }

    }
    void GenerateChallanNo(string compcode, string date, string Buyer, string processType)
    {
        string str = string.Empty;
        str = "Select dbo.[OL_Fun_Generate_Chalan_ShippedOrder] ('" + compcode + "','" + date + "','" + Buyer + "'," + int.Parse(HDept.Value) + ") ChalanNo";

        //  str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            lblchallanno.Text = dt.Rows[0]["ChalanNo"].ToString();

        LblCartonChallanNo.Text = lblchallanno.Text;
    }
    protected void RCB_KeyNumber_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindPOno();
        RdGridCartornDet.DataSource = null;
        RdGridCartornDet.DataBind();


        BindGrid();
    }
    protected void gv_ProdSizeEntry_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            CheckBox chkselect = (CheckBox)itemS.FindControl("chkselect");
            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            DropDownList DDLShpCompCode = (DropDownList)itemS.FindControl("DDLShpCompCode");

            chkselect.Attributes.Add("onchange", "check('" + itemS.ItemIndex + "')");
            txt_CurrentQty1.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',1)");
            txt_CurrentQty2.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',2)");
            txt_CurrentQty3.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',3)");
            txt_CurrentQty4.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',4)");
            txt_CurrentQty5.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',5)");
            txt_CurrentQty6.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',6)");
            txt_CurrentQty7.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',7)");
            txt_CurrentQty8.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',8)");
            txt_CurrentQty9.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',9)");
            txt_CurrentQty10.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',10)");
            txt_CurrentQty11.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',11)");
            txt_CurrentQty12.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',12)");
            txt_CurrentQty13.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',13)");
            txt_CurrentQty14.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',14)");
            txt_CurrentQty15.Attributes.Add("onchange", "ChangeQtyCheckBoxCheck('" + itemS.ItemIndex + "',15)");

        }
    }
    public void BindBuyerAddress()
    {
        string str = "SELECT Distinct M.ID, M.NAME FROM PTY_MT m Left JOIN PTY_MT_Type  d ON m.Id = D.PTY_MTID    Where D.type = 'Store' Order by 2";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        RCBBuyerAddress.DataTextField = "NAME";
        RCBBuyerAddress.DataValueField = "ID";

        RCBBuyerAddress.DataSource = dt;
        RCBBuyerAddress.DataBind();

    }
    public void BindCurrency()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select  '- Select -' as 'Currency' Union  select distinct Currency from COUNTRY where Currency <>'' ) p Order by Currency asc").Tables[0];
            RCBCurrency.DataTextField = "Currency";
            RCBCurrency.DataValueField = "Currency";
            RCBCurrency.DataSource = dt;
            RCBCurrency.DataBind();
        }
        catch
        {
        }

    }
    public void BindCountry()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select Id,Country from Country order by COUNTRY").Tables[0];
            RCBFinalDestination.DataTextField = "Country";
            RCBFinalDestination.DataValueField = "ID";
            RCBFinalDestination.DataSource = dt;
            RCBFinalDestination.DataBind();
        }
        catch
        {
        }

    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int ProdId = 0;

        if (Validate() == false) return;
        if (CheckGridIfBlank(gv_ProdSizeEntry) == false)
            return;
        //    string StrDel = "SP_OLDeleteShipmentChallan '" + lblchallanno.Text + "' ";
        //  SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel);

        DeleteChallan(lblchallanno.Text);


        string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
        if (dt.Rows.Count > 0)
        {
            GenerateChallanNo(HCompcode.Value, HDate.Value, RCBBuyer.SelectedItem.Text, "");

        }


        for (int i = 0; i < gv_ProdSizeEntry.Items.Count; i++)
        {
            CheckBox chkselect = (CheckBox)gv_ProdSizeEntry.Items[i].FindControl("chkselect");
            TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty15");
            DropDownList DDLStatus = (DropDownList)gv_ProdSizeEntry.Items[i].FindControl("DDLStatus");
            RadMaskedTextBox Txtinvoice = (RadMaskedTextBox)gv_ProdSizeEntry.Items[i].FindControl("Txtinvoice");
            //TextBox Txtinvoice = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("Txtinvoice");
            TextBox TxtCArtnTo = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("TxtCArtnTo");
            TextBox TxtCartnFrom = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("TxtCartnFrom");
            TextBox TxtRate = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("TxtRate");

            Label lblkeyNo = (Label)gv_ProdSizeEntry.Items[i].FindControl("lblkeyNo");
            Label lbl_PrintID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_PrintID");
            Label lbl_ColorID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_ColorID");
            DropDownList DDLShpCompCode = (DropDownList)gv_ProdSizeEntry.Items[i].FindControl("DDLShpCompCode");
            Label lbl_BalCurrent = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_BalCurrent");
            Label lblpoNumber = (Label)gv_ProdSizeEntry.Items[i].FindControl("lblpoNumber");
            Label LblDESCRIPTION = (Label)gv_ProdSizeEntry.Items[i].FindControl("LblDESCRIPTION");



            int TotalQty = (Convert.ToInt32(txt_CurrentQty1.Text == "" ? "0" : txt_CurrentQty1.Text)
                                 + Convert.ToInt32(txt_CurrentQty2.Text == "" ? "0" : txt_CurrentQty2.Text)
                                 + Convert.ToInt32(txt_CurrentQty3.Text == "" ? "0" : txt_CurrentQty3.Text)
                                 + Convert.ToInt32(txt_CurrentQty4.Text == "" ? "0" : txt_CurrentQty4.Text)
                                 + Convert.ToInt32(txt_CurrentQty5.Text == "" ? "0" : txt_CurrentQty5.Text)
                                 + Convert.ToInt32(txt_CurrentQty6.Text == "" ? "0" : txt_CurrentQty6.Text)
                                 + Convert.ToInt32(txt_CurrentQty7.Text == "" ? "0" : txt_CurrentQty7.Text)
                                 + Convert.ToInt32(txt_CurrentQty8.Text == "" ? "0" : txt_CurrentQty8.Text)
                                 + Convert.ToInt32(txt_CurrentQty9.Text == "" ? "0" : txt_CurrentQty9.Text)
                                 + Convert.ToInt32(txt_CurrentQty10.Text == "" ? "0" : txt_CurrentQty10.Text)
                                 + Convert.ToInt32(txt_CurrentQty11.Text == "" ? "0" : txt_CurrentQty11.Text)
                                 + Convert.ToInt32(txt_CurrentQty12.Text == "" ? "0" : txt_CurrentQty12.Text)
                                 + Convert.ToInt32(txt_CurrentQty13.Text == "" ? "0" : txt_CurrentQty13.Text)
                                 + Convert.ToInt32(txt_CurrentQty14.Text == "" ? "0" : txt_CurrentQty14.Text)
                                 + Convert.ToInt32(txt_CurrentQty15.Text == "" ? "0" : txt_CurrentQty15.Text)
                                 );
            lbl_BalCurrent.Text = TotalQty.ToString();
            if (CheckGridRowWisevalidate(gv_ProdSizeEntry, i) == true && chkselect.Checked)
            {

                SqlParameter[] paramsToStore = new SqlParameter[53];

                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = lblkeyNo.Text;

                paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
                paramsToStore[1].Value = int.Parse(lbl_PrintID.Text);

                paramsToStore[2] = new SqlParameter("@Color", SqlDbType.Int);
                paramsToStore[2].Value = int.Parse(lbl_ColorID.Text);

                paramsToStore[3] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                paramsToStore[3].Value = lblchallanno.Text;

                paramsToStore[4] = new SqlParameter("@S1", SqlDbType.Int);
                paramsToStore[4].Value = int.Parse(txt_CurrentQty1.Text);

                paramsToStore[5] = new SqlParameter("@S2", SqlDbType.Int);
                paramsToStore[5].Value = int.Parse(txt_CurrentQty2.Text);

                paramsToStore[6] = new SqlParameter("@S3", SqlDbType.Int);
                paramsToStore[6].Value = int.Parse(txt_CurrentQty3.Text);

                paramsToStore[7] = new SqlParameter("@S4", SqlDbType.Int);
                paramsToStore[7].Value = int.Parse(txt_CurrentQty4.Text);

                paramsToStore[8] = new SqlParameter("@S5", SqlDbType.Int);
                paramsToStore[8].Value = int.Parse(txt_CurrentQty5.Text);


                paramsToStore[9] = new SqlParameter("@S6", SqlDbType.Int);
                paramsToStore[9].Value = int.Parse(txt_CurrentQty6.Text);

                paramsToStore[10] = new SqlParameter("@S7", SqlDbType.Int);
                paramsToStore[10].Value = int.Parse(txt_CurrentQty7.Text);


                paramsToStore[11] = new SqlParameter("@S8", SqlDbType.Int);
                paramsToStore[11].Value = int.Parse(txt_CurrentQty8.Text);


                paramsToStore[12] = new SqlParameter("@S9", SqlDbType.Int);
                paramsToStore[12].Value = int.Parse(txt_CurrentQty9.Text);

                paramsToStore[13] = new SqlParameter("@S10", SqlDbType.Int);
                paramsToStore[13].Value = int.Parse(txt_CurrentQty10.Text);

                paramsToStore[14] = new SqlParameter("@S11", SqlDbType.Int);
                paramsToStore[14].Value = int.Parse(txt_CurrentQty11.Text);

                paramsToStore[15] = new SqlParameter("@S12", SqlDbType.Int);
                paramsToStore[15].Value = int.Parse(txt_CurrentQty12.Text);

                paramsToStore[16] = new SqlParameter("@S13", SqlDbType.Int);
                paramsToStore[16].Value = int.Parse(txt_CurrentQty13.Text);

                paramsToStore[17] = new SqlParameter("@S14", SqlDbType.Int);
                paramsToStore[17].Value = int.Parse(txt_CurrentQty14.Text);

                paramsToStore[18] = new SqlParameter("@S15", SqlDbType.Int);
                paramsToStore[18].Value = int.Parse(txt_CurrentQty15.Text);


                paramsToStore[19] = new SqlParameter("@Rate", SqlDbType.Float);
                paramsToStore[19].Value = (TxtRate.Text == "" ? "0" : TxtRate.Text);

                paramsToStore[20] = new SqlParameter("@CartonFrom", SqlDbType.Int);
                paramsToStore[20].Value = (TxtCartnFrom.Text == "" ? "0" : TxtCartnFrom.Text);


                paramsToStore[21] = new SqlParameter("@CartonTo", SqlDbType.Int);
                paramsToStore[21].Value = (TxtCArtnTo.Text == "" ? "0" : TxtCArtnTo.Text);


                paramsToStore[22] = new SqlParameter("@InvoiceNo", SqlDbType.VarChar);
                paramsToStore[22].Value = Txtinvoice.TextWithLiterals;

                paramsToStore[23] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[23].Value = DDLStatus.SelectedItem.Text;

                paramsToStore[24] = new SqlParameter("@PoProcessType", SqlDbType.Int);
                paramsToStore[24].Value = HDept.Value;

                paramsToStore[25] = new SqlParameter("@remark", SqlDbType.VarChar);
                paramsToStore[25].Value = TxtRemark.Text;

                paramsToStore[26] = new SqlParameter("@Date", SqlDbType.VarChar);
                paramsToStore[26].Value = lblOrderDt.Text;

                paramsToStore[27] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[27].Value = HCompcode.Value;

                paramsToStore[28] = new SqlParameter("@party", SqlDbType.VarChar);
                paramsToStore[28].Value = ddlJobber.SelectedValue;

                paramsToStore[29] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                paramsToStore[29].Value = Request.UserHostAddress;

                paramsToStore[30] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                paramsToStore[30].Value = Session["LoginName"].ToString();


                paramsToStore[31] = new SqlParameter("@VehicleNo", SqlDbType.VarChar);
                paramsToStore[31].Value = TxtVehicleNo.Text;

                paramsToStore[32] = new SqlParameter("@Curr", SqlDbType.VarChar);
                paramsToStore[32].Value = RCBCurrency.Text;

                paramsToStore[33] = new SqlParameter("@Curr_rate", SqlDbType.Float);
                paramsToStore[33].Value = (TxtCurrencyRate.Text == "" ? "0" : TxtCurrencyRate.Text);

                paramsToStore[34] = new SqlParameter("@Amount", SqlDbType.Float);
                paramsToStore[34].Value = 0;

                paramsToStore[35] = new SqlParameter("@Amount_inr", SqlDbType.Float);
                paramsToStore[35].Value = 0;

                paramsToStore[36] = new SqlParameter("@BuyerAdd", SqlDbType.Int);
                paramsToStore[36].Value = (RCBBuyerAddress.SelectedValue == "" ? "0" : RCBBuyerAddress.SelectedValue);


                paramsToStore[37] = new SqlParameter("@Duty", SqlDbType.Float);
                paramsToStore[37].Value = (TxtDuty.Text == "" ? "0" : TxtDuty.Text);

                paramsToStore[38] = new SqlParameter("@Stax", SqlDbType.Float);
                paramsToStore[38].Value = (TxtStax.Text == "" ? "0" : TxtStax.Text);


                paramsToStore[39] = new SqlParameter("@Disc_Per", SqlDbType.Float);
                paramsToStore[39].Value = (TxtDiscount.Text == "" ? "0" : TxtDiscount.Text);


                paramsToStore[40] = new SqlParameter("@Freight", SqlDbType.Float);
                paramsToStore[40].Value = (TxtFreight.Text == "" ? "0" : TxtFreight.Text);

                paramsToStore[41] = new SqlParameter("@Penalty_Per", SqlDbType.Float);
                paramsToStore[41].Value = (TxtPenalty.Text == "" ? "0" : TxtPenalty.Text);

                paramsToStore[42] = new SqlParameter("@ShippedMode", SqlDbType.VarChar);
                paramsToStore[42].Value = RCBShippedMode.Text;

                paramsToStore[43] = new SqlParameter("@ContainerNo", SqlDbType.VarChar);
                paramsToStore[43].Value = TxtContainerNo.Text;

                paramsToStore[44] = new SqlParameter("@DriverName", SqlDbType.VarChar);
                paramsToStore[44].Value = TxtDriverName.Text;


                paramsToStore[45] = new SqlParameter("@DriverID", SqlDbType.VarChar);
                paramsToStore[45].Value = TxtDriverID.Text;

                paramsToStore[46] = new SqlParameter("@FinalDest", SqlDbType.VarChar);
                paramsToStore[46].Value = RCBFinalDestination.SelectedValue;

                paramsToStore[47] = new SqlParameter("@Ownvehicle", SqlDbType.VarChar);
                paramsToStore[47].Value = (ChkOwnVehicle.Checked == true ? 1 : 0);

                paramsToStore[48] = new SqlParameter("@FreightType", SqlDbType.VarChar);
                paramsToStore[48].Value = RCBFreight.Text;

                paramsToStore[49] = new SqlParameter("@ActCompcode", SqlDbType.VarChar);
                paramsToStore[49].Value = DDLShpCompCode.SelectedValue;


                paramsToStore[50] = new SqlParameter("@CalQty", SqlDbType.Float);
                paramsToStore[50].Value = (lbl_BalCurrent.Text == "" ? "0" : lbl_BalCurrent.Text);

                paramsToStore[51] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                paramsToStore[51].Value = lblpoNumber.Text;

                paramsToStore[52] = new SqlParameter("@Desc", SqlDbType.VarChar);
                paramsToStore[52].Value = LblDESCRIPTION.Text;

                ProdId += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_Insert_ShipmentOrder", paramsToStore).ToString());

            }

        }

        if (ProdId != 0)
        {
            SaveCartonWeightDetails();

            PrintChallan(lblchallanno.Text);
            //  ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved Successfully !');", true);
            return;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error occur Please try later !');", true);
            return;
        }

    }
    public Boolean Validate()
    {
        if (ddlJobber.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please select Jobber .');", true);
            return false;
        }

        if (lblchallanno.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('ChallanNo not found please check record .');", true);
            return false;
        }

        if (RCBBuyer.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please select Buyer .');", true);
            return false;
        }
        if (RCB_Styles.Text == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please select Style .');", true);
            return false;
        }

        if (RCB_KeyNumber.Text == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please select Key Number .');", true);
            return false;
        }

        return true;
    }
    public Boolean CheckGridIfBlank(RadGrid grdGrid)
    {
        bool flag = false;
        for (int i = 0; i < grdGrid.Items.Count; i++)
        {
            TextBox txt_CurrentQty1 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty15");
            Label lbl_S1 = (Label)grdGrid.Items[i].FindControl("lbl_S1");
            Label lbl_S2 = (Label)grdGrid.Items[i].FindControl("lbl_S2");
            Label lbl_S3 = (Label)grdGrid.Items[i].FindControl("lbl_S3");
            Label lbl_S4 = (Label)grdGrid.Items[i].FindControl("lbl_S4");
            Label lbl_S5 = (Label)grdGrid.Items[i].FindControl("lbl_S5");
            Label lbl_S6 = (Label)grdGrid.Items[i].FindControl("lbl_S6");
            Label lbl_S7 = (Label)grdGrid.Items[i].FindControl("lbl_S7");
            Label lbl_S8 = (Label)grdGrid.Items[i].FindControl("lbl_S8");
            Label lbl_S9 = (Label)grdGrid.Items[i].FindControl("lbl_S9");
            Label lbl_S10 = (Label)grdGrid.Items[i].FindControl("lbl_S10");
            Label lbl_S11 = (Label)grdGrid.Items[i].FindControl("lbl_S11");
            Label lbl_S12 = (Label)grdGrid.Items[i].FindControl("lbl_S12");
            Label lbl_S13 = (Label)grdGrid.Items[i].FindControl("lbl_S13");
            Label lbl_S14 = (Label)grdGrid.Items[i].FindControl("lbl_S14");
            Label lbl_S15 = (Label)grdGrid.Items[i].FindControl("lbl_S15");

            if ((txt_CurrentQty1.Text != "0" && txt_CurrentQty1.Text.Trim() != "") || (txt_CurrentQty2.Text != "0" && txt_CurrentQty2.Text.Trim() != "") || (txt_CurrentQty3.Text != "0" && txt_CurrentQty3.Text.Trim() != "") || (txt_CurrentQty4.Text != "0" && txt_CurrentQty4.Text.Trim() != "") || (txt_CurrentQty5.Text != "0" && txt_CurrentQty5.Text.Trim() != "") || (txt_CurrentQty6.Text != "0" && txt_CurrentQty6.Text.Trim() != "") || (txt_CurrentQty7.Text != "0" && txt_CurrentQty7.Text.Trim() != "") || (txt_CurrentQty8.Text != "0" && txt_CurrentQty8.Text.Trim() != "") || (txt_CurrentQty9.Text != "0" && txt_CurrentQty9.Text.Trim() != "") || (txt_CurrentQty10.Text != "0" && txt_CurrentQty10.Text.Trim() != "") || (txt_CurrentQty11.Text != "0" && txt_CurrentQty11.Text.Trim() != "") || (txt_CurrentQty12.Text != "0" && txt_CurrentQty12.Text.Trim() != "") || (txt_CurrentQty13.Text != "0" && txt_CurrentQty13.Text.Trim() != "") || (txt_CurrentQty14.Text != "0" && txt_CurrentQty14.Text.Trim() != "") || (txt_CurrentQty15.Text != "0" && txt_CurrentQty15.Text.Trim() != ""))
            {
                if ((Regex.IsMatch(txt_CurrentQty1.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty1.Text) > 0) || (Regex.IsMatch(txt_CurrentQty2.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty2.Text) > 0) || (Regex.IsMatch(txt_CurrentQty3.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty3.Text) > 0) || (Regex.IsMatch(txt_CurrentQty4.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty4.Text) > 0) || (Regex.IsMatch(txt_CurrentQty5.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty5.Text) > 0) || (Regex.IsMatch(txt_CurrentQty6.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty6.Text) > 0) || (Regex.IsMatch(txt_CurrentQty7.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty7.Text) > 0) || (Regex.IsMatch(txt_CurrentQty8.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty8.Text) > 0) || (Regex.IsMatch(txt_CurrentQty9.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty9.Text) > 0) || (Regex.IsMatch(txt_CurrentQty10.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty10.Text) > 0) || (Regex.IsMatch(txt_CurrentQty11.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty11.Text) > 0) || (Regex.IsMatch(txt_CurrentQty12.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty12.Text) > 0) || (Regex.IsMatch(txt_CurrentQty13.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty13.Text) > 0) || (Regex.IsMatch(txt_CurrentQty14.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty14.Text) > 0) || (Regex.IsMatch(txt_CurrentQty15.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty15.Text) > 0))
                {
                    flag = true;
                }
                else
                {
                    return false;
                }
                if ((Convert.ToInt32(lbl_S1.Text) >= Convert.ToInt32((txt_CurrentQty1.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty1.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty2.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty2.Text))) || (Convert.ToInt32(lbl_S3.Text) >= Convert.ToInt32((txt_CurrentQty3.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty3.Text))) || (Convert.ToInt32(lbl_S4.Text) >= Convert.ToInt32((txt_CurrentQty4.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty4.Text))) || (Convert.ToInt32(lbl_S5.Text) >= Convert.ToInt32((txt_CurrentQty5.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty5.Text))) || (Convert.ToInt32(lbl_S6.Text) >= Convert.ToInt32((txt_CurrentQty6.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty6.Text))) || (Convert.ToInt32(lbl_S7.Text) >= Convert.ToInt32((txt_CurrentQty7.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty7.Text))) || (Convert.ToInt32(lbl_S8.Text) >= Convert.ToInt32((txt_CurrentQty8.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty8.Text))) || (Convert.ToInt32(lbl_S9.Text) >= Convert.ToInt32((txt_CurrentQty9.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty9.Text))) || (Convert.ToInt32(lbl_S10.Text) >= Convert.ToInt32((txt_CurrentQty10.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty10.Text))) || (Convert.ToInt32(lbl_S11.Text) >= Convert.ToInt32((txt_CurrentQty11.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty11.Text))) || (Convert.ToInt32(lbl_S12.Text) >= Convert.ToInt32((txt_CurrentQty12.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty12.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty13.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty13.Text))) || (Convert.ToInt32(lbl_S14.Text) >= Convert.ToInt32((txt_CurrentQty14.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty14.Text))) || (Convert.ToInt32(lbl_S15.Text) >= Convert.ToInt32((txt_CurrentQty15.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty15.Text))))
                    flag = true;
                else
                {
                    flag = false;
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
    public Boolean CheckGridRowWisevalidate(RadGrid grdGrid, int Index)
    {
        bool flag = false;

        TextBox txt_CurrentQty1 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty1");
        TextBox txt_CurrentQty2 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty2");
        TextBox txt_CurrentQty3 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty3");
        TextBox txt_CurrentQty4 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty4");
        TextBox txt_CurrentQty5 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty5");
        TextBox txt_CurrentQty6 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty6");
        TextBox txt_CurrentQty7 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty7");
        TextBox txt_CurrentQty8 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty8");
        TextBox txt_CurrentQty9 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty9");
        TextBox txt_CurrentQty10 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty10");
        TextBox txt_CurrentQty11 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty11");
        TextBox txt_CurrentQty12 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty12");
        TextBox txt_CurrentQty13 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty13");
        TextBox txt_CurrentQty14 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty14");
        TextBox txt_CurrentQty15 = (TextBox)grdGrid.Items[Index].FindControl("txt_CurrentQty15");
        Label lbl_S1 = (Label)grdGrid.Items[Index].FindControl("lbl_S1");
        Label lbl_S2 = (Label)grdGrid.Items[Index].FindControl("lbl_S2");
        Label lbl_S3 = (Label)grdGrid.Items[Index].FindControl("lbl_S3");
        Label lbl_S4 = (Label)grdGrid.Items[Index].FindControl("lbl_S4");
        Label lbl_S5 = (Label)grdGrid.Items[Index].FindControl("lbl_S5");
        Label lbl_S6 = (Label)grdGrid.Items[Index].FindControl("lbl_S6");
        Label lbl_S7 = (Label)grdGrid.Items[Index].FindControl("lbl_S7");
        Label lbl_S8 = (Label)grdGrid.Items[Index].FindControl("lbl_S8");
        Label lbl_S9 = (Label)grdGrid.Items[Index].FindControl("lbl_S9");
        Label lbl_S10 = (Label)grdGrid.Items[Index].FindControl("lbl_S10");
        Label lbl_S11 = (Label)grdGrid.Items[Index].FindControl("lbl_S11");
        Label lbl_S12 = (Label)grdGrid.Items[Index].FindControl("lbl_S12");
        Label lbl_S13 = (Label)grdGrid.Items[Index].FindControl("lbl_S13");
        Label lbl_S14 = (Label)grdGrid.Items[Index].FindControl("lbl_S14");
        Label lbl_S15 = (Label)grdGrid.Items[Index].FindControl("lbl_S15");
        if ((txt_CurrentQty1.Text != "0" && txt_CurrentQty1.Text.Trim() != "") || (txt_CurrentQty2.Text != "0" && txt_CurrentQty2.Text.Trim() != "") || (txt_CurrentQty3.Text != "0" && txt_CurrentQty3.Text.Trim() != "") || (txt_CurrentQty4.Text != "0" && txt_CurrentQty4.Text.Trim() != "") || (txt_CurrentQty5.Text != "0" && txt_CurrentQty5.Text.Trim() != "") || (txt_CurrentQty6.Text != "0" && txt_CurrentQty6.Text.Trim() != "") || (txt_CurrentQty7.Text != "0" && txt_CurrentQty7.Text.Trim() != "") || (txt_CurrentQty8.Text != "0" && txt_CurrentQty8.Text.Trim() != "") || (txt_CurrentQty9.Text != "0" && txt_CurrentQty9.Text.Trim() != "") || (txt_CurrentQty10.Text != "0" && txt_CurrentQty10.Text.Trim() != "") || (txt_CurrentQty11.Text != "0" && txt_CurrentQty11.Text.Trim() != "") || (txt_CurrentQty12.Text != "0" && txt_CurrentQty12.Text.Trim() != "") || (txt_CurrentQty13.Text != "0" && txt_CurrentQty13.Text.Trim() != "") || (txt_CurrentQty14.Text != "0" && txt_CurrentQty14.Text.Trim() != "") || (txt_CurrentQty15.Text != "0" && txt_CurrentQty15.Text.Trim() != ""))
        {
            if ((Regex.IsMatch(txt_CurrentQty1.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty1.Text) > 0) || (Regex.IsMatch(txt_CurrentQty2.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty2.Text) > 0) || (Regex.IsMatch(txt_CurrentQty3.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty3.Text) > 0) || (Regex.IsMatch(txt_CurrentQty4.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty4.Text) > 0) || (Regex.IsMatch(txt_CurrentQty5.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty5.Text) > 0) || (Regex.IsMatch(txt_CurrentQty6.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty6.Text) > 0) || (Regex.IsMatch(txt_CurrentQty7.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty7.Text) > 0) || (Regex.IsMatch(txt_CurrentQty8.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty8.Text) > 0) || (Regex.IsMatch(txt_CurrentQty9.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty9.Text) > 0) || (Regex.IsMatch(txt_CurrentQty10.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty10.Text) > 0) || (Regex.IsMatch(txt_CurrentQty11.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty11.Text) > 0) || (Regex.IsMatch(txt_CurrentQty12.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty12.Text) > 0) || (Regex.IsMatch(txt_CurrentQty13.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty13.Text) > 0) || (Regex.IsMatch(txt_CurrentQty14.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty14.Text) > 0) || (Regex.IsMatch(txt_CurrentQty15.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty15.Text) > 0))
            {
                flag = true;
            }
            else
            {
                return false;
            }
            if ((Convert.ToInt32(lbl_S1.Text) >= Convert.ToInt32((txt_CurrentQty1.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty1.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty2.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty2.Text))) || (Convert.ToInt32(lbl_S3.Text) >= Convert.ToInt32((txt_CurrentQty3.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty3.Text))) || (Convert.ToInt32(lbl_S4.Text) >= Convert.ToInt32((txt_CurrentQty4.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty4.Text))) || (Convert.ToInt32(lbl_S5.Text) >= Convert.ToInt32((txt_CurrentQty5.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty5.Text))) || (Convert.ToInt32(lbl_S6.Text) >= Convert.ToInt32((txt_CurrentQty6.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty6.Text))) || (Convert.ToInt32(lbl_S7.Text) >= Convert.ToInt32((txt_CurrentQty7.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty7.Text))) || (Convert.ToInt32(lbl_S8.Text) >= Convert.ToInt32((txt_CurrentQty8.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty8.Text))) || (Convert.ToInt32(lbl_S9.Text) >= Convert.ToInt32((txt_CurrentQty9.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty9.Text))) || (Convert.ToInt32(lbl_S10.Text) >= Convert.ToInt32((txt_CurrentQty10.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty10.Text))) || (Convert.ToInt32(lbl_S11.Text) >= Convert.ToInt32((txt_CurrentQty11.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty11.Text))) || (Convert.ToInt32(lbl_S12.Text) >= Convert.ToInt32((txt_CurrentQty12.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty12.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty13.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty13.Text))) || (Convert.ToInt32(lbl_S14.Text) >= Convert.ToInt32((txt_CurrentQty14.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty14.Text))) || (Convert.ToInt32(lbl_S15.Text) >= Convert.ToInt32((txt_CurrentQty15.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty15.Text))))
                flag = true;
            else
            {
                flag = false;
                return false;
            }
        }

        if (flag == false)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Order Can Not Be Saved,Current Qty must be greater than zero');", true);
            return false;
        }
        else
        {
            return flag;
        }
    }
    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            //if (TxtLength.Text == "" || Txtwidth.Text == "" || TxtHeight.Text == "" || TxtCartons.Text == "" || RCBInvoiceNo.Text == "" || TxtGrossweight.Text == "" || TxtvolWeight.Text == "" || TxtNetweight.Text == "" || TxtNetNetweight.Text == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Fill all required field to add !');", true);
            //    return;
            //}
            string InvoiceNO = "";



            if (TxtGrossweight.Text == "" || TxtvolWeight.Text == "" || TxtGrossweight.Text == "0" || TxtvolWeight.Text == "0")
            {
                ScriptManager.RegisterStartupScript(UpdateCartonDetail, UpdateCartonDetail.GetType(), "Alert", "alert('Fill all required field to add !');", true);
                return;
            }

            if (RCBInvoiceNo.Text == "")
            {

                RCBDescription.Text = HFDesc.Value;
                InvoiceNO = HFInvoice.Value;
                TxtType.Text = "1";
            }
            else
            {
                InvoiceNO = RCBInvoiceNo.Text;
                TxtvolWeight.Text = Math.Round((((float.Parse((TxtLength.Text == "" ? "0" : TxtLength.Text)) * float.Parse((Txtwidth.Text == "" ? "0" : Txtwidth.Text))
                    * float.Parse((TxtHeight.Text == "" ? "0" : TxtHeight.Text))) / 6000) * float.Parse((TxtCartons.Text == "" ? "0" : TxtCartons.Text))), 2).ToString();
            }

            int Maxindex = 0;
            DataTable dt = new DataTable();

            DataRow drCurrentRow = null;
            if (ViewState["ShippedOldDt"] == null)
            {
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("InvNo", typeof(string));
                dt.Columns.Add("Type", typeof(string));
                dt.Columns.Add("Description", typeof(string));
                dt.Columns.Add("Length", typeof(float));
                dt.Columns.Add("Width", typeof(float));
                dt.Columns.Add("Height", typeof(float));
                dt.Columns.Add("UOM", typeof(string));
                dt.Columns.Add("Ctns", typeof(float));
                dt.Columns.Add("VolWeight", typeof(float));
                dt.Columns.Add("GrossWeight", typeof(float));
                dt.Columns.Add("NetWeight", typeof(float));
                dt.Columns.Add("NetNetWeight", typeof(float));
                Maxindex = 0;
            }

            else
            {
                dt = (DataTable)ViewState["ShippedOldDt"];
                Maxindex = dt.Rows.Count;
            }

            drCurrentRow = dt.NewRow();
            dt.Rows.Add(drCurrentRow);
            dt.Rows[Maxindex]["Id"] = Maxindex;

            dt.Rows[Maxindex]["InvNo"] = InvoiceNO;
            dt.Rows[Maxindex]["Type"] = TxtType.Text;
            dt.Rows[Maxindex]["Description"] = RCBDescription.Text;
            dt.Rows[Maxindex]["Length"] = (TxtLength.Text == "" ? "0" : TxtLength.Text);
            dt.Rows[Maxindex]["Width"] = (Txtwidth.Text == "" ? "0" : Txtwidth.Text);
            dt.Rows[Maxindex]["Height"] = (TxtHeight.Text == "" ? "0" : TxtHeight.Text);
            dt.Rows[Maxindex]["UOM"] = TxtUOM.Text;
            dt.Rows[Maxindex]["Ctns"] = (TxtCartons.Text == "" ? "0" : TxtCartons.Text);
            dt.Rows[Maxindex]["VolWeight"] = (TxtvolWeight.Text == "" ? "0" : TxtvolWeight.Text);
            dt.Rows[Maxindex]["GrossWeight"] = (TxtGrossweight.Text == "" ? "0" : TxtGrossweight.Text);
            dt.Rows[Maxindex]["NetWeight"] = (TxtNetweight.Text == "" ? "0" : TxtNetweight.Text);
            dt.Rows[Maxindex]["NetNetWeight"] = (TxtNetNetweight.Text == "" ? "0" : TxtNetNetweight.Text);


            dt.AcceptChanges();
            ViewState["ShippedOldDt"] = dt;
            RdGridCartornDet.DataSource = dt;
            RdGridCartornDet.DataBind();
            //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "BindDesc();", true);

        }
        catch { }

    }
    protected void BtnDelete_Click(object sender, EventArgs e)
    {
        if (ViewState["ShippedOldDt"] != null)
        {
            DataTable dt = new DataTable();

            dt = (DataTable)ViewState["ShippedOldDt"];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Id"].ToString().Trim() == CurrRow.Trim())
                {
                    dt.Rows[i].Delete();
                    i--;
                    dt.AcceptChanges();
                }
            }
            ViewState["ShippedOldDt"] = dt;
            RdGridCartornDet.DataSource = dt;
            RdGridCartornDet.DataBind();
        }
    }
    protected void RdGridCartornDet_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {



            Label LblType = (Label)e.Item.FindControl("LblType");
            Label LblInvNo = (Label)e.Item.FindControl("LblInvNo");
            Label LblDescription = (Label)e.Item.FindControl("LblDescription");
            Label LblLength = (Label)e.Item.FindControl("LblLength");
            Label LblWidth = (Label)e.Item.FindControl("LblWidth");
            Label LblHeight = (Label)e.Item.FindControl("LblHeight");
            Label LblCtns = (Label)e.Item.FindControl("LblCtns");
            Label LblVolweight = (Label)e.Item.FindControl("LblVolweight");
            Label LblGrossweight = (Label)e.Item.FindControl("LblGrossweight");
            Label LblNetweight = (Label)e.Item.FindControl("LblNetweight");
            Label LblNetNetweight = (Label)e.Item.FindControl("LblNetNetweight");
            HiddenField HId = (HiddenField)e.Item.FindControl("HId");
            //HSelectedId.Value = HId.Value;
            HSelID.Value = HId.Value;
            CurrRow = HId.Value;
            RCBInvoiceNo.Text = LblInvNo.Text;
            TxtType.Text = LblType.Text;
            RCBDescription.Text = LblDescription.Text;
            TxtLength.Text = LblLength.Text;
            Txtwidth.Text = LblWidth.Text;
            TxtHeight.Text = LblHeight.Text;
            TxtCartons.Text = LblCtns.Text;
            TxtvolWeight.Text = LblVolweight.Text;
            TxtGrossweight.Text = LblGrossweight.Text;
            TxtNetweight.Text = LblNetweight.Text;
            TxtNetNetweight.Text = LblNetNetweight.Text;
        }
    }
    public void SaveCartonWeightDetails()
    {
        int Ret = 0;
        for (int i = 0; i < RdGridCartornDet.Items.Count; i++)
        {
            Label LblInvNo = (Label)RdGridCartornDet.Items[i].FindControl("LblInvNo");
            Label LblType = (Label)RdGridCartornDet.Items[i].FindControl("LblType");
            Label LblDescription = (Label)RdGridCartornDet.Items[i].FindControl("LblDescription");
            Label LblLength = (Label)RdGridCartornDet.Items[i].FindControl("LblLength");
            Label LblWidth = (Label)RdGridCartornDet.Items[i].FindControl("LblWidth");
            Label LblHeight = (Label)RdGridCartornDet.Items[i].FindControl("LblHeight");
            Label LblUOM = (Label)RdGridCartornDet.Items[i].FindControl("LblUOM");
            Label LblCtns = (Label)RdGridCartornDet.Items[i].FindControl("LblCtns");
            Label LblVolweight = (Label)RdGridCartornDet.Items[i].FindControl("LblVolweight");
            Label LblGrossweight = (Label)RdGridCartornDet.Items[i].FindControl("LblGrossweight");
            Label LblNetweight = (Label)RdGridCartornDet.Items[i].FindControl("LblNetweight");
            Label LblNetNetweight = (Label)RdGridCartornDet.Items[i].FindControl("LblNetNetweight");

            SqlParameter[] paramsToStore = new SqlParameter[14];

            paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
            paramsToStore[0].Value = lblchallanno.Text;

            paramsToStore[1] = new SqlParameter("@InvNo", SqlDbType.NVarChar);
            paramsToStore[1].Value = LblInvNo.Text;

            paramsToStore[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
            paramsToStore[2].Value = LblType.Text;

            paramsToStore[3] = new SqlParameter("@Description", SqlDbType.NVarChar);
            paramsToStore[3].Value = LblDescription.Text;

            paramsToStore[4] = new SqlParameter("@Length", SqlDbType.Float);
            paramsToStore[4].Value = (LblLength.Text == "" ? "0" : LblLength.Text);

            paramsToStore[5] = new SqlParameter("@Width", SqlDbType.Float);
            paramsToStore[5].Value = (LblWidth.Text == "" ? "0" : LblWidth.Text);

            paramsToStore[6] = new SqlParameter("@Height", SqlDbType.Float);
            paramsToStore[6].Value = (LblHeight.Text == "" ? "0" : LblHeight.Text);

            paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.NVarChar);
            paramsToStore[7].Value = LblUOM.Text;

            paramsToStore[8] = new SqlParameter("@Ctns", SqlDbType.Float);
            paramsToStore[8].Value = (LblCtns.Text == "" ? "0" : LblCtns.Text);

            paramsToStore[9] = new SqlParameter("@Volweight", SqlDbType.Float);
            paramsToStore[9].Value = (LblVolweight.Text == "" ? "0" : LblVolweight.Text);

            paramsToStore[10] = new SqlParameter("@Grossweight", SqlDbType.Float);
            paramsToStore[10].Value = (LblGrossweight.Text == "" ? "0" : LblGrossweight.Text);

            paramsToStore[11] = new SqlParameter("@Netweight", SqlDbType.Float);
            paramsToStore[11].Value = (LblNetweight.Text == "" ? "0" : LblNetweight.Text);

            paramsToStore[12] = new SqlParameter("@NetNetweight", SqlDbType.Float);
            paramsToStore[12].Value = (LblNetNetweight.Text == "" ? "0" : LblNetNetweight.Text);

            paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[13].Value = HCompcode.Value;

            Ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_SPInsertCartonDetail", paramsToStore).ToString());

        }

    }
    float TotCottons = 0, TotVolWeight = 0, TotGrossWeight = 0, TotNetWeight = 0, TotNetNetWeight = 0;
    protected void RdGridCartornDet_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {


            Label LblCtns = (Label)e.Item.FindControl("LblCtns");
            Label LblVolweight = (Label)e.Item.FindControl("LblVolweight");
            Label LblGrossweight = (Label)e.Item.FindControl("LblGrossweight");
            Label LblNetweight = (Label)e.Item.FindControl("LblNetweight");
            Label LblNetNetweight = (Label)e.Item.FindControl("LblNetNetweight");

            TotCottons += float.Parse(LblCtns.Text == "" ? "0" : LblCtns.Text);
            TotVolWeight += float.Parse(LblVolweight.Text == "" ? "0" : LblVolweight.Text);
            TotGrossWeight += float.Parse(LblGrossweight.Text == "" ? "0" : LblGrossweight.Text);
            TotNetWeight += float.Parse(LblNetweight.Text == "" ? "0" : LblNetweight.Text);
            TotNetNetWeight += float.Parse(LblNetNetweight.Text == "" ? "0" : LblNetNetweight.Text);
        }

        if (e.Item is GridFooterItem)
        {
            Label LblTotCtns = (Label)e.Item.FindControl("LblTotCtns");
            Label LblTotVolweight = (Label)e.Item.FindControl("LblTotVolweight");
            Label LblTotGrossweight = (Label)e.Item.FindControl("LblTotGrossweight");
            Label LblTotNetweight = (Label)e.Item.FindControl("LblTotNetweight");
            Label LblTotNetNetweight = (Label)e.Item.FindControl("LblTotNetNetweight");

            LblTotCtns.Text = TotCottons.ToString();
            LblTotVolweight.Text = TotVolWeight.ToString();
            LblTotGrossweight.Text = TotGrossWeight.ToString();
            LblTotNetweight.Text = TotNetWeight.ToString();
            LblTotNetNetweight.Text = TotNetNetWeight.ToString();
        }
    }
    protected void RCBChallanList_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        //   lblchallanno.Text = RCBChallanList.Text;

        //DivEditCombo.Attributes.Add("class", "Hide");
        //lblchallanno.Attributes.Add("class", "Show");
        // Response.Redirect("ShipmentOrder.aspx?Ch_Ord_no=" + RCBChallanList.Text + "");
        BindFieldOnEDit(RCBChallanList.Text);

    }
    public void BindChallanNo()
    {

        string str = "";
        // str = "Select Distinct Ch_Ord_No from Production Where CH_ORD_DT=convert(varchar(15),Getdate(),106) AND COMPCODE='" + HCompcode.Value + "'";

        str = "Select * from (Select  '0' Id,'-Select-' Ch_Ord_No union Select Distinct Ch_Ord_No id, Ch_Ord_No from Production Where CH_ORD_DT=convert(varchar(15),Getdate(),106)  AND COMPCODE='" + HCompcode.Value + "') P  order  by case when cast(Id as varchar(20))='0' then 1 else 2 end";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        RCBChallanList.DataTextField = "Ch_Ord_No";
        RCBChallanList.DataValueField = "Ch_Ord_No";
        RCBChallanList.DataSource = dt;
        RCBChallanList.DataBind();
        //BindGrid();
    }
    public void BindFieldOnEDit(string Ch_Ord_No)
    {


        try
        {
            lblchallanno.Text = Ch_Ord_No;
            string str = "";
            string styles = "";
            string Keys = "";
            string Jobber = "";
            DataSet ds = new DataSet();

            if (HPopupSearch.Value == "0")
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_Ord_No + "' ,'" + HDept.Value + "'";
            }
            else
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_Ord_No + "' ,'31'";
            }

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            dtAll = ds.Tables[0];
            BindBuyers();
            FillJobber();

            RCBBuyer.SelectedValue = ds.Tables[0].Rows[0]["BuyerID"].ToString();
           // BindStyle();


            styles = ds.Tables[0].Rows[0]["STYLENO"].ToString();
            Keys = ds.Tables[0].Rows[0]["KeyNo"].ToString();
            Jobber = ds.Tables[0].Rows[0]["Jobber"].ToString();

            try
            {
                BindStyle();
                for (int i = 0; i < RCB_Styles.Items.Count; i++)
                {
                    if (styles.Contains(RCB_Styles.Items[i].Value))
                        ((CheckBox)RCB_Styles.Items[i].FindControl("cbxItem")).Checked = true;
                }

                RCB_Styles.Text = GetStylesText();
                //  Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "onHeaderCheckBoxClick();", true);

                BindKeyNumbers();
                for (int i = 0; i < RCB_KeyNumber.Items.Count; i++)
                {
                    if (Keys.Contains(RCB_KeyNumber.Items[i].Value))
                        ((CheckBox)RCB_KeyNumber.Items[i].FindControl("cbxItem")).Checked = true;
                }
                RCB_KeyNumber.Text = GetKeys().Replace("'", "");
                ddlJobber.SelectedValue = Jobber;
                //BindGrid();
                //   BindShipedPremises();
                gv_ProdSizeEntry.DataSource = ds.Tables[3];
                gv_ProdSizeEntry.DataBind();


            }
            catch { }
            //**************************
            if (HPopupSearch.Value == "0")
            {
                try
                {
                    TxtVehicleNo.Text = ds.Tables[1].Rows[0]["vehicleNo"].ToString();
                    RCBShippedMode.Text = ds.Tables[1].Rows[0]["shipped_mode"].ToString();
                    RCBBuyerAddress.SelectedValue = ds.Tables[1].Rows[0]["buyer_add"].ToString();
                    RCBCurrency.Text = ds.Tables[1].Rows[0]["curr"].ToString();
                    TxtStax.Text = ds.Tables[1].Rows[0]["stax"].ToString();
                    TxtContainerNo.Text = ds.Tables[1].Rows[0]["Container"].ToString();
                    TxtCurrencyRate.Text = ds.Tables[1].Rows[0]["cur_rt"].ToString();
                    TxtDiscount.Text = ds.Tables[1].Rows[0]["disc_amt"].ToString();
                    TxtDriverName.Text = ds.Tables[1].Rows[0]["Driver"].ToString();
                    TxtDuty.Text = ds.Tables[1].Rows[0]["duty"].ToString();
                    TxtPenalty.Text = ds.Tables[1].Rows[0]["penalty_per"].ToString();
                    TxtDriverID.Text = ds.Tables[1].Rows[0]["DriverID"].ToString();
                    RCBFreight.Text = ds.Tables[1].Rows[0]["FreightType"].ToString();
                    TxtFreight.Text = ds.Tables[1].Rows[0]["freight"].ToString();
                    RCBFinalDestination.SelectedValue = ds.Tables[1].Rows[0]["Final_Destination"].ToString();
                    ChkOwnVehicle.Checked = (ds.Tables[1].Rows[0]["OwnVehicle"].ToString() == "0" ? false : true);
                }
                catch { }
                ///*******************************
                RdGridCartornDet.DataSource = ds.Tables[2];
                RdGridCartornDet.DataBind();
            }
        }
        catch { }

        
    }
    public void PrintChallan(string Ch_ord_No)
    {
        string URL = string.Empty;
        URL = "ReportViewer_Shipment.aspx?Ch_ord_No=" + Ch_ord_No + "";
        URL = "../../../../Reports/ShipChallanVeiwer.aspx?Ch_ord_No=" + Ch_ord_No + "";
        string s = "window.open('" + URL + "', 'PopupShipmentOrder', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    public void BindStylepopup()
    {
        //Rdstyle.Text = "";
        //Rdstyle.Items.Clear();

        //string str = "Select S.id,S.STYLENO from EXPORT_ORDER  EO Left Join  Style S on EO.Style=S.id where Eo.ShippedStatus=0 and EO.key_number='123122313' ";
        ////  str += " and CompCode='" + HCompcode.Value + "' and year(ORDER_DATE)>'2013' and Job_Buyer ='B' and EO.BUYER_NAME ='" + RCBBuyer.SelectedValue + "' order by S.STYLENO";
        //DataTable dt = new DataTable();
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //if (dt.Rows.Count > 1)
        //{
        //    Rdstyle.DataTextField = "STYLENO";
        //    Rdstyle.DataValueField = "Id";
        //    Rdstyle.DataSource = dt;
        //    Rdstyle.DataBind();
        //}
    }
    public void BindKeyNumberspopup()
    {
        //    Rdkeynumber.Text = "";
        //    Rdkeynumber.Items.Clear();

        //    string Styles = string.Empty;
        //    Styles = GetStyles();
        //    //  string str = "Select KEY_NUMBER from EXPORT_ORDER    where ShippedStatus=0 and CompCode='" + HCompcode.Value + "'  and year(ORDER_DATE)>'2013' and Job_Buyer ='B' and STYLE in(Select item from dbo.split('" + Styles + "',',')) order by KEY_NUMBER";
        //    string str = "Select  KEY_NUMBER from EXPORT_ORDER where key_number='wefrwefrwe' ";
        //    DataTable dt = new DataTable();
        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //    if (dt.Rows.Count > 1)
        //    {
        //        Rdkeynumber.DataTextField = "KEY_NUMBER";
        //        Rdkeynumber.DataValueField = "KEY_NUMBER";
        //        Rdkeynumber.DataSource = dt;
        //        Rdkeynumber.DataBind();
        //    }
    }
    public void BindGridSearch()
    {
        //try
        //{
        //    if (Txt_KeyNum.Text.Trim() == "" && Txt_Style.Text.Trim() == "" && TxtCHallanNo.Text.Trim() == "")
        //        return;


        //    DataTable dt = new DataTable();
        //    int POProcessType = 31;
        //    if (HPopupSearch.Value == "1")
        //    {
        //        POProcessType = 31;
        //    }
        //    else
        //    {
        //        POProcessType = 490;
        //    }
        //    string str = "OL_SPSearchBindSHipmentOrder '" + Txt_KeyNum.Text.Trim() + "','" + Txt_Style.Text.Trim() + "','" + TxtCHallanNo.Text.Trim() + "','" + HCompcode.Value.Trim() + "'," + POProcessType + "";

        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        // RadGridSearch.DataSource = dt;
        // RadGridSearch.DataBind();

        //}
        //catch { }
    }
    protected void RadGridSearch_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (dt.Rows.Count <= 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }


        try
        {
            if (e.Item is GridDataItem)
            {
                DataView Dv = dt.DefaultView;
                Dv.RowFilter = "PermissionName = 'UPDATESHIPMETCHALLAN'";
                if (Dv.Count > 0)
                {
                    BtnSave.Text = "Update";
                    BtnSave.Visible = true;
                }
                else
                    BtnSave.Visible = false;

                Label LblChallanNo = (Label)e.Item.FindControl("LblChallanNo");
                lblchallanno.Text = LblChallanNo.Text;
                BindFieldOnEDit(LblChallanNo.Text);
            }
        }
        catch { }

    }
    protected void BtnPrint_Click(object sender, EventArgs e)
    {
        PrintChallan(lblchallanno.Text);
    }
    public void GetAllData()
    {

        string
        str = "Ol_ShipmentOrderFillData '','" + HDept.Value + "'";
        dtAll = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

    }
    public void BindShipedPremises()
    {
        string str = "";
        str = "Select * from (Select '0' Id,'-Select-' PREMISES,'0' CompCode union Select Id,PREMISES,ltrim(rtrim(CompCode))CompCode from PREMISES where Work_Online='Y') P";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
    }
    protected void gv_ProdSizeEntry_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            if (dtPremises.Rows.Count <= 0)
                BindShipedPremises();


            HiddenField HRate = (HiddenField)e.Item.FindControl("HRate");
            HiddenField HActCompcode = (HiddenField)e.Item.FindControl("HActCompcode");
            DropDownList DDLShpCompCode = (DropDownList)e.Item.FindControl("DDLShpCompCode");


            DDLShpCompCode.DataSource = dtPremises;
            DDLShpCompCode.DataTextField = "Premises";
            DDLShpCompCode.DataValueField = "Compcode";
            DDLShpCompCode.DataBind();

            DDLShpCompCode.SelectedValue = HActCompcode.Value.Trim();

            TextBox txt_CurrentQty1 = (TextBox)e.Item.FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)e.Item.FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)e.Item.FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)e.Item.FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)e.Item.FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)e.Item.FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)e.Item.FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)e.Item.FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)e.Item.FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)e.Item.FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)e.Item.FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)e.Item.FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)e.Item.FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)e.Item.FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)e.Item.FindControl("txt_CurrentQty15");


            if (HRate.Value != "0")
            {


                HiddenField HAmount = (HiddenField)e.Item.FindControl("HAmount");
                HiddenField HamountInr = (HiddenField)e.Item.FindControl("HamountInr");
                HiddenField HCartonF = (HiddenField)e.Item.FindControl("HCartonF");
                HiddenField HCartonT = (HiddenField)e.Item.FindControl("HCartonT");
                HiddenField HInvoiceNo = (HiddenField)e.Item.FindControl("HInvoiceNo");
                HiddenField HStatus = (HiddenField)e.Item.FindControl("HStatus");

                TextBox TxtRate = (TextBox)e.Item.FindControl("TxtRate");
                TextBox TxtCartnFrom = (TextBox)e.Item.FindControl("TxtCartnFrom");
                TextBox TxtCArtnTo = (TextBox)e.Item.FindControl("TxtCArtnTo");
                RadMaskedTextBox Txtinvoice = (RadMaskedTextBox)e.Item.FindControl("Txtinvoice");
                DropDownList DDLStatus = (DropDownList)e.Item.FindControl("DDLStatus");

                CheckBox chkselect = (CheckBox)e.Item.FindControl("chkselect");
                HiddenField HRemarks = (HiddenField)e.Item.FindControl("HRemarks");

                HiddenField HCQty1 = (HiddenField)e.Item.FindControl("HCQty1");
                HiddenField HCQty2 = (HiddenField)e.Item.FindControl("HCQty2");
                HiddenField HCQty3 = (HiddenField)e.Item.FindControl("HCQty3");
                HiddenField HCQty4 = (HiddenField)e.Item.FindControl("HCQty4");
                HiddenField HCQty5 = (HiddenField)e.Item.FindControl("HCQty5");
                HiddenField HCQty6 = (HiddenField)e.Item.FindControl("HCQty6");
                HiddenField HCQty7 = (HiddenField)e.Item.FindControl("HCQty7");
                HiddenField HCQty8 = (HiddenField)e.Item.FindControl("HCQty8");
                HiddenField HCQty9 = (HiddenField)e.Item.FindControl("HCQty9");
                HiddenField HCQty10 = (HiddenField)e.Item.FindControl("HCQty10");
                HiddenField HCQty11 = (HiddenField)e.Item.FindControl("HCQty11");
                HiddenField HCQty12 = (HiddenField)e.Item.FindControl("HCQty12");
                HiddenField HCQty13 = (HiddenField)e.Item.FindControl("HCQty13");
                HiddenField HCQty14 = (HiddenField)e.Item.FindControl("HCQty14");
                HiddenField HCQty15 = (HiddenField)e.Item.FindControl("HCQty15");



                txt_CurrentQty1.Text = HCQty1.Value;
                txt_CurrentQty2.Text = HCQty2.Value;
                txt_CurrentQty3.Text = HCQty3.Value;
                txt_CurrentQty4.Text = HCQty4.Value;
                txt_CurrentQty5.Text = HCQty5.Value;
                txt_CurrentQty6.Text = HCQty6.Value;
                txt_CurrentQty7.Text = HCQty7.Value;
                txt_CurrentQty8.Text = HCQty8.Value;
                txt_CurrentQty9.Text = HCQty9.Value;
                txt_CurrentQty10.Text = HCQty10.Value;
                txt_CurrentQty11.Text = HCQty11.Value;
                txt_CurrentQty12.Text = HCQty12.Value;
                txt_CurrentQty13.Text = HCQty13.Value;
                txt_CurrentQty14.Text = HCQty14.Value;
                txt_CurrentQty15.Text = HCQty15.Value;



                chkselect.Checked = true;
                TxtRate.Text = HRate.Value;
                TxtCartnFrom.Text = HCartonF.Value;
                TxtCArtnTo.Text = HCartonT.Value;
                Txtinvoice.Text = HInvoiceNo.Value;
                DDLStatus.SelectedItem.Text = HStatus.Value;

                TxtRemark.Text = HRemarks.Value;

            }

            Label lbl_Bal1 = (Label)e.Item.FindControl("lbl_Bal1");
            Label lbl_Bal2 = (Label)e.Item.FindControl("lbl_Bal2");
            Label lbl_Bal3 = (Label)e.Item.FindControl("lbl_Bal3");
            Label lbl_Bal4 = (Label)e.Item.FindControl("lbl_Bal4");
            Label lbl_Bal5 = (Label)e.Item.FindControl("lbl_Bal5");
            Label lbl_Bal6 = (Label)e.Item.FindControl("lbl_Bal6");
            Label lbl_Bal7 = (Label)e.Item.FindControl("lbl_Bal7");
            Label lbl_Bal8 = (Label)e.Item.FindControl("lbl_Bal8");
            Label lbl_Bal9 = (Label)e.Item.FindControl("lbl_Bal9");
            Label lbl_Bal10 = (Label)e.Item.FindControl("lbl_Bal10");
            Label lbl_Bal11 = (Label)e.Item.FindControl("lbl_Bal11");
            Label lbl_Bal12 = (Label)e.Item.FindControl("lbl_Bal12");
            Label lbl_Bal13 = (Label)e.Item.FindControl("lbl_Bal13");
            Label lbl_Bal14 = (Label)e.Item.FindControl("lbl_Bal14");
            Label lbl_Bal15 = (Label)e.Item.FindControl("lbl_Bal15");

            //lbl_Bal1.Text = (int.Parse(lbl_Bal1.ToolTip) - int.Parse(txt_CurrentQty1.Text)).ToString();
            //lbl_Bal2.Text = (int.Parse(lbl_Bal2.ToolTip) - int.Parse(txt_CurrentQty2.Text)).ToString();
            //lbl_Bal3.Text = (int.Parse(lbl_Bal3.ToolTip) - int.Parse(txt_CurrentQty3.Text)).ToString();
            //lbl_Bal4.Text = (int.Parse(lbl_Bal4.ToolTip) - int.Parse(txt_CurrentQty4.Text)).ToString();
            //lbl_Bal5.Text = (int.Parse(lbl_Bal5.ToolTip) - int.Parse(txt_CurrentQty5.Text)).ToString();
            //lbl_Bal6.Text = (int.Parse(lbl_Bal6.ToolTip) - int.Parse(txt_CurrentQty6.Text)).ToString();
            //lbl_Bal7.Text = (int.Parse(lbl_Bal7.ToolTip) - int.Parse(txt_CurrentQty7.Text)).ToString();
            //lbl_Bal8.Text = (int.Parse(lbl_Bal8.ToolTip) - int.Parse(txt_CurrentQty8.Text)).ToString();
            //lbl_Bal9.Text = (int.Parse(lbl_Bal9.ToolTip) - int.Parse(txt_CurrentQty9.Text)).ToString();
            //lbl_Bal10.Text = (int.Parse(lbl_Bal10.ToolTip) - int.Parse(txt_CurrentQty10.Text)).ToString();
            //lbl_Bal11.Text = (int.Parse(lbl_Bal11.ToolTip) - int.Parse(txt_CurrentQty11.Text)).ToString();
            //lbl_Bal12.Text = (int.Parse(lbl_Bal12.ToolTip) - int.Parse(txt_CurrentQty12.Text)).ToString();
            //lbl_Bal13.Text = (int.Parse(lbl_Bal13.ToolTip) - int.Parse(txt_CurrentQty13.Text)).ToString();
            //lbl_Bal14.Text = (int.Parse(lbl_Bal14.ToolTip) - int.Parse(txt_CurrentQty14.Text)).ToString();
            //lbl_Bal15.Text = (int.Parse(lbl_Bal15.ToolTip) - int.Parse(txt_CurrentQty15.Text)).ToString();

            //lbl_Bal1.ToolTip = (int.Parse(lbl_Bal1.Text) - int.Parse(txt_CurrentQty1.Text)).ToString();
            //lbl_Bal2.ToolTip = (int.Parse(lbl_Bal2.Text) - int.Parse(txt_CurrentQty2.Text)).ToString();
            //lbl_Bal3.ToolTip = (int.Parse(lbl_Bal3.Text) - int.Parse(txt_CurrentQty3.Text)).ToString();
            //lbl_Bal4.ToolTip = (int.Parse(lbl_Bal4.Text) - int.Parse(txt_CurrentQty4.Text)).ToString();
            //lbl_Bal5.ToolTip = (int.Parse(lbl_Bal5.Text) - int.Parse(txt_CurrentQty5.Text)).ToString();
            //lbl_Bal6.ToolTip = (int.Parse(lbl_Bal6.Text) - int.Parse(txt_CurrentQty6.Text)).ToString();
            //lbl_Bal7.ToolTip = (int.Parse(lbl_Bal7.Text) - int.Parse(txt_CurrentQty7.Text)).ToString();
            //lbl_Bal8.ToolTip = (int.Parse(lbl_Bal8.Text) - int.Parse(txt_CurrentQty8.Text)).ToString();
            //lbl_Bal9.ToolTip = (int.Parse(lbl_Bal9.Text) - int.Parse(txt_CurrentQty9.Text)).ToString();
            //lbl_Bal10.ToolTip = (int.Parse(lbl_Bal10.Text) - int.Parse(txt_CurrentQty10.Text)).ToString();
            //lbl_Bal11.ToolTip = (int.Parse(lbl_Bal11.Text) - int.Parse(txt_CurrentQty11.Text)).ToString();
            //lbl_Bal12.ToolTip = (int.Parse(lbl_Bal12.Text) - int.Parse(txt_CurrentQty12.Text)).ToString();
            //lbl_Bal13.ToolTip = (int.Parse(lbl_Bal13.Text) - int.Parse(txt_CurrentQty13.Text)).ToString();
            //lbl_Bal14.ToolTip = (int.Parse(lbl_Bal14.Text) - int.Parse(txt_CurrentQty14.Text)).ToString();
            //lbl_Bal15.ToolTip = (int.Parse(lbl_Bal15.Text) - int.Parse(txt_CurrentQty15.Text)).ToString();


            Label lbl_S1 = (Label)e.Item.FindControl("lbl_S1");
            Label lbl_S2 = (Label)e.Item.FindControl("lbl_S2");
            Label lbl_S3 = (Label)e.Item.FindControl("lbl_S3");
            Label lbl_S4 = (Label)e.Item.FindControl("lbl_S4");
            Label lbl_S5 = (Label)e.Item.FindControl("lbl_S5");
            Label lbl_S6 = (Label)e.Item.FindControl("lbl_S6");
            Label lbl_S7 = (Label)e.Item.FindControl("lbl_S7");
            Label lbl_S8 = (Label)e.Item.FindControl("lbl_S8");
            Label lbl_S9 = (Label)e.Item.FindControl("lbl_S9");
            Label lbl_S10 = (Label)e.Item.FindControl("lbl_S10");
            Label lbl_S11 = (Label)e.Item.FindControl("lbl_S11");
            Label lbl_S12 = (Label)e.Item.FindControl("lbl_S12");
            Label lbl_S13 = (Label)e.Item.FindControl("lbl_S13");
            Label lbl_S14 = (Label)e.Item.FindControl("lbl_S14");
            Label lbl_S15 = (Label)e.Item.FindControl("lbl_S15");
            Label lbl_ShipQuantity = (Label)e.Item.FindControl("lbl_ShipQuantity");
            Label LbltotBalQty = (Label)e.Item.FindControl("LbltotBalQty");

            lbl_ShipQuantity.Text = (int.Parse(lbl_S1.Text) + int.Parse(lbl_S2.Text) + int.Parse(lbl_S3.Text) + int.Parse(lbl_S4.Text) + int.Parse(lbl_S5.Text) + int.Parse(lbl_S6.Text)
                                     + int.Parse(lbl_S7.Text) + int.Parse(lbl_S8.Text) + int.Parse(lbl_S9.Text) + int.Parse(lbl_S10.Text)
                                     + int.Parse(lbl_S11.Text)
                                     + int.Parse(lbl_S12.Text)
                                     + int.Parse(lbl_S13.Text)
                                     + int.Parse(lbl_S14.Text)
                                     + int.Parse(lbl_S15.Text)).ToString();

            LbltotBalQty.Text = (int.Parse(lbl_Bal1.Text) + int.Parse(lbl_Bal2.Text) + int.Parse(lbl_Bal3.Text) + int.Parse(lbl_Bal4.Text) + int.Parse(lbl_Bal5.Text) + int.Parse(lbl_Bal6.Text)
                                     + int.Parse(lbl_Bal7.Text) + int.Parse(lbl_Bal8.Text) + int.Parse(lbl_Bal9.Text) + int.Parse(lbl_Bal10.Text)
                                     + int.Parse(lbl_Bal11.Text)
                                     + int.Parse(lbl_Bal12.Text)
                                     + int.Parse(lbl_Bal13.Text)
                                     + int.Parse(lbl_Bal14.Text)
                                     + int.Parse(lbl_Bal15.Text)).ToString();

            
        }
    }
    protected void BtnAddnew_Click(object sender, EventArgs e)
    {

        Response.Redirect("../ShipmentOrder/ShipmentOrder.aspx");
    }
    protected void BtnDeleteChallan_Click(object sender, EventArgs e)
    {
        DeleteChallan(lblchallanno.Text);
    }
    public void DeleteChallan(string ChallanNo)
    {
        try
        {
            int ret = 0;

            string StrDel = "SP_OLDeleteShipmentChallan '" + ChallanNo + "'," + HDept.Value + " ";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).ToString());
        }
        catch { }

    }
    public void SetPermision()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }


        dt = WService.GetPermissions("SHIPMENTORDER", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'DELETESHIPMETCHALLAN' ";
        BtnDeleteChallan.Visible = Dv.Count == 0 ? false : true;





    }
    public void BindHeader(int ProcessType)
    {
        string HeaderName = "";
        string str = "sELECT MainProcess FROM ol_ProcessTab WHERE ProcessCode=" + ProcessType + "";
        HeaderName = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        LblHeaderName.Text = HeaderName;
    }
    protected void RCBCurrency_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        try
        {
            string str = "Select top 1 Rate from currencyConv where currency='" + RCBCurrency.SelectedValue + "' and  toDate< GETDATE() order by toDate desc";
            string MaxRate = "";
            MaxRate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            TxtCurrencyRate.Text = MaxRate;
            HActualRate.Value = MaxRate;
        }
        catch { }
    }
    public void GetJobberAddress()
    {
        try
        {
            string str = "GetJobberAddress " + ddlJobber.SelectedValue + "";
            LblJobberAddress.Text = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch { }

    }
    protected void ddlJobber_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        GetJobberAddress();
    }
    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindJquerySearchGrid(string Ch_ordNo, string CompCode, string POProcessType, string PartyId, string Ch_ordDate, string PopupType)
    {
        Staticcompcode = (CompCode == "" ? Staticcompcode : CompCode);
        StaticProcesscode = (POProcessType == "" ? StaticProcesscode : POProcessType);
        StaticOrderDate = (Ch_ordDate == "" ? StaticOrderDate : Ch_ordDate);

        DataTable dt = new DataTable();
        string str = "";
        if (PopupType == "0")
            str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + Staticcompcode.Trim() + "','31','" + StaticOrderDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";
        else
            str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + Staticcompcode.Trim() + "','" + StaticProcesscode.Trim() + "','" + StaticOrderDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";

        // string str = "OL_SPSearchBindSHipmentOrder '','','RC-75-CRC-14-07-0854 ','GG389',3";
        // string str = " OL_SPSearchBindSHipmentOrder '14-8071','','','GG389',3";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    protected void BtnShowServer_Click(object sender, EventArgs e)
    {
        string tedch = HSelectedChalan.Value;
        BindFieldOnEDit(HSelectedChalan.Value);
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "RebindOnLoad();", true);
        
  
    }
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PartyName[] BindParty(string CompCode)
    {
        Staticcompcode = (CompCode == "" ? Staticcompcode : CompCode);
        DataTable dt = new DataTable();
        List<PartyName> details = new List<PartyName>();
        string str = "Sp_BindParty_ShipmentChallan '" + Staticcompcode + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            PartyName Party = new PartyName();
            Party.Id = dtrow["Id"].ToString();
            Party.Name = dtrow["Name"].ToString();
            details.Add(Party);
        }

        return details.ToArray();
    }
    public class PartyName
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    #endregion
    #region Bind Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ChallanNo[] BindChallanNo(string CompCode, string PartyId, string PoProcessType)
    {

        DataTable dt = new DataTable();
        List<ChallanNo> details = new List<ChallanNo>();
        Staticcompcode = (CompCode == "" ? Staticcompcode : CompCode);
        StaticProcesscode = (PoProcessType == "" ? StaticProcesscode : PoProcessType);
        string str = "SP_BindCh_OrdNo '" + Staticcompcode + "'," + PartyId + "," + StaticProcesscode + "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            ChallanNo ChOrdNo = new ChallanNo();
            ChOrdNo.ChordNo = dtrow["Ch_ORd_No"].ToString();

            details.Add(ChOrdNo);
        }

        return details.ToArray();
    }
    public class ChallanNo
    {
        public string ChordNo { get; set; }

    }
    #endregion
    protected void gv_ProdSizeEntry_PreRender(object sender, EventArgs e)
    {
        int totalCount = gv_ProdSizeEntry.MasterTableView.Items.Count;
        if (totalCount > 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(),
                                       "script",
                                       "setTimeout(RebindOnLoad, 1000);",
                                       true);

            ClientScript.RegisterStartupScript(this.GetType(),
                                    "script",
                                    "setTimeout(CalculateallfieldOFgrid, 1000);",
                                    true);
        }

    
    }
    protected void RCB_PONO_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindGridByPONo();
    }
}

