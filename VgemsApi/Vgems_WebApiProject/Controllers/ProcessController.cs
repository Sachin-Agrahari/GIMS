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
    public class ProcessController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Process
        public IHttpActionResult GetProcesses()
        {
            var process = (from j in db.Processes
                         where j.Active == true
                           select new { j.Id, j.Process_Type }).OrderBy(j => j.Process_Type);

            if (process == null)
            {
                return NotFound();
            }

            return Ok(process);
        }

        // GET api/Process/5
        [ResponseType(typeof(Process))]
        public IHttpActionResult GetProcess(int id)
        {
            Process process = db.Processes.Find(id);
            if (process == null)
            {
                return NotFound();
            }

            return Ok(process);
        }

        // PUT api/Process/5
        public IHttpActionResult PutProcess(int id, Process process)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != process.Id)
            {
                return BadRequest();
            }

            db.Entry(process).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProcessExists(id))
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

        // POST api/Process
        [ResponseType(typeof(Process))]
        public IHttpActionResult PostProcess(Process process)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Processes.Add(process);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = process.Id }, process);
        }

        // DELETE api/Process/5
        [ResponseType(typeof(Process))]
        public IHttpActionResult DeleteProcess(int id)
        {
            Process process = db.Processes.Find(id);
            if (process == null)
            {
                return NotFound();
            }

            db.Processes.Remove(process);
            db.SaveChanges();

            return Ok(process);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ProcessExists(int id)
        {
            return db.Processes.Count(e => e.Id == id) > 0;
        }
    }
}