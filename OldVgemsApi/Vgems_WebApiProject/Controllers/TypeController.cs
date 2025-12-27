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
    public class TypeController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Type
        public IQueryable<TYPE> GetTYPEs()
        {
            return db.TYPEs;
        }

        // GET api/Type/5
        [ResponseType(typeof(TYPE))]
        public IHttpActionResult GetTYPE(int id)
        {
            //TYPE type = db.TYPEs.Find(id);

            //var type = (from p1 in db.TYPEs
            //            where p1.ACCESSORY == id
            //            select new { p1.id, p1.TYPE1 }).OrderBy(p1 => p1.TYPE1).Distinct().AsQueryable();

            var Accessory = db.ACCESSORies.Where(AccID => AccID.mv_flt.Value.Equals(1)).Select(x => x.ID).Distinct().ToList();

            var type = (from p1 in db.TYPEs
                        where p1.ACCESSORY == id && p1.typeBlock != 1
                            && (
                                (Accessory.Contains(p1.ACCESSORY.Value) && p1.mv_flt == 1)
                                ||
                                (!Accessory.Contains(p1.ACCESSORY.Value) && (p1.mv_flt == 0 || p1.mv_flt == null))
                               )
                        select new { id = p1.id, TYPE1 = p1.TYPE1, DataValue = p1.TYPE1, DataID = p1.id }).Distinct().ToList();

            List<TYPE> CollectType = new List<TYPE>();

            TYPE _type = new TYPE();
            _type.id = 0;
            _type.TYPE1 = " ";
            CollectType.Add(_type);

            type = type.Union(from p1 in CollectType
                              select new { id = p1.id, TYPE1 = p1.TYPE1, DataValue = p1.TYPE1, DataID = p1.id }).OrderBy(p1 => p1.TYPE1).ToList();

            if (type == null)
            {
                return NotFound();
            }

            return Ok(type);
        }

        // PUT api/Type/5
        public IHttpActionResult PutTYPE(int id, TYPE type)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != type.id)
            {
                return BadRequest();
            }

            db.Entry(type).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TYPEExists(id))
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

        // POST api/Type
        [ResponseType(typeof(TYPE))]
        public IHttpActionResult PostTYPE(TYPE type)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.TYPEs.Add(type);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = type.id }, type);
        }

        // DELETE api/Type/5
        [ResponseType(typeof(TYPE))]
        public IHttpActionResult DeleteTYPE(int id)
        {
            TYPE type = db.TYPEs.Find(id);
            if (type == null)
            {
                return NotFound();
            }

            db.TYPEs.Remove(type);
            db.SaveChanges();

            return Ok(type);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool TYPEExists(int id)
        {
            return db.TYPEs.Count(e => e.id == id) > 0;
        }
    }
}