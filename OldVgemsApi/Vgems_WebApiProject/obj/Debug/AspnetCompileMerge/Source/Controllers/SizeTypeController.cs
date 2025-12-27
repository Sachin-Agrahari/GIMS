using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class SizeTypeController : ApiController
    {
        DataAccess.Size_MA objsize = new DataAccess.Size_MA();
        public List<EntityClass.tblSize_MA> GetSizeType(string type)
        {

            return objsize.GetSize_MAList(0, "S");

        }
    }
}
