using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;

namespace Vgems_WebApi.Controllers
{
    public class ExportOrderDetailController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/ExportOrderDetail
        public IQueryable<Export_Order_Detail> GetExport_Order_Detail()
        {
            return db.Export_Order_Detail;
        }

        // GET api/ExportOrderDetail/5
        [ResponseType(typeof(Export_Order_Detail))]
        public IHttpActionResult GetExport_Order_Detail(string Style, int StatusCheck, int Status, int OrderType)
        {
            // Export_Order_Detail export_order_detail = db.Export_Order_Detail.Find(id);

            // IQueryable<Export_Order_Detail> export_order_detail = db.Export_Order_Detail.Where(p => p.STYLE == id);
            //// export_order_detail = export_order_detail.ToList().OrderBy(i => i.KEY_NUMBER).AsQueryable();

            // export_order_detail = export_order_detail.ToList().Select(i => new Export_Order_Detail
            // {
            //     KEY_NUMBER = i.KEY_NUMBER && Styles.Any( i => i.  = EOD.STYLE.Value.ToString()) 
            // }).OrderBy(i => i.KEY_NUMBER).AsQueryable();  // && Styles.Contains(EOD.STYLE.ToString())     

            // string[] Styles = Style.Split(',');
            //var Styles = Style.Split(',').ToList();

            string[] Stylesplit = Style != null ? Style.Split(',') : null; 
            List<int> Styles = new List<int>();
            if (Stylesplit != null)
            {
                for (int i = 0; i < Stylesplit.Length; i++)
                {
                    if (Stylesplit[i] != "")
                        Styles.Add(int.Parse(Stylesplit[i]));
                }
            }

            List<Export_Order_Detail> CollectExport_Order_Detail = new List<Export_Order_Detail>();
            Export_Order_Detail _eod = new Export_Order_Detail();
            _eod.KEY_NUMBER = " ";
            CollectExport_Order_Detail.Add(_eod);

            var export_order_detail = (from EOD in db.Export_Order_Detail
                                       join EO in db.EXPORT_ORDER on EOD.KEY_NUMBER equals EO.KEY_NUMBER
                                       where ((StatusCheck == 0 || (EO.ShippedStatus == Status && StatusCheck == 1)) && Styles.Contains(EOD.STYLE.Value))
                                            && ((EO.Job_Buyer == "B" && OrderType == 1) || (OrderType == 0))// EOD.STYLE == Style
                                       select new { DataID = EOD.KEY_NUMBER, DataValue = EOD.KEY_NUMBER }).Distinct();

            if (export_order_detail == null)
            {
                return NotFound();
            }

            return Ok(export_order_detail);

        }


        [ResponseType(typeof(Export_Order_Detail))]
        public IHttpActionResult GetDescription(string Buyer)
        {
          

            string[] Buyersplit = Buyer != null ? Buyer.Split(',') : null;
            List<int> Buyers = new List<int>();
            if (Buyersplit != null)
            {
                for (int i = 0; i < Buyersplit.Length; i++)
                {
                    if (Buyersplit[i] != "")
                        Buyers.Add(int.Parse(Buyersplit[i]));
                }
            }

            List<Export_Order_Detail> CollectExport_Order_Detail = new List<Export_Order_Detail>();
            Export_Order_Detail _eod = new Export_Order_Detail();
            _eod.KEY_NUMBER = " ";
            CollectExport_Order_Detail.Add(_eod);
            var xyz = Convert.ToDateTime("2020-01-01");
            var export_order_detail = (from EOD in db.Export_Order_Detail
                                       join EO in db.EXPORT_ORDER  on EOD.KEY_NUMBER equals EO.KEY_NUMBER
                                       where EO.Job_Buyer == "B"  && EO.ORDER_DATE >= xyz && ( Buyers.Contains(EO.BUYER_NAME.Value) || Buyers.Count == 0)
                                       select new { DataID = EOD.DESCRIPTION, DataValue = EOD.DESCRIPTION }).Distinct();

            if (export_order_detail == null)
            {
                return NotFound();
            }

            return Ok(export_order_detail);

        }


        [ResponseType(typeof(Export_Order_Detail))]
        [Route("api/ExportOrderDetail/BindKeyNumber")]
        public IHttpActionResult GetKeyNumber(int styleid)
        { 
            var xyz = Convert.ToDateTime("2022-01-01");
            var export_order_detail = (from EOD in db.Export_Order_Detail
                                       join EO in db.EXPORT_ORDER on EOD.KEY_NUMBER equals EO.KEY_NUMBER
                                       join S in db.STYLEs on EOD.STYLE equals S.id
                                       where EO.Job_Buyer == "B" && EOD.STYLE == styleid
                                       select new { DataID = EOD.KEY_NUMBER, DataValue = EOD.KEY_NUMBER }).Distinct().OrderBy(S => S.DataValue);

            if (export_order_detail == null)
            {
                return NotFound();
            }

            return Ok(export_order_detail);

        }


        [ResponseType(typeof(Export_Order_Detail))]
        [Route("api/ExportOrderDetail/BindDescription")]
        public IHttpActionResult GetDescription(int styleid,string Key_Number)
        {
            var export_order_detail = (from EOD in db.Export_Order_Detail             
                                       where  EOD.STYLE == styleid && EOD.KEY_NUMBER == Key_Number
                                       select new { DataID = EOD.DESCRIPTION, DataValue = EOD.DESCRIPTION }).Distinct().OrderBy(S => S.DataValue);

            if (export_order_detail == null)
            {
                return NotFound();
            }

            return Ok(export_order_detail);

        }


        // PUT api/ExportOrderDetail/5
        public IHttpActionResult PutExport_Order_Detail(int id, Export_Order_Detail export_order_detail)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != export_order_detail.Id)
            {
                return BadRequest();
            }

            db.Entry(export_order_detail).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Export_Order_DetailExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST api/ExportOrderDetail
        [ResponseType(typeof(Export_Order_Detail))]
        public IHttpActionResult PostExport_Order_Detail(Export_Order_Detail export_order_detail)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Export_Order_Detail.Add(export_order_detail);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = export_order_detail.Id }, export_order_detail);
        }

        // DELETE api/ExportOrderDetail/5
        [ResponseType(typeof(Export_Order_Detail))]
        public IHttpActionResult DeleteExport_Order_Detail(int id)
        {
            Export_Order_Detail export_order_detail = db.Export_Order_Detail.Find(id);
            if (export_order_detail == null)
            {
                return NotFound();
            }

            db.Export_Order_Detail.Remove(export_order_detail);
            //db.SaveChanges();

            return Ok(export_order_detail);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool Export_Order_DetailExists(int id)
        {
            return db.Export_Order_Detail.Count(e => e.Id == id) > 0;
        }

    }
}