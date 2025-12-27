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
    public class FabricController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Fabric
        public IHttpActionResult GetFABRICs()
        {
            var _fabric = (from p1 in db.FABRICs
                           select new { DataId = p1.id, DataValue = p1.FABRIC1, p1.id, p1.FABRIC1 }).Distinct().ToList();

            List<FABRIC> CollectFab = new List<FABRIC>();

            FABRIC _FAB = new FABRIC();
            _FAB.id = 0;
            _FAB.FABRIC1 = " ";
            CollectFab.Add(_FAB);

            _fabric = _fabric.Union(from p1 in CollectFab
                                    select new { DataId = p1.id, DataValue = p1.FABRIC1, p1.id, p1.FABRIC1 }).OrderBy(p1 => p1.FABRIC1).ToList();


            return Ok(_fabric);
        }

        // GET api/Fabric/5
        [ResponseType(typeof(FABRIC))]
        public IHttpActionResult GetFABRIC(int id)
        {
            FABRIC fabric = db.FABRICs.Find(id);
            if (fabric == null)
            {
                return NotFound();
            }

            return Ok(fabric);
        }

        // PUT api/Fabric/5
        public IHttpActionResult PutFABRIC(int id, FABRIC fabric)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != fabric.id)
            {
                return BadRequest();
            }

            db.Entry(fabric).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FABRICExists(id))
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

        // POST api/Fabric
        [ResponseType(typeof(FABRIC))]
        public IHttpActionResult PostFABRIC(FABRIC fabric)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.FABRICs.Add(fabric);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = fabric.id }, fabric);
        }

        // DELETE api/Fabric/5
        [ResponseType(typeof(FABRIC))]
        public IHttpActionResult DeleteFABRIC(int id)
        {
            FABRIC fabric = db.FABRICs.Find(id);
            if (fabric == null)
            {
                return NotFound();
            }

            db.FABRICs.Remove(fabric);
            db.SaveChanges();

            return Ok(fabric);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool FABRICExists(int id)
        {
            return db.FABRICs.Count(e => e.id == id) > 0;
        }
    }
}