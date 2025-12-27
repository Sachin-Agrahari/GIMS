using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class export_order
    {
        public string Key_Number { get; set; }
        public int StyleID { get; set; }
        public int BuyerID { get; set; }        
    }
}