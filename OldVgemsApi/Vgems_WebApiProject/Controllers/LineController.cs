using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace Vgems_WebApi.Controllers
{
    public class LineController : ApiController
    {
        private Line_Data rep_line = new Line_Data();

        [ResponseType(typeof(tbllineNo))]
        public IHttpActionResult GetLineNo(string process, string Compcode,string Floor="")
        {
            var line = rep_line.GetLineNo(Compcode, process,"", Floor);

            if (line == null)
            {
                return NotFound();
            }

            return Ok(line);

        }
    }
}
