using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class SamplePatternRecController : ApiController
    {

        RichaERPDataContext rep = new RichaERPDataContext();
        SampleOrderBal objSampleOrderEntry = new SampleOrderBal();
        PTY_MTData objPTY_MT = new PTY_MTData();

        [HttpGet]
        public IList<Line> Get_LineNo(int PoProcessType, string Date, string CompCode)
        {
            //string Date = "";
            // string CompCode = "";

            List<Line> details = new List<Line>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " Select L.id LineID,L.[lineNo] ,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15) Qty  from Production P ";
            str += " inner join [lineNo] L on P.[lineNo]  = L.id  where poProcessType = " + PoProcessType + " and Ch_Ord_dt = '"
                + Date + "' and P.CompCode = '" + CompCode + "'  Group by L.id ,L.[lineNo]  ";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Line CommonDet = new Line();
                CommonDet.LineID = int.Parse(dtrow["LineID"].ToString());
                CommonDet.LineNo = dtrow["lineNo"].ToString();
                CommonDet.ProdQty = dtrow["Qty"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Style> Get_LineStyle(int PoProcessType, string EmpCode, string Date, string CompCode, int LineID)
        {
            List<Style> details = new List<Style>();

            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " Select S.id StyleID,S.STYLENO from Production P inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo ";
            str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo inner join STYLE S on S.id = EOD.STYLE ";
            str += " where P.poProcessType = " + PoProcessType + " and P.Ch_Ord_dt = '" + Date + "'  and P.CompCode = '"
                + CompCode + "' and P.[lineNo] = '" + LineID + "'  Group by S.id,S.STYLENO  Order by S.STYLENO  ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Style CommonDet = new Style();
                CommonDet.StyleID = int.Parse(dtrow["StyleID"].ToString());
                CommonDet.StyleName = dtrow["STYLENO"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Style> Get_Key_Number(int PoProcessType, string EmpCode, string Date, string CompCode, int LineID, int StyleId, string Incharge, string QA)
        {
            List<Style> details = new List<Style>();

            DataTable dt = new DataTable();

            string str = string.Empty;
            //str = " Select EO.KEY_NUMBER,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15) ProdQty  from Production P inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo ";
            //str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo inner join STYLE S on S.id = EOD.STYLE ";
            //str += " where P.poProcessType = " + PoProcessType + " and P.Ch_Ord_dt = '" + Date + "'  and P.CompCode = '"
            //    + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'  Group by EO.KEY_NUMBER  ";


            str = "Select EO.KEY_NUMBER ";
            str += " ,isnull((Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)-isnull(Alredy,0)) + isnull(RemBal,0),0) ProdQty";
            str += " from Production P ";
            str += " inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo  ";
            str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo   ";
            str += " inner join STYLE S on S.id = EOD.STYLE    ";
            str += " left join ( 	";
            str += " Select sum(O.Audit_Qty) Alredy,O.LineID,O.Compcode,O.DDate  ";
            str += " from ol_Inspection_Sheet O 		";
            str += " where   O.DDate = '" + Date + "'  and O.CompCode = '" + CompCode + "' and O.LineID = '" + LineID + "' ";
            str += " group by O.LineID,O.Compcode,O.DDate  ";
            str += "  ) I on P.[lineNo]=I.LineID and P.CompCode=I.Compcode and I.DDate=P.Ch_Ord_dt		";
            str += " left join (";
            str += " Select sum(Audit_Qty) RemBal,LineID,Compcode,DDate  ";
            str += " from ol_Inspection_Sheet ";
            str += " where   DDate = '" + Date + "'  and CompCode ='" + CompCode + "' and LineID = '" + LineID + "'  and InchargeName='" + Incharge + "' and QA='" + QA + "'";
            str += " group by LineID,Compcode,DDate  ";
            str += " ) Q on P.[lineNo]=Q.LineID and P.CompCode=Q.Compcode and Q.DDate=P.Ch_Ord_dt	";
            str += " where P.poProcessType =  " + PoProcessType + " and P.Ch_Ord_dt ='" + Date + "'  ";
            str += " and P.CompCode =  '" + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'   Group by EO.KEY_NUMBER ,Alredy ,RemBal";





            //str = "Select EO.KEY_NUMBER 	,Sum(P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)-Alredy ProdQty";
            //str += " from Production P ";
            //str += " inner join Export_Order EO on EO.KEY_NUMBER = P.keyNo  ";
            //str += " inner join Export_Order_Detail EOD on EOD.EDP_NUMBER = P.edpNo  ";
            //str += " inner join STYLE S on S.id = EOD.STYLE   ";
            //str += " inner join (";
            //str += " Select sum(O.Audit_Qty) Alredy,O.LineID,O.Compcode,O.DDate   from ol_Inspection_Sheet O 		";
            //str += " where   O.DDate = '" + Date + "'  and O.CompCode = '" + CompCode + "' and O.LineID = '" + LineID + "'  group by O.LineID,O.Compcode,O.DDate ";
            //str += " ) I on P.[lineNo]=I.LineID and P.CompCode=I.Compcode and I.DDate=P.Ch_Ord_dt	";
            //str += " where P.poProcessType =  " + PoProcessType + " and P.Ch_Ord_dt ='" + Date + "'   ";
            //str += " and P.CompCode =  '" + CompCode + "' and P.[lineNo] = '" + LineID + "' and EOD.STYLE='" + StyleId + "'  Group by EO.KEY_NUMBER ,Alredy ";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Style CommonDet = new Style();
                CommonDet.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
                CommonDet.ProdQty = dtrow["ProdQty"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        public IList<Buyer> BindBuyer(string Date, string CompCode)
        {


            List<Buyer> details = new List<Buyer>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " Select EO.BUYER_NAME Id,P.Alias Buyer from EXPORT_ORDER EO";
            str += " Left join PTY_MT P on EO.BUYER_NAME=P.id";
            str += " Left Join ol_Inspection_Sheet O on EO.KEY_NUMBER=O.KeyNumber";
            str += " where O.Compcode='" + CompCode + "' and O.DDate='" + Date + "'";
            str += "  group by EO.BUYER_NAME,P.Alias";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Buyer CommonDet = new Buyer();

                CommonDet.BuyerID = int.Parse(dtrow["Id"].ToString());
                CommonDet.BuyerName = dtrow["Buyer"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalPremises(string CompCode, string EmpCode, string Process, DateTime Date)
        {
            SampleOrderBal ld = new SampleOrderBal();             
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.GetSampleRecPremisesData(CompCode, EmpCode, Date);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalBuyer(string CompCode, string EmpCode, string Process, DateTime Date)
        {
            SampleOrderBal ld = new SampleOrderBal();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.GetSampleRecBuyerData(CompCode, EmpCode, Date);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalStyle(string CompCode, string EmpCode, string Process, DateTime Date, int BuyerID)
        {
            SampleOrderBal ld = new SampleOrderBal();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalStyle(CompCode, EmpCode, BuyerID, Date);

            return Ok(model);
        }

        public IHttpActionResult GetTodayEntry(int unitData, string compcode, string LineNo, string Date, int? style, int? Colour, int? Print, string Desc, string Size)
        {
            var enData = from en in objSampleOrderEntry.GetStitchEntry(unitData, compcode, LineNo, Date, Date, style, Colour, Print, Desc, Size)
                             // where (en.Style == style || style == 0)
                         group en by new { en.CompCode, en.Operator } into g
                         select new
                         {
                             compcode = g.Key.CompCode,
                             Pass = unitData == 1 ? g.Sum(pc => pc.Pass) : g.Sum(pc => (pc.Pass == 1 && pc.AlterPass == 0 ? 1 : 0)),
                             Alter = g.Sum(pc => (pc.Alter == 1 ? 1 : 0)),
                             AlterPass = g.Sum(pc => (pc.AlterPass == 1 ? 1 : 0)),
                             Reject = g.Sum(pc => (pc.Reject == 1 ? 1 : 0)),
                             Entry_DT = g.Max(pc => pc.Entry_DT).ToString("HH:mm"),
                             Operator = g.Key.Operator,
                         };

            return Json(enData);
        }


        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalPrint(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            SampleOrderBal ld = new SampleOrderBal();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalPrint(CompCode, EmpCode, Date, KeyNumber, Style, PrintId, ColourId, Desc);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalDesc(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            SampleOrderBal ld = new SampleOrderBal();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalDesc(CompCode, EmpCode, Date, KeyNumber, Style, PrintId, ColourId, Desc);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult ProdBalColour(string CompCode, string EmpCode, DateTime Date, string KeyNumber, int Style, int? PrintId, int? ColourId, string Desc)
        {
            SampleOrderBal ld = new SampleOrderBal();
            List<tblStyle> Prod = new List<tblStyle>();
            if (Date == null)
                Date = DateTime.Now;

            var model = ld.ProdBalColour(CompCode, EmpCode, Date, KeyNumber, Style, PrintId, ColourId, Desc);

            return Ok(model);
        }

        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult GeSampleSummary(string EmpCode, string CompCode)
        {
            Sp_PatternSummary ld = new Sp_PatternSummary();

            var model = ld.GetPatternSummaryUserWise(DateTime.Now.ToString("dd-MMM-yyyy"), CompCode, "S", EmpCode);

            return Ok(model);
        }
        [HttpGet]
        [ResponseType(typeof(TblProdBalData_Colour))]
        public IHttpActionResult GetActivityStatus(string RefNo, string Compcode, string EmpCode)
        {
            SampleOrderBal ld = new SampleOrderBal();

            var model = ld.GetActivityStatus(RefNo, Compcode, EmpCode);

            return Ok(model);
        }
        [HttpGet]
        //[ResponseType(typeof(TblProdBalData_Colour))]        
        [Route("api/SamplePatternRec/SaveData")]
        public IHttpActionResult SaveData(string OrderWiseID, string Type, string Date, string EmpCode, string Status,string KeyNumber,int recvQty)
        {
            SampleOrderBal ld = new SampleOrderBal();

            var model = ld.SaveData(OrderWiseID, Type, Date, EmpCode, Status, KeyNumber, recvQty);

            return Ok(model);
        }

        public HttpResponseMessage SaveData([FromBody]tblStitchEntry _tblStitchEntry)
        {
            // Check if the request contains multipart/form-data.
            //if (!Request.Content.IsMimeMultipartContent())
            //{
            //    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            //}

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                //style_specsheet_Color item = rep.style_specsheet_Colors.FirstOrDefault(w => (w.Key_Number == _tblStitchEntry.Key_Number && w.StyleID == _tblStitchEntry.Style
                //    && w.PrintId == _tblStitchEntry.PrintID && w.ColourId == _tblStitchEntry.ColourID));

                //if (item == null)
                //{
                //    sb.Append("Upload style image as per colour.");
                //    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                //}

                var AlterfileName = "";
                if (_tblStitchEntry.Stype == 2)
                {
                    if (_tblStitchEntry.AlterReasonS == null)
                    {
                        sb.Append("Select Alter Reason");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }

                    if (_tblStitchEntry.AlterReasonS.Length == 0)
                    {
                        sb.Append("Select Alter Reason");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }
                    _tblStitchEntry.AlterReason = string.Join(",", _tblStitchEntry.AlterReasonS);
                    if (_tblStitchEntry.AlterimageData != "" && _tblStitchEntry.AlterimageData != null)
                    {
                        AlterfileName = "Alter_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";
                        string fileNameWitPath = Path.Combine(HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Alter"), AlterfileName);

                        using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                byte[] data = Convert.FromBase64String(_tblStitchEntry.AlterimageData);
                                bw.Write(data);
                                bw.Close();
                            }
                            fs.Close();
                        }
                    }
                }

                var RejectfileName = "";
                if (_tblStitchEntry.Stype == 4)
                {
                    if (_tblStitchEntry.AlterReasonS == null)
                    {
                        sb.Append("Select Reject Reason");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }

                    if (_tblStitchEntry.AlterReasonS.Length == 0)
                    {
                        sb.Append("Select Reject Reason");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }
                    _tblStitchEntry.ReasonReject = string.Join(",", _tblStitchEntry.AlterReasonS);
                    //if (_tblStitchEntry.ReasonReject == "" || _tblStitchEntry.ReasonReject == null)
                    //{
                    //    sb.Append("Select Reject Reason");
                    //     return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    //}

                    if (_tblStitchEntry.RejectimageData != "" && _tblStitchEntry.RejectimageData != null)
                    {
                        RejectfileName = "Reject_" + _tblStitchEntry.Style + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".png";
                        string fileNameWitPath = Path.Combine(HttpContext.Current.Server.MapPath("~/GIMS_DOCUMENTS/StitchGarmentImage/Reject"), RejectfileName);

                        using (FileStream fs = new FileStream(fileNameWitPath, FileMode.Create))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                byte[] data = Convert.FromBase64String(_tblStitchEntry.RejectimageData);
                                bw.Write(data);
                                bw.Close();
                            }
                            fs.Close();
                        }
                    }
                    else
                    {
                        sb.Append("Upload Reject Image");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }
                }

                if (_tblStitchEntry.Stype == 1)
                {
                    if (_tblStitchEntry.Operator == 0 && DateTime.Now > CommonModule.ConvertStringToDate(DateTime.Now.ToString("dd-MMM-yyyy 10:00:00")))
                    {
                        sb.Append("Enter Operator");
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
                    }
                }

                sb.Append(objSampleOrderEntry.InsertSampleOrderEntry(_tblStitchEntry.CompCode.ToUpper(), _tblStitchEntry.Line_no, _tblStitchEntry.Style, _tblStitchEntry.Line, _tblStitchEntry.Key_Number
                , _tblStitchEntry.ProdDate.ToString("dd-MMM-yyyy"), _tblStitchEntry.Shift, _tblStitchEntry.ColourID, _tblStitchEntry.PrintID, _tblStitchEntry.Size
                , _tblStitchEntry.Descr, _tblStitchEntry.ReasonReject, _tblStitchEntry.ReasonRemark, _tblStitchEntry.Stype, RejectfileName, _tblStitchEntry.AlterReason
                , _tblStitchEntry.AlterRemark, AlterfileName, _tblStitchEntry.UserName, _tblStitchEntry.Operator, _tblStitchEntry.Party, _tblStitchEntry.AlterPassDate.ToString("dd-MMM-yyyy")));

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());

                //return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                sb.Append(e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sb.ToString());
            }

            //  return Request.CreateResponse(HttpStatusCode.OK);

        }


        //[HttpGet]
        //[ResponseType(typeof(tblColour))]
        //public IHttpActionResult CurrentBalanceStyleColour(string CompCode, string Process, string Date, int style)
        //{
        //    Productions ld = new Productions();
        //    List<tblStyle> Prod = new List<tblStyle>();
        //    if (Date == null)
        //        Date = DateTime.Now.ToString("dd-MMM-yyyy");
        //    DataTable DvCurrentBal = objProd.GetProductionEntryTracker(CompCode, Process, "", Date);//.DefaultView;

        //    foreach (DataRow dr in ld.GetCurrentBalance(CompCode, Process, Date).Rows)
        //    {
        //        int Qty = DvCurrentBal.AsEnumerable().Where(row => row.Field<string>("key_Number") == dr["keyNo"].ToString()
        //            && row.Field<int>("style") == Convert.ToInt32(dr["STYLE"].ToString())).Sum(row => row.Field<int>("Qty"));

        //        Prod.Add(new tblStyle
        //        {
        //            id = Convert.ToInt32(dr["STYLE"].ToString()),
        //            Style = dr["StyleNO"].ToString(),
        //            //Select = Convert.ToInt32(dr["STYLE"].ToString()) == ld.GetCurrentPlanStyle(CompCode, LineNo, 0) ? 1 : 0,
        //            KeyNumber = dr["keyNo"].ToString(),
        //            val = CommonModule.ConvertStringToInt(dr["RecordCount"].ToString()),
        //            val2 = Qty,
        //            val3 = CommonModule.ConvertStringToInt(dr["Party"].ToString()),
        //            PartyName = objPTY_MT.GetPartyDetail(CommonModule.ConvertStringToInt(dr["Party"].ToString())).Alias
        //        });
        //    }
        //    //if (Prod == null)
        //    //{
        //    //    return NotFound();
        //    //}
        //    return Ok(Prod);
        //}

    }
}
