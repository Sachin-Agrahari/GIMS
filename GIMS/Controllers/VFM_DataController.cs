
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class VFM_DataController : Controller
    {
        //
        // GET: /VFM_Data/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DebitNoteList(string PartyName)
        {
            ViewBag.PartyName = "Neeta "; //PartyName;
            return View();
        }
         
        public ActionResult DebitNoteListData(string PartyName)
        {
            VFM_Connector objVFM = new VFM_Connector();
            var tak = objVFM.GetDebitNoteList(PartyName);

            //int rowcnt = 0;
            var result = from c in tak
                         select new string[] {                           
                           Convert.ToString(c["V_NAME"]),
                           Convert.ToString(c["INVOICE_NO"]),
                           Convert.ToString(c["INVOICE_DT"]),
                           Convert.ToString(c["CH_BILL_NO"]),
                           Convert.ToString(c["CH_BILL_DT"]),
                           Convert.ToString(c["AMOUNT"]),                       
                           Convert.ToString(c["VOUCHER_NO"]),
                            Convert.ToString(c["COMPNO"]),
                             Convert.ToString(c["TC"]),
                              Convert.ToString(c["VOUCHER_DT"]) 
             };


            return Json(new { d = tak }, JsonRequestBehavior.AllowGet);
        }



    }
}