
using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{

    public class BOMController : Controller
    {
        BOM DbBOM = new BOM();
        // GET: /BOM/
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetBOMAccessoryList(string KEY_NUMBER, string Accessory, string StyleId, int ShrinkWindow)
        {
            var Accessorys = DbBOM.GetBOMAccessory(KEY_NUMBER, Accessory, StyleId, ShrinkWindow).Select(x => new
            {
                Id = x.id,
                Accessory = x.Accessory,
                ShrinkAllow = x.ShrinkAllow
            }).OrderBy(x => x.Accessory);
            return Json(Accessorys, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetBOMFabricList(string KEY_NUMBER, string fabricType, string StyleId)
        {
            var fabrics = DbBOM.GetBOMFabric(KEY_NUMBER, fabricType, StyleId).Select(x => new
            {
                Id = x.id,
                FABRIC = x.FABRIC
            }).OrderBy(x => x.FABRIC);
            return Json(fabrics, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBOMPrintList(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId)
        {

            var fabrics = DbBOM.GetBOMPrint(KEY_NUMBER, fabricType, StyleId, FabricId).Select(x => new
            {
                Id = x.id,
                Print = x.Print
            });
            return Json(fabrics, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBOMColourList(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId, string PrintId)
        {
            var Colours = DbBOM.GetBOMColour(KEY_NUMBER, fabricType, StyleId, FabricId, PrintId).Select(x => new
            {
                Id = x.id,
                Colour = x.NAME
            });
            return Json(Colours, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetBOMAccessoryTypeList(string KEY_NUMBER, string Accessory, string StyleId)
        {
            var fabrics = DbBOM.GetBOMAccessoryType(KEY_NUMBER, Accessory, StyleId).Select(x => new
            {
                Id = x.id,
                TYPE = x.TYPE
            });
            return Json(fabrics, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBOMAccessorySizeList(string KEY_NUMBER, string Accessory, string Type, string StyleId)
        {
            var fabrics = DbBOM.GetBOMAccessorySize(KEY_NUMBER, Accessory, Type, StyleId).Select(x => new
            {
                Id = x.id,
                Size = x.Size
            });
            return Json(fabrics, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetBOMQualityList(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId, string PrintId, string ColourId)
        {
            var QUALITYs = DbBOM.GetBOMQuality(KEY_NUMBER, fabricType, StyleId, FabricId, PrintId, ColourId).Select(x => new
            {
                Id = x.Id,
                QUALITY = x.QUALITY
            }).OrderBy(x => x.QUALITY);
            return Json(QUALITYs, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMaterialConsumptionApprovalData(string KEY_NUMBER,string MatType)
        {
            var MatData = DbBOM.MaterialConsumptionApprovalList(KEY_NUMBER, "", MatType);
            //    '.Select(x => new
            //{
            //    Id = x.Id,
            //    QUALITY = x.QUALITY
            //}).OrderBy(x => x.QUALITY); 
            return Json(new { d = MatData.ToList() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult MaterialConsumptionApproval(string KEY_NUMBER, string type)
        {
            ViewBag.KeyNumber = KEY_NUMBER;
            ViewBag.type = type;
            return View();
        }

        public ActionResult MaterialConsumptionApprovals(string KEY_NUMBER)
        {
            ViewBag.KeyNumber = KEY_NUMBER;
            return View();
        }

        public string MaterialConsumptionApprovalSave(En_BOM[] GridJdata,string type)
        {
            foreach (En_BOM row in GridJdata.ToList())
            {
                DbBOM.MaterialConsumptionApprovalSave(row, type);
            }
            return "1";
        }



        public ActionResult StyleBOM_Split(string KEY_NUMBER)
        {
            ViewBag.KeyNumber = KEY_NUMBER;
            return View();
        }


    }
}