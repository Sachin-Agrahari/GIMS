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
    public class PremisesController : ApiController
    {
        [HttpGet] 
        public IHttpActionResult GetLineData()
        {

            string allText = System.IO.File.ReadAllText(@"d:\data\data.json");

            object jsonObject = JsonConvert.DeserializeObject(allText);

            return Ok(jsonObject);

        }

        [HttpGet]
        public IList<Premises> BindPremises(string Fillter = "PROD")
        {
            List<Premises> details = new List<Premises>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            if (Fillter.ToUpper().Trim() == "PROD")
                str = "Select * from PREMISES where Work_Prod = 'Y' and Active = 1 ";
            if (Fillter.ToUpper().Trim() == "INC")
                str = "Select * from PREMISES where Work_Incentive = 'Y'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Premises CommonDet = new Premises();
                CommonDet.PremisesID = int.Parse(dtrow["ID"].ToString());
                CommonDet.CompanyID = int.Parse(dtrow["companyid"].ToString());
                CommonDet.PremisesName = dtrow["Premises"].ToString();
                CommonDet.CompCode = dtrow["CompCode"].ToString();
                CommonDet.N_CompCode = dtrow["N_CompCode"].ToString();
                details.Add(CommonDet);
            }

            return details.OrderBy(x => x.N_CompCode).ToArray();

        }


        [HttpGet]
        public IList<Premises> BindPremisesProcess(string CompCode = "")
        {
            List<Premises> details = new List<Premises>();
            DataTable dt = new DataTable();

            string str = string.Empty;
             
                str = "Select Process from [lineNo] where compcode ='"+ CompCode + "' and Isnull(Process,'') <> '' Group by Process";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Premises CommonDet = new Premises(); 
                CommonDet.Process = dtrow["Process"].ToString(); 
                details.Add(CommonDet);
            }

            return details.OrderBy(x => x.N_CompCode).ToArray();

        }

    }
}
