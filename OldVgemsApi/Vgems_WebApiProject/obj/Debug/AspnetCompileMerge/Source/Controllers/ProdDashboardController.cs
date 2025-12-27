
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class ProdDashboardController : ApiController
    {
        ProductionDashboard_Data objProd = new ProductionDashboard_Data();
        public IHttpActionResult GetProductionSummary(string Date, string CompCode)
        {
            if (Date == "" || Date == null)
                Date = DateTime.Now.ToString("dd-MMM-yyyy");

            var ProdData = objProd.GetProductionDashboard( CommonModule.ConvertStringToDate(Date), CompCode);

             

            if (ProdData == null)
            {
                return NotFound();
            }

            return Ok(ProdData);
        }
    }
}
