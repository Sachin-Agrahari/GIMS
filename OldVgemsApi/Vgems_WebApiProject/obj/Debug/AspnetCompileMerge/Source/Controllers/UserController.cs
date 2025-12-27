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
    public class UserController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/User
        public IQueryable<USER_RIGHT> GetUSER_RIGHT()
        {
            return db.USER_RIGHT;
        }

        // GET api/User/5
        [ResponseType(typeof(USER_RIGHT))]
        public IHttpActionResult GetUSER_RIGHT(int id)
        {
            //USER_RIGHT user_right = db.USER_RIGHT.Find(id);

            if (id == 1)
            {
                //var user_right = (from j in db.USER_RIGHT
                //                  join jt in db.EXPORT_ORDER on j.id equals jt.MERCHANDISER
                //                  select new { j.id, j.User }).Distinct().OrderBy(j => j.User);

                var user_right = (from j in db.USER_RIGHT
                                  where j.DEPT == 12
                                  select new { id = j.id, User = j.User, DataID = j.id, DataValue = j.User }).Distinct().OrderBy(j => j.User);


                if (user_right == null)
                {
                    return NotFound();
                }

                return Ok(user_right);

            }
            else
            {
                var user_right = (from j in db.USER_RIGHT
                                  join jt in db.EXPORT_ORDER on j.id equals jt.prodMerchandiser
                                  select new { id = j.id, User = j.User, DataID = j.id, DataValue = j.User }).Distinct().OrderBy(j => j.User);
                if (user_right == null)
                {
                    return NotFound();
                }

                return Ok(user_right);
            }

        }

        // PUT api/User/5
        public IHttpActionResult PutUSER_RIGHT(int id, USER_RIGHT user_right)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != user_right.id)
            {
                return BadRequest();
            }

            db.Entry(user_right).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!USER_RIGHTExists(id))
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

        // POST api/User
        [ResponseType(typeof(USER_RIGHT))]
        public IHttpActionResult PostUSER_RIGHT(USER_RIGHT user_right)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.USER_RIGHT.Add(user_right);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = user_right.id }, user_right);
        }

        // DELETE api/User/5
        [ResponseType(typeof(USER_RIGHT))]
        public IHttpActionResult DeleteUSER_RIGHT(int id)
        {
            USER_RIGHT user_right = db.USER_RIGHT.Find(id);
            if (user_right == null)
            {
                return NotFound();
            }

            db.USER_RIGHT.Remove(user_right);
            db.SaveChanges();

            return Ok(user_right);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool USER_RIGHTExists(int id)
        {
            return db.USER_RIGHT.Count(e => e.id == id) > 0;
        }
    }
}