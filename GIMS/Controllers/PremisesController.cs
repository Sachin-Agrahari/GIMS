using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PremisesController : Controller
    {
        PremisesU objPremises = new PremisesU();
        // GET: Premises
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Premises()
        {
            var ProdData = objPremises.GetPremises("").Where(x => (x.Active == 1 && x.CompCode != "RCMAN403"));
            return Json(new
            {
                aaData = ProdData
            }, JsonRequestBehavior.AllowGet);
        }
    }
}