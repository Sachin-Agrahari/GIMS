using iTextSharp.text;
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
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Entry_Defect_AND_Solution_Mail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = "";
        if (Request.QueryString["DDate"] != null)
        {
            BindReport(Request.QueryString["DDate"].ToString());
        }
        if (Request.QueryString["Auto"] != null)
        {
            BindReportNew(Request.QueryString["FileName"].ToString());
        }

    }

    public void BindReportNew(string FileName)
    {
        var inputFile = "\\Type";
        var ReportType = "";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        var TableName = "Ol_Defect_and_Solution";
        var Path = "DefectSolution";
        if (ReportType == "M")
        {
            Path = "DefectSolutionGIMS";
            inputFile = Server.MapPath("~/GIMS_DOCUMENTS/DefectSolutionGIMS/") + FileName + ".pdf";
            TableName = "Ol_Defect_and_Solution_Main";
        }
        else
        {
            Path = "DefectSolution";
            TableName = "Ol_Defect_and_Solution";
            inputFile = Server.MapPath("~/GIMS_DOCUMENTS/DefectSolutionPDF/") + FileName + ".pdf";
        }


        PdfPTable table = new PdfPTable(7);

        table.TotalWidth = 780f;
        table.LockedWidth = true;
        //  table.DefaultCell.Border = Rectangle.NO_BORDER;
        //  table.DefaultCell.Padding = 10;

        Font times = FontFactory.GetFont("Calibri", 9, Font.NORMAL);
        table.DefaultCell.Phrase = new Phrase() { Font = times };

        DataTable dt = new DataTable();
        string str = "Select D.id,Convert(varchar,DDate,106) DDate1 ,P.N_CompCode,DType,LTrim(Upper(Style)) Style,Ltrim(Upper(Problem)) Problem,Ltrim(Upper(Solution)) Solution,Url_1,Url_2,Url_3,Url_4,Left(Convert(varchar(50),Entrydt,113),17) DateTime,EnteredBy from " + TableName + " D ";
        str += " Left Join PREMISES P on D.Compcode = P.CompCode  where isnull(MailFlag,'') =''  and Convert(Date,Entrydt,106) = '" + FileName + "' ";        
        string Compcode = "0";
        if (Compcode != "0")
            str += "   and  D.Compcode ='" + Compcode + "'  ";
        str += "  Order by DDate,P.N_CompCode ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        table.SetWidths(new float[7] { 1, 1.5F, 3, 3, 3, 3, 4 });

        table.HeaderRows = 1;

        Font FontHeader = FontFactory.GetFont("Calibri", 9, Font.BOLD, BaseColor.BLACK);
        table.SpacingBefore = 10;

        PdfPCell H1 = new PdfPCell(new Phrase("SL.NO", FontHeader));
        H1.BackgroundColor = BaseColor.GRAY;
        H1.PaddingLeft = 5;
        table.AddCell(H1);

        PdfPCell H2 = new PdfPCell(new Phrase("PREMISES", FontHeader));
        H2.BackgroundColor = BaseColor.GRAY;
        H2.PaddingLeft = 5;
        H2.PaddingRight = 5;
        table.AddCell(H2);

        PdfPCell H3 = new PdfPCell(new Phrase("PROBLEM", FontHeader));
        H3.BackgroundColor = BaseColor.GRAY;
        H3.PaddingLeft = 5;
        H3.PaddingRight = 5;
        table.AddCell(H3);

        PdfPCell H4 = new PdfPCell(new Phrase("SKETCH", FontHeader));
        H4.BackgroundColor = BaseColor.GRAY;
        H4.Colspan = 3;
        H4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
        H4.PaddingLeft = 10;
        H4.PaddingRight = 10;
        table.AddCell(H4);

        PdfPCell H5 = new PdfPCell(new Phrase("SOLUTION", FontHeader));
        H5.BackgroundColor = BaseColor.GRAY;
        H5.PaddingLeft = 5;
        H5.PaddingRight = 5;
        table.AddCell(H5);

        if (dt.Rows.Count == 0)
        {

            PdfPCell NoRecord = new PdfPCell(new Phrase("No Entry", FontHeader));
            NoRecord.BackgroundColor = BaseColor.GRAY;
            NoRecord.Colspan = 7;
            NoRecord.PaddingLeft = 10;
            NoRecord.PaddingRight = 10;
            table.AddCell(NoRecord);

        }

        var EntDate = "";
        int rowCount = 1;

        foreach (DataRow dtrow in dt.Rows)
        {

            if (EntDate != dtrow["DDate1"].ToString())
            {
                PdfPCell CellDate = new PdfPCell(new Phrase("  Date : " + dtrow["DDate1"].ToString(), FontHeader));
                CellDate.Colspan = 7;
                CellDate.PaddingLeft = 10;
                CellDate.PaddingRight = 10;
                table.AddCell(CellDate);

                rowCount = 1;
                EntDate = dtrow["DDate1"].ToString();
            }

            PdfPCell Row1 = new PdfPCell(new Phrase(rowCount.ToString(), times));
            Row1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            Row1.PaddingLeft = 5;
            Row1.PaddingRight = 5;
            table.AddCell(Row1);

            rowCount++;

            Phrase p = new Phrase();
            if (ReportType == "M")
                p.Add(new Paragraph(dtrow["N_CompCode"].ToString() + "\n\n" + dtrow["DType"].ToString() + "\n\n" + dtrow["EnteredBy"].ToString() + "\n\n" + dtrow["Style"].ToString() + "\n\n" + dtrow["DateTime"].ToString(), times));
            else
                p.Add(new Paragraph(dtrow["N_CompCode"].ToString() + "\n\n" + dtrow["DType"].ToString() + "\n\n" + dtrow["Style"].ToString() + "\n\n" + dtrow["DateTime"].ToString(), times));
            //p.Add(new Paragraph(dtrow["DType"].ToString(), times));
            //p.Add(new Paragraph(dtrow["Style"].ToString(), times));
            //p.Add(new Paragraph(dtrow["DateTime"].ToString(), times));
            PdfPCell Row2 = new PdfPCell(p);
            Row2.PaddingLeft = 5;
            Row2.PaddingRight = 5;
            table.AddCell(Row2);


            PdfPCell Row3 = new PdfPCell(new Phrase(dtrow["Problem"].ToString().Replace("<BR/>", "\n"), times));
            Row3.PaddingLeft = 5;
            Row3.PaddingRight = 5;
            table.AddCell(Row3);

            if (dtrow["Url_1"].ToString() != "" && !dtrow["Url_1"].ToString().ToUpper().Contains(".PDF") && !dtrow["Url_1"].ToString().ToUpper().Contains(".XLS") 
                && !dtrow["Url_1"].ToString().ToUpper().Contains(".XLSX") && !dtrow["Url_1"].ToString().ToUpper().Contains(".PPT") && !dtrow["Url_1"].ToString().ToUpper().Contains(".PPTX"))
            {
                //HttpContext.Current.Request.Url.Authority
                var imagepath = "http://192.168.41.4:89/GIMS_DOCUMENTS/"+ Path + "/" + dtrow["Url_1"].ToString();
                // iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(imagepath);

                var webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(imagepath);
                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imageBytes);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(600, 600, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.
                byte[] img = myResult.ToArray();

                iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(img);

                //   img.ScaleToFit(120f, 110f);// = 110f;
                PdfPCell Row4 = new PdfPCell(imgURL, true);
                Row4.PaddingLeft = 5;
                Row4.PaddingTop = 5;
                Row4.PaddingBottom = 5;
                Row4.PaddingRight = 5;
                Row4.FixedHeight = 100f;
                table.AddCell(Row4);

                myResult.Dispose();
                newImage.Dispose();
                fullsizeImage.Dispose();
                myMemStream.Dispose();

            }
            else
            {
                PdfPCell Row4 = new PdfPCell();

                table.AddCell(Row4);
            }

            if (dtrow["Url_2"].ToString() != "" && !dtrow["Url_2"].ToString().ToUpper().Contains(".PDF") && !dtrow["Url_2"].ToString().ToUpper().Contains(".XLS")
                && !dtrow["Url_2"].ToString().ToUpper().Contains(".XLSX") && !dtrow["Url_2"].ToString().ToUpper().Contains(".PPT") && !dtrow["Url_2"].ToString().ToUpper().Contains(".PPTX"))
            {
                var imagepath = "http://192.168.41.4:89/GIMS_DOCUMENTS/"+ Path + "/" + dtrow["Url_2"].ToString();
                // iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(imagepath);

                var webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(imagepath);
                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imageBytes);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(600, 600, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.
                byte[] img = myResult.ToArray();

                iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(img);

                //   img.ScaleToFit(120f, 110f);// = 110f;
                PdfPCell Row5 = new PdfPCell(imgURL, true);
                Row5.PaddingLeft = 5;
                Row5.PaddingTop = 5;
                Row5.PaddingBottom = 5;
                Row5.PaddingRight = 5;
                Row5.FixedHeight = 100f;
                table.AddCell(Row5);

                myResult.Dispose();
                newImage.Dispose();
                fullsizeImage.Dispose();
                myMemStream.Dispose();

            }
            else
            {
                PdfPCell Row4 = new PdfPCell();

                table.AddCell(Row4);
            }

            if (dtrow["Url_3"].ToString() != "")
            {
                var imagepath = "http://192.168.41.4:89/GIMS_DOCUMENTS/"+ Path + "/" + dtrow["Url_3"].ToString();
                // iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(imagepath);

                var webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(imagepath);
                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imageBytes);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(600, 600, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.
                byte[] img = myResult.ToArray();

                iTextSharp.text.Image imgURL = iTextSharp.text.Image.GetInstance(img);

                //   img.ScaleToFit(120f, 110f);// = 110f;
                PdfPCell Row6 = new PdfPCell(imgURL, true);
                Row6.PaddingLeft = 5;
                Row6.PaddingTop = 5;
                Row6.PaddingBottom = 5;
                Row6.PaddingRight = 5;
                Row6.FixedHeight = 100f;
                table.AddCell(Row6);

                myResult.Dispose();
                newImage.Dispose();
                fullsizeImage.Dispose();
                myMemStream.Dispose();

            }
            else
            {
                PdfPCell Row6 = new PdfPCell();

                table.AddCell(Row6);
            }


            //PdfPCell Row5 = new PdfPCell(new Phrase(""));
            //table.AddCell(Row5);

            //PdfPCell Row6 = new PdfPCell(new Phrase(""));
            //table.AddCell(Row6);

            //if (dtrow["Url_2"].ToString() != "")
            //{
            //    var imagepath = "http://" + HttpContext.Current.Request.Url.Authority + "/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_2"].ToString();
            //    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagepath);
            //    img.ScaleAbsolute(120f, 110f);
            //    PdfPCell Row5 = new PdfPCell(img);
            //    table.AddCell(Row5);
            //}
            //else
            //{
            //    PdfPCell Row5 = new PdfPCell();
            //    table.AddCell(Row5);
            //}


            //if (dtrow["Url_3"].ToString() != "")
            //{
            //    var imagepath = "http://" + HttpContext.Current.Request.Url.Authority + "/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_3"].ToString();
            //    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagepath);
            //    img.ScaleAbsolute(120f, 110f);
            //    PdfPCell Row6 = new PdfPCell(img);
            //    table.AddCell(Row6);
            //}
            //else
            //{
            //    PdfPCell Row6 = new PdfPCell();
            //    table.AddCell(Row6);
            //}

            PdfPCell Row7 = new PdfPCell(new Phrase(dtrow["Solution"].ToString().Replace("<BR/>", "\n"), times));
            // PdfPCell Row7 = new PdfPCell(new Phrase(new Chunk(dtrow["Solution"].ToString(), times)));
            Row7.PaddingLeft = 5;
            Row7.PaddingRight = 5;


            table.AddCell(Row7);
        }

        Document document = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);

        PdfWriter.GetInstance(document, new FileStream(inputFile, FileMode.Create));
        document.Open();

        document.Add(table);
        document.Close();
        ltrReport.Text = "http://192.168.41.4:89/GIMS_Documents/"+ Path + "/" + FileName + ".pdf";
    }

    public void BindReport(string DDate)
    {
        //var Mail = "";
        //if (Request.QueryString["DDate"] != null)
        //{
        //}

        DataTable dt = new DataTable();
        string str = "Select D.id,Convert(varchar,DDate,106) DDate1 ,P.N_CompCode,DType,Style,Problem,Solution,Url_1,Url_2,Url_3,Url_4,Left(Convert(varchar(50),Entrydt,113),17) DateTime from Ol_Defect_and_Solution D ";
        str += " Left Join PREMISES P on D.Compcode = P.CompCode  where  isnull(MailFlag,'') ='' ";// and Convert(Date,Entrydt,106) = '" + DDate + "' ";

        string Compcode = "0";
        if (Compcode != "0")
            str += "   and  D.Compcode ='" + Compcode + "'  ";
        str += "  Order by DDate,P.N_CompCode ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        int rowCount = 1;
        var recRow = "";

        recRow = recRow + " <table id='Tbl-1' Class='table2excel'  border='1' cellspacing='1' cellpadding='3' bordercolor='#7e7e7e' style='margin-left:20px;width:1000px; font: normal 15px Tahoma; border-collapse: collapse;'>  ";

        //recRow = recRow + "<table id='tblPrintInspectData'  cellspacing='0' bordercolor='#7e7e7e'  cellpadding='0' border='1' style='width: 1000px; font-size: 14px; border-collapse: collapse'> ";
        recRow = recRow + " <thead> ";
        recRow = recRow + " <tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;'> ";
        recRow = recRow + " <td class='InHead' style='width: 40px;'>SL.NO</td> ";
        recRow = recRow + " <td class='InHead' style='width: 120px;'>PREMISES</td> ";
        recRow = recRow + " <td class='InHead' style='width: 350px;'>PROBLEM</td> ";
        recRow = recRow + " <td class='InHead' style='width: 400px;' colspan='3'>SKETCH</td> ";
        recRow = recRow + " <td class='InHead' style='width: 350px;'>SOLUTION</td> ";
        recRow = recRow + " </tr>";
        recRow = recRow + " </thead> ";
        recRow = recRow + " <tbody>";

        if (dt.Rows.Count == 0)
            recRow = recRow + " <tr style='vertical-align: top;' >  <td colspan='7'> No Entry </td>  </tr> ";

        var EntDate = "";

        foreach (DataRow dtrow in dt.Rows)
        {

            if (EntDate != dtrow["DDate1"].ToString())
            {
                rowCount = 1;
                recRow = recRow + " <tr style='vertical-align: top;' >  <td colspan='7' >  Date : " + dtrow["DDate1"].ToString() + " </td>  </tr> ";
                EntDate = dtrow["DDate1"].ToString();
            }

            recRow = recRow + "<tr style='vertical-align: top;' >";
            recRow = recRow + "<td class='InHead' > " + rowCount + "</td>";
            recRow = recRow + "<td class='InHead'  style='text-align: left; text-transform: uppercase' > <Label name='StyleNo'>" + dtrow["N_CompCode"].ToString()
                + " </label>   <br/> <br/> <Label id='LblType" + rowCount + "' name='LineNo' >" + dtrow["DType"].ToString()
                + " </label> <br/> <br/> <Label id='LblStyle" + rowCount + "' name='StyleNo' >  " + dtrow["Style"].ToString() + " </label><br/><br/>" + dtrow["DateTime"].ToString() + "  </td>  ";

            recRow = recRow + "<td class='InHead'  style='text-align: left; text-transform: uppercase' > <Label name='KeyNumber'>" + dtrow["Problem"].ToString() + " </label></td>";

            var URL = "";
            if (dtrow["Url_1"].ToString() != "")
                URL = " <img src='http://192.168.41.4:89/Production/Entry/Defect_AND_Solution/SmallmageHandeler.ashx?ImgID=" + dtrow["id"].ToString() + "&No=1' style='max-height: 200px;Max-width:200px;'    /> ";
            //  URL = " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_1"].ToString() + "' style='max-height: 200px;Max-width:200px;'    /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";

            URL = "";
            if (dtrow["Url_2"].ToString() != "")
                URL = " <img src='http://192.168.41.4:89/Production/Entry/Defect_AND_Solution/SmallmageHandeler.ashx?ImgID=" + dtrow["id"].ToString() + "&No=2' style='max-height: 200px;Max-width:200px;'    /> ";
            //URL = " <img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_2"].ToString() + "' style='max-height: 200px;Max-width:200px;' /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";

            URL = "";
            if (dtrow["Url_3"].ToString() != "")
                URL = " <img src='http://192.168.41.4:89/Production/Entry/Defect_AND_Solution/SmallmageHandeler.ashx?ImgID=" + dtrow["id"].ToString() + "&No=3' style='max-height: 200px;Max-width:200px;'    /> ";
            //URL = "<img src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolution/" + dtrow["Url_3"].ToString() + "' style='max-height: 200px;Max-width:200px;' /> ";
            recRow = recRow + "<td class='InHeadright' style='text-align: left;' >" + URL + " </td>";

            recRow = recRow + "<td style'text-align: left; text-transform: uppercase'> <Label id='LblSolution" + rowCount + "' name='KP'  >" + dtrow["Solution"].ToString().ToUpper() + " </label> </td>";
            recRow = recRow + " </tr>";
            rowCount = rowCount + 1;
        }

        recRow = recRow + " </tbody>";
        recRow = recRow + " </table>";

        ltrReport.Text = recRow;

    }


}