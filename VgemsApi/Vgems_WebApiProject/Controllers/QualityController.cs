using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;

namespace Vgems_WebApi.Controllers
{
    public class QualityController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Quality
        public IQueryable<QUALITY> GetQUALITies()
        {
            return db.QUALITies;
        }

        // GET api/Quality/5
        [ResponseType(typeof(QUALITY))]
        public IHttpActionResult GetQUALITY(string id)
        {
            //QUALITY quality = db.QUALITies.Find(id);

            //IQueryable<QUALITY> quality = (from j in db.QUALITies
            //                               where j.FABRIC == id
            //                           select j).Distinct();

            //quality = quality.ToList().Select(i => new QUALITY
            //{
            //    Id = i.Id,
            //    QUALITY1 = i.QUALITY1,
            //    DataId = i.Id,
            //    DataValue = i.QUALITY1
            //}).OrderBy(i => i.QUALITY1).AsQueryable();

            string[] qualitysplit = id != null ? id.Split(',') : null;
            List<int> qualitys = new List<int>();
            if (qualitysplit != null)
            {
                for (int i = 0; i < qualitysplit.Length; i++)
                {
                    if (qualitysplit[i] != "")
                        qualitys.Add(int.Parse(qualitysplit[i]));
                }
            }


            var quality = (from p1 in db.QUALITies
                           where qualitys.Contains(p1.FABRIC.Value)  //p1.FABRIC == id
                           select new { DataId = p1.Id, DataValue = p1.QUALITY1, p1.Id, p1.QUALITY1 }).Distinct().ToList().OrderBy(i => i.QUALITY1);

            if (quality == null)
            {
                return NotFound();
            }

            return Ok(quality);
        }

        class DataSearch
        {
            public string DataValue { get; set; }
            public int DataID { get; set; }
        }

        class ColourSearch
        {
            public List<DataSearch> data { get; set; }
            public int totalRecordsInServer { get; set; }
        }

        [HttpGet]
        public IHttpActionResult GetAutoQualitys(string FabricID, string Prefix)
        {
            var Fillter = HttpContext.Current.Request.QueryString["$filter"];
            if (Fillter != null)
                Fillter = Fillter.Replace("startswith(tolower(DataValue),'", "").Replace("') eq true", "").Replace("') ge true", "");
            else
                Fillter = "";

            string[] qualitysplit = FabricID != null ? FabricID.Split(',') : null;
            List<int> qualitys = new List<int>();
            if (qualitysplit != null)
            {
                for (int i = 0; i < qualitysplit.Length; i++)
                {
                    if (qualitysplit[i] != "")
                        qualitys.Add(int.Parse(qualitysplit[i]));
                }
            }

            List<DataSearch> list = new List<DataSearch>();

            list = (from p1 in db.QUALITies
                    where (qualitys.Contains(p1.FABRIC.Value) || qualitys.Count == 0) && (p1.QUALITY1.Contains(Fillter) || Fillter == "") //p1.FABRIC == id
                    select new DataSearch { DataID = p1.Id, DataValue = p1.QUALITY1 }).Distinct().Take(Fillter != null ? 1000 : 100).OrderBy(x => x.DataValue).ToList();

            ColourSearch objColour = new ColourSearch();
            objColour.data = list;
            objColour.totalRecordsInServer = list.Count();

            return Ok(objColour);
        }

        [ResponseType(typeof(QUALITY))]
        public IHttpActionResult GetQualityAutoComplete(string FabricID, string Prefix)
        {

            string[] qualitysplit = FabricID != null ? FabricID.Split(',') : null;
            List<int> qualitys = new List<int>();
            if (qualitysplit != null)
            {
                for (int i = 0; i < qualitysplit.Length; i++)
                {
                    if (qualitysplit[i] != "")
                        qualitys.Add(int.Parse(qualitysplit[i]));
                }
            }


            var quality = (from p1 in db.QUALITies
                           where (qualitys.Contains(p1.FABRIC.Value) || qualitys.Count == 0) && (p1.QUALITY1.Contains(Prefix) || Prefix == null) //p1.FABRIC == id
                           select new { DataId = p1.Id, DataValue = p1.QUALITY1, p1.Id, p1.QUALITY1 }).Distinct().Take(Prefix != null ? 1000 : 100).ToList().OrderBy(i => i.QUALITY1);

            if (quality == null)
            {
                return NotFound();
            }

            return Ok(quality);
        }


        // PUT api/Quality/5
        public IHttpActionResult PutQUALITY(int id, QUALITY quality)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != quality.Id)
            {
                return BadRequest();
            }

            db.Entry(quality).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QUALITYExists(id))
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

        // POST api/Quality
        [ResponseType(typeof(QUALITY))]
        public IHttpActionResult PostQUALITY(QUALITY quality)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.QUALITies.Add(quality);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = quality.Id }, quality);
        }

        // DELETE api/Quality/5
        [ResponseType(typeof(QUALITY))]
        public IHttpActionResult DeleteQUALITY(int id)
        {
            QUALITY quality = db.QUALITies.Find(id);
            if (quality == null)
            {
                return NotFound();
            }

            db.QUALITies.Remove(quality);
            db.SaveChanges();

            return Ok(quality);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool QUALITYExists(int id)
        {
            return db.QUALITies.Count(e => e.Id == id) > 0;
        }
    }
}