using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace Vgems_WebApi.Controllers
{
    public class CompanyController : ApiController
    {
        [ResponseType(typeof(company))]
        public IHttpActionResult GetCompany(string CompCode)
        {
            List<company> CollectCompany = new List<company>();
            company _company = new company();
            //string str = " Select  case when C.ID = 7 then 'RE (' when C.ID = 31 then 'RC (' else '(' End + C.GST_No + ')'  DataValue,C.id DataId from PREMISES PR ";
            //str += "	Left join Company C on PR.companyid = isnull(C.AliasCompanyID,C.id) ";
            //str += " where PR.CompCode ='" + CompCode + "' Order by 1 desc";
            string str = " Select  case when C.ID = 7 then 'RE (' when C.ID = 31 then 'RC (' else '(' End + C.GST_No + ')'  DataValue,C.id DataId from PREMISES PR ";
            str += "	Left join Company C on PR.companyid = C.id ";
            str += " where PR.CompCode ='" + CompCode + "' Order by 1 desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                _company = new company();
                _company.id = int.Parse(dr["DataId"].ToString());
                _company.ACompany = dr["DataValue"].ToString();
                CollectCompany.Add(_company);
            }

            var Company = (from p1 in CollectCompany
                           select new { DataId = p1.id, DataValue = p1.ACompany }).OrderByDescending(p1 => p1.DataValue).ToList();

            if (Company == null)
            {
                return NotFound();
            }
            return Ok(Company);

        }

    }
}
