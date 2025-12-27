
using DataAccess;
using EntityClass;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class CadMarkerController : Controller
    {
        BuyerOrder_Data DbStyle = new BuyerOrder_Data();
        // GET: /CadMarker/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create(string Key_number, int id)
        {
            tblCadMarkerMaster ObjCadMarkerMaster = db.tblCadMarkerMasters.Find(id);
            if (ObjCadMarkerMaster == null)
                ObjCadMarkerMaster = new tblCadMarkerMaster();
            else
            {
                ObjCadMarkerMaster.StyleId = Array.ConvertAll<string, int>(ObjCadMarkerMaster.StyleIds.Split(','), int.Parse);
                ObjCadMarkerMaster.Approved_Status = false;
            }
            ViewBag.Style = new SelectList(DbStyle.GetStyleQtyDataList(Key_number), "StyleID", "StyleNO");
            ViewBag.Description = new SelectList(DbStyle.GetExport_Order_Detail(Key_number).GroupBy(x => x.DESCRIPTION, (key, g) => new { DESCRIPTION = key, Cars = g.ToList() }), "DESCRIPTION", "DESCRIPTION");

            GGWebService WService = new GGWebService();
            General objGen = new General();
            DataTable dt = WService.GetPermissions("CAD MARKER", objGen.GetUser());
            DataView Dv = dt.DefaultView;
            Dv.RowFilter = " PermissionName = 'CAD MARKER APPROVAL' ";
            ViewBag.Approval = Dv.Count == 0 ? "0" : "1";


            return View(ObjCadMarkerMaster);
        }

        private SIContext db = new SIContext();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(tblCadMarkerMaster ObjCadMarkerMaster, HttpPostedFileBase AttachFile, String SearchFile)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                string extension = "";
                if (ModelState.IsValid)
                {
                    if (AttachFile != null)
                    {
                        extension = Path.GetExtension(AttachFile.FileName);
                        if (extension.Trim().ToUpper() != ".xlsx".Trim().ToUpper() && extension.Trim().ToUpper() != ".xls".Trim().ToUpper() && extension.Trim().ToUpper() != ".pdf".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpeg".Trim().ToUpper() && extension.Trim().ToUpper() != ".jpg".Trim().ToUpper())
                        {
                            sb.Append("Select pdf,xlsx,jpg,jpeg or xls Type Only");
                            return Content(sb.ToString());
                        }
                    }

                    if (ObjCadMarkerMaster.MatType == "F")
                    {
                        if (ObjCadMarkerMaster.FabricId == null || ObjCadMarkerMaster.FabricId == 0)
                        {
                            sb.Append("Select Fabric");
                            return Content(sb.ToString());
                        }
                    }
                    else if (ObjCadMarkerMaster.MatType == "A")
                    {
                        if (ObjCadMarkerMaster.AccessoryId == null || ObjCadMarkerMaster.AccessoryId == 0)
                        {
                            sb.Append("Select Accessory");
                            return Content(sb.ToString());
                        }
                    }

                    GGWebService WService = new GGWebService();
                    General objGen = new General();
                    DataTable dt = WService.GetPermissions("CAD MARKER", objGen.GetUser());
                    DataView Dv = dt.DefaultView;
                    Dv.RowFilter = " PermissionName = 'CAD MARKER APPROVAL' ";



                    ObjCadMarkerMaster.id = ObjCadMarkerMaster.id == 0 ? null : ObjCadMarkerMaster.id;

                    ObjCadMarkerMaster.StyleIds = string.Join(",", ObjCadMarkerMaster.StyleId);
                    if (ObjCadMarkerMaster.PrintId != null)
                        ObjCadMarkerMaster.PrintIds = string.Join(",", ObjCadMarkerMaster.PrintId);
                    if (ObjCadMarkerMaster.ColourId != null)
                        ObjCadMarkerMaster.ColourIds = string.Join(",", ObjCadMarkerMaster.ColourId);

                    if (ObjCadMarkerMaster.AccTypeId != null)
                        ObjCadMarkerMaster.AccTypeIds = string.Join(",", ObjCadMarkerMaster.AccTypeId);

                    ObjCadMarkerMaster.Approved_Status = ObjCadMarkerMaster.Approved_Status == null ? false : ObjCadMarkerMaster.Approved_Status;
                    if (Dv.Count == 1 && ObjCadMarkerMaster.Approved_Status)
                    {
                        ObjCadMarkerMaster.Approved_By = objGen.GetUser();
                        ObjCadMarkerMaster.Approved_DTTM = DateTime.Now;
                    }

                    CAD_Marker_Data cad = new CAD_Marker_Data();
                    if (ObjCadMarkerMaster.id == null)
                    {
                        //( u => strarray.Contains(u.somecol))

                        if (cad.Sp_CadMarker_PostDetail(ObjCadMarkerMaster.Key_number, ObjCadMarkerMaster.StyleIds
                             , ObjCadMarkerMaster.FabricId.ToString(), ObjCadMarkerMaster.PrintIds, ObjCadMarkerMaster.ColourIds
                             , ObjCadMarkerMaster.TypeOFMarker, ObjCadMarkerMaster.FabricType, ObjCadMarkerMaster.Descr, ObjCadMarkerMaster.MatType
                             , ObjCadMarkerMaster.AccessoryId, ObjCadMarkerMaster.AccTypeIds, ObjCadMarkerMaster.SizeId) > 0)
                        {
                            sb.Append("Record Already Exists");
                            return Content(sb.ToString());
                        }

                        //var tak = db.tblCadMarkerDetails.Where(o => o.Key_number == ObjCadMarkerMaster.Key_number
                        //    && ObjCadMarkerMaster.StyleId.Contains(o.StyleId)
                        //    && o.FabricId == ObjCadMarkerMaster.FabricId
                        //    && ObjCadMarkerMaster.PrintId.Contains(o.PrintId)
                        //    && ObjCadMarkerMaster.ColourId.Contains(o.ColourId)
                        //    && o.FabricType == ObjCadMarkerMaster.FabricType
                        //    && o.TypeOFMarker == ObjCadMarkerMaster.TypeOFMarker);

                        //if (tak.ToList().Count > 0)
                        //{
                        //    sb.Append("Record Already Exists");
                        //    return Content(sb.ToString());
                        //}

                        if (AttachFile == null && SearchFile == "" && ObjCadMarkerMaster.MatType != "A")
                        {
                            sb.Append("Attach File");
                            return Content(sb.ToString());
                        }
                        ObjCadMarkerMaster.AddUser = Session["LoginName"].ToString();
                        ObjCadMarkerMaster.AddDate = DateTime.Now;
                        db.tblCadMarkerMasters.Add(ObjCadMarkerMaster);
                        db.SaveChanges();
                    }
                    else
                    {
                        ObjCadMarkerMaster.EditUser = Session["LoginName"].ToString();
                        ObjCadMarkerMaster.DTTM = DateTime.Now;
                        db.Entry(ObjCadMarkerMaster).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    if (AttachFile != null)
                    {
                        //var NewFileName = AttachFile.FileName;

                        var fileName = "CAD_" + ObjCadMarkerMaster.Key_number + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + extension;
                        string fileNameWitPath = Path.Combine(Server.MapPath("~/CAD"), fileName);
                        AttachFile.SaveAs(fileNameWitPath);



                        // var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(AttachFile, Server.MapPath("~/CAD"));
                        tblCadMarkerDocument ObjCadMarkerDocument = new tblCadMarkerDocument();
                        ObjCadMarkerDocument.Key_number = ObjCadMarkerMaster.Key_number;
                        ObjCadMarkerDocument.MasterId = ObjCadMarkerMaster.id;
                        ObjCadMarkerDocument.FileName = fileName;
                        db.tblCadMarkerDocuments.Add(ObjCadMarkerDocument);
                        db.SaveChanges();
                    }

                    if (SearchFile != null)
                    {
                        //tblCadMarkerDocument ObjCadMarkerDocument = new tblCadMarkerDocument();

                        var ObjCadMarkerDocument = db.tblCadMarkerDocuments.Where(a => a.FileName == SearchFile).ToList();
                        ObjCadMarkerDocument.ForEach(a => a.MasterId = ObjCadMarkerMaster.id);
                        //var ObjCadMarkerDocument = db.tblCadMarkerDocuments.Find(a => a.FileName == SearchFile);
                        // ObjCadMarkerDocument.MasterId = ObjCadMarkerMaster.id;

                        // db.Entry(ObjCadMarkerDocument).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    cad.Sp_CadMarker_PostDetail(ObjCadMarkerMaster.id, ObjCadMarkerMaster.Descr);

                    sb.Append("Sumitted");

                    return Content(sb.ToString());
                }
                else
                {
                    foreach (var key in this.ViewData.ModelState.Keys)
                    {
                        foreach (var err in this.ViewData.ModelState[key].Errors)
                        {
                            sb.Append(err.ErrorMessage + "<br/>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());
        }

        public ActionResult GetGrid(int id, int SearchType)
        {
            var tak = db.tblCadMarkerDocuments.ToArray().Where(o => (o.MasterId == id && id != 0 && SearchType == 0) || (o.MasterId == null && SearchType == 1)).Select(p => new { p.FileName }).Distinct();


            var result = from c in tak
                         select new string[] { c.FileName.ToString(), Convert.ToString(c.FileName),
            Convert.ToString(c.FileName),
            Convert.ToString(c.FileName)
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }


        public String GetTitle(int MasterID)
        {
            var ObjCadMarkerDocument = db.tblCadMarkerDocuments.Where(a => a.MasterId == MasterID).ToList();
            var tooltip = "";
            int i = 1;
            foreach (var row in ObjCadMarkerDocument)
            {
                tooltip += row.Column_1 + "  :-    " + row.Column_2 + "  ";
                i++;
                if (i % 2 == 0)
                    tooltip += " \n\n";

            }

            return tooltip;
        }


    }
}