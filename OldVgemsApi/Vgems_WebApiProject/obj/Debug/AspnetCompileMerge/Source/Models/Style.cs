using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Style
    {
        public int StyleID { get; set; }
        public string StyleName { get; set; }
        public string KEY_NUMBER { get; set; }
        public string ProdQty { get; set; }
        public string DataValue { get; set; }
        public int DataID { get; set; }
        public int Buyer { get; set; }

    }
}