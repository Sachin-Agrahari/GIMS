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
    public class BrandController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Brand
        public IQueryable<brand> Getbrands()
        {
            return db.brands;
        }

        // GET api/Brand/5
        [ResponseType(typeof(brand))]
        public IHttpActionResult Getbrand(string id)
        {
            //  brand brand = db.brands.Find(id);

            // IQueryable<brand> _brand = db.brands.Where(p => p.buyer == id);

            //var _brandNew = _brand.ToList().Select(i => new brand
            // {
            //     id = i.id,
            //     brand1 = i.brand1
            // }).OrderBy(i => i.brand1).AsQueryable();

            string[] BuyerSplit = id.Split(',');
            List<int> Buyers = new List<int>();
            for (int i = 0; i < BuyerSplit.Length; i++)
            {
                if (BuyerSplit[i] != "")
                    Buyers.Add(int.Parse(BuyerSplit[i]));
            }

            var _brandNew = (from p1 in db.brands
                             where Buyers.Contains(p1.buyer.Value) //p1.buyer ==  id
                             select new { p1.id, p1.brand1 }).ToList();

            List<brand> CollectBrand = new List<brand>();

            brand _brand = new brand();
            _brand.id = 0;
            _brand.brand1 = " ";
            _brand.buyer = 0;
            CollectBrand.Add(_brand);

            _brandNew = _brandNew.Union(from p1 in CollectBrand
                                        select new { p1.id, p1.brand1 }).ToList();

            //_brandNew = _brandNew.Select(p1 => new { p1.id, p1.brand1, DataValue = p1.brand1, DataID = p1.id }).OrderBy(p1 => p1.brand1);//.ToList();

            var _bNew = _brandNew.Select(x => new
            {
                x.id,
                x.brand1,
                DataValue = x.brand1,
                DataID = x.id
            }).OrderBy(p1 => p1.brand1).ToList();

            if (_bNew == null)
            {
                return NotFound();
            }

            return Ok(_bNew);
        }

        // PUT api/Brand/5
        public IHttpActionResult Putbrand(int id, brand brand)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != brand.id)
            {
                return BadRequest();
            }

            db.Entry(brand).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!brandExists(id))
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

        // POST api/Brand
        [ResponseType(typeof(brand))]
        public IHttpActionResult Postbrand(brand brand)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.brands.Add(brand);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = brand.id }, brand);
        }

        // DELETE api/Brand/5
        [ResponseType(typeof(brand))]
        public IHttpActionResult Deletebrand(int id)
        {
            brand brand = db.brands.Find(id);
            if (brand == null)
            {
                return NotFound();
            }

            db.brands.Remove(brand);
            db.SaveChanges();

            return Ok(brand);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool brandExists(int id)
        {
            return db.brands.Count(e => e.id == id) > 0;
        }
    }
}