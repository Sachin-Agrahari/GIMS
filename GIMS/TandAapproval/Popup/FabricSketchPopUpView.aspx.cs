using CommonLogic;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using Microsoft.ApplicationBlocks.Data;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.IO;

public partial class TandAapproval_Popup_FabricSketchPopUp : System.Web.UI.Page
{
    // private bool startConversion = false;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            string Buyer = Request.QueryString["Buyer"].ToString();
            string Style = Request.QueryString["Style"].ToString();
            string Key_Number = Request.QueryString["Key_Number"].ToString();
            string Fabric = Request.QueryString["Fabric"].ToString();
            string Print = Request.QueryString["Print"].ToString();
            string Color = Request.QueryString["Color"].ToString();
            string Quality = Request.QueryString["Quality"].ToString();
            string ShippedStatus = Request.QueryString["Shipped"].ToString();
            string Type = Request.QueryString["Type"].ToString();
            string Premises = Request.QueryString["Premises"].ToString();
            string DateFrom = Request.QueryString["DateFrom"].ToString();
            string DateTo = Request.QueryString["DateTo"].ToString();
            string PType = Request.QueryString["PType"].ToString();
            string Process = Request.QueryString["Process"].ToString();
            string Index = Request.QueryString["Index"].ToString();

            string ShowFillter = "1";
            if (Request.QueryString["ShowFillter"] != null)
                ShowFillter = Request.QueryString["ShowFillter"].ToString();

            //if (Request.QueryString["PremisesShow"] == null)
            //    PremisesShow = Request.QueryString["PremisesShow"].ToString();
            //if (Request.QueryString["LastShipDateShow"] == null)
            //    LastShipDateShow = Request.QueryString["LastShipDateShow"].ToString();
            //if (Request.QueryString["BOQtyShow"] == null)
            //    BOQtyShow = Request.QueryString["BOQtyShow"].ToString();
            //if (Request.QueryString["ShipQtyShow"] == null)
            //    ShipQtyShow = Request.QueryString["ShipQtyShow"].ToString();
            //if (Request.QueryString["ShipQtyShow"] == null)
            //    CancelledShow = Request.QueryString["ShipQtyShow"].ToString();



            //if (Session["LoginName"] == null)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired !');", true);
            //    return;
            //}

            string UOM = "0";
            if (Request.QueryString["UOM"] != null)
                UOM = Request.QueryString["UOM"].ToString();

            string Univalserach = Request.QueryString["Univalserach"].ToString();
            Univalserach = Univalserach == "2/60 2/40x40/73x64" ? "2/60+2/40x40/73x64" : Univalserach;

            string RowId = "", PDFType = "0";
            string FilterID = "0";
            if (Request.QueryString["FilterID"] != null)
            {
                FilterID = Request.QueryString["FilterID"].ToString();
            }

            if (Request.QueryString["PDFType"] != null)
            {
                PDFType = Request.QueryString["PDFType"].ToString();
            }

            string dirUrl = "ZIPFolder";
            string dirPath = Server.MapPath(dirUrl);

            try
            {
                if (Directory.Exists(dirPath))
                {
                    Directory.Delete(dirPath, true);
                }
            }
            catch
            {

            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + ShowFillter + "');", true);

            string BuyerGroup = "";
            if (Request.QueryString["BuyerGroup"] != null)
            {
                BuyerGroup = Request.QueryString["BuyerGroup"].ToString();
                BuyerGroup = BuyerGroup.Replace("*", "&");
            }

            if (Request.QueryString["RowId"] == null)
            {
                BindGrid(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, Univalserach, FilterID, UOM, BuyerGroup, PDFType);
            }
            else
            {
                RowId = Request.QueryString["RowId"].ToString();
                BindGridD(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, RowId, UOM, FilterID, Univalserach, BuyerGroup, PDFType);
            }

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

    public void BindGrid(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality, string ShippedStatus, string Type, string Premises
        , string DateFrom, string DateTo, string PType, string Process, string Index, string Univalserach, string FilterID, string UOM, string BuyerGroup, string PDFType)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;
        string Top = "0";

        try
        {

            DataTable dt = new DataTable();
            if (Request.QueryString["UOM"] == null)
                UOM = "0";
            else
                UOM = Request.QueryString["UOM"].ToString() == "undefined" ? "0" : Request.QueryString["UOM"].ToString();

            if (Request.QueryString["Top"] != null)
                Top = Request.QueryString["Top"].ToString();

            str = "OL_SpStockReportDetail  " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) +
                "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" +
                Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "','','" + Univalserach + "','" + FilterID + "','" + UOM + "','" + BuyerGroup + "'," + Top;
           // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];
             dt = SqlData.GetDataSet(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), str).Tables[2];
            // DataTable dt = dt1.AsEnumerable().Take(10).CopyToDataTable();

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

            if (Request.QueryString["PDFType"] != null)
            {
                PDFType = Request.QueryString["PDFType"].ToString();
            }

            //string dirUrl = "ZIPFolder/Download-" + Session["LoginName"].ToString() + DateTime.Now.ToString().Replace("/", "_").Replace(":", "_").Replace(" ", "_");
            string dirUrl = "ZIPFolder/Download-" + DateTime.Now.ToString("dd-MMM-yyyy").Replace("/", "_").Replace(":", "_").Replace(" ", "_");
            string dirPath = Server.MapPath(dirUrl);

            // Check for Directory, If not exist, then create it  
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            if (PDFType == "0")
            {

                dl_tvolunteer.DataSource = dv.ToTable();
                dl_tvolunteer.DataBind();

                //CreatePDF(dv.ToTable(), dirPath, "StockReport");

                //Response.ContentType = "Application/pdf";
                //Response.AppendHeader("Content-Disposition", "filename=StockReport.pdf");
                //Response.TransmitFile(dirPath + "\\StockReport.pdf");
                //Response.End();

            }
            else
            {
                var PDFName = "StockReport";
                if (Request.QueryString["PDFName"] != null)
                {
                    PDFName = Request.QueryString["PDFName"].ToString();
                }
                CreatePDF(dv.ToTable(), dirPath, PDFName);
            }

            //else
            //{
            //    DataTable dt_StockData = dv.ToTable();
            //    DataView dv_List = dt_StockData.AsDataView();
            //    if (PDFType == "1")
            //    {
            //        DataTable dt_FabricList = dv_List.ToTable(true, "FabricName");
            //        foreach (DataRow row in dt_FabricList.Rows)
            //        {
            //            DataView dt_FabricData = dt_StockData.AsDataView();
            //            dt_FabricData.RowFilter = " FabricName = '" + row["FabricName"].ToString() + "'";
            //            CreatePDF(dt_FabricData.ToTable(), dirPath, row["FabricName"].ToString());
            //        }
            //    }


            //    if (PDFType == "2")
            //    {
            //        DataTable dt_ProcessList = dv_List.ToTable(true, "Process");
            //        foreach (DataRow row in dt_ProcessList.Rows)
            //        {
            //            DataView dt_ProcessData = dt_StockData.AsDataView();
            //            dt_ProcessData.RowFilter = " Process = '" + row["Process"].ToString() + "'";
            //            CreatePDF(dt_ProcessData.ToTable(), dirPath, row["Process"].ToString());
            //        }
            //    }



            //    //string[] Filenames = Directory.GetFiles(dirPath);
            //    //using (ZipFile zip = new ZipFile())
            //    //{
            //    //    zip.AddFiles(Filenames, "Stock");//Zip file inside filename           
            //    //    zip.Save(Server.MapPath(dirUrl) + ".zip");//location and name for creating zip file  
            //    //}

            //    string sFileName = dirUrl + ".zip";

            //    string filePath = Server.MapPath(dirUrl) + ".zip";
            //    Response.Clear();
            //    Response.AppendHeader("content-disposition", "attachment; filename=" + sFileName);
            //    Response.ContentType = "application/octet-stream";
            //    Response.WriteFile(filePath);
            //    Response.Flush();
            //    Response.End();


            //}

        }
        catch (Exception e)
        {

            Console.Write(e.ToString());
        }

    }
    void CreatePDF(DataTable dt, string FolderPath, string FileName)
    {
        var inputFile = "\\Type";
        //inputFile = Server.MapPath("~/") + BuyerGroup + ".pdf";
        // inputFile = Server.MapPath("~/") + FolderName + "/" + FileName.Replace("/", "-") + ".pdf";
        inputFile = FolderPath + "/" + FileName.Replace("/", "-") + ".pdf";
        Document document = new Document(PageSize.A4, 10f, 10f, 10f, 10f);

        PdfPTable table = new PdfPTable(3);

        table.TotalWidth = 580f;
        table.LockedWidth = true;
        table.DefaultCell.Border = Rectangle.NO_BORDER;
        table.DefaultCell.Padding = 10;

        Font times = FontFactory.GetFont("Calibri", 9, Font.BOLD);
        table.DefaultCell.Phrase = new Phrase() { Font = times };

        foreach (DataRow row in dt.Rows)
        {
            PdfPTable nested = new PdfPTable(3);

            //PdfPCell C1 = new PdfPCell(new Paragraph(row["Premises"].ToString(), times));
            //C1.Border = Rectangle.NO_BORDER;
            ////  C1.UseVariableBorders = true;
            //C1.BorderWidthTop = 1f;
            //C1.BorderWidthLeft = 1f;
            //C1.BorderColorTop = new iTextSharp.text.BaseColor(4, 137, 177);
            //C1.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            //C1.PaddingTop = 5;
            //C1.PaddingBottom = 5;
            //C1.PaddingLeft = 10;
            //nested.AddCell(C1);
            //PdfPCell C2 = new PdfPCell(new Paragraph(row["Process"].ToString(), times));
            //C2.Border = Rectangle.NO_BORDER;
            //C2.BorderWidthTop = 1f;
            //C2.Colspan = 2;
            //C2.BorderColorTop = new iTextSharp.text.BaseColor(4, 137, 177);
            //C2.PaddingTop = 5;
            //C2.PaddingBottom = 5;
            //C2.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            //nested.AddCell(C2);

            Chunk glue = new Chunk(new VerticalPositionMark());
            Phrase p = new Phrase();
            p.Add(new Paragraph(row["Premises"].ToString(), times));
            p.Add(glue);
            p.Add(new Paragraph(row["Process"].ToString(), times));

            PdfPCell C1 = new PdfPCell(p);
            C1.Border = Rectangle.NO_BORDER;
            C1.Colspan = 3;
            C1.BorderWidthTop = 1f;
            C1.BorderWidthLeft = 1f;
            C1.BorderWidthRight = 1f;
            C1.BorderColorTop = new iTextSharp.text.BaseColor(4, 137, 177);
            C1.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C1.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C1.PaddingTop = 5;
            C1.PaddingBottom = 5;
            C1.PaddingLeft = 10;
            C1.PaddingRight = 10;
            nested.AddCell(C1);

            //PdfPCell C3 = new PdfPCell(new Paragraph(row["FileIndex"].ToString(), times));
            //C3.Border = Rectangle.NO_BORDER;
            //C3.BorderWidthTop = 1f;
            //C3.BorderWidthRight = 1f;
            //C3.BorderColorTop = new iTextSharp.text.BaseColor(4, 137, 177);
            //C3.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            //C3.PaddingTop = 5;
            //C3.PaddingBottom = 5;
            //C3.PaddingRight = 10;
            //C3.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            //nested.AddCell(C3);

            if (row["ImgID"].ToString() != "0")
            {
                var imagepath = "http://" + HttpContext.Current.Request.Url.Authority + "/Test/ImageHanderView.ashx?ImgID=" + row["ImgID"].ToString();
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagepath);
                img.ScaleAbsolute(140f, 125f); ;
                PdfPCell C4 = new PdfPCell(img);
                C4.Colspan = 3;
                C4.Border = Rectangle.NO_BORDER;
                C4.BorderWidthLeft = 1f;
                C4.BorderWidthRight = 1f;
                C4.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
                C4.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
                C4.PaddingLeft = 10;
                C4.PaddingRight = 5;
                C4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                nested.AddCell(C4);
            }
            else
            {
                PdfPCell C4 = new PdfPCell();
                C4.Colspan = 3;
                C4.Border = Rectangle.NO_BORDER;
                C4.BorderWidthLeft = 1f;
                C4.BorderWidthRight = 1f;
                C4.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
                C4.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
                C4.PaddingLeft = 10;
                C4.PaddingRight = 10;
                nested.AddCell(C4);
            }

            //   HTMLWorker htmlparser = new HTMLWorker(document);
            //   ,Act_Material,FabricName,PrintName,ColorName,ColorName

            Font Blue = FontFactory.GetFont("Calibri", 9, Font.BOLD, BaseColor.BLUE);
            Font RED = FontFactory.GetFont("Calibri", 9, Font.BOLD, BaseColor.RED);
            Font DARK_GRAY = FontFactory.GetFont("Calibri", 9, Font.BOLD, BaseColor.DARK_GRAY);

            Chunk c1 = new Chunk(row["FabricName"].ToString(), times);
            Chunk c2 = new Chunk(" " + row["PrintName"].ToString(), DARK_GRAY);
            Chunk c3 = new Chunk(" " + row["ColorName"].ToString(), Blue);
            Chunk c4 = new Chunk(" " + row["QUALITYName"].ToString(), RED);
            Phrase p2 = new Phrase();
            p2.Add(c1);
            p2.Add(c2);
            p2.Add(c3);
            p2.Add(c4);

            PdfPCell C5 = new PdfPCell(new Paragraph(p2));
            C5.Colspan = 3;
            C5.FixedHeight = 32f;
            C5.Border = Rectangle.NO_BORDER;
            C5.BorderWidthLeft = 1f;
            C5.BorderWidthRight = 1f;
            C5.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C5.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);// new iTextSharp.text.BaseColor(4, 137, 177);
            C5.PaddingLeft = 10;
            C5.PaddingRight = 10;
            nested.AddCell(C5);

            var strHead = " ";
            var strHead2 = " ";
            strHead = row["Buyername"].ToString();
            strHead2 = row["Style"].ToString();


            Phrase p3 = new Phrase();
            p3.Add(new Paragraph(strHead, times));
            p3.Add(glue);
            p3.Add(new Paragraph(strHead2, times));

            PdfPCell C6 = new PdfPCell(p3);
            C6.Border = Rectangle.NO_BORDER;
            C6.Colspan = 3;
            C6.BorderWidthLeft = 1f;
            C6.BorderWidthRight = 1f;
            C6.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C6.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C6.PaddingLeft = 10;
            C6.PaddingRight = 10;
            C6.PaddingTop = 1f;
            C6.PaddingBottom = 1f;
            nested.AddCell(C6);

            var LastShippedDt = row["LastShippedDt"].ToString();
            var FIRST_DELIVERY_DATE = row["FIRST_DELIVERY_DATE"].ToString();

            if (LastShippedDt != "" || FIRST_DELIVERY_DATE != "")
            {
                if (LastShippedDt != "")
                    strHead = "Last shipped Date : " + row["LastShippedDt"].ToString();
                else
                    strHead = "To be Shipped :" + row["FIRST_DELIVERY_DATE"].ToString();
            }

            C6 = new PdfPCell(new Paragraph(strHead, times));
            C6.Border = Rectangle.NO_BORDER;
            C6.Colspan = 3;
            C6.BorderWidthLeft = 1f;
            C6.BorderWidthRight = 1f;
            C6.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C6.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C6.PaddingLeft = 10;
            C6.PaddingRight = 10;
            nested.AddCell(C6);

            strHead = " "; strHead2 = " ";
            if (row["OrderQty"].ToString() != "" && row["OrderQty"].ToString() != "0")
            {
                strHead = "BO Qty: " + row["OrderQty"].ToString();
            }
            if (row["Shipped_Quantity"].ToString() != "" && row["Shipped_Quantity"].ToString() != "0")
            {
                strHead2 = "Ship.Qty: " + row["Shipped_Quantity"].ToString();
            }

            //PdfPCell C8 = new PdfPCell(new Paragraph(strHead, times));
            //C8.Colspan = 3;
            //C8.Border = Rectangle.NO_BORDER;
            //C8.BorderWidthLeft = 1f;
            //C8.BorderWidthRight = 1f;
            //C8.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            //C8.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            //C8.PaddingLeft = 10;
            //C8.PaddingRight = 10;
            //nested.AddCell(C8);

            p3 = new Phrase();
            p3.Add(new Paragraph(strHead, times));
            p3.Add(glue);
            p3.Add(new Paragraph(strHead2, times));

            PdfPCell C8 = new PdfPCell(p3);
            C8.Border = Rectangle.NO_BORDER;
            C8.Colspan = 3;
            C8.BorderWidthLeft = 1f;
            C8.BorderWidthRight = 1f;
            C8.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C8.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C8.PaddingLeft = 10;
            C8.PaddingRight = 10;
            nested.AddCell(C8);


            strHead = " "; strHead2 = " ";
            if (row["CancelledQty"].ToString() != "" && row["CancelledQty"].ToString() != "0")
            {
                strHead = "Cancelled: " + row["CancelledQty"].ToString();
            }

            PdfPCell C9 = new PdfPCell(new Paragraph(strHead, times));
            C9.Colspan = 3;
            C9.Border = Rectangle.NO_BORDER;
            C9.BorderWidthLeft = 1f;
            C9.BorderWidthRight = 1f;
            C9.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C9.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C9.PaddingLeft = 10;
            C9.PaddingRight = 10;
            nested.AddCell(C9);

            strHead = " "; strHead2 = " ";
            if (row["ShortShipped"].ToString() != "" && row["ShortShipped"].ToString() != "0")
            {
                if (int.Parse(row["ShortShipped"].ToString().Trim()) > 0)
                    strHead = "Short Ship: " + row["ShortShipped"].ToString();
                else
                    strHead2 = "Extra Ship: " + row["ShortShipped"].ToString();
            }

            Phrase p4 = new Phrase();
            p4.Add(new Paragraph(strHead, times));
            p4.Add(glue);
            p4.Add(new Paragraph(strHead2, times));

            PdfPCell C10 = new PdfPCell(p4);
            C10.Border = Rectangle.NO_BORDER;
            C10.Colspan = 3;
            C10.BorderWidthLeft = 1f;
            C10.BorderWidthRight = 1f;
            C10.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C10.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C10.PaddingLeft = 10;
            C10.PaddingRight = 10;
            nested.AddCell(C10);


            strHead = " "; strHead2 = " ";

            strHead = "Qty Available : " + row["Act_LeftOver"].ToString();
            if (row["Width"].ToString() != "0")
                strHead2 += "     W : " + row["Width"].ToString();


            Phrase p5 = new Phrase();
            p5.Add(new Paragraph(strHead, times));
            p5.Add(glue);
            p5.Add(new Paragraph(strHead2, times));

            PdfPCell C11 = new PdfPCell(p5);
            C11.Border = Rectangle.NO_BORDER;
            C11.Colspan = 3;
            C11.BorderWidthLeft = 1f;
            C11.BorderWidthRight = 1f;
            C11.BorderWidthBottom = 1f;
            C11.BorderColorBottom = new iTextSharp.text.BaseColor(4, 137, 177);
            C11.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            C11.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            C11.PaddingLeft = 10;
            C11.PaddingRight = 10;
            nested.AddCell(C11);

            //PdfPCell C11 = new PdfPCell(new Paragraph(strHead, times));
            //C11.Colspan = 3;
            //C11.Border = Rectangle.NO_BORDER;
            //C11.BorderWidthLeft = 1f;
            //C11.BorderWidthRight = 1f;
            //C11.BorderWidthBottom = 1f;
            //C11.BorderColorBottom = new iTextSharp.text.BaseColor(4, 137, 177);
            //C11.BorderColorLeft = new iTextSharp.text.BaseColor(4, 137, 177);
            //C11.BorderColorRight = new iTextSharp.text.BaseColor(4, 137, 177);
            //C11.PaddingLeft = 10;
            //C11.PaddingRight = 10;
            //nested.AddCell(C11);



            PdfPCell nesthousing = new PdfPCell(nested);
            // nesthousing.Padding = 10f;
            nesthousing.Border = Rectangle.NO_BORDER;
            nesthousing.FixedHeight = 270f;
            nesthousing.PaddingTop = 1f;
            nesthousing.PaddingBottom = 1f;
            nesthousing.PaddingLeft = 5;
            nesthousing.PaddingRight = 5;

            table.AddCell(nesthousing);
        }



        var rcnt = 3 - dt.Rows.Count % 3;

        if (rcnt != 3)
        {
            PdfPCell bottom = new PdfPCell(new Phrase(""));
            bottom.Colspan = rcnt;
            bottom.Border = Rectangle.NO_BORDER;
            table.AddCell(bottom);
        }


        PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(inputFile, FileMode.Create));

        writer.SetPdfVersion(PdfWriter.PDF_VERSION_1_5);
        writer.CompressionLevel = PdfStream.BEST_COMPRESSION;
        writer.SetFullCompression();

        document.Open();
        document.Add(table);

        //MemoryStream memStream = new MemoryStream();
        //PdfWriter writer = PdfWriter.GetInstance(document, memStream);
        //byte[] byteDoc = memStream.GetBuffer();
        //Response.ClearContent();
        //Response.ClearHeaders();
        //Response.ContentType = "application/pdf";
        //Response.BinaryWrite(byteDoc.ToArray());
        //Response.Flush();

        document.Close();

    }
    public void BindGridD(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality, string ShippedStatus, string Type, string Premises
            , string DateFrom, string DateTo, string PType, string Process, string Index, string RowId, string UOM, string FilterID, string Univalserach, string BuyerGroup, string PDFType)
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

            UOM = Request.QueryString["UOM"].ToString() == "undefined" ? "0" : Request.QueryString["UOM"].ToString();

            str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + ","
                + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','"
                + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "','" + RowId + "','" + Univalserach + "'," + FilterID
                + "," + UOM + ",'" + BuyerGroup + "'";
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
    public void Page_Preinit(object sender, EventArgs e)
    {

    }
}