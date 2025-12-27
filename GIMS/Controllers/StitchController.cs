using DataAccess;
using EntityClass;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class StitchController : Controller
    {
        //  Productions objProd = new Productions();     
        Line_Data objLine = new Line_Data();
        PremisesU objPremises = new PremisesU();
        Stitch objstitch = new Stitch();
        RichaERPDataContext rep = new RichaERPDataContext();
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        // GET: Stitch
        [Authorize]
        [OutputCache(Duration = 10, VaryByParam = "none")]
        public ActionResult Index(string CompCode, string Date)
        {

            if (Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Unit = objPremises.GetPremisesName(CompCode);
            //ViewBag.LineNo = new SelectList(objLine.GetLineNo(CompCode, "Sewing"), "id", "lineNo");
            List<SelectListItem> objShift = new List<SelectListItem>();
            objShift.Add(new SelectListItem { Text = "Day", Value = "Day" });
            objShift.Add(new SelectListItem { Text = "Evening", Value = "Evening" });
            ViewBag.Shift = objShift;

            ViewBag.LineNo = new SelectList(objLine.GetLineNo(CompCode, "Sewing"), "id", "lineNo");
            ViewBag.RejectReamrk = new SelectList(objstitch.GetRejectReason("Reject"), "ReasonReject", "RemarkText");
            ViewBag.AlterReamrk = new SelectList(objstitch.GetRejectReason("Alter"), "ReasonReject", "RemarkText");

            tblStitchEntry _stitch = objstitch.GetLastEntryStitch(CompCode, "", Date, "");
            _stitch.CompCode = CompCode;

            if (_stitch != null)
            {
                ViewBag.LastEntry = "Last Entry - " + objstitch.GetLastEntryStitch(CompCode, "", Date, "").Line_no
                   + " (" + objstitch.GetLastEntryStitch(CompCode, "", Date, "").Qty + "), Time-" + objstitch.GetLastEntryStitch(CompCode, "", Date, "").Entry_DT.ToString("HH:mm");
            }
            else
                ViewBag.LastEntry = "";
            //  ViewBag.TotalQty = objstitch.GetLastEntryStitch(CompCode, "", Date, "").TotalQty;
            return View(_stitch);

        }

        [HttpPost]
        public ActionResult Index(tblStitchEntry _tblStitchEntry, string AlterimageData, string RejectimageData)///, HttpPostedFileBase RejectFile, HttpPostedFileBase AlterFile)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == _tblStitchEntry.Key_Number && w.StyleID == _tblStitchEntry.Style
                    && w.PrintId == _tblStitchEntry.PrintID && w.ColourId == _tblStitchEntry.ColourID));

                if (item == null)
                {
                    sb.Append("Upload style image as per colour.");
                    return Content(sb.ToString());
                }

                var AlterfileName = "";
                if (_tblStitchEntry.Stype == 2)
                {

                    if (_tblStitchEntry.AlterReasonS.Length == 0)
                    {
                        sb.Append("Select Alter Reason");
                        return Content(sb.ToString());
                    }
                    _tblStitchEntry.AlterReason = string.Join(",", _tblStitchEntry.AlterReasonS);
                    if (AlterimageData != "")
                    {
                        AlterfileName = "Alter_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";
                        string fileNameWitPath = Path.Combine(Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Alter"), AlterfileName);

                        using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                byte[] data = Convert.FromBase64String(AlterimageData);
                                bw.Write(data);
                                bw.Close();
                            }
                            fs.Close();
                        }
                    }
                    //else
                    //{
                    //    sb.Append("Upload Alter Image");
                    //    return Content(sb.ToString());
                    //}
                }

                var RejectfileName = "";
                if (_tblStitchEntry.Stype == 4)
                {
                    if (_tblStitchEntry.ReasonReject == "" || _tblStitchEntry.ReasonReject == null)
                    {
                        sb.Append("Select Reject Reason");
                        return Content(sb.ToString());
                    }

                    if (RejectimageData != "")
                    {
                        RejectfileName = "Reject_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";
                        string fileNameWitPath = Path.Combine(Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Reject"), RejectfileName);

                        using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                byte[] data = Convert.FromBase64String(AlterimageData);
                                bw.Write(data);
                                bw.Close();
                            }
                            fs.Close();
                        }
                    }
                    else
                    {
                        sb.Append("Upload Reject Image");
                        return Content(sb.ToString());
                    }
                }

                if (_tblStitchEntry.Stype == 1)
                {
                    if (_tblStitchEntry.Operator == 0 && DateTime.Now > CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 10:00:00")))
                    {
                        sb.Append("Enter Operator");
                        return Content(sb.ToString());
                    }
                }
                //var fileName = "";
                //if (_tblStitchEntry.Stype == 4)
                //{
                //    if (RejectFile != null)
                //    {
                //        string extension = Path.GetExtension(RejectFile.FileName);
                //        if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".png".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                //        {
                //            sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                //            return Content(sb.ToString());
                //        }
                //        fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(RejectFile, Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage"));
                //    }
                //    else
                //    {
                //        sb.Append("Upload Garment Image");
                //        return Content(sb.ToString());
                //    }
                //}
                //var AlterfileName = "";
                //if (_tblStitchEntry.Stype == 2)
                //{
                //    if (AlterFile != null)
                //    {
                //        string extension = Path.GetExtension(AlterFile.FileName);
                //        if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".png".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                //        {
                //            sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                //            return Content(sb.ToString());
                //        }
                //        AlterfileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(AlterFile, Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage"));
                //    }
                //    else
                //    {
                //        sb.Append("Upload Garment Image");
                //        return Content(sb.ToString());
                //    }
                //}

                // objstitch.InsertStitchEntry(CompCode, Line_No, Style, Line, Key_Number, Date, Slot, Colour, Print, Size, Desc, RejectReason, RejectRemark, Stype, fileName);
                if (_tblStitchEntry.Stype == 3)
                    _tblStitchEntry.AlterPassDate = _tblStitchEntry.ProdDate;

                sb.Append(objstitch.InsertStitchEntry(_tblStitchEntry.CompCode.ToUpper(), _tblStitchEntry.Line_no, _tblStitchEntry.Style, _tblStitchEntry.Line, _tblStitchEntry.Key_Number
                , _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy"), _tblStitchEntry.Shift, _tblStitchEntry.ColourID, _tblStitchEntry.PrintID, _tblStitchEntry.Size
                , _tblStitchEntry.Descr, _tblStitchEntry.ReasonReject, _tblStitchEntry.ReasonRemark, _tblStitchEntry.Stype, RejectfileName, _tblStitchEntry.AlterReason
                , _tblStitchEntry.AlterRemark, AlterfileName, _tblStitchEntry.UserName, _tblStitchEntry.Operator, _tblStitchEntry.Party, _tblStitchEntry.AlterPassDate.ToString("dd-MMM-yyyy")
                , _tblStitchEntry.OTOperator, _tblStitchEntry.OBOperation, _tblStitchEntry.LoginType, _tblStitchEntry.AlterPassFileName, _tblStitchEntry.AlterID, _tblStitchEntry.OT_Hour,"","",0));

            }
            catch (Exception e)
            {
                sb.Append(e.Message);
            }
            return Content(sb.ToString());
            //return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult SaveStitch(tblStitchEntry _StitchData)
        [HttpPost]
        public ActionResult SaveStitch(int Style, string Key_Number, string CompCode
       , string Line_No, int Line, string Date, string Slot, int Colour, int Print
       , string Size, string Desc, HttpPostedFileBase GarmentImage
       , string RejectReason, string RejectRemark, int Stype)
        {
            //HttpPostedFileBase GarmentImage;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                var fileName = "";
                if (Stype == 4)
                {
                    if (GarmentImage != null)
                    {
                        string extension = Path.GetExtension(GarmentImage.FileName);
                        if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                        {
                            sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                            return Content(sb.ToString());
                        }
                        fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(GarmentImage, Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage"));
                    }
                    else
                    {
                        sb.Append("Upload Garment Image");
                        return Content(sb.ToString());
                    }
                }

                //   objstitch.InsertStitchEntry(CompCode, Line_No, Style, Line, Key_Number, Date, Slot, Colour, Print, Size, Desc, RejectReason, RejectRemark, Stype, fileName);
                //objstitch.InsertStitchEntry(_StitchData.CompCode, _StitchData.Line_no, _StitchData.Style, _StitchData.Line, _StitchData.Key_Number, _StitchData.Entry_DT.ToString("dd-MMM-yyyy")
                //    , _StitchData.Slot, _StitchData.ColourID, _StitchData.PrintID, _StitchData.Size, _StitchData.Descr, _StitchData.ReasonReject, _StitchData.ReasonRemark, _StitchData.Stype, fileName);

                sb.Append("Record save successfully");
            }
            catch (Exception e)
            {
                sb.Append(e.Message);
            }
            //   return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
            //  return Content(sb.ToString());
            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetTodayEntry(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size, string LoginType)
        {
            var enData = from en in objstitch.GetStitchEntry(unitData, compcode, LineNo, Date, Date, style, Colour, Print, Desc, Size, "", LoginType)
                             // where (en.Style == style || style == 0)
                         group en by new { en.CompCode, en.Operator } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             Pass = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
                             Alter = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)),
                             AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
                             Operator = g.Key.Operator == null ? 0 : g.Key.Operator,
                         };

            return Json(enData);
        }


        public JsonResult GetRejectReason(string Type)
        {
            Type = "Alter";
            var Reason = from _reason in objstitch.GetRejectReason(Type)
                         select new
                         {
                             Reason = _reason.ReasonReject
                         };

            return Json(Reason);
        }

        public ActionResult GetStitchReport(string CompCode, string Date, string Line)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.Line = Line != null ? Line : "";
            ViewBag.Unit = objPremises.GetPremisesName(CompCode);
            ViewBag.Date = Date != "" ? Date : DateTime.Now.ToString("dd-MMM-yyyy");
            return View();
        }


        public ActionResult GetStitchReportData(string compcode, string FromDate, string ToDate, string Line)
        {
            
            string search1 = Request.QueryString["search[value]"];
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
                             Total = g.Sum(pc => pc.Pass) + g.Sum(pc => (pc.Alter)) + g.Sum(pc => pc.Reject),
                             Pass = g.Sum(pc => (pc.Pass)),
                             Alter = g.Sum(pc => (pc.Alter)),
                             AlterPass = g.Sum(pc => pc.AlterPass),
                             Reject = g.Sum(pc => pc.Reject),
                             Defects = string.Join(",", g.Select(i => i.AlterReason).Distinct()),
                             Total_Defects = g.Sum(pc => (pc.Alter)),
                             Line_no = g.Key.Line_no,
                             LineAliasN = g.Key.LineAlias,
                         };

            var result = from c in enData
                         select new string[] {
                           Convert.ToString(c.compcode),
                           Convert.ToString(c.ProdDate.ToString("dd-MMM-yyyy")),
                           Convert.ToString(c.LineAlias),
                           Convert.ToString(c.Buyer),
                           Convert.ToString(c.StyleNo),
                           Convert.ToString(c.Slot),
                           Convert.ToString(c.Total),
                           Convert.ToString(c.Pass),
                           Convert.ToString(c.Alter ) ,
                           Convert.ToString(c.AlterPass ),
                           Convert.ToString(c.Reject),

                           Convert.ToString(c.Total_Defects) ,
                           Convert.ToString( (c.Total_Defects == 0 ? "" : (c.Total_Defects *100/c.Total).ToString())),
                           Convert.ToString(c.Defects),
                           Convert.ToString(c.ProdDate.ToString("dd-MMM-yyyy") + "-" + c.StyleNo),//FromDate !=  ToDate ? c.ProdDate.ToString("dd-MMM-yyyy") : "" +
                           Convert.ToString(c.Style),
                           Convert.ToString(c.Line_no),
                            Convert.ToString(c.LineAliasN)
             };

            return Json(new
            {
                aaData = result
            }, JsonRequestBehavior.AllowGet);
        }


        public FileResult StitchDetailDownloadExcel(string compcode, string FDate, string TDate, string LineNo, int? StyleID)
        {
            if (StyleID != null)
                FDate = "";

            var enData = from en in objstitch.GetStitchEntry(1, compcode, LineNo, FDate, TDate, StyleID, null, null, "", "", "", "")
                         select new
                         {
                             N_CompCode = en.N_CompCode,
                             StyleNo = en.StyleNo,
                             Key_Number = en.Key_Number,
                             Line_no = en.Line_no,
                             Slot = en.Slot,
                             Colour = en.Colour,
                             Print = en.Print,
                             Descr = en.Descr,
                             Size = en.Size,
                             Pass = en.Pass,
                             AlterPCS = en.Alter,
                             AlterReason = en.AlterReason,
                             AlterPass = en.AlterPass,
                             Reject = en.Reject,
                             RejectReason = en.ReasonReject,
                             Entry_DT = en.Entry_DT.ToString("dd-MMM-yyyy HH:mm:ss"),
                         };

            ExcelPackage Ep = new ExcelPackage();
            ExcelWorksheet Sheet = Ep.Workbook.Worksheets.Add("Report");
            Sheet.Cells["A1"].Value = "Unit";
            Sheet.Cells["B1"].Value = "Style";
            Sheet.Cells["C1"].Value = "Line";
            Sheet.Cells["D1"].Value = "Slot";
            Sheet.Cells["E1"].Value = "Colour";
            Sheet.Cells["F1"].Value = "Print";
            Sheet.Cells["G1"].Value = "Description";
            Sheet.Cells["H1"].Value = "Size";
            Sheet.Cells["I1"].Value = "Pass";
            Sheet.Cells["J1"].Value = "Alter PCS";
            Sheet.Cells["K1"].Value = "Alter Remark";
            Sheet.Cells["L1"].Value = "Alter Pass";
            Sheet.Cells["M1"].Value = "Reject PCS";
            Sheet.Cells["N1"].Value = "Reject Remark";
            Sheet.Cells["O1"].Value = "Entry Time";

            int row = 2;
            foreach (var item in enData)
            {
                Sheet.Cells[string.Format("A{0}", row)].Value = item.N_CompCode;
                Sheet.Cells[string.Format("B{0}", row)].Value = item.StyleNo;
                Sheet.Cells[string.Format("C{0}", row)].Value = item.Line_no;
                Sheet.Cells[string.Format("D{0}", row)].Value = item.Slot;
                Sheet.Cells[string.Format("E{0}", row)].Value = item.Colour;
                Sheet.Cells[string.Format("F{0}", row)].Value = item.Print;
                Sheet.Cells[string.Format("G{0}", row)].Value = item.Descr;
                Sheet.Cells[string.Format("H{0}", row)].Value = item.Size;
                Sheet.Cells[string.Format("I{0}", row)].Value = item.Pass;
                Sheet.Cells[string.Format("J{0}", row)].Value = item.AlterPCS;
                Sheet.Cells[string.Format("K{0}", row)].Value = item.AlterReason;
                Sheet.Cells[string.Format("L{0}", row)].Value = item.AlterPass;
                Sheet.Cells[string.Format("M{0}", row)].Value = item.Reject;
                Sheet.Cells[string.Format("N{0}", row)].Value = item.RejectReason;
                Sheet.Cells[string.Format("O{0}", row)].Value = item.Entry_DT;
                row++;
            }


            Sheet.Cells["A:AZ"].AutoFitColumns();

            var memoryStream = new MemoryStream();

            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment; filename=Report.xlsx");
            Ep.SaveAs(memoryStream);
            memoryStream.WriteTo(Response.OutputStream);
            Response.Flush();
            Response.End();





            return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Report.xlsx");

            //string handle = Guid.NewGuid().ToString();

            //using (MemoryStream memoryStream = new MemoryStream())
            //{
            //    Ep.SaveAs(memoryStream);
            //    memoryStream.Position = 0;
            //    TempData[handle] = memoryStream.ToArray();
            //}

            //// Note we are returning a filename as well as the handle
            //return new JsonResult()
            //{
            //    Data = new { FileGuid = handle, FileName = "Report.xlsx" }
            //};
        }

        public ActionResult GetStitchReportDataDetail(string compcode, string Date)
        {

            var enData = from en in objstitch.GetStitchEntry(1, compcode, "", Date, Date, null, null, null, "", "", "", "")
                         select new
                         {
                             N_CompCode = en.N_CompCode,
                             StyleNo = en.StyleNo,
                             Key_Number = en.Key_Number,
                             Line_no = en.Line_no,
                             Slot = en.Slot,
                             Colour = en.Colour,
                             Print = en.Print,
                             Descr = en.Descr,
                             Size = en.Size,
                             Pass = en.Pass,
                             AlterPCS = en.Alter,
                             AlterReason = en.AlterReason,
                             AlterPass = en.AlterPass,
                             Reject = en.Reject,
                             RejectReason = en.ReasonReject,
                             Entry_DT = en.Entry_DT.ToString("dd-MMM-yyyy HH:mm:ss"),
                         };

            return Json(enData);
            //return Json(new
            //{
            //    aaData = enData
            //}, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetUnitDHU(string compcode, string FromDate, string ToDate, string LineNo)
        {

            var enData = from en in objstitch.GetStitchEntry(1, compcode, LineNo, FromDate, ToDate, null, null, null, "", "", "", "")
                         group en by new { } into g
                         select new
                         {
                             //compcode = g.Key.CompCode,                            
                             Total = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)) + g.Sum(pc => (pc.Alter == 1 ? 1 : 0)) + g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Pass = g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
                             Alter = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)),
                             AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Total_Defects = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)),
                             DHU = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)) * 100.0
                                    / (g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)) + g.Sum(pc => (pc.Alter == 1 ? 1 : 0)) + g.Sum(pc => (pc.Reject == 1 ? 1 : 0)))
                         };

            return Json(new
            {
                aaData = enData
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLineNo(string compcode, string FromDate, string ToDate)
        {
            //var stitch = objstitch.GetStitchEntry(1, compcode, "", FromDate, ToDate, null, null, null, "", "");

            //var enData = from en in stitch
            //             group en by new { en.Line_no, en.Line } into g
            //             select new
            //             {
            //                 Line = g.Key.Line,
            //                 Line_no = g.Key.Line_no
            //             };

            var enData = from en in rep.OL_StitchEntries.Where(x => (x.CompCode == compcode && x.ProdDate >= CommonModule.ConvertStringToDate(FromDate) && x.ProdDate <= CommonModule.ConvertStringToDate(ToDate)))
                         group en by new { en.Line, en.Line_no } into g
                         select new
                         {
                             Line = g.Key.Line,
                             Line_no = g.Key.Line_no
                         };

            return Json(enData.OrderBy(x => x.Line_no));
        }

        public JsonResult GetStyle(string compcode, string FromDate, string ToDate, string LineNo)
        {
            // var stitch = objstitch.GetStitchEntry(1, compcode, LineNo, FromDate, ToDate, null, null, null, "", "");

            var enData = from en in rep.OL_StitchEntries.Where(x => (x.CompCode == compcode && x.ProdDate >= CommonModule.ConvertStringToDate(FromDate) && x.ProdDate <= CommonModule.ConvertStringToDate(ToDate) && (x.Line_no == LineNo || LineNo == "")))
                         join style in rep.STYLEs on en.Style equals style.id
                         group en by new { en.Style, style.STYLENO } into g
                         select new
                         {
                             StyleId = g.Key.Style,
                             StyleNo = g.Key.STYLENO
                         };

            return Json(enData.OrderBy(x => x.StyleNo));
        }

        public ActionResult GetStitchAlterReasonSummary(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId, string AlterReason, int Summary)
        {
            ViewBag.CompCode = compcode;
            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;
            ViewBag.LineNo = LineNo;
            ViewBag.StyleId = StyleId;
            ViewBag.AlterReason = AlterReason;
            ViewBag.Summary = Summary;
            return View();
        }

        public ActionResult GetStitchAlterReasonSummaryData(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId, string AlterReason)
        {
            var stitch = objstitch.GetStitchSummary(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", AlterReason, "");

            var enData = from en in stitch
                         select new
                         {
                             ProdDate = en.ProdDate.ToString("dd-MMM-yyyy"),
                             Pass = en.Pass,//.Distinct()
                             Alter = en.Alter,//.Distinct()
                             DHU = (en.Alter * 100.0 / en.Pass).ToString("###0.00")
                         };

            return Json(new { aaData = enData.ToArray() }, JsonRequestBehavior.AllowGet);

            //var result = from c in stitch
            //             select new string[] {
            //                c.ProdDate.ToString("dd-MMM-yyyy") ,
            //               Convert.ToString(c.Pass)
            // };
            //return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);

        }


        public ActionResult GetStitchAlterReasonDetailData(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId, string AlterReason)
        {
            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();
            var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
            var sortColumnDir = Request.Form.GetValues("order[0][dir]").FirstOrDefault();
            var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;


            var stitch = objstitch.GetStitchEntry(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", AlterReason, "");//.Where(x => (x.AlterReason != "" || x.AlterReason != ""));

            var enData = from en in stitch//en.Slot,
                         group en by new { en.ProdDate, en.N_CompCode, en.StyleNo, en.Style, en.Key_Number, en.Line_no, en.Descr, en.ReasonReject } into g//, en.Colour,  en.Print, en.AlterReason
                         select new
                         {
                             N_CompCode = g.Key.N_CompCode,
                             ProdDate = g.Key.ProdDate.ToString("dd-MMM-yyyy"),
                             StyleNo = g.Key.StyleNo,
                             Style = g.Key.Style,
                             Key_Number = g.Key.Key_Number,
                             Line_no = g.Key.Line_no,
                             // Slot = g.Key.Slot,
                             Colour = "",// g.Key.Colour,
                             Print = "",//g.Key.Print,
                             Descr = g.Key.Descr,
                             //   Size = g.Key.Size,
                             Pass = g.Sum(x => x.Pass) - g.Sum(x => x.AlterPass),
                             AlterPCS = g.Sum(x => x.Alter),
                             AlterReason = "",// g.Key.AlterReason,
                             AlterPass = g.Sum(x => x.AlterPass),
                             Reject = g.Sum(x => x.Reject),
                             RejectReason = g.Key.ReasonReject,
                             Entry_DT = g.Max(x => x.Entry_DT).ToString("dd-MMM-yyyy HH:mm:ss")
                         };

            int recordsTotal = 0;
            recordsTotal = enData.Count();
            var data = pageSize == -1 ? enData.ToList() : enData.Skip(skip).Take(pageSize).ToList();

            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
            //  return Json(new { aaData = enData.ToArray() }, JsonRequestBehavior.AllowGet);          

        }


        public ActionResult GetAlterReasonGraph(string compcode, string FromDate, string ToDate, string LineNo, int? StyleId)//, string GraphDefactType
        {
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
                //if (GraphDefactType == "Defacts")
                //{
                //    var enData = from en in stitch
                //                 group en by new { } into g
                //                 select new
                //                 {
                //                     Defects = string.Join(",", g.Select(i => i.AlterReason).Distinct()),
                //                 };
                //    Defects = enData.Single().Defects.Split(',');
                //}
                //if (GraphDefactType == "Line")
                //{
                //    var enData = from en in stitch
                //                 select new
                //                 {
                //                     Defects = en.Line_no,
                //                 };
                //    Defects = enData.Cast<string>().ToArray();

                //}
            }

            var res = Defects.GroupBy(x => x)
                .Where(x => x.Key != "")
               .Select(x => new { Defects = x.Key, Times = x.Count(), DHU = objstitch.GetStitchSummary(1, compcode, LineNo, FromDate, ToDate, StyleId, null, null, "", "", x.Key, "").First().DHU.ToString("###0.00") })
               .OrderByDescending(x => x.Times)
               .ToList();

            return Json(new
            {
                aaData = res
            }, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult AlterReasonGraph()
        {

            return PartialView("_AlterReasonGraph");
        }


        public ActionResult GetStitchStyleDetail(string compcode, string FromDate, string LineNo, int? StyleId)
        {
            ViewBag.CompCode = compcode;
            ViewBag.FromDate = FromDate;
            ViewBag.LineNo = LineNo;
            ViewBag.StyleId = StyleId;
            return View();
        }

        public ActionResult GetStitchStylHrData(string compcode, string FromDate, string LineNo, int? StyleId)
        {

            var stitch = objstitch.GetStitchEntry(1, compcode, LineNo, FromDate, FromDate, StyleId, null, null, "", "", "", "").OrderBy(x => x.HourNo);//.Where(x => (x.AlterReason != "" || x.AlterReason != ""));

            var enData = from en in stitch
                         group en by new { en.ProdDate, en.N_CompCode, en.StyleNo, en.Style, en.Key_Number, en.Line_no, en.Descr, en.HourNo } into g
                         select new
                         {
                             N_CompCode = g.Key.N_CompCode,
                             ProdDate = g.Key.ProdDate.ToString("dd-MMM-yyyy"),
                             StyleNo = g.Key.StyleNo,
                             Style = g.Key.Style,
                             Key_Number = g.Key.Key_Number,
                             Line_no = g.Key.Line_no,
                             HourNo = "HOUR " + g.Key.HourNo,
                             SrNo = g.Key.HourNo,
                             Descr = g.Key.Descr,
                             Checked = g.Count(),
                             Pass = g.Sum(x => x.Pass) - g.Sum(x => x.AlterPass),
                             AlterPCS = g.Sum(x => x.Alter),
                             AlterPass = g.Sum(x => x.AlterPass),
                             Reject = g.Sum(x => x.Reject),
                             DHU = (g.Sum(x => x.Alter) * 100.0 / (g.Sum(x => x.Pass))).ToString("###0.00")
                         };

            // int recordsTotal = 0;
            // recordsTotal = enData.Count(); 

            //return Json(new { draw = enData, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = enData });
            return Json(new { aaData = enData.ToArray() }, JsonRequestBehavior.AllowGet);

        }
        
        public ActionResult DefectList(string CompCode, string FromDate, string ToDate, string Line, int StyleID, string TimeSlot)
        {
            ViewBag.CompCode = CompCode;
            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;
            ViewBag.Line = Line;
            ViewBag.StyleID = StyleID;
            ViewBag.TimeSlot = TimeSlot;
            return View();
        }

        public ActionResult ProdDashBoard(string CompCode, string Date, string Line, int StyleID=0, int ChangeUnit=0, int refreshTime = 0)
        {
            if (Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Line = Line;
            ViewBag.ChangeUnit = ChangeUnit;
            ViewBag.refreshTime = refreshTime;
            return View();
        }

        public ActionResult ProdDashBoard_Small(string CompCode, string Date, string Line, int StyleID = 0, int ChangeUnit = 0, int refreshTime = 0)
        {
            if (Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Line = Line;
            ViewBag.ChangeUnit = ChangeUnit;
            ViewBag.refreshTime = refreshTime;
            return View();
        }

        public ActionResult ProdDashBoard_UnitTotal(string CompCode, string Date,Boolean isAdmin=false)
        {
            if (Date == null || Date == "")
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.isAdmin = isAdmin;
            return View();
        }


        public ActionResult ProdDashBoard_TV(string CompCode, string Date, string Line, int StyleID = 0, int ChangeUnit = 0, int refreshTime = 0)
        {
            if (Date == null || Date == "")
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Line = Line;
            ViewBag.ChangeUnit = ChangeUnit;
            ViewBag.refreshTime = refreshTime;
            return View();
        }

        public ActionResult MultipleLayout(string CompCode, string Date, string Line)
        {
            if (Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.Date = Date;
            ViewBag.CompCode = CompCode.ToUpper();
            ViewBag.Line = Line; 

            return View();
        }

    }
}