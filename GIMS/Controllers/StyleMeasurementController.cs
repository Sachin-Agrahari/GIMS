using DataAccess;
using EntityClass;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class StyleMeasurementController : Controller
    {
        General objGen = new General();
        BuyerOrder_Data objOrderData = new BuyerOrder_Data();
        Size_MA objSizeType = new Size_MA();
        Style_Measurement ObjMesurement = new Style_Measurement();
        // GET: StyleMeasurement
        public ActionResult Index(string KeyNumber, int StyleId)
        {
            ViewBag.KeyNumber = KeyNumber;
            ViewBag.StyleId = StyleId;
            var Size_type = objOrderData.GetKeyStyleQtyData(KeyNumber, StyleId,null,null).Size_type;
            tblSize_MA objSizeMA = new tblSize_MA();
            objSizeMA = objSizeType.GetSize_MA(Size_type);
            ViewBag.Size_type = Size_type;
            return View(objSizeMA);
        }

        public ActionResult GetStyle_Measurement(string KeyNumber, int StyleId)
        {
            var enData = ObjMesurement.GetStyle_Measurement(KeyNumber, StyleId, 1);

            var result = from c in enData
                         select new string[] {
                           Convert.ToString(c.FabricType),
                           Convert.ToString(c.PointofMeasurement),
                           Convert.ToString(c.SizeType),
                           Convert.ToString(c.S1),
                           Convert.ToString(c.S2),
                           Convert.ToString(c.S3),
                           Convert.ToString(c.S4),
                           Convert.ToString(c.S5),
                           Convert.ToString(c.S6),
                           Convert.ToString(c.S7),
                           Convert.ToString(c.S8),
                           Convert.ToString(c.S9),
                           Convert.ToString(c.S10),
                           Convert.ToString(c.S11),
                           Convert.ToString(c.S12),
                           Convert.ToString(c.S13),
                           Convert.ToString(c.S14),
                           Convert.ToString(c.S15),
             };

            return Json(new
            {
                aaData = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveData(tbl_Style_Measurement _Style_Measurement)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                _Style_Measurement.EntryBy = objGen.GetUser();
                _Style_Measurement.UpdateBy = objGen.GetUser();
                sb.Append(ObjMesurement.InsertMeasurementEntry(_Style_Measurement));

            }
            catch (Exception e)
            {
                sb.Append(e.Message);
            }
            return Content(sb.ToString());
            //return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }


    }
}