using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Line
    {
        public int LineID { get; set; }
        public string LineNo { get; set; }
        public string Process { get; set; }
        public string CompCode { get; set; }
        public string ProdQty { get; set; }

    }
}