using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace Vgems_WebApi.Controllers
{

    public class BuyerOrderController : ApiController
    {
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        RichaERPDataContext rep = new RichaERPDataContext();

        [HttpGet]
        public IHttpActionResult GetOrderSizes(string Key_number, int Style)
        {
            var EOD_Size = from EOD in objBuyerOrder.GetStyleSize(Key_number, Style)
                           select new
                           {
                               Size = EOD.Size
                           };

            return Ok(EOD_Size);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetStyleQtyDataList")]
        public IHttpActionResult GetStyleQtyDataList(string Key_number)
        {
            var EOD_Size = from EOD in objBuyerOrder.GetStyleQtyDataList(Key_number)
                           select EOD;

            return Ok(EOD_Size);
        }

        [HttpGet]
        public byte[] GetStyleImageColourWise(string Key_number, int Style, int Print, int Colour)
        {
            try
            {
                byte[] b = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == Key_number
                            && w.StyleID == Style && w.PrintId == Print && w.ColourId == Colour)).spec_Image.ToArray();  // You can use your own method over here.      

                return b;
            }
            catch
            {
                return null;
            }
        }

        private string ConvertDataTableToJson(DataTable dataTable)
        {
            string jsonString = string.Empty;

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                jsonString = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
            }

            return jsonString;
        }
        public class DataTableResponse
        {
            public int draw { get; set; }
            public long recordsTotal { get; set; }
            public int recordsFiltered { get; set; }
            public object[] data { get; set; }
            public string error { get; set; }
        }

        //  [HttpGet]
        //  public object SearchStyle(string Style, string CustomStyle, string Fabric, string SearchType)
        //  {
        //      BuyerOrder_Data objMenu = new BuyerOrder_Data();
        //      // return objMenu.GridStyle(Style, CustomStyle, Fabric, "1019");
        //      var draw = HttpContext.Current.Request.Form["draw"];
        //      var start = HttpContext.Current.Request.Form["start"];
        //      var length = HttpContext.Current.Request.Form["length"];
        //      var sortColumn = HttpContext.Current.Request.Form["columns[" + HttpContext.Current.Request.Form["order[0][column]"] + "][name]"];
        //      var sortColumnDir = HttpContext.Current.Request.Form["order[0][dir]"];
        //      var searchValue = HttpContext.Current.Request.Form["search[value]"];
        //      int pageSize = length != null ? Convert.ToInt32(length) : 0;
        //      int skip = start != null ? Convert.ToInt32(start) : 0;
        //var products = objMenu.GridStyle(Style, CustomStyle, Fabric, "1019");

        //      int recordsTotal = 0;
        //      recordsTotal = enData.First().FilterTotalCount;
        //      var data = enData.ToList();




        //      return new DataTableResponse
        //      {
        //          recordsTotal = products.Count(),
        //          recordsFiltered = 10,
        //          data = products.Take(10).ToArray()
        //      };
        //  }

        [HttpPost]
        public object SearchStyle(string Style, string CustomStyle, string Fabric, string SearchType, string UserName)
        {
            BuyerOrder_Data objMenu = new BuyerOrder_Data();
            //var start = int.Parse(HttpContext.Current.Request.Form["start"]);

            var draw = HttpContext.Current.Request.Form["draw"];
            var start = HttpContext.Current.Request.Form["start"];
            var length = HttpContext.Current.Request.Form["length"];
            var sortColumn = HttpContext.Current.Request.Form["columns[" + HttpContext.Current.Request.Form["order[0][column]"] + "][name]"];
            var sortColumnDir = HttpContext.Current.Request.Form["order[0][dir]"];
            var searchValue = HttpContext.Current.Request.Form["search[value]"];
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            var products = objMenu.GridStyle(Style, CustomStyle, Fabric, "1019");
            var result = new
            {
                draw = HttpContext.Current.Request.Form["draw"],
                recordsTotal = products.Count,
                recordsFiltered = products.Count,
                data = products.Skip(skip).Take(10).ToList()
            };

            return result;
        }

        //[HttpGet]
        //public List<Dictionary<string, object>> SearchStyle(string Style, string CustomStyle, string Fabric, string SearchType)
        //{
        //    BuyerOrder_Data objMenu = new BuyerOrder_Data();
        //   // return objMenu.GridStyle(Style, CustomStyle, Fabric, "1019");

        //    return Json(new { aaData = objMenu.GridStyle(Style, CustomStyle, Fabric, "1019").ToArray() }, JsonRequestBehavior.AllowGet)

        //}


        [HttpGet]
        [Route("api/BuyerOrder/GetFR_KeyStyleCost")]
        public En_BuyerOrder GetFR_KeyStyleCost(string KEY_NUMBER)
        {
            return objBuyerOrder.GetFR_KeyStyleCost(KEY_NUMBER);
        }

        //api/BuyerOrder/SetDefaultStyle?Key_Number=&LoginName=
        [HttpGet]
        [Route("api/BuyerOrder/SetDefaultStyle")]
        public int SetDefaultStyle(string Key_Number, string LoginName)
        {
            objBuyerOrder.SetDefaultStyle(Key_Number, LoginName);
            return 1;

        }

        //api/BuyerOrder/NotificationStyle?Key_Number=&val=
        [HttpGet]
        [Route("api/BuyerOrder/NotificationStyle")]
        public int NotificationStyle(string Key_Number, int val)
        {
            objBuyerOrder.NotificationStyle(Key_Number, val);
            return 1;

        }

        [HttpGet]
        [Route("api/BuyerOrder/BuyerOrderLeftOverData")]
        public IHttpActionResult BuyerOrderLeftOverData(string KeyNumber, string MatType)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.GetStyleLeftOverData(KeyNumber, MatType);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/BuyerOrder/GetStyleLeftOverParty")]
        public IHttpActionResult GetStyleLeftOverParty(string KeyNumber, string MatType, string MatID, string AccType, string Size, string colour, string print, string Quality, string process)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.GetStyleLeftOverParty(KeyNumber, MatType, MatID, AccType, Size, colour, print, Quality, process);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetStyleLeftOverClosing")]
        public IHttpActionResult GetStyleLeftOverClosing(string UserID, int ViewAll,string MatType,int ShippedOnly)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.GetStyleLeftOverClosing(UserID, ViewAll, MatType, ShippedOnly);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetStyleCutFinalAvg")]
        public IHttpActionResult GetStyleCutFinalAvg(string CompCode)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.SP_CutAvg_Closing(CompCode);
            return Ok(Data);
        }
         
        [HttpGet]
        [Route("api/BuyerOrder/GetLogHistory")]
        public IHttpActionResult GetLogHistory(string FromDate,string ToDate, string ReportType, string SubGroup, string BuyerId, string StyleId, string KeyNumber)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.LogHistory(FromDate, ToDate,  ReportType,  SubGroup, BuyerId, StyleId, KeyNumber);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetStyleColourWiseList")]
        public IHttpActionResult GetStyleColourWiseList(string KEY_NUMBER)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();

            var Data = ObjBuyerOrder.StyleColourWiseList(KEY_NUMBER);
            return Ok(Data);
        }
        public HttpResponseMessage PostFormData([FromBody]tblStitchEntry _tblspecsheet)
        {

            style_specsheet_Color ObjSpec = new style_specsheet_Color();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                //var Key_Number = HttpContext.Current.Request.Form["Key_Number"];
                //var StyleID = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["StyleID"]);
                //var ColourId = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["ColourId"]);
                //var PrintId = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["PrintId"]);
                //var image = HttpContext.Current.Request.Form["image"];


                if (_tblspecsheet.AlterimageData != null)
                {
                    byte[] bytes = Convert.FromBase64String(_tblspecsheet.AlterimageData.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "").Replace("data:image/jpg;base64,", "").Replace("'", ""));
                    style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == _tblspecsheet.Key_Number
                        && w.StyleID == _tblspecsheet.Style && w.PrintId == _tblspecsheet.PrintID && w.ColourId == _tblspecsheet.ColourID));
                    if (item != null)
                    {
                        item.spec_Image = bytes;
                        item.DTTM = DateTime.Now;
                        rep.SubmitChanges();
                    }
                    else
                    {
                        ObjSpec.Key_Number = _tblspecsheet.Key_Number;
                        ObjSpec.StyleID = _tblspecsheet.Style;
                        ObjSpec.PrintId = _tblspecsheet.PrintID;
                        ObjSpec.ColourId = _tblspecsheet.ColourID;
                        ObjSpec.spec_Image = bytes;
                        ObjSpec.DTTM = DateTime.Now;
                        rep.style_specsheet_Colors.InsertOnSubmit(ObjSpec);
                        rep.SubmitChanges();
                    }

                    return Request.CreateResponse(HttpStatusCode.OK);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error");
                }


            }
            catch (System.Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e);
            }


            // Check if the request contains multipart/form-data.
            //if (!Request.Content.IsMimeMultipartContent())
            //{
            //    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            //}

            // string root = HttpContext.Current.Server.MapPath("~/App_Data");
            // var provider = new MultipartFormDataStreamProvider(root);
            // await Request.Content.ReadAsMultipartAsync(provider);


            //style_specsheet_Color ObjSpec = new style_specsheet_Color();
            //System.Text.StringBuilder sb = new System.Text.StringBuilder();
            //try
            //{
            //    var Key_Number = HttpContext.Current.Request.Form["Key_Number"];
            //    var StyleID = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["StyleID"]);
            //    var ColourId = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["ColourId"]);
            //    var PrintId = CommonModule.ConvertStringToInt(HttpContext.Current.Request.Form["PrintId"]);
            //    var image = HttpContext.Current.Request.Form["image"];


            //    if (image != null)
            //    {
            //        byte[] bytes = Convert.FromBase64String(image.Replace("data:image/png;base64,","").Replace("'",""));
            //        style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == Key_Number && w.StyleID == StyleID && w.PrintId == PrintId && w.ColourId == ColourId));
            //        if (item != null)
            //        {
            //            item.spec_Image = bytes;
            //            item.DTTM = DateTime.Now;
            //            rep.SubmitChanges();
            //        }
            //        else
            //        {
            //            ObjSpec.Key_Number = Key_Number;
            //            ObjSpec.StyleID = StyleID;
            //            ObjSpec.PrintId = PrintId;
            //            ObjSpec.ColourId = ColourId;
            //            ObjSpec.spec_Image = bytes;
            //            ObjSpec.DTTM = DateTime.Now;
            //            rep.style_specsheet_Colors.InsertOnSubmit(ObjSpec);
            //            rep.SubmitChanges();
            //        }
            //        //ObjSpec.UpdateGarmentImage(bytes, StyleId);    
            //        return Request.CreateResponse(HttpStatusCode.OK);
            //    }
            //    else
            //    {
            //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error");
            //    }

            //    //// Read the form data.
            //    //await Request.Content.ReadAsMultipartAsync(provider);

            //    //// This illustrates how to get the file names.
            //    //foreach (var file in provider.FormData)
            //    //{

            //    //    //Trace.WriteLine(file.Headers.ContentDisposition.FileName);
            //    //    // Trace.WriteLine("Server file path: " + file.LocalFileName);
            //    //}

            //}
            //catch (System.Exception e)
            //{
            //    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e);
            //}
        }


        [HttpGet]
        [Route("api/BuyerOrder/GetBuyerStyleFabric")]
        public IHttpActionResult GetBuyerStyleFabric(string BuyerID, string StyleID, string KeyNo)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();
            var Data = ObjBuyerOrder.GetBuyerStyleFabric(BuyerID, StyleID, KeyNo);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetBuyerStyleColor")]
        public IHttpActionResult GetBuyerStyleColor(string BuyerID, string StyleID, string KeyNo, string FabricId)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();
            var Data = ObjBuyerOrder.GetBuyerStyleColor(BuyerID, StyleID, KeyNo, FabricId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetBuyerStylePrint")]
        public IHttpActionResult GetBuyerStylePrint(string BuyerID, string StyleID, string KeyNo, string FabricId, string ColorId)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();
            var Data = ObjBuyerOrder.GetBuyerStylePrint(BuyerID, StyleID, KeyNo, FabricId, ColorId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BuyerOrder/GetBuyerStyleQuality")]
        public IHttpActionResult GetBuyerStyleQuality(string BuyerID, string StyleID, string KeyNo, string FabricId, string ColorId, string PrintId)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();
            var Data = ObjBuyerOrder.GetBuyerStyleQuality(BuyerID, StyleID, KeyNo, FabricId, ColorId, PrintId);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/BuyerOrder/GetBuyerStyleGRN")]
        public IHttpActionResult GetBuyerStyleGRN(string StyleID, string FabricId, string ColorId, string PrintId, string QualityId)
        {
            BuyerOrder_Data ObjBuyerOrder = new BuyerOrder_Data();
            var Data = ObjBuyerOrder.GetBuyerStyleGRN(StyleID, FabricId, ColorId, PrintId, QualityId);
            return Ok(Data);
        }
    }

}
