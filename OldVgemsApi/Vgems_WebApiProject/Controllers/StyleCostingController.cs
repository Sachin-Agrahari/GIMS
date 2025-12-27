using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.UI.WebControls;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{

    public class StyleCostingController : ApiController
    {
        [HttpGet]
        [Route("api/StyleCosting/BindStyleAccessory")]
        public List<Dictionary<string, object>> BindStyleAccessory(string KeyNo)
        {
            List<Premises> details = new List<Premises>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " sp_SelectFabAccStatus '" + KeyNo + "',3,'A','','',''";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;

        }




        [HttpPost]
        [Route("api/StyleCosting/UploadImage")]
        public IHttpActionResult PostFileUpload(string KeyNumber)
        {
            var imageData = HttpContext.Current.Request.Params["fileImg"];

            if (HttpContext.Current.Request.Files.AllKeys.Any())
            {
                // Get the uploaded image from the Files collection  
                var httpPostedFile = HttpContext.Current.Request.Files["UploadedImage"];
                if (httpPostedFile != null)
                {
                    FileUpload imgupload = new FileUpload();
                    int length = httpPostedFile.ContentLength;
                    byte[] imgbyte = new byte[length];

                    httpPostedFile.InputStream.Read(imgbyte, 0, length);
                    System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(imgbyte);
                    System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                    System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(720, 700, null, IntPtr.Zero);
                    System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                    newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Gif);  //Or whatever format you want.
                    imgbyte = myResult.ToArray();

                    return Ok("Image Uploaded" + KeyNumber);
                }
            }
            return Ok("Image is not Uploaded");
        }

        //[Route("user/PostUserImage")]
        //[AllowAnonymous]
        //public HttpResponseMessage PostUserImage()
        //{
        //    Dictionary<string, object> dict = new Dictionary<string, object>();
        //    try
        //    {
        //        var httpRequest = HttpContext.Current.Request;

        //        foreach (string file in httpRequest.Files)
        //        {
        //            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);

        //            var postedFile = httpRequest.Files[file];
        //            if (postedFile != null && postedFile.ContentLength > 0)
        //            {
        //                string fileType = httpRequest.Files[file].ContentType;
        //                Stream file_Strm = httpRequest.Files[file].InputStream;
        //                string file_Name = Path.GetFileName(httpRequest.Files[file].FileName);
        //                int fileSize = httpRequest.Files[file].ContentLength;
        //                byte[] fileRcrd = new byte[fileSize];
        //                file_Strm.Read(fileRcrd, 0, fileSize);


        //                int MaxContentLength = 1024 * 1024 * 1; //Size = 1 MB  

        //                IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".gif", ".png" };
        //                var ext = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.'));
        //                var extension = ext.ToLower();
        //                if (!AllowedFileExtensions.Contains(extension))
        //                {

        //                    var message = string.Format("Please Upload image of type .jpg,.gif,.png.");

        //                    dict.Add("error", message);
        //                    return Request.CreateResponse(HttpStatusCode.BadRequest, dict);
        //                }
        //                else if (postedFile.ContentLength > MaxContentLength)
        //                {

        //                    var message = string.Format("Please Upload a file upto 1 mb.");

        //                    dict.Add("error", message);
        //                    return Request.CreateResponse(HttpStatusCode.BadRequest, dict);
        //                }
        //                else
        //                {
        //                    var filePath = HttpContext.Current.Server.MapPath("~/Userimage/" + postedFile.FileName + extension);
        //                    postedFile.SaveAs(filePath);

        //                }
        //            }

        //            var message1 = string.Format("Image Updated Successfully.");
        //            return Request.CreateErrorResponse(HttpStatusCode.Created, message1); ;
        //        }
        //        var res = string.Format("Please Upload a image.");
        //        dict.Add("error", res);
        //        return Request.CreateResponse(HttpStatusCode.NotFound, dict);
        //    }
        //    catch (Exception ex)
        //    {
        //        var res = string.Format("some Message");
        //        dict.Add("error", res);
        //        return Request.CreateResponse(HttpStatusCode.NotFound, dict);
        //    }
        //}  

        //  [ActionName("BindOrderSummary")]
        [HttpGet]
        [Route("api/StyleCosting/BindOrderSummary")]
        public List<Dictionary<string, object>> BindOrderSummary(string KeyNo)
        {
            string StrSelect = "select t1.*,isnull(t1.SMV,0) as SMVN,style_size_delivery.Status,CONVERT(varchar(20),t1.ORDER_DATE,106) as ORDER_DATE1,CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                     " CONVERT(varchar(20),t1.First_delivery_date,106) as First_delivery_date1," +
                     " CONVERT(varchar(20),t1.SECOND_DELIVERY_DATE,106) as SECOND_DELIVERY_DATE1," +
                     " CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                     " CONVERT(varchar(20),t1.PCD,106) as PCD1,t1.ord_rate+' '+t1.Currency_Type AS FOB,PONUMBER,case when t1.DELVERY_TERM ='FOB' then t1.ord_rate +' ' +t1.Currency_Type Else t1.DELVERY_TERM+' '+ t1.ord_rate +' ' +t1.Currency_Type end FOBC  " +
                    " ,sum(Cut_Qty) Over  (Partition by t1.Key_Number) TotalCutQty " +
                    " ,sum(t1.Shipped_Quantity) Over  (Partition by t1.Key_Number) TotalShippedQuantity " +
                    " ,Round((sum(t1.Shipped_Quantity) Over  (Partition by t1.Key_Number) * 100)/sum(Cut_Qty) Over  (Partition by t1.Key_Number),2) CutPer " +
                    " ,round((sum(t1.Shipped_Quantity) Over  (Partition by t1.Key_Number) * 100)/TOTAL_QUANTITY,2) ShipPer " +
                    " ,DateDiff(dd, t1.ORDER_DATE,t1.Ex_Factory_Date) LeadTime  " +
                    " ,DateDiff(dd, GETDATE(),t1.Ex_Factory_Date) AvailableDays  " +
                    " ,0 ShippedStatus  " +
                    " ,cast(SMV as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %' Eff " +
                    " ,cast(Round(Cast((((Per_MIN_Cost / FR_EFF) * 100) * SMV)as decimal),1) as varchar(10)) IETarget " +
                    " ,stuff((Select ',' + E.PREMISES from vwConsolidate_Export_Order E where E.key_number = t1.Key_Number  Group by E.PREMISES FOR XML PATH('') ),1,1,'') ProdPremises " +
            " from vwConsolidate_Export_Order as t1 inner join style_size_delivery on t1.Edp_Number= style_size_delivery.EDP_Number and t1.Key_Number= style_size_delivery.Key_Number where t1.key_number = '" + KeyNo + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];

            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        [HttpGet]
        [Route("api/StyleCosting/BindOrder_NDOC_Data")]
        public List<Dictionary<string, object>> BindOrder_NDOC_Data(string KeyNo)
        {
            string StrSelect = "Select  KeyNo,InvNo,Qty,convert(varchar(15),inv_DT,106) inv_DT,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle  from Vw_NDOC_Ship where KeyNo = '" + KeyNo + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        [HttpGet]
        [Route("api/StyleCosting/BindOrder_EPD_Fabric_Data")]
        public List<Dictionary<string, object>> BindOrder_EPD_Fabric_Data(string KeyNo)
        {
            string StrSelect = " SELECT Fabric,STUFF((SELECT ', ' + isnull([Print],'') +''+isnull(Colour,'')  FROM Vw_EOD_FPCQ S where S.key_number = Vw_EOD_FPCQ.key_number and  S.Fabric = Vw_EOD_FPCQ.Fabric  FOR XML PATH ('')),1,2,'') AS Color FROM Vw_EOD_FPCQ WHERE key_number = '" + KeyNo + "'  GROUP BY Fabric,key_number,LIn Order By Lin ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }
                
        [HttpGet]
        [Route("api/StyleCosting/BindPOSummary")]
        public List<Dictionary<string, object>> BindPOSummary(string KeyNo, string Accessory, string Colour, string Size, string AccType, string Style_Fab_ID)
        {
            string StrSelect = " sp_SelectAccPoStatusReport '" + KeyNo + "'," + Accessory + "," + Colour + "," + Size + "," + AccType + "," + Style_Fab_ID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        [HttpGet]
        [Route("api/StyleCosting/BindStylePOSummary")]
        public List<Dictionary<string, object>> BindStylePOSummary(string KeyNo, string Accessory, string Colour, string Size, string AccType, string Style_Fab_ID)
        {
            string StrSelect = " sp_SelectAccPoStatusReport '" + KeyNo + "'," + Accessory + "," + Colour + "," + Size + "," + AccType + "," + Style_Fab_ID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[1];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        [HttpGet]
        [Route("api/StyleCosting/ProductionDetail")]
        public List<Dictionary<string, object>> ProductionDetail(string key)
        {
            string str = "[Sp_ProdutionDetail_Test] '" + key + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;

        }

        [HttpGet]
        [Route("api/StyleCosting/ShippedSummary")]
        public List<Dictionary<string, object>> ShippedSummary(string key)
        {
            string str = "[Sp_OrderDetail_New] '" + key + "',0";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;

        }
    }
}
