using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class FabricPointsController : ApiController
    {
        Grn_Fab_Data objFabData = new Grn_Fab_Data();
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
        public IHttpActionResult GetGrnNoBetweenDate(string compcode, string fromDate, string toDate )
        {
            var Data = objFabData.GetGrnNoBetweenDate(compcode, fromDate, toDate);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetBaleNo")]
        public IHttpActionResult GetBaleNo(string GRN_No, int FabricId, int colorID = 0)
        {
            var Data = objFabData.GetBaleNo(GRN_No, FabricId, colorID);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabric")]
        public IHttpActionResult GetGrnFabric(string GRN_No)
        {
            var Data = objFabData.GetGrnFabric(GRN_No);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetFabric4PointList")]
        public IHttpActionResult GetFabric4PointList(string GRN_No, string Fabric_RollNum, string FabricID, int colorID)
        {
            var Data = objFabData.GetFabric4PointList(GRN_No, Fabric_RollNum, FabricID, colorID);
            return Ok(Data);
        }


        [HttpGet]
        [Route("api/FabricPoints/GetFabric4Point")]
        public IHttpActionResult GetFabric4Point(string GRN_no, string Fabric_length, string Fabric_RollNum, string FabricID, int id)
        {
            var Data = objFabData.GetFabric4Point(GRN_no, Fabric_length, Fabric_RollNum, FabricID, id);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricColour")]
        public IHttpActionResult GetGrnFabricColour(string GRN_No, int FabricId)
        {
            var Data = objFabData.GetGrnFabricColour(GRN_No, FabricId);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/FabricPoints/GetGrnFabricColourQty")]
        public IHttpActionResult GetGrnFabricColourQty(string GRN_No, int FabricId, int ColourID)
        {
            var Data = objFabData.GetGrnFabricColourQty(GRN_No, FabricId, ColourID);
            return Ok(Data);
        }


        public HttpResponseMessage SaveData([FromBody]tblFabric_4_point _tblFabric_4_point)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            objFabData.InsertFabric4Point(_tblFabric_4_point);

            sb.Append("Done");

            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
        }

    }
}
