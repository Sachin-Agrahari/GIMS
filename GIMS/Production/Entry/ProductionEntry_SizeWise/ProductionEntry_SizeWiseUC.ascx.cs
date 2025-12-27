using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Text.RegularExpressions;

public partial class Production_Controls_SizeWiseEntryProd : System.Web.UI.UserControl
{
    int Permission = 1;
    CommanClass commn = new CommanClass();
    GGWebService WService = new GGWebService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                //string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and PageText = 'ACTUAL v/s PLANNED'";
                //string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');
                if (Request.QueryString["Check"] == null)
                {
                    DataTable dt = new DataTable();
                    dt = WService.GetPermissions("SEWING RECEIVE", Session["LoginName"].ToString());

                    DataView Dv = dt.DefaultView;

                    Dv.RowFilter = " PermissionName = 'View' ";
                    if (Dv.Count != 0)
                        btn_Save.Visible = false;

                    //else if (ret_str.Contains("View"))
                    //    btn_Save.Visible = false;
                    //else
                    //    btn_Save.Visible = false;
                }
                lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
                lbl_Hourno.Text = "H" + Request.QueryString["Hour"].ToString();
            }
            catch
            {
            }
        }
    }

    public void Bind()
    {
        DataTable dtt = new DataTable();
        //string[] styleIDs = Request.QueryString["Styles"].ToString().Trim().Split(',');
        //string[] PrintIDs = Request.QueryString["Print"].ToString().Trim().Split(',');
        //string[] ColorIDs = Request.QueryString["Color"].ToString().Trim().Split(',');
        //string[] StylesPrintColor = Request.QueryString["StylesPrintColor"].ToString().Trim().Split(',');
        //string DeptId = Request.QueryString["DeptId"].ToString();

        //try
        //{
        //    string tempstyle = string.Empty;
        //    for (int i = 0; i < styleIDs.Length; i++)
        //    {
        //        if (tempstyle != StylesPrintColor[i].ToString())
        //        {
        //            tempstyle = StylesPrintColor[i].ToString();
        //            DataTable dt = BindGrid(styleIDs[i].ToString(), ColorIDs[i].ToString(), PrintIDs[i].ToString(), DeptId);
        //            if (i == 0)
        //                dtt = dt;
        //            else
        //                dtt.Merge(dt);
        //        }
        //    }
        //}
        //catch
        //{
        //}

        string styleID = Request.QueryString["Styles"].ToString().Trim();
        string PrintIDs = Request.QueryString["Print"].ToString().Trim();
        string ColorIDs = Request.QueryString["Color"].ToString().Trim();
        string StylesPrintColor = Request.QueryString["StylesPrintColor"].ToString().Trim();
        string DeptId = Request.QueryString["DeptId"].ToString();
        string PONUMBER = Request.QueryString["PONUMBER"].ToString().Trim();
        string Key_Number = Request.QueryString["Key_Number"].ToString().Trim();
        string Country = Request.QueryString["Country"].ToString();
        string Desc = Request.QueryString["Desc"].ToString();
        string Party = Request.QueryString["Party"].ToString();

        DataTable dt = BindGrid(styleID, ColorIDs, PrintIDs, DeptId, Party, PONUMBER, Desc, Country, Key_Number);

        if (dt.Rows.Count > 0)
        {
            ViewState["dt"] = dt;
            HKey_Number.Value = dt.Rows[0]["KeyNo"].ToString();
        }

        gv_ProdHourEntry.DataSource = dt;
        gv_ProdHourEntry.DataBind();

    }

    public DataTable BindGrid(string styleid, string clr, string prnt, string DeptId, string Party, string PoNumber, string Desc, string CountryID, string KeyNumber)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[16];

            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString().Trim();

            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString().Trim();

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
            paramsToStore[2].Value = DeptId;// "5";

            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);            
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString().Trim();

            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString().Trim();

            paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);            
            paramsToStore[5].Value = styleid;

            paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);            
            paramsToStore[6].Value = prnt;

            paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);            
            paramsToStore[7].Value = clr;

            paramsToStore[8] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
            paramsToStore[8].Size = 500;
            paramsToStore[8].Value = Session["CookieConnection"].ToString().Trim();

            paramsToStore[9] = new SqlParameter("@DeptId", SqlDbType.NVarChar);
            paramsToStore[9].Value = DeptId;

            string embType = "";
            if (Request.QueryString["EmbType"] != null)
                embType = Request.QueryString["EmbType"].ToString();

            paramsToStore[10] = new SqlParameter("@EmbType", SqlDbType.NVarChar);
            paramsToStore[10].Value = embType;

            paramsToStore[11] = new SqlParameter("@Party", SqlDbType.NVarChar);
            paramsToStore[11].Value = Party;

            paramsToStore[12] = new SqlParameter("@PoNumber", SqlDbType.NVarChar);
            paramsToStore[12].Value = PoNumber;
            
            paramsToStore[13] = new SqlParameter("@Desc", SqlDbType.NVarChar);
            paramsToStore[13].Value = Desc ;
            
            paramsToStore[14] = new SqlParameter("@CountryID  ", SqlDbType.NVarChar);
            paramsToStore[14].Value = CountryID ;
            
            paramsToStore[15] = new SqlParameter("@KeyNumber", SqlDbType.NVarChar);
            paramsToStore[15].Value = KeyNumber;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, 
                    "sp_SelectHourWiseProdWithSize", paramsToStore).Tables[0];

        }
        catch
        {
        }
        return dt;
    }


    protected void gv_ProdHourEntry_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridHeaderItem)
            {
                DataTable dt = new DataTable();
                string str = "Select * from SIZE_MA where id =(Select min(SIZE_TYPE) from STYLE_SIZE_DELIVERY  SSD inner Join Export_Order_Detail EOD ";
                str += " on SSD.EDP_NUMBER = EOD.EDP_NUMBER where SSD.KEY_NUMBER ='" + HKey_Number.Value + "'  and EOD.STYLE  in (Select item from dbo.Split('" + Request.QueryString["Styles"].ToString().Trim() + "',',')))";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                Label LblHeadS1 = (Label)e.Item.FindControl("LblHeadS1");
                Label LblHeadS2 = (Label)e.Item.FindControl("LblHeadS2");
                Label LblHeadS3 = (Label)e.Item.FindControl("LblHeadS3");
                Label LblHeadS4 = (Label)e.Item.FindControl("LblHeadS4");
                Label LblHeadS5 = (Label)e.Item.FindControl("LblHeadS5");
                Label LblHeadS6 = (Label)e.Item.FindControl("LblHeadS6");
                Label LblHeadS7 = (Label)e.Item.FindControl("LblHeadS7");
                Label LblHeadS8 = (Label)e.Item.FindControl("LblHeadS8");
                Label LblHeadS9 = (Label)e.Item.FindControl("LblHeadS9");
                Label LblHeadS10 = (Label)e.Item.FindControl("LblHeadS10");
                Label LblHeadS11 = (Label)e.Item.FindControl("LblHeadS11");
                Label LblHeadS12 = (Label)e.Item.FindControl("LblHeadS12");
                Label LblHeadS13 = (Label)e.Item.FindControl("LblHeadS13");
                Label LblHeadS14 = (Label)e.Item.FindControl("LblHeadS14");
                Label LblHeadS15 = (Label)e.Item.FindControl("LblHeadS15");
                LblHeadS1.Text = dt.Rows[0]["S1"].ToString();
                LblHeadS2.Text = dt.Rows[0]["S2"].ToString();
                LblHeadS3.Text = dt.Rows[0]["S3"].ToString();
                LblHeadS4.Text = dt.Rows[0]["S4"].ToString();
                LblHeadS5.Text = dt.Rows[0]["S5"].ToString();
                LblHeadS6.Text = dt.Rows[0]["S6"].ToString();
                LblHeadS7.Text = dt.Rows[0]["S7"].ToString();
                LblHeadS8.Text = dt.Rows[0]["S8"].ToString();
                LblHeadS9.Text = dt.Rows[0]["S9"].ToString();
                LblHeadS10.Text = dt.Rows[0]["S10"].ToString();
                LblHeadS11.Text = dt.Rows[0]["S11"].ToString();
                LblHeadS12.Text = dt.Rows[0]["S12"].ToString();
                LblHeadS13.Text = dt.Rows[0]["S13"].ToString();
                LblHeadS14.Text = dt.Rows[0]["S14"].ToString();
                LblHeadS15.Text = dt.Rows[0]["S15"].ToString();

            }

            if (e.Item is GridDataItem)
            {
                int i = e.Item.ItemIndex;


                TextBox txt_CurrentQty1 = ((TextBox)e.Item.FindControl("txt_CurrentQty1"));
                TextBox txt_CurrentQty2 = ((TextBox)e.Item.FindControl("txt_CurrentQty2"));
                TextBox txt_CurrentQty3 = ((TextBox)e.Item.FindControl("txt_CurrentQty3"));
                TextBox txt_CurrentQty4 = ((TextBox)e.Item.FindControl("txt_CurrentQty4"));
                TextBox txt_CurrentQty5 = ((TextBox)e.Item.FindControl("txt_CurrentQty5"));
                TextBox txt_CurrentQty6 = ((TextBox)e.Item.FindControl("txt_CurrentQty6"));
                TextBox txt_CurrentQty7 = ((TextBox)e.Item.FindControl("txt_CurrentQty7"));
                TextBox txt_CurrentQty8 = ((TextBox)e.Item.FindControl("txt_CurrentQty8"));
                TextBox txt_CurrentQty9 = ((TextBox)e.Item.FindControl("txt_CurrentQty9"));
                TextBox txt_CurrentQty10 = ((TextBox)e.Item.FindControl("txt_CurrentQty10"));
                TextBox txt_CurrentQty11 = ((TextBox)e.Item.FindControl("txt_CurrentQty11"));
                TextBox txt_CurrentQty12 = ((TextBox)e.Item.FindControl("txt_CurrentQty12"));
                TextBox txt_CurrentQty13 = ((TextBox)e.Item.FindControl("txt_CurrentQty13"));
                TextBox txt_CurrentQty14 = ((TextBox)e.Item.FindControl("txt_CurrentQty14"));
                TextBox txt_CurrentQty15 = ((TextBox)e.Item.FindControl("txt_CurrentQty15"));

                Label lbl_S1 = ((Label)e.Item.FindControl("lbl_S1"));
                Label lbl_S2 = ((Label)e.Item.FindControl("lbl_S2"));
                Label lbl_S3 = ((Label)e.Item.FindControl("lbl_S3"));
                Label lbl_S4 = ((Label)e.Item.FindControl("lbl_S4"));
                Label lbl_S5 = ((Label)e.Item.FindControl("lbl_S5"));
                Label lbl_S6 = ((Label)e.Item.FindControl("lbl_S6"));
                Label lbl_S7 = ((Label)e.Item.FindControl("lbl_S7"));
                Label lbl_S8 = ((Label)e.Item.FindControl("lbl_S8"));
                Label lbl_S9 = ((Label)e.Item.FindControl("lbl_S9"));
                Label lbl_S10 = ((Label)e.Item.FindControl("lbl_S10"));
                Label lbl_S11 = ((Label)e.Item.FindControl("lbl_S11"));
                Label lbl_S12 = ((Label)e.Item.FindControl("lbl_S12"));
                Label lbl_S13 = ((Label)e.Item.FindControl("lbl_S13"));
                Label lbl_S14 = ((Label)e.Item.FindControl("lbl_S14"));
                Label lbl_S15 = ((Label)e.Item.FindControl("lbl_S15"));


                Label lbl_BalCurrent = ((Label)e.Item.FindControl("lbl_BalCurrent"));
                lbl_BalCurrent.Text = (Convert.ToInt32(txt_CurrentQty1.Text) + Convert.ToInt32(txt_CurrentQty2.Text) + Convert.ToInt32(txt_CurrentQty3.Text) + Convert.ToInt32(txt_CurrentQty4.Text) + Convert.ToInt32(txt_CurrentQty5.Text) + Convert.ToInt32(txt_CurrentQty6.Text) + Convert.ToInt32(txt_CurrentQty7.Text) + Convert.ToInt32(txt_CurrentQty8.Text) + Convert.ToInt32(txt_CurrentQty9.Text) + Convert.ToInt32(txt_CurrentQty10.Text) + Convert.ToInt32(txt_CurrentQty11.Text) + Convert.ToInt32(txt_CurrentQty12.Text) + Convert.ToInt32(txt_CurrentQty13.Text) + Convert.ToInt32(txt_CurrentQty14.Text) + Convert.ToInt32(txt_CurrentQty15.Text)).ToString();
                Label lbl_BalTotal = ((Label)e.Item.FindControl("lbl_BalTotal"));
                lbl_BalTotal.Text = (Convert.ToInt32(lbl_S1.Text) + Convert.ToInt32(lbl_S2.Text) + Convert.ToInt32(lbl_S3.Text) + Convert.ToInt32(lbl_S4.Text) + Convert.ToInt32(lbl_S5.Text) + Convert.ToInt32(lbl_S6.Text) + Convert.ToInt32(lbl_S7.Text) + Convert.ToInt32(lbl_S8.Text) + Convert.ToInt32(lbl_S9.Text) + Convert.ToInt32(lbl_S10.Text) + Convert.ToInt32(lbl_S11.Text) + Convert.ToInt32(lbl_S12.Text) + Convert.ToInt32(lbl_S13.Text) + Convert.ToInt32(lbl_S14.Text) + Convert.ToInt32(lbl_S15.Text)).ToString();

                if (txt_CurrentQty1.Text != "0")
                    txt_CurrentQty1.CssClass = "textbox2";
                else
                    txt_CurrentQty1.CssClass = "textbox";

                if (txt_CurrentQty2.Text != "0")
                    txt_CurrentQty2.CssClass = "textbox2";
                else
                    txt_CurrentQty2.CssClass = "textbox";

                if (txt_CurrentQty3.Text != "0")
                    txt_CurrentQty3.CssClass = "textbox2";
                else
                    txt_CurrentQty3.CssClass = "textbox";

                if (txt_CurrentQty4.Text != "0")
                    txt_CurrentQty4.CssClass = "textbox2";
                else
                    txt_CurrentQty4.CssClass = "textbox";

                if (txt_CurrentQty5.Text != "0")
                    txt_CurrentQty5.CssClass = "textbox2";
                else
                    txt_CurrentQty5.CssClass = "textbox";

                if (txt_CurrentQty6.Text != "0")
                    txt_CurrentQty6.CssClass = "textbox2";
                else
                    txt_CurrentQty6.CssClass = "textbox";

                if (txt_CurrentQty7.Text != "0")
                    txt_CurrentQty7.CssClass = "textbox2";
                else
                    txt_CurrentQty7.CssClass = "textbox";

                if (txt_CurrentQty8.Text != "0")
                    txt_CurrentQty8.CssClass = "textbox2";
                else
                    txt_CurrentQty8.CssClass = "textbox";

                if (txt_CurrentQty9.Text != "0")
                    txt_CurrentQty9.CssClass = "textbox2";
                else
                    txt_CurrentQty9.CssClass = "textbox";

                if (txt_CurrentQty10.Text != "0")
                    txt_CurrentQty10.CssClass = "textbox2";
                else
                    txt_CurrentQty10.CssClass = "textbox";

                if (txt_CurrentQty11.Text != "0")
                    txt_CurrentQty11.CssClass = "textbox2";
                else
                    txt_CurrentQty11.CssClass = "textbox";

                if (txt_CurrentQty12.Text != "0")
                    txt_CurrentQty12.CssClass = "textbox2";
                else
                    txt_CurrentQty12.CssClass = "textbox";

                if (txt_CurrentQty13.Text != "0")
                    txt_CurrentQty13.CssClass = "textbox2";
                else
                    txt_CurrentQty13.CssClass = "textbox";

                if (txt_CurrentQty14.Text != "0")
                    txt_CurrentQty14.CssClass = "textbox2";
                else
                    txt_CurrentQty14.CssClass = "textbox";

                if (txt_CurrentQty15.Text != "0")
                    txt_CurrentQty15.CssClass = "textbox2";
                else
                    txt_CurrentQty15.CssClass = "textbox";
            }
        }
        catch
        {
        }
    }

    public void Insert()
    {
        string DeptId = Request.QueryString["DeptId"].ToString();
        string Desc = Request.QueryString["Desc"].ToString();
        int ret = 0;
        // string[] Ponumber = Request.QueryString["PONUMBER"].ToString().Trim().Split(',');
        try
        {
            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                Label lbl_CountryID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_CountryID");
                Label lbl_Desc = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Desc");
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");
                HiddenField hidPoNUmber = (HiddenField)gv_ProdHourEntry.Items[i].FindControl("hidPoNUmber");
                HiddenField hidParty = (HiddenField)gv_ProdHourEntry.Items[i].FindControl("hidParty");

                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[32];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = lbl_OrderNo.Text;
                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = lbl_StyleID.Text;
                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = lbl_ColorID.Text;
                    paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[3].Value = txt_CurrentQty1.Text;
                    paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[4].Value = txt_CurrentQty2.Text;
                    paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[5].Value = txt_CurrentQty3.Text;
                    paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[6].Value = txt_CurrentQty4.Text;
                    paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[7].Value = txt_CurrentQty5.Text;
                    paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[8].Value = txt_CurrentQty6.Text;
                    paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[9].Value = txt_CurrentQty7.Text;
                    paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[10].Value = txt_CurrentQty8.Text;
                    paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[11].Value = txt_CurrentQty9.Text;
                    paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[12].Value = txt_CurrentQty10.Text;
                    paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[13].Value = txt_CurrentQty11.Text;
                    paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[14].Value = txt_CurrentQty12.Text;
                    paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[15].Value = txt_CurrentQty13.Text;
                    paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[16].Value = txt_CurrentQty14.Text;
                    paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[17].Value = txt_CurrentQty15.Text;

                    paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[18].Size = 50;
                    paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();
                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();
                    paramsToStore[20] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 10;
                    paramsToStore[20].Value = Request.QueryString["LineNO"].ToString().Trim();
                    paramsToStore[21] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[21].Value = Request.QueryString["Hour"].ToString().Trim();
                    paramsToStore[22] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[22].Size = 50;
                    paramsToStore[22].Value = Session["LoginName"].ToString();
                    paramsToStore[23] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[23].Size = 50;
                    paramsToStore[23].Value = commn.GetComputer_LanIP();
                    paramsToStore[24] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[24].Value = lbl_PrintID.Text;

                    paramsToStore[25] = new SqlParameter("@ponumber", SqlDbType.VarChar);
                    paramsToStore[25].Value = hidPoNUmber.Value;
                    paramsToStore[26] = new SqlParameter("@party", SqlDbType.VarChar);
                    paramsToStore[26].Value = hidParty.Value;
                    paramsToStore[27] = new SqlParameter("@DeptId", SqlDbType.VarChar);
                    paramsToStore[27].Value = DeptId;

                    paramsToStore[28] = new SqlParameter("@Desc", SqlDbType.VarChar);
                    paramsToStore[28].Value = lbl_Desc.Text;

                    paramsToStore[29] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    paramsToStore[29].Value = HKey_Number.Value;

                    string EmbType = "";
                    if (Request.QueryString["EmbType"] == null)
                        EmbType = Request.QueryString["EmbType"].ToString();

                    paramsToStore[30] = new SqlParameter("@EmbType", SqlDbType.VarChar);
                    paramsToStore[30].Value = EmbType;

                    paramsToStore[31] = new SqlParameter("@Country", SqlDbType.VarChar);
                    paramsToStore[31].Value = lbl_CountryID.Text;

                    int ret2 = 0;
                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size", paramsToStore);
                    ret = ret + ret2;
                }

            }
        }
        catch
        {

        }

        if (ret != 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
            Bind();
            //ScriptManager.RegisterStartupScript(this,GetType(),"close", "<script language=javascript>window.opener.location.reload(true);self.close();</script>",true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
        }

    }

    public void Delete()
    {
        int ret = 0;
        try
        {
            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");


                //if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                //{
                SqlParameter[] paramsToStore = new SqlParameter[25];

                paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                paramsToStore[0].Size = 200;
                paramsToStore[0].Value = lbl_OrderNo.Text;
                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[1].Size = 200;
                paramsToStore[1].Value = lbl_StyleID.Text;
                paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                paramsToStore[2].Value = lbl_ColorID.Text;
                paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                paramsToStore[3].Value = txt_CurrentQty1.Text;
                paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                paramsToStore[4].Value = txt_CurrentQty2.Text;
                paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                paramsToStore[5].Value = txt_CurrentQty3.Text;
                paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                paramsToStore[6].Value = txt_CurrentQty4.Text;
                paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                paramsToStore[7].Value = txt_CurrentQty5.Text;
                paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                paramsToStore[8].Value = txt_CurrentQty6.Text;
                paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                paramsToStore[9].Value = txt_CurrentQty7.Text;
                paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                paramsToStore[10].Value = txt_CurrentQty8.Text;
                paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                paramsToStore[11].Value = txt_CurrentQty9.Text;
                paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                paramsToStore[12].Value = txt_CurrentQty10.Text;
                paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                paramsToStore[13].Value = txt_CurrentQty11.Text;
                paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                paramsToStore[14].Value = txt_CurrentQty12.Text;
                paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                paramsToStore[15].Value = txt_CurrentQty13.Text;
                paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                paramsToStore[16].Value = txt_CurrentQty14.Text;
                paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                paramsToStore[17].Value = txt_CurrentQty15.Text;

                paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                paramsToStore[18].Size = 50;
                paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();
                paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[19].Size = 50;
                paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();
                paramsToStore[20] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                paramsToStore[20].Size = 10;
                paramsToStore[20].Value = Request.QueryString["LineNO"].ToString().Trim();
                paramsToStore[21] = new SqlParameter("Hour_No", SqlDbType.Int);
                paramsToStore[21].Value = Request.QueryString["Hour"].ToString().Trim();

                paramsToStore[22] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                paramsToStore[22].Size = 50;
                paramsToStore[22].Value = Session["LoginName"].ToString();
                paramsToStore[23] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                paramsToStore[23].Size = 50;
                paramsToStore[23].Value = "192.168.85.32.41";
                paramsToStore[24] = new SqlParameter("@PrintID", SqlDbType.Int);
                paramsToStore[24].Value = lbl_PrintID.Text;
                
                int ret2 = 0;
                ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_DeleteHourWiseProd_Size", paramsToStore);

                ret = ret + ret2;
                // }

            }
        }
        catch
        {

        }

        if (ret != 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
            Bind();
            //ScriptManager.RegisterStartupScript(this,GetType(),"close", "<script language=javascript>window.opener.location.reload(true);self.close();</script>",true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
        }

    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        if (CheckGridIfBlank(gv_ProdHourEntry) == true)
            Insert();

        ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
    }
    bool CheckGridIfBlank(RadGrid grdGrid)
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
                if ((Convert.ToInt32(lbl_S1.Text) >= Convert.ToInt32((txt_CurrentQty1.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty1.Text))) && (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty2.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty2.Text))) && (Convert.ToInt32(lbl_S3.Text) >= Convert.ToInt32((txt_CurrentQty3.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty3.Text))) && (Convert.ToInt32(lbl_S4.Text) >= Convert.ToInt32((txt_CurrentQty4.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty4.Text))) && (Convert.ToInt32(lbl_S5.Text) >= Convert.ToInt32((txt_CurrentQty5.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty5.Text))) && (Convert.ToInt32(lbl_S6.Text) >= Convert.ToInt32((txt_CurrentQty6.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty6.Text))) && (Convert.ToInt32(lbl_S7.Text) >= Convert.ToInt32((txt_CurrentQty7.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty7.Text))) && (Convert.ToInt32(lbl_S8.Text) >= Convert.ToInt32((txt_CurrentQty8.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty8.Text))) && (Convert.ToInt32(lbl_S9.Text) >= Convert.ToInt32((txt_CurrentQty9.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty9.Text))) && (Convert.ToInt32(lbl_S10.Text) >= Convert.ToInt32((txt_CurrentQty10.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty10.Text))) && (Convert.ToInt32(lbl_S11.Text) >= Convert.ToInt32((txt_CurrentQty11.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty11.Text))) && (Convert.ToInt32(lbl_S12.Text) >= Convert.ToInt32((txt_CurrentQty12.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty12.Text))) && (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty13.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty13.Text))) && (Convert.ToInt32(lbl_S14.Text) >= Convert.ToInt32((txt_CurrentQty14.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty14.Text))) && (Convert.ToInt32(lbl_S15.Text) >= Convert.ToInt32((txt_CurrentQty15.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty15.Text))))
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

    protected void btn_Delete_Click(object sender, EventArgs e)
    {
        Delete();
    }

    protected void gv_ProdHourEntry_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            txt_CurrentQty1.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            txt_CurrentQty3.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            txt_CurrentQty4.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            txt_CurrentQty5.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            txt_CurrentQty6.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            txt_CurrentQty7.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            txt_CurrentQty8.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            txt_CurrentQty9.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            txt_CurrentQty10.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            txt_CurrentQty11.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            txt_CurrentQty12.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            txt_CurrentQty13.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            txt_CurrentQty14.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            txt_CurrentQty15.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");


        }
    }
}