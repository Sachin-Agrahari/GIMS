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
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi;

namespace Vgems_WebApi.Controllers
{
    public class PrintController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Print
        public IHttpActionResult GetPRINTs()
        {
            var print = (from j in db.PRINTs
                         where j.Active == 1
                         select new { j.id, j.Print1 }).Distinct().ToList();

            List<PRINT> Collectprint = new List<PRINT>();

            PRINT _print = new PRINT();
            _print.id = 0;
            _print.Print1 = " ";
            Collectprint.Add(_print);

            print = print.Union(from p1 in Collectprint
                                select new { p1.id, p1.Print1 }).OrderBy(p1 => p1.Print1).ToList();
            
            if (print == null)
            {
                return NotFound();
            }

            return Ok(print);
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
        public IHttpActionResult GetAutoPrints(string Prefix)
        {
            var Fillter = HttpContext.Current.Request.QueryString["$filter"];
            if (Fillter != null)
                Fillter = Fillter.Replace("startswith(tolower(DataValue),'", "").Replace("') eq true", "").Replace("') ge true", "");
            else
                Fillter = "";
            List<DataSearch> list = new List<DataSearch>();

            list = (from j in db.PRINTs
                    where j.Active == 1
                           && (j.Name.StartsWith(Fillter)  || Fillter == "")
                    select new DataSearch { DataID = j.id, DataValue = j.Name }).Distinct().Take(Fillter != null ? 1000 : 100).OrderBy(x => x.DataValue).ToList();

            ColourSearch objColour = new ColourSearch();
            objColour.data = list;
            objColour.totalRecordsInServer = list.Count();

            return Ok(objColour);
        }

        public IHttpActionResult GetPrintsAutoComplete(string Prefix)
        {
            var print = (from j in db.PRINTs
                         where (j.Name.Contains(Prefix) || Prefix == null)
                         select new { j.id, j.Print1 }).Distinct().Take(Prefix != null ? 1000 : 100).ToList();

            //List<PRINT> Collectprint = new List<PRINT>();

            //PRINT _print = new PRINT();
            //_print.id = 0;
            //_print.Print1 = " ";
            //Collectprint.Add(_print);

            //print = print.Union(from p1 in Collectprint
            //                    select new { p1.id, p1.Print1 }).OrderBy(p1 => p1.Print1).ToList();

            if (print == null)
            {
                return NotFound();
            }

            return Ok(print);
        }

        // GET api/Print/5
        [ResponseType(typeof(PRINT))]
        public IHttpActionResult GetPRINTs(int active, string PrintName, int id)
        {
            if (PrintName == null)
            {
                PrintName = "";
            }

            var print = (from j in db.PRINTs
                         where ((((j.Active == 1 && id == 0) || (j.id == id && id != 0)) && PrintName == "")
                                    || j.Print1 == PrintName)
                         select new { j.id, j.Print1 }).Distinct().OrderBy(p1 => p1.Print1).ToList();

            if (id != 0)
            {
                string str = "update [PRINT] Set Active =1 where id = " + id;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            if (PrintName != "" && PrintName != null)
            {
                string str = "update [PRINT] Set Active =1 where [Print] = '" + PrintName + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            if (id == 0 && PrintName == "")
            {
                List<PRINT> Collectprint = new List<PRINT>();
                PRINT _print = new PRINT();
                _print.id = 0;
                _print.Print1 = " ";
                Collectprint.Add(_print);

                print = print.Union(from p1 in Collectprint
                                    select new { p1.id, p1.Print1 }).OrderBy(p1 => p1.Print1).ToList();
            }


            if (print == null)
            {
                return NotFound();
            }

            return Ok(print);
        }

        //public IHttpActionResult GetPRINT(int id)
        //{
        //    PRINT print = db.PRINTs.Find(id);
        //    if (print == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(print);
        //}

        // PUT api/Print/5
        public IHttpActionResult PutPRINT(int id, PRINT print)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != print.id)
            {
                return BadRequest();
            }

            db.Entry(print).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PRINTExists(id))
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

        // POST api/Print
        [ResponseType(typeof(PRINT))]
        public IHttpActionResult PostPRINT(PRINT print)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.PRINTs.Add(print);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = print.id }, print);
        }

        // DELETE api/Print/5
        [ResponseType(typeof(PRINT))]
        public IHttpActionResult DeletePRINT(int id)
        {
            PRINT print = db.PRINTs.Find(id);
            if (print == null)
            {
                return NotFound();
            }

            db.PRINTs.Remove(print);
            db.SaveChanges();

            return Ok(print);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool PRINTExists(int id)
        {
            return db.PRINTs.Count(e => e.id == id) > 0;
        }
    }
}