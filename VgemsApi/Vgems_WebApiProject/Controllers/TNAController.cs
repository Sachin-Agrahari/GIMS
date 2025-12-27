using DataAccess;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class TNAController : ApiController
    {
        TNA objTna = new TNA();

        [HttpGet]
        [Route("api/TNA/GetTimeUpdationData")]
        public IHttpActionResult GetTimeUpdationData(string fromDate, string toDate, string status, int page = 1, string search = "")
        {
            DataTable dt = objTna.GetTimeUpdationData(fromDate, toDate, status, page, search);
            var result = JsonConvert.SerializeObject(dt);
            return Ok(result);
        }
    }
}
