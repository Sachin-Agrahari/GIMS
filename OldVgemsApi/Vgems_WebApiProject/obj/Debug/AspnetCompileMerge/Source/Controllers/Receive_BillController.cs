using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http; 

namespace Vgems_WebApi.Controllers
{
   
    public class Receive_BillController : ApiController
    {
        RecvBill objRec = new RecvBill();
        private vgems2005Entities db = new vgems2005Entities();

        [Route("api/Receive_Bill/GetBillType")]
        public IEnumerable<Bill_Type> GetBillType()
        {
            var _billType = (from j in db.Bill_Type
                                 //where j.mv_Block != "Y"
                             select j
                          ).Distinct().OrderBy(i => i.Bill_Type1).ToList();

            return _billType;

        }

        [Route("api/Receive_Bill/GetBillTypeItems")]
        public IEnumerable<Bill_Type_Items> GetBillTypeItems()
        {

            var _billType = (from j in db.Bill_Type_Items
                             select j
                          ).Distinct().OrderBy(i => i.Bill_type_Items1).ToList();

            return _billType;

        }

        [Route("api/Receive_Bill/GetCI_GRN")]
        public IHttpActionResult GetCI_GRN(int vendor, string ItemType, DateTime FromDate, DateTime ToDate,string CIGRNNo)
        {
            var ComInv = (
                            from Co in db.Commercial_Invoice.AsQueryable()
                            where ((Co.CIDt.Value >= FromDate && Co.CIDt.Value <= ToDate ) || Co.CINo == CIGRNNo)
                            && ItemType == "CI"
                            select new
                            {
                                CINo = Co.CINo
                            }
                         );
            if (ItemType == "GRN_ACC")
            {
                ComInv = (
                               from Co in db.grn_acc.AsQueryable()
                               where Co.vendor == vendor && Co.Grn_dt.Value >= FromDate && Co.Grn_dt.Value <= ToDate
                               select new
                               {
                                   CINo = Co.Grn_no
                               }
                            );
            }
            if (ItemType == "GRN_FAB")
            {
                ComInv = (
                               from Co in db.grn_fab.AsQueryable()
                               where Co.Vendor == vendor && Co.Grn_dt.Value >= FromDate && Co.Grn_dt.Value <= ToDate
                               select new
                               {
                                   CINo = Co.Grn_no
                               }
                            );
            }

            return Ok(ComInv);
        }

        [Route("api/Receive_Bill/GenerateGrnNo")]
        [HttpGet]
        public IHttpActionResult GenerateGrnNo(string Compcode, string Date)
        {
            var CI_Detail = objRec.GenerateGrnNo(Compcode, Date);
            return Ok(CI_Detail);
        }

        [Route("api/Receive_Bill/GetCI_GRNDetail")]
        public IHttpActionResult GetCI_GRNDetail(string ItemType, string CINO)
        {
            var CI_Detail = objRec.GetCIGRN_Detail(ItemType, CINO);

            // var CommercialInv = from Co in db.Commercial_Invoice.AsQueryable()
            //              where Co.CINo == CI_number
            //              select Co;

            //var ComInv = (
            //                 from Co in CommercialInv
            //                 group Co by new { Co.CINo, Co.CIDt, Co.Buyer, Co.Style, Co.PO_NO,Co.CompCode } into g
            //                 select new
            //                 {
            //                     CINo = g.Key.CINo,
            //                     CIDt = g.Key.CIDt,
            //                     Buyer = g.Key.Buyer,
            //                     Style = g.Key.Style,
            //                     PO_NO = g.Key.PO_NO,
            //                     CompCode = g.Key.CompCode,
            //                     Qty = g.Sum(x => x.Qty),
            //                     Amount = g.Sum(x => x.Amount),
            //                     PINO = g.Max(x => x.PINo)
            //                 }
            //              );

            // //  Select PO_No, Style, Max(Key_number) As Key_Number, CompCode

            // var po_acc = (
            //                from Co in db.po_acc
            //                join Inv in ComInv on new { Co.po_no, Co.Style, Co.CompCode } equals new { po_no= Inv.PO_NO  , Inv.Style, Inv.CompCode }
            //                group Co by new { Co.po_no, Co.Style, Co.CompCode } into g
            //                select new
            //                {
            //                    po_no = g.Key.po_no,
            //                    Style = g.Key.Style,
            //                    CompCode = g.Key.CompCode,
            //                    Key_number = g.Max(x => x.Key_Number)
            //                }
            //             );



            return Ok(CI_Detail);
        }

        [Route("api/Receive_Bill/GetReceive_BillNo")]
        [HttpGet]
        public IHttpActionResult GetReceive_BillNo(string CompCode, string UserName)
        {
            var Detail = objRec.GetReceive_BillNo(CompCode, UserName);
            return Ok(Detail);
        }


        [Route("api/Receive_Bill/GetReceive_BillDetail")]
        public IHttpActionResult GetReceive_BillDetail(string CompCode, string GrnNo)
        {
            var Detail = objRec.GetReceive_BillDetail(CompCode, GrnNo);
            return Ok(Detail);
        }

        [Route("api/Receive_Bill/GetReceive_BillDetailAWB")]
        public IHttpActionResult GetReceive_BillDetailAWB(string CompCode, string GrnNo)
        {
            var Detail = objRec.GetReceive_BillDetailAWB(CompCode, GrnNo);
            return Ok(Detail);
        }

        //[Route("api/Receive_Bill/SaveReceive_Bill")]
        //[HttpPost]
        //public HttpResponseMessage SaveReceive_Bill(List<Receive_Bill> _Receive_Bill)
        //{
        //    try
        //    {
        //        foreach (Receive_Bill item in _Receive_Bill)
        //        {
        //            if (item.ID == null)
        //            {
        //                db.Receive_Bill.Add(item);
        //                db.SaveChanges();
        //            }
        //            else
        //            {
        //                db.Entry(_Receive_Bill).State = System.Data.EntityState.Modified;
        //                db.SaveChanges();
        //            }
        //        }
        //        return Request.CreateResponse(HttpStatusCode.OK);
        //    }
        //    catch(Exception e) {
        //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }

        //}

        //[Route("api/Receive_Bill/SaveReceive_BillAWB")]
        //[AllowAnonymous]
        //public IHttpActionResult SaveReceive_BillAWB(List<Receive_Bill_AWB> _Receive_Bill_AWB)
        //{
        //    try
        //    {
        //        string CompCode = string.Empty, GrnNo = string.Empty;
        //        //foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
        //        //{
        //        //    GrnNo = item.Grn_no;
        //        //    CompCode = item.CompCode;
        //        //}
        //        //objRec.DeleteReceive_BillDetailAWB(CompCode, GrnNo);

        //        //foreach (Receive_Bill_AWB item in _Receive_Bill_AWB)
        //        //{
        //        //    if (item.ID == null)
        //        //    {
        //        //        db.Receive_Bill_AWB.Add(item);
        //        //        db.SaveChanges();
        //        //    }
        //        //    else
        //        //    {
        //        //        db.Entry(_Receive_Bill_AWB).State = System.Data.EntityState.Modified;
        //        //        db.SaveChanges();
        //        //    }
        //        //}
        //        //return Request.CreateResponse(HttpStatusCode.OK);
        //    }
        //    catch (Exception e)
        //    {
        //      //  return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //    return Ok("");

        //}

    }
}
