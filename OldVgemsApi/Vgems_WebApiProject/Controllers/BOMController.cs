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
    public class BOMController : ApiController
    {
        BOM DbBOM = new BOM();


        [HttpGet]
        public IHttpActionResult GetMaterialConsumptionApprovalData(string KEY_NUMBER, string User)
        {
            var Style = DbBOM.MaterialConsumptionApprovalList(KEY_NUMBER, User,"");

            return Json(Style);
        }


        [HttpGet]
        [Route("api/BOM/StyleBOMList")]
        public IHttpActionResult StyleBOMList(string Key_number, string MatType)
        { 
            var Data = DbBOM.StyleBOMList(Key_number, MatType);
            return Ok(Data);
        }

        [HttpGet]
        [Route("api/BOM/GetStyleListRequisitionTobeMade")]
        public IHttpActionResult GetStyleListRequisitionTobeMade(string Key_number, string MatType, string Accessory, string Type, string Size, string Colour,string Import)
        { 
            var Data = DbBOM.GetStyleListRequisitionTobeMade(Key_number, MatType, Accessory,  Type, Size, Colour, Import);
            return Ok(Data);
        }


        public HttpResponseMessage SaveMaterialConsumptionApprovalData([FromBody]En_BOM _En_BOM)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }
            catch (Exception e)
            {
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }
        }

    }
}
