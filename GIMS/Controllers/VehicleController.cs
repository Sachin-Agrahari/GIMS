using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GIMS.Models;

namespace GIMS.Controllers
{
           
    public class VehicleController : Controller
    {
      //  data_Access_Layer.db db = new data_Access_Layer.db();

        // GET: /Vehicle/
        public ActionResult Index()
        {
            return View();
        }

        // GET Vehicle/GetGrid
        //public ActionResult GetGrid()
        //{
        //    var tak = db.Roles.ToArray();

        //    var result = from c in tak
        //                 select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
        //    Convert.ToString(c.RoleName), 
        //    Convert.ToString(c.IsActive), 
        //     };
        //    return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        //}
	}
}