
using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class LineController : Controller
    {
        Line_Data LineObj = new Line_Data();
        // GET: /Line/
        public JsonResult GetLineList(string compcode, string department)
        {
            return Json(new SelectList(LineObj.GetLineNo(compcode, department), "id", "lineNo"), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GenerateLineNo_QR()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GenerateLineQRCodes(List<tbllineNo> lineList)
        {
            try
            {
                var result = new List<tbllineNo>();
                foreach (var item in lineList)
                {
                    var qrLine = new tbllineNo
                    {
                        compcode = item.compcode,
                        Process = item.Process,
                        lineNo = item.lineNo,
                        LineID = item.LineID
                    };
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    string qrContent = $"Type:Line,CompCode:{item.compcode},LineID:{item.LineID},LineNo:{item.lineNo}";
                    QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
                    using (Bitmap qrBitmap = qrCode.GetGraphic(20))
                    {
                        string base64 = Convert.ToBase64String(BitmapToByteArray(qrBitmap));
                        qrLine.ImageURL = "data:image/png;base64," + base64;
                    }
                    result.Add(qrLine);
                }
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating QR codes: {ex.Message}");
                return Json(new { error = "Failed to generate QR codes", message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private byte[] BitmapToByteArray(Bitmap bitmap)
        {
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }


        //private byte[] GenerateQRCodeBytes(string text)
        //{
        //    try
        //    {
        //        QRCodeGenerator qrGenerator = new QRCodeGenerator();
        //        QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        //        using (Bitmap qrBitmap = qrCode.GetGraphic(20))
        //        {
        //            return BitmapToByteArray(qrBitmap);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"QR code generation error: {ex.Message}");
        //        return null;
        //    }
        //}


        //public ActionResult EmployeeBarCode()
        //{
        //    return View();
        //}


        //[HttpGet]
        //public ActionResult GetEmployeeBarcode(string CompanyName, string Location, string FromCode, string ToCode)
        //{
        //    DataTable dt = LineObj.GetEmployeeData(CompanyName, Location, FromCode, ToCode);
        //    if (!dt.Columns.Contains("QRCodeImage"))
        //        dt.Columns.Add("QRCodeImage", typeof(string));

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        string code = row["Code"].ToString();
        //        string id = row["ID"].ToString();
        //        string name = row["EMPL_NAME"].ToString();

        //        string responseText = $"Code: {code}, ID: {CompanyName}, Name: {name}";

        //        byte[] qrCodeBytes = GenerateQRCodeBytes(responseText);

        //        if (qrCodeBytes != null)
        //        {
        //            string base64Image = Convert.ToBase64String(qrCodeBytes);
        //            string imageUrl = $"data:image/png;base64,{base64Image}";

        //            row["QRCodeImage"] = imageUrl;
        //        }
        //        else
        //        {
        //            row["QRCodeImage"] = string.Empty;
        //        }
        //    }

        //    if (dt.Rows.Count == 0)
        //    {
        //        return Json(new { success = false, message = "No data found" }, JsonRequestBehavior.AllowGet);
        //    }


        //    var dataList = JsonConvert.SerializeObject(dt.AsEnumerable().Select(row => dt.Columns.Cast<DataColumn>().ToDictionary(col => col.ColumnName, col => row[col])).ToList());
        //    return Json(dataList, JsonRequestBehavior.AllowGet);
        //}


        ////[HttpGet]
        ////public ActionResult GetEmployeeBarcode()
        ////{
        ////    string ResponseText = $"Code : PT13367,ID : 2,Name : DEEPAK AGARWAL";
        ////    byte[] qrCodeBytes = GenerateQRCodeBytes(ResponseText);
        ////    
        ////    byte[] qrCodeBytes = GenerateQRCodeBytes(CompanyName, Location, FromCode, ToCode);

        ////    if (qrCodeBytes == null)
        ////        return Json(new { success = false, message = "QR generation failed" }, JsonRequestBehavior.AllowGet);

        ////    string base64Image = Convert.ToBase64String(qrCodeBytes);
        ////    string imageUrl = $"data:image/png;base64,{base64Image}";

        ////    return Json(new { success = true, imageUrl = imageUrl }, JsonRequestBehavior.AllowGet);
        ////}


        //public ActionResult GetLocation()
        //{
        //    DataTable dt = LineObj.GetLocation();
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult GetDepartment(string CompanyName)
        //{
        //    DataTable dt = LineObj.GetDepartment(CompanyName);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult GetDesignation(string CompanyName)
        //{
        //    DataTable dt = LineObj.GetDesignation(CompanyName);
        //    var result = JsonConvert.SerializeObject(dt);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}