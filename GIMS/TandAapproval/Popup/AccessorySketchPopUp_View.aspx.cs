using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_AccessorySketchPopUp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            string Buyer = string.Empty;
            string Style = string.Empty;
            string Key_Number = string.Empty;
            string AccId = string.Empty;
            string TypeId = string.Empty;
            string SizeId = string.Empty;
            string ColourId = string.Empty;
            string ShippedStatus = string.Empty;
            string Type = string.Empty;
            string Premises = string.Empty;
            string DateFrom = string.Empty;
            string DateTo = string.Empty;
            string PType = string.Empty;
            string Index = string.Empty;
            string Process = string.Empty;
            string FilterID = string.Empty;
            string F_Qty = string.Empty;
            string F_Date = string.Empty;

            Buyer = Request.QueryString["Buyer"].ToString();
            Style = Request.QueryString["Style"].ToString();
            Key_Number = "";//Request.QueryString["Key_Number"].ToString();
            AccId = Request.QueryString["AccId"].ToString();
            TypeId = Request.QueryString["TypeId"].ToString();
            SizeId = Request.QueryString["SizeId"].ToString();
            ColourId = Request.QueryString["ColourId"].ToString();
            ShippedStatus = Request.QueryString["Shipped"].ToString();
            Type = Request.QueryString["Type"].ToString();
            Premises = Request.QueryString["Premises"].ToString();
            DateFrom = Request.QueryString["DateFrom"].ToString();
            DateTo = Request.QueryString["DateTo"].ToString();
            PType = Request.QueryString["PType"].ToString();
            Process = "";//Request.QueryString["Process"].ToString();
            Index = Request.QueryString["Index"].ToString();
            FilterID = Request.QueryString["FilterID"].ToString();
            F_Qty = Request.QueryString["F_Qty"].ToString();
            F_Date = Request.QueryString["F_Date"].ToString();

            BindGrid(Buyer, Style, Key_Number, AccId, TypeId, SizeId, ColourId, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, FilterID);
        }
    }

    public void BindGrid(string Buyer, string Style, string Key_Number, string AccId, string TypeId, string SizeId, string ColourId, string ShippedStatus, string Type, string Premises, string DateFrom, string DateTo, string PType, string Process, string Index, string FilterID)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {


            DataTable dt = new DataTable();

            str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "',"
              + (AccId == "" ? "0" : AccId) + "," + (TypeId == "" ? "0" : TypeId) + "," + (SizeId == "" ? "0" : SizeId) + "," + (ColourId == "" ? "0" : ColourId) + ",'"
              + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "','" + FilterID + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

            dl_tvolunteer.DataSource = dt;
            dl_tvolunteer.DataBind();

        }
        catch { }

    }

}