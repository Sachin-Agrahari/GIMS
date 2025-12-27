using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Premises
    {
        public int PremisesID { get; set; }
        public int CompanyID { get; set; }
        public string PremisesName { get; set; }
        public string CompCode { get; set; }
        public string N_CompCode { get; set; }
        public string Process { get; set; }
    }
}