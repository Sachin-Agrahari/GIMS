using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblStyleSpecsheet
    {
        public int id { get; set; }
        public int StyleId { get; set; }
        public Byte[] spec_sheet { get; set; }
        public Byte[] spec_sheet2 { get; set; }
    }
}