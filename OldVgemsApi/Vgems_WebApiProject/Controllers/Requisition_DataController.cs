using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class Requisition_DataController : ApiController
    {
        Requisition_Data objReq = new Requisition_Data();

        [Route("api/Requisition_Data/GetRequisitionDataResuable")]
        public IHttpActionResult GetRequisitionDataResuable(string UserName, string MatType)
        {
            var Req_Detail = objReq.GetRequisitionDataResuable( UserName,  MatType);
            return Ok(Req_Detail);
        }

        [Route("api/Requisition_Data/GetDataResuable")]
        public IHttpActionResult GetDataResuable(string MatType, int purchaseType, int FabAccId, int? PrintTypeId, int? ColourId, int? QualitySizeId, string Process, int UOMID)
        {
            var Req_Detail = objReq.GetDataResuable(MatType, purchaseType, FabAccId, PrintTypeId, ColourId, QualitySizeId, Process, UOMID);
            return Ok(Req_Detail);
        }

        [HttpGet]
        [Route("api/Requisition_Data/RequisitionStock_Resuable")]
        public IHttpActionResult RequisitionStock_Resuable(string UserName)
        {
            var Req_Detail = objReq.GetRequisitionStock_Resuable("", "");
            return Ok(Req_Detail);
        }

         

    }
}
