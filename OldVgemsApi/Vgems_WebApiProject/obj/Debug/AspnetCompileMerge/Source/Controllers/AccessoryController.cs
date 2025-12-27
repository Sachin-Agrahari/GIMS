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
    public class AccessoryController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Accessory    
        public IHttpActionResult GetACCESSORies()
        {
            var _accessory = (from p1 in db.ACCESSORies
                              select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).Distinct().ToList();

            List<ACCESSORY> Collectaccessory = new List<ACCESSORY>();

            ACCESSORY _ACC = new ACCESSORY();
            _ACC.ID = 0;
            _ACC.ACCESSORY1 = " ";
            Collectaccessory.Add(_ACC);

            _accessory = _accessory.Union(from p1 in Collectaccessory
                                          select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).OrderBy(p1 => p1.ACCESSORY1).ToList();

            return Ok(_accessory);
        }

        [ResponseType(typeof(ACCESSORY))]
        public IHttpActionResult GetACCESSORY(int id)
        {
            //ACCESSORY accessory = db.ACCESSORies.Find(id);
            //if (accessory == null)
            //{
            //    return NotFound();
            //}

            var _accessory = (from p1 in db.ACCESSORies
                              where ((p1.BudGroup != "G" && id == 1) || id == 0)
                              select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).Distinct().ToList();

            List<ACCESSORY> Collectaccessory = new List<ACCESSORY>();

            ACCESSORY _ACC = new ACCESSORY();
            _ACC.ID = 0;
            _ACC.ACCESSORY1 = " ";
            Collectaccessory.Add(_ACC);

            _accessory = _accessory.Union(from p1 in Collectaccessory
                                          select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).OrderBy(p1 => p1.ACCESSORY1).ToList();

            return Ok(_accessory);
        }

        // GET api/Accessory/5
        [ResponseType(typeof(ACCESSORY))]
        public IHttpActionResult GetACCESSORY(int id,int MatID)
        {
            //ACCESSORY accessory = db.ACCESSORies.Find(id);
            //if (accessory == null)
            //{
            //    return NotFound();
            //}

            var _accessory = (from p1 in db.ACCESSORies
                              where ((p1.BudGroup != "G" && id == 1) || id == 0) && (MatID > 0 && (p1.ID == MatID || p1.GroupAccessory == MatID)) 
                              select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).Distinct().ToList();

            List<ACCESSORY> Collectaccessory = new List<ACCESSORY>();

            ACCESSORY _ACC = new ACCESSORY();
            _ACC.ID = 0;
            _ACC.ACCESSORY1 = " ";
            Collectaccessory.Add(_ACC);

            _accessory = _accessory.Union(from p1 in Collectaccessory
                                          select new { ID = p1.ID, ACCESSORY1 = p1.ACCESSORY1, DataValue = p1.ACCESSORY1, DataID = p1.ID }).OrderBy(p1 => p1.ACCESSORY1).ToList();

            return Ok(_accessory);
        }

        // PUT api/Accessory/5
        public IHttpActionResult PutACCESSORY(int id, ACCESSORY accessory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != accessory.ID)
            {
                return BadRequest();
            }

            db.Entry(accessory).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ACCESSORYExists(id))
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

        // POST api/Accessory
        [ResponseType(typeof(ACCESSORY))]
        public IHttpActionResult PostACCESSORY(ACCESSORY accessory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.ACCESSORies.Add(accessory);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = accessory.ID }, accessory);
        }

        // DELETE api/Accessory/5
        [ResponseType(typeof(ACCESSORY))]
        public IHttpActionResult DeleteACCESSORY(int id)
        {
            ACCESSORY accessory = db.ACCESSORies.Find(id);
            if (accessory == null)
            {
                return NotFound();
            }

            db.ACCESSORies.Remove(accessory);
            db.SaveChanges();

            return Ok(accessory);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ACCESSORYExists(int id)
        {
            return db.ACCESSORies.Count(e => e.ID == id) > 0;
        }
    }
}