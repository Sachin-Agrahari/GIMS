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
    public class PTY_MTController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // List<PTY_MT> _pty_mt = new List<PTY_MT>();


        public IEnumerable<PTY_MT> Get(string sLookUpString)
        {
            List<PTY_MT> _pty_mt = new List<PTY_MT>();
            _pty_mt = (from j in db.PTY_MT
                       join PT in db.PTY_MT_Type on j.Id equals PT.PTY_MTID
                           where j.Alias.Contains(sLookUpString) && j.GST_No != "" && PT.TYPE == "Transporter"
                           select j
                        ).Distinct().OrderBy(i => i.Alias).Take(10).ToList();

            return _pty_mt;

            //if (pTY_MT == null)
            //{
            //    return NotFound();
            //}

            //return Ok(pTY_MT);

        }

        public IEnumerable<PTY_MT> GetPartyDetail(int id)
        {
            List<PTY_MT> _pty_mt = new List<PTY_MT>();
            _pty_mt = (from j in db.PTY_MT                      
                       where j.Id == id
                       select j
                        ).Distinct().OrderBy(i => i.Alias).Take(10).ToList();

            return _pty_mt;
             
        }


        public IEnumerable<PTY_MT> GetRecTypeParty()
        {
          //  List<PTY_MT> _pty_mt = new List<PTY_MT>();
           var _pty_mt = (from j in db.PTY_MT
                       where j.mvRec_bill == "Y"
                          select j
                        ).Distinct().ToList().OrderBy(i => i.Alias);

            return _pty_mt;

        }

        //// GET: api/PTY_MT
        //public IQueryable<PTY_MT> GetPTY_MT()
        //{
        //    return db.PTY_MT;
        //}

        //// GET: api/PTY_MT/5
        //[ResponseType(typeof(PTY_MT))]
        //public IHttpActionResult GetPTY_MT(int id)
        //{
        //    PTY_MT pTY_MT = db.PTY_MT.Find(id);
        //    if (pTY_MT == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(pTY_MT);
        //}

        //// PUT: api/PTY_MT/5
        //[ResponseType(typeof(void))]
        //public IHttpActionResult PutPTY_MT(int id, PTY_MT pTY_MT)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    if (id != pTY_MT.Id)
        //    {
        //        return BadRequest();
        //    }

        //    db.Entry(pTY_MT).State = EntityState.Modified;

        //    try
        //    {
        //        db.SaveChanges();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!PTY_MTExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return StatusCode(HttpStatusCode.NoContent);
        //}

        //// POST: api/PTY_MT
        //[ResponseType(typeof(PTY_MT))]
        //public IHttpActionResult PostPTY_MT(PTY_MT pTY_MT)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    db.PTY_MT.Add(pTY_MT);
        //    db.SaveChanges();

        //    return CreatedAtRoute("DefaultApi", new { id = pTY_MT.Id }, pTY_MT);
        //}

        //// DELETE: api/PTY_MT/5
        //[ResponseType(typeof(PTY_MT))]
        //public IHttpActionResult DeletePTY_MT(int id)
        //{
        //    PTY_MT pTY_MT = db.PTY_MT.Find(id);
        //    if (pTY_MT == null)
        //    {
        //        return NotFound();
        //    }

        //    db.PTY_MT.Remove(pTY_MT);
        //    db.SaveChanges();

        //    return Ok(pTY_MT);
        //}

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool PTY_MTExists(int id)
        {
            return db.PTY_MT.Count(e => e.Id == id) > 0;
        }
    }
}