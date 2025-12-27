using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PerformaInvoiceController : Controller
    {
        General objGen = new General();
        // GET: PerformaInvoice
        RichaERPDataContext rep = new RichaERPDataContext();
        BuyerOrder_Data objBuyerOrder = new BuyerOrder_Data();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FabricImportStatus()
        {
            var vendor = (from Vendor in rep.PTY_MTs
                          join Profoma in rep.Proforma_Invoice_Fabs on Vendor.Id equals Profoma.Vendor
                          where Profoma.CompCode == objGen.GetLoginCompCode()
                          group Vendor by new
                          {
                              Vendor.Id,
                              Vendor.Alias
                          } into gcs
                          select new
                          {
                              VendorID = gcs.Key.Id,
                              VendorName = gcs.Key.Alias,
                          }).OrderBy(x => x.VendorName);

            //var PINOs = from Profoma in rep.Proforma_Invoice_Fabs
            //            where Profoma.EntryNo == null// && Profoma.EntryNo.Equals(string.Empty)
            //            group Profoma by new
            //            {
            //                Profoma.PINo,
            //            } into gcs
            //            select new
            //            {
            //                PINo = gcs.Key.PINo
            //            };

            //ViewBag.PINOs = new SelectList(PINOs, "PINo", "PINo");
            ViewBag.vendor = new SelectList(vendor, "VendorID", "VendorName");

            var Forwarders = (from Fr in rep.Forwarders
                              select new
                              {
                                  FrID = Fr.FwdrId,
                                  FrName = Fr.Fwdr,
                              }).OrderBy(x => x.FrName);

            ViewBag.Forwarders = new SelectList(Forwarders, "FrID", "FrName");


            List<SelectListItem> LicenseStatusList = new List<SelectListItem>();
            LicenseStatusList.Add(new SelectListItem { Text = "Received", Value = "Received" });
            LicenseStatusList.Add(new SelectListItem { Text = "Under Process", Value = "Under Process" });
            LicenseStatusList.Add(new SelectListItem { Text = "Hold", Value = "Hold" });
            LicenseStatusList.Add(new SelectListItem { Text = "Under Duty", Value = "Under Duty" });
            ViewBag.LicenseStatus = new SelectList(LicenseStatusList, "Value", "Text");


            List<SelectListItem> DocsStatusList = new List<SelectListItem>();
            DocsStatusList.Add(new SelectListItem { Text = "AWB AWTD", Value = "AWB AWTD" });
            DocsStatusList.Add(new SelectListItem { Text = "DOCS AWTD", Value = "DOCS AWTD" });
            DocsStatusList.Add(new SelectListItem { Text = "DOCS RCVD", Value = "DOCS RCVD" });
            DocsStatusList.Add(new SelectListItem { Text = "DOCS SENT TO CHA", Value = "DOCS SENT TO CHA" });
            DocsStatusList.Add(new SelectListItem { Text = "BLANK", Value = "BLANK" });
            ViewBag.DocsStatus = new SelectList(DocsStatusList, "Value", "Text");

            //var model = (from EO in rep.Proforma_Invoice_Fabs
            //             select EO).ToList();

            ViewBag.EntryNo = rep.Proforma_Invoice_Fabs.Max(p => p.EntryNo == null ? 0 : p.EntryNo) + 1;

            return View();
        }

        [HttpPost]
        public ActionResult FabricImportStatus(List<Proforma_Invoice_Fab> proforma_Invoice_Fabs)
        {



            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (proforma_Invoice_Fabs != null)
                {
                    var EntryNo = rep.Proforma_Invoice_Fabs.Max(p => p.EntryNo == null ? 0 : p.EntryNo) + 1;

                    foreach (Proforma_Invoice_Fab _proforma_Invoice_Fabs in proforma_Invoice_Fabs)
                    {
                        Proforma_Invoice_Fab item = rep.Proforma_Invoice_Fabs.Single(w => w.id.Equals(_proforma_Invoice_Fabs.id));
                        //foreach (var item in col1)
                        //{
                        item.EntryNo = item.EntryNo == null ? EntryNo : _proforma_Invoice_Fabs.EntryNo;
                        item.EntryDt = CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy"));
                        item.License_Status = _proforma_Invoice_Fabs.License_Status;
                        item.License_No = _proforma_Invoice_Fabs.License_No;
                        item.CHA_Name = _proforma_Invoice_Fabs.CHA_Name;
                        item.For_Name = _proforma_Invoice_Fabs.For_Name;
                        item.Docs_Status = _proforma_Invoice_Fabs.Docs_Status;
                        item.Final_Status = _proforma_Invoice_Fabs.Final_Status;
                        item.Goods_In_House_Diary = _proforma_Invoice_Fabs.Goods_In_House_Diary;
                        item.Brown_File_No = _proforma_Invoice_Fabs.Brown_File_No;
                        item.Entry_Remarks = _proforma_Invoice_Fabs.Entry_Remarks;
                        item.Rolls = _proforma_Invoice_Fabs.Rolls;
                        item.ETD = _proforma_Invoice_Fabs.ETD;
                        item.IMP_Qty = _proforma_Invoice_Fabs.IMP_Qty;
                        item.Buyer_Style = _proforma_Invoice_Fabs.Buyer_Style;
                        item.Buyer_Description = _proforma_Invoice_Fabs.Buyer_Description;
                        item.PI_FM = _proforma_Invoice_Fabs.PI_FM;
                        // }

                        rep.SubmitChanges();

                        objBuyerOrder.UpdateBuyerStyleInImport(item.Key_Number, item.Style, item.Buyer_Style, item.Buyer_Description);


                    }
                    sb.Append("Save Successfully");
                }
            }
            catch (Exception e)
            {
                sb.Append(e.Message);
            }
            // return Content(sb.ToString());
            return Json(new { success = false, responseText = sb.ToString() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FillPINo(int vendor, string PINo)
        {
            var PINOs = from Profoma in rep.Proforma_Invoice_Fabs
                        where Profoma.CompCode == objGen.GetLoginCompCode() && (
                                (Profoma.EntryNo == null && Profoma.Vendor == vendor && PINo == "")
                                || (Profoma.PINo == PINo && Profoma.Vendor == vendor && PINo != "")
                                )
                        group Profoma by new
                        {
                            Profoma.PINo,
                        } into gcs
                        select new
                        {
                            PINo = gcs.Key.PINo
                        };

            return Json(PINOs, JsonRequestBehavior.AllowGet);
        }



        public ActionResult FabricImportStatusData(string PINO, int? EntryNo, int? Edit)
        {
            PINO = PINO.Replace("**", "#");

            var PINoList = PINO.Split(',');

            var MainPI = from Performa in rep.Proforma_Invoice_Fabs
                         join Eo in rep.EXPORT_ORDERs on Performa.Key_Number equals Eo.KEY_NUMBER
                         join Merchant in rep.USER_RIGHTs on Eo.MERCHANDISER equals Merchant.id
                         join ProdMerchant in rep.USER_RIGHTs on Eo.prodMerchandiser equals ProdMerchant.id
                         join Vendor in rep.PTY_MTs on Performa.Vendor equals Vendor.Id
                         join Buyer in rep.PTY_MTs on Performa.Buyer equals Buyer.Id
                         join St in rep.STYLEs on Performa.Style equals St.id
                         join Fab in rep.FABRICs on Performa.Fabric equals Fab.id
                         join Prnt in rep.PRINTs on Performa.FPrint equals Prnt.id
                             into jPrnt
                         from Prnt in jPrnt.DefaultIfEmpty()
                         join Colour in rep.COLOURs on Performa.Colour equals Colour.id
                             into jColour
                         from Colour in jColour.DefaultIfEmpty()
                         join Qual in rep.QUALITies on Performa.Quality equals Qual.Id
                             into jQual
                         from Qual in jQual.DefaultIfEmpty()
                         where Performa.CompCode == objGen.GetLoginCompCode()
                             && (
                                     (PINoList.Contains(Performa.PINo) && PINO != "" && EntryNo == null)
                                     || (Performa.EntryNo == EntryNo && EntryNo != null)
                                     || (Edit == 1 && Performa.EntryNo != null)
                                 )
                         select new
                         {
                             PerformaID = Performa.id,
                             PINo = Performa.PINo,
                             PO_NO = Performa.PO_NO,
                             Style = St.STYLENO,
                             Fabric = Fab.FABRIC1,
                             Print = Prnt.Name,
                             Colour = Colour.NAME,
                             Quality = Qual.QUALITY1,
                             IMP_Qty = Performa.IMP_Qty,
                             ETD = Performa.ETD,
                             EntryNo = Performa.EntryNo,
                             EntryDt = Performa.EntryDt,
                             Vendor = Vendor.Alias,
                             License_Status = Performa.License_Status,
                             License_No = Performa.License_No,
                             CHA_Name = Performa.CHA_Name,
                             For_Name = Performa.For_Name,
                             Docs_Status = Performa.Docs_Status,
                             Final_Status = Performa.Final_Status,
                             Goods_In_House_Diary = Performa.Goods_In_House_Diary,
                             Brown_File_No = Performa.Brown_File_No,
                             Entry_Remarks = Performa.Entry_Remarks,
                             Rolls = Performa.Rolls,
                             VendorID = Performa.Vendor,
                             Buyer_Style = Performa.Buyer_Style,
                             Buyer_Description = Performa.Buyer_Description,
                             StyleID = Performa.Style,
                             Buyer = Buyer.NAME,
                             Merchant = Merchant.LOGIN,
                             ProdMerchant = ProdMerchant.LOGIN,
                             Item_Desc = Performa.Item_Desc,
                             Process = Performa.Process,
                             Width = Performa.Width,
                             Fin_Width = Performa.Fin_Width,
                             GSM = Performa.GSM,
                             GSM_TO = Performa.GSM_TO,
                             PIQty = Performa.PIQty,
                             PI_FM = Performa.PI_FM,
                             mode = Performa.mode,
                             pdel_Date = Performa.pdel_Date,
                             pnudel_Date = Performa.pnudel_Date,
                             delvterms = Performa.delvterms,
                             Payterms = Performa.Payterms
                         };

            var PINOs = from Performa in MainPI.AsEnumerable()
                        select new
                        {
                            PerformaID = Performa.PerformaID,
                            PINo = Performa.PINo,
                            PO_NO = Performa.PO_NO,
                            Style = Performa.Style,
                            Fabric = Performa.Fabric,
                            Print = Performa.Print,
                            Colour = Performa.Colour,
                            Quality = Performa.Quality,
                            IMP_Qty = Performa.IMP_Qty == null? 0 : Performa.IMP_Qty,
                            ETD = Performa.ETD == null ? null : Performa.ETD.Value.ToString("dd-MMM-yyyy"),
                            EntryNo = Performa.EntryNo,
                            EntryDt = Performa.EntryDt,
                            Vendor = Performa.Vendor,
                            License_Status = Performa.License_Status,
                            License_No = Performa.License_No,
                            CHA_Name = Performa.CHA_Name,
                            For_Name = Performa.For_Name,
                            Docs_Status = Performa.Docs_Status,
                            Final_Status = Performa.Final_Status,
                            Goods_In_House_Diary = Performa.Goods_In_House_Diary,
                            Brown_File_No = Performa.Brown_File_No,
                            Entry_Remarks = Performa.Entry_Remarks,
                            Rolls = Performa.Rolls,
                            VendorID = Performa.VendorID,
                            Merchant = Performa.Merchant,
                            Buyer_Style = Performa.Buyer_Style == null ? "" : Performa.Buyer_Style,
                            Buyer_Description = Performa.Buyer_Description == null ? "" : Performa.Buyer_Description,
                            StyleID = Performa.Style,
                            Buyer = Performa.Buyer, 
                            ProdMerchant = Performa.ProdMerchant, 
                            Item_Desc = Performa.Item_Desc,
                            Process = Performa.Process,
                            Width = Performa.Width == null ? "" : Performa.Width,                  
                            Fin_Width = Performa.Fin_Width == null ? "" : Performa.Fin_Width,                             
                            GSM = Performa.GSM == null ? "" : Performa.GSM.ToString(),                 
                            GSM_TO = Performa.GSM_TO == null ? "" : Performa.GSM_TO.ToString(),                           
                            PIQty = Performa.PIQty,
                            PI_FM = Performa.PI_FM == null ? "" : Performa.PI_FM.ToString(), 
                            mode = Performa.mode,
                            pdel_Date = Performa.pdel_Date == null ? "" : Performa.pdel_Date.Value.ToString("dd-MMM-yyyy"),                             
                            pnudel_Date = Performa.pnudel_Date == null ? "" : Performa.pnudel_Date.Value.ToString("dd-MMM-yyyy"), 
                            delvterms = Performa.delvterms,
                            Payterms = Performa.Payterms
                        };

            if (Edit == 1)
            {
                var dPINOs = from Per in PINOs
                             group Per by new
                             {
                                 Per.EntryNo,
                                 Per.EntryDt,
                                 Per.PINo,
                                 Per.PO_NO,
                                 Per.Vendor
                             } into gcs
                             select new
                             {
                                 EntryNo = gcs.Key.EntryNo,
                                 EntryDt = gcs.Key.EntryDt.Value.ToString("dd-MMM-yyyy"),
                                 PINo = gcs.Key.PINo,
                                 PO_NO = gcs.Key.PO_NO,
                                 Vendor = gcs.Key.Vendor
                             };

                return Json(new { aaData = dPINOs.ToArray() }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { aaData = PINOs.ToArray() }, JsonRequestBehavior.AllowGet);
            }


        }

    }
}
