using DataAccess;
using EntityClass;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class FabricPointsController : ApiController
    {
        Grn_Fab_Data objFabData = new Grn_Fab_Data();
        Grn_Acc_Data objAccData = new Grn_Acc_Data();
        Fabric_Point_Data objFabPointData = new Fabric_Point_Data();

        [HttpGet]
        [Route("api/FabricPoints/GetFabricDefectList")]
        public IHttpActionResult GetFabricDefectList(int Top)
        {
            Fabric_Point_Data ObjFPoint = new Fabric_Point_Data();
            var Data = ObjFPoint.GetFabricDefectList(Top);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnForApp")]
        public IHttpActionResult GetGrnForApp(string compcode)
        {
            var Data = objFabData.GetGrnForApp(compcode);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetFabricInspectionReport")]
        public IHttpActionResult GetFabricInspectionReport(string GrnNo)
        {
            var Data = objFabPointData.GetFabricInspectionReport(GrnNo);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnNoBetweenDate")]
        public IHttpActionResult GetGrnNoBetweenDate(string compcode, string fromDate, string toDate)
        {
            var Data = objFabData.GetGrnNoBetweenDate(compcode, fromDate, toDate);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetGrnNoBuyer")]
        public IHttpActionResult GetGrnNoBuyer(string Compcode, string LoginCode = "")
        {
            var Data = objFabData.GetGrnNoBuyer(Compcode, LoginCode);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnList")]
        public IHttpActionResult GetGrnList(string CompCode, int BuyerId, int StyleId)
        {
            var Data = objFabData.GetGrnList(CompCode, BuyerId, StyleId);

            var totalRecords = Data.Count;
            // var totalPages = (int)Math.Ceiling((double)totalRecords / FetchRow);

            var response = new
            {
                total = 1,  // Total pages
                page = 1,         // Current page
                records = totalRecords,  // Total records
                rows = Data
            };
            return Ok(response);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnAccList")]
        public IHttpActionResult GetGrnAccList(string CompCode, int BuyerId, int StyleId)
        {
            var Data = objAccData.GetGrnAccList(CompCode, BuyerId, StyleId);

            var totalRecords = Data.Count;
            // var totalPages = (int)Math.Ceiling((double)totalRecords / FetchRow);

            var response = new
            {
                total = 1,  // Total pages
                page = 1,         // Current page
                records = totalRecords,  // Total records
                rows = Data
            };
            return Ok(response);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetGrnNoStyle")]
        public IHttpActionResult GetGrnNoStyle(string Compcode, int BuyerID, string LoginCode = "",int status=0)
        {
            var Data = objFabData.GetGrnNoStyle(Compcode, BuyerID, LoginCode, status);
            return Ok(Data.ToArray());
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleNo")]
        public IHttpActionResult GetBaleNo(string GRN_No, int FabricId, int colorID = 0)
        {
            var Data = objFabData.GetBaleNo(GRN_No, FabricId, colorID);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleNoWithRefNo")]
        public IHttpActionResult GetBaleNoWithRefNo(int StyleId, string GRN_No, string RefNo, int FabricId, int colorID = 0, int SortByEntry = 0
            , int PrintID = 0, int AccessoryId = 0, int SizeId = 0, int TypeID = 0, string MatType = "F",int GrnWise=0,string LoginType ="QC")
        {
            var Data = objFabData.GetBaleNoWithRefNo(StyleId, GRN_No, RefNo, FabricId, colorID, SortByEntry, PrintID, AccessoryId, SizeId, TypeID, MatType
                , GrnWise,"", LoginType);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetStyleGrnNo")]
        public IHttpActionResult GetStyleGrnNo(string Compcode, int StyleId, string MatType, string SearchRoll = "", string LoginCode = "")
        {
            if (MatType == "A")
            {
                var Data = objAccData.GetStyleAccGrnNo(Compcode, StyleId, SearchRoll, LoginCode);
                return Ok(Data);
            }
            else
            {
                var Data = objFabData.GetStyleGrnNo(Compcode, StyleId, SearchRoll, LoginCode);
                return Ok(Data);
            }
        }

        [HttpGet]
        [Route("api/FabricPoints/GetFabric4PointList")]
        public IHttpActionResult GetFabric4PointList(int StyleId, string GRN_no, string Fabric_RollNum, string RefNo, string LotNo, string LoginType = "QC"
            , int Bale_id = 0, int GrnWise = 0)
        {
            var Data = objFabData.GetFabric4PointList(StyleId, GRN_no, Fabric_RollNum, RefNo, LotNo, LoginType, Bale_id, GrnWise);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetLastDefectList")]
        public IHttpActionResult GetLastDefectList(string UserName,string LoginType)
        {
            var Data = objFabData.GetLastDefectList(UserName,LoginType);
            return Ok(Data);
        }

        [HttpDelete]
        [Route("api/FabricPoints/DeleteFabric4Point")]
        public IHttpActionResult DeleteFabric4Point(int id)
        {
            var Data = objFabData.DeleteFabric4Point(id);
            return Ok(Data);
        }

        //[HttpGet]
        //[Route("api/FabricPoints/GetFabric4Point")]
        //public IHttpActionResult GetFabric4Point(string GRN_no, string Fabric_length, string Fabric_RollNum, string FabricID, int id)
        //{
        //    var Data = objFabData.GetFabric4Point(GRN_no, Fabric_length, Fabric_RollNum, FabricID, id);
        //    return Ok(Data);
        //}


        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabric")]
        public IHttpActionResult GetGrnFabric(string GRN_No, int? StyleId = 0)
        {
            var Data = objFabData.GetGrnFabric(GRN_No, StyleId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricColour")]
        public IHttpActionResult GetGrnFabricColour(string GRN_No, int FabricId, int? StyleId = 0)
        {
            var Data = objFabData.GetGrnFabricColour(GRN_No, FabricId, StyleId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricPrint")]
        public IHttpActionResult GetGrnFabricPrint(string GRN_No, int FabricId, int ColorId, int? StyleId = 0)
        {
            var Data = objFabData.GetGrnFabricPrint(GRN_No, FabricId, ColorId, StyleId);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetBaleBuyer")]
        public IHttpActionResult GetBaleBuyer(string Compcode, string LoginCode = "", string matType = "F")
        {
            if (matType == "A")
            {
                var Data = objAccData.GetBaleAccBuyer(Compcode, LoginCode, matType);
                return Ok(Data);
            }
            else
            {
                var Data = objFabData.GetBaleBuyer(Compcode, LoginCode, matType);
                return Ok(Data);
            }
        }


        [HttpGet]
        [Route("api/FabricPoints/GetBaleStyle")]
        public IHttpActionResult GetBaleStyle(string Compcode, int BuyerID, string LoginCode = "", string matType = "F")
        {
            if (matType == "A")
            {
                var Data = objAccData.GetBaleAccStyle(Compcode, BuyerID, LoginCode, matType);
                return Ok(Data.ToArray());
            }
            else
            {
                var Data = objFabData.GetBaleStyle(Compcode, BuyerID, LoginCode, matType);
                return Ok(Data.ToArray());
            }
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleFabric")]
        public IHttpActionResult GetBaleFabric(string GRN_No, string SearchRoll = "", int? StyleId = 0, string matType = "F", int GrnWise = 0)
        {
            var Data = objFabData.GetBaleFabric(GRN_No, StyleId, SearchRoll, GrnWise);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleFabAccColour")]
        public IHttpActionResult GetBaleFabricColour(string GRN_No, int FabricId = 0, int TypeID = 0, int SizeId = 0, int? StyleId = 0, int AccessoryID = 0
            , string SearchRoll = "", string matType = "F", int GrnWise = 0)
        {
            if (matType == "A")
            {
                var Data = objAccData.GetBaleAccessoryColour(GRN_No, AccessoryID, TypeID, SizeId, StyleId, SearchRoll, GrnWise);
                return Ok(Data);
            }
            else
            {
                var Data = objFabData.GetBaleFabricColour(GRN_No, FabricId, StyleId, SearchRoll, GrnWise);
                return Ok(Data);
            }
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleFabricPrint")]
        public IHttpActionResult GetBaleFabricPrint(string GRN_No, int FabricId, int ColorId, int? StyleId = 0, string SearchRoll = "", string matType = "F", int GrnWise = 0)
        {
            var Data = objFabData.GetBaleFabricPrint(GRN_No, FabricId, ColorId, StyleId, SearchRoll, GrnWise);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleAccessory")]
        public IHttpActionResult GetBaleAccessory(string GRN_No, string SearchRoll = "", int? StyleId = 0, string matType = "A", int GrnWise = 0)
        {
            var Data = objAccData.GetBaleAccessory(GRN_No, StyleId, SearchRoll, GrnWise);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetBaleAccType")]
        public IHttpActionResult GetBaleAccType(string GRN_No, int AccessoryId, string SearchRoll = "", int? StyleId = 0, string matType = "A", int GrnWise = 0)
        {
            var Data = objAccData.GetBaleAccessoryType(GRN_No, AccessoryId, StyleId, SearchRoll, GrnWise);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleAccSize")]
        public IHttpActionResult GetBaleAccSize(string GRN_No, int AccessoryId, int TypeId, string SearchRoll = "", int? StyleId = 0, string matType = "A", int GrnWise = 0)
        {
            var Data = objAccData.GetGrnAccessorySize(GRN_No, AccessoryId, TypeId, StyleId, SearchRoll, GrnWise);
            return Ok(Data);
        }




        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricQuality")]
        public IHttpActionResult GetGrnFabricQuality(string GRN_No, int FabricId, int ColorId, int PrintId)
        {
            var Data = objFabData.GetGrnFabricQuality(GRN_No, FabricId, ColorId, PrintId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricColourQty")]
        public IHttpActionResult GetGrnFabricColourQty(string GRN_No, int FabricId, int ColourID, int PrintId, int QualityId, int StyleId)
        {
            var Data = objFabData.GetGrnFabricColourQty(GRN_No, FabricId, ColourID, PrintId, QualityId, StyleId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricColourWidth")]
        public IHttpActionResult GetGrnFabricColourWidth(int StyleID, string GRN_No, int FabricId, int ColorId)
        {
            var Data = objFabData.GetGrnFabricColourWidth(StyleID, GRN_No, FabricId, ColorId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleInfo")]
        public IHttpActionResult GetBaleInfo(int StyleID, string GRN_No, string Bale_no, string LotNo, int Bale_Id)
        {
            var Data = objFabData.GetBaleInfo(StyleID, GRN_No, Bale_no, LotNo, Bale_Id);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetFourPointStatus")]
        public IHttpActionResult GetFourPointStatus(int BuyerID, int UOM, float Point)
        {
            var Data = objFabPointData.GetFourPointStatus(BuyerID, UOM, Point);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetReferenceList")]
        public IHttpActionResult GetReferenceList(int StyleID, string MatType="F",string grn_no="", int FabricId = 0, int ColorId = 0, int PrintId = 0
            , int AccessoryId = 0, int SizeId = 0, int TypeID = 0, int GrnWise = 0,string LoginType="QA")
        {
            var Data = objFabData.GetReferenceList(StyleID, MatType, grn_no, LoginType, FabricId, ColorId, PrintId, AccessoryId, SizeId , TypeID, GrnWise);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetFabricPointListUpdation")]
        public IHttpActionResult GetFabricPointListUpdation(string Refno, string grn_no, int StyleID, int FabricId, int PrintId, int ColorId
                , string Bale_no, string LotNo,string LoginType, string MatType = "F", int AccessoryId = 0, int SizeId = 0, int TypeID = 0)
        {
            var Data = objFabData.GetFabricPointListUpdation(Refno, grn_no, StyleID, FabricId, PrintId, ColorId
                , Bale_no, LotNo,LoginType, MatType , AccessoryId, SizeId , TypeID);
            return Ok(Data);
        }


        public HttpResponseMessage BaleInfoSplit([FromBody]DataAccess.bale_detail[] _bale_detail)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                objFabData.BaleInfoSplit(_bale_detail);

                sb.Append("Done");
                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
            }
        }

        //public HttpResponseMessage SaveData([FromBody]tblFabric_4_point _tblFabric_4_point)
        //{
        //    System.Text.StringBuilder sb = new System.Text.StringBuilder();
        //    try
        //    { 
        //       objFabData.InsertFabric4Point(_tblFabric_4_point);
        //        sb.Append("Done");
        //        return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
        //    }
        //    catch (Exception e)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
        //    }
        //}

        public HttpResponseMessage SaveDefectDataBuyer([FromBody]tblFabric_4_point[] _tblFabric_4_point)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                sb.Append(objFabData.InsertFabric4PointBuyer(_tblFabric_4_point));

                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
            }
        }

        public HttpResponseMessage SaveDefectData([FromBody]tblFabric_4_point _tblFabric_4_point)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                sb.Append(objFabData.InsertFabric4Point(_tblFabric_4_point));

                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
            }
        }

        public HttpResponseMessage UpdateBaleInfo([FromBody]tblFabric_4_point _tblFabric_4_point)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                sb.Append(objFabData.UpdateBaleInfo(_tblFabric_4_point));
                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
            }

        }


        #region QrDetailsPDF

        //[HttpGet]
        //[Route("api/FabricPoints/GenerateReport")]
        //public FileStream GenerateReport(string baleNo, string grnNo, string styleId, string LotNo, string bale_id)
        //{
        //    try
        //    {


        //        string HtmlContent = objFabPointData.CreateBaleSticker(baleNo, grnNo, styleId, LotNo, bale_id);


        //        //byte[] pdfBytes = GeneratePdfBinary(HtmlContent);

        //        byte[] pdfBytes = CreateLabelPdf("");

        //        //var response = Request.CreateResponse(HttpStatusCode.OK);
        //        //response.Content = new StringContent(HtmlContent, Encoding.UTF8, "text/html");

        //        var response = new HttpResponseMessage(HttpStatusCode.OK)
        //        {
        //            Content = new ByteArrayContent(pdfBytes)
        //        };
        //        response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
        //        {
        //            FileName = "output.pdf"
        //        };
        //        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");


        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
        //    }
        //}


        [HttpGet]
        [Route("api/FabricPoints/GenerateReport")]
        public HttpResponseMessage GenerateReport(string baleNo, string grnNo, string styleId, string LotNo, string bale_id)
        {
            try
            {
                if (string.IsNullOrEmpty(baleNo) || string.IsNullOrEmpty(grnNo))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "BALE_NO and GRN_NO are required.");
                }

                string HtmlContent = objFabPointData.CreateBaleSticker(baleNo, grnNo, styleId, LotNo, bale_id,"QC");
                                             
                var response = Request.CreateResponse(HttpStatusCode.OK);
                response.Content = new StringContent(HtmlContent, Encoding.UTF8, "text/html");

                //var response = new HttpResponseMessage(HttpStatusCode.OK)
                //{
                //    Content = new ByteArrayContent(pdfBytes)
                //};
                //response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = "output.pdf"
                //};
                //response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");


                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        //public byte[] GeneratePdfBinary(string textContent)
        //{
        //    // Convert mm to points
        //    float width = 100 * 2.83465f;
        //    float height = 100 * 2.83465f;

        //    iTextSharp.text.Rectangle pageSize = new iTextSharp.text.Rectangle(width, height);

        //    using (var ms = new MemoryStream())
        //    {
        //        Document document = new Document(pageSize);
        //        PdfWriter.GetInstance(document, ms);

        //        document.Open();
        //        using (var sr = new StringReader(textContent))
        //        {
        //            var htmlWorker = new HTMLWorker(document);
        //            htmlWorker.Parse(sr);
        //        }                
        //        document.Close();

        //        return ms.ToArray(); // Return PDF as byte array
        //    }
        //}
 
 
        //public byte[] CreateLabelPdf(string filePath)
        //{
        //    // Conversion: 1 mm = 2.8346 points
        //    float width = 100 * 2.8346f;
        //    float height = 100 * 2.8346f;

        //    using (var ms = new MemoryStream())
        //    {
        //        Document doc = new Document(new iTextSharp.text.Rectangle(width, height), 5, 5, 5, 5);
        //        PdfWriter writer = PdfWriter.GetInstance(doc, ms);
        //        doc.Open();

        //        var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
        //        var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);

        //        PdfPTable mainTable = new PdfPTable(5);
        //        mainTable.WidthPercentage = 100;
        //        mainTable.SetWidths(new float[] { 18, 18, 12, 12, 20 });

        //        // First Row - PASS, Roll No, Lot No, QR
        //        mainTable.AddCell(new PdfPCell(new Phrase("PASS", boldFont)) { Rowspan = 2, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_MIDDLE });
        //        mainTable.AddCell(new PdfPCell(new Phrase("Roll No", normalFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
        //        mainTable.AddCell(new PdfPCell(new Phrase("Lot No", normalFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
        //        mainTable.AddCell(new PdfPCell(new Phrase(""))); // Placeholder
        //        mainTable.AddCell(new PdfPCell(new Phrase("QR", normalFont)) { Rowspan = 2, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_MIDDLE });

        //        // Second Row - 7, A, (empty), (empty)
        //        mainTable.AddCell(new PdfPCell(new Phrase("7", boldFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
        //        mainTable.AddCell(new PdfPCell(new Phrase("A", boldFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
        //        mainTable.AddCell(new PdfPCell(new Phrase(""))); // Placeholder
        //        mainTable.AddCell(new PdfPCell(new Phrase(""))); // Placeholder

        //        // Big central label number
        //        mainTable.AddCell(new PdfPCell(new Phrase("776777", boldFont)) { Colspan = 5, HorizontalAlignment = Element.ALIGN_CENTER });

        //        // Company & fabric
        //        mainTable.AddCell(new PdfPCell(new Phrase("ANN INC", boldFont)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_CENTER });
        //        mainTable.AddCell(new PdfPCell(new Phrase("40'S COTTON JERSEY", boldFont)) { Colspan = 3, HorizontalAlignment = Element.ALIGN_CENTER });

        //        // Color
        //        mainTable.AddCell(new PdfPCell(new Phrase("WHITE", boldFont)) { Colspan = 5, HorizontalAlignment = Element.ALIGN_CENTER });

        //        // Spec Table Header
        //        mainTable.AddCell(new PdfPCell(new Phrase(" ", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("W", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("Qty", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("Gsm", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("Penalty\nPoints", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("Total\nPoints", boldFont)));

        //        // Spec Table GRN
        //        mainTable.AddCell(new PdfPCell(new Phrase("GRN", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("62", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("107.64 Y", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("12.11", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("23", boldFont)));

        //        // Spec Table ACT
        //        mainTable.AddCell(new PdfPCell(new Phrase("ACT", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("64", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("97.72 Y", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("", boldFont)));
        //        mainTable.AddCell(new PdfPCell(new Phrase("", boldFont)));

        //        // Defects
        //        mainTable.AddCell(new PdfPCell(new Phrase("Defects", boldFont)) { Colspan = 2 });
        //        mainTable.AddCell(new PdfPCell(new Phrase("Sign", boldFont)) { Colspan = 3 });

        //        mainTable.AddCell(new PdfPCell(new Phrase("Slub(3), Hole(4), Stain(16)", normalFont)) { Colspan = 2 });
        //        mainTable.AddCell(new PdfPCell(new Phrase("", normalFont)) { Colspan = 3 });

        //        // Remarks
        //        mainTable.AddCell(new PdfPCell(new Phrase("Remarks", boldFont)) { Colspan = 2 });
        //        mainTable.AddCell(new PdfPCell(new Phrase("", normalFont)) { Colspan = 2 });
        //        mainTable.AddCell(new PdfPCell(new Phrase("GAURAV HIMANSHU Jul 5 2025\n10:52AM", normalFont)) { Colspan = 2 });

        //        doc.Add(mainTable);
        //        doc.Close();
        //        return ms.ToArray();
        //    }
            
        //}
   

    //[HttpPost("html-to-pdf")]
    //public ActionResult GenerateReport([FromBody] string html)
    //{
    //    var renderer = new IronPdf.ChromePdfRenderer();
    //    // Set page size to 100mm x 100mm
    //    renderer.RenderingOptions.SetCustomPaperSizeInMillimeters(100, 100);

    //    var pdfDoc = renderer.RenderHtmlAsPdf(html);
    //    byte[] pdfBytes = pdfDoc.BinaryData;

    //    // Return PDF as application/pdf binary content
    //    return File(pdfBytes, "application/pdf", "output.pdf");
    //}






    //[HttpGet]
    //[Route("api/FabricPoints/UpdateBaleCheckedLengthInfo")]
    //public HttpResponseMessage UpdateBaleCheckedLengthInfo(string grnNo, string baleNo, float CheckedLength, string passFail, string closedBy
    //    , string Remark, string ColorMatch, string ShadeLot, string HandFeel)

    public HttpResponseMessage UpdateBaleCheckedLengthInfo([FromBody]tblFabric_4_point _tblFabric_4_point)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                var ClosedateTime = DateTime.Now.ToString();
                objFabData.UpdateBaleCheckedLengthInfo(_tblFabric_4_point);// grnNo, baleNo, CheckedLength, passFail, ClosedateTime, closedBy, Remark, ColorMatch, ShadeLot, HandFeel);

                sb.Append("Done");
                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, sb.ToString());
            }

        }



        #endregion QrDetailsPDF



    }
}
