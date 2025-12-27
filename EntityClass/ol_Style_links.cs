using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class ol_Style_links
    {
        public int ID { get; set; }
        public string Group { get; set; }
        public string Title { get; set; }
        public string URL { get; set; } 
        public int Active { get; set; }
        public int Colno { get; set; }
        public int width { get; set; }
        public int height { get; set; }
 public int ParentID { get; set; }
    }
}