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
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;

namespace Vgems_WebApi.Controllers
{
    public class AccSizeController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/AccSize
        public IQueryable<SIZE1> GetSIZE1()
        {
            return db.SIZE1;
        }

        // GET api/AccSize/5
        [ResponseType(typeof(SIZE1))]
        public IHttpActionResult GetSIZEL(int id, int SizeID, string SizeText)
        {
            if (SizeText == "null" || SizeText == null)
                SizeText = "";

            if (SizeText != "")
            {
                string str = "update SIZE1 Set Active=1 where ACCESSORY = " + id + " and SIZEs = '" + SizeText + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            //SIZE1 size1 = db.SIZE1.Find(id);

            var Accessory = db.ACCESSORies.Where(AccID => AccID.mv_fltS.Value.Equals(1)).Select(x => x.ID).Distinct().ToList();


            var size1 = (from p1 in db.SIZE1
                         where p1.ACCESSORY == id && (p1.Active == 1 || SizeID != 0 || SizeText != "")
                         && (SizeText == "" || p1.SIZEs.StartsWith(SizeText))
                         && (SizeID == 0 || p1.id == SizeID)
                         && (p1.sizeBlock != 1 || p1.sizeBlock == null)
                         && (
                           (Accessory.Contains(p1.ACCESSORY.Value) && (p1.mv_fltS == 1 && p1.mv_fltS != null))
                           ||
                           (!Accessory.Contains(p1.ACCESSORY.Value) && (p1.mv_fltS == 0 || p1.mv_fltS == null))
                         )

                         //&& (SizeText == "" || p1.SIZEs == SizeText)
                         select new { DataID = p1.id, DataValue = p1.SIZEs }).OrderBy(p1 => p1.DataValue).Distinct().ToList();

            //var size1 = (from p1 in db.SIZE1
            //             where p1.ACCESSORY == id 
            //             select new { p1.id, p1.SIZEs }).OrderBy(p1 => p1.SIZEs).Distinct().ToList();

            if (SizeText != "")
            {
                List<SIZE1> Collectsize = new List<SIZE1>();

                SIZE1 _size = new SIZE1();
                _size.id = 0;
                _size.SIZEs = " ";
                Collectsize.Add(_size);

                size1 = size1.Union(from p1 in Collectsize
                                    select new { DataID = p1.id, DataValue = p1.SIZEs }).OrderBy(p1 => p1.DataValue).ToList();
            }

            if (size1 == null)
            {
                return NotFound();
            }

            return Ok(size1);
        }

        // PUT api/AccSize/5
        public IHttpActionResult PutSIZE1(int id, SIZE1 size1)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != size1.id)
            {
                return BadRequest();
            }

            db.Entry(size1).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SIZE1Exists(id))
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

        // POST api/AccSize
        [ResponseType(typeof(SIZE1))]
        public IHttpActionResult PostSIZE1(SIZE1 size1)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.SIZE1.Add(size1);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = size1.id }, size1);
        }

        // DELETE api/AccSize/5
        [ResponseType(typeof(SIZE1))]
        public IHttpActionResult DeleteSIZE1(int id)
        {
            SIZE1 size1 = db.SIZE1.Find(id);
            if (size1 == null)
            {
                return NotFound();
            }

            db.SIZE1.Remove(size1);
            db.SaveChanges();

            return Ok(size1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool SIZE1Exists(int id)
        {
            return db.SIZE1.Count(e => e.id == id) > 0;
        }
    }
}