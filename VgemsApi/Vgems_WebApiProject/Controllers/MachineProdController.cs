using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class MachineProdController : ApiController
    {
        MachineProd objMachineProd = new MachineProd();

        [HttpGet]
        [Route("api/MachineProd/GetModelNo")]
        public IHttpActionResult GetModelNo(string CompCode,string LineID)
        {
            var Data = objMachineProd.GetModelNo(CompCode, LineID);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/MachineProd/GetProdMachineReport")]
        public IHttpActionResult GetProdMachineReport(string Group, string Header,string CompCode, string LineNo)
        {
            var Data = objMachineProd.GetProdMachineReport(Group, Header, CompCode, LineNo);
            if(Data != null)
            return Ok(Data);
            else
            return NotFound();
        }

        [HttpGet]
        [Route("api/MachineProd/GetMachineList")]
        public IHttpActionResult GetMachineList(string CompCode, string ModelNo, string LineID)
        {
            var Data = objMachineProd.GetMachineList(CompCode, ModelNo, LineID);
            return Ok(Data);
        }


         


        [HttpGet]
        [Route("api/MachineProd/GetMachineDetail")]
        public IHttpActionResult GetMachineDetail(string MachineCode)
        {
            var Data = objMachineProd.GetMachineDetail(MachineCode);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/MachineProd/GetMachineProblemList")]
        public IHttpActionResult GetMachineProblemList(int id = 0, string username = "", string status = "", string fromDate = "", string toDate = "")
        {
            var Data = objMachineProd.GetMachineProblemList(id, username, status, fromDate, toDate);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/MachineProd/GetMachineComplaintCount")]
        public IHttpActionResult GetMachineComplaintCount(string CompCode = "", string Status = "", string User = "" )
        {
            var Data = objMachineProd.GetMachineComplaintCount( CompCode, Status, User);
            return Ok(Data);
        }

        [HttpPost]
        [Route("api/MachineProd/UpdateStatus_machine")]
        public IHttpActionResult UpdateStatus_machine(int id, string UpdateBy, string Status, string Remark)
        {
            var Data = objMachineProd.UpdateStatus_machine(id, UpdateBy, Status, Remark);
            return Ok(Data);
        }

        string CreatePath(string URL,string Code)
        {
            URL = URL + "/Machine";
            bool exists = System.IO.Directory.Exists(URL);
            if (!exists)
                System.IO.Directory.CreateDirectory(URL);


            URL = URL + "/MachineComplaint";
            exists = System.IO.Directory.Exists(URL);
            if (!exists)
                System.IO.Directory.CreateDirectory(URL);

            URL = URL + "/"+ Code;
            exists = System.IO.Directory.Exists(URL);
            if (!exists)
                System.IO.Directory.CreateDirectory(URL);

            return URL;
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


        [HttpPost]
        public HttpResponseMessage SaveData([FromBody]Ol_Defect_and_Solution_machine _MachineDefect)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            var fileName = "";

            if (_MachineDefect.Imagedata != "" && _MachineDefect.Imagedata != null)
            {
                var URL = HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/");
                URL = CreatePath(URL, _MachineDefect.MachineCode);

                fileName = "Machine_" + _MachineDefect.MachineCode + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";

                string fileNameWitPath = Path.Combine(URL, fileName);
                byte[] data = Convert.FromBase64String(_MachineDefect.Imagedata);
                using (MemoryStream ms = new MemoryStream(data))
                {
                    GenerateThumbnails(.5, ms, fileNameWitPath);
                }

                fileName =  "/" + _MachineDefect.MachineCode + "/" + fileName;
            }
         

            objMachineProd.InsertDefect_and_Solution_machine(_MachineDefect, fileName);

            sb.Append("Done");

            return Request.CreateErrorResponse(HttpStatusCode.OK, sb.ToString());
        }

    }
}
