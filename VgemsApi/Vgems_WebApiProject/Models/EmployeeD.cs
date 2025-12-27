using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


namespace WebApiSampleProject.Models
{
    public class EmployeeD : Employee
    {
        public IList<Employee> GetDynamicData()
        {
            List<Employee> details = new List<Employee>();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string str = "";
                DataSet ds = new DataSet();

                str = "select top 100 id,StyleNo from Style";
                SqlDataAdapter ad = new SqlDataAdapter(str, con);
                ad.Fill(ds);

                foreach (DataRow dtrow in ds.Tables[0].Rows)
                {
                    Employee Common = new Employee();
                    Common.EmployeeId = int.Parse(dtrow["id"].ToString());
                    Common.EmployeeName = dtrow["StyleNo"].ToString();

                    details.Add(Common);
                }

            }
            return details.ToArray();

        }

    }
}