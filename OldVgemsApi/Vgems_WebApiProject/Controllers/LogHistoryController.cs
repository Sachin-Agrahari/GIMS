using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class LogHistoryController : ApiController
    {

        Log_History objLog = new Log_History();

        [HttpGet]
        [Route("api/LogHistory/GetLogGroup")]
        public IHttpActionResult GetLogGroup()
        {
            var Group = from log in objLog.GetLogGroup()
                           select log;

            return Ok(Group);
        }

        [HttpGet]
        [Route("api/LogHistory/GetLogGroup")]
        public IHttpActionResult GetLogSubGroup(int GroupID)
        {
            var SubGroup = from log in objLog.GetLogSubGroup(GroupID)
                        select log;

            return Ok(SubGroup);
        }
    }
}
