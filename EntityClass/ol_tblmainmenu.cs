using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class ol_tblmainmenu
    {
        public int ID { get; set; }
        public string Menu_Name { get; set; }
        public int Parent_Id { get; set; }
        public string URL { get; set; }
        public string Accessory { get; set; }
        public string LocalImp { get; set; }
        public Nullable<int> Seq { get; set; }
        public Nullable<int> ParentSeq { get; set; }
        public string Show { get; set; }
        public string Tooltip { get; set; }
        public string View_MenuName { get; set; }
        public string width { get; set; }
        public string MType { get; set; }
        public string Type { get; set; }
        public string Targetframe { get; set; }
        public List<ol_tblmainmenu> SubMenu { get; set; }
    }
}