using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass
{
    class En_CuttingReport
    {
        public class GarmentAQL
        {
            public long Id { get; set; }
            public string KeyNumber { get; set; }
            public string StyleID { get; set; }
            public string PoNumber { get; set; }
            public int RowNumber { get; set; }
            public int ColIndex { get; set; }
            public string ColName { get; set; }
            public string C_Value { get; set; }
            public string Mapped_Size { get; set; }
            public DateTime CreatedDate { get; set; }
            public string CreatedBy { get; set; }
        }

        public class GarmentAQLSubmission
        {
            public string KeyNumber { get; set; }
            public string StyleID { get; set; }
            public string PoNumber { get; set; }
            public Dictionary<int, string> SizeMapping { get; set; }
            public List<GarmentAQLRow> Rows { get; set; }
        }

        public class GarmentAQLRow
        {
            public int RowIndex { get; set; }
            public Dictionary<string, GarmentAQLtColumn> Columns { get; set; }
        }

        public class GarmentAQLtColumn
        {
            public string Value { get; set; }
            public string MainHeader { get; set; }
            public string SubHeader { get; set; }
            public string MappedSize { get; set; }
        }

        public class ApiResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public object Data { get; set; }
        }
    }
}
