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
    public class OperationController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Operation
        public IQueryable<operation> Getoperations()
        {
            return db.operations.Where(x => x.Id == 0);
        }

        // GET api/Operation/5
        [ResponseType(typeof(operation))]
        public IHttpActionResult Getoperation(int id)
        {
            operation operation = db.operations.Find(id);
            if (operation == null)
            {
                return NotFound();
            }

            return Ok(operation);
        }

        [ResponseType(typeof(operation))]
        public IHttpActionResult GetOperation(String OperationName, int DeptID, int opid)
        {
            if (OperationName == null)
            {
                OperationName = "";
            }
            var operation = (from j in db.operations
                             where (OperationName == "" || j.OPDesc.StartsWith(OperationName))
                                    && (opid == 0 || j.Id == opid)
                             orderby j.OPDesc
                             select new { DataID = j.Id, DataValue = j.OPDesc }).Distinct().ToList().Take(20);

            operation = operation.OrderBy(p1 => p1.DataValue).ToList();

            if (operation == null)
            {
                return NotFound();
            }

            return Ok(operation);

        }

        // PUT api/Operation/5
        public IHttpActionResult Putoperation(int id, operation operation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != operation.Id)
            {
                return BadRequest();
            }

            db.Entry(operation).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!operationExists(id))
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

        // POST api/Operation
        [ResponseType(typeof(operation))]
        public IHttpActionResult Postoperation(operation operation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.operations.Add(operation);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = operation.Id }, operation);
        }

        // DELETE api/Operation/5
        [ResponseType(typeof(operation))]
        public IHttpActionResult Deleteoperation(int id)
        {
            operation operation = db.operations.Find(id);
            if (operation == null)
            {
                return NotFound();
            }

            db.operations.Remove(operation);
            db.SaveChanges();

            return Ok(operation);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool operationExists(int id)
        {
            return db.operations.Count(e => e.Id == id) > 0;
        }
    }
}