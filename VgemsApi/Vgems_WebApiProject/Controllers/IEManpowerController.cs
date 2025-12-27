using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;
using Vgems_WebApi.Models;


namespace Vgems_WebApi.Controllers
{
    public class IEManpowerController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        [ResponseType(typeof(STYLE))]
        public IHttpActionResult GetSTYLE(string dept, string shift, string CompCode, string Date)
        {
            //List<export_order> CollectExport_Order_Detail = new List<export_order>();

            //export_order _eod = new export_order();
            //_eod.Key_Number = " ";
            //CollectExport_Order_Detail.Add(_eod);

            List<string> list = new List<string>();

            DataTable dt = new DataTable();

            string str = " Select lS.Key_no  from LINKER..line_styles lS WITH (NOLOCK) inner join LINKER..IE_Cst_Summary ICS WITH (NOLOCK) on ICS.tblRowID = lS.tblRoId ";
            str += "		where dt = '" + Date + "' and dept = '" + dept + "' and ICS.Premises = '" + CompCode + "'  and lS.shift='" + shift + "' ";
            str += " group by lS.Key_no ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(dr["Key_no"].ToString());
               // _eod = new export_order();
               // _eod.Key_Number = dr["Key_no"].ToString();
               // CollectExport_Order_Detail.Add(_eod);
            }

            str = "    Select keyNo  from Production where poProcessType in (Select item from dbo.Split((Select PoProcessCode  from LINKER..ol_tblIE_Department where Dept_Name = '" + dept + "' ),',')) ";
            str += "            and Ch_Ord_Dt = '" + Date + "' and CompCode = '" + CompCode + "' Group by keyNo ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(dr["keyNo"].ToString());
                //_eod = new export_order();
                //_eod.Key_Number = dr["keyNo"].ToString();
                //CollectExport_Order_Detail.Add(_eod);
            }

           // if (dept != "WASHING")
            //{
                str = " Select P.keyNo from Production P  ";
                str += "     where P.poProcessType = 2  ";
                str += "  and P.keyNo in (Select KEY_NUMBER  from Export_Order where (ShippedStatus =0 OR Final_Ship_Date >= '" + Date + "' ) ) ";
                str += "  Group By P.keyNo  ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["keyNo"].ToString());
                    //_eod = new export_order();
                    //_eod.Key_Number = dr["keyNo"].ToString();
                    //CollectExport_Order_Detail.Add(_eod);
                }
           // }

            string combindedString = string.Join(",", list.ToArray());

            //StringBuilder builder = new StringBuilder();
            //foreach (string Key in list)
            //{
            //    // Append each int to the StringBuilder overload.
            //    builder.Append(Key).Append(",");
            //}

            //string combindedString = builder.ToString();

            List<STYLE> CollectStyle = new List<STYLE>();
            STYLE _style = new STYLE();

            str = " select S.STYLENO,S.id StyleID,S.Buyer from STYLE S  ";
            str += "    where S.id in (Select EOD.STYLE from Export_Order_Detail EOD where KEY_NUMBER  in (Select item from dbo.Split('" + combindedString + "',',')) ";
            str += "                    Group by EOD.STYLE)  Or S.ID = 485  Or S.ID = 41313 ";
            str += " Group BY S.STYLENO,S.id,S.Buyer ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                _style = new STYLE();
                _style.id = int.Parse(dr["StyleID"].ToString());
                _style.STYLENO = dr["STYLENO"].ToString();
                CollectStyle.Add(_style);
            }



            //var IEStyle = CollectExport_Order_Detail.ToList();

            //var style = (from j in db.STYLEs
            //             join jE in db.Export_Order_Detail on j.id equals jE.STYLE
            //             join jt in CollectExport_Order_Detail on jE.KEY_NUMBER equals jt.Key_Number
            //             select new { j.id, j.STYLENO, j.Buyer }).Distinct().ToList();

            _style = new STYLE();
            _style.id = 485;
            _style.STYLENO = "SAMPLING (GENERAL)";
            _style.Buyer = 246;
            CollectStyle.Add(_style);

            _style = new STYLE();
            _style.id = 0;
            _style.STYLENO = "";
            _style.Buyer = 246;
            CollectStyle.Add(_style);

            //style = style.Union(from p1 in CollectStyle
            //                    select new { p1.id, p1.STYLENO, p1.Buyer }).OrderBy(p1 => p1.STYLENO).ToList();

            var style = (from p1 in CollectStyle
                         select new { id = p1.id, STYLENO = p1.STYLENO, DataId = p1.id, DataValue = p1.STYLENO, DataBuyer = p1.Buyer }).OrderBy(p1 => p1.DataValue).ToList();

            if (style == null)
            {
                return NotFound();
            }

            return Ok(style);

        }

    }
}
