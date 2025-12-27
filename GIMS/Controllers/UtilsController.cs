using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class UtilsController : Controller
    {
        // GET: Utils
        public ActionResult LiveConnection()
        {
            return View();
        }

        public ActionResult LiveConnectionData(int Refresh)
        {
            Utils objutils = new Utils();

            return Json(objutils.GetLiveConnection(Refresh), JsonRequestBehavior.AllowGet);
        }


          public ActionResult SendMail()
          {
            ViewBag.EmailFrom = "akashmishra31869@gmail.com";
            return View();
          }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Sendmails(string ToEmail, string FromEmail, string EmailSubject, string EmailBody)
        {
            var Name = Session["LoginName"];
            return Json("Email Send SuccessFully");
        }  
    }
}