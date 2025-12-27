using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers.PADS
{
    public class PadsLoginController : ApiController
    {
        [HttpGet]
        public int CheckLogin(string UserName, string Password)
        {
            string str = "";
            str = "Select * from [View_EmpPersonalDetail] where Code ='" + UserName + "'  ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["PadsConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                if (row[0].ToString().ToUpper() == Password.ToUpper())
                    return 0;
                else
                    return 1;
            }

            return 2;
        }

    }
}
