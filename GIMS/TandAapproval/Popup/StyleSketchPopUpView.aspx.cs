using Microsoft.ApplicationBlocks.Data;
//using SelectPdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_StyleSketchPopUpView : System.Web.UI.Page
{
  //  private bool startConversion = false;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            string RowID = Request.QueryString["RowID"].ToString();

            //string Buyer = Request.QueryString["Buyer"].ToString();
            //string Style = Request.QueryString["Style"].ToString();
            //string Key_Number = Request.QueryString["Key_Number"].ToString();
            //string Fabric = Request.QueryString["Fabric"].ToString();
            //string Print = Request.QueryString["Print"].ToString();
            //string Color = Request.QueryString["Color"].ToString();
            //string Quality = Request.QueryString["Quality"].ToString();
            //string ShippedStatus = Request.QueryString["Shipped"].ToString();
            //string Type = Request.QueryString["Type"].ToString();
            //string Premises = Request.QueryString["Premises"].ToString();
            //string DateFrom = Request.QueryString["DateFrom"].ToString();
            //string DateTo = Request.QueryString["DateTo"].ToString();
            //string PType = Request.QueryString["PType"].ToString();
            //string Process = Request.QueryString["Process"].ToString();
            //string Index = Request.QueryString["Index"].ToString();
            //string UOM = "0";
            //if (Request.QueryString["UOM"] != null)
            //    UOM = Request.QueryString["UOM"].ToString();

            //string Univalserach = Request.QueryString["Univalserach"].ToString();

            BindGrid_New(RowID);

            //string RowId = "";
            //string FilterID = "0";
            //if (Request.QueryString["FilterID"] != null)
            //{
            //    FilterID = Request.QueryString["FilterID"].ToString();
            //}

            //if (Request.QueryString["RowId"] == null)
            //{
            //    BindGrid(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, Univalserach, FilterID, UOM);
            //}
            //else
            //{
            //    RowId = Request.QueryString["RowId"].ToString();
            //    BindGridD(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, RowId, UOM, FilterID, Univalserach);
            //}
            
        }
    }

   // protected override void Render(HtmlTextWriter writer)
 //   {
        //if (startConversion)
        //{
        //    // get html of the page
        //    TextWriter myWriter = new StringWriter();
        //    HtmlTextWriter htmlWriter = new HtmlTextWriter(myWriter);
        //    base.Render(htmlWriter);

        //    // instantiate a html to pdf converter object
        //    HtmlToPdf converter = new HtmlToPdf();
        //    converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
        //    converter.Options.PdfPageSize = PdfPageSize.A4;            
        //    converter.Options.WebPageWidth = 700;

        //    // create a new pdf document converting the html string of the page
        //    PdfDocument doc = converter.ConvertHtmlString(
        //        myWriter.ToString(), Request.Url.AbsoluteUri);

        //    // save pdf document
        //    doc.Save(Response, false, "Sample.pdf");

        //    // close pdf document
        //    doc.Close();
        //}
        //else
        //{
        //    // render web page in browser
        //    base.Render(writer);
        //}
   // }


    public void BindGrid_New(string RowID)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {

            DataTable dt = new DataTable();

            str = "Sp_Cancelled_Style '" + RowID + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            
            dl_tvolunteer.DataSource = dt;
            dl_tvolunteer.DataBind();

        }
        catch { }

    }


    public void BindGrid(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality, string ShippedStatus, string Type, string Premises
        , string DateFrom, string DateTo, string PType, string Process, string Index, string Univalserach, string FilterID, string UOM)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {

            DataTable dt = new DataTable();

            str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) +
                "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" +
                Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "','','" + Univalserach + "','" + FilterID + "','" + UOM + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

            DataView dv = dt.AsDataView();

            string F_Qty = "", F_Date = "";
            if (Request.QueryString["F_Qty"] != null)
                F_Qty = Request.QueryString["F_Qty"].ToString();

            if (Request.QueryString["F_Date"] != null)
                F_Date = Request.QueryString["F_Date"].ToString();


            string filter = "1=1";
            if (F_Qty != "" && F_Qty != "0")
                filter += " and Act_LeftOver  " + F_Qty;
            if (F_Date != "")
                filter += " and LastShippedDt   " + F_Date.Replace("@", "#") + " ";

            if (Request.QueryString["BuyerShow"] != null)
            {
                if (Request.QueryString["BuyerShow"] == "1")
                {
                    filter += " and FABRIC <> 3 ";
                }
            }

            dv.RowFilter = filter;

            dl_tvolunteer.DataSource = dv.ToTable();
            dl_tvolunteer.DataBind();

        }
        catch { }

    }


    public void BindGridD(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality, string ShippedStatus, string Type, string Premises
        , string DateFrom, string DateTo, string PType, string Process, string Index, string RowId, string UOM, string FilterID, string Univalserach)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {
            DataTable dt = new DataTable();
            //  str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";

            str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + ","
                + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','"
                + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "','" + RowId + "','" + Univalserach + "'," + FilterID + "," + UOM + "";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

            DataView dv = dt.AsDataView();

            string F_Qty = "", F_Date = "";
            if (Request.QueryString["F_Qty"] != null)
                F_Qty = Request.QueryString["F_Qty"].ToString();

            if (Request.QueryString["F_Date"] != null)
                F_Date = Request.QueryString["F_Date"].ToString();


            string filter = "1=1";
            if (F_Qty != "" && F_Qty != "0")
                filter += " and Act_LeftOver  " + F_Qty;
            if (F_Date != "")
                filter += " and LastShippedDt   " + F_Date.Replace("@", "#") + " ";

            dv.RowFilter = filter;

            dl_tvolunteer.DataSource = dv.ToTable();
            dl_tvolunteer.DataBind();

            this.ClientScript.RegisterStartupScript(this.GetType(), "Print", "Print()", true);

          //  startConversion = true;

        }
        catch { }

    }

    private int rowcnt = 0;
    protected void dl_tvolunteer_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            rowcnt++;
            Literal ltrBreak = (Literal)e.Item.FindControl("ltrBreak");

            //if (rowcnt == 7 || rowcnt == 8 || rowcnt == 9)
            //{
            //    if (rowcnt==9)
            //    rowcnt = 0;
            //    ltrBreak.Text = "";
            //}
            //else
            //{
            //    ltrBreak.Text = "<br/>";
            //}
            // ltrBreak.Text = "<br/>";
        }
    }
}