using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace Vgems_WebApi.Controllers
{
    public class LinePlan : ApiController
    {
        [HttpGet]
        [Route("api/LinePlan/GetLineData")]
        public IHttpActionResult GetLineData()
        {

            string allText = System.IO.File.ReadAllText(@"d:\data.json");

            object jsonObject = JsonConvert.DeserializeObject(allText);

            return Ok(jsonObject);

        }
    }
}
