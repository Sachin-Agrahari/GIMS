using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models.PADS
{
    public class Employee
    {
        public string Code { get; set; }
        public string EmployeeName { get; set; }
        public string LOCATION_NAME { get; set; }
        public string FATHER_NAME { get; set; }
        public string DOJ { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string DESIGNATION_NAME { get; set; }
        public string E_MAIL { get; set; }
        public string ContactExtNo { get; set; }
        public string Reporting_TO { get; set; }
        public string MobileNo { get; set; }
        public string CompanyName { get; set; }  
        public string Row { get; set; }
        public string Compcode { get; set; }
    }
}