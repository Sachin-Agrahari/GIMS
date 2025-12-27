using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess;
using EntityClass;
using GIMS.Models;

namespace GIMS.Controllers
{
    public class StyleDetailController : Controller
    {
        RichaERPDataContext rep = new RichaERPDataContext();
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        Style_Document objStyDoc = new Style_Document();
        // GET: /StyleDetail/
        public ActionResult Index()
        {
            return View();
        }

        //[OutputCache(Duration = 10, VaryByParam = "none")]
        public ActionResult GarmentImage(int? StyleId, int? upload, string Ctrl, string KeyNumber, int? Save)
        {
            if (StyleId == null)
                ViewBag.src = "/images/NoImageAvailable.jpg";
            else if (KeyNumber == "")
                ViewBag.src = "/ImageGenerator/getBOMimg2.aspx?StyleID=" + StyleId;
            else
            {
                ViewBag.src = "/ImageGenerator/getBOMimg2.aspx?Style=" + StyleId + "&Key_number=" + KeyNumber + "&Default=1";
                //  ViewBag.src = "/ImageGenerator/getBOMimg2.aspx?StyleID=" + StyleId;
                ViewBag.StyleId = StyleId;
            }

            ViewBag.OnClick = "";
            if (upload == null)
                ViewBag.upload = 1;
            else
            {
                ViewBag.upload = upload;
                if (upload == 0)
                {
                    ViewBag.OnClick = "onclick=OpenImage(" + StyleId + ",'" + KeyNumber + "')";
                }

            }
            if (Ctrl == "" || Ctrl == null)
            {
                ViewBag.Ctrl = "browse";
                ViewBag.imgCtrl = "imgbrowse";
            }
            else
            {
                ViewBag.Ctrl = Ctrl;
                ViewBag.imgCtrl = "img" + Ctrl;
            }

            if (Save != null)
                ViewBag.Save = Save;

            return View();
        }

        public ActionResult GarmentImageLarge(int? StyleId, string KeyNumber, int? ColourId, int? PrintId)
        {
            if (StyleId == null)
                ViewBag.src = "/images/NoImageAvailable.jpg";
            else if (KeyNumber == "")
                ViewBag.src = "/ImageGenerator/getBOMimg2.aspx?StyleID=" + StyleId;
            else
            {
                var Url = "/ImageGenerator/getBOMimg2.aspx?Style=" + StyleId + "&Key_number=" + KeyNumber + "&Default=1";
                if (PrintId != null)
                    Url += "&Print=" + PrintId;
                if (ColourId != null)
                    Url += "&Colour=" + ColourId;

                ViewBag.src = Url;
            }

            En_BuyerOrder _buyerOrder = objBuyerOrder.GetKeyStyleQtyData(KeyNumber, StyleId, ColourId, PrintId);

            var StyleString = _buyerOrder.StyleNO;
            if (VaildCheck.CheckLogin() == 1)
            {
                //var URL = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNumber + ",&StyleId=";
                var URL = "/BuyerOrder/StyleDetail?Key_number=" + KeyNumber + "";
                string s = "window.open('" + URL + "', 'popup_StyleDetail', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";


                General ObjG = new General();
                if (ObjG.GetAdmin() == 1)
                    StyleString = " <a href='#' onClick=\"" + s + "\" >" + StyleString + "</a>";


            }

            var Title = "Buyer: " + _buyerOrder.Buyer + ", Style: " + StyleString + ", Qty: " + _buyerOrder.OrderQty;
            if (ColourId != null && ColourId != 0)
                Title += ", Colour: " + _buyerOrder.Colour;
            if (PrintId != null && PrintId != 0)
                Title += ", Print: " + _buyerOrder.Print;
            if (_buyerOrder.Final_Ship_Date != null)
                Title += ", Ship. Date: " + (_buyerOrder.Final_Ship_Date == null ? "" : Convert.ToDateTime(_buyerOrder.Final_Ship_Date).ToString("dd-MMM-yyyy"));
            else
                Title += ", ExFact. Date: " + ((DateTime)_buyerOrder.MaxExFact).ToString("dd-MMM-yyyy");

            ViewBag.Title = Title;

            return View();
        }

        [HttpPost]
        public ActionResult SaveStyleImage(int StyleId, HttpPostedFileBase StyleGarmentImage)
        {
            StyleSpecsheet ObjSpec = new StyleSpecsheet();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                var fileName = "";
                if (StyleGarmentImage != null)
                {
                    string extension = Path.GetExtension(StyleGarmentImage.FileName);
                    if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                    {
                        sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                        return Content(sb.ToString());
                    }
                    Stream fs = StyleGarmentImage.InputStream;
                    BinaryReader br = new BinaryReader(fs);
                    byte[] bytes = br.ReadBytes((Int32)fs.Length);
                    ObjSpec.UpdateGarmentImage(bytes, StyleId);

                    //   fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(StyleGarmentImage, Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage"));
                }
                else
                {
                    sb.Append("Upload Garment Image");
                    return Content(sb.ToString());
                }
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


        public ActionResult ImageUploaderWithMark(string Ctrl)
        {

            // ViewBag.src = "/images/NoImageAvailable.jpg";



            if (Ctrl == "" || Ctrl == null)
            {
                ViewBag.Ctrl = "browse";
            }
            else
            {
                ViewBag.Ctrl = Ctrl;
            }


            return View();
        }

        public ActionResult GarmentImageColourWise(string KeyNumber, int? StyleId, int? ColourId, int? PrintId, int? upload, string Ctrl, int? Save)
        {
            if (StyleId == null)
                ViewBag.src = "/images/NoImageAvailable.jpg";
            else
            {
                ViewBag.src = "/ImageGenerator/getBOMimg2.aspx?Key_number=" + KeyNumber + "&Style=" + StyleId + "&Print=" + PrintId + "&Colour=" + ColourId + "&DTTM=" + DateTime.Now.Ticks.ToString();
            }

            ViewBag.KeyNumber = KeyNumber;
            ViewBag.StyleId = StyleId;
            ViewBag.ColourId = ColourId;
            ViewBag.PrintId = PrintId;

            ViewBag.OnClick = "";
            if (upload == null)
                ViewBag.upload = 1;
            else
            {
                ViewBag.upload = upload;
                if (upload == 0)
                {
                    ViewBag.OnClick = "onclick=OpenImage(" + StyleId + ",'" + KeyNumber + "','" + PrintId + "','" + ColourId + "')";
                }

            }
            if (Ctrl == "" || Ctrl == null)
            {
                ViewBag.Ctrl = "browse";
                ViewBag.imgCtrl = "imgbrowse";
            }
            else
            {
                ViewBag.Ctrl = Ctrl;
                ViewBag.imgCtrl = "img" + Ctrl;
            }

            if (Save != null)
                ViewBag.Save = Save;

            return View();
        }

        [HttpPost]
        public ActionResult SaveStyleColourWiseImage(string KeyNumber, int StyleId, int? Print, int? Colour, HttpPostedFileBase StyleGarmentImage)
        {
            style_specsheet_Color ObjSpec = new style_specsheet_Color();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (Print == null)
                    Print = 0;

                if (Colour == null)
                    Colour = 0;
                var fileName = "";
                if (StyleGarmentImage != null)
                {
                    string extension = Path.GetExtension(StyleGarmentImage.FileName);
                    if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper()
                        && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper()
                        && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper() && extension.Trim().ToUpper() != ".png".Trim().ToUpper())
                    {
                        sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                        return Content(sb.ToString());
                    }
                    Stream fs = StyleGarmentImage.InputStream;
                    BinaryReader br = new BinaryReader(fs);
                    byte[] bytes = br.ReadBytes((Int32)fs.Length);

                    style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == KeyNumber && w.StyleID == StyleId && w.PrintId == Print && w.ColourId == Colour));
                    if (item != null)
                    {
                        item.spec_Image = bytes;
                        item.DTTM = DateTime.Now;
                        rep.SubmitChanges();
                    }
                    else
                    {
                        ObjSpec.Key_Number = KeyNumber;
                        ObjSpec.StyleID = StyleId;
                        ObjSpec.PrintId = Print;
                        ObjSpec.ColourId = Colour;
                        ObjSpec.spec_Image = bytes;
                        ObjSpec.DTTM = DateTime.Now;
                        rep.style_specsheet_Colors.InsertOnSubmit(ObjSpec);
                        rep.SubmitChanges();
                    }
                    //ObjSpec.UpdateGarmentImage(bytes, StyleId);    
                    sb.Append("Upload Garment Image");
                }
                else
                {
                    sb.Append("Upload Garment Image");
                    return Content(sb.ToString());
                }

            }
            catch (Exception e)
            {
                sb.Append(e.Message);
            }

            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

       
        #region UploadBuyerStyleImage

        public ActionResult ViewUploadImage(string imgUrl)
        {
            string DocPath = "";
            string ID = "";
            ViewBag.imgUrl = imgUrl;
            var uri = new Uri(imgUrl);
            var queryParams = HttpUtility.ParseQueryString(uri.Query);
            string styleId = queryParams["Style"];
            string KeyNumber = queryParams["Key_number"];
            string DocumenttypeID = "14";
            DataTable dt = objStyDoc.GetUploadImage(styleId, KeyNumber, DocumenttypeID);
            
            foreach (DataRow row in dt.Rows)
            {
                DocPath += "/GIMS_Documents/BuyerStyleImage/" + KeyNumber + "/" + (row["DocPath"].ToString());
                ID += Convert.ToString(row["ID"]);
            }

            ViewBag.StyleID = styleId;
            ViewBag.KeyNumber = KeyNumber;
            ViewBag.DocPath = DocPath;
            ViewBag.ID = ID;
            return View();
        }

        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase file, string StyleID, string KeyNumber,string ID,string DocumentTypeID,string URL)
        {
            try
            {
                var res = objStyDoc.UploadImage(file, StyleID, KeyNumber, ID, DocumentTypeID, URL);
                if (res > 0)
                {
                    return Json(new { success = false, message = "Image Upload SuccessFully !!." });
                }
                else
                {
                    return Json(new { success = false, message = "Image upload failed." });
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Image upload failed." });
            }
        }

        #endregion UploadBuyerStyleImage

    }
}