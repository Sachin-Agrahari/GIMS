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
using Vgems_WebApi.Models;
namespace Vgems_WebApi.Controllers
{
    public class StyleController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        // GET api/Default1
        public IQueryable<STYLE> GetSTYLEs()
        {
            //return db.STYLEs.Select(x => new STYLE() { x.id, x.STYLENO, x.Buyer });

            return db.STYLEs;
        }

        //// GET api/Default1
        //public List<STYLE> GetStyleSearch(string search, string styleids)
        //{
        //    // Parse and validate IDs
        //    var idsToSearch = new List<int>();

        //    // Handle null or empty `styleids`
        //    if (!string.IsNullOrWhiteSpace(styleids))
        //    {
        //        idsToSearch = styleids
        //            .Split(',')
        //            .Where(id => int.TryParse(id, out _)) // Only keep valid integers
        //            .Select(int.Parse)
        //            .ToList();
        //    }



        //    // Step 1: Initial query with search and first 200 results
        //    var initialQuery = db.STYLEs
        //        .Where(s => (search == null || s.STYLENO.Contains(search)))
        //        .Take(100)
        //        .ToList();

        //    // Step 2: Get IDs already in initialQuery
        //    var initialIds = initialQuery.Select(s => s.id).ToList();

        //    // Step 3: Filter remaining IDs
        //    var remainingIds = idsToSearch.Except(initialIds).ToList();

        //    // Step 4: Fetch remaining records matching remainingIds
        //    var additionalQuery = db.STYLEs
        //        .Where(s => remainingIds.Contains(s.id))  // Ensure we stay within the maxResults limit
        //        .ToList();

        //    // Step 5: Combine results
        //    var combinedResults = initialQuery.Concat(additionalQuery).ToList();

           
        //        return combinedResults;
        //}


        // GET api/Default1
        public List<STYLE> GetStyleSearch(string search, string styleids)
        {
            // Parse and validate IDs
            var idsToSearch = new List<int>();

            //var styleList = (from jE in db.Export_Order_Detail
            //                 join jt in db.EXPORT_ORDER on jE.KEY_NUMBER equals jt.KEY_NUMBER
            //                 where jt.Job_Buyer == "B"
            //                 select jE.STYLE).Distinct().ToList();

            // Handle null or empty `styleids`
            if (!string.IsNullOrWhiteSpace(styleids))
            {
                idsToSearch = styleids
                    .Split(',')
                    .Where(id => int.TryParse(id, out _)) // Only keep valid integers
                    .Select(int.Parse)
                    .ToList();
            }

            var initialQuery = db.STYLEs
                         .Join(db.Export_Order_Detail,
                               style => style.id,
                               detail => detail.STYLE,
                               (style, detail) => new { style, detail })
                         .Join(db.EXPORT_ORDER,
                               combined => combined.detail.KEY_NUMBER,
                               order => order.KEY_NUMBER,
                               (combined, order) => new { combined.style, order })
                         .Where(result => result.order.Job_Buyer == "B" &&
                                          (search == null || result.style.STYLENO.Contains(search)))
                         .Select(result => result.style)
                         .Distinct()
                         .Take(200)
                         .ToList();


            // Step 1: Initial query with search and first 200 results
            //var initialQuery = db.STYLEs
            //    .Where(s => (search == null || (s.STYLENO.Contains(search) && styleList.Contains(s.id))))
            //    .Take(200)
            //    .ToList();

            // Step 2: Get IDs already in initialQuery
            var initialIds = initialQuery.Select(s => s.id).ToList();

            // Step 3: Filter remaining IDs
            var remainingIds = idsToSearch.Except(initialIds).ToList();

            // Step 4: Fetch remaining records matching remainingIds
            var additionalQuery = db.STYLEs
                .Where(s => remainingIds.Contains(s.id))  // Ensure we stay within the maxResults limit
                .ToList();

            // Step 5: Combine results
            var combinedResults = initialQuery.Concat(additionalQuery).OrderBy(x => x.STYLENO).ToList();

            return combinedResults;
        }

        // GET api/Default1
        public List<STYLE> GetBuyerStyleSearch(int BuyerID, string search, string styleids)
        {
            // Parse and validate IDs
            var idsToSearch = new List<int>();

            // Handle null or empty `styleids`
            if (!string.IsNullOrWhiteSpace(styleids))
            {
                idsToSearch = styleids
                    .Split(',')
                    .Where(id => int.TryParse(id, out _)) // Only keep valid integers
                    .Select(int.Parse)
                    .ToList();
            }


            // Step 1: Initial query with search and first 200 results
            var initialQuery = db.STYLEs
                .Where(s => (s.Buyer == BuyerID && (search == null || s.STYLENO.Contains(search))))
                .Take(200)
                .ToList();

            // Step 2: Get IDs already in initialQuery
            var initialIds = initialQuery.Select(s => s.id).ToList();

            // Step 3: Filter remaining IDs
            var remainingIds = idsToSearch.Except(initialIds).ToList();

            // Step 4: Fetch remaining records matching remainingIds
            var additionalQuery = db.STYLEs
                .Where(s => remainingIds.Contains(s.id))  // Ensure we stay within the maxResults limit
                .ToList();

            // Step 5: Combine results
            var combinedResults = initialQuery.Concat(additionalQuery).ToList();

            return combinedResults;
        }




        // GET api/Default1/5
        [ResponseType(typeof(STYLE))]
        public IHttpActionResult GetSTYLE(string BuyerID, int StatusCheck, int Status, int StyleID, string activeChk)
        {
            string[] Buyersplit = BuyerID != null ? BuyerID.Split(',') : null;
            List<int> Buyers = new List<int>();
            if (Buyersplit != null)
            {
                for (int i = 0; i < Buyersplit.Length; i++)
                {
                    if (Buyersplit[i] != "")
                        Buyers.Add(int.Parse(Buyersplit[i]));
                }
            }

            var style = (from j in db.STYLEs
                         join jE in db.Export_Order_Detail on j.id equals jE.STYLE
                         join jt in db.EXPORT_ORDER on jE.KEY_NUMBER equals jt.KEY_NUMBER
                         where (Buyers.Contains(j.Buyer.Value) &&
                      //(j.Buyer == BuyerID || BuyerID == 0 ) &&
                      (((StatusCheck == 0 && j.active == "Y" && Status != 3)
                          || (jt.ShippedStatus == Status && StatusCheck == 1)
                          || (jt.ShippedStatus != 1 && Status == 4 && jt.Job_Buyer == "B")
                          || (jt.Job_Buyer == "B" && Status == 3)
                      )
                      || j.id == StyleID)
                     )
                         select new { DataID = j.id, DataValue = j.STYLENO, DataBuyer = j.Buyer }).Distinct().ToList();


            //style = style.ToList().Select(i => new STYLE
            //{
            //    id = i.id,
            //    STYLENO = i.STYLENO,
            //    Buyer = i.Buyer
            //}).ToList();


            List<STYLE> CollectStyle = new List<STYLE>();

            STYLE _style = new STYLE();
            if (Status == 3)
            {
                _style.id = 0;
                _style.STYLENO = "";
                _style.Buyer = 0;// BuyerID;
                CollectStyle.Add(_style);
            }

            style = style.Union(from p1 in CollectStyle
                                select new { DataID = p1.id, DataValue = p1.STYLENO, DataBuyer = p1.Buyer }).OrderBy(p1 => p1.DataValue).ToList();


            //List<brand> CollectBrand = new List<brand>();

            //STYLE _style = new STYLE();
            //_style.id = 0;
            //_style.brand1 = " ";
            //_style.buyer = id;
            //CollectBrand.Add(_brand);


            if (style == null)
            {
                return NotFound();
            }

            return Ok(style);

            //return db.STYLEs;
        }

        [ResponseType(typeof(STYLE))]
        public IHttpActionResult GetFromSTYLE(string BuyerID, int StatusCheck, int StyleID, string activeChk)
        {
            string[] Buyersplit = BuyerID != null ? BuyerID.Split(',') : null;
            List<int> Buyers = new List<int>();
            if (Buyersplit != null)
            {
                for (int i = 0; i < Buyersplit.Length; i++)
                {
                    if (Buyersplit[i] != "")
                        Buyers.Add(int.Parse(Buyersplit[i]));
                }
            }

            var style = (from j in db.STYLEs
                         where (Buyers.Contains(j.Buyer.Value) &&
                         //(j.Buyer == BuyerID &&
                          (((StatusCheck == 0 && j.active == "Y"))
                          || j.id == StyleID)
                         )
                         select new { DataID = j.id, DataValue = j.STYLENO, DataBuyer = j.Buyer }).Distinct().ToList();

            List<STYLE> CollectStyle = new List<STYLE>();

            STYLE _style = new STYLE();
            _style.id = 0;
            _style.STYLENO = "";
            _style.Buyer = 0;// BuyerID;
            CollectStyle.Add(_style);

            style = style.Union(from p1 in CollectStyle
                                select new { DataID = p1.id, DataValue = p1.STYLENO, DataBuyer = p1.Buyer }).OrderBy(p1 => p1.DataValue).ToList();


            if (style == null)
            {
                return NotFound();
            }

            return Ok(style);


        }


        // GET api/Default1/5
        [ResponseType(typeof(STYLE))]
        public IHttpActionResult GetSTYLE(int BuyerID)
        {
            var style = (from p1 in db.STYLEs
                         where p1.Buyer == BuyerID && p1.active == "Y"
                         select new { p1.id, p1.STYLENO, p1.Buyer }).ToList();

            //List<STYLE> style = db.STYLEs.Where(p => p.Buyer == BuyerID && p.active == "Y").ToList(); 
            //style = style.ToList().Select(i => new STYLE
            //{
            //    id = i.id,
            //    STYLENO = i.STYLENO,
            //    Buyer = i.Buyer
            //}).OrderBy(i => i.STYLENO).ToList();

            List<STYLE> CollectStyle = new List<STYLE>();

            STYLE _style = new STYLE();
            _style.id = 0;
            _style.STYLENO = " ";
            _style.Buyer = BuyerID;
            CollectStyle.Add(_style);

            style = style.Union(from p1 in CollectStyle
                                select new { p1.id, p1.STYLENO, p1.Buyer }).OrderBy(p1 => p1.STYLENO).ToList();

            if (style == null)
            {
                return NotFound();
            }
            return Ok(style);

            //return db.STYLEs;
        }

        [HttpGet]
        //[ResponseType(typeof(Style))]
        public IHttpActionResult CheckValidStyle(string StyleName, int BuyerID, int StyleID, int Status)
        {
            List<Style> details = new List<Style>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            StyleName = StyleName.Replace("@", "&");
            if (Status == 1 && BuyerID != 0)
            {
                str = "sp_Ol_InsertStyle '" + StyleName + "'," + BuyerID;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            if (StyleID == 0)
                str = "Select ID,STYLENO,Buyer from Style where STYLENO = '" + StyleName + "' and Buyer = " + BuyerID;
            else
                str = "Select ID,STYLENO,Buyer from Style where id = " + StyleID;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            Style CommonDet = new Style();
            foreach (DataRow dtrow in dt.Rows)
            {
                str = "update Style Set Active ='Y' where STYLENO = '" + StyleName + "' and Buyer = " + BuyerID;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                CommonDet = new Style();
                CommonDet.DataID = int.Parse(dtrow["ID"].ToString());
                CommonDet.DataValue = dtrow["STYLENO"].ToString();
                CommonDet.Buyer = int.Parse(dtrow["Buyer"].ToString());
                details.Add(CommonDet);
            }

            return Ok(details);

            //return details.ToArray();
        }

        //[ResponseType(typeof(STYLE))]
        //public IHttpActionResult GetSTYLE(int id)
        //{
        //    STYLE style = db.STYLEs.Find(id);
        //    if (style == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(style);
        //}

        // PUT api/Default1/5

        public IHttpActionResult PutSTYLE(int id, STYLE style)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != style.id)
            {
                return BadRequest();
            }

            db.Entry(style).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!STYLEExists(id))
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

        // POST api/Default1
        [ResponseType(typeof(STYLE))]
        public IHttpActionResult PostSTYLE(STYLE style)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.STYLEs.Add(style);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = style.id }, style);
        }

        // DELETE api/Default1/5
        [ResponseType(typeof(STYLE))]
        public IHttpActionResult DeleteSTYLE(int id)
        {
            STYLE style = db.STYLEs.Find(id);
            if (style == null)
            {
                return NotFound();
            }

            db.STYLEs.Remove(style);
            db.SaveChanges();

            return Ok(style);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool STYLEExists(int id)
        {
            return db.STYLEs.Count(e => e.id == id) > 0;
        }
    }
}