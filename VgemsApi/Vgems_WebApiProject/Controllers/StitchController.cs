using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace Vgems_WebApi.Controllers
{
    public class StitchController : ApiController
    {
        Stitch objstitch = new Stitch();
        Devices objDevices = new Devices();
        RichaERPDataContext rep = new RichaERPDataContext();

        [ResponseType(typeof(tblStitchEntry))]
        [Route("api/Stitch/GetOB_Operation")]
        public IHttpActionResult GetOB_Operation(string Type, string KeyNumber, int StyleId, string Desc, string LoginType)
        {
            OperationBreakDown objOP = new OperationBreakDown();
            var Reason = from _reason in objOP.GetOB_Operation(StyleId, Desc)
                         select _reason;

            if (Reason.Count() == 0)
            {
                var Style = rep.EXPORT_ORDERs.Where(x => x.KEY_NUMBER == KeyNumber).Single().Style;
                var ReasonT = from _reason in objOP.GetOB_Operation((int)(Style == null ? 0 : Style), Desc)
                              select _reason;

                //var ReasonT = from _reason in objstitch.GetRejectReason(Type)
                //              select new
                //              {Reason
                //                  id = _reason.id,
                //                  Reason = _reason.ReasonReject,
                //                  RemarkText = _reason.RemarkText
                //              };
                return Json(ReasonT);
            }
            else
            {
                return Json(Reason);
            }
            //return Json(Reason);
        }

        [ResponseType(typeof(tblStitchEntry))]
        [Route("api/Stitch/GetOB_Operation")]
        public IHttpActionResult GetOB_Operation(string Type, int StyleId, string Desc, string LoginType)
        {
            OperationBreakDown objOP = new OperationBreakDown();
            var Reason = from _reason in objOP.GetOB_Operation(StyleId, Desc)
                         select _reason;

            //if (Reason.Count() == 0)
            //{
            //    var Style = rep.EXPORT_ORDERs.Where(x => x.KEY_NUMBER == KeyNumber).Single().Style;
            //    var ReasonT = from _reason in objOP.GetOB_Operation((int)(Style == null ? 0 : Style), Desc)
            //                  select _reason;

            //    //var ReasonT = from _reason in objstitch.GetRejectReason(Type)
            //    //              select new
            //    //              {
            //    //                  id = _reason.id,
            //    //                  Reason = _reason.ReasonReject,
            //    //                  RemarkText = _reason.RemarkText
            //    //              };
            //    return Json(ReasonT);
            //}
            //else
            //{
            //    return Json(Reason);
            //}
            return Json(Reason);
        }

        [ResponseType(typeof(tblStitchEntry))]
        public IHttpActionResult GetRejectReason(string Type, int StyleId, string Desc)
        {
            OperationBreakDown objOP = new OperationBreakDown();
            if (Type == "Alter")
            {
                //var Reason = from _reason in objOP.GetOB_Operation(StyleId, Desc)
                //             select _reason;

                //if (Reason.Count() == 0)
                //{
                //   var ReasonT = from _reason in objstitch.GetRejectReason(Type)
                //             select new
                //             {
                //                 id = _reason.id,
                //                 Reason = _reason.ReasonReject,
                //                 RemarkText = _reason.RemarkText
                //             };
                //    return Json(ReasonT);
                //}
                //else
                //{
                //    return Json(Reason);
                //}

                var Reason = from _reason in objstitch.GetRejectReason(Type)
                             select new
                             {
                                 id = _reason.id,
                                 Reason = _reason.ReasonReject,
                                 RemarkText = _reason.RemarkText,
                                 Code = _reason.ReasonRemark
                             };

                return Json(Reason);
            }
            else
            {
                var Reason = from _reason in objstitch.GetRejectReason(Type)
                             select new
                             {
                                 id = _reason.id,
                                 Reason = _reason.ReasonReject,
                                 RemarkText = _reason.RemarkText,
                                 Code = _reason.ReasonRemark
                             };

                return Json(Reason);
            }
        }

        public IHttpActionResult GetLastStitchEntry(string UserName, string LoginType)
        {
            var enData = from en in objstitch.GetLastStitchEntry(UserName, LoginType)
                         select en;
            // group en by new { en.CompCode, en.Operator } into g


            return Json(enData);
        }


        public IHttpActionResult GetOP_OBByMachineCode(string MachineCode)
        {
            var enData = objstitch.GetOP_OBByMachineCode(MachineCode);


            return Json(enData);
        }

        [Route("api/Stitch/GetTodayEntry")]
        public IHttpActionResult GetTodayEntry(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size, string LoginType)
        {
            if (DateTime.Now < CommonModule.ConvertStringToDate(Date + " 07:00:00"))
            {
                Date = CommonModule.ConvertStringToDate(Date).AddDays(-1).ToString("dd-MMM-yyyy");
            }

            var enData = from en in objstitch.GetStitchSummaryReport(unitData, compcode, LineNo, Date, Date, style, Colour, Print, Desc, Size, "", LoginType)
                             // where (en.Style == style || style == 0)
                         group en by new { en.CompCode, en.Operator } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             Pass = g.Sum(pc => (pc.Pass)),
                             Alter = g.Sum(pc => (pc.Alter)),
                             AlterPass = g.Sum(pc => (pc.AlterPass)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
                             Operator = g.Key.Operator,
                             OTOperator = g.Max(pc => pc.OTOperator),
                             Total = g.Sum(pc => (pc.Pass)) + g.Sum(pc => (pc.Alter)),
                         };




            //select new
            //{
            //    compcode = g.Key.CompCode,
            //    Pass = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
            //    Alter = g.Sum(pc => (pc.Alter)),
            //    AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
            //    Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
            //    Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
            //    Operator = g.Key.Operator,
            //    OTOperator = g.Max(pc => pc.OTOperator),
            //    Total = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)) + g.Sum(pc => (pc.Alter)),
            //};

            return Json(enData);
        }

        [Route("api/Stitch/GetTodayEntryNew")]
        public IHttpActionResult GetTodayEntryNew(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size, string LoginType, string User, string OperatorCode)
        {
            if (DateTime.Now < CommonModule.ConvertStringToDate(Date + " 07:00:00"))
            {
                Date = CommonModule.ConvertStringToDate(Date).AddDays(-1).ToString("dd-MMM-yyyy");
            }

            var enData = from en in objstitch.GetTodayEntryNew(1, compcode, LineNo, Date, Date, null, Colour, Print, Desc, Size, "", LoginType, User, OperatorCode)
                             // where (en.Style == style || style == 0)
                         group en by new { en.CompCode, en.Operator } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             Pass = g.Sum(pc => (pc.Pass)),
                             Alter = g.Sum(pc => (pc.Alter)),
                             AlterPass = g.Sum(pc => (pc.AlterPass)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
                             Operator = g.Key.Operator,
                             OTOperator = g.Max(pc => pc.OTOperator),
                             Total = g.Sum(pc => (pc.Pass)) + g.Sum(pc => (pc.Alter)),
                         };

            var enDataStyle = from en in objstitch.GetTodayEntryNew(0, compcode, LineNo, Date, Date, style, Colour, Print, Desc, Size, "", LoginType, User, OperatorCode)
                              group en by new { en.CompCode, en.Operator } into g
                              select new
                              {
                                  compcode = g.Key.CompCode,
                                  StylePass = g.Sum(pc => (pc.Pass)),
                                  StyleAlter = g.Sum(pc => (pc.Alter)),
                                  StyleAlterPass = g.Sum(pc => (pc.AlterPass)),
                                  StyleReject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                                  StyleTotal = g.Sum(pc => (pc.Pass)) + g.Sum(pc => (pc.Alter)),
                              };

            var Data = from PR in enData
                       join Plan in enDataStyle on PR.compcode equals Plan.compcode
                       into Leftplan
                       from Leftplan_j in Leftplan.DefaultIfEmpty()
                       select new
                       {
                           compcode = PR.compcode,
                           Pass = PR.Pass,
                           Alter = PR.Alter,
                           AlterPass = PR.AlterPass,
                           Reject = PR.Reject,
                           Operator = PR.Operator,
                           OTOperator = PR.OTOperator,
                           Total = PR.Total,
                           StylePass = Leftplan_j == null ? 0 : Leftplan_j.StylePass,
                           StyleAlter = Leftplan_j == null ? 0 : Leftplan_j.StyleAlter,
                           StyleAlterPass = Leftplan_j == null ? 0 : Leftplan_j.StyleAlterPass,
                           StyleReject = Leftplan_j == null ? 0 : Leftplan_j.StyleReject,
                           StyleTotal = Leftplan_j == null ? 0 : Leftplan_j.StyleTotal,
                       };



            //select new
            //{
            //    compcode = g.Key.CompCode,
            //    Pass = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
            //    Alter = g.Sum(pc => (pc.Alter)),
            //    AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
            //    Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
            //    Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
            //    Operator = g.Key.Operator,
            //    OTOperator = g.Max(pc => pc.OTOperator),
            //    Total = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)) + g.Sum(pc => (pc.Alter)),
            //};

            return Json(Data);
        }

        [Route("api/Stitch/GetStitchRovingSummary")]
        public IHttpActionResult GetStitchRovingSummary(string compcode, string LineNo, string ProdDate, string OperatorCode, string LoginType, string UserName)
        {
            var enData = from en in objstitch.GetStitchRovingSummary(compcode, LineNo, ProdDate, OperatorCode, LoginType, UserName)
                         select en;
            return Json(enData);
        }

        [Route("api/Stitch/GetStitchRovingSummaryNew")]
        public IHttpActionResult GetStitchRovingSummaryNew(string LoginCode, string RefNo,string ProdDate)
        {
            var enData = from en in objstitch.GetStitchRovingSummaryNew(LoginCode, RefNo, ProdDate)
                         select en;
            return Json(enData);
        }

        [Route("api/Stitch/GetLastDefectList")]
        public IHttpActionResult GetLastDefectList(string RefNo)
        {
            var enData = from en in objstitch.GetLastDefectList( RefNo)
                         select en;
            return Json(enData);
        }

        [Route("api/Stitch/GetTodayEntryNew")]
        public IHttpActionResult GetTodayEntryNew(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size, string LoginType)
        {
            string User = "", OperatorCode = "";
            if (DateTime.Now < CommonModule.ConvertStringToDate(Date + " 07:00:00"))
            {
                Date = CommonModule.ConvertStringToDate(Date).AddDays(-1).ToString("dd-MMM-yyyy");
            }

            var enData = from en in objstitch.GetTodayEntryNew(1, compcode, LineNo, Date, Date, null, Colour, Print, Desc, Size, "", LoginType, User, OperatorCode)
                             // where (en.Style == style || style == 0)
                         group en by new { en.CompCode, en.Operator } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             Pass = g.Sum(pc => (pc.Pass)),
                             Alter = g.Sum(pc => (pc.Alter)),
                             AlterPass = g.Sum(pc => (pc.AlterPass)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
                             Operator = g.Key.Operator,
                             OTOperator = g.Max(pc => pc.OTOperator),
                             Total = g.Sum(pc => (pc.Pass)) + g.Sum(pc => (pc.Alter)),
                         };

            var enDataStyle = from en in objstitch.GetTodayEntryNew(0, compcode, LineNo, Date, Date, style, Colour, Print, Desc, Size, "", LoginType, User, OperatorCode)
                              group en by new { en.CompCode, en.Operator } into g
                              select new
                              {
                                  compcode = g.Key.CompCode,
                                  StylePass = g.Sum(pc => (pc.Pass)),
                                  StyleAlter = g.Sum(pc => (pc.Alter)),
                                  StyleAlterPass = g.Sum(pc => (pc.AlterPass)),
                                  StyleReject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                                  StyleTotal = g.Sum(pc => (pc.Pass)) + g.Sum(pc => (pc.Alter)),
                              };

            var Data = from PR in enData
                       join Plan in enDataStyle on PR.compcode equals Plan.compcode
                       into Leftplan
                       from Leftplan_j in Leftplan.DefaultIfEmpty()
                       select new
                       {
                           compcode = PR.compcode,
                           Pass = PR.Pass,
                           Alter = PR.Alter,
                           AlterPass = PR.AlterPass,
                           Reject = PR.Reject,
                           Operator = PR.Operator,
                           OTOperator = PR.OTOperator,
                           Total = PR.Total,
                           StylePass = Leftplan_j == null ? 0 : Leftplan_j.StylePass,
                           StyleAlter = Leftplan_j == null ? 0 : Leftplan_j.StyleAlter,
                           StyleAlterPass = Leftplan_j == null ? 0 : Leftplan_j.StyleAlterPass,
                           StyleReject = Leftplan_j == null ? 0 : Leftplan_j.StyleReject,
                           StyleTotal = Leftplan_j == null ? 0 : Leftplan_j.StyleTotal,
                       };



            //select new
            //{
            //    compcode = g.Key.CompCode,
            //    Pass = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
            //    Alter = g.Sum(pc => (pc.Alter)),
            //    AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
            //    Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
            //    Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
            //    Operator = g.Key.Operator,
            //    OTOperator = g.Max(pc => pc.OTOperator),
            //    Total = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)) + g.Sum(pc => (pc.Alter)),
            //};

            return Json(Data);
        }

        [Route("api/Stitch/GetAlterList")]
        public IHttpActionResult GetAlterList(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size, string LoginType)
        {
            if (DateTime.Now < CommonModule.ConvertStringToDate(Date + " 07:00:00"))
            {
                Date = CommonModule.ConvertStringToDate(Date).AddDays(-1).ToString("dd-MMM-yyyy");
            }

            var enData = from en in objstitch.GetStitchEntry(unitData, compcode, LineNo, CommonModule.ConvertStringToDate(Date).AddDays(-10).ToString("dd-MMM-yyyy"), Date, style, Colour, Print, Desc, Size, "", LoginType)
                         where (en.Alter == 1 && en.AlterComplete == 0)
                         select en;
            //group en by new { en.CompCode, en.Operator } into g
            //select new
            //{
            //    compcode  
            //    Pass = unitData == 1 ? g.Sum(pc => pc.Pass) : g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
            //    Alter = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)),
            //    AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
            //    Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
            //    Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
            //    Operator = g.Key.Operator,
            //    OTOperator = g.Max(pc => pc.OTOperator),
            //};

            return Json(enData);
        }

        string CreatePath(string URL)
        {
            URL = URL + "/" + DateTime.Now.Year;
            bool exists = System.IO.Directory.Exists(URL);
            if (!exists)
                System.IO.Directory.CreateDirectory(URL);

            URL = URL + "/" + DateTime.Now.Month;
            exists = System.IO.Directory.Exists(URL);
            if (!exists)
                System.IO.Directory.CreateDirectory(URL);

            return URL;
        }

        //  public HttpResponseMessage DSaveData(tblStitchEntry _tblStitchEntry, string AlterimageData, string RejectimageData)
        //public HttpResponseMessage SaveData(string AlterimageData)
        public HttpResponseMessage SaveData([FromBody]tblStitchEntry _tblStitchEntry)
        {

            //    public async Task<IHttpActionResult> SaveData()
            //{
            //    var _tblStitchEntry = await Request.Content.ReadAsStreamAsync();
            // Check if the request contains multipart/form-data.
            //if (!Request.Content.IsMimeMultipartContent())
            //{
            //    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            //}

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (_tblStitchEntry == null)
                {
                    throw new ArgumentNullException(nameof(_tblStitchEntry), "myObject is null.");
                }

                try
                {
                    if ((_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE"))
                    {
                        style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == _tblStitchEntry.Key_Number && w.StyleID == _tblStitchEntry.Style
                        && w.PrintId == _tblStitchEntry.PrintID && w.ColourId == _tblStitchEntry.ColourID));

                        if (item == null)
                        {
                            sb.Append("Upload style image as per colour.");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }
                }
                catch (Exception e)
                {
                    objstitch.Log("Check Image ");
                    objstitch.Log("Check Image " + _tblStitchEntry.LoginType);

                    objstitch.Log("Check Image " + _tblStitchEntry == null ? "Null" : _tblStitchEntry.Key_Number.ToString());

                    objstitch.Log("Check Image " + _tblStitchEntry.Style);
                    objstitch.Log("Check Image " + _tblStitchEntry.PrintID);
                    objstitch.Log("Check Image " + _tblStitchEntry.ColourID);

                }

                var AlterfileName = "";
                var AlterPassfileName = "";
                var RejectfileName = "";
                try
                {
                    if (_tblStitchEntry.Stype == 2)
                    {
                        if (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE" || _tblStitchEntry.LoginType == "ROVING")
                        {
                            if (_tblStitchEntry.OBOperation == null || _tblStitchEntry.OBOperation == "")
                            {
                                sb.Append("Select OB Operation");

                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }

                            if (_tblStitchEntry.AlterReasonS == null)
                            {
                                sb.Append("Select Alter Reason");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }

                            if (_tblStitchEntry.AlterReasonS.Length == 0)
                            {
                                sb.Append("Select Alter Reason");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }
                            _tblStitchEntry.AlterReason = string.Join(",", _tblStitchEntry.AlterReasonS);


                            if (_tblStitchEntry.AlterimageData != "" && _tblStitchEntry.AlterimageData != null)
                            {
                                AlterfileName = "Alter_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                                var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Alter");
                                URL = CreatePath(URL);
                                string fileNameWitPath = Path.Combine(URL, AlterfileName);
                                byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                using (MemoryStream ms = new MemoryStream(data))
                                {
                                    GenerateThumbnails(.5, ms, fileNameWitPath);
                                }

                                AlterfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + AlterfileName;
                            }
                            else
                            {
                                if (_tblStitchEntry.CompCode != "RC17/22" && (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE"))
                                {
                                    sb.Append("Upload Alter Image");
                                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                                }
                            }

                        }
                    }
                }
                catch (Exception e)
                {
                    objstitch.Log("Upload " + e.Message);
                }

                if (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE")
                {

                    if (_tblStitchEntry.Stype == 3)
                    {

                        if (_tblStitchEntry.AlterPassimageData != "" && _tblStitchEntry.AlterPassimageData != null)
                        {
                            AlterPassfileName = "AlterPass_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                            var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/AlterPass");
                            URL = CreatePath(URL);

                            string fileNameWitPath = Path.Combine(URL, AlterPassfileName);

                            //byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterimageData);
                            //using (MemoryStream ms = new MemoryStream(data))
                            //{
                            //    // Create image from memory stream
                            //    Image image = Image.FromStream(ms);
                            //    Bitmap originalBMP = new Bitmap(image);

                            //    float maxHeight = 400.0f;
                            //    float maxWidth = 400.0f;
                            //    int newWidth;
                            //    int newHeight;
                            //    string extension;
                            //    int originalWidth = originalBMP.Width;
                            //    int originalHeight = originalBMP.Height;

                            //    if (originalWidth > maxWidth || originalHeight > maxHeight)
                            //    {

                            //        // To preserve the aspect ratio  
                            //        float ratioX = (float)maxWidth / (float)originalWidth;
                            //        float ratioY = (float)maxHeight / (float)originalHeight;
                            //        float ratio = Math.Min(ratioX, ratioY);
                            //        newWidth = (int)(originalWidth * ratio);
                            //        newHeight = (int)(originalHeight * ratio);
                            //    }
                            //    else
                            //    {
                            //        newWidth = (int)originalWidth;
                            //        newHeight = (int)originalHeight;

                            //    }
                            //    Bitmap bitMAP1 = new Bitmap(originalBMP, newWidth, newHeight);
                            //    Graphics imgGraph = Graphics.FromImage(bitMAP1);
                            //    extension = Path.GetExtension(fileNameWitPath);
                            //    if (extension == ".png" || extension == ".gif")
                            //    {
                            //        imgGraph.SmoothingMode = SmoothingMode.AntiAlias;
                            //        imgGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            //        imgGraph.DrawImage(originalBMP, 0, 0, newWidth, newHeight);


                            //        bitMAP1.Save(fileNameWitPath);

                            //        bitMAP1.Dispose();
                            //        imgGraph.Dispose();
                            //        originalBMP.Dispose();
                            //    }
                            //    // Output the image
                            //  //  image.Save(fileNameWitPath);
                            //}


                            using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                            {
                                using (BinaryWriter bw = new BinaryWriter(fs))
                                {
                                    byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterPassimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                    // data = ScaleImage(data, 300);
                                    bw.Write(data);
                                    bw.Close();
                                }
                                fs.Close();
                            }

                            AlterPassfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + AlterPassfileName;
                        }
                        else
                        {
                            if (_tblStitchEntry.CompCode != "RC17/22")
                            {
                                sb.Append("Upload AlterPass Image");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }
                        }
                    }


                    if (_tblStitchEntry.Stype == 4)
                    {
                        if (_tblStitchEntry.AlterReasonS == null)
                        {
                            sb.Append("Select Reject Reason");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }

                        if (_tblStitchEntry.AlterReasonS.Length == 0)
                        {
                            sb.Append("Select Reject Reason");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                        _tblStitchEntry.ReasonReject = string.Join(",", _tblStitchEntry.AlterReasonS);
                        //if (_tblStitchEntry.ReasonReject == "" || _tblStitchEntry.ReasonReject == null)
                        //{
                        //    sb.Append("Select Reject Reason");
                        //     return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        //}

                        if (_tblStitchEntry.RejectimageData != "" && _tblStitchEntry.RejectimageData != null)
                        {
                            RejectfileName = "Reject_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                            var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Reject");
                            URL = CreatePath(URL);
                            string fileNameWitPath = Path.Combine(URL, RejectfileName);

                            using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                            {
                                using (BinaryWriter bw = new BinaryWriter(fs))
                                {
                                    byte[] data = Convert.FromBase64String(_tblStitchEntry.RejectimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                    // data = ScaleImage(data, 300);

                                    bw.Write(data);
                                    bw.Close();
                                }
                                fs.Close();
                            }

                            RejectfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + RejectfileName;
                        }
                        else
                        {
                            sb.Append("Upload Reject Image");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }

                    if (_tblStitchEntry.Stype == 1)
                    {
                        if (_tblStitchEntry.Operator == 0 && DateTime.Now > CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 10:00:00")))
                        {
                            sb.Append("Enter Operator");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }
                }


                try
                {
                    if (DateTime.Now < CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 07:00:00")))
                    {
                        _tblStitchEntry.ProdDate = _tblStitchEntry.ProdDate.AddDays(-1);
                    }

                    sb.Append(objstitch.InsertStitchEntry(_tblStitchEntry.CompCode.ToUpper(), _tblStitchEntry.Line_no, _tblStitchEntry.Style, _tblStitchEntry.Line, _tblStitchEntry.Key_Number
                    , _tblStitchEntry.LoginType != "ROVING" ? _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy") : _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy HH:mm"), _tblStitchEntry.Shift, _tblStitchEntry.ColourID, _tblStitchEntry.PrintID, _tblStitchEntry.Size
                    , _tblStitchEntry.Descr, _tblStitchEntry.ReasonReject, _tblStitchEntry.ReasonRemark, _tblStitchEntry.Stype, RejectfileName, _tblStitchEntry.AlterReason
                    , _tblStitchEntry.AlterRemark, AlterfileName, _tblStitchEntry.UserName, _tblStitchEntry.Operator, _tblStitchEntry.Party
                    , _tblStitchEntry.AlterPassDate.ToString("dd-MMM-yyyy"), _tblStitchEntry.OTOperator, _tblStitchEntry.OBOperation, _tblStitchEntry.LoginType
                    , AlterPassfileName, _tblStitchEntry.AlterID, _tblStitchEntry.OT_Hour, _tblStitchEntry.OperatorCode, _tblStitchEntry.OperatorName, _tblStitchEntry.Qty));
                }
                catch (Exception e)
                {
                    objstitch.Log("Save " + e.Message);
                }

                try
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                }
                catch (Exception e)
                {
                    objstitch.Log("Save 2" + e.Message);
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
                }
                //return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                objstitch.Log("Final" + e.Message);
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }

            //  return Request.CreateResponse(HttpStatusCode.OK);

        }

        public HttpResponseMessage SaveDPR([FromBody]tblStitchEntry _tblStitchEntry)
        {

            //    public async Task<IHttpActionResult> SaveData()
            //{
            //    var _tblStitchEntry = await Request.Content.ReadAsStreamAsync();
            // Check if the request contains multipart/form-data.
            //if (!Request.Content.IsMimeMultipartContent())
            //{
            //    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            //}

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (_tblStitchEntry == null)
                {
                    throw new ArgumentNullException(nameof(_tblStitchEntry), "myObject is null.");
                }

                try
                {
                    if ((_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE"))
                    {
                        style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == _tblStitchEntry.Key_Number && w.StyleID == _tblStitchEntry.Style
                        && w.PrintId == _tblStitchEntry.PrintID && w.ColourId == _tblStitchEntry.ColourID));

                        if (item == null)
                        {
                            sb.Append("Upload style image as per colour.");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }
                }
                catch (Exception e)
                {
                    objstitch.Log("Check Image ");
                    objstitch.Log("Check Image " + _tblStitchEntry.LoginType);

                    objstitch.Log("Check Image " + _tblStitchEntry == null ? "Null" : _tblStitchEntry.Key_Number.ToString());

                    objstitch.Log("Check Image " + _tblStitchEntry.Style);
                    objstitch.Log("Check Image " + _tblStitchEntry.PrintID);
                    objstitch.Log("Check Image " + _tblStitchEntry.ColourID);

                }

                var AlterfileName = "";
                var AlterPassfileName = "";
                var RejectfileName = "";
                try
                {
                    if (_tblStitchEntry.Stype == 2)
                    {
                        if (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE" || _tblStitchEntry.LoginType == "ROVING")
                        {
                            if (_tblStitchEntry.OBOperation == null || _tblStitchEntry.OBOperation == "")
                            {
                                sb.Append("Select OB Operation");

                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }

                            if (_tblStitchEntry.AlterReasonS == null)
                            {
                                sb.Append("Select Alter Reason");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }

                            if (_tblStitchEntry.AlterReasonS.Length == 0)
                            {
                                sb.Append("Select Alter Reason");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }
                            _tblStitchEntry.AlterReason = string.Join(",", _tblStitchEntry.AlterReasonS);


                            if (_tblStitchEntry.AlterimageData != "" && _tblStitchEntry.AlterimageData != null)
                            {
                                AlterfileName = "Alter_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                                var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Alter");
                                URL = CreatePath(URL);
                                string fileNameWitPath = Path.Combine(URL, AlterfileName);
                                byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                using (MemoryStream ms = new MemoryStream(data))
                                {
                                    GenerateThumbnails(.5, ms, fileNameWitPath);
                                }

                                AlterfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + AlterfileName;
                            }
                            else
                            {
                                if (_tblStitchEntry.CompCode != "RC17/22" && (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE"))
                                {
                                    sb.Append("Upload Alter Image");
                                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                                }
                            }

                        }
                    }
                }
                catch (Exception e)
                {
                    objstitch.Log("Upload " + e.Message);
                }

                if (_tblStitchEntry.LoginType == "MID LINE" || _tblStitchEntry.LoginType == "END LINE")
                {

                    if (_tblStitchEntry.Stype == 3)
                    {

                        if (_tblStitchEntry.AlterPassimageData != "" && _tblStitchEntry.AlterPassimageData != null)
                        {
                            AlterPassfileName = "AlterPass_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                            var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/AlterPass");
                            URL = CreatePath(URL);

                            string fileNameWitPath = Path.Combine(URL, AlterPassfileName);
                             


                            using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                            {
                                using (BinaryWriter bw = new BinaryWriter(fs))
                                {
                                    byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterPassimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                    // data = ScaleImage(data, 300);
                                    bw.Write(data);
                                    bw.Close();
                                }
                                fs.Close();
                            }

                            AlterPassfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + AlterPassfileName;
                        }
                        else
                        {
                            if (_tblStitchEntry.CompCode != "RC17/22")
                            {
                                sb.Append("Upload AlterPass Image");
                                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                            }
                        }
                    }


                    if (_tblStitchEntry.Stype == 4)
                    {
                        if (_tblStitchEntry.AlterReasonS == null)
                        {
                            sb.Append("Select Reject Reason");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }

                        if (_tblStitchEntry.AlterReasonS.Length == 0)
                        {
                            sb.Append("Select Reject Reason");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                        _tblStitchEntry.ReasonReject = string.Join(",", _tblStitchEntry.AlterReasonS);
                        //if (_tblStitchEntry.ReasonReject == "" || _tblStitchEntry.ReasonReject == null)
                        //{
                        //    sb.Append("Select Reject Reason");
                        //     return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        //}

                        if (_tblStitchEntry.RejectimageData != "" && _tblStitchEntry.RejectimageData != null)
                        {
                            RejectfileName = "Reject_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                            var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Reject");
                            URL = CreatePath(URL);
                            string fileNameWitPath = Path.Combine(URL, RejectfileName);

                            using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                            {
                                using (BinaryWriter bw = new BinaryWriter(fs))
                                {
                                    byte[] data = Convert.FromBase64String(_tblStitchEntry.RejectimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", ""));
                                    // data = ScaleImage(data, 300);

                                    bw.Write(data);
                                    bw.Close();
                                }
                                fs.Close();
                            }

                            RejectfileName = "/" + DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + RejectfileName;
                        }
                        else
                        {
                            sb.Append("Upload Reject Image");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }

                    if (_tblStitchEntry.Stype == 1)
                    {
                        if (_tblStitchEntry.Operator == 0 && DateTime.Now > CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 10:00:00")))
                        {
                            sb.Append("Enter Operator");
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                        }
                    }
                }


                try
                {
                    if (DateTime.Now < CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 07:00:00")))
                    {
                        _tblStitchEntry.ProdDate = _tblStitchEntry.ProdDate.AddDays(-1);
                    }

                    sb.Append(objstitch.InsertStitchEntry(_tblStitchEntry.CompCode.ToUpper(), _tblStitchEntry.Line_no, _tblStitchEntry.Style, _tblStitchEntry.Line, _tblStitchEntry.Key_Number
                    , _tblStitchEntry.LoginType != "ROVING" ? _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy") : _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy HH:mm"), _tblStitchEntry.Shift, _tblStitchEntry.ColourID, _tblStitchEntry.PrintID, _tblStitchEntry.Size
                    , _tblStitchEntry.Descr, _tblStitchEntry.ReasonReject, _tblStitchEntry.ReasonRemark, _tblStitchEntry.Stype, RejectfileName, _tblStitchEntry.AlterReason
                    , _tblStitchEntry.AlterRemark, AlterfileName, _tblStitchEntry.UserName, _tblStitchEntry.Operator, _tblStitchEntry.Party
                    , _tblStitchEntry.AlterPassDate.ToString("dd-MMM-yyyy"), _tblStitchEntry.OTOperator, _tblStitchEntry.OBOperation, _tblStitchEntry.LoginType
                    , AlterPassfileName, _tblStitchEntry.AlterID, _tblStitchEntry.OT_Hour, _tblStitchEntry.OperatorCode, _tblStitchEntry.OperatorName, _tblStitchEntry.Qty));
                }
                catch (Exception e)
                {
                    objstitch.Log("Save " + e.Message);
                }

                try
                {
                    return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
                }
                catch (Exception e)
                {
                    objstitch.Log("Save 2" + e.Message);
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
                }
                //return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                objstitch.Log("Final" + e.Message);
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }

            //  return Request.CreateResponse(HttpStatusCode.OK);

        }

        public HttpResponseMessage SaveSetupData([FromBody]tblStitchSetup _tblStitchSetup)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                if ((_tblStitchSetup.MachineCode == ""))
                {
                    sb.Append("Scan Machine Code");
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                }

                sb.Append(objstitch.InsertStitchSetup(_tblStitchSetup));

                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                objstitch.Log("Final" + e.Message);
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }

        }

        public HttpResponseMessage SaveDPRData([FromBody]ol_Stitch_Detail _Stitch_Detail)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                //if ((_Stitch_Detail.MachineCode == ""))
                //{
                //    sb.Append("Scan Machine Code");
                //    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                //}

                sb.Append(objstitch.InsertStitchDetail(_Stitch_Detail));

                return Request.CreateResponse(HttpStatusCode.OK, sb.ToString());
            }
            catch (Exception e)
            {
                objstitch.Log("Final" + e.Message);
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }

        }

        [Route("api/Stitch/GetStitchSetup")]
        public IHttpActionResult GetStitchSetup(string OperatorCode,string LoginCode)
        {
            var enData = objstitch.GetStitchSetup(OperatorCode, LoginCode);
            return Json(enData);
        }



        private void GenerateThumbnails(double scaleFactor, Stream sourcePath, string targetPath)
        {
            using (var image = Image.FromStream(sourcePath))
            {
                if (image.Width <= 400)
                    scaleFactor = 1;

                var newWidth = (int)(image.Width * scaleFactor);
                var newHeight = (int)(image.Height * scaleFactor);
                var thumbnailImg = new Bitmap(newWidth, newHeight);
                var thumbGraph = Graphics.FromImage(thumbnailImg);
                thumbGraph.CompositingQuality = CompositingQuality.HighQuality;
                thumbGraph.SmoothingMode = SmoothingMode.HighQuality;
                thumbGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var imageRectangle = new Rectangle(0, 0, newWidth, newHeight);
                thumbGraph.DrawImage(image, imageRectangle);
                thumbnailImg.Save(targetPath, image.RawFormat);
            }
        }

        [HttpGet]
        public IHttpActionResult GetStitchReportData(string compcode, string FromDate, string ToDate, string Line)
        {
            Stitch objstitch = new Stitch();
            var enData = from en in objstitch.GetStitchSummaryReport(1, compcode, Line, FromDate, ToDate, null, null, null, "", "", "", "")
                         group en by new { en.CompCode, en.ProdDate, en.StyleNo, en.Buyer, en.Key_Number, en.Line_no, en.LineAlias, en.Style } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             ProdDate = g.Key.ProdDate,
                             Buyer = g.Key.Buyer,
                             StyleNo = g.Key.StyleNo,
                             Style = g.Key.Style,
                             Key_Number = g.Key.Key_Number,
                             LineAlias = g.Key.LineAlias,
                             Slot = "",// g.Key.Slot
                                       //Total = g.Sum(pc => (pc.Pass) + g.Sum(pc => (pc.Alter == 1 ? 1 : 0)) + g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                                       //Pass = g.Sum(pc => (pc.Pass >= 1 && pc.AlterPass == 0 ? pc.Pass : 0)),
                             Total = g.Sum(pc => pc.Pass) + g.Sum(pc => (pc.Alter)) + g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Pass = g.Sum(pc => (pc.Pass)),
                             Alter = g.Sum(pc => (pc.Alter)),
                             AlterPass = g.Sum(pc => pc.AlterPass),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Defects = string.Join(",", g.Select(i => i.AlterReason).Distinct()),
                             Total_Defects = g.Sum(pc => (pc.Alter)),
                             Line_no = g.Key.Line_no,
                             LineAliasN = g.Key.LineAlias,
                         };
            return Ok(enData);
        }

        //  [ResponseType(typeof(tblAppVersion))]
        [HttpPost]
        public IHttpActionResult GetAppVersion([FromBody]tblDeviceInfo _DeviceDetail)
        {
            string AppName = "";

            if (AppName == "")
                AppName = "Stitch";

            if (_DeviceDetail.AppName != "" && _DeviceDetail.AppName != null)
                AppName = _DeviceDetail.AppName;

            tblDeviceInfo objDevice = new tblDeviceInfo();
            objDevice = objDevices.AddUpdateDevice(_DeviceDetail);
            var Reason = from _reason in rep.tblAppVersions
                         where _reason.AppName == AppName
                         select new
                         {
                             Version = (objDevice.AllowedVersion == "" || objDevice.AllowedVersion == null) ? _reason.Version : objDevice.AllowedVersion,
                             DeviceAdmin = objDevice.DeviceAdmin == 1 ? 1 : 0,
                             AllowedUnit = objDevice.AllowedUnit,
                             AllowedFloor = objDevice.AllowedFloor
                         };
            return Json(Reason);
        }

        [ResponseType(typeof(tblAppVersion))]
        public IHttpActionResult GetAppVersion()
        {

            var Reason = from _reason in rep.tblAppVersions
                         select new
                         {
                             Version = _reason.Version
                         };


            return Json(Reason);
        }

        [HttpGet]
        public IHttpActionResult GridProductionStatus(string ProdDate, string CompCode, string Line_no, int StyleID)
        {
            var Reason = objstitch.GridProductionStatus(ProdDate, CompCode, Line_no, StyleID).ToList();
            return Json(Reason);
        }

        [HttpGet]
        public IHttpActionResult GetAlterReasonCount(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId)
        {
            LineNo = LineNo == null ? "" : LineNo;
            compcode = compcode == null ? "" : compcode;
            string[] Defects = new string[] { };

            var stitch = objstitch.GetStitchEntry(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", "", "");

            if (stitch.Count > 0)
            {

                var enData = from en in stitch
                             group en by new { } into g
                             select new
                             {
                                 Defects = string.Join(",", g.Select(i => i.AlterReason)),//.Distinct()
                             };
                Defects = enData.Single().Defects.Split(',');

            }

            var res = Defects.GroupBy(x => x)
                .Where(x => x.Key != "")
               .Select(x => new { Defects = x.Key, Times = x.Count(), DHU = objstitch.GetStitchSummary(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", x.Key, "").First().DHU.ToString("###0.00") })
               .OrderByDescending(x => x.Times)
               .ToList();


            return Json(res);
        }

        [HttpGet]
        public IHttpActionResult GetAlterReasonGraph(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId)
        {
            LineNo = LineNo == null ? "" : LineNo;
            compcode = compcode == null ? "" : compcode;
            string[] Defects = new string[] { };

            var stitch = objstitch.GetStitchDefectList(FromDate, ToDate, compcode, LineNo, StyleId);

            if (stitch.Count > 0)
            {

                var enData = from en in stitch
                             group en by new { } into g
                             select new
                             {
                                 Defects = string.Join(",", g.Select(i => i.AlterReason)),//.Distinct()
                             };
                Defects = enData.Single().Defects.Split(',');

            }

            var res = Defects.GroupBy(x => x)
                .Where(x => x.Key != "")
               .Select(x => new { Defects = x.Key, Times = x.Count() })
               .OrderByDescending(x => x.Times)
               .ToList();


            return Json(res);
        }

        [ResponseType(typeof(tblStitchEntry))]
        public IHttpActionResult GetStitchStyle(string ProdDate, string CompCode, int? LineID)
        {
            var Style = from _reason in objstitch.GetStitchStyle(ProdDate, CompCode, (int)(LineID == null ? 0 : LineID))
                        select new
                        {
                            Styleid = _reason.id,
                            StyleName = _reason.RemarkText
                        };

            return Json(Style);
        }

        [ResponseType(typeof(tblStitchEntry))]
        public IHttpActionResult GetLogintype(string Code, string CompCode)
        {
            List<tblStitchEntry> objStitch = new List<tblStitchEntry>();
            Employee_Data objEmp = new Employee_Data();
            var ret = objEmp.ProductionTabRoaming(Code);
            if (ret == 0 || ret == 4)
            {
                objStitch.Add(new tblStitchEntry
                {
                    LoginType = "END LINE"
                });
            }

            if (((CompCode == "GG192" || CompCode == "RC215" || CompCode == "RC215K") && ret == 0) || ret == 4)
            {
                objStitch.Add(new tblStitchEntry
                {
                    LoginType = "MID LINE"
                });
            }

            if (ret == 1 || ret == 4)
            {
                objStitch.Add(new tblStitchEntry
                {
                    LoginType = "ROVING"
                });
            }

            if (ret == 2 || ret == 4)
            {
                objStitch.Add(new tblStitchEntry
                {
                    LoginType = "FINISHING QC"
                });
            }

            if (ret == 3 || ret == 4)
            {
                objStitch.Add(new tblStitchEntry
                {
                    LoginType = "FINISHING QA"
                });
            }

            return Json(objStitch);
        }

        [HttpGet]
        public IHttpActionResult GetDefectList(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId, string TimeSlot)
        {

            string[] Defects = new string[] { };

            var stitch = objstitch.GetStitchSummaryEntry(compcode, LineNo, FromDate, ToDate, StyleId, TimeSlot, 1, "");

            //if (stitch.Count > 0)
            //{

            //    var enData = from en in stitch
            //                 group en by new { } into g
            //                 select new
            //                 {
            //                     Defects = string.Join(",", g.Select(i => i.AlterReason)),//.Distinct()
            //                 };
            //    Defects = enData.Single().Defects.Split(',');

            //}

            //var res = Defects.GroupBy(x => x)
            //    .Where(x => x.Key != "")
            //   .Select(x => new { Defects = x.Key, Times = x.Count(), DHU = objstitch.GetStitchSummary(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", x.Key).First().DHU.ToString("###0.00") })
            //   .OrderByDescending(x => x.Times)
            //   .ToList();


            return Json(stitch);
        }

        [HttpGet]
        public IHttpActionResult GetStitchLine(string ProdDate, string CompCode, string Floor = "")
        {
            if (ProdDate == "" || ProdDate == null)
                ProdDate = DateTime.Now.ToString("dd-MMM-yyyy");

            var Lines = objstitch.GetStitchLine(ProdDate, CompCode, Floor);
            return Json(Lines);
        }
    }
}
