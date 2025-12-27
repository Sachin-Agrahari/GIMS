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
    public class Grn_AccController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        public class Accessory_HSN
        {
            public string HSN_CODE { get; set; }
            // Other field you may need from the Product entity
        }

        public IEnumerable<Accessory_HSN> Get(string sLookUpString, int Accessory)
        {
            List<Accessory_HSN> _grn_acc = new List<Accessory_HSN>();


            _grn_acc = (
                            from j in db.grn_acc
                            where j.HSN_CODE.Contains(sLookUpString) && j.Accessory == Accessory 
                            select new Accessory_HSN { HSN_CODE = j.HSN_CODE }
                        ).Distinct().OrderBy(i => i.HSN_CODE).Take(10).ToList();

           // _grn_acc = _grn_acc.OrderBy(i => i.HSN_CODE).Take(10).ToList();


            return _grn_acc;
        }

        // GET api/Grn_Acc
        public IQueryable<grn_acc> Getgrn_acc()
        {
            return db.grn_acc;
        }

        // GET api/Grn_Acc/5
        [ResponseType(typeof(grn_acc))]
        public IHttpActionResult Getgrn_acc(int id)
        {
            grn_acc grn_acc = db.grn_acc.Find(id);
            if (grn_acc == null)
            {
                return NotFound();
            }

            return Ok(grn_acc);
        }

        // PUT api/Grn_Acc/5
        public IHttpActionResult Putgrn_acc(int id, grn_acc grn_acc)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != grn_acc.id)
            {
                return BadRequest();
            }

            db.Entry(grn_acc).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!grn_accExists(id))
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

        // POST api/Grn_Acc
        [ResponseType(typeof(grn_acc))]
        public IHttpActionResult Postgrn_acc(grn_acc grn_acc)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.grn_acc.Add(grn_acc);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = grn_acc.id }, grn_acc);
        }

        // DELETE api/Grn_Acc/5
        [ResponseType(typeof(grn_acc))]
        public IHttpActionResult Deletegrn_acc(int id)
        {
            grn_acc grn_acc = db.grn_acc.Find(id);
            if (grn_acc == null)
            {
                return NotFound();
            }

            db.grn_acc.Remove(grn_acc);
            db.SaveChanges();

            return Ok(grn_acc);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool grn_accExists(int id)
        {
            return db.grn_acc.Count(e => e.id == id) > 0;
        }
    }
}