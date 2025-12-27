//using iTextSharp.text;
//using iTextSharp.text.html.simpleparser;
//using iTextSharp.text.pdf;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_StyleSketchPopUp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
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
            //string FilterID = Request.QueryString["FilterID"].ToString();
            //string F_Qty = Request.QueryString["F_Qty"].ToString();
            //string F_Date = Request.QueryString["F_Date"].ToString();
            //string Univalserach = Request.QueryString["Univalserach"].ToString();
            //string UOM = "0";
            //if (Request.QueryString["UOM"] != null)
            //    UOM = Request.QueryString["UOM"].ToString();

            //if (UOM == "undefined")
            //    UOM = "0";


            string str = "";
            str = "  Select '- Select -' DataValue,0 DataID ";
            str += "  Union ";
            str += " Select Fabric,FabricID from CancelledSwatch where [Balance QTY#] is not null  and ISNULL([Fabric],'') <>''  Group by Fabric,FabricID Order by  1 ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddlFabric.DataSource = dt;
            ddlFabric.DataBind();
            ddlFabric.DataTextField = "DataValue";
            ddlFabric.DataValueField = "DataID";
            ddlFabric.DataBind();


            //str = " Select [Print],isnull(PrintID,0) PrintID from CancelledSwatch where [Balance QTY#] is not null Group by [Print],isnull(PrintID,0) Order by  [Print]";
            str = "  Select '- Select -' DataValue,0 DataID ";
            str += "  Union ";
            str += " Select [Print],isnull(PrintID,0) PrintID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Print],'') <>''  Group by [Print],isnull(PrintID,0) Order by  1 ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddlPrint.DataSource = dt;
            ddlPrint.DataBind();
            ddlPrint.DataTextField = "DataValue";
            ddlPrint.DataValueField = "DataID";
            ddlPrint.DataBind();

            str = "  Select '- Select -' DataValue,0 DataID ";
            str += "  Union ";
            str += " Select Colour,ColourID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Colour],'') <>''  Group by Colour,ColourID Order by  1 ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddlColour.DataSource = dt;
            ddlColour.DataBind();
            ddlColour.DataTextField = "DataValue";
            ddlColour.DataValueField = "DataID";
            ddlColour.DataBind();

            str = "  Select '- Select -' DataValue,0 DataID ";
            str += "  Union ";
            str += " Select Quality,QualityID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Quality],'') <>''  Group by Quality,QualityID Order by  1 ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddlQuality.DataSource = dt;
            ddlQuality.DataBind();
            ddlQuality.DataTextField = "DataValue";
            ddlQuality.DataValueField = "DataID";
            ddlQuality.DataBind();

            BindGrid();
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Premises + "','" + DateFrom + "','" + DateTo + "','" + Type + "','" + ShippedStatus + "','" + Univalserach + "');", true);
        }
        //   BtnView.Attributes.Add("onclick", "return false;");
    }

    public void BindGrid()
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {

            DataTable dt = new DataTable();
            str = "select  [StyleNo],Fabric+ ' ' + isnull([Print,'') + ' ' + isnull(Colour,'') + ' ' + Quality Material,Max(id) ImgID from CancelledSwatch Group by  [StyleNo],Fabric+ ' ' + isnull([Print],'') + ' ' + isnull(Colour,'') + ' ' + Quality ";

            str = " select  [StyleNo],Fabric+ ' ' + isnull([Print],'') + ' ' + isnull(Colour,'') + ' ' + Quality Material,isnull(I.id,0) ImgID ";
            str += "         from CancelledSwatch C ";
            str += "         Left Join ol_StyleMaterialImage I on C.[Key#] = I.Key_Number and C.FabricID = I.MatID and C.PrintID = I.PrintID ";
            str += "             and C.ColourID = I.ColorID and C.QualityID = I.QualityID ";
            str += "     Group by  [StyleNo],Fabric+ ' ' + isnull([Print],'') + ' ' + isnull(Colour,'') + ' ' + Quality,I.id ";


            str = "  select  top 10  C.Key# KeyNo ,[StyleNo],Fabric+ ' ' + isnull([Print],'') + ' ' + isnull(Colour,'') + ' ' + Quality Material,isnull(I.id,0) ImgID  ";
            str += "  	,C.FabricId FABRIC,C.PrintID [print],C.ColourID Colour,C.QualityID Quality,'' Process,0 RowId, 0 Import ";
            str += "  	from CancelledSwatch C ";
            str += "  	Left Join ol_StyleMaterialImage I on C.[Key#] = I.Key_Number and C.FabricID = I.MatID and C.PrintID = I.PrintID ";
            str += "  		and C.ColourID = I.ColorID and C.QualityID = I.QualityID ";
            str += "  Group by   C.Key# ,[StyleNo],Fabric+ ' ' + isnull([Print],'') + ' ' + isnull(Colour,'') + ' ' + Quality,I.id ";
            str += "  ,C.FabricId ,C.PrintID,C.ColourID ,C.QualityID ";

            str = " Sp_Cancelled_Style ''," + ddlFabric.SelectedValue + "," + ddlPrint.SelectedValue + "," + ddlColour.SelectedValue + "," + ddlQuality.SelectedValue + "";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            dl_tvolunteer.DataSource = dt;
            dl_tvolunteer.DataBind();

        }
        catch { }

    }



    protected void img1_Click(object sender, ImageClickEventArgs e)
    {

    }
    #region Bind BindStock_tooltip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport_hover[] BindStock_tooltip1(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CStockReport_hover> details = new List<CStockReport_hover>();
        string str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";

        ///  string str = "OL_SpStockReportDetail 0,0,'',2020,0,27712,8157,'5',1,'RCMAN25','26-Apr-2016','11-May-2016','1','DYED'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport_hover StockDet = new CStockReport_hover();
            StockDet.ImgID = dtrow["ImgID"].ToString();
            StockDet.STYLE = dtrow["STYLE"].ToString();
            StockDet.Key_Number = dtrow["Key_Number"].ToString();
            StockDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();
            StockDet.Width = dtrow["width"].ToString();
            StockDet.StyleId = dtrow["StyleId"].ToString();
            StockDet.BuyerName = dtrow["BuyerName"].ToString();
            StockDet.BuyerID = dtrow["BuyerID"].ToString();

            StockDet.Import = dtrow["Import"].ToString();
            StockDet.UOM = dtrow["UOM"].ToString();
            StockDet.UNITIS = dtrow["Units"].ToString();
            StockDet.Premises = dtrow["PREMISES"].ToString();
            StockDet.Fabric = dtrow["Fabric"].ToString();
            StockDet.Print = dtrow["Print"].ToString();
            StockDet.Colour = dtrow["Colour"].ToString();
            StockDet.Quality = dtrow["Quality"].ToString();
            StockDet.Process = dtrow["Process"].ToString();
            details.Add(StockDet);
        }
        return details.ToArray();
    }
    public class CStockReport_hover
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }

    }
    #endregion
    protected void dl_tvolunteer_ItemCreated(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item | e.Item.ItemType == ListItemType.AlternatingItem)
        {
            //  ImageButton img1 = (ImageButton)e.Item.FindControl("img1");

            HiddenField HFabricId = (HiddenField)e.Item.FindControl("HFabricId");
            HiddenField HPrintId = (HiddenField)e.Item.FindControl("HPrintId");
            HiddenField HColourId = (HiddenField)e.Item.FindControl("HColourId");
            HiddenField HQualityId = (HiddenField)e.Item.FindControl("HQualityId");
            HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");

            //  img1.Attributes.Add("onmouseover", "BindStock_tooltip(this,'" + HFabricId.Value + "','" + HPrintId.Value + "','" + HColourId.Value + "','" + HQualityId.Value + "','" + HProcess.Value + "')");

        }
    }
    protected void dl_tvolunteer_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item | e.Item.ItemType == ListItemType.AlternatingItem)
        {
            // ImageButton img1 = (ImageButton)e.Item.FindControl("img1");

            //HiddenField HFabricId = (HiddenField)e.Item.FindControl("HFabricId");
            //HiddenField HPrintId = (HiddenField)e.Item.FindControl("HPrintId");
            //HiddenField HColourId = (HiddenField)e.Item.FindControl("HColourId");
            //HiddenField HQualityId = (HiddenField)e.Item.FindControl("HQualityId");
            //HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");

            HiddenField HImage = (HiddenField)e.Item.FindControl("HImage");
            FileUpload FileUpload1 = (FileUpload)e.Item.FindControl("FileUpload1");

            FileUpload1.Attributes.Add("onchange", "CallServer('" + e.Item.ItemIndex + "')");
            // HiddenField HMainImg = (HiddenField)e.Item.FindControl("HMainImg");
            FileUpload1.Visible = false;




            if (HImage.Value != "0")
            {

                // img1.Attributes.Add("onclick", "BindStock_tooltip(this,'" + HFabricId.Value + "','" + HPrintId.Value + "','" + HColourId.Value + "','" + HQualityId.Value + "','" + HProcess.Value + "','" + 0 + "',event)");
                FileUpload1.Visible = false;
            }
            else
            {
                // if (Session["LoginName"] != null)
                //   FileUpload1.Visible = true;
                // else
                // {
                //  img1.AlternateText = "Image Not Found";
                //    FileUpload1.Visible = false;
                //  }

            }

            if (Request.QueryString["UploadImg"] != null)
                FileUpload1.Visible = true;

        }
    }
    #region Bind Bale Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBaleDetail[] BindBaleDetail(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CBaleDetail> details = new List<CBaleDetail>();
        string str = "OL_SpStockReportBaleDetail 0,0,'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CBaleDetail BaleDet = new CBaleDetail();
            BaleDet.ImgID = dtrow["ImgID"].ToString();
            BaleDet.STYLE = dtrow["STYLE"].ToString();
            BaleDet.Key_Number = dtrow["Key_Number"].ToString();
            BaleDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            BaleDet.RackNo = dtrow["RackNo"].ToString();
            BaleDet.BinNo = dtrow["BinNo"].ToString();
            BaleDet.Width = dtrow["width"].ToString();
            BaleDet.StyleId = dtrow["StyleId"].ToString();
            BaleDet.BuyerName = dtrow["BuyerName"].ToString();
            BaleDet.BuyerID = dtrow["BuyerID"].ToString();

            BaleDet.Import = dtrow["Import"].ToString();
            BaleDet.UOM = dtrow["UOM"].ToString();
            BaleDet.UNITIS = dtrow["Units"].ToString();
            BaleDet.Premises = dtrow["PREMISES"].ToString();
            BaleDet.GRN_No = dtrow["GRN_No"].ToString();
            BaleDet.Bale_No = dtrow["Bale_No"].ToString();

            details.Add(BaleDet);
        }
        return details.ToArray();
    }
    public class CBaleDetail
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string GRN_No { get; set; }
        public string Bale_No { get; set; }

    }
    #endregion

    protected void BtnExcel_Click(object sender, EventArgs e)
    {



        string url = "";
        url = "../../Test/StyleReportExcel.aspx?Buyer=" + Request.QueryString["Buyer"].ToString() + "&Style=" + Request.QueryString["Style"].ToString()
               + "&Key_Number=" + Request.QueryString["Key_Number"].ToString() + "&Fabric=" + Request.QueryString["Fabric"].ToString() + "&Print=" + Request.QueryString["Print"].ToString()
             + "&Color=" + Request.QueryString["Color"].ToString() + "&Quality=" + Request.QueryString["Quality"].ToString() + "";
        url += "&ShippedStatus=" + Request.QueryString["Shipped"].ToString() + "&Type=" + Request.QueryString["Type"].ToString() + "&Premises=" + Request.QueryString["Premises"].ToString()
            + "&DateFrom=" + Request.QueryString["DateFrom"].ToString() + "&DateTo=" + Request.QueryString["DateTo"].ToString() + "&PType=" + Request.QueryString["PType"].ToString()
            + "&Process=" + Request.QueryString["Process"].ToString() + "&Content=" + Request.QueryString["Univalserach"].ToString()
            + "&withimg=0&F_Qty=" + Request.QueryString["F_Qty"].ToString() + "&F_Date=" + Request.QueryString["F_Date"].ToString() + "&UOM=" + Request.QueryString["UOM"].ToString();
        string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }

    //public void CreatePDFFromHTMLFile(string HtmlStream, string FileName)
    //  {
    //      try
    //      {
    //          object TargetFile = FileName;
    //          string ModifiedFileName = string.Empty;
    //          string FinalFileName = string.Empty;


    //          GeneratePDF.HtmlToPdfBuilder builder = new GeneratePDF.HtmlToPdfBuilder(iTextSharp.text.PageSize.A4);
    //          GeneratePDF.HtmlPdfPage first = builder.AddPage();
    //          first.AppendHtml(HtmlStream);
    //          byte[] file = builder.RenderPdf();
    //          File.WriteAllBytes(TargetFile.ToString(), file);

    //          iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(TargetFile.ToString());
    //          ModifiedFileName = TargetFile.ToString();
    //          ModifiedFileName = ModifiedFileName.Insert(ModifiedFileName.Length - 4, "1");

    //          iTextSharp.text.pdf.PdfEncryptor.Encrypt(reader, new FileStream(ModifiedFileName, FileMode.Append), iTextSharp.text.pdf.PdfWriter.STRENGTH128BITS, "", "", iTextSharp.text.pdf.PdfWriter.AllowPrinting);
    //          reader.Close();
    //          if (File.Exists(TargetFile.ToString()))
    //              File.Delete(TargetFile.ToString());
    //          FinalFileName = ModifiedFileName.Remove(ModifiedFileName.Length - 5, 1);
    //          File.Copy(ModifiedFileName, FinalFileName);
    //          if (File.Exists(ModifiedFileName))
    //              File.Delete(ModifiedFileName);

    //      }
    //      catch (Exception ex)
    //      {
    //          throw ex;
    //      }
    //  }


    protected void BtnView_Click(object sender, EventArgs e)
    {
        lblRowId.Text = "";
        string url = "";
        //   string FID = Request.QueryString["FilterID"].ToString();
        foreach (DataListItem item in dl_tvolunteer.Items)
        {
            if (((CheckBox)(item.FindControl("Chk"))).Checked == true)
            {
                HiddenField HRowId = (HiddenField)item.FindControl("HRowId");
                lblRowId.Text += "," + HRowId.Value;
            }
        }
        // var UOM = Request.QueryString["UOM"].ToString() == "undefined" ? "0" : Request.QueryString["UOM"].ToString();

        url = "/TandAapproval/Popup/StyleSketchPopUpView.aspx?RowID=" + lblRowId.Text;

        string s = "window.open('../.." + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

        //if (FID == "1")
        //{
        //    url = "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=" + Request.QueryString["Buyer"].ToString() + "&Style=" + Request.QueryString["Style"].ToString() + "&Key_Number=" + Request.QueryString["Key_Number"].ToString() + "&Fabric=" + Request.QueryString["Fabric"].ToString() + "&Print=" + Request.QueryString["Print"].ToString()
        //       + "&Color=" + Request.QueryString["Color"].ToString() + "&Quality=" + Request.QueryString["Quality"].ToString() + "&Index=" + Request.QueryString["Index"].ToString() + "";
        //    url += "&Shipped=" + Request.QueryString["Shipped"].ToString() + "&Type=" + Request.QueryString["Type"].ToString() + "&Premises=" + Request.QueryString["Premises"].ToString()
        //        + "&DateFrom=" + Request.QueryString["DateFrom"].ToString() + "&DateTo=" + Request.QueryString["DateTo"].ToString() + "&PType=" + Request.QueryString["PType"].ToString()
        //        + "&Process=" + Request.QueryString["Process"].ToString() + "&RowId=" + lblRowId.Text + "&UOM=" + UOM + "&Univalserach=" + Request.QueryString["Univalserach"].ToString();

        //    string s = "window.open('../.." + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //    ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

        //}
        //else
        //{
        //    url = "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=0&Style=0&Key_Number=" + Request.QueryString["Key_Number"].ToString() + "&Fabric=0&Print=0&Color=0&Quality=0";
        //    url += "&Shipped=" + Request.QueryString["Shipped"].ToString() + "&Type=" + Request.QueryString["Type"].ToString() + "&Premises=" + Request.QueryString["Premises"].ToString()
        //        + "&DateFrom=" + Request.QueryString["DateFrom"].ToString() + "&DateTo=" + Request.QueryString["DateTo"].ToString() + "&PType=" + Request.QueryString["PType"].ToString()
        //        + "&Process=" + Request.QueryString["Process"].ToString() + "&Index=" + Request.QueryString["Index"].ToString() + "&RowId=" + lblRowId.Text + "&UOM=" + UOM + "&Univalserach=" + Request.QueryString["Univalserach"].ToString();

        //    string s = "window.open('../.." + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //    ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

        //}
        //url = "http://" + HttpContext.Current.Request.Url.Authority + url;
        //WebClient client = new WebClient();

        //var sb = client.DownloadString(url);

        //Guid newID = Guid.NewGuid();
        //StringReader sr = new StringReader(Request.Form[hfdContent.UniqueID]);
        //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
        //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        //pdfDoc.Open();
        //XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);

        //StringReader sr = new StringReader(sb.ToString());
        //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
        //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        //using (MemoryStream memoryStream = new MemoryStream())
        //{
        //    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
        //    pdfDoc.Open();

        //    htmlparser.Parse(sr);
        //    pdfDoc.Close();

        //    byte[] bytes = memoryStream.ToArray();
        //    memoryStream.Close();
        //}  

        //pdfDoc.Close();
        //Response.ContentType = "application/pdf";
        //Response.AddHeader("content-disposition", "attachment;filename=" + newID + "HTML.pdf");
        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Response.Write(pdfDoc);
        //Response.End();

        //if (buffer != null)
        //{
        //    HttpContext.Current.Response.ContentType = "application/pdf";
        //    HttpContext.Current.Response.AddHeader("content-length", buffer.Length.ToString());
        //    HttpContext.Current.Response.BinaryWrite(buffer);
        //    // HttpContext.Current.Response.End();  
        //    HttpContext.Current.ApplicationInstance.CompleteRequest();
        //}

        //string pdf_page_size = "A4";
        //PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize),
        //    pdf_page_size, true);

        //string pdf_orientation = "Portrait";
        //PdfPageOrientation pdfOrientation =
        //    (PdfPageOrientation)Enum.Parse(typeof(PdfPageOrientation),
        //    pdf_orientation, true);

        //int webPageWidth = 700;

        //int webPageHeight = 0;

        //// instantiate a html to pdf converter object
        //HtmlToPdf converter = new HtmlToPdf();

        //converter.Options.MarginLeft = 10;
        //converter.Options.MarginRight = 10;
        //converter.Options.MarginTop = 30;
        //converter.Options.MarginBottom = 30;

        //// set converter options
        //converter.Options.PdfPageSize = pageSize;
        //converter.Options.PdfPageOrientation = pdfOrientation;
        //converter.Options.WebPageWidth = webPageWidth;
        //converter.Options.WebPageHeight = webPageHeight;


        //string htmlCode = client.DownloadString(url);

        //// create a new pdf document converting an url
        //PdfDocument doc = converter.ConvertHtmlString(htmlCode);
        //doc.Save(Response, false, "Sample.pdf");

    }


    protected void BtnSaveImage_Click(object sender, EventArgs e)
    {

        string NewFileName = string.Empty;

        string virtualFolder = "~//Attachment//";
        string physicalFolder = Server.MapPath(virtualFolder);


        //DataListItem gvitem = (DataListItem)((Button)sender).Parent.Parent;

        Button btn = (Button)sender;
        DataListItem gvitem = (DataListItem)btn.NamingContainer;

        HiddenField hdMaterialID = (HiddenField)gvitem.FindControl("HFabricId");
        //string hdMType = "F";
        HiddenField hdPrintID = (HiddenField)gvitem.FindControl("HPrintId");
        HiddenField hdColorID = (HiddenField)gvitem.FindControl("HColourId");
        HiddenField hdHKeyNo = (HiddenField)gvitem.FindControl("HKeyNo");
        //string hdAccType = "0";
        //string hdSize = "0";
        //string HUnitID = "0";
        //string lblPURUOM2 = "0";
        HiddenField hdProcess = (HiddenField)gvitem.FindControl("HProcess");
        HiddenField HImgID = (HiddenField)gvitem.FindControl("HImage");

        HiddenField hdQuaityID = (HiddenField)gvitem.FindControl("HQualityId");
        HiddenField HImport = (HiddenField)gvitem.FindControl("HImport");

        HiddenField HAliasImg = (HiddenField)gvitem.FindControl("HAliasImg");
        HiddenField HID = (HiddenField)gvitem.FindControl("HID");

        FileUpload FileUpload1 = (FileUpload)gvitem.FindControl("FileUpload1");
        int length = 0;
        string extension = System.IO.Path.GetExtension(FileUpload1.FileName);
        // || extension.Trim() != ".bmp"
        if (extension.Trim().ToUpper() != ".JPG" && extension.Trim().ToUpper() != ".PNG" && extension.Trim().ToUpper() != ".BMP")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Only JPG & PNG & BMP')", true);

        }
        else
        {
            int count = 0;
            if (FileUpload1.HasFile)
            {
                //getting length of uploaded file
                length = FileUpload1.PostedFile.ContentLength;

                FileUpload1.SaveAs(Server.MapPath("~/Swatch//" + HAliasImg.Value + extension));

                string str2 = " update CancelledSwatch Set URL='" + HAliasImg.Value  + extension + "' where id =" + HID.Value + " ";
                count = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2);

            }
            //byte[] imgbyte = new byte[length];
            ////store the currently selected file in memeory
            //HttpPostedFile img = FileUpload1.PostedFile;
            ////set the binary data
            //img.InputStream.Read(imgbyte, 0, length);


            //System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
            //System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
            //System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
            //System.IO.MemoryStream myResult = new System.IO.MemoryStream();
            //newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
            //imgbyte = myResult.ToArray();

            //var KeyNumber = hdHKeyNo.Value;
            //string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            //SqlConnection connection = new SqlConnection(strcon);
            //connection.Open();
            //SqlCommand cmd = new SqlCommand("SP_ol_StyleMaterialImage", connection);
            //cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@Key_Number", KeyNumber);
            //cmd.Parameters.AddWithValue("@hdMType", hdMType);
            //cmd.Parameters.AddWithValue("@hdMaterialID", hdMaterialID.Value);
            //cmd.Parameters.AddWithValue("@hdPrintID", hdPrintID.Value);
            //cmd.Parameters.AddWithValue("@hdColorID", hdColorID.Value);
            //cmd.Parameters.AddWithValue("@hdAccType", hdAccType);
            //cmd.Parameters.AddWithValue("@hdSize", hdSize);
            //cmd.Parameters.AddWithValue("@lblPURUOM2", HUnitID);
            //cmd.Parameters.AddWithValue("@hdProcess", hdProcess.Value);
            //cmd.Parameters.AddWithValue("@LoginName", Session["LoginName"].ToString());
            //cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("dd-MMM-yyyy"));
            //cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
            //cmd.Parameters.AddWithValue("@QuaityID", hdQuaityID.Value);
            //cmd.Parameters.AddWithValue("@ID", (HImgID.Value == "" ? "0" : HImgID.Value));
            //cmd.Parameters.AddWithValue("@Import", HImport.Value);

            //int count = cmd.ExecuteNonQuery();
            //connection.Close();
            if (count == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Upload Successfully')", true);
                // BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
                BindGrid();
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Try Again')", true);
            }
        }

    }


    protected void btnGetdata_Click(object sender, EventArgs e)
    {
        BindGrid();

    }
    protected void ddlFabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        string str = "  Select '- Select -' DataValue,0 DataID ";
        str += "  Union ";
        str += " Select Quality,QualityID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Quality],'') <>'' and FabricID = " + ddlFabric.SelectedValue + "  Group by Quality,QualityID Order by  1 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ddlQuality.DataSource = dt;
        ddlQuality.DataBind();
        ddlQuality.DataTextField = "DataValue";
        ddlQuality.DataValueField = "DataID";
        ddlQuality.DataBind();


        str = "  Select '- Select -' DataValue,0 DataID ";
        str += "  Union ";
        str += " Select [Print],isnull(PrintID,0) PrintID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Print],'') <>''  and FabricID = " + ddlFabric.SelectedValue + "   Group by [Print],isnull(PrintID,0) Order by  1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ddlPrint.DataSource = dt;
        ddlPrint.DataBind();
        ddlPrint.DataTextField = "DataValue";
        ddlPrint.DataValueField = "DataID";
        ddlPrint.DataBind();

        str = "  Select '- Select -' DataValue,0 DataID ";
        str += "  Union ";
        str += " Select Colour,ColourID from CancelledSwatch where [Balance QTY#] is not null and ISNULL([Colour],'') <>''  and FabricID = " + ddlFabric.SelectedValue + "   Group by Colour,ColourID Order by  1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ddlColour.DataSource = dt;
        ddlColour.DataBind();
        ddlColour.DataTextField = "DataValue";
        ddlColour.DataValueField = "DataID";
        ddlColour.DataBind();

    }
}