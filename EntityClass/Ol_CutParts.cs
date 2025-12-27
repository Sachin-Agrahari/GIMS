using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass
{
    #region CutParts
    public class Ol_CutParts
    {
        public int CutPartid { get; set; }
        [DisplayName("Parts Name")]
        public string PartsName { get; set; }
        public Boolean Active { get; set; }
    }
    public class ManageStyleCutParts
    {
        public string ID { get; set; }
        public string Key_Number { get; set; }
        public string Style_ID { get; set; }
        public string Description { get; set; }
        public int Parts_ID { get; set; }
        public string Parts_Name { get; set; }
        public string PartsSequence { get; set; }
    }
    #endregion CutParts
}
