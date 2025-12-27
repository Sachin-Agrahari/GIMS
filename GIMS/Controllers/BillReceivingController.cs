using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class BillReceivingController : Controller
    {
        RecvBill objRec = new RecvBill();
        General objgen = new General();
        // GET: BillReceiving
        public ActionResult Index()
        {

            ViewBag.BackDate = objRec.GetBackDateAllowed(objgen.GetUser());
            return View();
        }



        //[HttpPost]
        //public ActionResult SaveReceive_BillAWB(Receive_Bill_AWB[] _Receive_Bill_AWB)
        //{
        //    try
        //    {
        //        objRec.SaveReceive_BillAWB(_Receive_Bill_AWB);
        //    }
        //    catch (Exception e)
        //    {
        //        //  return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }

        //    return Content("");
        //}

        public JsonResult SaveReceive_Bill(List<Receive_Bill> _Receive_Bill, Receive_Bill_AWB[] _Receive_Bill_AWB,int mode,string grnDt,string grnNo)
        {
            string ret = "";
            try
            {
                ret = objRec.SaveReceive_Bill(mode, grnNo, grnDt, _Receive_Bill, _Receive_Bill_AWB, objgen.GetUser(), objgen.GetUserIP(), CommonModule.ConvertStringToInt(objgen.GetUserID()), CommonModule.ConvertStringToInt(objgen.GetLoginCompanyID()), objgen.GetLoginCompCode());
              //  objRec.SaveReceive_BillAWB(_Receive_Bill_AWB);
            }
            catch (Exception e)
            {
                //  return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            return Json(new { json = ret }); 
        }
    }
}