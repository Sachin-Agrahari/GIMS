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
    public class BuyerController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Buyer
        public IQueryable<PTY_MT> GetPTY_MT()
        {
            return db.PTY_MT;
        }

        // GET api/Buyer/5
        [ResponseType(typeof(PTY_MT))]
        public IHttpActionResult GetPTY_MT(int id)
        {
            var Type = "";
            var allowedStatus = new[] { "Buyer", "NOT IN USE", "Jobber" };

            if (id == 1 || id == 8)
                allowedStatus = new[] { "Buyer" };

            if (id == 2 || id == 4)//Fabric Supplier
                allowedStatus = new[] { "Fabric Supplier", "General Supplier" };

            if (id == 3 || id == 5)//Accessory Supplier
                allowedStatus = new[] { "Accessory Supplier", "General Supplier" };

            if (id == 6)
                allowedStatus = new[] { "Buyer", "Accessory Supplier", "Fabric Supplier", "General Supplier" };


            //IQueryable<PTY_MT> pty_mt = db.PTY_MT.Where(o => allowedStatus.Contains(o.TYPE) && (o.IE_Party == "Y" || o.TYPE == "Buyer")
            //    && (id == 1 || (o.PImport == 0 && id == 2) || (o.PImport == 0 && id == 3) || (o.PImport == 1 && id == 4) || (o.PImport == 1 && id ==4)));//.Where(p => p.TYPE == Type);   
                      

            var pty_mt = (from o in db.PTY_MT
                          where 1 == 2
                          select new { o.Id, o.NAME, o.Alias, DataValue = o.Alias, DataID = o.Id }).ToList();

            if (id == 6)
            {
                pty_mt = (from o in db.PTY_MT
                          where allowedStatus.Contains(o.TYPE) && (id == 1 || (id == 6) || (o.PImport == 0 && id == 2) || (o.PImport == 0 && id == 3) || (o.PImport == 1 && id == 4) || (o.PImport == 1 && id == 4))
                          select new { o.Id, o.NAME, o.Alias, DataValue = o.Alias, DataID = o.Id }).ToList();

                List<PTY_MT> CollectStyle = new List<PTY_MT>();

                PTY_MT _pty_mt = new PTY_MT();
                _pty_mt.Id = 0;
                _pty_mt.NAME = " ";
                _pty_mt.Alias = " ";
                CollectStyle.Add(_pty_mt);

                pty_mt = pty_mt.Union(from p1 in CollectStyle
                                      select new { Id = p1.Id, NAME = p1.NAME, p1.Alias, DataValue = p1.Alias, DataID = p1.Id }).Distinct().OrderBy(p1 => p1.Alias).ToList();

            }
            else if (id == 7)
            {
                pty_mt = (from o in db.PTY_MT
                          join EO in db.EXPORT_ORDER on o.Id equals EO.BUYER_NAME
                          where EO.Job_Buyer == "B"
                          select new { o.Id, o.NAME, o.Alias, DataValue = o.Alias, DataID = o.Id }).Distinct().OrderBy(o => o.NAME).ToList();
            }
            else if (id == 8)
            {
                pty_mt = (from o in db.PTY_MT
                          join PMT in db.PTY_MT_Type on o.Id equals PMT.PTY_MTID
                          where (allowedStatus.Contains(o.TYPE) || allowedStatus.Contains(PMT.TYPE) || o.IE_Party == "Y") && o.Sampling == 1 
                          select new { o.Id, o.NAME, o.Alias, DataValue = o.NAME, DataID = o.Id }).Distinct().OrderBy(o => o.NAME).ToList();                 
            }
            else
            {
                pty_mt = (from o in db.PTY_MT
                          join PMT in db.PTY_MT_Type on o.Id equals PMT.PTY_MTID
                          where allowedStatus.Contains(o.TYPE) || allowedStatus.Contains(PMT.TYPE) || o.IE_Party == "Y"
                          select new { o.Id, o.NAME, o.Alias, DataValue = o.NAME, DataID = o.Id }).Distinct().OrderBy(o => o.NAME).ToList();
            }


            //pty_mt = pty_mt.ToList().Select(i => new PTY_MT
            //{
            //    Id = i.Id,
            //    NAME = i.NAME,
            //    Alias = i.Alias
            //}).OrderBy(i => i.Alias).ToList();




            //PTY_MT pty_mt = db.PTY_MT.Find(id);

            if (pty_mt == null)
            {
                return NotFound();
            }

            return Ok(pty_mt);
        }

        // PUT api/Buyer/5
        public IHttpActionResult PutPTY_MT(int id, PTY_MT pty_mt)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != pty_mt.Id)
            {
                return BadRequest();
            }

            db.Entry(pty_mt).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PTY_MTExists(id))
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

        // POST api/Buyer
        [ResponseType(typeof(PTY_MT))]
        public IHttpActionResult PostPTY_MT(PTY_MT pty_mt)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.PTY_MT.Add(pty_mt);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = pty_mt.Id }, pty_mt);
        }

        // DELETE api/Buyer/5
        [ResponseType(typeof(PTY_MT))]
        public IHttpActionResult DeletePTY_MT(int id)
        {
            PTY_MT pty_mt = db.PTY_MT.Find(id);
            if (pty_mt == null)
            {
                return NotFound();
            }

            db.PTY_MT.Remove(pty_mt);
            db.SaveChanges();

            return Ok(pty_mt);
        }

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